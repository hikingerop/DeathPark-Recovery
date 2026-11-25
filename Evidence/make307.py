from p305 import *
from gl307 import decode
from shader307 import TARGETS,read_shader
import shutil, numpy as np, math, csv
from PIL import Image
from pathlib import Path
root=Path('/mnt/data/ParkProject_Unity_Stage30_7'); old=Path('/mnt/data/ParkProject_Unity_Stage30_6');shutil.copytree(old,root,dirs_exist_ok=True)
base=root/'Assets/ParkProject';ev=root/'Evidence';md=base/'Metadata'; texdir=base/'Textures/Stage307';texdir.mkdir(exist_ok=True)
cache={f:parse(f)[0] for f in ['level3','globalgamemanagers.assets','sharedassets0.assets','sharedassets1.assets','sharedassets2.assets','sharedassets3.assets']}
profiles=json.loads((md/'stage305_material_profiles.json').read_text())['materials']; desc=json.loads((md/'glb_unity_import_descriptor.json').read_text())
sha=lambda b:hashlib.sha256(b).hexdigest()
textures={};links=[]
# Validate ASTC and ETC2 decoder on known constant blocks; ETC1 subset of ETC2 RGB8.
for fmt,sz in [(51,8),(52,10)]: assert (decode(bytes.fromhex('fc fd ff ff ff ff ff ff 22 22 44 44 88 88 ff ff'),sz,sz,fmt)==[34,68,136,255]).all()
assert (decode(bytes(8),4,4,34)==[2,2,2,255]).all()
def texture(f,pid,usage):
 key=(f,pid,usage)
 if key in textures:return textures[key]
 c,b=cache[f][pid];assert c==28;r=R(b);name=r.s();_,w,h,total,_,fmt,mips=struct.unpack_from('<7I',b,r.p);assert fmt in (34,51,52) and 0<w<=4096 and 0<h<=4096
 block={34:4,51:8,52:10}[fmt]; bs=8 if fmt==34 else 16
 sizes=[((max(1,w>>i)+block-1)//block)*((max(1,h>>i)+block-1)//block)*bs for i in range(mips)]
 assert sum(sizes)==total==struct.unpack_from('<I',b,r.p+88)[0];raw=b[r.p+92:r.p+92+total];assert len(raw)==total and b[r.p+92+total:]==bytes(16)
 # GPU-independent software GL decode, preserve the base-mip pixel values (no gamma conversion).
 pixels=decode(raw[:sizes[0]],w,h,fmt);assert pixels.shape==(h,w,4)
 filename=f'{f.split(".")[0]}_{pid}_{usage}.png';out=texdir/filename;Image.fromarray(pixels[::-1]).save(out);Image.open(out).verify()
 info=dict(asset=f,pathId=pid,name=name,usage=usage,width=w,height=h,formatId=fmt,mips=mips,payloadBytes=total,baseMipBytes=sizes[0],rawSHA256=sha(raw),objectSHA256=sha(b),pngSHA256=sha(out.read_bytes()),alphaMin=int(pixels[:,:,3].min()),alphaMax=int(pixels[:,:,3].max()),path='Assets/ParkProject/Textures/Stage307/'+filename)
 textures[key]=info;return info
# Scene RenderSettings external reference file 4 resolves to sharedassets0 in serialized external table.
rs=cache['level3'][8992][1]; assert struct.unpack_from('<iq',rs,108)==(4,5)
_,tail=parse('level3'); externals=re.findall(rb'[ -~]{5,}',tail);assert externals[:4]==[b'globalgamemanagers.assets',b'sharedassets3.assets',b'sharedassets2.assets',b'sharedassets0.assets']
sm=material(cache['sharedassets0.assets'][5][1]);assert sm['name']=='SkyMidnight' and sm['shader']==(0,937)
sky=[]
for t in sm['textures']:
 fid,pid=t['reference'];assert fid==0; info=texture('sharedassets0.assets',pid,'sky');sky.append(dict(slot=t['key'],path=info['path'],pathId=pid))
assert len(sky)==6
for a in profiles:
 for t in a['textureSlots']:
  if t['pathId']=='0' or t['key']=='_MainTex':continue
  assert t['fileId']==0 and t['scale']==[1.0,1.0] and t['offset']==[0.0,0.0]
  f=desc['materials'][a['index']]['name'].split('_')[1];usage={'_BumpMap':'normal','_SpecGlossMap':'spec','_MetallicGlossMap':'metal','_EmissionMap':'emission'}[t['key']]; info=texture(f,int(t['pathId']),usage)
  kw={'_BumpMap':'_NORMALMAP','_SpecGlossMap':'_SPECGLOSSMAP','_MetallicGlossMap':'_METALLICGLOSSMAP','_EmissionMap':'_EMISSION'}[t['key']];assert kw in a['validKeywords']
  links.append(dict(index=a['index'],slot=t['key'],path=info['path'],usage=usage,keyword=kw,pathId=int(t['pathId'])))
atlas=texture('sharedassets3.assets',224,'lightmap'); oldpix=np.array(Image.open(base/'Textures/Stage306_Lightmap.png').convert('RGB'));newpix=np.array(Image.open(root/atlas['path']).convert('RGB'));assert oldpix.shape==newpix.shape
compare={'exactRGB':bool(np.array_equal(oldpix,newpix)), 'exactRGBVerticalFlip':bool(np.array_equal(oldpix,newpix[::-1])), 'meanAbsoluteDifference':float(np.abs(oldpix.astype(float)-newpix).mean()),'meanAbsoluteDifferenceVerticalFlip':float(np.abs(oldpix.astype(float)-newpix[::-1]).mean())}
shaders=[];programs=[]
for f,pid,n in TARGETS:
 b=cache[f][pid][1];props,fallback,res=read_shader(b,n);platforms=[]
 for plat,comp,dec,records,data in res:
  platforms.append(dict(platformId=plat,compressedBytes=comp,decompressedBytes=dec,recordCount=len(records),glslRecordCount=sum(b'#version' in r for r in records),decompressedSHA256=sha(data)))
  for i,rec in enumerate(records):programs.append(dict(shader=n,platformId=plat,index=i,bytes=len(rec),sha256=sha(rec),containsGLSL=b'#version' in rec))
 shaders.append(dict(asset=f,pathId=pid,name=n,sha256=sha(b),properties=props,fallback=fallback,platforms=platforms))
(ev/'stage307_shader_programs.json').write_text(json.dumps({'shaders':shaders,'programRecords':programs},ensure_ascii=False,indent=2))
(ev/'stage307_texture_provenance.json').write_text(json.dumps({'textures':list(textures.values()),'skyMaterial':sm,'lightmapComparison':compare},ensure_ascii=False,indent=2))
# Runtime schema contains only needed paths/properties; no opaque shader blob is treated as ShaderLab.
config={'sky':sky,'exposure':next(x['value'] for x in sm['floats'] if x['key']=='_Exposure'),'rotation':next(x['value'] for x in sm['floats'] if x['key']=='_Rotation'),'tint':next(x['value'] for x in sm['colors'] if x['key']=='_Tint'),'maps':links,'lightmap':atlas['path']}
(md/'stage307_graphics.json').write_text(json.dumps(config,ensure_ascii=False,indent=2))
summary=dict(stage='30.7',sourceAPK=sha(Path(Z.filename).read_bytes()),textureCount=len(textures),skyFaces=len(sky),additionalMapLinks=len(links),uniqueAdditionalMaps=len(textures)-7,affectedMaterials=len(set(x['index'] for x in links)),lightmapComparison=compare,shaderObjects=len(shaders),platformBlobs=sum(len(x['platforms']) for x in shaders),programRecords=len(programs),glslRecords=sum(x['containsGLSL'] for x in programs),geometryUnchanged=sha((base/'Source/Level3_Recovered_Geometry.glb').read_bytes())==sha((old/'Assets/ParkProject/Source/Level3_Recovered_Geometry.glb').read_bytes()),unityEditorTested=False)
(ev/'stage307_validation.json').write_text(json.dumps(summary,indent=2));print(summary)
for f in ['make307.py','gl307.py','shader307.py']:shutil.copy('/tmp/'+f,ev/f)
