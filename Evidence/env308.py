from mesh306 import *
from pathlib import Path
import math
P=Path('/mnt/data/ParkProject_Unity_Stage30_8');A=P/'Assets/ParkProject';E=P/'Evidence';o=objects('level3');b=o[8992][1];assert len(b)==333
u=lambda p:struct.unpack_from('<i',b,p)[0];f=lambda p,n=1:struct.unpack_from('<'+'f'*n,b,p)
config=dict(fog=bool(u(0)),fogColor=f(4,4),fogMode=u(20),fogDensity=f(24)[0],fogStart=f(28)[0],fogEnd=f(32)[0],sky=f(36,4),equator=f(52,4),ground=f(68,4),ambientIntensity=f(84)[0],ambientMode=u(88),subtractiveShadowColor=f(92,4),haloStrength=f(120)[0],flareStrength=f(124)[0],flareFadeSpeed=f(128)[0],reflectionMode=u(156),reflectionResolution=u(160),reflectionBounces=u(164),reflectionIntensity=f(168)[0],customReflection=list(struct.unpack_from('<iq',b,172)),sh=f(184,27))
assert config['ambientMode']==3 and config['reflectionMode']==1 and config['customReflection']==[0,0] and all(math.isfinite(x) for x in config['sh']);(A/'Metadata/stage308_environment.json').write_text(json.dumps(config,indent=2))
# Cross-check across all 12 serialized RenderSettings; offsets inferred from structure, not embedded typetree.
comparison=[]
for i in range(12):
 for p,(c,v) in objects('level'+str(i)).items():
  if c==104:
   assert len(v)==333;comparison.append(dict(scene='level'+str(i),pathId=p,ambientIntensity=struct.unpack_from('<f',v,84)[0],ambientMode=struct.unpack_from('<i',v,88)[0],reflection=struct.unpack_from('<iiif',v,156)))
report=dict(pathId=8992,objectSha256=hashlib.sha256(b).hexdigest(),offsets=dict(fog=0,ambientIntensity=84,ambientMode=88,subtractiveShadowColor=92,reflectionMode=156,reflectionResolution=160,reflectionBounces=164,reflectionIntensity=168,customReflection=172,sh=184),crossScene=comparison,settings=config,reflectionProbeComponents=sum(c==215 for c,b in o.values()),note='Stripped binary; inferred offsets from matching 12 scene layouts. SH 27 floats are candidates, not confirmed coefficient order. Original runtime may override saved settings.')
(E/'stage308_render_settings.json').write_text(json.dumps(report,indent=2))
# Light component inventory, no invented positions/merging. Keep original per-component settings in evidence.
ls=[]
for pid,(c,v) in o.items():
 if c!=108:continue
 assert len(v)==272
 a=lambda p:struct.unpack_from('<i',v,p)[0];g=lambda p:struct.unpack_from('<f',v,p)[0]
 ls.append(dict(pathId=pid,gameObject=struct.unpack_from('<iq',v)[1],enabled=bool(a(12)),type=a(16),color=struct.unpack_from('<4f',v,20),intensity=g(36),range=g(40),spotAngle=g(44),innerSpotAngle=g(48),shadowType=a(56),shadowStrength=g(68),shadowBias=g(72),shadowNormalBias=g(76),shadowNearPlane=g(80),bakeTypeCandidate=a(176),sha256=hashlib.sha256(v).hexdigest()))
(E/'stage308_light_components.json').write_text(json.dumps(ls,indent=2))
# Only assign source shadow/angle settings if catalog entry has exactly one unmerged source light and original was realtime spot.
catalog=json.loads((A/'Metadata/source_spot_lights.json').read_text());by={x['pathId']:x for x in ls};links=[]
for x in catalog['lights']:
 ids=x['source_ids'];
 if len(ids)!=1:continue
 q=by[int(ids[0])]
 if q['type']!=0 or not q['enabled'] or q['bakeTypeCandidate']!=4:continue
 links.append(dict(lightId=x['light_id'],innerSpotAngle=q['innerSpotAngle'],shadowType=q['shadowType'],shadowStrength=q['shadowStrength'],shadowBias=q['shadowBias'],shadowNormalBias=q['shadowNormalBias'],shadowNearPlane=q['shadowNearPlane']))
config['lights']=links;(A/'Metadata/stage308_environment.json').write_text(json.dumps(config,indent=2));print('settings',config['ambientIntensity'],config['ambientMode'],config['reflectionIntensity'],'light links',len(links),'source lights',len(ls),'shadows',collections.Counter(x['shadowType'] for x in ls),'scene probes',report['reflectionProbeComponents'])
