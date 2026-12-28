from PIL import Image,ImageDraw
b=Image.open('frames/up0.png').convert('RGBA');b=b.crop(b.getbbox())
def one(n):
    S=512;im=Image.new('RGBA',(S,S));d=ImageDraw.Draw(im);d.ellipse((8,8,S-8,S-8),fill=(196,221,214,255));h=int(S*.86);w=int(b.width*h/b.height);c=b.resize((w,h),Image.LANCZOS);im.alpha_composite(c,((S-w)//2,int(S*.09)));return im.resize((n,n),Image.LANCZOS)
z=[256,64,48,40,32,24,20,16];ims=[one(n) for n in z];ims[0].save('bunny.ico',sizes=[(n,n) for n in z],append_images=ims[1:]);ims[0].save('icon.png')
