#!/usr/bin/env python3
"""Unity v22 source reference graph + validated mesh geometry. No native code or behavior recovered."""
import argparse,collections,csv,hashlib,json,math,pathlib,re,struct,zipfile
import numpy as np
from stage35_inventory import parse,align4,game_object,SCENES,CLASSES
U=lambda b,p:struct.unpack_from('<I',b,p)[0]
I=lambda b,p:struct.unpack_from('<i',b,p)[0]
F=lambda b,p,n: list(struct.unpack_from('<'+'f'*n,b,p))
P=lambda b,p:struct.unpack_from('<iq',b,p)
def string(b,p):
 n=U(b,p); assert n<=len(b)-p-4; return b[p+4:p+4+n].decode('utf-8'),align4(p+4+n)
def external_table(b):
 p=b.index(0,48)+1+5;n=U(b,p);p+=4
 for _ in range(n):
  cl,_,si=struct.unpack_from('<iBh',b,p);p+=23+(16 if cl==114 or si>=0 else 0)
 n=U(b,p);p+=4
 for _ in range(n):p=align4(p)+24
 n=U(b,p);p+=4+12*n;n=U(b,p);p+=4
 assert n<1000
 out=[]
 for _ in range(n):
  p=b.index(0,p)+1+20;e=b.index(0,p);out.append(b[p:e].decode());p=e+1
 return out
class Source:
 def __init__(self,name,b):
  self.name=name; self.b=b;self.obj={o[0]:o for o in parse(b)['objects']};self.ext=[('Resources/unity default resources' if x=='Library/unity default resources' else x) for x in external_table(b)]
 def raw(self,pid):
  _,c,o,s=self.obj[pid];return self.b[o:o+s]
 def ref(self,raw,p):
  fid,pid=P(raw,p)
  if pid==0:return None
  return (self.name if fid==0 else self.ext[fid-1] if 0<fid<=len(self.ext) else f'INVALID_{fid}',pid)
def key(ref):return '' if ref is None else ref[0]+':'+str(ref[1])
def packvec(b,p,isfloat):
 n=U(b,p);p+=4;ran=sta=None
 if isfloat:ran,sta=F(b,p,2);p+=8
 length=U(b,p);p+=4;assert length<=len(b)-p and n<=100000000
 data=b[p:p+length];p=align4(p+length);bits=b[p];p=align4(p+1)
 assert bits<=32 and n*bits<=length*8
 if not n:return np.array([],dtype=np.float32 if isfloat else np.uint32),p
 if bits==0:return np.full(n,sta if isfloat else 0,dtype=np.float32 if isfloat else np.uint32),p
 # bit offset extraction from padded little-endian byte stream
 raw=np.frombuffer(data+b'\0'*8,dtype=np.uint8);offs=np.arange(n,dtype=np.int64)*bits;idx=offs//8;sh=offs%8
 val=np.zeros(n,dtype=np.uint64)
 for j in range(5):val|=raw[idx+j].astype(np.uint64)<<np.uint64(j*8)
 val=(val>>sh.astype(np.uint64))&np.uint64((1<<bits)-1)
 return (sta+val.astype(np.float64)*ran/((1<<bits)-1)).astype(np.float32) if isfloat else val.astype(np.uint32),p

