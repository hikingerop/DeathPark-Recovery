#!/usr/bin/env python3
"""Offline source provenance audit for Stage34 graphics. Does not alter original assets."""
import csv
import hashlib
import json
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
EVIDENCE = ROOT / 'Evidence'
OUT = ROOT / 'Reports'
SOURCE = ROOT / 'SourceOriginal' / 'UnitySerializedGraphics'
OUT.mkdir(exist_ok=True)


def read_csv(p):
    with open(p, encoding='utf-8-sig', newline='') as f:
        return list(csv.DictReader(f))


def write_csv(path, fields, rows):
    with open(path, 'w', encoding='utf-8', newline='') as f:
        w = csv.DictWriter(f, fields)
        w.writeheader()
        w.writerows(rows)


originals = json.loads((SOURCE / 'ORIGINAL_BINARY_PROVENANCE.json').read_text(encoding='utf-8'))['objects']
for entry in originals:
    blob = (ROOT / entry['path']).read_bytes()
    assert hashlib.sha256(blob).hexdigest() == entry['sha256'], entry['path']

all_original = json.loads((EVIDENCE / 'stage305_material_properties_all.json').read_text(encoding='utf-8'))['materials']
source_143 = json.loads((ROOT / 'Assets/ParkProject/Metadata/stage305_material_profiles.json').read_text(encoding='utf-8'))['materials']
shader_inventory = read_csv(EVIDENCE / 'unity_shader_names.csv')
material_links = read_csv(EVIDENCE / 'unity_material_shader_links.csv')
texture_links = json.loads((ROOT / 'Assets/ParkProject/Metadata/stage307_graphics.json').read_text(encoding='utf-8'))['maps']
assert len(all_original) == 567, 'Original material inventory changed'
assert len(source_143) == 143, 'GLB material profile inventory changed'
assert len(shader_inventory) == 40
assert len(material_links) == 568
assert len(texture_links) == 24
assert Counter(x['type'] for x in originals) == {'Shader': 40, 'ComputeShader': 12}

by_mat = {(r['material_asset'], str(r['material_path_id'])): r for r in material_links}
rows = []
missing = []
for m in all_original:
    key = (m['asset'], str(m['pathId']))
    link = by_mat.get(key)
    if link is None: missing.append(key)
    tex = [t for t in m.get('textures', []) if t.get('reference') and any(t['reference'])]
    rows.append({
        'source_asset': m['asset'],
        'source_path_id': m['pathId'],
        'source_material_name': m['name'],
        'resolved_shader_name': link['shader_name'] if link else 'UNRESOLVED',
        'resolved_shader_asset': link['shader_asset'] if link else '',
        'resolved_shader_path_id': link['shader_path_id'] if link else '',
        'material_sha256': m['sha256'],
        'non_null_texture_references': len(tex),
        'texture_reference_ids': ';'.join(str(t['key'])+':'+str(t['reference'][0])+':'+str(t['reference'][1]) for t in tex),
        'restoration_status': 'SERIALIZED_PROPERTIES_ONLY',
    })
assert not missing, f'Missing links {missing[:3]}'
write_csv(OUT / 'Original_567_Materials_Catalog.csv', list(rows[0].keys()), rows)

shader_names = {(s['asset_file'], str(s['path_id'])): s for s in shader_inventory}
verified = []
for item in originals:
    if item['type'] != 'Shader': continue
    filename = Path(item['path']).name
    if filename.startswith('globalgamemanagers_'):
        key = ('globalgamemanagers.assets', filename.split('_')[1])
    else:
        prefix = filename.split('_')[0]
        key = (prefix if prefix.endswith('.assets') else prefix+'.assets', filename.split('_')[1])
    info = shader_names.get(key)
    assert info, f'Original shader identifier not indexed: {filename}'
    assert info['raw_serialized_object_sha256'] == item['sha256'], f'Shader sha mismatch: {filename}'
    verified.append({
        'source_asset': key[0], 'source_path_id': key[1],
        'shader_name': info['shader_name'], 'classification': info['classification'],
        'serialized_blob': item['path'], 'sha256_verified': 'YES',
        'shaderlab_source_recovered': 'NO'
    })
write_csv(OUT / 'Original_40_Shaders_Catalog.csv', list(verified[0]), verified)

byIndex = {m['index']: m for m in source_143}
assert len(byIndex) == 143 and len(set(byIndex)) == 143
assert all((ROOT / item['path']).exists() for item in texture_links)
summary = {
    'stage': '34.0',
    'provenance': 'Stage33.1 Unity project + Stage30.2 nested original serialized asset archive',
    'original_unity_material_serialized_records': len(all_original),
    'original_unity_material_shader_links': len(material_links),
    'reconstructed_glb_material_profiles': len(source_143),
    'original_unity_shader_serialized_blobs': 40,
    'original_unity_compute_shader_serialized_blobs': 12,
    'original_shader_names_resolved_and_sha256_verified': len(verified),
    'original_shaderlab_source_recovered': 0,
    'source_known_extra_map_links': len(texture_links),
    'glb_profile_shader_breakdown': dict(Counter(p['sourceShader'] for p in source_143)),
    'original_shader_material_usage': dict(Counter(r['resolved_shader_name'] for r in rows)),
    'original_unique_texture_reference_pairs': len({(str(t['reference'][0]),str(t['reference'][1])) for m in all_original for t in m.get('textures',[]) if t.get('reference') and any(t['reference'])}),
    'unity_shader_compilation_confirmed': False,
    'unity_editor_scene_built_confirmed': False,
    'android_rendering_confirmed': False,
    'caveats': [
        'Original Unity shader binaries are serialized objects, not original ShaderLab source.',
        'The 567 Unity material objects are not one-to-one matched to the 143 GLB mesh material profiles.',
        'The 24 texture links are from Stage307 and do not imply that all original material texture slots have recovered images.',
        'Stage34 shader below is an opt-in approximation for profile index 124, not byte-identical original EG/Normal Specular.'
    ]
}
(OUT / 'Stage34_Graphics_Audit.json').write_text(json.dumps(summary, indent=2, ensure_ascii=False), encoding='utf-8')
print(json.dumps({k:v for k,v in summary.items() if not isinstance(v,(list,dict))}, indent=2))
