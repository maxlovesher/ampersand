using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Threading;
using System.Runtime.InteropServices;
using System.Diagnostics;
using Forms=System.Windows.Forms;
class Host:Window {
 [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h,int id,uint modifiers,uint key);
 [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h,int id);
 static string file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AmpersandPlay","pet.xml");
 public Pet p; public bool FirstRun;
 public Motion m;
 public Stage stage=new Stage();
 DispatcherTimer timer=new DispatcherTimer();
 Stopwatch clock=Stopwatch.StartNew();
 double last,nextIdle=9,nextSave=25,nextHover;
 Point prev;
 PanelWindow panel;
 Forms.NotifyIcon tray;
 bool hot;
 double scale;
 public Host(){
  bool fresh=FirstRun=!File.Exists(file);
  p=new Pet(Save.Load(file));m=new Motion(p);
  Title="Ampersand Play";WindowStyle=WindowStyle.None;AllowsTransparency=true;Background=Brushes.Transparent;
  ResizeMode=ResizeMode.NoResize;ShowInTaskbar=false;Topmost=true;Content=stage;
  Bounds();m.X=m.Right-100;m.Y=m.Floor;Place();
  ContextMenu=new ContextMenu();
  Menu("Play & care",Open);Menu("Pet",()=>p.Stroke(0));Menu("Nap / wake",Sleep);
  Menu("Random outfit",()=>Closet.Wear(p,p.R.Next(19)));Menu("Pause & hide",Toggle);Menu("Exit",Close);
  MouseLeftButtonDown+=(o,e)=>{m.Press(CursorPoint(),e.ClickCount==2);if(m.Down)CaptureMouse();};
  MouseMove+=(o,e)=>{
   Point q=CursorPoint();double z=(q.Y-m.Y)/(155*scale);
   if(m.Down)m.Move(q,z);
   else if(!p.Asleep && m.Chase==0 && p.Now>nextHover && (q-prev).Length>1 && (q-prev).Length<14){
    hover+=(q-prev).Length;
    if(hover>55){p.Stroke(z<.52?0:z>.76?2:1);nextHover=p.Now+2;hover=0;}
   }
   prev=q;
  };
  MouseLeftButtonUp+=(o,e)=>{m.Release();ReleaseMouseCapture();};
  LostMouseCapture+=(o,e)=>m.Release();
  AllowDrop=true;
  DragOver+=(o,e)=>{if(e.Data.GetDataPresent("AmpersandSnack")){feedingUntil=p.Now+.4;e.Effects=DragDropEffects.Copy;e.Handled=true;}};
  Drop+=(o,e)=>{int id;var q=e.GetPosition(stage);
   if(int.TryParse(e.Data.GetData("AmpersandSnack") as string,out id)&&id>=0&&id<14 && Math.Abs(q.X-130)<45 && Math.Abs(q.Y-199)<37)Kitchen.Feed(p,id);
  };
  p.Changed+=()=>{if(p.S.Sound&&!p.S.Quiet)System.Media.SystemSounds.Asterisk.Play();};
  Loaded+=(o,e)=>{
   var src=(HwndSource)PresentationSource.FromVisual(this);
   src.AddHook(Shortcut);hot=RegisterHotKey(src.Handle,321,0x4003,0x50);
   tray=new Forms.NotifyIcon{Icon=System.Drawing.SystemIcons.Application,Text="Ampersand Play",Visible=true,ContextMenu=new Forms.ContextMenu()};
   tray.ContextMenu.MenuItems.Add("Play & care",(a,b)=>Open());
   tray.ContextMenu.MenuItems.Add(hot?"Pause / resume   Ctrl+Alt+P":"Pause / resume", (a,b)=>Toggle());
   tray.ContextMenu.MenuItems.Add("Exit",(a,b)=>Close());tray.DoubleClick+=(a,b)=>Toggle();
   p.React(1,Mood.Happy,fresh?"Hi! Pick my personality.":"Welcome back, human.",7);
   timer.Interval=TimeSpan.FromMilliseconds(25);timer.Tick+=(a,b)=>Step();last=clock.Elapsed.TotalSeconds;timer.Start();
   if(fresh)Open();
  };
  Closed+=(o,e)=>{timer.Stop();if(hot)UnregisterHotKey(new WindowInteropHelper(this).Handle,321);
   Persist();if(tray!=null)tray.Dispose();Application.Current.Shutdown();};
 }
 double hover,feedingUntil,refreshAt;
 public void Sleep(){if(p.Asleep){p.Touch();p.React(6,Mood.Happy,"I'm up!",5);}else p.Nap();}
 void Persist(){try{p.S.Write(file);}catch(Exception){if(tray!=null&&tray.Visible)tray.Text="Ampersand • unable to save progress";}}
 void Menu(string name,Action a){var item=new MenuItem{Header=name};item.Click+=(o,e)=>a();ContextMenu.Items.Add(item);}
 void Open(){
  if(!IsVisible)Toggle();
  if(panel==null){panel=new PanelWindow(this);panel.Closed+=(o,e)=>panel=null;}
  panel.Show();panel.Activate();
 }
 void Toggle(){
  if(IsVisible){timer.Stop();m.Stop();ReleaseMouseCapture();if(panel!=null)panel.Hide();Hide();Persist();}
  else{Show();last=clock.Elapsed.TotalSeconds;m.Air=m.Y<m.Floor;timer.Start();}
 }
 IntPtr Shortcut(IntPtr hwnd,int msg,IntPtr id,IntPtr l,ref bool handled){
  if(msg==786 && id.ToInt32()==321){Toggle();handled=true;}return IntPtr.Zero;
 }
 Point CursorPoint(){var pt=Forms.Cursor.Position;return PresentationSource.FromVisual(this).CompositionTarget.TransformFromDevice.Transform(new Point(pt.X,pt.Y));}
 void Bounds(){
  Rect r=SystemParameters.WorkArea;
  scale=p.S.Scale/100.0;Width=260*scale;Height=245*scale;stage.LayoutTransform=new ScaleTransform(scale,scale);
  m.Left=r.Left-40*scale;m.Right=r.Right-210*scale;m.Top=r.Top+90*scale;m.Floor=r.Bottom-155*scale;
 }
 void Place(){Left=m.X;Top=m.Y-90*scale;}
 void Step(){
  double now=clock.Elapsed.TotalSeconds,dt=Math.Min(.08,now-last);last=now;
  if(scale!=p.S.Scale/100.0){Bounds();m.Clamp();if(!m.Air)m.Y=m.Floor;}
  Point q=CursorPoint();
  if(!ContextMenu.IsOpen){
   p.Tick(dt);
   if(panel!=null && panel.IsVisible && p.Now>=refreshAt){panel.Refresh();refreshAt=p.Now+.45;}
   if(m.Down || m.Air || (feedingUntil<p.Now && !(panel!=null && panel.IsVisible && panel.Feeding)))m.Tick(dt,q,260*scale);
   if(p.Now>nextIdle && p.Rank==0 && !m.Down&&!m.Air&&!p.Asleep&&m.Chase==0){
    nextIdle=p.Now+42-10*p.S.Chaos;
    if(!p.S.Quiet)Idle();
   }
  }
  Place();stage.Draw(p,m,new Point((q.X-m.X)/scale,(q.Y-Top)/scale));
  timer.Interval=TimeSpan.FromMilliseconds(m.Down||m.Air||m.Chase>0?16:p.S.Reduced?125:m.Walk==0&&p.Rank==0?70:33);
  if(p.Now>nextSave){nextSave=p.Now+25;Persist();if(panel!=null)panel.Refresh();}
 }
 void Idle(){
  int i=Array.IndexOf(Closet.Names,p.S.Suit);
  if(p.N[1]<20 || (p.Now-p.LastTouch>50 && p.R.Next(p.Type==4?2:9)==0)){p.Nap();return;}
  if(p.S.Chaos==0)return;
  if(p.S.Chaos==3 && p.R.Next(3)==0){
   int j=p.R.Next(4);p.React(1,Mood.Crisis,new[]{"PET.EXE needs a snack","Justice for Ampersand!","Clone invasion!","I have fainted."}[j],j==3?6:0,new[]{"⚠","🪧","🐾","💫"}[j]);return;
  }
  if(i>0 && p.R.Next(2)==0)p.React(1,Mood.Smug,Closet.Script[i],i==1?1:0,Closet.Prop[i]);
  else p.React(1,p.Face,p.N[0]>75?"Snack break?|Where's the bowl?":p.Voice+"|Is this a simulation?|I saw that.|Anyone home?",p.R.Next(2)==0?5:0);
 }
 [STAThread] static int Main(string[] args){
  var app=new Application();
  if(args.Length>0 && args[0]=="--test")return Tests.Run();
  app.Run(new Host());return 0;
 }
}
