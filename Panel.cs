using System;using System.Drawing;using System.Drawing.Drawing2D;using System.Windows.Forms;
// The settings window. Pet does the work; this only shows and changes its settings.
static class Look{public static readonly Color Bg=Color.FromArgb(252,246,237),Ink=Color.FromArgb(66,47,37),Soft=Color.FromArgb(122,98,83),Fur=Color.FromArgb(168,106,66),Line=Color.FromArgb(232,218,202),Sky=Color.FromArgb(196,221,214),Off=Color.FromArgb(205,190,176);
 public static Font F(float px,double k,bool b){return new Font(b?"Segoe UI Semibold":"Segoe UI",(float)(px*k),GraphicsUnit.Pixel);}
 public static GraphicsPath Round(RectangleF r,float d){var p=new GraphicsPath();p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.X,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;}}
class Toggle:CheckBox{public double K=1;public Toggle(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);AutoSize=false;Cursor=Cursors.Hand;}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;g.Clear(Look.Bg);g.SmoothingMode=SmoothingMode.AntiAlias;float w=(float)(46*K),h=(float)(26*K),x=Width-w-(float)(2*K),y=(Height-h)/2;
  TextRenderer.DrawText(g,Text,Font,new Rectangle(0,0,(int)x,Height),Look.Ink,TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.NoPadding);
  using(var p=Look.Round(new RectangleF(x,y,w,h),h-.5f))using(var b=new SolidBrush(Checked?Look.Fur:Look.Off))g.FillPath(b,p);float d=h-(float)(6*K);g.FillEllipse(Brushes.White,Checked?x+w-d-(float)(3*K):x+(float)(3*K),y+(float)(3*K),d,d);
  if(Focused&&ShowFocusCues)using(var p=Look.Round(new RectangleF(x-(float)(3*K),y-(float)(3*K),w+(float)(5*K),h+(float)(6*K)),h))using(var q=new Pen(Look.Ink,(float)(1.5*K)))g.DrawPath(q,p);}}
class Slide:Control{public double K=1,Min,Max,Step=.05;double v;public Func<double,string> Say;public event EventHandler Changed;
 public Slide(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.Selectable,true);TabStop=true;Cursor=Cursors.Hand;AccessibleRole=AccessibleRole.Slider;}
 public double Value{get{return v;}set{double n=Math.Max(Min,Math.Min(Max,Math.Round(value/Step)*Step));if(Math.Abs(n-v)<1e-6)return;v=n;Invalidate();if(Changed!=null)Changed(this,EventArgs.Empty);}}
 float R{get{return(float)(10*K);}}void At(int x){Value=Min+(Max-Min)*Math.Max(0,Math.Min(1,(x-R)/(Width-2*R)));}
 protected override void OnMouseDown(MouseEventArgs e){Focus();if(e.Button==MouseButtons.Left)At(e.X);base.OnMouseDown(e);}protected override void OnMouseMove(MouseEventArgs e){if(e.Button==MouseButtons.Left)At(e.X);base.OnMouseMove(e);}
 protected override void OnMouseWheel(MouseEventArgs e){Value+=Math.Sign(e.Delta)*Step;}
 protected override bool IsInputKey(Keys k){return k==Keys.Left||k==Keys.Right||k==Keys.Up||k==Keys.Down||base.IsInputKey(k);}
 protected override void OnKeyDown(KeyEventArgs e){if(e.KeyCode==Keys.Left||e.KeyCode==Keys.Down)Value-=Step;if(e.KeyCode==Keys.Right||e.KeyCode==Keys.Up)Value+=Step;base.OnKeyDown(e);}
 protected override void OnGotFocus(EventArgs e){Invalidate();base.OnGotFocus(e);}protected override void OnLostFocus(EventArgs e){Invalidate();base.OnLostFocus(e);}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;g.Clear(Look.Bg);g.SmoothingMode=SmoothingMode.AntiAlias;int top=(int)(24*K);var tr=new Rectangle(0,0,Width,top);
  TextRenderer.DrawText(g,Text,Font,tr,Look.Ink,TextFormatFlags.Left|TextFormatFlags.NoPadding|TextFormatFlags.VerticalCenter);if(Say!=null)TextRenderer.DrawText(g,Say(v),Font,tr,Look.Soft,TextFormatFlags.Right|TextFormatFlags.NoPadding|TextFormatFlags.VerticalCenter);
  float cy=top+(float)(16*K),x=R+(float)((v-Min)/(Max-Min))*(Width-2*R),t=(float)(5*K);using(var p=new Pen(Look.Line,t))using(var q=new Pen(Look.Fur,t)){p.StartCap=p.EndCap=q.StartCap=q.EndCap=LineCap.Round;g.DrawLine(p,R,cy,Width-R,cy);if(x>R+1)g.DrawLine(q,R,cy,x,cy);}
  using(var b=new SolidBrush(Look.Fur))g.FillEllipse(b,x-R*.92f,cy-R*.92f,R*1.84f,R*1.84f);using(var b=new SolidBrush(Look.Bg))g.FillEllipse(b,x-R*.4f,cy-R*.4f,R*.8f,R*.8f);if(Focused)using(var q=new Pen(Look.Ink,(float)(1.5*K)))g.DrawEllipse(q,x-R*.98f,cy-R*.98f,R*1.96f,R*1.96f);}}
