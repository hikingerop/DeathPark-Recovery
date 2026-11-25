#!/usr/bin/env python3
"""Stage35: read Unity v22 serialized scene metadata directly from an owned APK.
No game objects or code are fabricated. Only indexes/hashes; no Unity project runtime build.
"""
import argparse, collections, csv, hashlib, io, json, pathlib, re, struct, zipfile

CLASSES={1:'GameObject',4:'Transform',20:'Camera',23:'MeshRenderer',33:'MeshFilter',41:'OcclusionPortal',43:'Mesh',54:'Rigidbody',64:'MeshCollider',65:'BoxCollider',81:'AudioListener',82:'AudioSource',95:'Animator',104:'RenderSettings',108:'Light',111:'Animation',114:'MonoBehaviour',135:'SphereCollider',136:'CapsuleCollider',137:'SkinnedMeshRenderer',157:'LightmapSettings',195:'NavMeshSettings',196:'NavMeshAgent',198:'ParticleSystem',199:'ParticleSystemRenderer',205:'LODGroup',208:'NavMeshObstacle',212:'SpriteRenderer',220:'LightProbeGroup',221:'AnimatorController',222:'CanvasRenderer',223:'Canvas',224:'RectTransform',320:'PlayableDirector'}
SCENES=['Start','Menu','Bedroom','Park','Main Building','Labirinth','Main Tent','End Bad','End Good','End Medium','End Bonus Jack','End Spikes']
RELEVANT=re.compile(r'(clown|enemy|monster|ghost|player|chase|patrol|maze|lab|quest|task|key|lock|door|gate|switch|button|lever|puzzle|item|pickup|collect|inventory|trigger|finish|exit|enter|start|end|save|checkpoint|audio|spawn|waypoint|cinematic|cutscene|ticket|tent|scene|park|building)',re.I)

def i32(b,p): return struct.unpack_from('<i',b,p)[0]
def u32(b,p): return struct.unpack_from('<I',b,p)[0]
def align4(p): return (p+3)&~3

def parse(data):
    if len(data)<80 or struct.unpack_from('>I',data,8)[0]!=22: raise ValueError('Expected Unity serialized file version 22')
    declared=struct.unpack_from('>Q',data,24)[0]
    data_off=struct.unpack_from('>Q',data,32)[0]
    meta_size=u32_be(data,20)
    if declared!=len(data): raise ValueError(f'Length mismatch {declared} != {len(data)}')
    if data_off>len(data): raise ValueError('Invalid data offset')
    p=data.index(b'\0',48)+1
    platform=i32(data,p);p+=4
    typetree=data[p];p+=1
    if typetree!=0: raise ValueError('Type tree enabled; parser does not support it')
    ntypes=u32(data,p);p+=4
    if ntypes>10000: raise ValueError('Too many types')
    types=[]
    for _ in range(ntypes):
        cls=i32(data,p);p+=4
        stripped=data[p];p+=1
        script_index=struct.unpack_from('<h',data,p)[0];p+=2
        if cls==114 or script_index>=0: p+=16
        p+=16
        types.append(cls)
    count=u32(data,p);p+=4
    if count>500000: raise ValueError('Too many objects')
    objects=[]
    for _ in range(count):
        p=align4(p)
        pathid,rel,size,ti=struct.unpack_from('<qqIi',data,p);p+=24
        if not 0<=ti<len(types): raise ValueError('type index outside type table')
        if rel<0 or data_off+rel+size>len(data): raise ValueError('object exceeds data')
        objects.append((pathid, types[ti], data_off+rel, size))
    if p>data_off: raise ValueError('object table overflows data')
    return {'platform':platform,'types':types,'objects':objects,'data_offset':data_off,'metadata_size':meta_size}

def u32_be(b,p):return struct.unpack_from('>I',b,p)[0]

def game_object(data,obj):
    pathid,cls,start,size=obj
    if cls!=1:return None
    raw=memoryview(data)[start:start+size]
    if len(raw)<15:return None
    n=struct.unpack_from('<I',raw,0)[0]
    if n>3000 or 4+12*n+8>len(raw):return None
    comps=[];p=4
    for _ in range(n):
        fileid,ref=struct.unpack_from('<iq',raw,p);p+=12
        comps.append({'file_id':fileid,'path_id':ref})
    layer=i32(raw,p);p+=4
    length=u32(raw,p);p+=4
    if length>1024 or p+length>len(raw):return None
    name=bytes(raw[p:p+length]).decode('utf8','replace')
    if '\ufffd' in name or any(ord(c)<32 for c in name):return None
    return {'path_id':pathid,'name':name,'layer':layer,'component_count':n,'components':comps}

