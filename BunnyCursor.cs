using System;using System.Collections.Generic;using System.Drawing;using System.Drawing.Drawing2D;using System.Drawing.Imaging;using System.IO;using System.Reflection;using System.Runtime.InteropServices;using System.Threading;using System.Windows.Forms;
[assembly: AssemblyTitle("Bunny Cursor")][assembly: AssemblyProduct("Bunny Cursor")][assembly: AssemblyVersion("1.2.0.0")]
static class N{
 [StructLayout(LayoutKind.Sequential)]public struct PT{public int X,Y;public PT(int x,int y){X=x;Y=y;}}
 [StructLayout(LayoutKind.Sequential)]public struct SZ{public int W,H;}
 [StructLayout(LayoutKind.Sequential)]public struct RC{public int L,T,R,B;}
 [StructLayout(LayoutKind.Sequential,Pack=1)]public struct BF{public byte Op,Fl,Al,Fm;}
 [StructLayout(LayoutKind.Sequential)]public struct II{public bool Icon;public int X,Y;public IntPtr Mask,Color;}
 [DllImport("user32.dll")]public static extern bool UpdateLayeredWindow(IntPtr h,IntPtr dst,ref PT p,ref SZ s,IntPtr src,ref PT sp,int key,ref BF b,int f);
 [DllImport("user32.dll")]public static extern IntPtr GetDC(IntPtr h);[DllImport("user32.dll")]public static extern int ReleaseDC(IntPtr h,IntPtr d);
 [DllImport("gdi32.dll")]public static extern IntPtr CreateCompatibleDC(IntPtr d);[DllImport("gdi32.dll")]public static extern bool DeleteDC(IntPtr d);[DllImport("gdi32.dll")]public static extern IntPtr SelectObject(IntPtr d,IntPtr o);[DllImport("gdi32.dll")]public static extern bool DeleteObject(IntPtr o);
 [DllImport("user32.dll")]public static extern bool GetCursorPos(out PT p);[DllImport("user32.dll")]public static extern bool SetProcessDPIAware();[DllImport("user32.dll")]public static extern bool SetProcessDpiAwarenessContext(IntPtr v);
 [DllImport("user32.dll")]public static extern IntPtr GetForegroundWindow();[DllImport("user32.dll")]public static extern bool GetWindowRect(IntPtr h,out RC r);[DllImport("user32.dll",CharSet=CharSet.Unicode)]public static extern int GetClassName(IntPtr h,System.Text.StringBuilder s,int n);
 [DllImport("user32.dll")]public static extern bool SetWindowPos(IntPtr h,IntPtr a,int x,int y,int w,int t,uint f);[DllImport("user32.dll")]public static extern IntPtr CreateIconIndirect(ref II i);[DllImport("user32.dll")]public static extern bool SetSystemCursor(IntPtr c,uint id);[DllImport("user32.dll")]public static extern bool SystemParametersInfo(uint a,uint b,IntPtr c,uint d);[DllImport("user32.dll")]public static extern bool DestroyIcon(IntPtr h);
 [DllImport("user32.dll")]public static extern bool IsZoomed(IntPtr h);[DllImport("user32.dll")]public static extern int GetWindowLong(IntPtr h,int i);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]public static extern int RegisterWindowMessage(string s);[DllImport("user32.dll",CharSet=CharSet.Unicode)]public static extern IntPtr FindWindow(string c,string t);[DllImport("user32.dll")]public static extern bool PostMessage(IntPtr h,int m,IntPtr w,IntPtr l);[DllImport("user32.dll")]public static extern bool AllowSetForegroundWindow(int p);[DllImport("user32.dll")]public static extern bool SetForegroundWindow(IntPtr h);
 public static readonly int WM_SHOW=RegisterWindowMessage("BunnyCursor.ShowSettings");
 [DllImport("shell32.dll")]public static extern int SHQueryUserNotificationState(out int s);
}
// Decides where the bunny is and what it is doing. No windows in here, so it can be tested on its own.
class Brain{
 public double X,Y,Speed=1;public string Frame="idle0";public bool Flip;public double Nap=-1;public bool Moving;double still,anim,vel;int seed=7;
 static readonly string[] D={"run90","run45","run0","run45","run90","run135","run180","run135"};static readonly bool[] M={false,false,false,true,true,true,false,false};
 public void Step(double mx,double my,double s,double dt){
  double tx=mx+34*s,ty=my-6*s,dx=tx-X,dy=ty-Y,d=Math.Sqrt(dx*dx+dy*dy);if(d>4000*s){X=tx;Y=ty;d=0;}
  if(!Moving&&d>34*s){Moving=true;anim=still>0.2?0:anim;}if(Moving&&d<3*s){Moving=false;still=0;vel=0;}
  if(Moving){double want=Math.Min(1150*s,Math.Max(150*s,d*4.2))*Speed;vel+=(want-vel)*Math.Min(1,dt*9);double m=Math.Min(d,vel*dt);X+=dx/d*m;Y+=dy/d*m;anim+=dt*(7+Math.Min(8,vel/(120*s)));int o=(int)Math.Round(Math.Atan2(dy,dx)/(Math.PI/4));o=((o%8)+8)%8;Frame=D[o]+"_"+((int)anim%4);Flip=M[o];Nap=-1;still=0;return;}
  still+=dt;Flip=false;Nap=-1;double t=still;
  if(t<1.6)Frame=t>1.1&&t<1.25?"blink":"idle0";
  else if(t<3.4)Frame=((int)(t*7)&1)==0?"sniff0":"sniff1";
  else if(t<5)Frame=t>4.2&&t<4.5?"twitch":((int)(t*1.6)&1)==0?"idle0":"idle1";
  else if(t<8)Frame=((int)(t*4)&1)==0?"groom0":"groom1";
  else if(t<13)Frame=t%2.3<.14?"up2":t%3.1>2.7?"up1":"up0";
  else if(t<14)Frame=t<13.6?"idle0":"blink";
  else{Frame=((int)((t-14)*.8)&1)==0?"loaf0":"loaf1";Nap=t-14;}
 }}
