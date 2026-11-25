from packed309 import *
from scipy.spatial.transform import Rotation
from pathlib import Path
import sys,io
P=Path(sys.argv[1]); A=P/'Assets/ParkProject'; E=P/'Evidence'; O=objects('level3'); ex=ext('level3'); desc=json.loads((A/'Metadata/glb_unity_import_descriptor.json').read_text());raw=(A/'Source/Level3_Recovered_Geometry.glb').read_bytes();n=struct.unpack_from('<I',raw,12)[0];d=json.loads(raw[20:20+n]);gb=raw[28+n:];matmap={m['name']:i for i,m in enumerate(desc['materials'])};graph=json.loads((A/'Metadata/stage314_hierarchy.json').read_text())['nodes'];t={x['id']:x for x in graph};gidmap={x['gameObject']:x['id'] for x in graph}
@lru_cache(None)
def world(p):
 x=t[p];m=np.eye(4);m[:3,:3]=Rotation.from_quat(x['rotation']).as_matrix()*x['scale'];m[:3,3]=x['position'];return world(x['parent'])@m if x['parent'] else m
@lru_cache(None)
def getmesh(f,p):
 b=objects(ex[f])[p][1]
 try:return mesh(b)
 except Exception:return compressed(b)[:5]
def access(i):
 a=d['accessors'][i];v=d['bufferViews'][a['bufferView']];dims={'VEC3':3,'VEC2':2,'SCALAR':1}[a['type']];return np.frombuffer(gb,dtype={5126:'<f4',5125:'<u4'}[a['componentType']],count=a['count']*dims,offset=v.get('byteOffset',0)+a.get('byteOffset',0)).reshape(-1,dims)
def keys(pos,uv):return list(map(tuple,np.rint(np.concatenate((pos,uv),axis=1)*10000).astype(np.int64)))
targets=collections.defaultdict(dict);records=[];placed={x['meshIndex'] for x in desc['nodes'] if x['meshIndex']>=0};stats=collections.Counter()
for i,m in enumerate(d['meshes']):
 if i not in placed:continue
 for j,p in enumerate(m['primitives']):
  at=p['attributes'];ind=access(p['indices']).ravel().reshape(-1,3);owners=np.zeros(len(ind),'<i4');records.append((i,j,owners));stats['placed']+=len(ind)
  if not m['name'].startswith('Original_merged_') or 'TEXCOORD_0' not in at:continue
  pos=access(at['POSITION']).copy();pos[:,2]*=-1;uv=access(at['TEXCOORD_0']).copy();uv[:,1]=1-uv[:,1];ks=keys(pos,uv);dst=targets[p['material']]
  for ti,tr in enumerate(ind):
   k=tuple(sorted(ks[q] for q in tr))
   if len(set(k))!=3:continue
   dst.setdefault(k,[0,[]])[1].append((owners,ti));stats['eligible']+=1
print('targets',stats,flush=True)
filters={struct.unpack_from('<iq',b)[1]:struct.unpack_from('<iq',b,12) for p,(c,b) in O.items() if c==33};owners_meta={};errors=[]
for p,(c,b) in O.items():
 if c!=23:continue
 gid=struct.unpack_from('<iq',b)[1];idx=struct.unpack_from('<H',b,36)[0];n=struct.unpack_from('<i',b,72)[0];first,num=struct.unpack_from('<HH',b,76+12*n)
 try:
  f,mid=filters[gid];name,s,a,ix,off=getmesh(f,mid);assert 4 in a and a[4].shape[1]==2 and np.isfinite(a[0]).all() and np.isfinite(a[4]).all();assert (num==n and first+num<=len(s)) if num else len(s)==n
  mat=np.eye(4) if num else world(gidmap[gid]);ks=keys(a[0].astype(float)@mat[:3,:3].T+mat[:3,3],a[4]);stats['readable_renderers']+=1
 except Exception as err:
  errors.append(dict(renderer=p,gameObject=gid,reason=type(err).__name__+': '+str(err)[:180]));continue
 owners_meta[p]=dict(renderer=p,gameObject=gid,transform=gidmap[gid],lightmapIndex=idx,staticBatch=bool(num),active=t[gidmap[gid]]['active'])
 for j in range(n):
  mf,mp=struct.unpack_from('<iq',b,76+12*j);mi=matmap.get('Unity_'+ex[mf]+'_'+str(mp));dst=targets.get(mi)
  if not dst:continue
  sub=s[first+j if num else j];inds=(ix[sub[0]//ix.itemsize:sub[0]//ix.itemsize+sub[1]].astype(np.int64)+sub[3]).reshape(-1,3)
  for tr in inds:
   k=tuple(sorted(ks[q] for q in tr));val=dst.get(k)
   if val is None:continue
   if val[0]==0:val[0]=p
   elif val[0]!=p:val[0]=-1
for dst in targets.values():
 for owner,slots in dst.values():
  for ar,i in slots:ar[i]=owner
counts=collections.Counter();matched_owners=collections.Counter();details=[]
r=io.BytesIO((A/'Source/stage309_uv2_patch.bytes').read_bytes());assert r.read(4)==b'P309';patch={}
for _ in range(struct.unpack('<I',r.read(4))[0]):
 i,j,nv,nt=struct.unpack('<4i',r.read(16));r.seek(nv*8,1);patch[i,j]=np.frombuffer(r.read(nt*4),'<i4')
assert not r.read()
out=io.BytesIO();out.write(b'P330');out.write(struct.pack('<I',len(records)))
for i,j,ar in records:
 mask=np.zeros(len(ar),bool);mask[patch.get((i,j),np.empty(0,dtype=int))]=True
 out.write(struct.pack('<3i',i,j,len(ar)));out.write(ar.tobytes())
 counts.update(matched=int((ar>0).sum()),ambiguous=int((ar<0).sum()),unmatched=int((ar==0).sum()),baked_matched=int((mask&(ar>0)).sum()),fallback_matched=int((~mask&(ar>0)).sum()))
 matched_owners.update(int(a) for a in ar if a>0);details.append(dict(mesh=i,primitive=j,triangles=len(ar),matched=int((ar>0).sum()),ambiguous=int((ar<0).sum())))
(A/'Source/stage330_triangle_owners.bytes').write_bytes(out.getvalue());rows=[dict(owners_meta[k],triangles=v) for k,v in sorted(matched_owners.items())];(A/'Metadata/stage330_renderer_owners.json').write_text(json.dumps(dict(owners=rows),indent=2));report=dict(stats=dict(stats),counts=dict(counts),uniqueOwners=len(rows),sourceRenderers=1423,failedRenderers=errors,primitives=details,method='Unique full triangle quantized position + UV0 + material. Static batch world vertices or local-to-world hierarchy; duplicate owners rejected; no approximate nearest match. IDs are evidence, not reconstructed dynamic behaviour.');(E/'stage330_ownership_validation.json').write_text(json.dumps(report,indent=2));print({k:v for k,v in report.items() if k not in ['failedRenderers','primitives']},flush=True)
