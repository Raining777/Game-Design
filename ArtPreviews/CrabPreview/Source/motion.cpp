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
auto parts=readImg("out/Source/Crab-Parts.png");
struct Piece{
 CGImageRef im;
 double l,t,w,h;
 Piece(int left,int top,int right,int bottom):l(left),t(top),w(right-left),h(bottom-top){im=CGImageCreateWithImageInRect(parts,CGRectMake(l,t,w,h));}
 void draw(CGContextRef c,V pos,V pivot,double sx,double sy,double a=0){
  CGContextSaveGState(c);CGContextTranslateCTM(c,pos.x,pos.y);CGContextRotateCTM(c,a);CGContextScaleCTM(c,sx,sy);
  blit(c,im,l-pivot.x,t-pivot.y,w,h);CGContextRestoreGState(c);
 }
 void link(CGContextRef c,V start,V end,V pin,V tip,double thick){
  auto delta=end-start, axis=tip-pin;
  double factor=len(delta)/len(axis);
  CGContextSaveGState(c);CGContextTranslateCTM(c,start.x,start.y);
  CGContextRotateCTM(c,atan2(delta.y,delta.x));CGContextScaleCTM(c,factor,thick);
  CGContextRotateCTM(c,-atan2(axis.y,axis.x));
  blit(c,im,l-pin.x,t-pin.y,w,h);CGContextRestoreGState(c);
 }
};
Piece body(117,0,1423,673),claw(4,688,567,1024),eye(570,685,778,1004),lid(789,685,998,1005),
 thigh(1000,708,1298,981),toe(1300,681,1536,1018);
void rig(CGContextRef c,int f){
 double t=(f-12.)/12.,phase=t*2*pi;
 bool closing=f>=36;
 double wake=f<12?f/11.:closing?(47-f)/11.:1;
 double move=smooth(.50,.99,wake);
 double height=smooth(.42,.93,wake);
 double foot=smooth(.075,.57,wake);
 double rise=sin(pi*smooth(.43,1.,wake));
 double top=281+move*(6*cos(phase*2)+2*sin(phase))-8*rise;
 double bottom=1099-height*60+move*6*cos(phase*2);
 double cx=960+move*5*sin(phase);
 double bx=1.06,by=(bottom-top)/642;
 // Solve each leg as a hip-knee-toe chain. Each planted foot advances backwards
 // at the same rate as the patrol's forward speed, then lifts for its return.
 for(int side:{-1,1}){
  CGContextSaveGState(c);CGContextTranslateCTM(c,cx,0);CGContextScaleCTM(c,-side,1);
  for(int j=2;j>=0;j--){
   double u=t+ .235*j+(side>0?.51:0.);u-=floor(u);
   constexpr double contact=.42, distance=533.333;
   double dx=distance*(contact*.5-u),up=0;
   if(u>contact){
    double s=(u-contact)/(1-contact);
    dx+=distance*s*s*(3.-2*s);
    up=(83+12*j)*pow(sin(s*pi),2.);
   }
   double x=(j==2?739:j==1?555:370)+side*move*dx;
   double spread=smooth(.06+.04*(2-j),.79+.04*(2-j),wake);
   V hip={-mix(140+48*j,259+122*j,spread),mix(687.,857.-25*j,spread)};
   V end={-mix(188.+35*j,x,spread),mix(808.,1100.,foot)-up*move};
   V vec=end-hip;double d=len(vec);
   double L1=(149+24*j)*mix(.59,1.,spread),L2=(197+36*j)*mix(.59,1.,spread);
   double along=(d*d+L1*L1-L2*L2)/(2*d);
   V k=hip+vec*(along/d)+V{-vec.y,vec.x}*(sqrt(max(0.,L1*L1-along*along))/d);
   double weight=(.77+.115*j)*mix(.63,1.,spread);
   thigh.link(c,hip,k,{1206,814},{1082,895},weight);
   toe.link(c,k,end,{1447,763},{1336,991},weight);
  }
  CGContextRestoreGState(c);
 }
 body.draw(c,{cx,top},{768,10},bx,by);
 // Shell edge occludes the withdrawing claws. Use the same curve on both sides.
 for(int side:{-1,1}){
  CGContextSaveGState(c);
  CGContextTranslateCTM(c,cx,0);CGContextScaleCTM(c,-side,1);
  double open=smooth(.12+(side>0?.065:0),.88,wake);
  double sway=move*sin(phase+side*1.48);
  double w=move*cos(phase+side*1.48);
  V hinge={-mix(357.,431.,open)-w*11,mix(448.,818.,open)+sway*21-19*rise};
  double rotation=mix(.39,-.012,open)+.082*w-.085*rise;
  double k=mix(.72,.899,open);
  CGContextBeginPath(c);
  CGContextMoveToPoint(c,-670,top+401*by);
  CGContextAddCurveToPoint(c,-530,top+497*by,-531,top+355*by,-398,top+350*by);
  CGContextAddCurveToPoint(c,-303,top+367*by,-182,top+291*by,0,top+297*by);
  CGContextAddLineToPoint(c,79,top+298*by);
  CGContextAddLineToPoint(c,110,1140);
  CGContextAddLineToPoint(c,-670,1140);
  CGContextClosePath(c);CGContextClip(c);
  ambient(c,{hinge.x+139,hinge.y+83},254,127,.35*open);
  claw.draw(c,hinge,{86,843},k,k*1.04,rotation);
  CGContextRestoreGState(c);
 }
 // Eyestalks telescope under the moss lip with different anticipation times.
 for(int s:{-1,1}){
  double timing=(s==-1?.045:.0);
  double e=smooth(.035+timing,.70+timing,wake);
  double bounce=sin(pi*smooth(.37+timing,1,wake));
  double sway=move*3.6*sin(phase*2+s*.47);
  double x=cx+s*(308+15*e)+move*3*cos(phase);
  double y=top+151;
  ambient(c,{x,y+1},64,14,e*.4);
  CGContextSaveGState(c);
  CGContextBeginPath(c);CGContextMoveToPoint(c,x-150,y-328);
  CGContextAddLineToPoint(c,x+154,y-328);CGContextAddLineToPoint(c,x+154,y-32);
  CGContextAddQuadCurveToPoint(c,x,y+38,x-150,y-32);CGContextClosePath(c);CGContextClip(c);
  V base={x,y+218*(1-e)-25*bounce+sway};
  double angle=s*.115+.029*move*sin(phase+s*.28)+.055*bounce;
  bool blink=wake<(closing?.66:.40)+timing;
  if(blink)lid.draw(c,base,{880,984},.716,.718,angle);
  else eye.draw(c,base,{653,984},.716,.718,angle);
  CGContextRestoreGState(c);
 }
}

