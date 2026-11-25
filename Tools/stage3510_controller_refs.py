#!/usr/bin/env python3
"""Validate counted clip reference arrays against serialized class IDs; not a state machine decoder."""
import argparse,collections,hashlib,json,pathlib,re,zipfile
from stage351_recover import Source,key,string,U

def main():
 p=argparse.ArgumentParser();p.add_argument('--apk',required=True);p.add_argument('--index',required=True);p.add_argument('--out',required=True);a=p.parse_args();z=zipfile.ZipFile(a.apk);g=collections.defaultdict(list)
 for n in z.namelist():
  if n.startswith('assets/bin/Data/'):
   k=re.sub(r'\.split\d+$','',n[16:]);
   if re.fullmatch(r'level\d+|sharedassets\d+\.assets|globalgamemanagers(?:\.assets)?|[0-9a-f]{32}|Resources/unity.*',k):g[k].append(n)
 src={k:Source(k,b''.join(z.read(n) for n in sorted(v,key=lambda x:int(x.rsplit('.split',1)[-1]) if '.split' in x else 0))) for k,v in g.items() if k.startswith('sharedassets')};rows=[];idx=json.loads(pathlib.Path(a.index).read_text());names={x['key']:x['name'] for x in idx['assets'] if x['classId']==74}
 for k,v in src.items():
  for pid,o in v.obj.items():
   if o[1]!=91:continue
   b=v.raw(pid);nm,p=string(b,0);candidates=[]
   for off in range(p,len(b)-3,4):
    n=U(b,off)
    if not 0<n<=200 or off+4+12*n!=len(b)-16:continue
    refs=[v.ref(b,off+4+12*j) for j in range(n)]
    if all(r and r[0] in src and r[1] in src[r[0]].obj and src[r[0]].obj[r[1]][1]==74 for r in refs):candidates.append((off,refs))
   assert len(candidates)==1 and b[-16:]==bytes(12)+b'\x01\x00\x00\x00';off,refs=candidates[0];ck=key((k,pid));rows.append(dict(key=ck,name=nm,sha256=hashlib.sha256(b).hexdigest(),clipArrayOffset=off,clips=[dict(key=key(r),name=names[key(r)]) for r in refs],sceneAnimators=[x for x in idx['animators'] if x['controller']==ck]))
 assert len(rows)==5
 report=dict(controllers=len(rows),clipSlots=sum(len(x['clips']) for x in rows),uniqueClipKeys=len({c['key'] for x in rows for c in x['clips']}),sceneAnimatorLinks=sum(len(x['sceneAnimators']) for x in rows),rows=rows,limitation='Unique counted array candidate ending at verified common 16-byte tail. All entries resolve to class 74. State machine, parameters, transition conditions and Avatar retargeting not reconstructed.')
 pathlib.Path(a.out).write_text(json.dumps(report,ensure_ascii=False,indent=2));print({k:v for k,v in report.items() if k!='rows'})
if __name__=='__main__':main()
