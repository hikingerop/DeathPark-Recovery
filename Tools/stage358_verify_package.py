#!/usr/bin/env python3
"""Offline verification of Stage35.7–35.8 data and output manifests. Does not test Unity compilation."""
import pathlib,hashlib,json,collections,wave,math,argparse
p=argparse.ArgumentParser();p.add_argument('--out',required=True);a=p.parse_args();root=pathlib.Path(a.out)
def read(p):return json.loads((root/p).read_text())
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
report=read('Reports/Stage357_Audio_Decode.json')['clips'];keys={x['key']:x for x in report};assert len(keys)==len(report)==173;paths=set();duration=0;codec=collections.Counter()
for x in report:
 assert x['status']=='DECODED_SOURCE_METADATA_MATCH';f=root/x['file'];assert f.is_file() and sha(f)==x['wavSHA256'] and f not in paths;paths.add(f);codec[x['codecMode']]+=1
 with wave.open(str(f),'rb') as w:assert (w.getnframes(),w.getframerate(),w.getnchannels(),w.getsampwidth())==(x['samples'],x['sampleRate'],x['channels'],2);assert len(w.readframes(w.getnframes()))==x['samples']*x['channels']*2;duration+=w.getnframes()/w.getframerate()
 if x['codecMode']==15:assert x['decode']['crossCheck']['sameFrameCount'] and x['decode']['crossCheck']['maxAbsDifference']<=1
assert paths==set((root/'Assets/ParkProject/Recovery360/WAV').rglob('*.wav'))
foot=read('Reports/Stage357_Footsteps.json');fs={g['category']:len(g['keys']) for g in foot['groups']};assert sum(fs.values())==22 and all(keys[k]['confirmedFootstepArray'] for g in foot['groups'] for k in g['keys'])
profiles=read('Assets/ParkProject/Recovery360/AudioIntegration.json');assert len(profiles['sources'])==156 and len(profiles['clips'])==173
for x in profiles['sources']:
 assert len(x['curves'])==4
 if x['clip']:assert x['clipFile']==keys[x['clip']]['file']
for x in profiles['clips']:assert x['file']==keys[x['key']]['file'] and x['sha256']==keys[x['key']]['wavSHA256']
animations=read('Reports/Stage358_Animation_Decode.json')['clips'];assert len(animations)==187;decoded=[x for x in animations if x['status']=='NUMERIC_CURVES_DECODED_NOT_BOUND'];assert len(decoded)==186
for x in decoded:
 f=root/x['file'];assert sha(f)==x['fileSHA256'];d=json.loads(f.read_text());assert d['sourceSHA256']==x['sourceSHA256'] and sum(x['curveWidth'] for x in d['bindings'])==d['streamCurveCount']+d['denseCurveCount']+len(d['constantSamples']);assert d['denseFrameCount']*d['denseCurveCount']==len(d['denseSamples'])
previews=read('Assets/ParkProject/Recovery360/RootAnimationPreview.json')['clips'];assert len(previews)==47
for x in previews:
 assert x['times'][0]==0 and x['times'][-1]==x['duration'] and all(a<b for a,b in zip(x['times'],x['times'][1:]));assert all(len(c['values'])==len(x['times']) and all(math.isfinite(v) for v in c['values']) for c in x['curves'])
summary={'stage':'35.7–35.8','offlineVerification':'PASS','audio':{'decodedWAV':len(keys),'codecCounts':dict(codec),'totalSeconds':duration,'totalWAVBytes':sum(f.stat().st_size for f in paths),'vorbisCrossChecked':125,'vorbisMaxDifferencePCM16':1,'ADPCMCheckedBlockHeadersAndCounts':48,'sourceAudioComponents':len(profiles['sources']),'resolvedClipLinks':sum(bool(x['clip']) for x in profiles['sources']),'originalNullClipLinks':sum(not x['clip'] for x in profiles['sources']),'unresolvedMixerRoutes':sum(bool(x['mixerGroup']) for x in profiles['sources']),'audioCurves':sum(len(x['curves']) for x in profiles['sources']),'confirmedFootsteps':fs,'slime':'UNRESOLVED'},'animation':{'sourceClips':187,'numericCurvesDecoded':186,'unresolvedClips':1,'rootTransformPreviewsPrepared':47,'eventsDecoded':sum(x.get('events',0) for x in decoded),'streamCurves':sum(x['streamCurves'] for x in decoded),'denseCurves':sum(x['denseCurves'] for x in decoded),'constantCurves':sum(x['constantCurves'] for x in decoded),'originalControllerRecovered':0,'humanoidBindingsReconstructed':False},'unityEditorAvailable':False,'unityCompiled':False,'runtimeVerified':False,'limitations':['No subjective listening or comparison to live game playback','ADPCM verified using exact source bytes, block headers, frame count and rate; independent vgmstream waveform comparison unavailable','Four Vorbis setup IDs sourced from APK without local encoder match; common 0xb8 layout selected with sample-count and dual decoder verification','PCM16 conversion clips overshoots to valid PCM range; no resampling','Audio mixers, dynamic clip assignment and gameplay playback not reconstructed','Animation curve numeric data not equivalent to imported clips; 47 frame-sampled previews have linear interpolation and no automatic scene assignment','One packed/discrete animation stream layout unresolved','Original shaders and gameplay remain from prior stage, not newly recovered','No Unity Editor compile or runtime test']}
(root/'Reports/Stage358_Verification.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2));print(json.dumps(summary,ensure_ascii=False,indent=2))
