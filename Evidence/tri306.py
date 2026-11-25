from mesh306 import *
from pathlib import Path
import csv,math,shutil,io
srcroot=Path('/mnt/data/ParkProject_Unity_Stage30_5'); root=Path('/mnt/data/ParkProject_Unity_Stage30_6');shutil.copytree(srcroot,root,dirs_exist_ok=True);base=root/'Assets/ParkProject';ev=root/'Evidence';md=base/'Metadata';desc=json.loads((md/'glb_unity_import_descriptor.json').read_text());raw=(base/'Source/Level3_Recovered_Geometry.glb').read_bytes();n=struct.unpack_from('<I',raw,12)[0];d=json.loads(raw[20:20+n]);gb=raw[28+n:];o=objects('level3');ex=ext('level3');filters={struct.unpack_from('<iq',b)[1]:struct.unpack_from('<iq',b,12) for p,(c,b) in o.items() if c==33};matmap={m['name']:i for i,m in enumerate(desc['materials'])};
@lru_cache(None)
def getmesh(f,p):return mesh(objects(f)[p][1])
def access(i):
 a=d['accessors'][i];v=d['bufferViews'][a['bufferView']];dims={'VEC3':3,'VEC2':2,'SCALAR':1}[a['type']];return np.frombuffer(gb,dtype={5126:'<f4',5125:'<u4'}[a['componentType']],count=a['count']*dims,offset=v.get('byteOffset',0)+a.get('byteOffset',0)).reshape(-1,dims)
def keys(pos,uv):return list(map(tuple,np.rint(np.concatenate((pos,uv),axis=1)*10000).astype(np.int64)))
@lru_cache(None)
def sourcekeys(mid):
 a=getmesh("level3",mid)[2];return keys(a[0],a[4])