def mesh_decode(b):
 name,p=string(b,0); n=U(b,p);p+=4;assert 0<n<20000 and p+48*n<=len(b)
 subs=[struct.unpack_from('<6I6f',b,p+i*48) for i in range(n)];p+=48*n
 # Shape data and skinning arrays. Conservative: only meshes with no blendshapes, no bindposes, no bone hashes.
 assert all(U(b,p+i*4)==0 for i in range(9)), 'nonempty skin/blendshape header'
 compress=b[p+36];fmt=U(b,p+40);L=U(b,p+44);p+=48;assert fmt in (0,1) and L<=len(b)-p
 inds=np.frombuffer(b[p:p+L],dtype='<u2' if fmt==0 else '<u4').astype(np.uint32);p=align4(p+L)
 vc=U(b,p);nc=U(b,p+4);p+=8;assert nc==14 and vc<1000000
 channels=[(*b[p+4*i:p+4*i+3],b[p+4*i+3]&15) for i in range(nc)];p+=4*nc;dl=U(b,p);p+=4;assert dl<=len(b)-p
 payload=b[p:p+dl];p=align4(p+dl)
 normal=uv=uv2=tangent=None
 if vc:
  formats={0:('<f4',4),1:('<f2',2),2:('u1',1),3:('i1',1),4:('<u2',2),5:('<i2',2),6:('u1',1),7:('i1',1),8:('<u2',2),9:('<i2',2),10:('<u4',4),11:('<i4',4)}
  streams={}; start=0
  for stream in sorted(set(s for s,o,f,d in channels if d)):
   assert all(f in formats for s,o,f,d in channels if d and s==stream)
   stride=max(o+formats[f][1]*d for s,o,f,d in channels if d and s==stream);streams[stream]=(start,stride);start=(start+stride*vc+15)&~15
  assert dl<=start and start-dl<16
  def ch(i,dim):
   s,o,f,d=channels[i];
   if d!=dim and not (i==1 and d==4 and dim==3):return None
   start,stride=streams[s];dt,size=formats[f]; assert start+o+(vc-1)*stride+dim*size<=dl
   x=np.ndarray((vc,dim),dtype=dt,buffer=payload,offset=start+o,strides=(stride,size)).astype(np.float32)
   if f==2:x/=255
   elif f==3:x=np.maximum(-1,x/127)
   elif f==4:x/=65535
   elif f==5:x=np.maximum(-1,x/32767)
   return x
  pos=ch(0,3);normal=ch(1,3);tangent=ch(2,4);uv=ch(4,2);uv2=ch(5,2);assert pos is not None
  method='uncompressed'
 else:
  assert not dl and not L and compress>0
  verts,p=packvec(b,p,True); tex,p=packvec(b,p,True); ns,p=packvec(b,p,True); ts,p=packvec(b,p,True); weights,p=packvec(b,p,False); signs,p=packvec(b,p,False); tsg,p=packvec(b,p,False); colors,p=packvec(b,p,True); bones,p=packvec(b,p,False); inds,p=packvec(b,p,False); uvinfo=U(b,p);p+=4
  assert len(verts)>0 and len(verts)%3==0 and not len(weights) and not len(bones)
  pos=verts.reshape(-1,3);vc=len(pos)
  if len(ns)==2*vc and len(signs)==vc:
   xy=ns.reshape(-1,2);zz=np.sqrt(np.maximum(0,1-np.sum(xy*xy,axis=1)))*np.where(signs>0,1,-1);normal=np.column_stack([xy,zz]).astype(np.float32)
   norm=np.linalg.norm(normal,axis=1);normal/=np.where(norm>0,norm,1)[:,None]
  if len(tex)==2*vc and uvinfo in (0,5):uv=tex.reshape(-1,2)
  elif uvinfo:
   off=0
   for i in range(8):
    info=(uvinfo>>(i*4))&15
    if info&4:
     dim=1+(info&3); block=tex[off:off+vc*dim];assert len(block)==vc*dim;off+=vc*dim
     if dim==2 and i==0:uv=block.reshape(-1,2)
     if dim==2 and i==1:uv2=block.reshape(-1,2)
   assert off==len(tex)
  method='compressed'
 assert vc>0 and np.isfinite(pos).all()
 # Check each indexed submesh against its serialized AABB. Quantization tolerance scales with global extent.
 triangles=[]; tol=max(0.002,float(np.max(np.ptp(pos,axis=0)))*0.0015)
 for sub in subs:
  first,count,top,base,fv,nv,*aabb=sub;assert top==0 and count%3==0 and first%(2 if fmt==0 else 4)==0, 'unsupported topology'
  off=first//(2 if fmt==0 else 4);assert off+count<=len(inds)
  idx=inds[off:off+count].astype(np.int64)+base
  if not count:triangles.append(idx.astype('<i4'));continue
  assert len(idx)>0 and idx.min()>=0 and idx.max()<vc and idx.min()>=fv and idx.max()<fv+nv, 'index bounds'
  xyz=pos[idx];center=np.array(aabb[:3]);ext=np.array(aabb[3:]);assert np.isfinite(center).all() and np.isfinite(ext).all() and (ext>=0).all()
  assert np.all(np.abs(xyz-center)<=ext+tol),'submesh AABB mismatch'
  triangles.append(idx.astype('<i4'))
 normal,tangent,uv,uv2=[x if x is None or np.isfinite(x).all() else None for x in [normal,tangent,uv,uv2]]
 return name,method,pos.astype('<f4'),normal,tangent,uv,uv2,triangles

