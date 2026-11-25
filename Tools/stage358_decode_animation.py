#!/usr/bin/env python3
"""Decode numeric animation data from Unity 6000 player clips with stripped editor curves.
Strictly validate layout, stream boundaries and binding width; no fabricated rig curves.
"""
import argparse,collections,hashlib,json,math,pathlib,re,struct,zipfile,zlib
from stage351_recover import Source,U,I,F,string,key

def write(p,x):p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(x,ensure_ascii=False,indent=None,separators=(',',':'),allow_nan=False))
def digest(b):return hashlib.sha256(b).hexdigest()
def fnum(x):return x if math.isfinite(x) else ('+Infinity' if x>0 else '-Infinity' if x<0 else 'NaN')
def decode(s,b):
 name,p=string(b,0);flags=list(b[p:p+4]);assert all(v in (0,1) for v in flags);assert not any(U(b,p+4*i) for i in range(1,8));rate=F(b,p+32,1)[0];assert 1<=rate<=240;muscleSize=U(b,p+64);p+=68
 # HumanPose: root xform, look-at values, goals, hands, DoF and TDoF arrays.
 p+=40+12+16;n=U(b,p);assert n<20;p+=4+64*n
 for _ in range(2):p+=40;n=U(b,p);assert n<100;p+=4+4*n+16
 n=U(b,p);assert n<200;p+=4+4*n;n=U(b,p);assert n<100;p+=4+12*n
 p+=160+12;streamOff=p;words=U(b,p);p+=4;assert words<len(b)//4;end=p+4*words;assert end+4<=len(b);sc=U(b,end);assert sc<5000,'Unsupported packed/discrete stream count';frames=[];last=-math.inf;keysSeen=set()
 while p<end:
  t,n=struct.unpack_from('<fI',b,p);p+=8;assert not math.isnan(t) and t>=last and n<=sc and p+n*20<=end;last=t;keys=[];seen=set()
  for _ in range(n):
   idx,*co=struct.unpack_from('<I4f',b,p);p+=20;assert idx<sc and idx not in seen and all(math.isfinite(f) for f in co);seen.add(idx);keysSeen.add(idx);keys.append([idx,*co])
  frames.append({'time':fnum(t),'keys':keys})
 assert p==end and len(keysSeen)==sc;p+=4
 df,dc,dr,bt,num=struct.unpack_from('<iIffI',b,p);p+=20;assert num==df*dc and num*4<=len(b)-p and 0<=dr<=300 and math.isfinite(bt);dense=F(b,p,num);p+=num*4;assert all(math.isfinite(x) for x in dense)
 cc=U(b,p);p+=4;assert cc<5000 and p+4*cc<len(b);const=F(b,p,cc);p+=4*cc;assert all(math.isfinite(x) for x in const)
 st,et,*settings=F(b,p,6);assert 0<=st<=et<=10000 and all(math.isfinite(x) for x in settings);p+=24
 ni=U(b,p);assert ni<1000;p+=4;index=list(struct.unpack_from('<'+'i'*ni,b,p));p+=4*ni
 nd=U(b,p);assert nd<10000;p+=4;deltas=F(b,p,2*nd);p+=8*nd;nr=U(b,p);assert nr<10000;p+=4;refPose=F(b,p,nr);p+=4*nr;assert all(math.isfinite(x) for x in deltas+refPose)
 clipFlags=list(b[p:p+12]);assert all(v in (0,1) for v in clipFlags);p+=12
 nb=U(b,p);assert nb<5000;p+=4;bindings=[];width=0
 for _ in range(nb):
  path,attr,fid,pid,cl,ct,pp,ic,pad=struct.unpack_from('<IIiqi4B',b,p);script=key(s.ref(b,p+8));p+=28;assert pp in (0,1) and ic in (0,1) and pad==0 and cl>0
  w=({1:3,2:4,3:3,4:3}.get(attr,1) if cl==4 else 1);bindings.append({'pathHash':path,'attribute':attr,'classId':cl,'customType':ct,'isPPtr':bool(pp),'isInt':bool(ic),'script':script,'curveStart':width,'curveWidth':w});width+=w
 assert width==sc+dc+cc,(width,sc,dc,cc)
 nm=U(b,p);assert nm<5000;p+=4;mapping=[]
 for _ in range(nm):mapping.append(key(s.ref(b,p)));p+=12
 # Unity 6000 adds two flag bytes aligned to a word before the event array.
 tailFlags=list(b[p:p+4]);assert all(v in (0,1) for v in tailFlags);p+=4;ne=U(b,p);assert ne<5000;p+=4;events=[]
 for _ in range(ne):
  t=F(b,p,1)[0];p+=4;fn,p=string(b,p);param,p=string(b,p);ref=key(s.ref(b,p));p+=12;fp,ip,options=struct.unpack_from('<fii',b,p);p+=12;assert math.isfinite(t) and math.isfinite(fp);events.append({'time':t,'function':fn,'stringParameter':param,'objectParameter':ref,'floatParameter':fp,'intParameter':ip,'messageOptions':options})
 assert p==len(b),(p,len(b));return {'name':name,'sampleRate':rate,'startTime':st,'stopTime':et,'duration':et-st,'streamOffset':streamOff,'streamWordCount':words,'streamCurveCount':sc,'streamFrames':frames,'denseFrameCount':df,'denseCurveCount':dc,'denseSampleRate':dr,'denseBeginTime':bt,'denseSamples':dense,'constantSamples':const,'bindings':bindings,'pptrMapping':mapping,'events':events,'clipFlags':clipFlags,'tailFlags':tailFlags,'muscleIndex':index,'referencePose':refPose,'valueDeltas':deltas,'settings':settings,'sourceSHA256':digest(b)}

