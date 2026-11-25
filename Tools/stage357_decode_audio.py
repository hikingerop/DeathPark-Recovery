#!/usr/bin/env python3
"""Optional external FSB5 decoder. No synthetic replacement sounds. Requires locally installed vgmstream-cli."""
import argparse, pathlib, json, hashlib, subprocess, shutil, wave, re
p=argparse.ArgumentParser();p.add_argument('--project',required=True);p.add_argument('--decoder',default='vgmstream-cli');p.add_argument('--out',required=True);a=p.parse_args();root=pathlib.Path(a.project);out=pathlib.Path(a.out);out.mkdir(parents=True,exist_ok=True)
exe=shutil.which(a.decoder);results=[]
if not exe: raise SystemExit('vgmstream-cli unavailable; no WAV generated')
manifest=json.loads((root/'Reports/Stage352_Audio_Manifest.json').read_text())['clips']
for x in manifest:
 f=root/'SourceOriginal/AudioFSB5'/x['bankFile'];sha=hashlib.sha256(f.read_bytes()).hexdigest();assert sha==x['sha256'];n=re.sub(r'[^A-Za-z0-9_-]','_',x['key']);target=out/(n+'.wav');tmp=out/(n+'.pending.wav')
 try:
  if tmp.exists():tmp.unlink()
  proc=subprocess.run([exe,'-i','-o',str(tmp),str(f)],capture_output=True,timeout=120);assert proc.returncode==0 and tmp.is_file(),'decoder failed: '+proc.stderr.decode(errors='replace')[:400]
  with wave.open(str(tmp),'rb') as w:
   assert w.getnchannels()==x['channels'] and w.getframerate()==x['sampleRate'] and w.getnframes()==x['samples'],'source metadata mismatch';assert w.getsampwidth() in (2,3,4) and w.getcomptype()=='NONE'
   frames=w.readframes(w.getnframes());assert len(frames)==w.getnframes()*w.getnchannels()*w.getsampwidth()
  tmp.replace(target);results.append({'key':x['key'],'name':x['name'],'sourceSHA256':sha,'wavSHA256':hashlib.sha256(target.read_bytes()).hexdigest(),'file':target.name,'status':'DECODED_METADATA_MATCH'})
 except Exception as e:
  tmp.unlink(missing_ok=True);results.append({'key':x['key'],'status':'UNRESOLVED','error':str(e) or 'validation failed'})
(out/'AudioDecodeReport.json').write_text(json.dumps(results,ensure_ascii=False,indent=2));print(sum(x['status']=='DECODED_METADATA_MATCH' for x in results),'/',len(results))
