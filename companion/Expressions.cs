using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// Work on the original 104 x 62 pixel cel, before the body transform.
sealed class Expressions {
 readonly int[] original=new int[104*62];
 readonly Dictionary<int,BitmapSource> cache=new Dictionary<int,BitmapSource>();
 const int Ink=unchecked((int)0xff5a3560), Fur=unchecked((int)0xfffffbfd),
  Pink=unchecked((int)0xfff27ca5), Tear=unchecked((int)0xff56acf5);
 public Expressions(BitmapSource source){source.CopyPixels(original,416,0);}
 public BitmapSource Frame(Mood mood,int gaze,int vertical,int blink,bool chew,bool active){
  int key=((((int)mood*3+gaze+1)*3+vertical+1)*3+blink)*4+(chew?2:0)+(active?1:0);
  BitmapSource frame;
  if(cache.TryGetValue(key,out frame))return frame;
  int[] a=(int[])original.Clone();
  Action<int,int,int> dot=(x,y,c)=>a[y*104+x]=c;
  bool angry=mood==Mood.Angry||mood==Mood.Furious;
  bool grin=mood==Mood.Shy||mood==Mood.Proud||mood==Mood.Happy&&active;
  bool sad=mood==Mood.Sad||mood==Mood.Crying;
  bool wide=mood==Mood.Scared||mood==Mood.Shocked||mood==Mood.Crisis;
  for(int side=0;side<2;side++){
   int start=side==0?42:56;
   for(int y=35;y<=41;y++)for(int x=start-2;x<start+8;x++){
    int c=original[y*104+x];
    if(c==Ink||c==-1||c==unchecked((int)0xffc59beb))
     dot(x,y,y==35&&x<46?unchecked((int)0xffffc4db):Fur);
   }
   bool wink=(mood==Mood.Mischievous||mood==Mood.Smug)&&side==1;
   if(mood==Mood.Jealous)gaze=-1;
   if(mood==Mood.Suspicious)gaze=1;
   for(int x=0;x<6;x++){
    int u=side==0?x:5-x;
    if(blink==2||grin||wink||mood==Mood.Sleepy){
     int arc=x==0||x==5?1:0;
     dot(start+x,38+(grin||wink?arc:-arc),Ink);continue;
    }
    if(mood==Mood.Dizzy){
     dot(start+x,35+x,Ink);dot(start+x,40-x,Ink);continue;
    }
    int lid=blink==1?38:angry?35+u/2:sad?37-u/2:
     mood==Mood.Annoyed||mood==Mood.Smug||mood==Mood.Bored?38:
     mood==Mood.Suspicious||mood==Mood.Jealous?37+side:
     mood==Mood.Confused&&side==1?38:35;
    for(int y=lid;y<=41;y++){
     if((x==0||x==5)&&(y==41||y==35))continue;
     int c=original[y*104+start+x];
     if(wide)c=(x>=2&&x<=3&&y>=37&&y<=39)?Ink:(y==35||y==41||x==0||x==5)?Ink:-1;
     else if(y==lid&&lid>35)c=Ink;
     if(mood==Mood.Excited && (x==2||y==37)&&y<40)c=-1;
     dot(start+x+(wide?0:gaze),y+(wide?0:vertical),c);
    }
    if(sad&&x==2)for(int j=40;j<=(mood==Mood.Crying?44:41);j++)dot(start+x,j,Tear);
   }
   if(mood==Mood.Embarrassed||mood==Mood.Shy||grin)
    for(int x=0;x<4;x++)dot((side==0?40:59)+x,41,Pink);
   if(mood==Mood.Furious)for(int x=0;x<5;x++)dot(side==0?42+x:61-x,34+x/2,Ink);
   if(mood==Mood.Scared)for(int x=0;x<4;x++)dot(start+1+x,34-(x==1||x==2?1:0),Ink);
   if(mood==Mood.Proud)dot(start+2,37,Ink);
   if(mood==Mood.Shy)dot(start+1,42,Pink);
   if(angry||mood==Mood.Confused&&side==1)
    for(int x=0;x<5;x++)dot(side==0?42+x:61-x,angry?33+x/2:33,Ink);
  }
  if(mood==Mood.Crisis)for(int x=46;x<58;x+=2)dot(x,33,unchecked((int)0xffc59beb));
  if(mood==Mood.Bored)for(int x=50;x<=53;x++)dot(x,43,Ink);
  if(chew||wide||angry||sad||mood==Mood.Hungry||mood==Mood.Excited||mood==Mood.Annoyed){
   for(int y=42;y<=44;y++)for(int x=48;x<=55;x++)
    if(a[y*104+x]==Ink)dot(x,y,y==44?unchecked((int)0xfff8e6f0):Fur);
   if(angry||sad||mood==Mood.Annoyed){
    for(int x=0;x<6;x++)dot(49+x,43+(mood!=Mood.Annoyed&&(x==0||x==5)?1:0),Ink);
   }else{
    for(int x=50;x<=53;x++){dot(x,42,Ink);dot(x,43,x==50||x==53?Ink:Pink);}
    dot(51,44,Ink);dot(52,44,Ink);
   }
  }
  frame=BitmapSource.Create(104,62,96,96,PixelFormats.Bgra32,null,a,416);frame.Freeze();
  if(cache.Count>=128)cache.Clear();
  cache[key]=frame;return frame;
 }
}
