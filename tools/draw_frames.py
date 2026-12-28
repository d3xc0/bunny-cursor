"""Original brown bunny, sculpted as a smooth distance field and rendered flat from any direction. x right, y forward, z up."""
import numpy as np, sys, os
from PIL import Image, ImageFilter, ImageDraw
SS=4; N=128; EL=np.radians(33); SC=1.16     # output px, camera height, world units across half the frame
FUR=(164,116,78); DARK=(140,97,63); CREAM=(250,231,205); PINK=(232,160,150); INK=(43,28,24)
def V(*a): return np.array(a,float)
def ell(p,c,r): q=(p-V(*c))/V(*r); k=np.linalg.norm(q,axis=-1); return (k-1)*min(r)
def cap(p,a,b,r0,r1,flat=1.):
    a,b=V(*a),V(*b); d=b-a; h=np.clip(((p-a)@d)/(d@d),0,1); q=p-a-h[...,None]*d; q=q*V(1,flat,1) if flat!=1 else q
    return np.linalg.norm(q,axis=-1)-(r0+(r1-r0)*h)
def sm(a,b,k): h=np.clip(.5+.5*(b-a)/k,0,1); return b+(a-b)*h-k*h*(1-h)
def rx(p,c,a): c=V(*c); q=p-c; s,o=np.sin(a),np.cos(a); return np.stack([q[...,0],q[...,1]*o+q[...,2]*s,-q[...,1]*s+q[...,2]*o],-1)+c
POSE=dict(
 stand=dict(b=((0,-.16,.40),(.29,.43,.33)),h=(0,.34,.74),ear=(-.10,.42),ff=[(.12,.30,.07),(-.12,.30,.07)],hf=[(.20,-.20,.07),(-.20,-.20,.07)],t=(0,-.60,.44)),
 gather=dict(b=((0,-.10,.42),(.29,.37,.35)),h=(0,.27,.70),ear=(-.28,.37),ff=[(.11,.10,.08),(-.11,.06,.08)],hf=[(.19,.04,.07),(-.19,.02,.07)],t=(0,-.48,.52)),
 push=dict(b=((0,-.10,.50),(.27,.49,.29)),bt=.22,h=(0,.44,.92),ear=(-.34,.30),ff=[(.11,.62,.50),(-.11,.58,.46)],hf=[(.18,-.62,.10),(-.18,-.66,.12)],t=(0,-.60,.52)),
 fly=dict(b=((0,-.08,.56),(.25,.58,.26)),h=(0,.52,.86),ear=(-.40,.20),ff=[(.11,.92,.50),(-.11,.86,.46)],hf=[(.17,-.88,.50),(-.17,-.84,.46)],t=(0,-.68,.66)),
 land=dict(b=((0,-.10,.54),(.27,.48,.29)),bt=-.24,h=(0,.42,.72),ear=(-.18,.38),ff=[(.11,.58,.08),(-.11,.52,.08)],hf=[(.18,-.34,.42),(-.18,-.40,.42)],t=(0,-.54,.78)),
 sniff=dict(b=((0,-.18,.41),(.29,.42,.34)),h=(0,.42,.52),ear=(-.02,.42),ff=[(.12,.34,.07),(-.12,.34,.07)],hf=[(.20,-.20,.07),(-.20,-.20,.07)],t=(0,-.60,.46)),
 groom=dict(b=((0,-.14,.42),(.30,.36,.38)),h=(0,.22,.78),ear=(-.02,.42),ff=[(.11,.50,.66),(-.11,.48,.60)],hf=[(.21,.12,.07),(-.21,.12,.07)],t=(0,-.50,.30),chest=1),
 up=dict(b=((0,-.10,.48),(.30,.31,.47)),h=(0,.08,1.06),ear=(-.03,.44),ff=[(.10,.30,.62),(-.10,.30,.60)],hf=[(.22,.18,.07),(-.22,.18,.07)],t=(0,-.42,.20),chest=1),
 loaf=dict(b=((0,-.10,.32),(.34,.45,.33)),h=(0,.28,.42),ear=(-.62,-.02),ff=[(.12,.30,.10),(-.12,.30,.10)],hf=[(.22,-.10,.08),(-.22,-.10,.08)],t=(0,-.52,.26),nap=1))
