#!/usr/bin/env python3
"""Extract fixed-size component fields with explicit class and size checks. No original gameplay code."""
import argparse,collections,csv,hashlib,json,pathlib,re,struct,zipfile
from stage351_recover import Source,key,U,P

def main():
 p=argparse.ArgumentParser();p.add_argument('--apk',required=True);p.add_argument('--scripts',required=True);p.add_argument('--out',required=True);a=p.parse_args();z=zipfile.ZipFile(a.apk);src={}
 for i in range(12):
  n='assets/bin/Data/level'+str(i);parts=[x for x in z.namelist() if x==n or re.fullmatch(re.escape(n)+r'\.split\d+',x)];assert parts;src[i]=Source('level'+str(i),b''.join(z.read(x) for x in sorted(parts,key=lambda x:int(x.rsplit('.split',1)[-1]) if '.split' in x else 0)))
 scripts=list(csv.DictReader(open(a.scripts,encoding='utf-8-sig')));lookup={(int(x['scene']),x['component']):x for x in scripts};rows=[]
 for x in scripts:
  cl=x['class'];i=int(x['scene']);s=src[i]
  if cl not in ('PlayerLevelStart','EnemyLevelStart','Door','TriggerDoor','ChangeLevelDoor'):continue
  b=s.raw(int(x['component']));assert P(b,0)==(0,int(x['gameobject'])) and key(s.ref(b,16))==x['script'] and U(b,28)==0
  row=dict(scene=i,gameObject=x['gameobject'],name=x['name'],component=x['component'],scriptClass=cl,enabled=bool(b[12]),sha256=hashlib.sha256(b).hexdigest())
  if cl=='PlayerLevelStart':assert len(b)==40 and U(b,36)<=1;row.update(startPointCode=U(b,32),isSitting=bool(U(b,36)))
  elif cl=='EnemyLevelStart':assert len(b)==36;row.update(startPointCode=U(b,32))
  elif cl=='Door':assert len(b)==40 and U(b,32)<=1;row.update(locked=bool(U(b,32)),materialCode=U(b,36))
  elif cl=='ChangeLevelDoor':assert len(b)==44 and U(b,40)<=1;row.update(nextLevelCode=U(b,32),playerStartPointCode=U(b,36),locked=bool(U(b,40)))
  else:
   assert len(b)==44;ref=s.ref(b,32);target=None
   if ref and ref[0]==s.name:target=lookup.get((i,str(ref[1])))
   row.update(doorReference=key(ref),targetGameObject=target['gameobject'] if target else '',targetScriptClass=target['class'] if target else '',status='NULL' if not ref else 'RESOLVED_DOOR' if target and target['class']=='Door' else 'UNRESOLVED')
  rows.append(row)
 r=dict(counts=dict(collections.Counter(x['scriptClass'] for x in rows)),triggerStatuses=dict(collections.Counter(x['status'] for x in rows if x['scriptClass']=='TriggerDoor')),components=rows,limitations=['Field interpretation inferred from exact declaration order, fixed payload lengths and boolean/ref validation. Enum numeric values are preserved; enum semantics and runtime effects not proven. No automatic storyline reconstruction.'])
 out=pathlib.Path(a.out);out.write_text(json.dumps(r,ensure_ascii=False,indent=2));print({k:v for k,v in r.items() if k!='components'})
if __name__=='__main__':main()