def build_scene_data(z,level):
    stem=f'assets/bin/Data/level{level}'
    if stem in z.namelist(): sources=[stem]
    else:
        pat=re.compile(re.escape(stem)+r'\.split(\d+)$')
        sources=sorted((n for n in z.namelist() if pat.match(n)),key=lambda n:int(pat.match(n).group(1)))
        if not sources:raise ValueError(f'level{level} not found')
        if [int(pat.match(n).group(1)) for n in sources]!=list(range(len(sources))):raise ValueError(f'missing split in level{level}')
    data=b''.join(z.read(s) for s in sources)
    parsed=parse(data)
    counts=collections.Counter(c for _,c,_,_ in parsed['objects'])
    gos=[];bad=0
    for o in parsed['objects']:
        if o[1]==1:
            go=game_object(data,o)
            if go is None:bad+=1
            else:gos.append(go)
    if bad:raise ValueError(f'{bad} malformed GameObject records in level{level}')
    return {'scene_index':level,'scene_name':SCENES[level], 'apk_entries':sources,'bytes':len(data),'sha256':hashlib.sha256(data).hexdigest(), 'serialized_objects':len(parsed['objects']),'game_objects':len(gos),'object_classes':dict(sorted(((CLASSES.get(k,f'ClassID_{k}'),v) for k,v in counts.items()))),'game_objects_rows':gos,'platform':parsed['platform']}

def main():
    ap=argparse.ArgumentParser();ap.add_argument('--apk',required=True);ap.add_argument('--out',required=True);ap.add_argument('--scene-binaries',action='store_true',help='Export original scene files verbatim (large)')
    a=ap.parse_args();out=pathlib.Path(a.out);out.mkdir(parents=True,exist_ok=True)
    with zipfile.ZipFile(a.apk) as z:
        # verify scene names against original build settings, not a guess
        build=z.read('assets/bin/Data/globalgamemanagers')
        for scene in SCENES:
            if scene.encode()+b'.unity' not in build:
                raise ValueError('Scene path not confirmed by globalgamemanagers: '+scene)
        scene_rows=[];all_gos=[];relevance=[];summaries=[]
        for level in range(12):
            s=build_scene_data(z,level)
            rows=s.pop('game_objects_rows')
            scene_rows.append(s)
            for go in rows:
                row={'scene_index':level,'scene_name':s['scene_name'], 'path_id':go['path_id'],'name':go['name'],'layer':go['layer'],'component_count':go['component_count'], 'component_ids':';'.join(f"{c['file_id']}:{c['path_id']}" for c in go['components'])}
                all_gos.append(row)
                if RELEVANT.search(go['name']): relevance.append(row)
        for name,rows in [('GameObjects_All.csv',all_gos),('GameObjects_Relevant_Candidates.csv',relevance)]:
            with (out/name).open('w',encoding='utf-8-sig',newline='') as f:
                w=csv.DictWriter(f,fieldnames=['scene_index','scene_name','path_id','name','layer','component_count','component_ids']);w.writeheader();w.writerows(rows)
        with (out/'Scene_Inventory.csv').open('w',encoding='utf-8-sig',newline='') as f:
            keys=['scene_index','scene_name','bytes','sha256','serialized_objects','game_objects','MonoBehaviour','Animator','MeshRenderer','MeshFilter','Mesh','Light','AudioSource','ParticleSystem','BoxCollider','Camera']
            w=csv.DictWriter(f,fieldnames=keys);w.writeheader()
            for s in scene_rows:
                row={k:s[k] for k in keys[:6]}
                row.update({k:s['object_classes'].get(k,0) for k in keys[6:]});w.writerow(row)
        report={'stage':'35.0','provenance':'Unity scene serialized file metadata from original APK','unity_version':'6000.0.66f2','scene_mapping_evidence':'globalgamemanagers build scene paths','scene_inventory':scene_rows,'totals':{'scene_count':len(scene_rows),'serialized_objects':sum(s['serialized_objects'] for s in scene_rows),'game_objects':sum(s['game_objects'] for s in scene_rows),'name_matches_candidates':len(relevance)}, 'limitations':['GameObject names and component pointer identifiers are original; classification as gameplay candidates is keyword-based and is not proof of active logic','MonoBehaviour script behavior is IL2CPP and has not been reconstructed','No scene graph, mesh linking or Unity Editor runtime validation performed in this stage','Per-scene object count includes serialized components/assets, not only GameObjects']}
        (out/'Stage35_Original_Scenes_Report.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
        print(json.dumps({'totals':report['totals'],'scenes':[(s['scene_name'],s['serialized_objects'],s['game_objects'],s['object_classes'].get('MonoBehaviour',0)) for s in scene_rows]},ensure_ascii=False))
if __name__=='__main__':main()