def scene(p,P,o):
    c,r=P['b']; q=rx(p,c,P.get('bt',0.)); br=o.get('breath',0.); r=(r[0]+br*.4,r[1]+br*.2,r[2]+br)
    body=ell(q,c,r); body=sm(body,ell(q,(0,c[1]-r[1]*.38,c[2]-.01),(r[0]*1.06,r[1]*.62,r[2]*1.03)),.12)
    h=V(*P['h'])+V(o.get('hx',0),0,o.get('hz',0)); head=ell(p,h,(.290,.290,.262)); head=sm(head,ell(p,h+V(0,.165,-.07),(.19,.17,.145)),.10)
    body=sm(body,cap(p,V(0,c[1]+r[1]*.45,c[2]+.02),h+V(0,-.06,-.05),.21,.19),.12)
    for f in P['ff']: body=sm(body,cap(p,(f[0]*.95,c[1]+r[1]*.5,c[2]-.08),f,.095,.078),.07)
    for f in P['hf']: body=sm(body,cap(p,(f[0]*.95,c[1]-r[1]*.42,c[2]-.10),f,.15,.085),.09); body=sm(body,cap(p,f,V(*f)+V(0,.13,0),.078,.068),.05)
    lean,up=P['ear']; ears=[]
    for s in (1,-1):
        a=h+V(.115*s,-.04,.19); tw=o.get('twitch',0) if s>0 else 0; b=a+V(.055*s+tw,lean,up); ears.append((cap(p,a,b,0.068,.080,1.5),a,b,s))
    fur=sm(body,head,.07)
    for e,*_ in ears: fur=sm(fur,e,.045)
    tail=ell(p,P['t'],(.105,.10,.105)); eyes=np.full(p.shape[:-1],9.)
    if not P.get('nap') and not o.get('blink'):
        for s in (1,-1): eyes=np.minimum(eyes,ell(p,h+V(.168*s,.196,.030),(.062,.054,.076)))
    return fur,tail,eyes,head,ears,h
