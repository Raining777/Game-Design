#include <CoreGraphics/CoreGraphics.h>
#include <ImageIO/ImageIO.h>
#include <cmath>
#include <cstring>
#include <cstdio>
#include <algorithm>
using namespace std;
using V = CGPoint;
const double pi=M_PI;
V operator+(V a,V b){return {a.x+b.x,a.y+b.y};}
V operator-(V a,V b){return {a.x-b.x,a.y-b.y};}
V operator*(V a,double b){return {a.x*b,a.y*b};}
double len(V v){return hypot(v.x,v.y);}
double mix(double a,double b,double t){return a+(b-a)*t;}
double smooth(double a,double b,double x){x=clamp((x-a)/(b-a),0.,1.);return x*x*(3-2*x);}
CFURLRef url(const char* path){return CFURLCreateFromFileSystemRepresentation(nullptr,(const UInt8*)path,strlen(path),false);}
CGImageRef readImg(const char* s){
 auto u=url(s);auto source=CGImageSourceCreateWithURL(u,0);if(!source){fprintf(stderr,"not found: %s\n",s);exit(2);}
 auto img=CGImageSourceCreateImageAtIndex(source,0,0); CFRelease(source);CFRelease(u);return img;
}
CGColorSpaceRef cs=CGColorSpaceCreateWithName(kCGColorSpaceSRGB);
CGContextRef canvas(int w,int h){
 auto c=CGBitmapContextCreate(0,w,h,8,0,cs,kCGImageAlphaPremultipliedLast);
 CGContextTranslateCTM(c,0,h);CGContextScaleCTM(c,1,-1);CGContextSetInterpolationQuality(c,kCGInterpolationHigh);return c;
}
void save(CGContextRef c,const char* name){
 auto out=url(name);auto d=CGImageDestinationCreateWithURL(out,CFSTR("public.png"),1,0);
 auto im=CGBitmapContextCreateImage(c);CGImageDestinationAddImage(d,im,0);if(!CGImageDestinationFinalize(d))exit(3);
 CGImageRelease(im);CFRelease(d);CFRelease(out);
}
void blit(CGContextRef c,CGImageRef im,double x,double y,double w,double h){
 CGContextSaveGState(c);CGContextTranslateCTM(c,x,y+h);CGContextScaleCTM(c,1,-1);
 CGContextDrawImage(c,CGRectMake(0,0,w,h),im);CGContextRestoreGState(c);
}
void ambient(CGContextRef c,V p,double rx,double ry,double a){
 CGContextSaveGState(c);CGContextTranslateCTM(c,p.x,p.y);CGContextScaleCTM(c,rx,ry);
 CGFloat colors[]={.042,.045,.16,a, .075,.075,.20,a*.56, .08,.08,.22,0}, stop[]={0,.47,1};
 auto g=CGGradientCreateWithColorComponents(cs,colors,stop,3);
 CGContextDrawRadialGradient(c,g,CGPointZero,0,CGPointZero,1,0);
 CGGradientRelease(g);CGContextRestoreGState(c);
}
#include <vector>
#include <array>
using namespace std;
// Render two-layer painted anatomy from a pulsing bell and five linked trailing arms.
using Color = float __attribute__((ext_vector_type(4)));
using Byte4 = unsigned char __attribute__((ext_vector_type(4)));
constexpr int W=384,H=320,S=2;
constexpr int WW=W*S, HH=H*S;
Color tex[1024][1536],layer[HH][WW];
auto source=readImg("out/Source/Jelly-Parts.png"),sea=readImg("sea.png");
void prepare(){
 auto c=canvas(1536,1024);blit(c,source,0,0,1536,1024);
 for(int y=0;y<1024;y++){
  auto row=(Byte4*)((unsigned char*)CGBitmapContextGetData(c)+y*CGBitmapContextGetBytesPerRow(c));
  for(int x=0;x<1536;x++){
   Color s=__builtin_convertvector(row[x],Color)/255.f;
   tex[y][x]=s.w<.035f ? Color{} : s;
  }
 }
 CGContextRelease(c);
}
struct Box{
 float x,y,w,h;
 Color sample(float u,float v)const{
  if(u<0 || u>1 || v<0 || v>1)return Color{};
  float a=x+w*u,b=y+h*v;int j=int(a),k=int(b);
  float s=a-j,t=b-k;
  return (tex[k][j]*(1.f-s)+tex[k][j+1]*s)*(1.f-t)+(tex[k+1][j]*(1.f-s)+tex[k+1][j+1]*s)*t;
 }
};
struct Paint{Box sleep,light;Color sample(float u,float v,float lit)const{
 if(lit==0)return sleep.sample(u,v);
 if(lit==1)return light.sample(u,v);
 return sleep.sample(u,v)*(1-lit)+light.sample(u,v)*lit;
}};
Paint dome={{62,65,673,354},{776,65,696,352}},
  leftArm={{71,536,143,310},{801,527,162,318}},
  rightArm={{445,536,135,330},{1210,530,139,328}},
  middle={{225,522,176,493},{970,521,186,494}},
  thread={{622,546,81,270},{1396,546,80,270}};
