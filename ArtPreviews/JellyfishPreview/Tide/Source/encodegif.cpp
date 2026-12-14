#include <CoreGraphics/CoreGraphics.h>
#include <ImageIO/ImageIO.h>
#include <cstdio>
#include <cmath>
#include <cstdint>
#include <cstdlib>
#include <cstring>
#include <vector>
#include <array>
#include <algorithm>
using namespace std;
using u=unsigned char;
using RGB=array<double,3>;
using Bytes=vector<u>;
int W,H;
void fail(const char*m){fprintf(stderr,"GIF: %s\n",m);exit(1);}
struct Bin {double n=0; RGB sum{};};
vector<Bin> hist(262144);
int key(const u* p){return (p[0]>>2)*4096+(p[1]>>2)*64+(p[2]>>2);}
Bytes readframe(const char*path){
 auto url=CFURLCreateFromFileSystemRepresentation(0,(const UInt8*)path,strlen(path),0);
 auto src=CGImageSourceCreateWithURL(url,0); CFRelease(url);
 if(!src)fail(path);
 auto im=CGImageSourceCreateImageAtIndex(src,0,0); CFRelease(src);
 if(!im)fail(path);
 if(!W){W=CGImageGetWidth(im);H=CGImageGetHeight(im);}
 if(W!=CGImageGetWidth(im)||H!=CGImageGetHeight(im)||W>65535||H>65535)fail("Wrong dimensions");
 Bytes data(W*H*4);
 auto cs=CGColorSpaceCreateWithName(kCGColorSpaceSRGB);
 auto ctxt=CGBitmapContextCreate(data.data(),W,H,8,W*4,cs,kCGImageAlphaPremultipliedLast|kCGBitmapByteOrder32Big);
 if(!ctxt)fail("Bitmap creation");
 CGContextDrawImage(ctxt,CGRectMake(0,0,W,H),im);
 CGContextRelease(ctxt); CGColorSpaceRelease(cs); CGImageRelease(im);
 for(int i=0;i<W*H;++i){auto p=&data[i*4]; Bin &b=hist[key(p)]; ++b.n;for(int j=0;j<3;++j)b.sum[j]+=p[j];}
 return data;
}
RGB weight={.9,1.2,.85};
struct Box{
 vector<int> v; int axis; double score;
 void evaluate(){
   score=-1; if(v.size()<2)return;
   double count=0; RGB sum{},sq{};
   for(int idx:v){auto& b=hist[idx];count+=b.n;for(int j=0;j<3;++j){sum[j]+=b.sum[j];sq[j]+=b.sum[j]*b.sum[j]/b.n;}}
   for(int j=0;j<3;++j){double d=(sq[j]-sum[j]*sum[j]/count)*weight[j];if(d>score){axis=j;score=d;}}
 }
 Box split(){
  int a=axis; sort(v.begin(),v.end(),[a](int p,int q){return hist[p].sum[a]*hist[q].n < hist[q].sum[a]*hist[p].n;});
  double total=0,n=0,s=0,best=-1,overall=0; size_t cut=1;
  for(int idx:v){total+=hist[idx].n;overall+=hist[idx].sum[a];}
  for(size_t i=0;i+1<v.size();++i){
   auto& b=hist[v[i]]; n+=b.n;s+=b.sum[a];double e=s*s/n+(overall-s)*(overall-s)/(total-n);
   if(e>best){best=e;cut=i+1;}
  }
  Box b;b.v.assign(v.begin()+cut,v.end());v.resize(cut);evaluate();b.evaluate();return b;
 }
};
RGB palette[256];
vector<u> lut(hist.size());
void colors(){
 Box root;for(int i=0;i<hist.size();++i)if(hist[i].n)root.v.push_back(i);
 root.evaluate();vector<Box> boxes{root};boxes.reserve(256);
 while(boxes.size()<256){
  auto &b=*max_element(boxes.begin(),boxes.end(),[](auto &a,auto& b){return a.score<b.score;});
  if(b.score<0)break;boxes.push_back(b.split());
 }
 for(int j=0;j<boxes.size();++j)for(int i:boxes[j].v)lut[i]=j;
 for(int pass=0;pass<5;pass++){
  Bin sums[256];
  for(int i:root.v){auto& b=sums[lut[i]];b.n+=hist[i].n;for(int c=0;c<3;c++)b.sum[c]+=hist[i].sum[c];}
  for(int j=0;j<boxes.size();j++)if(sums[j].n>0)for(int c=0;c<3;c++)palette[j][c]=round(sums[j].sum[c]/sums[j].n);
  for(int i:root.v){
   RGB x=hist[i].sum;for(auto& v:x)v/=hist[i].n;double best=1e9;
   for(int j=0;j<boxes.size();j++){double score=0;for(int c=0;c<3;c++){double d=x[c]-palette[j][c];score+=d*d*weight[c];}
   if(score<best){best=score;lut[i]=j;}}
  }
 }
}
FILE* f;
void byteout(int b){fputc(b,f);}
void wordout(int b){byteout(b&255);byteout((b>>8)&255);}
void block(const char*s){fwrite(s,1,strlen(s),f);}
void pack(const Bytes& data){
 Bytes packed; int nbits=9,next=258,acc=0,bits=0;
 auto code=[&](int c){acc|=c<<bits;bits+=nbits;while(bits>=8){packed.push_back(acc&255);acc>>=8;bits-=8;}};
 int keys[8192],values[8192];memset(keys,255,sizeof(keys));
 code(256);int prefix=lut[key(data.data())];
 for(size_t i=4;i<data.size();i+=4){
  int k=lut[key(data.data()+i)],pair=prefix*256+k,idx=(uint32_t(pair)*2654435761u)>>19;
  while(keys[idx]>=0 && keys[idx]!=pair)idx=(idx+1)&8191;
  if(keys[idx]>=0){prefix=values[idx];continue;}
  code(prefix);
  if(next==1<<nbits && nbits<12)++nbits;
  if(next<4096){keys[idx]=pair;values[idx]=next++;}
  else{code(256);next=258;nbits=9;memset(keys,255,sizeof(keys));}
  prefix=k;
 }
 code(prefix); if(next==1<<nbits && nbits<12)++nbits; code(257); if(bits)packed.push_back(acc&255);
 byteout(8);for(size_t i=0;i<packed.size();i+=255){int n=min<size_t>(255,packed.size()-i);byteout(n);fwrite(&packed[i],1,n,f);}byteout(0);
}
int main(int argc,char**argv){
 if(argc<4||argc%2)fail("usage: encodegif output.gif frame1.png delay1_cs [frame2.png delay2_cs ...]");
 vector<Bytes> frames;vector<int> delays;
 for(int i=2;i<argc;i+=2){frames.push_back(readframe(argv[i]));delays.push_back(atoi(argv[i+1]));}
 colors();f=fopen(argv[1],"wb");if(!f)fail(argv[1]);
 block("GIF89a");wordout(W);wordout(H);byteout(247);wordout(0);
 for(auto& rgb:palette)for(double c:rgb)byteout((int)c);
 block("\x21\xff\x0bNETSCAPE2.0\x03\x01");wordout(0);byteout(0);
 for(int i=0;i<frames.size();i++){
  block("\x21\xf9\x04\x04");wordout(delays[i]);wordout(0);
  byteout(44);wordout(0);wordout(0);wordout(W);wordout(H);byteout(0);pack(frames[i]);
 }
 byteout(59); if(fclose(f))fail("Write error");
 printf("%s  %d x %d, %zu frames, sRGB global palette, infinite loop\n",argv[1],W,H,frames.size());
}
