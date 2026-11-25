#!/usr/bin/env python3
"""Link decoded clips to original AudioSource and confirmed footstep arrays. No synthetic assets."""
import argparse, pathlib, json, hashlib, struct, zipfile, re, csv, collections, math, shutil
from stage351_recover import Source,key,U,I,F

def sha(x):return hashlib.sha256(x).hexdigest()
def read(p):return json.loads(p.read_text())
def write(p,x):p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(x,ensure_ascii=False,indent=2,allow_nan=False))
def main():
 p=argparse.ArgumentParser();p.add_argument('--apk',required=True);p.add_argument('--base',required=True);p.add_argument('--graphics',required=True);p.add_argument('--out',required=True);a=p.parse_args();base=pathlib.Path(a.base);graphics=pathlib.Path(a.graphics);out=pathlib.Path(a.out);dest=out/'Assets/ParkProject/Recovery360';z=zipfile.ZipFile(a.apk);src={}
 def scene(i):
  if i not in src:
   k='level'+str(i);n=[n for n in z.namelist() if n=='assets/bin/Data/'+k or n.startswith('assets/bin/Data/'+k+'.split')];src[i]=Source(k,b''.join(z.read(x) for x in sorted(n,key=lambda x:int(x.split('.split')[-1]) if '.split' in x else 0)))
  return src[i]
 r=read(out/'Reports/Stage357_Audio_Decode.json');clips={x['key']:x for x in r['clips']};scripts=list(csv.DictReader(open(base/'Reports/Stage351_MonoBehaviour_Scripts.csv',encoding='utf-8-sig')))
 row=next(x for x in scripts if x['class']=='ClownFootsteps');s=scene(int(row['scene']));b=s.raw(int(row['component']));groups=[];pos=32
 for cat,num in [('Concrete',5),('Dirt',5),('Metal',5),('Wood',4),('Trash',3)]:
  assert U(b,pos)==num;off=pos;pos+=4;keys=[]
  for _ in range(num):
   k=key(s.ref(b,pos));assert k in clips and clips[k]['category']==cat;keys.append(k);pos+=12
  groups.append({'category':cat,'arrayOffset':off,'keys':keys,'names':[clips[k]['name'] for k in keys]})
 assert pos==316 and len(b)==332;fskeys={k:g['category'] for g in groups for k in g['keys']};assert len(fskeys)==22
 # Classify actual footstep arrays only, not door sounds whose name includes wood or metal.
 for k,x in clips.items():
  n=x['name'];old=out/x['file'];cat=fskeys.get(k)
  if not cat:
   if re.search(r'двер|door|замок|ворот',n,re.I):cat='Doors'
   elif re.search(r'инвентарь|меню кнопки|click|доступ|подсказка|подбор предмета|target_|new target',n,re.I):cat='UI'
   elif re.search(r'clown|клоун',n,re.I):cat='Clown'
   elif n in ('main theme','Menu напряженное длинное','Menu паузы'):cat='Music'
   elif re.search(r'цикады|дождь|звуки утро|вентилятор работает',n,re.I):cat='Ambient'
   else:cat='Unclassified'
  if cat!=x['category']:
   new=dest/'WAV'/cat/old.name;new.parent.mkdir(parents=True,exist_ok=True);assert not new.exists();old.rename(new);x['file']=str(new.relative_to(out));x['category']=cat
  x['confirmedFootstepArray']=k in fskeys
 write(out/'Reports/Stage357_Audio_Decode.json',r)
 write(out/'Reports/Stage357_Footsteps.json',{'scene':int(row['scene']),'gameObject':row['gameobject'],'component':row['component'],'script':row['script'],'sourceObjectSHA256':sha(b),'groups':groups,'slime':'No matching AudioClip name or sixth array in this component; unresolved elsewhere','evidence':'Five adjacent length-prefixed PPtr arrays; validated clip keys and original names. Surface labels derived from clip names.'})
 prof=read(graphics/'Assets/ParkProject/Recovery356/AudioSourceProfiles.json')['sources'];outprof=[]
 for x in prof:
  s=scene(x['scene']);b=s.raw(int(x['component']));assert sha(b)==x['sourceHash'];assert len(b)>=96 and b[64] in (0,1);y=dict(x);y.update({'mute':bool(b[65]),'spatialize':bool(b[66]),'spatializePostEffects':bool(b[67]),'panStereo':F(b,84,1)[0],'rolloffMode':I(b,88),'bypassEffects':bool(b[92]),'bypassListenerEffects':bool(b[93]),'bypassReverbZones':bool(b[94])});assert all(v in (0,1) for v in b[64:68]+b[92:96]);assert -1<=y['panStereo']<=1 and y['rolloffMode'] in (0,1,2)
  p=96;curves=[]
  for name in ['rolloff','spatialBlend','spread','reverbZoneMix']:
   cnt=U(b,p);p+=4;assert 1<=cnt<100 and p+cnt*28+12<=len(b);ks=[]
   for i in range(cnt):
    t,v,ins,outs,wm,iw,ow=struct.unpack_from('<ffffiff',b,p);p+=28;assert all(math.isfinite(f) for f in (t,v,ins,outs,iw,ow)) and 0<=wm<=3;assert not ks or ks[-1]['time']<=t
    ks.append({'time':t,'value':v,'inTangent':ins,'outTangent':outs,'weightedMode':wm,'inWeight':iw,'outWeight':ow})
   pre,post,rot=struct.unpack_from('<iii',b,p);p+=12;assert pre in (0,1,2,3,4,5,8) and post in (0,1,2,3,4,5,8) and rot in (0,1,2,3,4,5)
   curves.append({'name':name,'keys':ks,'preInfinity':pre,'postInfinity':post,'rotationOrder':rot})
  assert p==len(b);y['curves']=curves;y['clipFile']=clips[x['clip']]['file'] if x['clip'] else '';outprof.append(y)
 write(dest/'AudioIntegration.json',{'sources':outprof,'clips':[{'key':x['key'],'name':x['name'],'file':x['file'],'channels':x['channels'],'sampleRate':x['sampleRate'],'samples':x['samples'],'sha256':x['wavSHA256']} for x in clips.values()]})
 print('linked sources',len(outprof),'clip-linked',sum(bool(x['clip']) for x in outprof),'curves',sum(len(x['curves']) for x in outprof),'footsteps',len(fskeys),'categories',collections.Counter(x['category'] for x in clips.values()))
if __name__=='__main__':main()