inline void over(int x,int y,Color color){
 layer[y][x]=color+layer[y][x]*(1-color.w);
}
struct Motion{
 double p,lum,close,force,tip,move,offset,flash,spread;
 Motion(int f){
  bool rise=f>=16&&f<24, hit=f>=40&&f<52,fall=f>=52&&f<60;
  double steps=(f<16?f:f<24?f-23:f<40?f-24:f<52?f-51:f<60?f-59:(f-60)*4);
  p=steps*2*pi/16;
  double t=rise?(f-16.)/7:fall?(59.-f)/7:hit?(f-40.)/11:0;
  lum=f<16||f>=60?0:rise||fall?smooth(.06,.9,t):1;
  if(f>=60)lum=0;
  // Fast elastic rebound and a much slower fluid recoil.
  double compression[]={.19,.72,1.,.64,.05,-.54,-.59,-.34,.035,.16,.075,0};
  double follow[]={0,.15,.55,.90,1,.51,-.12,-.52,-.44,-.24,-.09,0};
  double light[]={.04,.19,.53,.89,1,.91,.64,.36,.23,.11,.035,0};
  close=hit?compression[f-40]:0;
  force=hit?follow[f-40]:0;
  flash=hit?light[f-40]:0;
  double burst=rise?.14*sin(pi*t):fall?-.09*sin(pi*t):0;
  move=(.50+.50*lum)*sin(p)+burst;
  spread=.035*move+.214*close-.050*force+burst*.5;
  tip=move*3.1+2.2*lum*sin(p-.6);
  offset=close*29+move*1.05;
 }
 double span(double s)const{
  return 120*(1.+spread*(.26+.74*s));
 }
 double hCentre()const{return 118.-(1-lum)*6+move*-7+force*9;}
 double y(double u,double v)const{
  double depth=cos(u*1.5);
  return 63.+offset+v*(hCentre()-close*24)+pow(v,2)*(tip*sin(6*u+p-1.1)+4*force*depth)
    +9*close*depth*pow(1-v,2);
 }
};
void bell(Motion m){
 for(int y=20*S;y<235*S;y++)for(int x=21*S;x<363*S;x++){
  double ax=(x+.5)/S-192,ay=(y+.5)/S,v=(ay-63.-m.offset)/m.hCentre();
  if(v<-.34||v>1.35) continue;
  for(int k=0;k<4;k++){
   double z=ax/m.span(v);
   v+=(ay-m.y(z,v))/max(75.,m.hCentre()-m.close*24);
  }
  double z=ax/m.span(v);
  if(abs(z)>1||v<=0||v>=1)continue;
  double l=m.lum;
  if(l>0&&l<1) l=smooth(.14*v,.86+.14*v,l);
  if(v>.24&&v<.59&&abs(z)<.4)l=smooth(.38,.62,l);
  Color c=dome.sample(.5+.5*z,v,l);
  if(c.w<.001f)continue;
  // The light released by the pulse runs from the contact ring to the hem.
  double e=m.flash*(.07+.22*pow(v,2)+.25*exp(-74*pow(v-.20-.58*m.lum,2)));
  c.x+=e*.42*c.w;c.y+=e*c.w;c.z+=e*.81*c.w;
  over(x,y,c);
 }
}
// Every segment rotates relative to the water current. Preserve arc length
// as the waves travel from the broad shoulder to the delicate distal tips.
void arm(Motion m,int number){
 bool fine=abs(number)==2;
 int s=number>0?1:-1;
 const Paint& a=fine?thread:number==0?middle:number<0?leftArm:rightArm;
 double size=fine?28:number==0?50:48;
 double length=fine?55:number==0?130:91;
 double under=fine?.80:number==0?.81:.72;
 double attach=fine?.64:(number==0?.025:.30);
 double startX=192+attach*s*m.span(under);
 double startY=m.y(s*attach,under);
 double phi=number*.57+(fine?1.2:0.);
 double c=(fine?-.25:0.);
 const double dt=1./64;
 for(int j=0;j<64;j++){
  double v=(j+.5)*dt;
  double bend=sin(m.p-v*3.65+phi);
  double hyd=.30+.7*sin(v*1.70);
  double ang=.08*s+(.29+.10*m.lum)*hyd*bend +.23*sin(2*m.p-4*v+phi)*v
    +(.35*m.force-.12*m.close)*s+.08*sin(m.p+phi);
  if(fine)ang+=s*(.08+.34*m.force)+.22*sin(2*m.p-6*v);
  if(number==0) ang-=.042;
  double azimuth=.49*sin(phi-2.4*v+m.p)*v;
  double x2=startX+length*dt*sin(ang)*cos(azimuth);
  double y2=startY+length*dt*cos(ang)*cos(azimuth);
  double width=size*(.97+.065*cos(azimuth*3.+phi))*(1+.08*m.force);
  int x0=max(0,int(S*(startX-width-2))),x1=min(WW,int(S*(startX+width+2)));
  for(int y=max(0,int(startY*S));y<min(HH,int(y2*S)+1);y++){
   double t=((y+.5)/S-startY)/(y2-startY);if(t<0||t>=1)continue;
   double yy=(j+t)*dt;
   double centre=mix(startX,x2,t);
   double pin=fine?.326:number==0?.714:number<0?.72:.41;
   double k= fine?s:1;
   for(int x=x0;x<x1;x++){
    double u=((x+.5)/S-centre)*k/width+pin;
    if(u<0||u>=1)continue;
    double lit=smooth(.22*yy,.77+.23*yy,m.lum);
    Color color=a.sample(u,yy,lit);
    float b=(.67+.32*smooth(.0,.35,yy))*(1.-.15*abs(azimuth));
    color.x*=b;color.y*=b;color.z*=b;
    color.y+=m.flash*.28*yy*color.w;
    color.z+=m.flash*.20*yy*color.w;
    over(x,y,color);
   }
  }
  startX=x2;startY=y2;
 }
}
void paint(CGContextRef c,int f){
 Motion m(f);memset(layer,0,sizeof layer);
 for(int n:{-2,2,-1,1,0})arm(m,n);
 bell(m);
 auto line=(unsigned char*)CGBitmapContextGetData(c);
 for(int y=0;y<HH;y++){
  auto row=(Byte4*)(line+y*CGBitmapContextGetBytesPerRow(c));
  for(int x=0;x<WW;x++){
   auto s=layer[y][x];float alpha=clamp(s.w,0.f,1.f);
   if(m.lum>0){
    double u=(x+.5)/S-192,v=(y+.5)/S;
    double br=m.lum*(.17+.15*m.flash)*exp(-pow((v-m.y(u/120,.8))/31,2)-pow(u/133,6));
    float g=br*(1.-alpha);s+=Color{.15f*g,.91f*g,.99f*g,g};alpha+=g;
   }
   row[x]=Byte4{(unsigned char)(.5f+255*clamp(s.x,0.f,alpha)),(unsigned char)(.5f+255*clamp(s.y,0.f,alpha)),(unsigned char)(.5f+255*clamp(s.z,0.f,alpha)),(unsigned char)(.5f+255*alpha)};
  }
 }
}
void ocean(CGContextRef c){
 blit(c,sea,-1720,-114,2820,940);
 CGContextSetRGBFillColor(c,.01,.045,.122,.40);CGContextFillRect(c,CGRectMake(0,0,1050,1050));
}
int main(int argc,char**argv){
 prepare();
 auto sheet=canvas(W*8,H*8),grid=canvas(960,780);ocean(grid);
 int q=0;
 for(int i=0;i<64;i++){
  bool view=(i==0||i==18||i==27||i==41||i==42||i==45||i==49||i==56||i==63);
  if(argc>1&&!view)continue;
  auto c=canvas(WW,HH);paint(c,i);auto pic=CGBitmapContextCreateImage(c);
  blit(sheet,pic,(i%8)*W,(i/8)*H,W,H);
  if(view){blit(grid,pic,(q%3)*320,(q/3)*260-16,320,266.6667);q++;}
  if(argc==1){
   auto preview=canvas(512,472);ocean(preview);
   blit(preview,pic,-32,-28,576,480);
   char name[80];snprintf(name,sizeof name,"frames/%02d.png",i);save(preview,name);CGContextRelease(preview);
  }
  CGImageRelease(pic);CGContextRelease(c);
 }
 save(grid,"poses.png");if(argc==1)save(sheet,"JellyMotion.png");
}
