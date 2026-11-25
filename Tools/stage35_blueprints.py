#!/usr/bin/env python3
"""Create Unity Editor-readable reference hierarchy blueprints from original Unity v22 scenes."""
import argparse,collections,json,pathlib,struct,zipfile,sys
from stage35_inventory import SCENES,build_scene_data,parse,game_object,RELEVANT

def extract_scene(z,index):
    stem=f'assets/bin/Data/level{index}'
    if stem in z.namelist():files=[stem]
    else:files=sorted((n for n in z.namelist() if n.startswith(stem+'.split')),key=lambda n:int(n.rsplit('split',1)[-1]))
    b=b''.join(z.read(n) for n in files)
    objs=parse(b)['objects']
    gos=[game_object(b,o) for o in objs if o[1]==1]
    active_by_go={o[0]:bool(b[o[2]+o[3]-1]) for o in objs if o[1]==1}
    if not all(gos):raise RuntimeError('Missing GO')
    goby={v['path_id']:v for v in gos}
    compcounts=collections.Counter()
    for go in gos:
        go['source_component_ids']=';'.join(f"{x['file_id']}:{x['path_id']}" for x in go['components'])
    transform_by_go={}
    transform_to_go={}
    for pathid,cl,start,size in objs:
        if cl not in (4,224):continue
        v=memoryview(b)[start:start+size]
        fid,goid=struct.unpack_from('<iq',v,0)
        if fid!=0 or goid not in goby:raise RuntimeError(f'Invalid Transform gameobject pointer: level{index} object {pathid}')
        rotation=list(struct.unpack_from('<4f',v,12))
        position=list(struct.unpack_from('<3f',v,28))
        scale=list(struct.unpack_from('<3f',v,40))
        n=struct.unpack_from('<I',v,52)[0]
        if n>10000 or 56+12*n+12>len(v):raise RuntimeError(f'Invalid Transform children: {pathid}')
        pfid,parentpath=struct.unpack_from('<iq',v,56+12*n)
        if pfid!=0: raise RuntimeError('External parent pointer')
        row={'path_id':pathid,'parent_transform_path_id':parentpath,'local_position':position,'local_rotation':rotation,'local_scale':scale,'rect_transform':cl==224,'children_count':n}
        if goid in transform_by_go:raise RuntimeError('Duplicate transform per GO')
        transform_by_go[goid]=row
        transform_to_go[pathid]=goid
    if len(transform_by_go)!=len(gos):raise RuntimeError('Not exactly one Transform/RectTransform per GO')
    roots=0
    nodes=[]
    for go in gos:
        tr=transform_by_go[go['path_id']]
        parent=transform_to_go.get(tr['parent_transform_path_id'],0)
        if tr['parent_transform_path_id']!=0 and parent==0:raise RuntimeError(f'Missing parent GO for {go["path_id"]}')
        if parent==0:roots+=1
        nodes.append({'pathId':str(go['path_id']),'name':go['name'],'activeSelf':active_by_go[go['path_id']],'parentPathId':str(parent), 'transformPathId':str(tr['path_id']), 'rectTransform':tr['rect_transform'], 'localPosition':tr['local_position'],'localRotation':tr['local_rotation'],'localScale':tr['local_scale'],'componentCount':go['component_count'],'componentReferences':go['source_component_ids']})
    # Check graph for cyclic parent links
    parentmap={int(x['pathId']):int(x['parentPathId']) for x in nodes}
    seen=set()
    for key in parentmap:
        visiting=set();p=key
        while p and p not in seen:
            if p in visiting:raise RuntimeError('Parent graph cycle')
            visiting.add(p);p=parentmap[p]
        seen.update(visiting)
    return {'sceneIndex':index,'sceneName':SCENES[index], 'sourceFile':f'assets/bin/Data/level{index}', 'nodes':nodes,'totalGameObjects':len(nodes),'rootGameObjects':roots, 'rectTransforms':sum(x['rectTransform'] for x in nodes), 'inactiveGameObjects':sum(not x['activeSelf'] for x in nodes)}

def main():
    a=argparse.ArgumentParser();a.add_argument('--apk',required=True);a.add_argument('--out',required=True);ns=a.parse_args()
    root=pathlib.Path(ns.out);root.mkdir(parents=True,exist_ok=True)
    summaries=[]
    with zipfile.ZipFile(ns.apk) as z:
        for i in range(12):
            obj=extract_scene(z,i)
            file=root/f'Scene_{i:02d}_{SCENES[i].replace(" ","_")}.json'
            file.write_text(json.dumps(obj,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
            summaries.append({'scene_index':i,'name':SCENES[i],'game_objects':obj['totalGameObjects'],'roots':obj['rootGameObjects'],'rect_transforms':obj['rectTransforms'],'inactive':obj['inactiveGameObjects'],'filename':file.name})
    (root/'Stage35_Blueprints_Summary.json').write_text(json.dumps(summaries,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(summaries,ensure_ascii=False))
if __name__=='__main__':main()
