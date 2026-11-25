#!/usr/bin/env python3
"""Independent validation of decoded stage35.3 geometry payloads and reference joins (not Unity compilation)."""
import argparse,collections,hashlib,json,pathlib,struct
import numpy as np

def main():
 ap=argparse.ArgumentParser();ap.add_argument('--base',required=True);ap.add_argument('--delta',required=True);a=ap.parse_args();base=pathlib.Path(a.base);root=pathlib.Path(a.delta);d=root/'Assets/ParkProject/Recovery351';B=base/'Assets/ParkProject/Recovery35/SceneBlueprints';out=root/'Reports/Stage353_Verification.json';
 M={m['key']:m for m in json.loads((d/'MeshManifest.json').read_text())['meshes']};T={t['key']:t for t in json.loads((d/'TextureManifest.json').read_text())['textures']};A={m['key']:m for m in json.loads((d/'MaterialManifest.json').read_text())['materials']};triangles=0;vertices=0;meshData={};sceneStats=[];counts=collections.Counter();
 for k,m in M.items():
  b=(d/'Meshes'/m['file']).read_bytes();assert hashlib.sha256(b).hexdigest()==m['sha256'];magic,n,sub,flags=struct.unpack_from('<4sIII',b);assert magic==b'PM35' and n==m['vertices'] and sub==m['submeshes'];p=16;pos=np.frombuffer(b[p:p+12*n],dtype='<f4').reshape(n,3);p+=12*n;assert np.isfinite(pos).all();
  for i,dim in enumerate([3,4,2,2]):
   if flags&(1<<i):arr=np.frombuffer(b[p:p+4*n*dim],dtype='<f4');p+=4*n*dim;assert len(arr)==n*dim and np.isfinite(arr).all()
  tris=[]
  for i in range(sub):
   count=struct.unpack_from('<I',b,p)[0];p+=4;ix=np.frombuffer(b[p:p+4*count],dtype='<i4');p+=4*count;assert len(ix)==count and count%3==0 and (not count or (ix.min()>=0 and ix.max()<n));tris.append(ix)
  assert p==len(b);nt=sum(len(x)//3 for x in tris);assert nt==m['triangles'];triangles+=nt;vertices+=n;meshData[k]=(pos,tris)
  if m.get('skinFile'):
   s=(d/'Meshes'/m['skinFile']).read_bytes();assert hashlib.sha256(s).hexdigest()==m['skinSHA256'];magic,n2,nb=struct.unpack_from('<4sII',s);assert magic==b'PS35' and n==n2 and nb==m['boneCount'] and len(s)==12+64*nb+32*n;matrix=np.frombuffer(s[12:12+64*nb],dtype='<f4').reshape(nb,16);assert np.allclose(matrix[:,12:],[0,0,0,1],atol=.0001);ix=np.frombuffer(s[12+64*nb:12+64*nb+16*n],dtype='<i4').reshape(n,4);w=np.frombuffer(s[12+64*nb+16*n:],dtype='<f4').reshape(n,4);assert np.allclose(w.sum(1),1,atol=.002) and np.all(w>=0) and np.all((ix[w>0]>=0)&(ix[w>0]<nb))
 for t in T.values():assert hashlib.sha256((d/'Textures'/t['file']).read_bytes()).hexdigest()==t['pngSHA256']
 for m in A.values():
  for t in m['textures']:
   if t['file']:assert T[t['key']]['file']==t['file']
 def trs(n):
  x,y,z,w=n['localRotation'];norm=(x*x+y*y+z*z+w*w)**.5;assert norm>0;x,y,z,w=np.array([x,y,z,w])/norm
  rot=np.array([[1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)],[2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],[2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]])
  a=np.eye(4);a[:3,:3]=rot@np.diag(n['localScale']);a[:3,3]=n['localPosition'];return a
 for f in sorted((d/'Bindings').glob('*.json')):
  data=json.loads(f.read_text());i=data['sceneIndex'];h=json.loads(next(B.glob(f'Scene_{i:02d}_*.json')).read_text());nodes={n['pathId']:n for n in h['nodes']};assert len(nodes)==len(data['nodes']);assert set(nodes)=={n['pathId'] for n in data['nodes']};trans={n['transformPathId'] for n in h['nodes']};world={};
  def wmat(k):
   if k not in world:
    n=nodes[k];p=n['parentPathId'];world[k]=(wmat(p) if p!='0' else np.eye(4))@trs(n)
   return world[k]
  c=collections.Counter();c['objects']=len(nodes)
  for n in data['nodes']:
   hnode=nodes[n['pathId']];assert hnode['name']==n['name'];assert len(n['components'])==hnode['componentCount'];assert {x['id'] for x in n['components']}=={x.split(':',1)[1] for x in hnode['componentReferences'].split(';') if x};cs=n['components'];mf=next((x for x in cs if x['classId']==33),{});mr=next((x for x in cs if x['classId']==23),None)
   if mr:
    c['meshRenderers']+=1;k=mf.get('mesh');ok=k in M
    if ok and mr.get('submeshCount',0)>0:
     first,num=mr['firstSubmesh'],mr['submeshCount'];ok=first+num<=M[k]['submeshes'] and not mr.get('staticRoot') and M[k]['name'].startswith('Combined Mesh (root: scene)')
     if ok:
      W=wmat(n['pathId']);det=np.linalg.det(W[:3,:3]);ok=abs(det)>1e-15
      if ok:
       pos,ts=meshData[k];ix=np.unique(np.concatenate(ts[first:first+num]));p=pos[ix].astype(np.float64);local=(p-W[:3,3])@np.linalg.inv(W[:3,:3]).T;back=local@W[:3,:3].T+W[:3,3];assert np.allclose(p,back,atol=1e-5);c['staticBatchEligible']+=1
    c['meshRendererEligible' if ok else 'meshRendererUnresolved']+=1
   for x in cs:
    cl=x['classId']
    if cl in (23,137):
     for mat in x.get('materials',[]):c['materialSlotsResolved' if mat in A else 'materialSlotsUnresolved']+=1
    if cl==137:
     c['skinRenderers']+=1;k=x.get('skinnedMesh');bones=x.get('boneReferences',[]);ok=k in M and len(bones)==M[k].get('boneCount') and all(v.startswith('level'+str(i)+':') and v.rsplit(':',1)[1] in trans for v in bones);c['skinEligible' if ok else 'skinUnresolved']+=1
    if cl in (65,135,136):
     c['primitiveColliders']+=1
     ok=len(x.get('center',[]))==3 and (len(x.get('size',[]))==3 and min(x['size'])>=0 if cl==65 else x.get('radius',-1)>=0 and (cl!=136 or (x.get('height',-1)>=0 and x.get('direction',-1) in (0,1,2))))
     c['primitiveColliderEligible' if ok else 'primitiveColliderUnresolved']+=1
    if cl==64:c['meshColliders']+=1;c['meshColliderEligible' if x.get('mesh') in M and (not x.get('isTrigger') or x.get('convex')) else 'meshColliderUnresolved']+=1
    if cl==108:c['lights']+=1;c['lightEligible' if len(x.get('color',[]))==4 and 0<=x.get('lightType',-1)<=4 and x.get('range',-1)>=0 and x.get('intensity',-1)>=0 else 'lightUnresolved']+=1
  counts.update(c);sceneStats.append({'scene':i,'name':data['sceneName'],**c})
 audio=json.loads((root/'Reports/Stage352_Audio_Manifest.json').read_text())['clips'];
 for x in audio:
  b=(root/'SourceOriginal/AudioFSB5'/x['bankFile']).read_bytes();assert hashlib.sha256(b).hexdigest()==x['sha256'] and len(b)==x['size'] and b[:4]==b'FSB5'
 result={'stage':'35.3','offlineVerification':'PASS','meshPayloadsVerified':len(M),'verticesUnique':vertices,'trianglesUnique':triangles,'texturesHashVerified':len(T),'materialProfiles':len(A),'audioFSB5HashVerified':len(audio),'scenes':sceneStats,'totals':dict(counts),'limitations':['No Unity Editor installed, no C# compile or scene runtime verified','Eligibility means offline data and source references pass checks, not successful import/render','Static-batch coordinate conversion assumes scene-space combined geometry with null staticBatchRoot; round-trip verifies math, not original rendering','Missing geometry/material textures and unsupported components explicitly remain','Original gameplay code and animation clips are not reconstructed in this package; skinning and bone links only','No original FSB5 audio decoded to WAV']};out.write_text(json.dumps(result,ensure_ascii=False,indent=2));print(json.dumps({k:v for k,v in result.items() if k not in ['scenes','limitations']},ensure_ascii=False))
if __name__=='__main__':main()
