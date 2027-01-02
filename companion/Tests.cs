using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
class Tests {
 static int count;
 static void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;}
 public static int Run(){
  string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".xml");
  try{
   Pet p=new Pet(new Save()); Motion m=new Motion(p){Floor=600,Right=900,X=200,Y=600};
   Point q=new Point(300,650);
   m.Press(q,false);m.Release();Check(p.Face==Mood.Annoyed,"click");
   m.Press(q,true);m.Release();Check(p.Face==Mood.Shocked,"double");
   p.Click(false);p.Click(false);Check(p.Face==Mood.Furious,"repeat");
   p.Nap();p.Click(false);Check(!p.Asleep && p.Face==Mood.Angry,"wake");
   for(int i=0;i<3;i++){double n=p.N[3];p.Stroke(i);Check(p.N[3]>n,"stroke");}
   m.Press(q,false);p.Tick(.7);m.Release();Check(p.Line==p.Voice,"hold");
   m.Press(q,false);
   for(int j=0;j<12;j++){p.Tick(.03);m.Move(new Point(300+(j%2)*90,510),.5);}
   Check(m.Drag && p.Face==Mood.Dizzy,"shake");
   p.React(1,Mood.Sad,"low");Check(p.Face==Mood.Dizzy,"priority");
   m.Release();Check(m.Air,"throw");
   for(int i=0;i<350;i++){p.Tick(.016);m.Tick(.016,q,260);Check(m.X>=0&&m.X<=900&&m.Y<=600&&m.Y>=0,"bounds");}
   Check(!m.Air && m.Y==600,"rest");
   p.S.Thief=true;m.X=170;m.Y=600;m.Tick(.03,q,260);Check(m.Chase==1,"notice");
   for(int i=0;i<50;i++){p.Tick(.03);m.Tick(.03,q,260);}
   Check(m.Chase==3,"run");m.Press(q,false);Check(m.Chase==0,"release");
   Stage stage=new Stage();stage.Measure(new Size(260,245));stage.Arrange(new Rect(0,0,260,245));
   Action render=()=>{stage.Draw(p,m,q);stage.UpdateLayout();new RenderTargetBitmap(260,245,96,96,PixelFormats.Pbgra32).Render(stage);count++;};
   var host=new Host();host.p=new Pet(new Save());host.m=new Motion(host.p);var panel=new PanelWindow(host);panel.TestControls(Check);
   foreach(string page in new[]{"Care","Kitchen","Closet","Play","Settings"}){
    panel.Page(page);panel.Measure(new Size(435,630));panel.Arrange(new Rect(0,0,435,630));count++;
   }
   if(Environment.GetEnvironmentVariable("PLAY_PREVIEW")=="1"){
    p.Tick(5);p.Click(false);render();
    var shot=new RenderTargetBitmap(260,245,96,96,PixelFormats.Pbgra32);shot.Render(stage);
    var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(shot));using(var stream=File.Create("check.png"))png.Save(stream);
   }
   p.Sprite=0;p.Rank=2;p.Now=10;p.Line="";p.Effect="";p.Snack=-1;
   var board=new DrawingVisual();
   using(var dc=board.RenderOpen()){
    dc.DrawRectangle(Brushes.LavenderBlush,null,new Rect(0,0,800,600));
    foreach(Mood f in Enum.GetValues(typeof(Mood))){
     p.Face=f;render();int k=(int)f;
     dc.DrawImage(stage.cat.Source,new Rect(k%5*160-50,k/5*120-34,260,155));
    }
   }
   if(Environment.GetEnvironmentVariable("PLAY_PREVIEW")=="1"){
    var sheet=new RenderTargetBitmap(800,600,96,96,PixelFormats.Pbgra32);sheet.Render(board);
    var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(sheet));using(var stream=File.Create("expressions.png"))enc.Save(stream);
   }
   var faces=new Expressions(stage.frames[0]);
   foreach(Mood f in Enum.GetValues(typeof(Mood)))for(int blink=0;blink<3;blink++)for(int gaze=-1;gaze<=1;gaze++)
    Check(faces.Frame(f,gaze,-1,blink,false,true).IsFrozen,"face frame");
   for(int i=0;i<8;i++){p.Sprite=i;render();}
   foreach(string type in Pet.Types){
    p.S.Persona=type;Check(p.Voice.Length>0,"voice");
    for(int j=0;j<14;j++){p.N[0]=60;Kitchen.Feed(p,j);Check(p.Snack==j,"feed");render();p.Tick(3.2);}
   }
   for(int i=0;i<19;i++){Closet.Wear(p,i);render();}
   p.S.Write(path);p.S.Coins=10;p.S.Write(path);Check(Save.Load(path).Coins==10,"save");
   File.WriteAllText("test.log",count+" checks and render passes completed.");return 0;
  }catch(Exception e){File.WriteAllText("test.log",e.ToString());return 1;}
  finally{if(File.Exists(path))File.Delete(path);}
 }
}
