import argparse,collections,hashlib,json,pathlib,re,struct,zipfile,math
import numpy as np
from PIL import Image
from stage351_recover import Source,U,I,F,P,string,key,align4,packvec
from stage356_gl_decode import decode,fmtmap
ap=argparse.ArgumentParser();ap.add_argument('--apk',required=True);ap.add_argument('--base',required=True);ap.add_argument('--out',required=True);a=ap.parse_args();base=pathlib.Path(a.base);out=pathlib.Path(a.out);old=base/'Assets/ParkProject/Recovery351';dest=out/'Assets/ParkProject/Recovery351';rd=out/'Assets/ParkProject/Recovery356';r=out/'Reports'
def load(p):return json.loads(p.read_text())
def write(p,x):p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(x,ensure_ascii=False,indent=2,allow_nan=False),encoding='utf8')
def sha(b):return hashlib.sha256(b).hexdigest()
z=zipfile.ZipFile(a.apk);prefix='assets/bin/Data/';groups=collections.defaultdict(list)
for n in z.namelist():
 if n.startswith(prefix):
  stem=re.sub(r'\.split\d+$','',n[len(prefix):]);
  if re.fullmatch(r'level\d+|sharedassets\d+\.assets|globalgamemanagers(?:\.assets)?|[0-9a-f]{32}|Resources/unity.*',stem):groups[stem].append(n)
src={};errs={}
for n,parts in groups.items():
 try:src[n]=Source(n,b''.join(z.read(p) for p in sorted(parts,key=lambda x:int(x.rsplit('.split',1)[-1]) if '.split' in x else 0)))
 except Exception as e:errs[n]=str(e)
def refobj(ref):return src[ref[0]].obj[ref[1]] if ref and ref[0] in src and ref[1] in src[ref[0]].obj else None
M={m['key']:m for m in load(old/'MeshManifest.json')['meshes']};empty={};missing=[]
for x in load(base/'Reports/Stage351_Mesh_Unresolved.json'):
 n,p=x['key'].rsplit(':',1);b=src[n].raw(int(p));nm,q=string(b,0);ns=U(b,q);q+=4;subs=[struct.unpack_from('<6I6f',b,q+48*j) for j in range(ns)];q+=48*ns;idx=U(b,q+44);q=align4(q+48+idx);vc,nc=U(b,q),U(b,q+4);q+=8+nc*4;dl=U(b,q);q=align4(q+4+dl);arr=[]
 for f in [1,1,1,1,0,0,0,1,0,0]:v,q=packvec(b,q,f);arr.append(len(v))
 assert not any(arr) and not idx and not vc and not dl and all(s[1]==0 and s[5]==0 for s in subs) and b[-16:]==bytes(16) and sha(b)==x['sha256'];empty[x['key']]={'name':nm,'sourceHash':sha(b),'vertices':vc,'indicesBytes':idx,'packedLengths':arr,'status':'ORIGINAL_EMPTY_MESH'}
rc=collections.Counter();cc=collections.Counter();lightmaps=[];animators=[];directors=[];audio=[]
for f in sorted((old/'Bindings').glob('*.json')):
 d=load(f);i=d['sceneIndex'];s=src['level'+str(i)]
 for n in d['nodes']:
  cs=n['components'];mf=next((x for x in cs if x['classId']==33),None);mr=next((x for x in cs if x['classId']==23),None)
  if mr:
   k=(mf or {}).get('mesh','');st='DECODED' if k in M else 'EMPTY_SOURCE_MESH' if k in empty else 'NO_MESHFILTER' if mf is None else 'NULL_SOURCE_MESH' if not k else 'UNRESOLVED';rc[st]+=1
   if st!='DECODED':
    if mf:assert key(s.ref(s.raw(int(mf['id'])),12))==k
    missing.append({'scene':i,'gameObject':n['pathId'],'name':n['name'],'component':mr['id'],'classId':23,'meshKey':k,'status':st})
  for c in cs:
   cl=c['classId'];b=s.raw(int(c['id']))
   if cl==64:
    k=c.get('mesh','');st='DECODED' if k in M and (not c.get('isTrigger') or c.get('convex')) else 'EMPTY_SOURCE_MESH' if k in empty else 'NULL_SOURCE_MESH' if not k else 'UNRESOLVED';cc[st]+=1
    if st!='DECODED':missing.append({'scene':i,'gameObject':n['pathId'],'name':n['name'],'component':c['id'],'classId':64,'meshKey':k,'status':st})
   elif cl in (95,320,82):
    assert P(b,0)==(0,int(n['pathId']));row={'scene':i,'gameObject':n['pathId'],'name':n['name'],'component':c['id'],'sourceHash':sha(b)}
    if cl==95:
     av=s.ref(b,16);co=s.ref(b,28);animators.append(dict(row,avatar=key(av),controller=key(co),avatarResolved=bool(refobj(av) and refobj(av)[1]==90),controllerResolved=bool(refobj(co) and refobj(co)[1] in (91,221))))
    elif cl==320:
     ref=s.ref(b,16);directors.append(dict(row,playableAsset=key(ref),resolvedClass=refobj(ref)[1] if refobj(ref) else None))
    else:audio.append(dict(row,clip=key(s.ref(b,40)),mixerGroup=key(s.ref(b,16)),enabled=bool(b[12]),playOnAwake=bool(b[52]),volume=F(b,56,1)[0],pitch=F(b,60,1)[0],loop=bool(b[64]),priority=I(b,68),dopplerLevel=F(b,72,1)[0],minDistance=F(b,76,1)[0],maxDistance=F(b,80,1)[0]))
 b=s.raw(next(p for p,o in s.obj.items() if o[1]==157));count=U(b,36);assert len(b)==76+36*count;maps=[]
 for j in range(count):
  refs=[s.ref(b,40+36*j+12*k) for k in range(3)];assert all(x is None or (refobj(x) and refobj(x)[1]==28) for x in refs);maps.append({'colorKey':key(refs[0]),'directionKey':key(refs[1]),'shadowKey':key(refs[2])})
 row={'sceneIndex':i,'sceneName':d['sceneName'],'sourceHash':sha(b),'maps':maps};b=s.raw(next(p for p,o in s.obj.items() if o[1]==104));assert len(b)==333 and b[0] in (0,1) and not any(b[1:4]);row['renderSettings']={'sourceHash':sha(b),'fog':bool(b[0]),'fogColor':F(b,4,4),'fogMode':I(b,20),'fogDensity':F(b,24,1)[0],'fogStart':F(b,28,1)[0],'fogEnd':F(b,32,1)[0],'ambientSky':F(b,36,4),'ambientEquator':F(b,52,4),'ambientGround':F(b,68,4),'ambientIntensity':F(b,84,1)[0],'ambientMode':I(b,88),'subtractiveShadowColor':F(b,92,4),'skyboxKey':key(s.ref(b,108))};lightmaps.append(row)
