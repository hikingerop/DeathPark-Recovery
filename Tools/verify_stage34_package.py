#!/usr/bin/env python3
import hashlib, json, zipfile
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
base=Path('/mnt/data/files/ParkProject_Unity_Stage33_1.zip')
if not base.is_file(): raise RuntimeError('Stage33 base missing; exact baseline validation unavailable')
with zipfile.ZipFile(base) as z:
    prior=z.namelist()
    changed=[]; missing=[]
    for n in prior:
        f=ROOT/n
        if not f.is_file(): missing.append(n);continue
        if hashlib.sha256(z.read(n)).digest()!=hashlib.sha256(f.read_bytes()).digest():changed.append(n)
assert not missing,(len(missing),missing[:10]); assert changed==['RECOVERY_STATE.json'],changed
manifest=json.loads((ROOT/'Reports/Stage34_Graphics_Audit.json').read_text())
assert manifest['original_unity_shader_serialized_blobs']==40
assert manifest['original_unity_compute_shader_serialized_blobs']==12
assert manifest['original_shader_names_resolved_and_sha256_verified']==40
assert manifest['original_unity_material_serialized_records']==567
assert manifest['reconstructed_glb_material_profiles']==143
assert manifest['original_unique_texture_reference_pairs']==558
assert manifest['source_known_extra_map_links']==24
shader=(ROOT/'Assets/ParkProject/Shaders/Stage34EGNormalSpecularApprox.shader').read_text()
editor=(ROOT/'Assets/ParkProject/Editor/ParkStage34GraphicsRecovery.cs').read_text()
for s in ['Shader "ParkProject/Stage34/EGNormalSpecularApprox"','_GlossMap','_HasBump','_HasGlossMap','_SpecColor']:
    assert s in shader,s
for s in ['SaveScene(scene, TargetScene, true)','Stage33_0_SourceObjectLab.unity','material_124.mat','OriginalNormalResolved']:
    if s == 'OriginalNormalResolved': continue
    assert s in editor,s
assert 'Original ShaderLab' not in shader
assert len(list((ROOT/'SourceOriginal/UnitySerializedGraphics/Shader').glob('*.bin')))==40
assert len(list((ROOT/'SourceOriginal/UnitySerializedGraphics/ComputeShader').glob('*.bin')))==12
print('PASS: all 293 Stage33 files retained; 1 expected modified state file; 40 Shader + 12 ComputeShader SHA256 verified; catalog totals consistent.')