# Original static batch geometry has world-space positions and already packed atlas UV2.
# Require full triangle (all 3 positions + UV0 + material) and reject ambiguous atlas coordinates.
lookup=collections.defaultdict(dict);source_count=0;skip=collections.Counter();conflicts=0;batch_count=0
for p,(c,b) in o.items():
 if c!=23:continue
 gid=struct.unpack_from('<iq',b)[1];idx=struct.unpack_from('<H',b,36)[0];n=struct.unpack_from('<i',b,72)[0];first,num=struct.unpack_from('<HH',b,76+12*n);f,mid=filters[gid]
 if not num or f!=0:continue
 name,s,a,ix,off=getmesh('level3',mid)
 if not (4 in a and 5 in a) or not first+num<=len(s) or num!=n:skip['layout']+=1;continue
 batch_count+=1
 ks=sourcekeys(mid);uv2=a[5]
 for j in range(num):
  mf,mp=struct.unpack_from('<iq',b,76+12*j);mi=matmap.get('Unity_'+ex[mf]+'_'+str(mp));
  if mi is None:skip['material']+=1;continue
  t=s[first+j];inds=(ix[t[0]//ix.itemsize:t[0]//ix.itemsize+t[1]].astype(np.int64)+t[3]).reshape(-1,3);src=lookup[mi]
  for tr in inds:
   order=sorted(tr,key=lambda i:ks[i]);k=tuple(ks[i] for i in order)
   if len(set(k))<3:continue
   v=uv2[order];val=tuple(map(tuple,v.tolist())) if idx==0 and np.isfinite(v).all() and (v>=-0.001).all() and (v<=1.001).all() else None
   if k in src:
    old=src[k]
    if old is None or val is None or max(abs(x-y) for a1,a2 in zip(old,val) for x,y in zip(a1,a2))>1e-5:src[k]=None;conflicts+=1
   else:src[k]=val
   source_count+=1
print('source triangles',source_count,'conflicts',conflicts,'batches',batch_count,'skip',skip,flush=True)
# Match only unchanged merged nodes, no non-identity transforms. Each patch stores selected triangle ordinals + UV2 per vertex.
records=[];patch=io.BytesIO();patch.write(b'P306');patch.write(struct.pack('<I',0));patch_count=0;total=0;matched=0;eligible=0;full=0
for i,m in enumerate(d['meshes']):
 for j,p in enumerate(m['primitives']):
  ind=access(p['indices']).ravel().reshape(-1,3);total+=len(ind)
  if not m['name'].startswith('Original_merged_') or 'TEXCOORD_0' not in p['attributes']:continue
  at=p['attributes'];pos=access(at['POSITION']).copy();pos[:,2]*=-1;uv=access(at['TEXCOORD_0']).copy();uv[:,1]=1-uv[:,1];ks=keys(pos,uv);src=lookup[p['material']];res=np.zeros((len(pos),2),np.float32);assigned=np.zeros(len(pos),bool);amb=np.zeros(len(pos),bool);good=[]
  for ti,tr in enumerate(ind):
   order=sorted(tr,key=lambda q:ks[q]);k=tuple(ks[q] for q in order);v=src.get(k)
   if v is None:continue
   for q,x in zip(order,v):
    if assigned[q] and np.max(np.abs(res[q]-x))>1e-5:amb[q]=True
    res[q]=x;assigned[q]=True
   good.append(ti)
  good=np.array(good,dtype='<i4');good=good[~amb[ind[good]].any(1)] if len(good) else good
  eligible+=len(ind);matched+=len(good);full+=int(len(good)==len(ind));records.append([i,j,m['name'],len(pos),len(ind),len(good),int(amb.sum())]);
  if not len(good):continue
  patch.write(struct.pack('<4i',i,j,len(pos),len(good)));patch.write(res.astype('<f4').tobytes());patch.write(good.tobytes());patch_count+=1
patch.seek(4);patch.write(struct.pack('<I',patch_count));(base/'Source/stage306_uv2_patch.bytes').write_bytes(patch.getvalue());
with (ev/'stage306_triangle_match.csv').open('w',newline='',encoding='utf-8-sig') as f:w=csv.writer(f);w.writerow(['mesh_index','primitive','name','vertices','triangles','matched_triangles','ambiguous_vertices']);w.writerows(records)
meshes=[];nan=0
for p,(c,b) in o.items():
 if c!=43:continue
 name,s,a,ix,off=getmesh('level3',p);bad=sum(int((~np.isfinite(x)).sum()) for x in a.values());nan+=bad;meshes.append(dict(pathId=p,name=name,vertexCount=len(a[0]),submeshes=len(s),channels={str(k):v.shape[1] for k,v in a.items()},vertexDataOffset=off+64,nonfiniteValues=bad,uv2Finite=bool(5 in a and np.isfinite(a[5]).all())))
(ev/'stage306_mesh_channels.json').write_text(json.dumps(meshes,indent=2,ensure_ascii=False))
# Lightmap settings references resolve to source texture; prior extracted PNG used as approximation of ASTC texture encoding.
lm=[(p,b) for p,(c,b) in o.items() if c==157];assert len(lm)==1;pid,b=lm[0];assert struct.unpack_from('<i',b,36)[0]==1;refs=[struct.unpack_from('<iq',b,i) for i in (40,52,64)];assert refs==[(2,224),(0,0),(0,0)];tex=objects(ex[2])[224][1];r=R(tex);texname=r.s();_,width,height,sz,_,fmt,mips=struct.unpack_from('<7I',tex,r.p);assert (width,height,fmt)==(1024,1024,51)
z=zipfile.ZipFile('/mnt/data/DeathPark_Stage30_2_Full_Project(1).zip');png=z.read('DeathPark_Stage30_2/recovery/unity_lightmaps/sharedassets3_224_Lightmap-0_comp_light.png');assert hashlib.sha256(png).hexdigest()=='2e09f0024272189c911d14f11f1d0ce1bee0c88fed2b0f0a26077288e4591447';(base/'Textures/Stage306_Lightmap.png').write_bytes(png)
report=dict(stage='30.6',level3_meshes=len(meshes),mesh_uv2_count=sum(m['uv2Finite'] for m in meshes),vertex_count=sum(m['vertexCount'] for m in meshes),nonfinite_source_values=nan,source_triangles=source_count,source_conflicts=conflicts,source_static_batches=batch_count,skipped=dict(skip),target_total_triangles=total,target_eligible_triangles=eligible,matched_triangles=matched,fully_matched_primitives=full,patched_primitives=patch_count,lightmap=dict(settings_path_id=pid,reference_file=ex[2],reference_path_id=224,width=width,height=height,format=fmt,mips=mips,texture_object_sha256=hashlib.sha256(tex).hexdigest(),png_sha256=hashlib.sha256(png).hexdigest(),note='prior extracted PNG, not independently decoded; exact original HDR encoding not verified'),geometry_sha256=hashlib.sha256(raw).hexdigest(),unity_editor_tested=False,method='static-batch triangle position+UV0 quantized 1e-4 and material; conflicting candidates excluded; no extrapolation; UV2 already atlas-space for static batch (inferred)')
(ev/'stage306_validation.json').write_text(json.dumps(report,indent=2,ensure_ascii=False));print(report,flush=True)
