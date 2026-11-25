from packed309 import *
from scipy.spatial.transform import Rotation
from pathlib import Path
import io, math
P=Path('/mnt/data/ParkProject_Unity_Stage31_1');A=P/'Assets/ParkProject';E=P/'Evidence';o=objects('level3');t={};gidmap={}
for p,(c,b) in o.items():
 if c!=4:continue
 gid=struct.unpack_from('<iq',b)[1];q=struct.unpack_from('<4f',b,12);pos=struct.unpack_from('<3f',b,28);scale=struct.unpack_from('<3f',b,40);n=struct.unpack_from('<i',b,52)[0];assert len(b)==68+12*n;pa=struct.unpack_from('<iq',b,56+12*n);assert pa[0]==0;t[p]=(gid,q,pos,scale,pa[1]);gidmap[gid]=p
@lru_cache(None)
def world(p):
 gid,q,pos,scale,pa=t[p];m=np.eye(4);m[:3,:3]=Rotation.from_quat(q).as_matrix()*scale;m[:3,3]=pos;parent,rot=world(pa) if pa else (np.eye(4),Rotation.identity());return parent@m,rot*Rotation.from_quat(q)
@lru_cache(None)
def active(p):
 gid,q,pos,scale,pa=t[p];c,b=o[gid];assert c==1 and b[-1] in (0,1);return bool(b[-1]) and (active(pa) if pa else True)
ls=json.loads((E/'stage308_light_components.json').read_text());stats=collections.Counter()
for l in ls:
 p=gidmap[l['gameObject']];m,r=world(p);l['position']=m[:3,3].tolist();l['rotation']=r.as_quat().tolist();l['activeHierarchy']=active(p);l['transformId']=p;l['eligible']=bool(l['enabled'] and l['activeHierarchy'] and l['type'] in (0,1,2) and l['bakeTypeCandidate']==4);assert np.isfinite(l['position']+l['rotation']).all();stats['eligible']+=l['eligible'];stats['activeHierarchy']+=l['activeHierarchy'];stats['type_'+str(l['type'])]+=1
(A/'Metadata/stage310_lights.json').write_text(json.dumps({'lights':ls},indent=2));print(stats)
# User-provided previous recovery report, no new extracted animation curves.
with zipfile.ZipFile('/mnt/data/DeathPark_Stage30_2_Full_Project(1).zip') as z:
 b=z.read('DeathPark_Stage30_2/stage23_exact_wheel_report.json');rep=json.loads(b)
flip=lambda p:[p[0],p[1],-p[2]]
conf={'pivot':flip(rep['pivotGLB']),'boatPivot':flip(rep['boat_hingeGLB']),'anchors':[{'node':'Stage23_Ferris_'+k,'position':flip(v['anchorGLB'])} for k,v in sorted(rep['cabin_anchors'].items())], 'rpm':.75,'boatDegrees':8.,'boatPeriod':6.}
(A/'Metadata/stage311_attractions.json').write_text(json.dumps(conf,indent=2));desc=json.loads((A/'Metadata/glb_unity_import_descriptor.json').read_text());nodes={x['name']:x for x in desc['nodes']};names=['Stage23_Ferris_Rotor','Stage23_BoatSwing']+[x['node'] for x in conf['anchors']];assert all(n in nodes for n in names);print([(n,nodes[n].get('matrix')) for n in names][:2]);
# Compare per-component spot position with previous merged catalog, where available. Catalog is approximate; report discrepancy not silently correct.
cat=json.loads((A/'Metadata/source_spot_lights.json').read_text());by={l['pathId']:l for l in ls};dist=[]
for c in cat['lights']:
 for i in c['source_ids']:
  l=by[int(i)];dist.append(float(np.linalg.norm(np.array(c['position'])-l['position'])))
print('catalog pos max/median',max(dist),np.median(dist))
(E/'stage310_light_validation.json').write_text(json.dumps(dict(counts=dict(stats),catalogComparison={'pairs':len(dist),'medianDistance':float(np.median(dist)),'maxDistance':max(dist)},source='level3 Transform hierarchy and previously parsed Light fields; stripped offsets are candidates',eligiblePolicy='active in saved hierarchy, enabled, candidate bake=4, spot/point/directional only; opt-in, no forced shadows'),indent=2))
(E/'stage311_attraction_provenance.json').write_text(json.dumps(dict(sourceReportSHA256=hashlib.sha256(b).hexdigest(),nodes=names,config=conf,source='user-provided Stage23 report; transform conversion Z flip, no original curves; visual only, collision static'),indent=2))
