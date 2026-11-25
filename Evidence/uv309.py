from packed309 import *
from scipy.spatial.transform import Rotation
from pathlib import Path
import io,csv
P=Path('/mnt/data/ParkProject_Unity_Stage31_1'); A=P/'Assets/ParkProject'; E=P/'Evidence';o=objects('level3');ex=ext('level3');desc=json.loads((A/'Metadata/glb_unity_import_descriptor.json').read_text());raw=(A/'Source/Level3_Recovered_Geometry.glb').read_bytes();n=struct.unpack_from('<I',raw,12)[0];d=json.loads(raw[20:20+n]);gb=raw[28+n:];matmap={m['name']:i for i,m in enumerate(desc['materials'])};t={};gidmap={}
for p,(c,b) in o.items():
 if c!=4:continue
 gid=struct.unpack_from('<iq',b)[1];q=struct.unpack_from('<4f',b,12);pos=struct.unpack_from('<3f',b,28);scale=struct.unpack_from('<3f',b,40);n=struct.unpack_from('<i',b,52)[0];assert len(b)==68+12*n;pa=struct.unpack_from('<iq',b,56+12*n);assert pa[0]==0;t[p]=(gid,q,pos,scale,pa[1]);gidmap[gid]=p
@lru_cache(None)
def world(p):
 gid,q,pos,scale,pa=t[p];mat=np.eye(4);mat[:3,:3]=Rotation.from_quat(q).as_matrix()*scale;mat[:3,3]=pos;return world(pa)@mat if pa else mat
@lru_cache(None)
def active(p):
 gid,q,pos,scale,pa=t[p];c,b=o[gid];assert c==1 and b[-1] in (0,1);return bool(b[-1]) and (active(pa) if pa else True)
@lru_cache(None)
def getmesh(f,p):
 b=objects(ex[f])[p][1]
 try:return mesh(b)
 except Exception:return compressed(b)[:5]
def access(i):
 a=d['accessors'][i];v=d['bufferViews'][a['bufferView']];dims={'VEC3':3,'VEC2':2,'SCALAR':1}[a['type']];return np.frombuffer(gb,dtype={5126:'<f4',5125:'<u4'}[a['componentType']],count=a['count']*dims,offset=v.get('byteOffset',0)+a.get('byteOffset',0)).reshape(-1,dims)
