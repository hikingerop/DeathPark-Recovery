#!/usr/bin/env python3
"""Provenance-link previous PNG exports and original material records; extract FSB5 banks by exact APK resource offsets."""
import argparse,collections,csv,hashlib,io,json,math,pathlib,re,struct,wave,zipfile
from PIL import Image
from stage351_recover import Source,key,string,U,F

def sha(b):return hashlib.sha256(b).hexdigest()
def dump(path,x):path.write_text(json.dumps(x,ensure_ascii=False,indent=2,allow_nan=False),encoding='utf8')
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--apk',required=True);ap.add_argument('--textures',required=True);ap.add_argument('--base',required=True);ap.add_argument('--out',required=True);a=ap.parse_args();base=pathlib.Path(a.base);root=pathlib.Path(a.out);dest=root/'Assets/ParkProject/Recovery351';texdir=dest/'Textures';aud=root/'SourceOriginal/AudioFSB5';reports=root/'Reports'
 for p in [texdir,aud,reports]:p.mkdir(parents=True,exist_ok=True)
 src={};prefix='assets/bin/Data/'
 with zipfile.ZipFile(a.apk) as apk:
  groups=collections.defaultdict(list)
  for n in apk.namelist():
   if n.startswith(prefix):
    short=n[len(prefix):];stem=re.sub(r'\.split\d+$','',short)
    if re.fullmatch(r'level\d+|sharedassets\d+\.assets|globalgamemanagers(?:\.assets)?|[0-9a-f]{32}|Resources/unity.*',stem):groups[stem].append(n)
  for n,parts in groups.items():
   src[n]=Source(n,b''.join(apk.read(p) for p in sorted(parts,key=lambda x:int(x.rsplit('.split',1)[-1]) if '.split' in x else 0)))
  # Link previous PNGs to corresponding original Texture2D using source path, class, name, dimensions; verify decoded PNG integrity, not pixel equality.
  tex={};tex_fail=[]
  with zipfile.ZipFile(a.textures) as z:
   for row in csv.DictReader(io.StringIO(z.read('texture_manifest.csv').decode('utf-8-sig'))):
    try:
     s=src[row['source']];pid=int(row['path_id']);assert s.obj[pid][1]==28
     b=s.raw(pid);name,p=string(b,0);assert name==row['name']
     member=row['output'];assert member in z.namelist() and member.endswith('.png');png=z.read(member)
     w,h=int(row['width']),int(row['height']);im=Image.open(io.BytesIO(png));assert im.size==(w,h);im.verify()
     # Verify dimensions against original header; Unity 6000 Texture2D width/height are located at p+12 / p+16 (verified below), use exact adjacent pair within prefix as conservative gate.
     assert any((U(b,k),U(b,k+4))==(w,h) for k in range(p,min(p+64,len(b)-8)+1,4))
     filename='texture_'+re.sub(r'[^a-zA-Z0-9_-]','_',s.name)+'_'+str(pid)+'.png';(texdir/filename).write_bytes(png)
     t={'key':key((s.name,pid)),'name':name,'file':filename,'width':w,'height':h,'format':row['texture_format'],'sourceObjectSHA256':sha(b),'pngSHA256':sha(png),'status':'PRIOR_PNG_VERIFIED_ID_DIMENSIONS'};tex[t['key']]=t
    except Exception as e:tex_fail.append({'key':row['source']+':'+row['path_id'],'name':row['name'],'error':str(e) or 'validation failed'})
  # Full 567 earlier decoded property sets; compare exact source-object hashes before using.
  profiles=json.loads((base/'Evidence/stage305_material_properties_all.json').read_text())['materials'];shaderNames={r['source_asset']+':'+r['source_path_id']:r['resolved_shader_name'] for r in csv.DictReader(open(base/'Reports/Original_567_Materials_Catalog.csv',encoding='utf-8-sig'))}
  mats={};mat_fail=[];missingtex=[]
  for row in profiles:
   try:
    s=src[row['asset']];pid=int(row['pathId']);b=s.raw(pid);assert s.obj[pid][1]==21 and sha(b)==row['sha256'];k=key((s.name,pid));name,_=string(b,0);assert name==row['name']
    out={'key':k,'name':name,'shaderName':shaderNames.get(k,''),'sha256':sha(b),'colors':row['colors'],'floats':row['floats'],'ints':row['ints'],'validKeywords':row['validKeywords'],'renderQueue':row['renderQueue'],'doubleSidedGI':row['doubleSidedGI'],'instancing':row['instancing'],'textures':[]}
    for t in row['textures']:
     fid,tid=t['reference'];ref='' if tid==0 else key((s.name if fid==0 else s.ext[fid-1],tid));tx=tex.get(ref);out['textures'].append({'slot':t['key'],'key':ref,'file':tx['file'] if tx else '', 'scale':t['scale'],'offset':t['offset']})
     if ref and tx is None:missingtex.append((k,t['key'],ref))
    mats[k]=out
   except Exception as e:mat_fail.append({'key':str(row.get('asset'))+':'+str(row.get('pathId')),'reason':str(e) or 'validation failed'})
  # Extend prior park-only material inventory to all scenes, independently verify parser against existing 567.
  def parse_mat(b):
   p=0
   def read_s():
    nonlocal p
    x,p=string(b,p);return x
   def take(fmt):
    nonlocal p
    x=struct.unpack_from('<'+fmt,b,p);p+=struct.calcsize('<'+fmt);return x[0] if len(x)==1 else list(x)
   def arr(fn):
    n=take('I');assert n<20000;return [fn() for _ in range(n)]
   name=read_s();shader=take('iq');valid=arr(read_s);invalid=arr(read_s);lm=take('I');inst=take('B');ds=take('B');p=(p+3)&~3;queue=take('i');tags=arr(lambda:{'key':read_s(),'value':read_s()});disabled=arr(read_s)
   textures=arr(lambda:{'key':read_s(),'reference':take('iq'),'scale':take('ff'),'offset':take('ff')});ints=arr(lambda:{'key':read_s(),'value':take('i')});floats=arr(lambda:{'key':read_s(),'value':take('f')});colors=arr(lambda:{'key':read_s(),'value':take('ffff')});assert b[p:]==bytes(4)
   def sanitize(x):
    if isinstance(x,float) and not math.isfinite(x):return str(x)
    if isinstance(x,list):return [sanitize(y) for y in x]
    if isinstance(x,dict):return {k:sanitize(v) for k,v in x.items()}
    return x
   return sanitize({'name':name,'shader':shader,'validKeywords':valid,'invalidKeywords':invalid,'lightmapFlags':lm,'instancing':bool(inst),'doubleSidedGI':bool(ds),'renderQueue':queue,'tags':tags,'disabledPasses':disabled,'textures':textures,'ints':ints,'floats':floats,'colors':colors})
  prior_match=0
  for row in profiles:
   s=src[row['asset']];v=parse_mat(s.raw(int(row['pathId'])));assert all(row[k]==val for k,val in v.items()),(row['name'],[k for k,val in v.items() if row[k]!=val]);prior_match+=1
  shader_by_ref={}
  for row in csv.DictReader(open(base/'Reports/Original_567_Materials_Catalog.csv',encoding='utf-8-sig')):
   if row['resolved_shader_asset'] and row['resolved_shader_path_id']:shader_by_ref[row['resolved_shader_asset']+':'+row['resolved_shader_path_id']]=row['resolved_shader_name']
  extra=0
  for s in src.values():
   for pid,o in s.obj.items():
    if o[1]!=21:continue
    k=key((s.name,pid))
    if k in mats:continue
    try:
     b=s.raw(pid);v=parse_mat(b);fid,tid=v['shader'];shref='' if tid==0 else key((s.name if fid==0 else s.ext[fid-1],tid));out={'key':k,'name':v['name'],'shaderName':shader_by_ref.get(shref,''),'shaderRef':shref,'sha256':sha(b),'colors':v['colors'],'floats':v['floats'],'ints':v['ints'],'validKeywords':v['validKeywords'],'renderQueue':v['renderQueue'],'doubleSidedGI':v['doubleSidedGI'],'instancing':v['instancing'],'textures':[]}
     for t in v['textures']:
      fid,tid=t['reference'];ref='' if tid==0 else key((s.name if fid==0 else s.ext[fid-1],tid));tx=tex.get(ref);out['textures'].append({'slot':t['key'],'key':ref,'file':tx['file'] if tx else '', 'scale':t['scale'],'offset':t['offset']})
      if ref and tx is None:missingtex.append((k,t['key'],ref))
     json.dumps(out,allow_nan=False);mats[k]=out;extra+=1
    except Exception as e:mat_fail.append({'key':k,'reason':str(e) or 'validation failed'})
  # Original FSB5 per clip. Do not decode unknown codecs or synthesize sound. Validate header and resource slice, compare sample count/duration.
  clips=[];audio_fail=[];codecs=collections.Counter();resource={}
  for s in src.values():
   for pid,o in s.obj.items():
    if o[1]!=83:continue
    try:
     b=s.raw(pid);name,p=string(b,0);loadType,ch,rate,bits=struct.unpack_from('<4i',b,p);duration=F(b,p+16,1)[0];rn,q=string(b,p+32);off,size=struct.unpack_from('<QQ',b,q);compression=U(b,q+16)
     assert 0<ch<=8 and 1000<=rate<=192000 and 0<=duration<=36000 and size>0
     if rn not in resource:resource[rn]=apk.read(prefix+rn)
     bank=resource[rn][off:off+size];assert len(bank)==size and bank[:4]==b'FSB5'
     version,n,headers,names,databytes,mode=struct.unpack_from('<6I',bank,4);assert version==1 and n==1 and 60+headers+names+databytes<=size
     sh=struct.unpack_from('<Q',bank,60)[0];samples=sh>>34;assert samples>0 and abs(samples/rate-duration)<max(.1,duration*.02)
     filename='clip_'+re.sub(r'[^a-zA-Z0-9_-]','_',s.name)+'_'+str(pid)+'.fsb';(aud/filename).write_bytes(bank);codecs[str(mode)]+=1
     clips.append({'key':key((s.name,pid)),'name':name,'resource':rn,'offset':off,'size':size,'channels':ch,'sampleRate':rate,'samples':samples,'duration':duration,'codecMode':mode,'compression':compression,'bankFile':filename,'sha256':sha(bank),'status':'ORIGINAL_FSB5_EXTRACTED_NOT_WAV'})
    except Exception as e:audio_fail.append({'key':key((s.name,pid)),'reason':str(e) or 'validation failed'})
  dump(reports/'Stage352_Material_Properties_Original.json',{'materials':list(mats.values())})
  for mat in mats.values():
   mat['colors']=[x for x in mat['colors'] if all(isinstance(v,(int,float)) and math.isfinite(v) for v in x['value'])]
   mat['floats']=[x for x in mat['floats'] if isinstance(x['value'],(int,float)) and math.isfinite(x['value'])]
  dump(dest/'MaterialManifest.json',{'materials':list(mats.values())});dump(dest/'TextureManifest.json',{'textures':list(tex.values())});dump(reports/'Stage352_Texture_Unresolved.json',tex_fail);dump(reports/'Stage352_Material_Unresolved.json',mat_fail);dump(reports/'Stage352_Audio_Manifest.json',{'clips':clips,'failures':audio_fail,'codecCounts':dict(codecs)})
  with (reports/'Stage352_Missing_Material_Textures.csv').open('w',encoding='utf-8-sig',newline='') as f:w=csv.writer(f);w.writerow(['material','slot','texture']);w.writerows(missingtex)
  bindings=[json.loads(p.read_text()) for p in sorted((dest/'Bindings').glob('*.json'))];used=set(t for s in bindings for n in s['nodes'] for c in n['components'] for t in c.get('materials',[]) if t);used_clip=set(c['clip'] for s in bindings for n in s['nodes'] for c in n['components'] if c.get('clip'))
  summary={'previousPNGValidated':len(tex),'textureFailures':len(tex_fail),'materialPropertiesVerified':len(mats),'priorMaterialParserExactMatches':prior_match,'additionalMaterialRecordsDecoded':extra,'materialFailures':len(mat_fail),'usedMaterialKeys':len(used),'usedMaterialKeysMapped':len(used & mats.keys()),'missingMaterialTextureSlots':len(missingtex),'originalFSB5Clips':len(clips),'audioFailures':len(audio_fail),'usedClipReferences':len(used_clip),'usedClipReferencesExtracted':len(used_clip & {c['key'] for c in clips}),'audioCodecModes':dict(codecs),'unityRuntimeVerified':False,'limitations':['PNG linkage verified by APK file, PathID, type, name and dimensions; prior decoder pixels were not independently re-decoded','Original material properties validated with SHA256, shader source not reconstructed','FSB5 banks extracted verbatim; WAV decoding not performed']};dump(reports/'Stage352_Assets_Report.json',summary);print(json.dumps(summary,ensure_ascii=False))
if __name__=='__main__':main()
