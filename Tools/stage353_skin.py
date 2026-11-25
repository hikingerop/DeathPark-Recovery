#!/usr/bin/env python3
"""Recover skin geometry and exact source bone bindings for three referenced character meshes."""
import argparse,collections,json,pathlib,struct,zipfile,hashlib,traceback
import numpy as np
from stage351_recover import Source,string,U,align4,packvec,save_mesh,key

def main():
 ap=argparse.ArgumentParser();ap.add_argument('--apk',required=True);ap.add_argument('--out',required=True);a=ap.parse_args();root=pathlib.Path(a.out);dest=root/'Assets/ParkProject/Recovery351';bdir=dest/'Bindings';mfile=dest/'MeshManifest.json';manifest=json.loads(mfile.read_text())['meshes'];manifest=[m for m in manifest if not m.get('skinFile')];
 with zipfile.ZipFile(a.apk) as z:
  sources={}
  def source(n):
   if n not in sources:
    stem='assets/bin/Data/'+n;parts=sorted((p for p in z.namelist() if p==stem or p.startswith(stem+'.split')),key=lambda x:int(x.rsplit('.split',1)[-1]) if '.split' in x else 0);sources[n]=Source(n,b''.join(z.read(p) for p in parts))
   return sources[n]
  unique=set();bindings=[];fail=[]
  for f in sorted(bdir.glob('*.json')):
   a=json.loads(f.read_text());s=source('level'+str(a['sceneIndex']));
   for n in a['nodes']:
    for c in n['components']:
     if c['classId']!=137 or not c.get('skinnedMesh'):continue
     raw=s.raw(int(c['id']));q=76+12*U(raw,72)+56;nb=U(raw,q+12);q+=16+12*nb;assert U(raw,q)==0 and q+44==len(raw)
     c['rootBone']=key(s.ref(raw,q+4));c['localBoundsCenter']=list(struct.unpack_from('<3f',raw,q+16));c['localBoundsExtents']=list(struct.unpack_from('<3f',raw,q+28));unique.add(c['skinnedMesh']);bindings.append({'scene':a['sceneIndex'],'gameObject':n['pathId'],'component':c['id'],'mesh':c['skinnedMesh'],'boneCount':nb,'root':c['rootBone']})
   f.write_text(json.dumps(a,ensure_ascii=False,separators=(',',':'),allow_nan=False))
  for k in sorted(unique):
   n,pid=k.rsplit(':',1);pid=int(pid);s=source(n);b=s.raw(pid)
   try:
    name,p=string(b,0);nsub=U(b,p);p+=4;subs=[struct.unpack_from('<6I6f',b,p+48*j) for j in range(nsub)];p+=48*nsub;assert all(U(b,p+4*j)==0 for j in range(4));p+=16
    nb=U(b,p);p+=4;bind=np.frombuffer(b[p:p+64*nb],dtype='<f4').reshape(nb,16).copy();p+=64*nb;nh=U(b,p);p+=4+4*nh;rootHash=U(b,p);p+=4;na=U(b,p);p+=4+24*na;nw=U(b,p);p+=4+4*nw;assert nb==nh==na and nw==0
    assert np.isfinite(bind).all() and np.allclose(bind[:,12:16],[0,0,0,1],atol=1e-4)
    comp=b[p];fmt=U(b,p+4);L=U(b,p+8);p+=12;inds=np.frombuffer(b[p:p+L],dtype='<u2' if fmt==0 else '<u4');p=align4(p+L);vc,nc=struct.unpack_from('<II',b,p);p+=8;chs=[(*b[p+4*j:p+4*j+3],b[p+4*j+3]&15) for j in range(nc)];p+=4*nc;dl=U(b,p);p+=4;payload=b[p:p+dl];p=align4(p+dl)
    uv2=None
    if vc:
     assert all(x[2] in (0,2,10) for x in chs if x[3]);formats={0:('<f4',4),2:('u1',1),10:('<u4',4)};streams={};off=0
     for st in sorted({x[0] for x in chs if x[3]}):
      stride=max(o+formats[f][1]*d for s,o,f,d in chs if s==st and d);streams[st]=(off,stride);off=(off+stride*vc+15)&~15
     assert 0<=off-dl<16
     def get(i,dim):
      st,o,f,d=chs[i];assert d==dim;start,stride=streams[st];dtype,sz=formats[f];return np.ndarray((vc,dim),dtype=dtype,buffer=payload,offset=start+o,strides=(stride,sz)).copy()
     pos=get(0,3);norm=get(1,3);tan=get(2,4);uv=get(4,2);weights=get(12,4).astype(np.float32);bones=get(13,4).astype(np.uint32);method='skinned_uncompressed'
    else:
     assert comp and not L and not dl
     pos,p=packvec(b,p,True);uv,p=packvec(b,p,True);ns,p=packvec(b,p,True);ts,p=packvec(b,p,True);w,p=packvec(b,p,False);nsg,p=packvec(b,p,False);tsg,p=packvec(b,p,False);colors,p=packvec(b,p,True);bi,p=packvec(b,p,False);inds,p=packvec(b,p,False);uvi=U(b,p);assert len(pos)%3==0;pos=pos.reshape(-1,3);vc=len(pos);assert len(uv)==2*vc and len(ns)==2*vc and len(nsg)==vc and len(ts)==2*vc and len(tsg)==2*vc and uvi==5;uv=uv.reshape(-1,2)
     def xyz(xy,sign):
      xy=xy.reshape(-1,2);z=np.sqrt(np.maximum(0,1-np.sum(xy*xy,axis=1)))*np.where(sign>0,1,-1);v=np.column_stack([xy,z]);length=np.linalg.norm(v,axis=1);return (v/np.where(length>0,length,1)[:,None]).astype(np.float32)
     norm=xyz(ns,nsg);tan=np.column_stack([xyz(ts,tsg[::2]),np.where(tsg[1::2]>0,1,-1)]).astype(np.float32)
     weights=np.zeros((vc,4),np.float32);bones=np.zeros((vc,4),np.uint32);wi=ii=0
     for v in range(vc):
      total=0
      for j in range(4):
       val=31-total if j==3 else int(w[wi]);wi+=j!=3;assert 0<=val<=31-total;bones[v,j]=bi[ii];ii+=1;weights[v,j]=val/31;total+=val
       if total==31:break
      assert total==31
     assert wi==len(w) and ii==len(bi);method='skinned_compressed'
    assert np.isfinite(pos).all() and np.isfinite(weights).all() and np.all(weights>=0) and np.max(bones[weights>0])<nb and np.allclose(weights.sum(axis=1),1,atol=.002)
    assert all(np.isfinite(a).all() for a in [norm,tan,uv]);tri=[]
    for sub in subs:
     first,count,top,base,fv,nv,*bounds=sub;assert top==0 and count%3==0;off=first//(2 if fmt==0 else 4);ix=inds[off:off+count].astype(np.int64)+base;assert len(ix)==count and ix.min()>=0 and ix.max()<vc and ix.min()>=fv and ix.max()<fv+nv
     tol=max(.002,float(np.ptp(pos,axis=0).max())*.0015);assert np.all(np.abs(pos[ix]-np.array(bounds[:3]))<=np.array(bounds[3:])+tol);tri.append(ix.astype('<i4'))
    m=save_mesh(dest/'Meshes',(n,pid),(name,method,pos,norm,tan,uv,uv2,tri));skinfile=m['file'].replace('.bytes','_skin.bytes');sf=dest/'Meshes'/skinfile
    with sf.open('wb') as f:f.write(struct.pack('<4sII',b'PS35',vc,nb));f.write(bind.astype('<f4').tobytes());f.write(bones.astype('<i4').tobytes());f.write(weights.astype('<f4').tobytes())
    m.update(skinFile=skinfile,skinSHA256=hashlib.sha256(sf.read_bytes()).hexdigest(),boneCount=nb,rootHash=rootHash);manifest.append(m)
   except Exception as e:
    t=traceback.extract_tb(e.__traceback__)[-1];fail.append({'key':k,'error':str(e) or 'validation failed','line':t.lineno,'check':t.line});print(k,t.lineno,t.line)
  mfile.write_text(json.dumps({'meshes':manifest},ensure_ascii=False,separators=(',',':')));result={'skinMeshesDecoded':sum(bool(m.get('skinFile')) for m in manifest),'rendererBindings':bindings,'failures':fail,'runtimeVerified':False};(root/'Reports/Stage353_Skin_Report.json').write_text(json.dumps(result,ensure_ascii=False,indent=2));print(json.dumps(result,ensure_ascii=False))
if __name__=='__main__':main()
