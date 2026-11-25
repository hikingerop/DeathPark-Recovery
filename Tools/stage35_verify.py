#!/usr/bin/env python3
"""Validate all generated reference hierarchies, without opening Unity."""
import collections,hashlib,json,math,pathlib,sys
base=pathlib.Path(__file__).resolve().parents[1]
blue=base/'Assets/ParkProject/Recovery35/SceneBlueprints'
rows=[];fail=[];total=0
for file in sorted(blue.glob('Scene_??_*.json')):
    scene=json.loads(file.read_text(encoding='utf-8'))
    objs=scene['nodes'];ids={x['pathId'] for x in objs}
    problems=[];root=0;inactive=0
    if len(ids)!=len(objs):problems.append('duplicate GameObject IDs')
    for x in objs:
        if x['parentPathId']=='0':root+=1
        elif x['parentPathId'] not in ids:problems.append('missing parent')
        if not x['activeSelf']:inactive+=1
        for attr,n in [('localPosition',3),('localRotation',4),('localScale',3)]:
            if len(x[attr])!=n or not all(math.isfinite(v) for v in x[attr]):problems.append('invalid '+attr)
    if root!=scene['rootGameObjects']:problems.append('root count mismatch')
    if len(objs)!=scene['totalGameObjects']:problems.append('object count mismatch')
    if inactive!=scene['inactiveGameObjects']:problems.append('inactive count mismatch')
    total+=len(objs)
    rows.append({'name':scene['sceneName'],'index':scene['sceneIndex'],'objects':len(objs),'roots':root,'inactive':inactive,'sha256':hashlib.sha256(file.read_bytes()).hexdigest(),'problems':sorted(set(problems))})
    fail.extend(problems)
if len(rows)!=12:fail.append('expected 12 scenes')
if total!=9074:fail.append('total count mismatch')
report={'stage':'35.0','source':'original APK level0..level11 Unity SerializedFile metadata, version 22','scene_count':len(rows),'total_reconstructed_gameobjects':total,'original_hierarchy_verified':not fail,'binary_scene_objects_exported_as_unity_assets':False,'actual_unity_editor_tested':False,'scenes':rows,'issues':sorted(set(fail)),'not_recovered':['original MonoBehaviour behavior','Unity scene prefab and resource bindings','original rendered scene geometry for each gameobject','navigation and quests','animation player timeline links']}
(base/'Reports/Stage35_Reference_Verification.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'valid':not fail,'scenes':len(rows),'gameObjects':total,'issues':sorted(set(fail))},ensure_ascii=False))
if fail:sys.exit(2)
