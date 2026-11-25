import sys,struct,json,collections,hashlib
from pathlib import Path
from mesh306 import objects,ext
P=Path(sys.argv[1]);A=P/'Assets/ParkProject';E=P/'Evidence';O=objects('level3');ex=ext('level3');graph=json.loads((A/'Metadata/stage314_hierarchy.json').read_text())['nodes'];bygo={x['gameObject']:x for x in graph};anim=[];part=collections.defaultdict(dict)
for pid,(c,b) in O.items():
 if c not in (95,198,199):continue
 f,gid=struct.unpack_from('<iq',b);assert f==0 and gid in bygo and c in bygo[gid]['componentTypes'];tid=bygo[gid]['id']
 if c==95:
  assert len(b)==56 and b[12] in (0,1);row=dict(id=pid,gameObject=gid,transformId=tid,sourceEnabled=bool(b[12]))
  for key,off,cls in [('avatar',16,90),('controller',28,91)]:
   f,q=struct.unpack_from('<iq',b,off);assert q==0 or objects(ex[f])[q][0]==cls;row[key+'Key']=f'{f}_{q}' if q else '';row[key+'File']=ex[f] if q else '';row[key+'Id']=q
  anim.append(row)
 else:
  assert c not in part[gid];part[gid][c]=dict(id=pid,bytes=len(b),sha256=hashlib.sha256(b).hexdigest())
assert len(anim)==120 and len(part)==94 and all(set(v)=={198,199} for v in part.values())
pairs=[dict(gameObject=gid,transformId=bygo[gid]['id'],particle=v[198],renderer=v[199]) for gid,v in sorted(part.items())];(A/'Metadata/stage331_animation_slots.json').write_text(json.dumps(dict(animators=anim),indent=2));(E/'stage332_particle_pairs.json').write_text(json.dumps(dict(pairs=pairs,method='Exact GameObject references in serialized components; no particle modules or curves decoded.'),indent=2));print('Animator slots',len(anim),'avatar refs',sum(bool(x['avatarKey']) for x in anim),'controller refs',sum(bool(x['controllerKey']) for x in anim),'paired particles',len(pairs))
