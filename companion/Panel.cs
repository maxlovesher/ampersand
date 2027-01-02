using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Threading;
partial class PanelWindow:Window {
 Pet p;Host h;
 StackPanel body=new StackPanel();
 WrapPanel row;
 TextBlock status=new TextBlock{FontSize=14,Margin=new Thickness(4,10,0,12)};
 ProgressBar[] bars=new ProgressBar[8];
 DispatcherTimer game=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(850)};
 int target=-1,round,hits;
 Button[] bugs=new Button[6];
 TextBlock score;
 int secret;
 string page="";
 public bool Feeding {get{return page=="Kitchen";}}
 static SolidColorBrush Ink(string c){return new SolidColorBrush((Color)ColorConverter.ConvertFromString(c));}
 public PanelWindow(Host host){
  h=host;p=h.p;Title="Ampersand  /  Play";Width=435;Height=Math.Min(630,SystemParameters.WorkArea.Height-30);MinWidth=350;MinHeight=330;
  Background=Ink("#FFF5F5");Foreground=Ink("#462945");Topmost=true;FontFamily=new FontFamily("Segoe UI");FontSize=14;
  var root=new DockPanel{Margin=new Thickness(19)};
  Content=root;
  var top=new StackPanel();DockPanel.SetDock(top,Dock.Top);root.Children.Add(top);
  top.Children.Add(new TextBlock{Text="ampersand  ✦",FontSize=30,FontWeight=FontWeights.Bold});
  top.Children.Add(status);row=new WrapPanel();top.Children.Add(row);
  foreach(string name in new[]{"Care","Kitchen","Closet","Play","Settings"}){string n=name;Btn(n,()=>Page(n),true);}
  root.Children.Add(new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
  Page(host.FirstRun?"Settings":"Care");host.FirstRun=false;
  game.Tick+=(o,e)=>NextBug();Closed+=(o,e)=>game.Stop();
  IsVisibleChanged+=(o,e)=>{if(!IsVisible)game.Stop();};
  KeyDown+=(o,e)=>{var keys=new[]{Key.Up,Key.Up,Key.Down,Key.Down,Key.Left,Key.Right,Key.Left,Key.Right,Key.B,Key.A};
   secret=e.Key==keys[secret]?secret+1:0;if(secret==keys.Length){secret=0;p.React(6,Mood.Excited,"Secret pawty!",4,"🐾",5);}};
 }
 public void Refresh(){
  status.Text=p.S.Persona+"   /   "+(p.Asleep?"Napping":p.Face.ToString())+"   •   "+p.S.Coins+" coins";
  for(int i=0;i<8;i++)if(bars[i]!=null){bars[i].Value=p.N[i];bars[i].ToolTip=Math.Round(p.N[i])+" / 100";}
 }
 void Section(string text){
  body.Children.Add(new TextBlock{Text=text,FontSize=17,FontWeight=FontWeights.SemiBold,Margin=new Thickness(4,18,0,7),TextWrapping=TextWrapping.Wrap});
  row=new WrapPanel();body.Children.Add(row);
 }
 Button Btn(string name,Action a,bool dark=false){
  var b=new Button{Content=name,Padding=new Thickness(10,7,10,7),Margin=new Thickness(3),BorderThickness=new Thickness(0),Background=Ink(dark?"#573B60":"#ECDFF3"),Foreground=dark?Brushes.White:Foreground,Cursor=Cursors.Hand};
  b.Click+=(o,e)=>{a();Refresh();};row.Children.Add(b);return b;
 }
 void Choose(string label,string[] list,int index,Action<int> changed){
  Section(label);var c=new ComboBox{ItemsSource=list,SelectedIndex=index,Width=260,Padding=new Thickness(7)};
  c.SelectionChanged+=(o,e)=>{changed(c.SelectedIndex);Refresh();};row.Children.Add(c);
 }
 void Check(string label,bool value,Action<bool> a){
  var c=new CheckBox{Content=label,IsChecked=value,Margin=new Thickness(6),Width=300};c.Click+=(o,e)=>a(c.IsChecked==true);row.Children.Add(c);
 }
 public void Page(string name){
  page=name;body.Children.Clear();game.Stop();Save s=p.S;
  if(page=="Care"){
   Section("How I’m feeling");
   for(int i=0;i<8;i++){
    row.Children.Add(new TextBlock{Text=Pet.Labels[i],Width=104,Margin=new Thickness(4)});
    bars[i]=new ProgressBar{Width=186,Height=10,Foreground=Ink("#995A88"),Background=Ink("#EADFEA"),BorderThickness=new Thickness(0)};
    row.Children.Add(bars[i]);
    row=new WrapPanel();body.Children.Add(row);
   }
   Section("A little attention");
   Btn("Pat",()=>p.Stroke(0));Btn("Tickle",()=>p.Stroke(2));Btn("Nap / wake",h.Sleep);
   Btn("Bath",()=>{p.Touch();p.Add(4,30);p.React(6,Mood.Happy,"Bubble trouble!",5,"🫧");});
  }else if(page=="Kitchen"){
   if(h.m.Chase!=0){h.m.Stop();h.m.Air=h.m.Y<h.m.Floor;}
   Section("Click to feed or drag to my mouth");
   for(int i=0;i<14;i++){
    int k=i;var b=Btn(Kitchen.Foods[i]+(p.Fav==k?" ♥":""),()=>Kitchen.Feed(p,k));
    Point start=new Point();
    b.PreviewMouseLeftButtonDown+=(o,e)=>start=e.GetPosition(b);
    b.PreviewMouseMove+=(o,e)=>{if(e.LeftButton==MouseButtonState.Pressed && b.IsMouseCaptured && (e.GetPosition(b)-start).Length>7){
     b.ReleaseMouseCapture();DragDrop.DoDragDrop(b,new DataObject("AmpersandSnack",k.ToString()),DragDropEffects.Copy);Refresh();}};
   }
   Section("Cook a snack");
   var a=new ComboBox{ItemsSource=new[]{"Bread","Dough","Noodles"},SelectedIndex=0};
   var b2=new ComboBox{ItemsSource=new[]{"Cheese","Chilli","Sugar"},SelectedIndex=0};
   row.Children.Add(a);row.Children.Add(b2);Btn("Mix & serve",()=>{
    int recipe=new[]{3,0,5,1,1,4,2,12,-1}[a.SelectedIndex*3+b2.SelectedIndex];
    if(recipe<0)p.React(6,Mood.Confused,"Sugar ramen? Try chilli.");else Kitchen.Feed(p,recipe);
   });
  }else if(page=="Closet"){
   Section("Wearing "+s.Suit);
   Btn("Shuffle",()=>{Closet.Wear(p,p.R.Next(19));Page(page);});
   Btn("Save favourite",()=>{s.Favorite=s.Suit;Page(page);});
   Btn("♥ "+s.Favorite,()=>{Closet.Wear(p,Math.Max(0,Array.IndexOf(Closet.Names,s.Favorite)));Page(page);});
   Section("Dress up");
   for(int i=0;i<19;i++){int k=i;Btn(Closet.Hat[i]+" "+Closet.Names[i],()=>{Closet.Wear(p,k);Page(page);});}
  }else if(page=="Play"){
   Section("Toy box");
   foreach(string toy in "🧶 Yarn|🎾 Tennis|🔴 Laser|🫧 Bubbles|🧸 Plush|🛹 Skate|🏋 Weights|🥁 Drum".Split('|')){
    string item=toy;Btn(item,()=>{p.Touch();p.Add(2,4);p.React(6,Mood.Excited,"Again!|Best day ever!",4,item.Split(' ')[0]);if(!s.Reduced)h.m.Jump(200);});
   }
   Section("Rock, paper, scissors");
   string[] hands={"Rock","Paper","Scissors"};
   for(int i=0;i<3;i++){int k=i;Btn(hands[i],()=>{int ai=p.R.Next(3);if((3+k-ai)%3==1)p.Reward();else p.React(6,Mood.Smug,hands[ai]+(k==ai?" • Draw!":" • I win!"));});}
   Section("Catch 4 bugs in 8 rounds");
   score=new TextBlock{Margin=new Thickness(6),Text="Ready?"};row.Children.Add(score);
   Btn("Start",()=>{hits=round=0;game.Start();NextBug();});
   row=new WrapPanel{Width=270};body.Children.Add(row);
   for(int i=0;i<6;i++){int k=i;bugs[i]=Btn("·",()=>{if(game.IsEnabled && target==k){hits++;target=-1;bugs[k].Content="✓";score.Text=hits+" caught";}});bugs[i].Width=76;}
  }else{
   Choose("Personality",Pet.Types,p.Type,i=>{s.Persona=Pet.Types[i];p.React(6,Mood.Happy,p.Voice);});
   Section("Custom personality catchphrase");
   var text=new TextBox{Text=s.Custom,MaxLength=70,Width=290,Padding=new Thickness(5)};
   text.TextChanged+=(o,e)=>s.Custom=text.Text;row.Children.Add(text);
   Choose("Mischief",new[]{"Peaceful","Playful","Chaotic","Unhinged"},s.Chaos,i=>s.Chaos=i);
   Section("Desktop behaviour");
   Check("Roam along the taskbar",s.Roam,v=>s.Roam=v);
   Check("Chase a cursor replica",s.Thief,v=>s.Thief=v);
   Check("Reduced motion",s.Reduced,v=>s.Reduced=v);
   Check("Quiet mode",s.Quiet,v=>s.Quiet=v);
   Check("Reaction chime",s.Sound,v=>s.Sound=v);
   Check("Hinglish interjections",s.Hinglish,v=>s.Hinglish=v);
   Choose("Cursor cooldown",new[]{"30 seconds","90 seconds","5 minutes"},Array.IndexOf(new[]{30,90,300},s.Cooldown),i=>s.Cooldown=new[]{30,90,300}[i]);
   Choose("Pet size",new[]{"Small","Regular","Large"},Array.IndexOf(new[]{75,100,135},s.Scale),i=>s.Scale=new[]{75,100,135}[i]);
   Choose("Walk speed",new[]{"Slow","Regular","Fast"},Array.IndexOf(new[]{.6,1,1.7},s.Speed),i=>s.Speed=new[]{.6,1,1.7}[i]);
   Choose("Gravity",new[]{"Moon","Earth","Heavy"},Array.IndexOf(new double[]{700,1500,2200},s.Gravity),i=>s.Gravity=new double[]{700,1500,2200}[i]);
  }
  Refresh();
 }
 void NextBug(){
  foreach(var b in bugs)b.Content="·";
  if(++round>8){game.Stop();score.Text=hits+" caught";if(hits>=4)p.Reward();return;}
  target=p.R.Next(6);bugs[target].Content="🐞";score.Text=hits+" caught • "+round+"/8";
 }
}
