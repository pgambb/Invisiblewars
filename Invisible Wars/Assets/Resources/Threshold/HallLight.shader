Shader "InvisibleWars/Threshold/Hall"
{
 Properties {
    _MainTex("Stationary hall",2D)="black"{}
    _Vision("History",2D)="black"{}
    _Sky("Celestial light",Float)=1
    _Gas("Nebulae",Float)=1
    _Horizon("Atmosphere",Float)=1
    _Fire("Lanterns",Float)=1
    _Silk("Banners",Float)=1
    _Power("Conduits",Float)=1
    _Drive("Rotor",Float)=1
    _Mist("Particles",Float)=1
    _Mirror("Floor",Float)=1
 }
 SubShader { Tags { "Queue"="Transparent" "RenderType"="Transparent" }
 Cull Off Lighting Off ZWrite Off ZTest Always
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.5
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Vision;
 float _Clock,_Age,_Omen,_Sight,_Progress,_Still,_Sky,_Gas,_Horizon,_Fire,_Silk,_Power,_Drive,_Mist,_Mirror,_Brand;
 float4 _Comet;
 struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;return o;}
 #define TAU 6.2831853
 float hash(float2 p){
    float3 a=frac(p.xyx*.1031);a+=dot(a,a.yzx+33.33);return frac((a.x+a.y)*a.z);
 }
 float noise(float2 p){
    float2 q=floor(p),f=frac(p);f=f*f*(3.-2.*f);
    return lerp(lerp(hash(q),hash(q+float2(1,0)),f.x),lerp(hash(q+float2(0,1)),hash(q+1.),f.x),f.y);
 }
 float cloud(float2 p){return .55*noise(p)+.28*noise(p*2.07+6.4)+.13*noise(p*4.3)+.04*noise(p*8.7);}
 float trimBand(float x,float w){return 1.-smoothstep(w*.68,w*1.32,abs(x));}
 float band(float x,float w){return 1.-smoothstep(w-.85,w+.85,abs(x));}
 float spot(float2 p,float r){float2 d=p/r;return exp2(-dot(d,d));}
 float ramp(float a,float b){return smoothstep(a,b,_Age);}
 float stars(float2 p,float cells,float t,float scale){
    float2 cell=floor(p/cells);
    float seed=hash(cell);float2 d=frac(p/cells)-.14-.72*float2(hash(cell+8),hash(cell-6));
    return spot(d*cells,scale*(.6+seed))*smoothstep(.44,1.,seed)*(.52+.46*sin(t*(1+seed*2)+seed*73));
 }
 float3 sky(float2 p,float t,float3 c){
    float2 drift=float2(sin(.085*t)*4.,cos(.066*t)*2.);
    float high=365.+.000165*(p.x-836.)*(p.x-836.)-p.y;
    float2 n=p*.005+drift*.012;
    float neb=cloud(n+float2(t*.012,-t*.006));
    float streak=exp(-.012*abs(p.y-321.+.3*(p.x-280.)+75.*neb));
    float3 gas=lerp(float3(.04,.12,.65),float3(.5,.13,.72),neb)*neb*neb;
    c+=gas*(.19+.55*streak)*_Gas;
    c+=(stars(p+drift,21,t,1.04)+stars(p+.42*drift,53,t*.87,1.86))*float3(.68,.9,1.7)*_Sky;
    c+=float3(.06,.32,.64)*exp(-abs(high)*.02)*(.52+.3*sin(t*.28+p.x*.02))*_Horizon;
    float2 h=p-_Comet.xy;
    float s=dot(h,float2(.883,-.47)*float2(_Comet.z,1));
    float f=abs(dot(h,float2(.47,.883)*float2(_Comet.z,1)));
    return c+_Comet.w*(spot(h,3)*3.+smoothstep(-1.,4.,s)*exp(-.018*abs(s)-f))*float3(.66,.86,1.);
 }
 // A fixed rod and two travelling folds. Only the hanging length can move.
 float3 cloth(float3 c,float2 p,float w,float h,float t,float seed){
    float v=saturate(p.y/h);
    float fold=sin(v*6.-t*1.38+seed)+.38*sin(v*10.-t*2.);
    float u=(p.x-v*v*(7.+4.*fold)+.028*p.y)/w;
    float a=abs(u);
    float tip=v+.146*a;
    float edge=max(a,tip);
    if(p.y<0.||edge>1.)return c;
    float light=.56+.32*sin(u*5.+fold*v)+.1*cos(u*13.);
    float trim=max(trimBand(a-.84,.037),trimBand(tip-.958,.009));
    float mark=max(trimBand(abs(u)*.115+abs(v-.748)-.073,.008),trimBand(u,.041)*trimBand(v-.722,.173));
    mark=max(mark,trimBand(u,.29)*trimBand(v-.72,.007));
    float3 silk=lerp(float3(.004,.094,.197),float3(1.05,.52,.065),max(trim,mark));
    return lerp(c,silk*light,_Silk*smoothstep(0.,.02,1.-edge));
 }
 float3 lamp(float2 p,float size,float t,float seed){
    p/=size;
    float pulse=.84+.11*sin(6.*t+seed)+.13*noise(float2(15.*t,seed));
    pulse*=1.-_Omen*(.55+.4*sin(22.*t+seed));
    float2 f=p-float2(2.5*sin(t*5.+seed),-5.*pulse);
    return float3(1.,.36,.044)*pulse*(.43*spot(p,46.)+.7*spot(p,17.)+2.*spot(f*float2(1.4,.5),6.));
 }
 // Brass bearings inside the stationary radial clamps.
 float3 rotor(float3 c,float r,float angle,float radius,float width,float speed,float teeth,float t,float keep){
    float d=r-radius;
    float cover=band(d,width)*(1.-keep);
    float a=frac((angle+t*speed)*teeth);
    float edge=abs(d)/width;
    float tooth=step(.15,a)*step(a,.83);
    float shine=.54+.37*sin(angle*TAU*3.)+.18*cos(angle*TAU*7.);
    float3 bronze=lerp(float3(.053,.015,.009),float3(.86,.38,.055),.28+.6*tooth)*shine;
    bronze+=float3(.96,.59,.17)*(band(edge-.87,.035)*.54+tooth*.25*step(.59,edge)+.5*step(a,.19)*tooth);
    bronze+=float3(.45,1.1,1.8)*(1.-smoothstep(.001,.09,abs(a-.5)))*step(edge,.36);
    return lerp(c,bronze,cover);
 }
 float3 gateway(float2 q,float r,float ang,float t,float3 blue){
    float z=r/132.;
    float flow=t*(1.-.83*_Sight);
    float radius=log(max(.013,z));
    float spin=ang*TAU+radius*2.55+.56*flow;
    float2 axis=float2(cos(spin),sin(spin));
    float2 p=axis*(2.75+z*1.2)+float2(radius*1.3+flow,flow*.19);
    float n=cloud(p);
    float swirls=cloud(p*1.8+4.*n+axis*.28);
    float other=cloud(q*.035+float2(-t*.28,t*.31)+axis*1.8);
    float line1=sin(spin*8.+7.*n+2.*swirls);
    float waves=sin(ang*TAU*13.+radius*29.+flow*10.+5.*other);
    float strands=pow(saturate(.5+.5*line1),5.)+.5*pow(saturate(.5+.5*waves),8.);
    float liveliness=.14+1.8*strands*swirls+.65*n*n;
    float3 water=lerp(float3(.012,.87,.98),float3(.003,.016,.34),smoothstep(.21,1.,z));
    float3 stream=lerp(water,float3(.34,.015,.68),_Omen);
    float3 v=stream*liveliness+blue*(.24+.54*other)*strands;
    v+=float3(.72,1.,1.)*(1.-_Omen)*(.082/(.013+z*z)+.37*strands)*(1.-smoothstep(.2,.96,z));
    float2 trail=float2(ang*84.+radius*11.,radius*6.+flow*4.2);
    v+=float3(.7,.95,1.)*stars(trail,1.,t,.1)*1.6;
    float arc=abs(frac(ang*3.+noise(float2(z*24.,floor(t*16.)))*.19+t*.45)-.5);
    v+=blue*2.6*band(arc*630.,1.3)*pow(saturate(sin(2.36*t)),22.)*smoothstep(.2,.7,z)*(1.-_Still);
    float reveal=smoothstep(.04,.21,_Sight*1.17-z*.88+(other-.5)*.35)*_Sight;
    float2 uv=.5+q*float2(.00217,-.00385)*(1.+.1*(1.-z*z)*(1.-reveal));
    v=lerp(v,tex2D(_Vision,uv).rgb*1.25,reveal*(1.-smoothstep(.74,.97,z)));
    float2 eye=float2(abs(q.x)-43.,q.y+4.);
    eye.y+=.34*eye.x;
    float lid=saturate((_Omen-.18)*1.4);
    float almond=pow(saturate(1.-abs(eye.x/34.)),.68);
    float iris=1.-smoothstep(almond*lid*13.,almond*lid*13.+1.4,abs(eye.y));
    iris*=step(abs(eye.x),34.)*lid*(1.-.98*spot(eye*float2(2.5,.66),7.));
    float3 haunt=float3(.012,.001,.047)*liveliness+float3(.48,.018,1.)*spot(eye,29.)*.52+float3(.86,.12,1.9)*iris+float3(.97,.59,1.4)*iris*spot(eye,14.);
    return lerp(v,haunt,_Omen*(1.-smoothstep(.6,.98,z)));
 }
 float _Menu;
 float4 frag(v2f i):SV_Target{
    float2 p=float2(i.uv.x,1.-i.uv.y)*float2(1672.,941.);
    float2 q=p-float2(837.,410.);
    float r=length(q);
    float angle=atan2(q.y,q.x)/TAU;
    float t=_Clock;
    float scene=ramp(1.95,4.1);
    float charge=ramp(4.,6.3)*_Power;
    float machine=ramp(5.9,8.)*_Drive;
    float portal=ramp(8.,9.);
    float flare=exp(-pow(abs(_Age-8.94)*3.3,2.))*(1.-_Still);
    float3 blue=lerp(float3(.025,.54,1.3),float3(.57,.08,1.3),_Omen);
    float3 c=tex2D(_MainTex,i.uv).rgb;
    float2 side=float2(min(p.x,1672.-p.x),p.y);
    float phase=p.x<836.?0.:4.5;
    float cold=smoothstep(.04,.45,c.b-c.r);
    float beacon=(.73+.19*sin(t*2.35)+.08*sin(t*3.1));
    // Sky windows and airglow are depth masked. Architecture is never displaced.
    float space=smoothstep(.016,.085,c.b-c.r)*step(c.g,.28)*step(c.r,.085);
    if(p.y<440. && r>393.)c=lerp(c,sky(p,t,c),space);
    if(side.x<146.)c=cloth(c,side-float2(58.,183.),31.,230.,t,phase);
    if(side.x>135.&&side.x<220.)c=cloth(c,side-float2(177.,97.),18.,151.,t,phase+1.);
    float3 glow=lamp(side-float2(52.,512.),1.,t,phase)+lamp(side-float2(174.,419.),.52,t,phase+1.)+lamp(side-float2(324.,451.),.39,t,phase+2.);
    c*=1.-saturate(glow.r)*.35*_Omen;
    float lampMask=spot(side-float2(52.,512.),33.)+spot(side-float2(174.,419.),16.)+spot(side-float2(324.,451.),13.);
    c*=1.-.86*lampMask*step(c.b,c.r);
    c+=glow*_Fire;
    // Three independent masked bearing paths, behind the stationary brackets.
    if(r>133.&&r<395.&&p.y<656.){
        float octant=abs(frac(angle*8.+.5)-.5);
        float clampMask=1.-smoothstep(.117,.15,octant);
        float run=max(0.,t-6.)*machine;
        c=rotor(c,r,angle,145.,6.,.013,32.,run,1.-smoothstep(.047,.067,abs(frac(angle*4.+.5)-.5)));
        c=rotor(c,r,angle,210.,6.5,-.009,56.,run,clampMask);
        float outer=length(q*float2(.953,1.088));
        c=rotor(c,outer,angle,324.,7.,.005,84.,run,max(clampMask,step(560.,p.y)));
        float trail=frac(angle*6.+run*.32);
        c+=blue*(.18+.81*pow(trail,5.))*band(r-184.,2.2)*machine*(1.-clampMask);
    }
    if(r<134.){
        float3 energy=gateway(q,r,angle,t,blue);
        float clips=step(120.,r)*step(min(abs(q.x),abs(q.y)),7.);
        c=lerp(c,energy*portal,(1.-smoothstep(130.,134.,r))*(1.-clips));
    }
    if(r>151.&&r<172.){
        float a=frac(angle+.25+1.);
        float segments=step(.13,frac(a*48.));
        float load=_Progress<0.?.12+.88*pow(frac(a-t*.39),4.):step(a,_Progress);
        c+=blue*band(r-163.,3.1)*segments*load*step(_Progress,1.)*1.9;
    }
    float aperture=smoothstep(132.,155.,r);
    float tech=max(step(side.x,540.)*step(368.,p.y)*step(p.y,803.),step(r,399.));
    float circuits=tech*cold*aperture;
    c*=1.-circuits*(1.-charge)*.965;
    c=lerp(c,c.b*float3(.62,.098,1.14),_Omen*circuits*.89);
    float x=side.x;
    // Bezier-like feed lines on each side and fixed vertical power cells.
    if(x>151.&&x<450.){
        float d=smoothstep(160.,441.,x);
        float y=625.-227.*smoothstep(229.,435.,x);
        float curve=abs(side.y-y);
        float feed=frac(d*1.7-t*.72);
        float packet=pow(feed,9.)*smoothstep(.0,.1,d)*smoothstep(.0,.1,1.-d);
        c+=blue*(.085+.93*packet)*exp(-curve*.13)*charge*smoothstep(d,d+.12,(_Age-4.)*.54);
    }
    if(p.y<288. && x>360. && x<545.){
        float path=392.+128.*pow(saturate((p.y-55.)/225.),3.);
        c+=blue*band(x-path,3.)*charge*pow(frac(p.y*.007-t*.72),6.);
    }
    float2 cell=side-float2(433.,600.);
    if(abs(cell.x)<35.&&abs(cell.y)<55.){
        c+=blue*(stars(cell+float2(0,t*61.),12.,t,1.7)*3.2+.11*beacon)*charge;
    }
    if(p.y>775.){
        float2 floorUV=float2(q.x*.018,p.y*.35);
        float pattern=noise(floorUV+float2(0,t*.72));
        c+=blue*exp(-abs(q.x)*.004)*(.11+.23*pattern)*beacon*portal*_Mirror;
        c+=glow*.02;
    }
    c+=blue*(.09+.052*beacon)*spot(q,315.)*aperture*portal;
    c+=blue*.11*charge*spot(cell,69.);
    float dust=stars(p+float2(6.*sin(t*.45),t*16.),46.,t,1.56);
    dust+=stars(p+float2(-t*4.,t*27.),77.,t,2.16);
    c+=_Mist*dust*float3(1.,.77,.33)*smoothstep(290.,530.,p.y)*(.37+.86*charge);
    c*=scene;
    c+=float3(.6,.87,1.)*flare*spot(q,378.)*1.32;
    // Contrast behind the transparent lettering and the ready prompt.
    c*=1.-.89*_Brand*(1.-smoothstep(108.,258.,p.y))*(1.-smoothstep(287.,622.,abs(q.x)));
    float motto=(1.-smoothstep(302.,409.,abs(q.x)))*(1.-smoothstep(15.,32.,abs(p.y-190.)));
    c=lerp(c,float3(.002,.004,.018),motto*.96*_Brand*(1.-_Menu));
    float sides=abs(q.x);
    c+=float3(.85,.48,.11)*motto*step(309.,sides)*band((sides-344.)*.41,14.)*band(p.y-190.,1.4)*_Brand;
    c*=1.-.967*smoothstep(824.,893.,p.y);
    c*=1.-.4*smoothstep(549.,938.,length(q));
    c*=1.-_Menu*(.27+.61*spot(q*float2(1.06,1.),319.));
    return float4(c,1.);
 }
 ENDCG
 }
 }
}
