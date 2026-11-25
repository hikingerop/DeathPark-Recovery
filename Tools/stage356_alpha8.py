import argparse, pathlib, json, hashlib, zipfile, struct, re, collections
import numpy as np
from PIL import Image
from stage351_recover import Source, U, string
p=argparse.ArgumentParser();p.add_argument('--apk',required=True);p.add_argument('--base',required=True);p.add_argument('--out',required=True);a=p.parse_args();base=pathlib.Path(a.base);out=pathlib.Path(a.out);r=out/'Assets/ParkProject/Recovery351';d=json.loads((r/'TextureManifest.json').read_text());z=zipfile.ZipFile(a.apk);prefix='assets/bin/Data/';sources={};outrows=[]
for t in d['textures']:
 if t['format']!='Alpha8':continue
 n,pid=t['key'].rsplit(':',1)
 if n not in sources:
  parts=[x for x in z.namelist() if x==prefix+n or re.fullmatch(re.escape(prefix+n)+r'\.split\d+',x)];sources[n]=Source(n,b''.join(z.read(x) for x in sorted(parts,key=lambda x:int(x.rsplit('.split',1)[-1]) if '.split' in x else 0)))
 b=sources[n].raw(int(pid));nm,q=string(b,0);w,h=U(b,q+4),U(b,q+8);assert U(b,q+20)==1 and t['width']==w and t['height']==h
 alpha=np.frombuffer(b[q+92:q+92+w*h],dtype='u1').reshape(h,w)[::-1];rgba=np.full((h,w,4),255,np.uint8);rgba[:,:,3]=alpha
 path=r/'Alpha8'/t['file'];path.parent.mkdir(parents=True,exist_ok=True);Image.fromarray(rgba).save(path);assert np.array_equal(np.asarray(Image.open(path))[:,:,3],alpha)
 prev=base/'Assets/ParkProject/Recovery351/Textures'/t['file'];matches=False
 if prev.exists():matches=bool(np.array_equal(np.asarray(Image.open(prev).convert('RGBA'))[:,:,0],alpha))
 t['alphaFile']='Alpha8/'+t['file'];t['alphaFileSHA256']=hashlib.sha256(path.read_bytes()).hexdigest();outrows.append({'key':t['key'],'name':nm,'file':t['alphaFile'],'alphaSHA256':hashlib.sha256(alpha.tobytes()).hexdigest(),'oldGrayChannelMatches':matches})
(r/'TextureManifest.json').write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf8');(out/'Reports/Stage356_Alpha8_Recovery.json').write_text(json.dumps({'variants':outrows,'count':len(outrows),'oldGrayscaleVerified':sum(x['oldGrayChannelMatches'] for x in outrows),'note':'White RGB and byte-exact source alpha in RGBA PNG; prior grayscale untouched.'},ensure_ascii=False,indent=2),encoding='utf8');print('Alpha8',len(outrows))
