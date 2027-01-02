using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Reflection;
using Bitmap=System.Drawing.Bitmap;
using Point=System.Windows.Point;
using Color=System.Windows.Media.Color;
using Brushes=System.Windows.Media.Brushes;
using FontFamily=System.Windows.Media.FontFamily;
using Image=System.Windows.Controls.Image;
class Stage:Canvas {
 readonly Expressions expressions; public Image cat=new Image();
 public TextBlock fx,hat,prop,food,copy,legs,caption,crumbs,clone;
 public Border bubble;
 public BitmapSource[] frames=new BitmapSource[8];
 public TextBlock Label(double size){
  var t=new TextBlock{FontFamily=new FontFamily("Segoe UI Emoji"),FontSize=size,Foreground=new SolidColorBrush(Color.FromRgb(78,40,83)),TextAlignment=TextAlignment.Center,Width=80,IsHitTestVisible=false};
  Children.Add(t);return t;
 }
 static void Pos(UIElement o,double x,double y){SetLeft(o,x);SetTop(o,y);}
 public Stage(){
  Width=260;Height=245;
  using(var src=new Bitmap(Assembly.GetExecutingAssembly().GetManifestResourceStream("art.png"))){
   for(int i=0;i<8;i++){
    int[] a=new int[104*62];int x=i%4*520,y=i/4*310;
    int bg=src.GetPixel(x,y).ToArgb();
    for(int k=0;k<a.Length;k++){
     int c=src.GetPixel(x+k%104*5+2,y+k/104*5+2).ToArgb();
     a[k]=c==bg?0:c;
    }
    frames[i]=BitmapSource.Create(104,62,96,96,PixelFormats.Bgra32,null,a,416);frames[i].Freeze();
   }
  }
  legs=Label(23);legs.Text="╰╯ ╰╯";
  cat.Width=260;cat.Height=155;RenderOptions.SetBitmapScalingMode(cat,BitmapScalingMode.NearestNeighbor);
  Children.Add(cat);Pos(cat,0,90);
  expressions=new Expressions(frames[0]);
  hat=Label(26);prop=Label(31);fx=Label(28);food=Label(21);crumbs=Label(14);copy=Label(32);clone=Label(22);
  copy.Text="➤";copy.RenderTransform=new RotateTransform(-125,40,20);
  caption=new TextBlock{FontFamily=new FontFamily("Segoe UI"),FontWeight=FontWeights.SemiBold,FontSize=14,Foreground=new SolidColorBrush(Color.FromRgb(78,40,83)),TextWrapping=TextWrapping.Wrap,TextAlignment=TextAlignment.Center,MaxWidth=214,MaxHeight=60};
  bubble=new Border{Background=Brushes.FloralWhite,CornerRadius=new CornerRadius(17,17,17,3),Padding=new Thickness(12,7,12,7),Child=caption,BorderThickness=new Thickness(2),BorderBrush=new SolidColorBrush(Color.FromRgb(193,135,176)),IsHitTestVisible=false};
  Children.Add(bubble);
 }
 void Costume(int i,double t,double hop){
  double x=134,y=191-hop,r=0;
  double wave=Math.Sin(t*4),cycle=t%2;
  switch(i){
   case 1:y+=3*Math.Sin(t*19);x=91;break;
   case 2:x=102+38*wave;y-=26+8*Math.Cos(t*4);break;
   case 3:r=wave*45;y-=20;break;
   case 4:y-=24*(1+wave);break;
   case 5:y-=Math.Max(0,wave)*25;r=wave*25;break;
   case 6:x=92+60*wave;y-=42+35*Math.Cos(t*4);break;
   case 7:x-=cycle*40;break;
   case 8:r=90*Math.Max(0,wave);y-=19;break;
   case 9:r=12*wave;x-=10;break;
   case 10:y-=Math.Abs(wave)*24;x=95;break;
   case 11:y-=9;r=t*70;break;
   case 12:x+=12*Math.Sin(t*2);break;
   case 13:r=35*Math.Abs(wave);y-=8;break;
   case 14:r=9*Math.Sin(t*12);x=91;break;
   case 15:y-=48+9*wave;break;
   case 16:y-=30*cycle;break;
   case 17:x=85+wave*20;y-=6;break;
   case 18:r=t*110;break;
  }
  Pos(prop,x,y);prop.RenderTransform=new RotateTransform(r,40,20);
 }
 public void Draw(Pet p,Motion m,Point mouse){
  double t=p.S.Reduced?0:p.Now,b=Math.Sin(t*6);
  int i=Array.IndexOf(Closet.Names,p.S.Suit);if(i<0)i=0;
  int pose=p.Asleep?6:m.Drag||m.Air?0:p.Sprite;
  double eat=p.Snack<0?4:3-(p.Until-p.Now);
  if(eat>2 && p.Snack>=0 && p.Face==Mood.Sleepy)pose=6;
  double hop=m.Drag?b*3:i==6?Math.Sin(t*2)*9-10:Math.Abs(Math.Sin(t*9))*(m.Walk!=0 && !p.Asleep?5:p.Face==Mood.Excited?9:0);
  if(p.S.Reduced)hop=0;
  double squeeze=p.S.Reduced?1:m.Chase==1?.75:m.Drag?1.06:eat<1.8?1+.04*Math.Sin(t*23):1+.014*Math.Sin(t*3);
  var g=new TransformGroup();
  g.Children.Add(new ScaleTransform(1/squeeze,squeeze,130,230));
  g.Children.Add(new RotateTransform(p.S.Reduced?0:m.Angle+(p.Face==Mood.Furious?b*5:0),130,175));
  g.Children.Add(new TranslateTransform(0,-hop));cat.RenderTransform=g;
  double phase=t%4.7;
  int blink=phase<4.5?0:phase<4.55||phase>4.65?1:2;
  bool track=p.Rank==0 && !p.S.Reduced;
  cat.Source=pose==0?expressions.Frame(p.Face,track?Math.Sign(Math.Truncate((mouse.X-130)/35)):0,
   track&&mouse.Y<145?-1:0,blink,eat<1.9&&Math.Sin(t*20)>0,p.Rank>0):frames[pose];cat.Opacity=i==7 && p.Rank==0?.55:1;
  legs.Opacity=m.Drag?1:0;Pos(legs,90+b*6,215);
  hat.Text=Closet.Hat[i];prop.Text=Closet.Prop[i];
  Pos(hat,90,123-hop);Costume(i,t,hop);
  hat.Opacity=prop.Opacity=pose==6||m.Air||m.Drag?0:1;
  fx.Text=p.Effect;Pos(fx,151+12*Math.Sin(t*4),122+9*Math.Cos(t*4));
  copy.Opacity=m.Chase==3?1:0;Pos(copy,118,190-hop);
  clone.Text=p.Effect=="🐾"?"🐈 🐈":"";Pos(clone,10,201+b*6);
  food.Text=eat<1.7?Kitchen.Foods[p.Snack].Split(' ')[0]:"";Pos(food,90+(p.Face==Mood.Suspicious?eat*48:0),190+b*3);
  crumbs.Text=eat<2?"· ✦  ˙  ·":"";Pos(crumbs,90,184+eat*18);
  caption.Text=p.S.Quiet?"":p.Line;bubble.Opacity=caption.Text==""?0:1;
  bubble.Measure(new Size(250,85));Pos(bubble,(260-bubble.DesiredSize.Width)/2,83-bubble.DesiredSize.Height);
 }
}