def render(pose,yaw,**o):
    P=POSE[pose]; n=N*SS; g=(np.arange(n)+.5)/n*2-1; X,Yv=np.meshgrid(g*SC,-g*SC); a=np.radians(yaw)
    # yaw 0 = walking toward the viewer (down the screen), 90 = to the right, 180 = away
    F=V(np.sin(a),-np.cos(a),0); Rg=V(-np.cos(a),-np.sin(a),0)               # bunny forward and right in view space (x right, y away, z up)
    cd=V(0,np.cos(EL),-np.sin(EL)); cu=V(0,np.sin(EL),np.cos(EL)); org=X[...,None]*V(1,0,0)+(Yv+.62)[...,None]*cu-cd*4
    M=np.stack([Rg,F,V(0,0,1)],0); org=org@M.T; d=M@cd; org=org-V(0,.0,0)
    t=np.zeros((n,n)); hit=np.zeros((n,n),bool); live=np.ones((n,n),bool)
    for _ in range(64):
        idx=np.where(live); 
        if not len(idx[0]): break
        f,ta,ey,*_r=scene(org[idx]+t[idx][:,None]*d,P,o); s=np.minimum(np.minimum(f,ta),ey); t[idx]+=s*.82; hh=s<.004; hit[idx]|=hh; live[idx]=~hh&(t[idx]<7)
    p=org+t[...,None]*d; f,ta,ey,head,ears,h=scene(p,P,o); col=np.zeros((n,n,3)); col[:]=FUR
    e=.012; gr=np.stack([scene(p+V(*(e if k==i else 0 for k in range(3))),P,o)[0]-f for i in range(3)],-1); nr=gr/(np.linalg.norm(gr,axis=-1,keepdims=True)+1e-9)
    Lt=M@(V(-.35,-.45,.82)/np.linalg.norm(V(-.35,-.45,.82))); sh=np.clip((nr@Lt)*.5+.5,0,1)[...,None]; col=col*(.88+.16*sh)
    q=p-h; onh=head<.03
    muz=((q[...,0]/.185)**2+((q[...,2]+.095)/.098)**2<1)&(q[...,1]>.10)&onh; col[muz]=CREAM
    if P.get('chest'):
        c,r=P['b']; w=.17; ch=(np.abs(p[...,0])<w*(1-np.clip((c[2]+.28-p[...,2])/.75,0,.75)))&(p[...,2]>c[2]-.24)&(p[...,2]<h[2]-.14)&(nr[...,1]>.22)&~onh; col[ch]=CREAM
    for ed,A,B,s in ears:
        ax=B-A; u=((p-A)@ax)/(ax@ax); mid=A+u[...,None]*ax; off=np.abs((p-mid)[...,0]); w=.050*np.sin(np.clip(u,0,1)*np.pi)**.55
        fn=np.cross(ax/np.linalg.norm(ax),V(1,0,0)); fn=fn if fn[1]>0 or (abs(fn[1])<.35 and fn[2]>0) else -fn
        col[(ed<.02)&(u>.12)&(u<.95)&(off<w)&((nr@fn)>.25)]=PINK
    nose=((q[...,0]/.036)**2+((q[...,2]+.030)/.024)**2<1)&(q[...,1]>.2)&onh; col[nose]=(196,120,112)
    mo=(np.abs(q[...,0])<.007)&(q[...,2]<-.045)&(q[...,2]>-.085)&(q[...,1]>.2)&onh; col[mo]=(150,100,80)
    col[ta<np.minimum(f,ey)+.002]=CREAM; ek=ey<np.minimum(f,ta)+.004; col[ek]=INK
    if P.get('nap') or o.get('blink'):
        for s in (1,-1):
            ex=q[...,0]-.155*s; arc=q[...,2]-(.028-4.2*ex**2*-1 if False else .012+3.2*ex**2); col[(np.abs(ex)<.055)&(np.abs(arc)<.0105)&(q[...,1]>.05)&onh]=INK
    img=np.dstack([np.clip(col,0,255),hit*255.]).astype('uint8'); im=Image.fromarray(img,'RGBA')
    if ek.any():                                                             # eye shine, same side on both eyes
        dr=ImageDraw.Draw(im); sv=(V(1,0,0)@M.T,)
        for s in (1,-1):
            c=(h+V(.168*s,.196,.030))+V(0,.03,0); w=M.T@c; sx=(w[0]/SC+1)/2*n; sy=(1-((w@cu)-.62)/SC)/2*n
            k=int(sx),int(sy)
            if 0<=k[0]<n and 0<=k[1]<n and ek[k[1],k[0]]: rr=SS*1.7; dr.ellipse((sx-rr*1.5,sy-rr*2,sx+rr*.5,sy),fill=(255,255,255,255))
    al=im.split()[3]; rim=al
    for _ in range(3): rim=rim.filter(ImageFilter.MaxFilter(7))
    rim=rim.filter(ImageFilter.GaussianBlur(SS*.9)).point(lambda v:255 if v>118 else 0)
    base=Image.new('RGBA',im.size,(0,0,0,0)); air={'fly':.62,'push':.8,'land':.8}.get(pose,1.)
    sd=Image.new('L',im.size,0); dy=(1-(0-.62)/SC)/2*n; ln=abs(np.sin(a)); w0=n*(.20+.09*ln)*air; ImageDraw.Draw(sd).ellipse((n/2-w0,dy-n*.055*air,n/2+w0,dy+n*.06*air),fill=int(80*air)); sd=sd.filter(ImageFilter.GaussianBlur(SS*3.2))
    base.paste((70,62,92,255),(0,0),sd); w=Image.new('RGBA',im.size,(255,250,240,255)); base=Image.composite(Image.alpha_composite(base,Image.composite(w,Image.new('RGBA',im.size,(0,0,0,0)),rim)),base,rim); base.alpha_composite(im)
    return base.resize((N,N),Image.LANCZOS)
J=[]
for y in (0,45,90,135,180): J+=[(f'run{y}_{k}',a,y,{}) for k,a in enumerate(('gather','push','fly','land'))]
J+=[('idle0','stand',-35,{}),('idle1','stand',-35,dict(breath=.012,hz=.008)),('blink','stand',-35,dict(blink=1)),('twitch','stand',-35,dict(twitch=.10)),('sniff0','sniff',-30,{}),('sniff1','sniff',-30,dict(hz=.025)),('groom0','groom',-25,{}),('groom1','groom',-25,dict(hz=-.045,blink=1)),
 ('up0','up',-25,{}),('up1','up',-25,dict(twitch=.10)),('up2','up',-25,dict(blink=1)),('loaf0','loaf',-35,{}),('loaf1','loaf',-35,dict(breath=.022,hz=.010))]
def job(j): im=render(j[1],j[2],**j[3]); im.save(f'frames/{j[0]}.png'); return j[0]
if __name__=='__main__':
    from multiprocessing import Pool
    os.makedirs('frames',exist_ok=True); print(len(Pool(16).map(job,J)))
    S=Image.new('RGBA',(9*132,4*132),(168,205,220,255))
    for i,j in enumerate(J): S.alpha_composite(Image.open(f'frames/{j[0]}.png'),((i%9)*132,(i//9)*132))
    S.save('sheet.png')
