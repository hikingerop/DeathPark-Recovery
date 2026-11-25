from mesh306 import *
import math

def packed(r,flt):
 n=r.v('I');span,start=r.v('ff') if flt else (0,0);size=r.v('I');assert size<=len(r.b)-r.p;data=r.b[r.p:r.p+size];r.p+=size;r.align();bits=r.v('B');r.align();assert bits<=32 and n<=20000000 and size >= (n*bits+7)//8 and size <= (n*bits+7)//8+3,(n,size,bits)
 if not n:return np.array([],dtype=float if flt else np.int64),bits,span
 if not bits: x=np.zeros(n,dtype=np.uint64)
 else:
  # pad for vectorized unaligned 64-bit reads
  buf=np.frombuffer(data+b'\0'*8,dtype=np.uint8);off=np.arange(n,dtype=np.int64)*bits;byte=off//8;shift=(off%8).astype(np.uint64);acc=np.zeros(n,dtype=np.uint64)
  for i in range(5):acc |= buf[byte+i].astype(np.uint64) << (8*i)
  x=(acc>>shift)&((1<<bits)-1)
 if flt:return (x.astype(float)* (span/((1<<bits)-1)) + start if bits else np.full(n,start)),bits,span
 return x.astype(np.int64),bits,span

def compressed(b):
 r=R(b);name=r.s();subs=r.arr(lambda:r.v('6I6f'));s=r.p;r.p=s+40;fmt=r.v('I');n=r.v('I');assert fmt in (0,1) and n==0;assert r.v('I')==0 and r.v('I')==14;assert r.b[r.p:r.p+56]==bytes(56);r.p+=56;assert r.v('I')==0
 fields={};meta={}
 for key,flt in [('positions',1),('uv',1),('normals',1),('tangents',1),('weights',0),('normalSigns',0),('tangentSigns',0),('colors',1),('boneIndices',0),('triangles',0)]:
  ar,bits,span=packed(r,flt);fields[key]=ar;meta[key]={'count':len(ar),'bits':bits,'span':span}
 info=r.v('I');meta['uvInfo']=info;meta['end']=r.p;nv=len(fields['positions'])//3;assert nv>0 and len(fields['positions'])==nv*3;attrs={0:fields['positions'].reshape(-1,3)};offset=0
 if info:
  for i in range(8):
   nib=(info>>(i*4))&15
   if nib&4:
    dim=(nib&3)+1;attrs[4+i]=fields['uv'][offset:offset+nv*dim].reshape(nv,dim);offset+=nv*dim
  assert offset==len(fields['uv'])
 elif len(fields['uv']):
  assert len(fields['uv']) in (nv*2,nv*4);attrs[4]=fields['uv'][:nv*2].reshape(nv,2)
  if len(fields['uv'])==nv*4:attrs[5]=fields['uv'][nv*2:].reshape(nv,2)
 for k,sgn,idx in [('normals','normalSigns',1),('tangents','tangentSigns',2)]:
  if len(fields[k]):
   xy=fields[k].reshape(nv,2);z=np.sqrt(np.maximum(0,1-np.sum(xy**2,axis=1)));sign=fields[sgn].reshape(nv,-1);assert sign.shape[1]==(1 if idx==1 else 2);xyz=np.column_stack([xy,z*np.where(sign[:,0]>0,1,-1)]);length=np.linalg.norm(xyz,axis=1);xyz/=np.where(length>0,length,1)[:,None];attrs[idx]=xyz if idx==1 else np.column_stack([xyz,np.where(sign[:,1]>0,1,-1)])
 if len(fields['colors']):attrs[3]=fields['colors'].reshape(nv,4)
 assert all(np.isfinite(a).all() for a in attrs.values());ix=fields['triangles'].astype('<u2' if fmt==0 else '<u4');assert np.array_equal(ix,fields['triangles'])
 for sub in subs:
  first,count,topo,base,fv,num=sub[:6];assert topo==0 and count%3==0 and first%ix.itemsize==0 and first//ix.itemsize+count<=len(ix);ar=ix[first//ix.itemsize:first//ix.itemsize+count].astype(np.int64)+base;assert len(ar)==0 or (ar.min()>=fv and ar.max()<fv+num<=nv)
  if len(ar):
   lo=attrs[0][ar].min(0);hi=attrs[0][ar].max(0);center=np.array(sub[6:9]);extent=np.array(sub[9:12]);tol=max(1e-4,meta['positions']['span']/max(1,(1<<meta['positions']['bits'])-1)*2);assert np.all(lo>=center-extent-tol) and np.all(hi<=center+extent+tol),(name,lo,hi,center,extent,tol)
 return name,subs,attrs,ix,r.p,meta
if __name__=='__main__':
 o=objects('sharedassets3.assets');out=[];bad=[]
 for p,(c,b) in o.items():
  if c!=43:continue
  try:
   name,subs,a,ix,end,meta=compressed(b);out.append(dict(pathId=p,name=name,vertices=len(a[0]),channels={str(i):v.shape[1] for i,v in a.items()},indices=len(ix),**meta))
  except Exception as e:bad.append((p,str(e)))
 print('packed',len(out),'uv2',sum('5' in x['channels'] for x in out),'bad',len(bad),bad[:15]);print(out[:1]);open('/tmp/packed309.json','w').write(json.dumps(dict(meshes=out,failed=bad),indent=2))
