using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
partial class PanelWindow {
 internal void TestControls(Action<bool,string> check){

  Func<Button[]> buttons=()=>body.Children.OfType<WrapPanel>().SelectMany(x=>x.Children.OfType<Button>()).ToArray();
  Action<Button> fire=b=>b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent,b));
  Page("Care");
  var care=buttons();fire(care[0]);check(p.N[3]>10,"pat");fire(care[1]);check(p.Face==Mood.Excited,"tickle");
  fire(care[2]);check(p.Asleep,"sleep");fire(care[2]);check(!p.Asleep,"wake");fire(care[3]);check(p.N[4]==100,"bath");
  Page("Kitchen");
  for(int i=0;i<14;i++){p.N[0]=55;fire(buttons()[i]);check(p.Snack==i,"food button");}
  Func<ComboBox[]> lists=()=>body.Children.OfType<WrapPanel>().SelectMany(x=>x.Children.OfType<ComboBox>()).ToArray();
  for(int i=0;i<9;i++){lists()[0].SelectedIndex=i/3;lists()[1].SelectedIndex=i%3;fire(buttons().Last());check(p.Snack==new[]{3,0,5,1,1,4,2,12,-1}[i],"recipe");}
  Page("Closet");
  for(int i=0;i<19;i++){fire(buttons()[i+3]);check(p.S.Suit==Closet.Names[i],"outfit");}
  fire(buttons()[1]);fire(buttons()[0]);fire(buttons()[3]);fire(buttons()[2]);check(p.S.Suit=="Robot","favorite");
  Page("Play");
  for(int i=0;i<8;i++){fire(buttons()[i]);check(h.m.Air && p.Effect.Length>0,"toy");h.m.Stop();}
  for(int i=8;i<11;i++){fire(buttons()[i]);check(p.Face==Mood.Smug||p.Face==Mood.Proud,"hands");}
  int before=p.S.Coins;fire(buttons()[11]);
  for(int i=0;i<8;i++){fire(bugs[target]);NextBug();}
  check(!game.IsEnabled&&p.S.Coins==before+5,"bug game");
  fire(buttons()[11]);for(int i=0;i<8;i++)NextBug();check(p.S.Coins==before+5,"lost game");
  Page("Settings");
  foreach(var c in lists())for(int j=0;j<c.Items.Count;j++)c.SelectedIndex=j;
  check(p.Type==10&&p.S.Chaos==3&&p.S.Scale==135&&p.S.Speed==1.7&&p.S.Gravity==2200&&p.S.Cooldown==300,"settings");
  foreach(var c in body.Children.OfType<WrapPanel>().SelectMany(x=>x.Children.OfType<CheckBox>())){
   c.IsChecked=!c.IsChecked;c.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent,c));
  }
  check(!p.S.Roam&&p.S.Thief&&p.S.Reduced&&p.S.Quiet&&p.S.Sound&&p.S.Hinglish,"switches");
 }
}
