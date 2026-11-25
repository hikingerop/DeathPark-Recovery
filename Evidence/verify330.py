"""Offline Stage330 check: source GLB, patch partition, ownership catalog and lossless per-owner triangle extraction. Requires numpy. No Unity runtime implied."""
import sys, pathlib, json, struct, hashlib, io, collections
import numpy as np
P=pathlib.Path(sys.argv[1]) if len(sys.argv)>1 else pathlib.Path(__file__).resolve().parents[1]; A=P/'Assets/ParkProject'; E=P/'Evidence'; d=json.loads((A/'Metadata/glb_unity_import_descriptor.json').read_text());raw=(A/'Source/Level3_Recovered_Geometry.glb').read_bytes();assert hashlib.sha256(raw).hexdigest()==d['sourceGLBSHA256'];js=struct.unpack_from('<I',raw,12)[0];b=raw[28+js:];assert struct.unpack_from('<I',raw,20+js)[0]==len(b)
def read(i,dim,dtype):
 a=d['accessors'][i];v=d['bufferViews'][a['bufferView']];return np.frombuffer(b,dtype,count=a['count']*dim,offset=v.get('byteOffset',0)+a.get('byteOffset',0)).reshape(-1,dim)
r=io.BytesIO((A/'Source/stage309_uv2_patch.bytes').read_bytes());assert r.read(4)==b'P309';patch={}
for _ in range(struct.unpack('<I',r.read(4))[0]):
 m,p,nv,nt=struct.unpack('<4i',r.read(16));uv=np.frombuffer(r.read(nv*8),'<f4').reshape(-1,2);ids=np.frombuffer(r.read(nt*4),'<i4');assert np.isfinite(uv).all() and len(set(ids))==nt
 if m!=77:patch[m,p]=(uv,ids)
assert not r.read()
r=io.BytesIO((A/'Source/stage330_triangle_owners.bytes').read_bytes());assert r.read(4)==b'P330';cat={x['renderer']:x for x in json.loads((A/'Metadata/stage330_renderer_owners.json').read_text())['owners']};hier={x['id']:x for x in json.loads((A/'Metadata/stage314_hierarchy.json').read_text())['nodes']};placed={x['meshIndex'] for x in d['nodes'] if x['meshIndex']>=0};expected={(m,p) for m in placed for p in range(len(d['meshes'][m]['primitives']))};counts=collections.Counter();owners=collections.Counter();seen=set();parts=0
for _ in range(struct.unpack('<I',r.read(4))[0]):
 m,p,nt=struct.unpack('<3i',r.read(12));assert (m,p) in expected and (m,p) not in seen;seen.add((m,p));ar=np.frombuffer(r.read(nt*4),'<i4');assert len(ar)==nt and (ar>=-1).all();pr=d['meshes'][m]['primitives'][p];ix=read(pr['indicesAccessor'],1,'<u4').reshape(-1,3)[:,[0,2,1]];assert len(ix)==nt;pos=read(pr['positionAccessor'],3,'<f4');norm=read(pr['normalAccessor'],3,'<f4');assert len(pos)==len(norm) and ix.max()<len(pos);assert np.isfinite(pos).all() and np.isfinite(norm).all();uv0=read(pr['uvAccessor'],2,'<f4') if pr['uvAccessor']>=0 else np.zeros((len(pos),2),'<f4');assert np.isfinite(uv0).all();mask=np.zeros(nt,bool)
 if (m,p) in patch:
  uv2,ids=patch[m,p];assert len(uv2)==len(pos) and ids.min()>=0 and ids.max()<nt;mask[ids]=True
 counts.update(total=nt,baked=int(mask.sum()),matched=int((ar>0).sum()),ambiguous=int((ar<0).sum()),unmatched=int((ar==0).sum()),baked_matched=int((mask&(ar>0)).sum()),fallback_matched=int((~mask&(ar>0)).sum()))
 # C# selects in ascending source order, then remaps unique vertices; check each owner's exact index and channel reconstruction.
 for subset in (mask,~mask):
  ordinals=np.flatnonzero(subset);selected=ix[ordinals];used,inv=np.unique(selected,return_inverse=True);inv=inv.reshape(-1,3);assert np.array_equal(used[inv],selected)
  for owner in np.unique(ar[ordinals]):
   if owner<=0:continue
   owner=int(owner);rows=ordinals[ar[ordinals]==owner];orig=ix[rows];v,j=np.unique(orig,return_inverse=True);j=j.reshape(-1,3);assert np.array_equal(v[j],orig);assert np.array_equal(pos[v][j],pos[orig]) and np.array_equal(norm[v][j],norm[orig]) and np.array_equal(uv0[v][j],uv0[orig]);
   if subset is mask:assert np.array_equal(uv2[v][j],uv2[orig])
   owners[owner]+=len(rows);parts+=1
assert not r.read() and seen==expected;assert dict(owners)=={k:v['triangles'] for k,v in cat.items()};assert all(hier[v['transform']]['gameObject']==v['gameObject'] for v in cat.values());assert counts['total']==270360 and counts['baked']==192040 and counts['matched']+counts['ambiguous']+counts['unmatched']==counts['total'];report=dict(counts=dict(counts),uniqueOwners=len(owners),primitives=len(seen),extractionParts=parts,geometryRoundtrip=True,ownerCountCheck=True,unityEditorTested=False,notes='Offline index and vertex channel reconstruction; Unity generated scene and prefab extraction not executed.');print(json.dumps(report,indent=2));(E/'stage330_offline_validation.json').write_text(json.dumps(report,indent=2)+'\n')