def save_mesh(out,ref,m):
 name,method,pos,normal,tangent,uv,uv2,tri=m
 path=out/('mesh_'+re.sub(r'[^a-zA-Z0-9_-]','_',ref[0])+'_'+str(ref[1])+'.bytes')
 with path.open('wb') as f:
  flags=sum((1<<i) for i,x in enumerate([normal,tangent,uv,uv2]) if x is not None)
  f.write(struct.pack('<4sIII',b'PM35',len(pos),len(tri),flags));f.write(pos.tobytes())
  for x in [normal,tangent,uv,uv2]:
   if x is not None:f.write(np.asarray(x,dtype='<f4').tobytes())
  for ix in tri:f.write(struct.pack('<I',len(ix)));f.write(ix.tobytes())
 return {'key':key(ref),'name':name,'file':path.name,'method':method,'vertices':len(pos),'triangles':sum(len(x)//3 for x in tri),'submeshes':len(tri),'hasNormals':normal is not None,'hasTangents':tangent is not None,'hasUV0':uv is not None,'hasUV1':uv2 is not None,'sha256':hashlib.sha256(path.read_bytes()).hexdigest()}

def main():
 ap=argparse.ArgumentParser();ap.add_argument('--apk',required=True);ap.add_argument('--out',required=True);a=ap.parse_args();root=pathlib.Path(a.out); dest=root/'Assets/ParkProject/Recovery351'; bind=dest/'Bindings';meshes=dest/'Meshes';reports=root/'Reports';
 for p in [bind,meshes,reports]:p.mkdir(parents=True,exist_ok=True)
 with zipfile.ZipFile(a.apk) as z:
  prefix='assets/bin/Data/'; groups=collections.defaultdict(list)
  for n in z.namelist():
   if not n.startswith(prefix):continue
   short=n[len(prefix):]; stem=re.sub(r'\.split\d+$','',short)
   if re.fullmatch(r'level\d+|sharedassets\d+\.assets|globalgamemanagers(?:\.assets)?|[0-9a-f]{32}|Resources/unity.*',stem):groups[stem].append(n)
  sources={};skip={}
  for name,parts in groups.items():
   try:
    b=b''.join(z.read(n) for n in sorted(parts,key=lambda x:int(x.rsplit('.split',1)[-1]) if '.split' in x else 0));sources[name]=Source(name,b)
   except Exception as e:skip[name]=str(e)
  def get(ref):
   if ref is None:return None
   s=sources.get(ref[0]); return None if s is None else s.obj.get(ref[1])
  def name_of(ref):
   o=get(ref)
   if o is None:return ''
   try:return string(sources[ref[0]].raw(ref[1]),0)[0]
   except:return ''
  # all MonoScript identity records with exact script pointer resolution
  scripts={}
  for s in sources.values():
   for pid,o in s.obj.items():
    if o[1]!=115:continue
    b=s.raw(pid)
    try:
     nm,p=string(b,0);p+=20;cl,p=string(b,p);ns,p=string(b,p);asm,p=string(b,p);assert p==len(b)
     scripts[key((s.name,pid))]={'name':nm,'class':cl,'namespace':ns,'assembly':asm}
    except Exception:pass
  manifest=[]; failures=[]; used=set(); scene_stats=[]; script_rows=[]; links=[]
  for i in range(12):
   s=sources['level'+str(i)]; gos={p:game_object(s.b,o) for p,o in s.obj.items() if o[1]==1}; rows=[]; stats=collections.Counter()
   for pid,go in gos.items():
    row={'pathId':str(pid),'name':go['name'],'layer':go['layer'],'components':[]};
    for c in go['components']:
     cp=c['path_id'];o=s.obj.get(cp);assert c['file_id']==0 and o is not None
     cl=o[1];b=s.raw(cp); entry={'id':str(cp),'classId':cl};stats[str(cl)]+=1
     if cl in (33,23,137,65,135,136,64,114,95,82,108):assert P(b,0)==(0,pid)
     def ref_at(p,expected):
      ref=s.ref(b,p);o=get(ref);status='NULL' if ref is None else 'RESOLVED' if o and o[1] in expected else 'UNRESOLVED' if o is None else 'CLASS_MISMATCH';links.append((i,pid,cp,cl,p,key(ref),status));return ref,status
     if cl==224:
      nc=U(b,52);q=68+12*nc;assert q+40==len(b);entry.update(anchorMin=F(b,q,2),anchorMax=F(b,q+8,2),anchoredPosition=F(b,q+16,2),sizeDelta=F(b,q+24,2),pivot=F(b,q+32,2))
     elif cl==33 and len(b)==24:
      r,st=ref_at(12,{43});entry.update(mesh=key(r),meshStatus=st); 
      if st=='RESOLVED':used.add(r)
     elif cl in (23,137) and len(b)>=160:
      count=U(b,72);assert count<100 and 76+12*count+16<=len(b)
      mats=[]
      for j in range(count):
       r,st=ref_at(76+12*j,{21});mats.append(key(r))
      p=76+12*count;first,num=struct.unpack_from('<HH',b,p);entry.update(enabled=bool(b[12]),materials=mats,firstSubmesh=first,submeshCount=num,staticRoot=key(s.ref(b,p+4)),lightmapIndex=struct.unpack_from('<H',b,36)[0],lightmapST=F(b,40,4))
      if cl==137:
       q=p+56
       if q+16<=len(b):
        r,st=ref_at(q,{43});nb=U(b,q+12)
        if st=='RESOLVED' and nb<1000 and q+16+12*nb<=len(b):
         bones=[]
         for j in range(nb):
          br,bs=ref_at(q+16+12*j,{4,224});bones.append(key(br))
         entry.update(skinnedMesh=key(r),boneReferences=bones)
         # Skinned geometry not exported by static mesh decoder: original weights required.

     elif cl in (65,135,136,64) and len(b)=={65:68,135:60,136:68,64:64}[cl]:
      assert b[36] in (0,1) and b[40] in (0,1);entry.update(isTrigger=bool(b[36]),enabled=bool(b[40]),physicsMaterial=key(s.ref(b,12)))
      if cl==65:entry.update(size=F(b,44,3),center=F(b,56,3))
      elif cl==135:entry.update(radius=F(b,44,1)[0],center=F(b,48,3))
      elif cl==136:entry.update(radius=F(b,44,1)[0],height=F(b,48,1)[0],direction=I(b,52),center=F(b,56,3))
      else:
       r,st=ref_at(52,{43});entry.update(mesh=key(r),meshStatus=st,convex=bool(b[44]));
       if st=='RESOLVED':used.add(r)
     elif cl==114:
      r,st=ref_at(16,{115});sc=scripts.get(key(r),{});entry.update(enabled=bool(b[12]),script=key(r),scriptClass=sc.get('class',''),scriptNamespace=sc.get('namespace',''),scriptAssembly=sc.get('assembly',''),payloadSHA256=hashlib.sha256(b).hexdigest());script_rows.append((i,pid,go['name'],cp,key(r),sc.get('class',''),sc.get('namespace',''),sc.get('assembly',''),st,len(b)))
     elif cl==95 and len(b)==56:
      av,st=ref_at(16,{90});ctrl,st2=ref_at(28,{91,221});entry.update(enabled=bool(b[12]),avatar=key(av),controller=key(ctrl))
     elif cl==82 and len(b)>=80:
      clip,st=ref_at(40,{83});entry.update(enabled=bool(b[12]),clip=key(clip),clipStatus=st,volume=F(b,56,1)[0],pitch=F(b,60,1)[0],playOnAwake=bool(b[52]),loop=bool(b[64]),priority=I(b,68),minDistance=F(b,76,1)[0],maxDistance=F(b,80,1)[0])
     elif cl==108 and len(b)==272:
      entry.update(enabled=bool(b[12]),lightType=I(b,16),color=F(b,20,4),intensity=F(b,36,1)[0],range=F(b,40,1)[0],spotAngle=F(b,44,1)[0],innerSpotAngle=F(b,48,1)[0],shadowType=I(b,56),shadowStrength=F(b,68,1)[0],shadowBias=F(b,72,1)[0],shadowNormalBias=F(b,76,1)[0],shadowNearPlane=F(b,80,1)[0])
     
     for k,v in list(entry.items()):
      if (isinstance(v,float) and not math.isfinite(v)) or (isinstance(v,list) and any(isinstance(x,float) and not math.isfinite(x) for x in v)):
       entry.pop(k);entry.setdefault('nonfiniteFields',[]).append(k)
     row['components'].append(entry)
    rows.append(row)
   (bind/f'Bindings_{i:02d}.json').write_text(json.dumps({'sceneIndex':i,'sceneName':SCENES[i],'nodes':rows},ensure_ascii=False,separators=(',',':'),allow_nan=False),encoding='utf8');scene_stats.append({'scene':i,'name':SCENES[i],'components':dict(stats),'objects':len(rows)})
  print('sources',len(sources),'used meshes',len(used),'scripts',len(scripts),flush=True)
  for ref in sorted(used):
   b=sources[ref[0]].raw(ref[1]);
   try:manifest.append(save_mesh(meshes,ref,mesh_decode(b)))
   except Exception as e:failures.append({'key':key(ref),'name':name_of(ref),'reason':str(e) or 'unsupported layout or validation failure','sha256':hashlib.sha256(b).hexdigest()})
  (dest/'MeshManifest.json').write_text(json.dumps({'meshes':manifest},ensure_ascii=False,separators=(',',':')),encoding='utf8')
  for nm,header,rows in [('Stage351_Component_Links.csv',['scene','gameobject','component','class_id','offset','target','status'],links),('Stage351_MonoBehaviour_Scripts.csv',['scene','gameobject','name','component','script','class','namespace','assembly','status','bytes'],script_rows)]:
   with (reports/nm).open('w',encoding='utf-8-sig',newline='') as f:w=csv.writer(f);w.writerow(header);w.writerows(rows)
  (reports/'Stage351_Mesh_Unresolved.json').write_text(json.dumps(failures,ensure_ascii=False,indent=2),encoding='utf8')
  summary={'sourceFiles':len(sources),'skippedSources':skip,'sceneStats':scene_stats,'scriptDefinitions':len(scripts),'monoBehaviours':len(script_rows),'monoBehavioursNamed':sum(bool(r[5]) for r in script_rows),'links':dict(collections.Counter(r[-1] for r in links)),'meshReferencesUnique':len(used),'meshesDecoded':len(manifest),'meshFailures':len(failures),'meshMethods':dict(collections.Counter(x['method'] for x in manifest)),'uniqueTriangles':sum(x['triangles'] for x in manifest),'unityRuntimeVerified':False}
  (reports/'Stage351_Recovery_Report.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf8');print(json.dumps({k:v for k,v in summary.items() if k not in ['sceneStats','skippedSources']},ensure_ascii=False),flush=True)
if __name__=='__main__':main()