static class Art{
 static Dictionary<string,Bitmap> raw=new Dictionary<string,Bitmap>(),sc=new Dictionary<string,Bitmap>();
 static Bitmap Raw(string n){Bitmap b;if(!raw.TryGetValue(n,out b)){using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(n+".png"))using(var t=new Bitmap(s))b=new Bitmap(t);raw[n]=b;}return b;}
 public static Bitmap Get(string n,bool flip,int px){if(sc.Count>200){foreach(var v in sc.Values)v.Dispose();sc.Clear();}string k=n+(flip?"<":"")+px;Bitmap b;if(!sc.TryGetValue(k,out b)){b=new Bitmap(px,px,PixelFormat.Format32bppPArgb);using(var g=Graphics.FromImage(b)){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=PixelOffsetMode.HighQuality;g.DrawImage(Raw(n),new Rectangle(0,0,px,px),0,0,128,128,GraphicsUnit.Pixel);}if(flip)b.RotateFlip(RotateFlipType.RotateNoneFlipX);sc[k]=b;}return b;}
 public static Bitmap Compose(Brain b,int px){var f=Get(b.Frame,b.Flip,px);if(b.Nap<1)return null;var o=new Bitmap(px,px,PixelFormat.Format32bppPArgb);using(var g=Graphics.FromImage(o)){g.DrawImageUnscaled(f,0,0);g.SmoothingMode=SmoothingMode.AntiAlias;float u=px/128f;
  for(int i=0;i<3;i++){double t=(b.Nap*.42+i/3.0)%1;float x=(float)(80+t*13+Math.Sin(t*6)*2)*u,y=(float)(54-t*36)*u,z=(float)(4.5+t*4.5)*u;int a=(int)(255*Math.Min(1,Math.Min(t*5,(1-t)*2.6)));var p=new[]{new PointF(x,y),new PointF(x+z,y-z*.12f),new PointF(x+z*.1f,y+z*1.05f),new PointF(x+z*1.1f,y+z*.95f)};
   using(var w=new Pen(Color.FromArgb(a,255,250,240),4.4f*u))using(var q=new Pen(Color.FromArgb(a,74,54,44),1.7f*u)){w.LineJoin=q.LineJoin=LineJoin.Round;w.StartCap=w.EndCap=q.StartCap=q.EndCap=LineCap.Round;g.DrawLines(w,p);g.DrawLines(q,p);}}}return o;}
 public static Bitmap Dot(int n){var b=new Bitmap(n,n,PixelFormat.Format32bppArgb);using(var g=Graphics.FromImage(b)){g.SmoothingMode=SmoothingMode.AntiAlias;float c=n/2f,r=n*.23f;using(var w=new SolidBrush(Color.FromArgb(255,250,240)))g.FillEllipse(w,c-r*1.42f,c-r*1.42f,r*2.84f,r*2.84f);using(var k=new SolidBrush(Color.FromArgb(104,72,52)))g.FillEllipse(k,c-r,c-r,r*2,r*2);}return b;}
}
class Pet:Form{
 Brain b=new Brain();System.Windows.Forms.Timer t=new System.Windows.Forms.Timer();System.Diagnostics.Stopwatch w=System.Diagnostics.Stopwatch.StartNew();double last,top;bool dotOn,hid,wantDot=true,paused,games=true;double size=1,speed=1;Panel2 panel;NotifyIcon ni;MenuItem mShow;string cfg;string shown="";PT0 at;struct PT0{public int X,Y;}
 const string RUN=@"Software\Microsoft\Windows\CurrentVersion\Run";
 protected override CreateParams CreateParams{get{var c=base.CreateParams;c.ExStyle|=0x80000|0x20|0x80|0x8|0x8000000;return c;}}protected override bool ShowWithoutActivation{get{return true;}}
 double Dpi(){using(var g=Graphics.FromHwnd(IntPtr.Zero))return g.DpiX/96.0;}int Px(){return Math.Max(48,(int)(96*Dpi()*size));}
 public Pet(){FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;StartPosition=FormStartPosition.Manual;Location=new Point(-500,-500);Text="Bunny Cursor";
  cfg=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"BunnyCursor");Directory.CreateDirectory(cfg);cfg=Path.Combine(cfg,"settings.txt");try{foreach(var l in File.ReadAllLines(cfg)){if(l=="dot=0")wantDot=false;if(l=="games=0")games=false;if(l.StartsWith("speed="))speed=double.Parse(l.Substring(6),System.Globalization.CultureInfo.InvariantCulture);if(l.StartsWith("size="))size=double.Parse(l.Substring(5),System.Globalization.CultureInfo.InvariantCulture);}}catch{}size=Math.Max(.5,Math.Min(2.5,size));speed=Math.Max(.5,Math.Min(2,speed));b.Speed=speed;
  mShow=new MenuItem("Hide bunny",delegate{SetOn(paused);});
  ni=new NotifyIcon();ni.Text="Bunny Cursor";ni.Icon=AppIcon();var open=new MenuItem("Settings",delegate{OpenPanel();});open.DefaultItem=true;ni.ContextMenu=new ContextMenu(new[]{open,mShow,new MenuItem("-"),new MenuItem("Quit",delegate{Close();})});ni.MouseClick+=delegate(object o,MouseEventArgs e){if(e.Button==MouseButtons.Left)OpenPanel();};ni.Visible=true;
  N.PT c;N.GetCursorPos(out c);b.X=c.X+300;b.Y=c.Y+60;t.Interval=15;t.Tick+=Tick;t.Start();Microsoft.Win32.SystemEvents.SessionEnding+=delegate{Dot(false);};}
 void Save(){try{File.WriteAllLines(cfg,new[]{"dot="+(wantDot?1:0),"games="+(games?1:0),"speed="+speed.ToString(System.Globalization.CultureInfo.InvariantCulture),"size="+size.ToString(System.Globalization.CultureInfo.InvariantCulture)});}catch{}}
 public static Icon AppIcon(){return Icon.ExtractAssociatedIcon(Application.ExecutablePath);}
 public bool On{get{return !paused;}}public bool WantDot{get{return wantDot;}}public bool Games{get{return games;}}public double SizeV{get{return size;}}public double SpeedV{get{return speed;}}
 public bool Starts{get{using(var k=Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RUN))return k!=null&&k.GetValue("BunnyCursor")!=null;}}
 void Told(){top=-1;if(panel!=null)panel.Sync();}
 public void SetOn(bool v){paused=!v;mShow.Text=v?"Hide bunny":"Show bunny";t.Interval=15;Told();}public void SetDot(bool v){wantDot=v;Save();Told();}public void SetGames(bool v){games=v;Save();Told();}
 public void SetSize(double v){size=v;shown="";Save();}public void SetSpeed(double v){speed=v;b.Speed=v;Save();}
 public void SetStart(bool v){using(var k=Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RUN)){if(v)k.SetValue("BunnyCursor","\""+Application.ExecutablePath+"\" --quiet");else k.DeleteValue("BunnyCursor",false);}Told();}
 public void OpenPanel(){if(panel==null){panel=new Panel2(this,Dpi());panel.FormClosed+=delegate{panel=null;};panel.Show();}if(panel.WindowState==FormWindowState.Minimized)panel.WindowState=FormWindowState.Normal;panel.Activate();N.SetForegroundWindow(panel.Handle);}
 protected override void WndProc(ref Message m){if(m.Msg==N.WM_SHOW&&N.WM_SHOW!=0){OpenPanel();return;}base.WndProc(ref m);}
 public Panel2 Shot(double k){return new Panel2(this,k);}
 public void Dot(bool on){if(on==dotOn)return;dotOn=on;if(!on){N.SystemParametersInfo(0x57,0,IntPtr.Zero,0);return;}int n=(int)(32*Dpi());using(var d=Art.Dot(n)){IntPtr ic=d.GetHicon();var i=new N.II();i.Icon=false;i.X=i.Y=n/2;i.Color=d.GetHbitmap(Color.FromArgb(0));using(var m=new Bitmap(n,n,PixelFormat.Format1bppIndexed)){i.Mask=m.GetHbitmap();IntPtr c=N.CreateIconIndirect(ref i);if(c!=IntPtr.Zero)N.SetSystemCursor(c,32512);else dotOn=false;}N.DeleteObject(i.Color);N.DeleteObject(i.Mask);N.DestroyIcon(ic);}}
 // True when a game, video or slideshow owns the whole screen. The bunny gets out of the way.
 bool Busy(){int s;if(N.SHQueryUserNotificationState(out s)==0&&(s==3||s==4))return true;IntPtr h=N.GetForegroundWindow();if(h==IntPtr.Zero||h==Handle)return false;var c=new System.Text.StringBuilder(64);N.GetClassName(h,c,64);string k=c.ToString();if(k=="Progman"||k=="WorkerW"||k=="Shell_TrayWnd"||k.StartsWith("Windows.UI.Core")||k=="XamlExplorerHostIslandWindow"||k=="ForegroundStaging")return false;if(N.IsZoomed(h)&&(N.GetWindowLong(h,-16)&0xC00000)==0xC00000)return false;N.RC r;if(!N.GetWindowRect(h,out r))return false;var m=Screen.FromHandle(h).Bounds;return r.L<=m.Left&&r.T<=m.Top&&r.R>=m.Right&&r.B>=m.Bottom;}
 void Tick(object o,EventArgs e){double now=w.Elapsed.TotalSeconds,dt=Math.Min(.06,now-last);last=now;if(now-top>.5){top=now;bool q=paused||(games&&Busy());if(q!=hid){hid=q;Visible=!q;shown="";}if(!hid)N.SetWindowPos(Handle,new IntPtr(-1),0,0,0,0,0x13);Dot(wantDot&&!hid);}
  if(hid){t.Interval=250;return;}N.PT c;if(!N.GetCursorPos(out c))return;int px=Px();double s=px/96.0;b.Step(c.X,c.Y,s,t.Interval>50?t.Interval/1000.0:dt);t.Interval=b.Moving?15:b.Nap>=1?66:33;Draw(px);}
 void Draw(int px){int x=(int)(b.X-px*.5),y=(int)(b.Y-px*.77);string k=b.Frame+b.Flip+px;if(k==shown&&x==at.X&&y==at.Y&&b.Nap<1)return;var z=Art.Compose(b,px);Paint2(z??Art.Get(b.Frame,b.Flip,px),x,y);if(z!=null)z.Dispose();shown=k;at.X=x;at.Y=y;}
 void Paint2(Bitmap f,int x,int y){IntPtr s=N.GetDC(IntPtr.Zero),m=N.CreateCompatibleDC(s),h=f.GetHbitmap(Color.FromArgb(0)),o=N.SelectObject(m,h);try{var z=new N.SZ{W=f.Width,H=f.Height};var p=new N.PT(x,y);var q=new N.PT(0,0);var bf=new N.BF{Al=255,Fm=1};N.UpdateLayeredWindow(Handle,s,ref p,ref z,m,ref q,0,ref bf,2);}finally{N.SelectObject(m,o);N.DeleteObject(h);N.DeleteDC(m);N.ReleaseDC(IntPtr.Zero,s);}}
 protected override void OnFormClosed(FormClosedEventArgs e){t.Stop();Dot(false);ni.Visible=false;ni.Dispose();base.OnFormClosed(e);}
}
static class P{
 static void Test(string outp){var b=new Brain();b.X=80;b.Y=200;double mx=80,my=200;var S=new Bitmap(1200,900);using(var g=Graphics.FromImage(S)){g.Clear(Color.FromArgb(168,205,220));var d=Art.Dot(32);int n=0;double t=0;var log=new List<string>();
   while(t<30&&n<48){if(t<1)mx=80+t*700;else if(t<2)my=200+(t-1)*500;else if(t<3)mx=780-(t-2)*600;else if(t<4){my=700-(t-3)*600;mx=180+(t-3)*300;}b.Step(mx,my,1,.0166);t+=.0166;double gap=t<5.2?.17:1.1;if(t>=n*0+NextAt){NextAt=t+gap;int cx=(n%8)*150,cy=(n/8)*150;var f=Art.Compose(b,96);g.DrawImageUnscaled(f??Art.Get(b.Frame,b.Flip,96),cx+27,cy+27);g.DrawImageUnscaled(d,cx+(int)(75+Math.Max(-70,Math.Min(70,mx-b.X)))-16,cy+(int)(101+Math.Max(-95,Math.Min(40,my-b.Y)))-16);g.DrawString(t.ToString("0.0")+" "+b.Frame+(b.Flip?" L":""),SystemFonts.DefaultFont,Brushes.Black,cx+4,cy+4);log.Add(b.Frame);n++;}}}S.Save(outp);Console.WriteLine("ok");}static double NextAt=0;
 [STAThread]static void Main(string[] a){if(a.Length>1&&a[0]=="--selftest"){Test(a[1]);return;}if(a.Length>1&&a[0]=="--panelshot"){N.SetProcessDpiAwarenessContext(new IntPtr(-4));using(var p0=new Pet())foreach(double k in new[]{1.0,2.0}){var f=p0.Shot(k);f.CreateControl();f.Pose(k<2?.25:9);f.Location=new Point(-9000,-9000);f.StartPosition=FormStartPosition.Manual;f.Show();Application.DoEvents();using(var b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,new Rectangle(0,0,f.Width,f.Height));b.Save(a[1]+k+".png");}f.Close();}return;}bool one;using(var m=new Mutex(true,"BunnyCursorApp",out one)){if(!one){IntPtr h=N.FindWindow(null,"Bunny Cursor");N.AllowSetForegroundWindow(-1);if(h!=IntPtr.Zero)N.PostMessage(h,N.WM_SHOW,IntPtr.Zero,IntPtr.Zero);return;}try{if(!N.SetProcessDpiAwarenessContext(new IntPtr(-4)))N.SetProcessDPIAware();}catch{N.SetProcessDPIAware();}Application.EnableVisualStyles();Pet p=null;AppDomain.CurrentDomain.UnhandledException+=delegate{N.SystemParametersInfo(0x57,0,IntPtr.Zero,0);};Application.ThreadException+=delegate{if(p!=null)p.Dot(false);Application.Exit();};p=new Pet();if(!(a.Length>0&&a[0]=="--quiet"))p.Shown+=delegate{p.OpenPanel();};Application.Run(p);N.SystemParametersInfo(0x57,0,IntPtr.Zero,0);}}
}
