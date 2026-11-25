from p305 import *
import ctypes as C
l=C.CDLL('liblz4.so.1');l.LZ4_decompress_safe.argtypes=[C.c_void_p,C.c_void_p,C.c_int,C.c_int];l.LZ4_decompress_safe.restype=C.c_int
TARGETS=[('globalgamemanagers.assets',4,'Mobile/DiffuseX'),('sharedassets0.assets',953,'EG/Diffuse'),('sharedassets2.assets',123,'Mobile/Diffuse'),('sharedassets2.assets',127,'EG/Cutout'),('sharedassets2.assets',128,'EG/Normal Specular'),('sharedassets2.assets',129,'EG/Diffuse Color'),('sharedassets0.assets',937,'Skybox/6 Sided')]
def read_shader(b,n):
 r=R(b);r.s();props=r.arr(lambda:dict(name=r.s(),description=r.s(),attrs=r.arr(r.s),type=r.v('i'),flags=r.v('I'),default=r.v('ffff'),tex=r.s(),dim=r.v('i')))
 r.p=b.find(struct.pack('<i',len(n))+n.encode());assert r.s()==n; custom=r.s(); fallback=r.s(); assert r.v('III')==(0,0,0)
 pl=r.arr(lambda:r.v('I'));offs=r.arr(lambda:r.arr(lambda:r.v('I')));lens=r.arr(lambda:r.arr(lambda:r.v('I')));out=r.arr(lambda:r.arr(lambda:r.v('I')));size=r.v('I');blob=b[r.p:r.p+size];assert len(blob)==size and len(pl)==len(offs)==len(lens)==len(out);res=[]
 for p,off,le,ou in zip(pl,offs,lens,out):
  assert len(off)==len(le)==len(ou)==1
  a,k,v=off[0],le[0],ou[0];assert a+k<=size
  o=C.create_string_buffer(v);s=C.create_string_buffer(blob[a:a+k]);assert l.LZ4_decompress_safe(s,o,k,v)==v; data=o.raw
  count=struct.unpack_from('<I',data)[0];assert 4+12*count<=len(data)
  records=[]
  for i in range(count):
   pos,length,segment=struct.unpack_from('<III',data,4+12*i);assert segment==0 and pos>=4+12*count and pos+length<=len(data);records.append(data[pos:pos+length])
  res.append((p,k,v,records,data))
 return props,fallback,res
if __name__=='__main__':
 cache={f:parse(f)[0] for f in set(x[0] for x in TARGETS)}
 for f,p,n in TARGETS:
  props,fallback,res=read_shader(cache[f][p][1],n);print('\n',n)
  for plat,_,_,rec,data in res:
   print(plat,len(rec),sum(b'#version' in r for r in rec));
   if plat!=9:continue
   for r in rec:
    j=r.find(b'#version');
    if j<0:continue
    txt=r[j:].split(b'\x00')[0].decode(errors='replace');
    if 'FRAGMENT' in txt or 'gl_Frag' in txt or 'SV_Target' in txt:
     print(txt[:4500]);break
