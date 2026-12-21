# Generate original transparent victory chest animation frames with Windows GDI+.
Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
public class PrizeArt {
 static Graphics g;
 static Color C(string c){return ColorTranslator.FromHtml("#"+c);}
 static void Box(float x,float y,float w,float h,string top,string bottom,string edge){
    var r=new RectangleF(x,y,w,h);
    using(var b=new LinearGradientBrush(r,C(top),C(bottom),90f))g.FillRectangle(b,r);
    using(var p=new Pen(C(edge),1.3f))g.DrawRectangle(p,x,y,w,h);
 }
 static void Disc(float x,float y,float rx,float ry,string color){
    using(var b=new SolidBrush(C(color)))g.FillEllipse(b,x-rx,y-ry,rx*2,ry*2);
 }
 static void Coin(float x,float y,float s){
    Disc(x,y+2*s,10*s,4*s,"763403");Disc(x,y+s,10*s,4*s,"E49824");
    Disc(x,y,10*s,4*s,"FFEE92");Disc(x,y,8*s,3*s,"D88F22");Disc(x-1*s,y-s,7*s,2*s,"FFDD62");
 }
 static void Light(float x,float y,float w,float h,int a){
    using(var path=new GraphicsPath()){
     path.AddEllipse(x-w,y-h,w*2,h*2);
     using(var b=new PathGradientBrush(path)){
       b.CenterColor=Color.FromArgb(a,255,248,172);b.SurroundColors=new[]{Color.Transparent};
       b.InterpolationColors=new ColorBlend{Colors=new[]{Color.FromArgb(0,248,124,5),Color.FromArgb(a/3,253,153,7),Color.FromArgb(a,255,246,144)},Positions=new[]{0f,.56f,1f}};
       g.FillPath(b,path);
     }
    }
 }
 static void Band(float x,float y,float w,float h){
    Box(x,y,w,h,"FFF39A","A45512","532604");
    Box(x+1,y+1,w-2,h-2,"FFF6BB","E29B38","FFCA66");
    Box(x+3,y+2,w-6,h-4,"C07319","FFE9A1","A45A0D");
 }
 public static void Render(string file,int f){
    using(var bmp=new Bitmap(640,640)){
    using(g=Graphics.FromImage(bmp)){
    g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(2.5f,2.5f);
    var rng=new Random(47);
    Light(128,125,128,125,120+f*32);
    Disc(128,209,91,8,"381906");
    float top=109-f*15;
    Box(48,top,160,61,"BF702D","462008","321205");
    for(int i=0;i<5;i++)Box(54,top+i*10+5,148,9,"884117","411704","371405");
    Band(47,top,162,10);Band(47,top+51,162,10);
    foreach(int x in new[]{48,74,170,196})Band(x,top,12,61);
    if(f>0){
     for(int i=0;i<64;i++){
       float a=(float)(rng.NextDouble()*Math.PI);
       float r=(float)(30+rng.NextDouble()*90);
       float dx=r*(float)Math.Cos(a),dy=-r*(float)Math.Sin(a);
       using(var b=new SolidBrush(Color.FromArgb(rng.Next(10,65),255,223,94)))g.FillPolygon(b,new PointF[]{new PointF(128,137),new PointF(128+dx,137+dy),new PointF(128+dx-dy*.034f,137+dy+dx*.034f)});
     }
     Light(128,121,117,108,240);
     for(int i=0;i<48;i++){
       float x=rng.Next(60,196);
       Coin(x,142-f*6+Math.Abs(x-128)*.27f+i*.39f,.95f);
     }
    }
    for(int i=0;i<4;i++){
     Box(50,142+16*i,156,16,"AC571B","582508","351409");
     for(int j=0;j<16;j++){
       int x=rng.Next(53,167),y=144+16*i+rng.Next(12);
       using(var p=new Pen(Color.FromArgb(82,58,19,4),.7f))g.DrawLine(p,x,y,x+rng.Next(9,39),y+1);
     }
    }
    Band(46,139,164,12);Band(49,198,158,11);
    foreach(int x in new[]{48,74,170,196}){
      Band(x,139,12,70);
      foreach(int y in new[]{146,162,186,202}){Disc(x+6,y,2.7f,2.7f,"643004");Disc(x+5.6f,y-1,1.6f,1.6f,"FFEDBB");}
    }
    Band(113,143,30,30);
    Disc(128,156,5,5,"451907");Box(126,156,4,10,"411D10","532607","411907");
    for(int j=0;j<6;j++)Coin(57,219-j*3,.97f);
    Coin(34,219,1);Coin(78,222,1);Coin(91,216,.92f);Coin(192,217,1);Coin(212,214,1);
    if(f>0){
      Light(128,113,76,55,180);
      foreach(PointF p in new[]{new PointF(46,138),new PointF(174,95),new PointF(99,111),new PointF(151,146),new PointF(84,65),new PointF(205,179)}){
        Light(p.X,p.Y,20,20,233);
        float x=p.X,y=p.Y;
        g.FillPolygon(Brushes.LightYellow,new PointF[]{new PointF(x-10,y),new PointF(x-1,y-1),new PointF(x,y-14),new PointF(x+1,y-1),new PointF(x+10,y),new PointF(x+1,y+1),new PointF(x,y+14),new PointF(x-1,y+1)});
      }
    }
    }
    bmp.Save(file,ImageFormat.Png);
    }
 }
}
'@
$folder=Join-Path $PSScriptRoot '../Invisible Wars/Assets/Resources'
foreach($i in 0..4){[PrizeArt]::Render((Join-Path $folder "VictoryChest_$i.png"),$i)}
