using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Mathf;
namespace InvisibleWars {
 // Canvas-space geometry. The blade has a rotating diamond section and a separate guard and grip.
 public sealed class WordFx: MaskableGraphic {
  internal Vector2 staff,palm,book,tip,dir,hit,ground;
  internal float t,h;
  internal bool landed;
  VertexHelper mesh;
  readonly Color gold=new Color(1,.69f,.12f),white=new Color(1,1,.92f),bronze=new Color(.68f,.28f,.035f);
  static Color Fade(Color c,float a){c.a=Clamp01(a);return c;}
  void Tri(Vector2 a,Vector2 b,Vector2 c,Color A,Color B,Color C){
   int i=mesh.currentVertCount;
   var offset=rectTransform.rect.min;
   mesh.AddVert(a+offset,A,Vector2.zero);mesh.AddVert(b+offset,B,Vector2.zero);mesh.AddVert(c+offset,C,Vector2.zero);
   mesh.AddTriangle(i,i+1,i+2);
  }
  void Quad(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color x,Color y){
   Tri(a,b,c,x,x,y);Tri(c,d,a,y,y,x);
  }
  static Vector2 Normal(Vector2 d)=>new Vector2(-d.y,d.x);
  void Stroke(Vector2 a,Vector2 b,float r,Color x,Color y){
   Vector2 n=Normal((b-a).normalized)*r;
   Quad(a-n,a+n,b+n,b-n,x,y);
  }
  Vector2 Unit(float a)=>new Vector2(Cos(a),Sin(a));
  void Light(Vector2 p,float size,Color c,float alpha,float ratio=1){
   if(alpha<=0)return;
   Vector2 Point(int i)=>p+Vector2.Scale(Unit(i*PI/14),new Vector2(size,size*ratio));
   for(int i=0;i<28;i++)Tri(p,Point(i),Point(i+1),Fade(c,alpha),Fade(c,0),Fade(c,0));
  }
  void Wave(Vector2 p,float u,float radius,float ratio){
   if(u<=0||u>=1)return;
   Vector2 Point(int i,float z)=>p+Vector2.Scale(Unit(i*PI/32),new Vector2(1,ratio))*radius*(Sqrt(u)+z);
   for(int i=0;i<64;i++){
    var a=Point(i,0);var b=Point(i+1,0);
    Quad(a,b,Point(i+1,-.08f),Point(i,-.08f),Fade(gold,.65f*(1-u)),Fade(gold,0));
    Stroke(a,b,h*.003f,Fade(white,.9f-u),Fade(gold,1-u));
   }
  }
  void Blade(float alpha){
   Vector2 n=Normal(dir);float length=h*.88f,roll=.36f*Sin(16*t),scale=length*alpha;
   Vector2 P(float x,float y,float z=0)=>tip+length*(x-1)*dir+n*(y*Cos(roll)+z*Sin(roll))*scale/(1-.6f*z);
   Color G=Fade(gold,alpha),W=Fade(white,alpha),B=Fade(bronze,alpha);
   for(int i=1;i<=12;i++)Light(P(.18f+i*.059f,0),.134f*length,gold,.16f*alpha,.74f);
   foreach(int j in new[]{-1,1}){
    var a=P(.227f,.05f*j);var b=P(.876f,.034f*j);
    var c=P(.22f,.036f*j,.009f);var d=P(.856f,.024f*j,.009f);
    Quad(a,b,d,c,B,G);Tri(b,d,tip,G,W,G);
    var e=P(.22f,0,.041f);var f=P(.86f,0,.026f);
    Quad(c,d,f,e,Fade(Color.Lerp(white,new Color(1,.83f,.41f),.36f+j*roll),alpha),W);
    Tri(d,f,tip,W,W,W);
    Stroke(a,b,.0027f*h,W,G);
    Quad(P(.198f,0),P(.254f,0),P(.217f,.119f*j),P(.193f,.127f*j),G,B);
    Tri(P(.217f,.119f*j),P(.193f,.127f*j),P(.274f,.16f*j),W,B,G);
    Stroke(P(.237f,0),P(.21f,.116f*j),.005f*h,W,G);
   }
   Stroke(P(.027f,0),P(.20f,0),.021f*scale,B,G);
   Stroke(P(.034f,0),P(.19f,0),.014f*scale,Fade(new Color(.16f,.08f,.30f),alpha),B);
   for(float i=.055f;i<.187f;i+=.025f)Stroke(P(i,-.016f),P(i+.011f,.016f),.003f*scale,B,W);
   foreach(float x in new[]{.025f,.218f}){
    float r=x<.1f?.035f:.062f;
    for(int j=0;j<8;j++){
     float a=j*PI/4;
     Tri(P(x,0,.041f),P(x+r*Cos(a),r*Sin(a)),P(x+r*Cos(a+.786f),r*Sin(a+.786f)),W,j<4?G:B,G);
    }
    Light(P(x,0),r*scale*.85f,white,alpha);
   }
  }
  protected override void OnPopulateMesh(VertexHelper vh){
   mesh=vh;vh.Clear();float U(float a,float b)=>InverseLerp(a,b,t);
   float brightness=U(.30f,.6f)*(1-U(1.76f,2.17f));
   Vector2 top=staff+new Vector2(.022f,.45f)*h*U(.31f,.65f);
   Wave(staff,U(.31f,.71f),.29f*h,.22f);
   Light(staff,.17f*h,gold,brightness,.27f);
   for(int i=1;i<=5;i++)Stroke(staff,top,i*.005f*h,Fade(gold,brightness*.11f),Fade(white,brightness*.09f));
   Stroke(staff,top,.0045f*h,Fade(white,brightness),Fade(white,brightness));
   Light(top,.039f*h,white,.83f*brightness);
   Light(book,.23f*h,gold,.69f*brightness,.68f);
   Light(palm,.14f*h,white,brightness*U(.81f,1.15f));
   float sword=U(1.19f,1.43f)*(1-U(1.76f,1.92f));
   if(sword>0){
    Vector2 n=Normal(dir);
    float trail=U(1.45f,1.61f)*(1-U(1.71f,1.98f));
    for(int i=0;i<21;i++){
     float u=Repeat(.231f*i+t*1.65f,1);
     var p=Vector2.Lerp(palm,tip,u)+(.046f*Sin(i*27f)+.016f*Sin(7*u))*n*h;
     Stroke(p-dir*h*(.03f+.08f*u),p,.002f*h,Fade(gold,0),Fade(white,trail*u));
    }
    for(int i=-2;i<=2;i++){
     var b=tip+(.021f*i)*h*n;
     Stroke(Vector2.Lerp(palm,b,.15f*Abs(i)),b,h*(i==0?.009f:.0025f),Fade(white,0),Fade(i%2==0?white:gold,trail*.8f));
    }
    Wave(tip-dir*.17f*h,U(1.45f,1.68f),.21f*h,1.5f);
    Blade(sword);
   }
   float blast=U(1.63f,2.15f);
   if(t>=1.63f&&landed){
    float a=Pow(1-blast,3);
    Light(hit,h*.37f,gold,.72f*a);Light(hit,h*.164f,white,1.1f*a);
    for(int j=0;j<4;j++){
     Vector2 axis=Unit(j*PI/2),v=Normal(axis);
     float radius=h*(j%2==0?.44f:.33f);
     Tri(hit+h*.035f*v*a,hit-h*.035f*v*a,hit+axis*radius,Fade(white,a),Fade(white,a),Fade(gold,0));
     Stroke(hit,hit+axis*radius,.004f*h*a,Fade(white,a),Fade(white,0));
    }
    Wave(hit,U(1.69f,2.06f),h*.35f,1);
    for(int i=1;i<=36;i++){
     Vector2 step=Unit(i*2.4f)*(.19f+.23f*Abs(Sin(42*i)))*h;
     Stroke(hit+step*Sqrt(blast),hit+step*(Sqrt(blast)+.13f),.003f*h,Fade(white,1-blast),Fade(gold,0));
    }
   }
   for(int i=1;i<=36;i++){
    float offset=i/37f,u=U(1.46f+.19f*offset,1.86f+.32f*offset);
    if(u<=0||u>=1)continue;
    Vector2 p=Vector2.Lerp(staff,ground,offset)+new Vector2(u*.14f,u*.08f*Abs(Sin(i)))*h;
    Light(p,.067f*h,new Color(.94f,.74f,.45f),.33f*(1-u),.57f);
    Stroke(p,p+h*.026f*Unit(1+Sin(i)-2*u),.0024f*h,Fade(new Color(.61f,.52f,.21f),1-u),Fade(gold,.4f*(1-u)));
   }
  }
 }
}