auto sea=readImg("sea.png"),rock=readImg("pebbles.png");
void stage(CGContextRef c,int f,int w,int h,double x,bool flip=false,double pan=0){
 CGContextSaveGState(c);
 CGContextScaleCTM(c,w/640.,h/400.);
 blit(c,sea,-1590-pan*.14,-312,3024,1008);
 CGContextSetRGBFillColor(c,.006,.085,.18,.32);
 CGContextFillRect(c,CGRectMake(0,0,640,400));
 blit(c,rock,-457-pan,62,1950,650);
 ambient(c,{x,336},232,28,.58);
 CGContextTranslateCTM(c,x,336);CGContextScaleCTM(c,(flip?-1:1)*.263,.263);
 CGContextTranslateCTM(c,-960,-1100);
 rig(c,f);
 CGContextRestoreGState(c);
}
int main(int argc,char **argv){
 bool draft=argc>1;
 auto atlas=canvas(384*8,256*6);auto inspect=canvas(360*3,225*3);
 int j=0;
 for(int i=0;i<48;i++){
  if(i==0||i==3||i==5||i==7||i==11||i==14||i==17||i==20||i==43){
   CGContextSaveGState(inspect);CGContextClipToRect(inspect,CGRectMake((j%3)*360,(j/3)*225,360,225));
   CGContextTranslateCTM(inspect,(j%3)*360,(j/3)*225);
   stage(inspect,i,360,225,320);CGContextRestoreGState(inspect);j++;
  }
  if(draft)continue;
  auto rgba=canvas(768,512);CGContextScaleCTM(rgba,.4,.4);rig(rgba,i);
  auto cell=CGBitmapContextCreateImage(rgba);
  blit(atlas,cell,(i%8)*384,(i/8)*256,384,256);CGImageRelease(cell);CGContextRelease(rgba);
  auto preview=canvas(640,400);stage(preview,i,640,400,320);
  char path[80];snprintf(path,sizeof path,"frames/frame%02d.png",i);save(preview,path);CGContextRelease(preview);
 }
 save(inspect,"poses.png");
 if(!draft){
  save(atlas,"CrabMotion.png");
  for(int k=0; k<144;k++){
   int n=k%72;
   // The preview camera follows part of the sidestep. Start and finish at rest.
   int f=n<12?n:n>=60?n-24:12+(n-12)%24;
   double d=clamp((n-12)/47.,0.,1.);
   if(k>=72)d=1-d;
   double x=246+148*d;
   auto preview=canvas(640,400);stage(preview,f,640,400,x,k>=72,-206+412*d);
   char path[80];snprintf(path,sizeof path,"frames/show%02d.png",k);save(preview,path);CGContextRelease(preview);
  }
 }
 return 0;
}
