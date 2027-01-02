using System;
using System.IO;
using System.Xml.Serialization;
using System.Linq;

public class Save {
 public string Persona="Wholesome", Suit="Classic", Favorite="Classic", Custom="Tiny but mighty.";
 public int Chaos=1, Cooldown=90, Coins, Scale=100;
 public bool Thief, Quiet, Reduced, Sound, Hinglish, Roam=true;
 public double Gravity=1500, Speed=1;
 public double[] Needs={30,80,80,10,90,0,10,50};
 public static Save Load(string file) {
  try { using(var f=File.OpenRead(file)){
   var s=(Save)new XmlSerializer(typeof(Save)).Deserialize(f);
   if(s.Needs.Length==8 && Pet.Types.Contains(s.Persona) && Closet.Names.Contains(s.Suit) && s.Scale>=60 && s.Scale<=150) return s;
  }} catch(Exception e){System.Diagnostics.Trace.WriteLine(e);}
  return new Save();
 }
 public void Write(string file){
  Directory.CreateDirectory(Path.GetDirectoryName(file));
  using(var f=File.Create(file+".tmp"))new XmlSerializer(typeof(Save)).Serialize(f,this);
  if(File.Exists(file)) File.Replace(file+".tmp",file,null); else File.Move(file+".tmp",file);
 }
}
enum Mood { Happy,Sad,Angry,Annoyed,Furious,Confused,Shocked,Sleepy,Excited,Jealous,Embarrassed,Shy,Smug,Suspicious,Bored,Hungry,Dizzy,Scared,Mischievous,Proud,Crying,Crisis }
class Pet {
 public static string[] Types="Savage|Tsundere|Chaotic|Clingy|Sleepy|Nerdy|Royal|Wholesome|Introvert|Gym bro|Custom".Split('|');
 public static string[] Labels="Hunger Energy Happiness Affection Cleanliness Annoyance Boredom Trust".Split();
 static string[] voices="Skill issue.|I didn't say I liked it.|Chaos chose me.|Stay close?|Five more minutes.|Result cached.|As you wish, peasant.|You're doing great.|Tiny social battery.|One more rep!".Split('|');
 public Save S;
 public Random R=new Random();
 public double Now, Until, LastTouch, LastClick=-10, Boost, NextTheft, NapEnd;
 public int Rank, Clicks, Sprite, Snack=-1;
 public bool Asleep;
 public string Line="",Effect="";
 public Mood Face=Mood.Happy;
 public event Action Changed=delegate{};
 public Pet(Save s){S=s;}
 public int Type {get{return Math.Max(0,Array.IndexOf(Types,S.Persona));}}
 public double[] N {get{return S.Needs;}}
 public int Fav {get{return (Type*3+4)%Kitchen.Foods.Length;}}
 public void Add(int i,double n){N[i]=Math.Max(0,Math.Min(100,N[i]+n));}
 public void Tick(double dt){
  Now+=dt;
  Add(0,dt*.025);Add(1,dt*(Asleep?2:-.016));Add(4,-dt*.01);Add(5,-dt*.6);Add(6,dt*.04);
  if(Asleep && Now>=NapEnd){Asleep=false;React(1,Mood.Happy,"Morning, human.|That was a whole movie.",5,"☀");}
  if(Rank>0 && Now>=Until){
   Rank=0;Line=Effect="";Sprite=0;Snack=-1;
   Face=N[5]>65?Mood.Angry:N[0]>75?Mood.Hungry:N[1]<20?Mood.Sleepy:N[6]>65?Mood.Bored:N[3]>70?Mood.Smug:Mood.Happy;
  }
 }
 public void React(int priority,Mood mood,string choices,int pose=0,string fx="",double seconds=2.5){
  if(Rank>priority)return;
  var lines=choices.Split('|');
  string line=lines[R.Next(lines.Length)];
  if(line==Line && lines.Length>1)line=lines[(Array.IndexOf(lines,line)+1)%lines.Length];
  if(S.Hinglish)line=(mood==Mood.Happy||mood==Mood.Excited?"Mast hai! ":"Arre yaar! ")+line;
  Rank=priority;Until=Now+seconds;Face=mood;Line=line;Sprite=pose;Effect=fx;Snack=-1;Changed();
 }
 public void Touch(){LastTouch=Now;Add(6,-8);Asleep=false;}
 public void Click(bool twice){
  bool wake=Asleep;Touch();
  Clicks=Now-LastClick<1?Clicks+1:1;LastClick=Now;
  Add(5,wake?20:Clicks*3);
  if(wake)React(6,Mood.Angry,"I was saving my dream!|Five more minutes!");
  else if(Clicks>=4)React(6,Mood.Furious,"I HAVE RIGHTS.|EMOTIONAL DAMAGE.",0,"💢");
  else if(twice)React(6,Mood.Shocked,"DOUBLE damage?!|My last two brain cells... ",0);
  else React(6,Clicks>1?Mood.Angry:Mood.Annoyed,"Personal space??|Don't touch me, bro.|Was that necessary?");
 }
 public void Stroke(int zone){
  Touch();Add(2,5);Add(3,Type==3?6:3);Add(5,-10);Add(7,2);
  React(6,zone==2?Mood.Excited:Type==1||Type==8?Mood.Shy:Mood.Happy,
   zone==2?"HAHA stop!|My ribs!":zone==0?"Okay... I liked that.|Again?|Prrrr.":"Melting...|So comfy.",0,"♥",1.6);
 }
 public string Voice {get{return Type==10?S.Custom:voices[Type];}}
 public void Nap(){Snack=-1;Asleep=true;NapEnd=Now+35;Rank=0;React(1,Mood.Sleepy,"Zzz...|Dreaming of tuna.",6,"",35);}
 public void Reward(){Touch();S.Coins+=5;Add(2,8);Add(7,1);React(6,Mood.Proud,"We cooked! +5|Dream team! +5",4,"✨");}
}
class Kitchen {
 public static string[] Foods="🍔 Burger|🍕 Pizza|🍜 Ramen|🥪 Sandwich|🍪 Cookies|🍰 Cake|🍫 Chocolate|🍦 Ice cream|🍎 Fruit|☕ Coffee|🥛 Milk|💧 Water|🌶 Spicy noodles|🍬 Treat".Split('|');
 static string[] tastes="Double stack!|Crust first.|Sluuurp.|Bread sandwich.|Crumb compiler.|Cake is real!|Choco boost.|Brain freeze!|Crunch!|I CAN SEE TIME.|Milk moustache.|Hydrated.|MY TONGUE!|Where's the rest?".Split('|');
 public static void Feed(Pet p,int i){
  p.Touch(); bool reject=i==(p.Fav+5)%14 && i!=7 && i!=9 && i!=12;
  bool full=p.N[0]<5 && i!=11 && i!=9;
  if(!reject){p.Add(0,i==11?-3:-14);p.Add(2,i==p.Fav?12:4);p.Add(4,-2);p.Add(1,5);}
  if(i==9)p.Boost=p.Now+12;
  p.React(6,reject?Mood.Suspicious:full?Mood.Sleepy:i==12?Mood.Scared:i==7?Mood.Shocked:Mood.Excited,
   reject?"Blech!|Return to sender!":full?"Food coma...|I am round.":i==p.Fav?"MY FAVOURITE!|Best chef ever!":tastes[i],
   0,reject?"💨":full?"💤":i==12?"🔥":i==7?"❄":i==p.Fav?"♥":"✦",3);
  p.Snack=i;
 }
}
class Closet {
 public static string[] Names="Classic|Hacker|Detective|Wizard|Gym bro|Chef|Astronaut|Ninja|Samurai|Pirate|Superhero|Royal|Corporate|Scientist|Gamer|Ghost|Vampire|Elf|Robot".Split('|');
 public static string[] Hat="|🕶|🎩|🧙|🎽|👨‍🍳|🪐|🥷|⛩|☠|⚡|👑|👔|🥽|🎧|👻|🦇|🎄|🤖".Split('|');
 public static string[] Prop="|💻|🔎|🪄|🏋|🍳|🚀|💨|⚔|🏴‍☠️|🛡|💎|💼|🧪|🎮|🌙|🩸|🎁|⚙".Split('|');
 public static string[] Script="Back to basics.|Typing at 900 WPM.|Bug tracks!|Abracadebug!|Never skip paw day.|Let me cook.|Zero gravity!|You saw nothing.|Blade of honour.|Hand over the snacks.|To the rescue!|Bow, peasant.|Another deadline?|For science!|One more round.|Boo!|Avoiding daylight.|Gift delivery!|Beep boop.".Split('|');
 public static void Wear(Pet p,int i){
  p.Touch();p.S.Suit=Names[i];p.React(6,Mood.Smug,Script[i],i==1?1:0,Prop[i]);
 }
}
