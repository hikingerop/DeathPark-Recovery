#!/usr/bin/env python3
"""Recover Transform portions of decoded clips; resolve CRC32 paths only when the text is unique in the scene corpus. No automatic target assignment."""
import argparse,bisect,collections,json,math,pathlib,zlib,struct

def main():
 p=argparse.ArgumentParser();p.add_argument('--source',required=True);p.add_argument('--blueprints',required=True);p.add_argument('--out',required=True);a=p.parse_args();root=pathlib.Path(a.source);out=pathlib.Path(a.out)
 index=json.loads((root/'Reports/Stage358_Animation_Decode.json').read_text())['clips'];docs=[(r,json.loads((root/r['file']).read_text())) for r in index if r.get('file')]; hashes={b['pathHash'] for _,d in docs for b in d['bindings'] if b['classId']==4 and b['pathHash']}; paths=collections.defaultdict(list)
 for f in sorted(pathlib.Path(a.blueprints).glob('Scene_*.json')):
  d=json.loads(f.read_text());nodes={n['pathId']:n for n in d['nodes']}
  for n in d['nodes']:
   name=n['name'];par=n['parentPathId'];seen=set()
   while par in nodes and par not in seen:
    seen.add(par);h=zlib.crc32(name.encode('utf-8'))
    if h in hashes:paths[h].append({'scene':d['sceneIndex'],'root':par,'target':n['pathId'],'path':name})
    name=nodes[par]['name']+'/'+name;par=nodes[par]['parentPathId']
 rows=[];fail=[];names={1:'m_LocalPosition',2:'m_LocalRotation',3:'m_LocalScale',4:'localEulerAnglesRaw'}
 for r,d in docs:
  targets=[b for b in d['bindings'] if b['classId']==4 and b['attribute'] in names and not b['isPPtr'] and not b['isInt']]
  if not targets:continue
  try:
   dur=d['duration'];rate=d['sampleRate'];sc=d['streamCurveCount'];assert d['denseCurveCount']==0 and 0<rate<=240 and 0<dur<=1200
   f32=lambda v:struct.unpack('<f',struct.pack('<f',v))[0];times=[i/rate for i in range(math.ceil(dur*rate)) if f32(i/rate)<f32(dur)]+[dur];assert all(f32(x)<f32(y) for x,y in zip(times,times[1:]));curves=[[] for _ in range(sc)]
   for fr in d['streamFrames']:
    if not isinstance(fr['time'],(float,int)):assert not fr['keys'];continue
    for idx,a,b,c,v in fr['keys']:curves[idx].append((fr['time'],a,b,c,v))
   def sample(i,t):
    if i>=sc:return d['constantSamples'][i-sc]
    ks=curves[i];j=bisect.bisect_right([x[0] for x in ks],t)-1;assert j>=0
    st,a,b,c,v=ks[j];dt=t-st
    return v if st < -1e20 else ((a*dt+b)*dt+c)*dt+v
   properties=[];roots=[]
   for bind in targets:
    h=bind['pathHash'];matches={x['path'] for x in paths[h]}
    if h:assert len(matches)==1,('ambiguous path',h,len(matches));path=next(iter(matches));roots.append({(x['scene'],x['root']) for x in paths[h]})
    else:path=''
    for j in range(bind['curveWidth']):
     vals=[sample(bind['curveStart']+j,t+d['startTime']) for t in times];assert all(math.isfinite(v) and abs(v)<1e12 for v in vals)
     properties.append({'path':path,'name':names[bind['attribute']]+'.'+'xyzw'[j],'values':vals})
   candidates=sorted(set.intersection(*roots)) if roots else []
   rows.append(dict(key=r['key'],name=r['name'],frameRate=rate,duration=dur,times=times,curves=properties,sourceSHA256=r['sourceSHA256'],partial=len(targets)!=len(d['bindings']) or bool(d['events']),omittedBindings=len(d['bindings'])-len(targets),omittedEvents=len(d['events']),candidateRoots=[dict(scene=s,gameObject=g) for s,g in candidates]))
  except Exception as e:fail.append({'key':r['key'],'error':repr(e)})
 manifest=out/'Assets/ParkProject/Recovery370/TransformClips.json';manifest.parent.mkdir(parents=True,exist_ok=True);manifest.write_text(json.dumps({'clips':rows},ensure_ascii=False,separators=(',',':'),allow_nan=False))
 report={'prepared':len(rows),'fullyTransformOnly':sum(not r['partial'] for r in rows),'partialClips':sum(r['partial'] for r in rows),'curves':sum(len(r['curves']) for r in rows),'resolvedPathHashes':sum(len({x['path'] for x in paths[h]})==1 for h in hashes),'totalPathHashes':len(hashes),'pathMatches':{str(h):v for h,v in paths.items()},'nonRootClipCandidates':[{k:r[k] for k in ('key','name','candidateRoots')} for r in rows if any(c['path'] for c in r['curves'])],'failures':fail,'limitations':['Sampled transforms, linear interpolation; non-transform curves and events omitted. No target assignment or humanoid retargeting. CRC32 text matches are corpus candidates, not proven clip ownership. Unity untested.']};(out/'Reports/Stage3510_TransformClips.json').write_text(json.dumps(report,ensure_ascii=False,indent=2));print({k:v for k,v in report.items() if k not in ('pathMatches','nonRootClipCandidates')})
if __name__=='__main__':main()
