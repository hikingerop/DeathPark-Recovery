from p305 import *
import numpy as np
from functools import lru_cache
@lru_cache(None)
def objects(f):return parse(f)[0]
def ext(f):
 _,t=parse(f);r=R(t);n=r.count();r.p+=n*12;n=r.count();out=[f]
 for i in range(n):
  assert r.v('B')==0;r.p+=20;end=t.index(0,r.p);out.append(t[r.p:end].decode());r.p=end+1
 return out

def mesh(b):
 r=R(b);name=r.s();n=r.count();subs=[r.v('6I6f') for _ in range(n)];start=r.p
 # stripped Android mesh header fixed for non-skinned meshes with no blend shapes or bindposes etc
 # Find channel table by format and exact vertex byte count, require one hit.
 hits=[];key=b'\x0e\0\0\0\0\0\0\x03';p=b.find(key,start)
 while p>=0:
  if p%4==0 and p+64<=len(b):
   ch=[tuple(b[p+4+i*4:p+8+i*4]) for i in range(14)];nv=struct.unpack_from('<I',b,p-4)[0];nb=struct.unpack_from('<I',b,p+60)[0]
   active=[x for x in ch if x[3]]
   if all(x[0]==0 and x[2]==0 and 1<=x[3]<=4 for x in active) and nv and nv<10000000:
    stride=max(x[1]+4*x[3] for x in active)
    if nb==nv*stride and p+64+nb<=len(b) and all(s[4]+s[5]<=nv for s in subs):hits.append((p,nv,nb,ch,stride))
  p=b.find(key,p+1)
 if len(hits)!=1:raise ValueError(f'{name}: {len(hits)} vertex candidates')
 p,nv,nb,ch,stride=hits[0];v=np.frombuffer(b,dtype='<f4',count=nb//4,offset=p+64).reshape(nv,stride//4)
 attrs={i:v[:,x[1]//4:x[1]//4+x[3]] for i,x in enumerate(ch) if x[3]}
 # fixed index layout validated by size, topology, and referenced indices
 ix_fmt=struct.unpack_from('<I',b,start+40)[0];sz=struct.unpack_from('<I',b,start+44)[0];off=start+48
 # inspect: previous sample start=232 index length at 276 => +44, fmt at 272
 assert ix_fmt in (0,1) and (off+sz+3)&~3==p-4,(name,ix_fmt,sz,off,p)
 ix=np.frombuffer(b,dtype='<u2' if ix_fmt==0 else '<u4',count=sz//(2 if ix_fmt==0 else 4),offset=off);isize=ix.dtype.itemsize
 for s in subs:
  first,count,topo,base,firstv,nverts=s[:6];assert first%isize==0 and first//isize+count<=len(ix) and topo==0 and count%3==0
  ar=ix[first//isize:first//isize+count].astype(np.int64)+base
  assert len(ar)==0 or (ar.min()>=firstv and ar.max()<firstv+nverts),(name,s[:6],ar.min(),ar.max())
 return name,subs,attrs,ix,p
if __name__=='__main__':
 o=objects('level3');print(ext('level3'));good={};bad={}
 for p,(c,b) in o.items():
  if c==43:
   try:good[p]=mesh(b)
   except Exception as e:bad[p]=str(e)
 print('good',len(good),'uv2',sum(5 in m[2] for m in good.values()),'bad',bad)
 print('sum verts',sum(len(m[2][0]) for m in good.values()))