write(r/'Stage354_Geometry_Source_Gaps.json',{'emptySourceMeshes':empty,'renderers':dict(rc),'colliders':dict(cc),'remainingComponents':missing,'note':'Decoded means payload exists, not runtime verified.'})
print('GEOMETRY',rc,cc,flush=True)
tex={t['key']:t for t in load(old/'TextureManifest.json')['textures']};prior=set(tex);new=[];fails=[];comparison=[]
fmt_names={1:'Alpha8',3:'RGB24',4:'RGBA32',13:'RGBA4444',34:'ETC_RGB4',45:'ETC2_RGB',46:'ETC2_RGBA1',47:'ETC2_RGBA8',48:'ASTC_RGB_4x4',49:'ASTC_RGB_5x5',50:'ASTC_RGB_6x6',51:'ASTC_RGB_8x8',52:'ASTC_RGB_10x10',53:'ASTC_RGB_12x12'}
for s in src.values():
 for pid,o in s.obj.items():
  if o[1]!=28:continue
  k=key((s.name,pid));b=s.raw(pid);nm,q=string(b,0)
  try:
   w,h,L0,fmt,mips=U(b,q+4),U(b,q+8),U(b,q+12),U(b,q+20),U(b,q+24);L=U(b,q+88);start=q+92
   if not w or not h or not L:raise ValueError('empty source texture')
   assert 0<w<=16384 and 0<h<=16384 and 1<=mips<=16 and L==L0 and align4(start+L)+16==len(b) and not any(b[align4(start+L):]),'unsupported storage layout'
   if fmt in fmtmap:
    _,bx,by,bs=fmtmap[fmt];sizes=[((max(1,w>>m)+bx-1)//bx)*((max(1,h>>m)+by-1)//by)*bs for m in range(mips)]
   else:
    bpp={1:1,3:3,4:4,13:2}[fmt];sizes=[max(1,w>>m)*max(1,h>>m)*bpp for m in range(mips)]
   assert sum(sizes)==L,'mipmap size mismatch';blob=b[start:start+L];data=blob[:sizes[0]]
   if fmt in fmtmap:px=decode(fmt,w,h,data)
   elif fmt==4:px=np.frombuffer(data,dtype='u1').reshape(h,w,4)
   elif fmt==3:px=np.concatenate((np.frombuffer(data,dtype='u1').reshape(h,w,3),np.full((h,w,1),255,dtype='u1')),axis=2)
   elif fmt==1:px=np.concatenate((np.full((h,w,3),255,dtype='u1'),np.frombuffer(data,dtype='u1').reshape(h,w,1)),axis=2)
   elif fmt==13:
    v=np.frombuffer(data,dtype='<u2').reshape(h,w);px=np.stack([((v>>shift)&15)*17 for shift in (12,8,4,0)],axis=2).astype('u1')
   px=np.ascontiguousarray(px[::-1]);assert px.shape==(h,w,4)
   if k in prior:
    op=np.asarray(Image.open(old/'Textures'/tex[k]['file']).convert('RGBA'));assert op.shape==px.shape;diff=np.abs(px.astype(np.int16)-op.astype(np.int16));comparison.append({'key':k,'format':fmt,'meanAbsDifference':float(diff.mean()),'maxDifference':int(diff.max())});continue
   fn='texture_'+re.sub(r'[^a-zA-Z0-9_-]','_',s.name)+'_'+str(pid)+'.png';p=dest/'Textures'/fn;p.parent.mkdir(parents=True,exist_ok=True);Image.fromarray(px).save(p);assert np.array_equal(np.asarray(Image.open(p)),px)
   row={'key':k,'name':nm,'file':fn,'width':w,'height':h,'format':fmt_names[fmt],'sourceObjectSHA256':sha(b),'sourceTexturePayloadSHA256':sha(blob),'pngSHA256':sha(p.read_bytes()),'mipCountSource':mips,'status':'RECOVERED_TOP_MIP_FROM_APK'};tex[k]=row;new.append(row)
  except Exception as e:fails.append({'key':k,'name':nm,'priorPNGExists':k in prior,'reason':str(e) or 'validation failed'})
write(dest/'TextureManifest.json',{'textures':list(tex.values())});write(r/'Stage356_Texture_Decode_Report.json',{'priorCount':len(prior),'newCount':len(new),'totalCount':len(tex),'newTextures':new,'failures':fails,'priorPixelComparison':comparison,'notes':['Top mip only; ASTC/ETC rounding may differ; RGBA4444 assumes high-to-low RGBA nibble order. Previous PNGs not overwritten.']})
mats=load(old/'MaterialManifest.json');fixed=0;missingtex=[]
for m in mats['materials']:
 for t in m['textures']:
  if t['key'] and not t['file'] and t['key'] in tex:t['file']=tex[t['key']]['file'];fixed+=1
  if t['key'] and not t['file']:missingtex.append({'material':m['key'],'slot':t['slot'],'texture':t['key']})
write(dest/'MaterialManifest.json',mats);write(r/'Stage356_Material_Texture_Links.json',{'fixedSlots':fixed,'remainingSlots':missingtex})
for scene in lightmaps:
 for m in scene['maps']:
  for f in ('color','direction','shadow'):m[f+'File']=tex.get(m[f+'Key'],{}).get('file','')
write(rd/'SceneLighting.json',{'scenes':lightmaps});print('TEXTURES',len(new),len(tex),len(fails),'SLOTS',fixed,len(missingtex),flush=True)
anim=[]
for s in src.values():
 for pid,o in s.obj.items():
  if o[1] not in (74,90,91):continue
  b=s.raw(pid);nm,q=string(b,0);row={'key':key((s.name,pid)),'name':nm,'classId':o[1],'bytes':len(b),'sha256':sha(b)}
  if o[1]==74 and len(b)>=q+36 and all(b[q+j] in (0,1) for j in range(3)) and not any(U(b,q+4+j*4) for j in range(7)):
   rate=F(b,q+32,1)[0]
   if math.isfinite(rate) and 1<=rate<=240:row['sampleRateCandidate']=rate
  if o[1]==90:
   size,n=U(b,q),U(b,q+4)
   if 0<n<2000 and q+8+n*8<=len(b):
    nodes=[struct.unpack_from('<ii',b,q+8+j*8) for j in range(n)]
    if all(-1<=p<j for j,(p,axis) in enumerate(nodes)):row['skeletonParents']=[p for p,axis in nodes];row['skeletonNodeCount']=n
  anim.append(row)
write(r/'Stage355_Animation_Source_Index.json',{'assets':anim,'animators':animators,'playableDirectors':directors,'limitations':['No animation curves or runtime controller reconstructed.']});write(rd/'AudioSourceProfiles.json',{'sources':audio})
summary={'stage':'35.4–35.6','sources':len(src),'sourceParseErrors':errs,'geometry':{'renderers':dict(rc),'colliders':dict(cc),'emptySourceMeshObjects':len(empty)},'textures':{'sourceCount':sum(o[1]==28 for s in src.values() for o in s.obj.values()),'prior':len(prior),'new':len(new),'total':len(tex),'failures':len(fails),'priorCompared':len(comparison),'priorExact':sum(x['maxDifference']==0 for x in comparison),'fixedMaterialSlots':fixed,'remainingMaterialSlots':len(missingtex)},'lighting':{'scenesWithSourceLightmaps':sum(bool(x['maps']) for x in lightmaps),'mapsWithPNG':sum(bool(m['colorFile']) for x in lightmaps for m in x['maps']),'renderSettings':len(lightmaps)},'animation':{'counts':dict(collections.Counter(str(x['classId']) for x in anim)),'avatarParentTables':sum('skeletonParents' in x for x in anim),'clipRateCandidates':sum('sampleRateCandidate' in x for x in anim),'animators':len(animators),'directors':len(directors)},'audioSourceProfiles':len(audio),'unityVerified':False};write(r/'Stage356_Recovery_Summary.json',summary);print(json.dumps(summary,ensure_ascii=False,indent=2))