// Minimize and close, drawn to match the scene behind them.
class CapButton:Button{public double K=1;public bool Close;bool hot,down;public CapButton(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);TabStop=false;}
 protected override void OnMouseEnter(EventArgs e){hot=true;Invalidate();base.OnMouseEnter(e);}protected override void OnMouseLeave(EventArgs e){hot=down=false;Invalidate();base.OnMouseLeave(e);}protected override void OnMouseDown(MouseEventArgs e){down=true;Invalidate();base.OnMouseDown(e);}protected override void OnMouseUp(MouseEventArgs e){down=false;Invalidate();base.OnMouseUp(e);}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;g.Clear(Look.Sky);g.SmoothingMode=SmoothingMode.AntiAlias;if(hot){float m=(float)(2*K);using(var p=Look.Round(new RectangleF(m,m,Width-2*m-1,Height-2*m-1),(float)(12*K)))using(var b=new SolidBrush(Close?(down?Color.FromArgb(139,84,50):Look.Fur):Color.FromArgb(down?70:42,Look.Ink)))g.FillPath(b,p);}
  float cx=Width/2f,cy=Height/2f,r=(float)(5*K);using(var q=new Pen(hot&&Close?Color.White:Look.Ink,(float)(1.7*K))){q.StartCap=q.EndCap=LineCap.Round;if(Close){g.DrawLine(q,cx-r,cy-r,cx+r,cy+r);g.DrawLine(q,cx+r,cy-r,cx-r,cy+r);}else g.DrawLine(q,cx-r,cy,cx+r,cy);}}}
