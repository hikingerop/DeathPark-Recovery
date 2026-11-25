#!/usr/bin/env python3
"""Bake transform-only root clips into editor-friendly samples using original streamed coefficients. No invented bindings."""
import pathlib,json,math,bisect,argparse,re,hashlib
p=argparse.ArgumentParser();p.add_argument('--out',required=True);a=p.parse_args();root=pathlib.Path(a.out);index=json.loads((root/'Reports/Stage358_Animation_Decode.json').read_text());rows=[];fail=[]
for row in index['clips']:
 if not row.get('transformOnly'):continue
 d=json.loads((root/row['file']).read_text())
 try:
  assert all(x['pathHash']==0 for x in d['bindings']) and not d['events'] and d['denseCurveCount']==0
  dur=d['duration'];rate=d['sampleRate'];assert dur>0;count=math.ceil(dur*rate);times=[i/rate for i in range(count) if i/rate<dur]+[dur];sc=d['streamCurveCount'];curves=[[] for i in range(sc)]
  for frame in d['streamFrames']:
   t=frame['time'];
   if not isinstance(t,(float,int)):assert not frame['keys'];continue
   for idx,a,b,c,v in frame['keys']:curves[idx].append((t,a,b,c,v))
  def val(i,t):
   if i>=sc:return d['constantSamples'][i-sc]
   keys=curves[i];k=bisect.bisect_right([x[0] for x in keys],t)-1;assert k>=0;start,a,b,c,v=keys[k];dt=t-start
   # Negative float max is the pre-first-key sentinel: value is held, not extrapolated.
   if start < -1e20:return v
   return ((a*dt+b)*dt+c)*dt+v
  properties=[];names={1:'m_LocalPosition',2:'m_LocalRotation',3:'m_LocalScale',4:'localEulerAnglesRaw'}
  for bind in d['bindings']:
   for j in range(bind['curveWidth']):
    i=bind['curveStart']+j;vals=[val(i,t+d['startTime']) for t in times];assert all(math.isfinite(v) and abs(v)<1e12 for v in vals);properties.append({'name':names[bind['attribute']]+'.'+'xyzw'[j],'values':vals})
  rows.append({'key':row['key'],'name':row['name'],'frameRate':rate,'duration':dur,'times':times,'curves':properties,'sourceSHA256':row['sourceSHA256']})
 except Exception as e:fail.append({'key':row['key'],'error':repr(e)})
manifest=root/'Assets/ParkProject/Recovery360/RootAnimationPreview.json';manifest.write_text(json.dumps({'clips':rows},ensure_ascii=False,separators=(',',':'),allow_nan=False));(root/'Reports/Stage358_Root_Preview_Report.json').write_text(json.dumps({'prepared':len(rows),'failed':fail,'limitation':'Frame-rate samples; linear interpolation is a reconstruction. No controller or scene assignment. Unity import untested.'},indent=2));print('preview',len(rows),'fail',fail)
