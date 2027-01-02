using System;
using System.Windows;
class Motion {
 public double X,Y,VX,VY,Angle,Floor,Left,Right,Top,Walk,Next,Start,Last,Path;
 public int Chase,Turns;
 public bool Down,Drag,Air,Double,Stroked;
 Point anchor,prev;
 Pet p;
 public Motion(Pet pet){p=pet;}
 public void Stop(){Chase=0;Walk=0;VX=VY=Angle=0;Air=Down=Drag=false;}
 public void Press(Point q,bool twice){
  if(Chase>0){Stop();p.Touch();p.React(6,Mood.Embarrassed,"Fine. Take your stupid cursor.|Fair catch!",7);Air=Y<Floor;return;}
  Stop();Down=true;anchor=prev=q;Start=Last=p.Now;Turns=0;Path=0;Double=twice;Stroked=false;
 }
 public void Move(Point q,double zone){
  if(!Down)return;
  Vector d=q-prev;double dt=Math.Max(.016,p.Now-Last);
  Path+=d.Length;
  if(!Drag && (q-anchor).Length>19){
   Drag=true;p.Touch();p.React(6,Mood.Scared,"PUT ME DOWN.|"+p.Voice,0,"",60);
  }
  if(Drag){
   if(d.X*VX<0 && Math.Abs(d.X)>4)Turns++;
   X+=d.X;Y+=d.Y;Clamp();
   VX=.55*VX+.45*d.X/dt;VY=.55*VY+.45*d.Y/dt;
   Angle=Math.Max(-32,Math.Min(32,VX*.04));
   if(Turns>=4 && p.Face!=Mood.Dizzy)p.React(6,Mood.Dizzy,"My last two brain cells...",0,"⭐",60);
  }else if(Path>28 && !Stroked){p.Stroke(zone<.5?0:zone>.74?2:1);Stroked=true;}
  prev=q;Last=p.Now;
 }
 public void Release(){
  if(!Down)return;Down=false;
  if(Drag){
   Drag=false;Air=true;
   if(p.Now-Last>.12)VX=VY=0;
   VX=Limit(VX);VY=Limit(VY);
   p.Rank=0;p.React(5,Turns>=4?Mood.Dizzy:Mood.Shocked,"Bro thinks I'm a basketball.|WHEEEE!",0,Turns>=4?"⭐":"");
  }else{
   if(!Stroked && p.Now-Start>.55){p.Touch();p.React(6,p.Type==3?Mood.Happy:Mood.Confused,p.Voice);}
   else if(!Stroked)p.Click(Double);
   Air=Y<Floor;
  }
 }
 static double Limit(double x){return Math.Max(-1500,Math.Min(1500,x));}
 public void Clamp(){X=Math.Max(Left,Math.Min(Right,X));Y=Math.Max(Top,Math.Min(Floor,Y));}
 public void Jump(double vx){Air=true;VX=vx;VY=-570;}
 public void Tick(double dt,Point cursor,double size){
  Save s=p.S;
  if(Down)return;
  double dx=cursor.X-X-size/2,dy=cursor.Y-Y-size*.4;
  if(Chase>0 && (!s.Thief||s.Chaos<1||s.Reduced||s.Quiet)){Stop();Air=Y<Floor;}
  if(Air){
   VY+=s.Gravity*dt;Y+=VY*dt;X+=VX*dt;Angle+=VX*dt*.48;
   if(X<Left||X>Right)VX*=-.62;
   if(Y<Top)VY=Math.Abs(VY)*.5;
   if(Y>=Floor){
    VX*=.67;VY*=-.42;
    if(Math.Abs(VY)<110){Air=false;VX=VY=Angle=0;
     if(p.Rank<=5){p.Rank=0;p.React(5,p.Face==Mood.Dizzy?Mood.Dizzy:Mood.Embarrassed,"Nailed it.|Gravity wins.",0,"💫",1.3);}
    }
   }
   Clamp();return;
  }
  if(s.Quiet||p.Asleep||s.Reduced)return;
  if(Chase!=0){
   if(Chase==1 && p.Now>Next){Chase=2;Next=p.Now+.45;VX=dx/.45;VY=dy/.45;}
   if(Chase==2){
    X+=VX*dt;Y+=(VY+1100*(.225-(Next-p.Now)))*dt;Clamp();
    if(p.Now>=Next){Chase=3;Next=p.Now+7;Walk=X>(Left+Right)/2?-1:1;p.React(2,Mood.Mischievous,"Mine now.|Catch me if you can.",0,"",7);}
   }
   if(Chase==3){
    X+=Walk*dt*230*s.Speed;Y=Math.Min(Floor,Y+dt*360);
    if(X>=Right||X<=Left)Walk*=-1;Clamp();
    if(p.Now>Next){Stop();Air=Y<Floor;p.React(2,Mood.Smug,"You can have it back.");}
   }
   return;
  }
  if(p.Rank>=4)return;
  if(s.Thief && s.Chaos>0 && p.Now>=p.NextTheft && dx*dx+dy*dy<32000){
   Chase=1;Next=p.Now+.8;p.NextTheft=p.Now+s.Cooldown;
   p.React(2,Mood.Mischievous,"Your cursor looks delicious.",0,"",1.3);return;
  }
  if(!s.Roam){Walk=0;return;}
  if(p.Now>Next){
   Next=p.Now+3+p.R.Next(5);
   Walk=p.R.Next(3)-1;
   if(p.Type==3)Walk=Math.Sign(dx);
   if(s.Chaos>=2 && p.R.Next(5)==0)Jump(Walk*260);
  }
  X+=Walk*dt*55*s.Speed*(p.Boost>p.Now?3:p.Type==2?1.6:p.Type==4?.6:1);
  if(X>=Right||X<=Left)Walk*=-1;Clamp();
 }
}