class Panel2:Form{
 [System.Runtime.InteropServices.DllImport("dwmapi.dll")]static extern int DwmSetWindowAttribute(IntPtr h,int a,ref int v,int n);
 // No Windows title bar, but keep what it gave us: taskbar minimize, a shadow, and rounded corners on Windows 11.
 protected override CreateParams CreateParams{get{var c=base.CreateParams;c.Style|=0x20000|0x80000;c.ClassStyle|=0x20000;return c;}}
 protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);try{int v=2;DwmSetWindowAttribute(Handle,33,ref v,4);v=Look.Off.R|Look.Off.G<<8|Look.Off.B<<16;DwmSetWindowAttribute(Handle,34,ref v,4);}catch{}}
 // The scene is the handle for moving the window.
 protected override void WndProc(ref Message m){base.WndProc(ref m);if(m.Msg==0x84&&(int)m.Result==1){int l=m.LParam.ToInt32();if(stage.Contains(PointToClient(new Point((short)(l&0xFFFF),(short)(l>>16)))))m.Result=(IntPtr)2;}}
 readonly Pet pet;readonly double k;readonly Timer t=new Timer();readonly System.Diagnostics.Stopwatch w=System.Diagnostics.Stopwatch.StartNew();Toggle on,dot,games,start;Slide size,speed;Rectangle stage;bool fill;Brain show=new Brain();double last;
 int S(double v){return(int)Math.Round(v*k);}
 public Panel2(Pet p,double scale){pet=p;k=scale;Text="Bunny Cursor settings";AutoScaleMode=AutoScaleMode.None;FormBorderStyle=FormBorderStyle.None;MaximizeBox=false;BackColor=Look.Bg;ForeColor=Look.Ink;DoubleBuffered=true;StartPosition=FormStartPosition.CenterScreen;Icon=Pet.AppIcon();Font=Look.F(15,k,false);
  ClientSize=new Size(S(360),S(552));stage=new Rectangle(0,0,S(360),S(166));int x=S(24),wd=S(312),y=S(182);
  on=T("Show the bunny",x,ref y,wd,true);y+=S(4);
  size=L("Size",x,ref y,wd,.5,2.5,v=>v<.85?"Small":v<1.2?"Medium":v<1.6?"Large":"Extra large");speed=L("Speed",x,ref y,wd,.5,2,v=>v<.8?"Lazy":v<1.25?"Normal":v<1.6?"Quick":"Zoomies");y+=S(6);
  dot=T("Dot mouse pointer",x,ref y,wd,false);games=T("Hide during fullscreen games",x,ref y,wd,false);start=T("Start with Windows",x,ref y,wd,false);
  var q=new Button{Text="Quit",Bounds=new Rectangle(x,S(498),S(96),S(34)),FlatStyle=FlatStyle.Flat,BackColor=Look.Bg,ForeColor=Look.Ink,Font=Font,Cursor=Cursors.Hand};q.FlatAppearance.BorderColor=Look.Off;q.FlatAppearance.MouseOverBackColor=Look.Line;q.Click+=delegate{pet.Close();};Controls.Add(q);
  Cap("Close",S(320),true).Click+=delegate{Close();};Cap("Minimize",S(286),false).Click+=delegate{WindowState=FormWindowState.Minimized;};
  Sync();on.CheckedChanged+=delegate{if(!fill)pet.SetOn(on.Checked);};dot.CheckedChanged+=delegate{if(!fill)pet.SetDot(dot.Checked);};games.CheckedChanged+=delegate{if(!fill)pet.SetGames(games.Checked);};start.CheckedChanged+=delegate{if(!fill)pet.SetStart(start.Checked);};size.Changed+=delegate{if(!fill)pet.SetSize(size.Value);};speed.Changed+=delegate{if(!fill)pet.SetSpeed(speed.Value);};
  show.X=S(60);show.Y=S(118);t.Interval=33;t.Tick+=delegate{if(WindowState!=FormWindowState.Minimized)Invalidate(stage);};t.Start();}
 CapButton Cap(string s,int x,bool c){var b=new CapButton{K=k,Close=c,AccessibleName=s,Bounds=new Rectangle(x,S(6),S(34),S(30))};Controls.Add(b);return b;}
 Toggle T(string s,int x,ref int y,int wd,bool big){var c=new Toggle{K=k,Text=s,Bounds=new Rectangle(x,y,wd,S(36)),Font=big?Look.F(17,k,true):Font};Controls.Add(c);y+=S(big?40:38);return c;}
 Slide L(string s,int x,ref int y,int wd,double a,double b,Func<double,string> f){var c=new Slide{K=k,Text=s,AccessibleName=s,Min=a,Max=b,Say=f,Bounds=new Rectangle(x,y,wd,S(54)),Font=Font};Controls.Add(c);y+=S(60);return c;}
 public void Sync(){fill=true;on.Checked=pet.On;dot.Checked=pet.WantDot;games.Checked=pet.Games;start.Checked=pet.Starts;size.Value=pet.SizeV;speed.Value=pet.SpeedV;fill=false;}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;using(var b=new SolidBrush(Look.Sky))g.FillRectangle(b,stage);double now=w.Elapsed.TotalSeconds,dt=Math.Min(.06,now-last);last=now;Stage(g,now,dt);TextRenderer.DrawText(g,"Bunny Cursor",Font,new Rectangle(S(24),S(6),S(200),S(30)),Look.Ink,TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.NoPadding);}
 // A little loop: the bunny chases a dot across the strip, waits with it, then chases it back.
 void Stage(Graphics g,double now,double dt){double c=now%18,u=c<9?1:0;double mx=S(70)+u*S(180),my=S(112);int px=S(104);double s=px/96.0;if(!pet.On){show.Step(mx,my,s,0);var f0=Art.Get("loaf0",false,px);g.DrawImageUnscaled(f0,stage.Width/2-px/2,S(118)-(int)(px*.77));return;}
  show.Speed=pet.SpeedV;show.Step(mx,my,s,dt);var f=Art.Compose(show,px);g.DrawImageUnscaled(f??Art.Get(show.Frame,show.Flip,px),(int)(show.X-px*.5),(int)(show.Y-px*.77));if(f!=null)f.Dispose();int n=S(34);using(var d=Art.Dot(n))g.DrawImageUnscaled(d,(int)mx-n/2,(int)my-n/2);}
 public void Pose(double secs){for(double a=0;a<secs;a+=.02)show.Step(S(250),S(112),S(104)/96.0,.02);}
 protected override void OnFormClosed(FormClosedEventArgs e){t.Stop();base.OnFormClosed(e);}
}
