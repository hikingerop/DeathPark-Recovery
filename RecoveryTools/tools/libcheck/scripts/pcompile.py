"""Compile C# sources the way Unity 6000.0.66f2 compiles a player (Android, IL2CPP, release) assembly.
Reference set and compiler options are taken from the editor's own Bee .rsp files (editor-only references removed);
define symbols = editor defines minus editor/standalone/development-only symbols plus Android/IL2CPP symbols."""
import os, subprocess, re, json, sys
U='/opt/unity/6000.0.66f2/Editor/Data'
DOTNET=U+'/NetCoreRuntime/dotnet'
CSC=U+'/DotNetSdkRoslyn/csc.dll'
RSP='/home/user/park/project/Library/Bee/artifacts/2400b0aE.dag/Unity.Postprocessing.Runtime.rsp'
_rsp=open(RSP).read().splitlines()
import glob as _g
BASE_REFS=[l[3:].strip('"') for l in _rsp if l.startswith('-r:') and 'UnityEditor' not in l and '/opt/unity' in l and '/Managed/UnityEngine/' not in l]
BASE_REFS=sorted(_g.glob(U+'/Managed/UnityEngine/UnityEngine*.dll'))+BASE_REFS
EDITOR_DEFINES=[l[8:] for l in _rsp if l.startswith('-define:')]
REMOVE={'UNITY_INCLUDE_TESTS','ENABLE_EDITOR_GAME_SERVICES','ENABLE_CLOUD_LICENSE','ENABLE_EDITOR_HUB_LICENSE',
 'ENABLE_WEBSOCKET_CLIENT','ENABLE_GENERATE_NATIVE_PLUGINS_FOR_ASSEMBLIES_API','ENABLE_MARSHALLING_TESTS',
 'ENABLE_ACCELERATOR_CLIENT_DEBUGGING','PLATFORM_STANDALONE_LINUX','PLATFORM_STANDALONE','UNITY_STANDALONE_LINUX',
 'UNITY_STANDALONE','UNITY_STANDALONE_LINUX_API','ENABLE_CLUSTER_SYNC','ENABLE_CLUSTERINPUT','PLATFORM_SUPPORTS_SPLIT_GRAPHICS_JOBS',
 'PLATFORM_USES_EXPLICIT_MEMORY_MANAGER_INITIALIZER','ENABLE_MONO','ENABLE_PROFILER','DEBUG','TRACE','UNITY_ASSERTIONS',
 'UNITY_EDITOR','UNITY_EDITOR_64','UNITY_EDITOR_LINUX','ENABLE_UNITY_COLLECTIONS_CHECKS','ENABLE_BURST_AOT','UNITY_TEAM_LICENSE',
 'UNITY_POST_PROCESSING_STACK_V2','ENABLE_MOVIES','ENABLE_RUNTIME_GI_NO','EDITOR_ONLY_NAVMESH_BUILDER_DEPRECATED'}
ADD=['UNITY_ANDROID','UNITY_ANDROID_API','PLATFORM_ANDROID','ENABLE_IL2CPP','PLATFORM_SUPPORTS_ADS_ID','UNITY_CAN_SHOW_SPLASH_SCREEN',
 'ENABLE_SPATIALTRACKING','ENABLE_ETC_COMPRESSION','ENABLE_ONSCREEN_KEYBOARD','ENABLE_ENGINE_CODE_STRIPPING','UNITY_ASTC_ONLY_DECOMPRESS',
 'PLATFORM_SUPPORTS_GAMECENTER_NO']
PLAYER_DEFINES=[d for d in EDITOR_DEFINES if d not in REMOVE]+[a for a in ADD if not a.endswith('_NO')]
OPTS=['-target:library','-langversion:9.0','/deterministic','/optimize+','/debug:portable','/nologo',
      '/RuntimeMetadataVersion:v4.0.30319','/nowarn:0169','/nowarn:0649','/nowarn:0282','/nowarn:1701','/nowarn:1702',
      '/utf8output','/preferreduilang:en-US','-warn:0']
ANALYZERS=[U+'/Tools/Unity.SourceGenerators/Unity.Properties.SourceGenerator.dll',U+'/Tools/Unity.SourceGenerators/Unity.SourceGenerators.dll',
           U+'/Tools/Unity.SourceGenerators/Unity.UIToolkit.SourceGenerator.dll']
def compile(name, sources, out_dir, refs=(), defines=(), undefine=(), unsafe=False, analyzers=False, extra_opts=(), cwd=None, additional_files=()):
    os.makedirs(out_dir, exist_ok=True)
    out_dir=os.path.abspath(out_dir); out=os.path.join(out_dir, name+'.dll')
    defs=[d for d in PLAYER_DEFINES if d not in set(undefine)]+list(defines)
    lines=list(OPTS)+['-out:"%s"'%out]+['-define:'+d for d in defs]+['-r:"%s"'%r for r in BASE_REFS+list(refs)]
    if unsafe: lines.append('/unsafe')
    if analyzers: lines+=['-analyzer:"%s"'%a for a in ANALYZERS]
    lines+=list(extra_opts)
    lines+=['/additionalfile:"%s"'%a for a in additional_files]
    lines+=['"%s"'%s for s in sources]
    rsp=os.path.join(out_dir, name+'.rsp')
    open(rsp,'w').write('\n'.join(lines)+'\n')
    p=subprocess.run([DOTNET,CSC,'@'+os.path.abspath(rsp)],capture_output=True,text=True,cwd=cwd)
    errs=[l for l in (p.stdout+p.stderr).splitlines() if ': error ' in l]
    return out if p.returncode==0 else None, errs, defs
def symbols_used(sources):
    syms=set()
    for s in sources:
        for l in open(s,encoding='utf-8-sig',errors='replace'):
            m=re.match(r'\s*#\s*(if|elif)\b(.*)',l)
            if m:
                expr=re.sub(r'//.*','',m.group(2))
                syms|=set(re.findall(r'[A-Za-z_][A-Za-z0-9_]*',expr))-{'true','false'}
    return sorted(syms)
APIDUMP=['/opt/unity/6000.0.66f2/Editor/Data/NetCoreRuntime/dotnet','/home/user/park/tools/libcheck/apidump/ApiDump.dll']
def apidump(dll, out_json, ns=None, types=None, dirs=()):
    a=APIDUMP+[dll,out_json]
    if ns is not None: a+=['--ns',','.join(ns)]
    if types: a+=['--type',','.join(types)]
    dirs=list(dirs)+[os.path.dirname(dll),U+'/Managed/UnityEngine',U+'/NetStandard/ref/2.1.0',U+'/NetStandard/compat/2.1.0/shims/netfx',U+'/NetStandard/compat/2.1.0/shims/netstandard',U+'/NetStandard/Extensions/2.0.0','/home/user/park/tools/libcheck/dump/DummyDll']
    a+=['--dirs',';'.join(dirs)]
    p=subprocess.run(a,capture_output=True,text=True)
    if p.returncode!=0: raise RuntimeError(p.stdout+p.stderr)
    return out_json