def keys(pos,uv):return list(map(tuple,np.rint(np.concatenate((pos,uv),axis=1)*10000).astype(np.int64)))
filters={struct.unpack_from('<iq',b)[1]:struct.unpack_from('<iq',b,12) for p,(c,b) in o.items() if c==33};look=collections.defaultdict(dict);stats=collections.Counter();details=[]
# Non-batched source candidates. Include unbaked meshes as blockers when their layout is readable.
for p,(c,b) in o.items():
 if c!=23:continue
 gid=struct.unpack_from('<iq',b)[1];idx=struct.unpack_from('<H',b,36)[0];n=struct.unpack_from('<i',b,72)[0];first,num=struct.unpack_from('<HH',b,76+12*n);f,mid=filters[gid]
 if num:continue
 if idx==0:stats['baked_nonbatch']+=1
 try:
  name,s,a,ix,off=getmesh(f,mid);m=world(gidmap[gid]);st=np.array(struct.unpack_from('<4f',b,40));assert len(s)==n and 4 in a
  ks=keys(a[0].astype(float)@m[:3,:3].T+m[:3,3],a[4]);v=a[5]*st[:2]+st[2:] if 5 in a and idx==0 else None
  if idx==0:stats['baked_readable']+=1
 except Exception as err:
  if idx==0:details.append(dict(renderer=p,mesh=mid,file=ex[f],reason=str(err)))
  continue
 for j in range(n):
  mf,mp=struct.unpack_from('<iq',b,76+12*j);mi=matmap.get('Unity_'+ex[mf]+'_'+str(mp));
  if mi is None:continue
  s0=s[j];inds=(ix[s0[0]//ix.itemsize:s0[0]//ix.itemsize+s0[1]].astype(np.int64)+s0[3]).reshape(-1,3);src=look[mi]
  for tr in inds:
   order=sorted(tr,key=lambda i:ks[i]);k=tuple(ks[i] for i in order)
   if len(set(k))<3:continue
   val=tuple(map(tuple,v[order].tolist())) if v is not None and np.isfinite(v[order]).all() and (v[order]>=-0.001).all() and (v[order]<=1.001).all() else None
   if k in src:
    old=src[k]
    if old is None or val is None or np.max(np.abs(np.array(old)-val))>1e-5:src[k]=None
   else:src[k]=val
   if val is not None:stats['source_valid_triangles']+=1
# Preserve old patch, add only exact new matches with no conflicts at existing vertices.
b=(A/'Source/stage308_uv2_patch.bytes').read_bytes();r=io.BytesIO(b);assert r.read(4)==b'P308';count=struct.unpack('<I',r.read(4))[0];prev={}
for _ in range(count):
 i,j,nv,nt=struct.unpack('<4i',r.read(16));uv=np.frombuffer(r.read(nv*8),'<f4').reshape(nv,2).copy();ids=np.frombuffer(r.read(nt*4),'<i4').copy();prev[i,j]=(uv,ids)
assert r.read()==b'';out={};records=[]
for i,m in enumerate(d['meshes']):
 if not m['name'].startswith('Original_merged_'):continue
 for j,p in enumerate(m['primitives']):
  at=p['attributes'];ind=access(p['indices']).ravel().reshape(-1,3);pos=access(at['POSITION']).copy();pos[:,2]*=-1;nv=len(pos);res,old=prev.get((i,j),(np.zeros((nv,2),'<f4'),np.zeros(0,'<i4')));res=res.copy();assigned=np.zeros(nv,bool);assigned[ind[old].ravel()]=True;oldset=set(old);good=[];newvalues={};amb=set()
  if 'TEXCOORD_0' in at and look.get(p['material']):
   uv=access(at['TEXCOORD_0']).copy();uv[:,1]=1-uv[:,1];ks=keys(pos,uv);src=look[p['material']]
   for ti,tr in enumerate(ind):
    if ti in oldset:continue
    order=sorted(tr,key=lambda q:ks[q]);k=tuple(ks[q] for q in order);v=src.get(k)
    if v is None:continue
    if any(assigned[q] and np.max(np.abs(res[q]-x))>1e-5 for q,x in zip(order,v)):stats['existing_uv_conflicts']+=1;continue
    for q,x in zip(order,v):
     if q in newvalues and np.max(np.abs(np.array(newvalues[q])-x))>1e-5:amb.add(q)
     newvalues[q]=x
    good.append(ti)
  good=[k for k in good if not any(q in amb for q in ind[k])];
  for k in good:
   for q in ind[k]:
    if not assigned[q]:res[q]=newvalues[q]
  if len(old) or good:out[i,j]=(res,np.array(sorted(list(old)+good),'<i4'))
  if good:records.append(dict(mesh=i,primitive=j,added=len(good)))
  stats['added']+=len(good)
assert all(k in out and set(v[1]).issubset(set(out[k][1])) for k,v in prev.items())
patch=io.BytesIO();patch.write(b'P309');patch.write(struct.pack('<I',len(out)))
for (i,j),(uv,ids) in sorted(out.items()):
 assert np.isfinite(uv).all();patch.write(struct.pack('<4i',i,j,len(uv),len(ids)));patch.write(uv.astype('<f4').tobytes());patch.write(ids.tobytes())
(A/'Source/stage309_uv2_patch.bytes').write_bytes(patch.getvalue());report=dict(stats=dict(stats),previous=sum(len(v[1]) for v in prev.values()),total=sum(len(v[1]) for v in out.values()),patchRecords=len(out),addedRecords=records,unparsed=details,method='Nonbatched meshes: full transform hierarchy + exact quantized triangle positions/UV0/material; UV2*ST; reject conflicts; keep every prior triangle. Packed vertex data decoded; exact quantized match only.');(E/'stage309_uv2.json').write_text(json.dumps(report,indent=2));print({k:v for k,v in report.items() if k not in ['unparsed','addedRecords']},flush=True)