def main():
 ap=argparse.ArgumentParser();ap.add_argument('--apk',required=True);ap.add_argument('--base',required=True);ap.add_argument('--out',required=True);a=ap.parse_args();base=pathlib.Path(a.base);out=pathlib.Path(a.out);z=zipfile.ZipFile(a.apk);groups=collections.defaultdict(list)
 for n in z.namelist():
  if n.startswith('assets/bin/Data/'):
   k=re.sub(r'\.split\d+$','',n[16:]);
   if re.fullmatch(r'level\d+|sharedassets\d+\.assets|globalgamemanagers(?:\.assets)?|[0-9a-f]{32}|Resources/unity.*',k):groups[k].append(n)
 src={n:Source(n,b''.join(z.read(p) for p in sorted(parts,key=lambda x:int(x.rsplit('.split',1)[-1]) if '.split' in x else 0))) for n,parts in groups.items()}
 prior=json.loads((base/'Reports/Stage355_Animation_Source_Index.json').read_text());expected={x['key']:x for x in prior['assets'] if x['classId']==74};rows=[]
 for s in src.values():
  for pid,o in s.obj.items():
   if o[1]!=74:continue
   b=s.raw(pid);k=key((s.name,pid));assert k in expected and digest(b)==expected[k]['sha256'];row={'key':k,'name':expected[k]['name'],'sourceSHA256':digest(b),'status':'UNRESOLVED'}
   try:
    x=decode(s,b);path=out/'SourceOriginal/DecodedAnimation'/('clip_'+re.sub(r'[^a-zA-Z0-9_-]','_',s.name)+'_'+str(pid)+'.json');write(path,x);row.update({'status':'NUMERIC_CURVES_DECODED_NOT_BOUND','file':str(path.relative_to(out)),'fileSHA256':digest(path.read_bytes()),'streamCurves':x['streamCurveCount'],'denseCurves':x['denseCurveCount'],'constantCurves':len(x['constantSamples']),'bindings':len(x['bindings']),'events':len(x['events']),'duration':x['duration'],'sampleRate':x['sampleRate'],'transformOnly':all(q['classId']==4 and q['attribute'] in (1,2,3,4) and not q['isPPtr'] and not q['isInt'] for q in x['bindings'])})
   except Exception as e:row['error']=repr(e)
   rows.append(row)
 assert len(rows)==len(expected);write(out/'Reports/Stage358_Animation_Decode.json',{'clips':rows});print(collections.Counter(x['status'] for x in rows));print(collections.Counter(x.get('error') for x in rows if x['status']=='UNRESOLVED'));print('transform only',sum(x.get('transformOnly',False) for x in rows),'events',sum(x.get('events',0) for x in rows))
if __name__=='__main__':main()
