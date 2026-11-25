#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using ParkProject.Recovery35;

namespace ParkProject.EditorTools {
    // Audio integration on separate copies of Stage35.6 inspection scenes.
    // Does not recreate original mixer routing or gameplay-driven playback.
    public static class ParkStage357AudioImporter {
        const string Input="Assets/ParkProject/Stage356_Generated/Scenes";
        const string Output="Assets/ParkProject/Stage357_Generated";
        const string Manifest="Assets/ParkProject/Recovery360/AudioIntegration.json";
        [Serializable] class Root { public ClipRow[] clips; public SourceRow[] sources; }
        [Serializable] class ClipRow { public string key,name,file; public int channels,sampleRate,samples; }
        [Serializable] class SourceRow { public int scene,priority,rolloffMode; public string gameObject,component,clip,mixerGroup; public bool enabled,playOnAwake,loop,mute,spatialize,spatializePostEffects,bypassEffects,bypassListenerEffects,bypassReverbZones; public float volume,pitch,dopplerLevel,minDistance,maxDistance,panStereo; public CurveRow[] curves; }
        [Serializable] class CurveRow { public string name; public int preInfinity,postInfinity; public KeyRow[] keys; }
        [Serializable] class KeyRow { public float time,value,inTangent,outTangent,inWeight,outWeight; public int weightedMode; }
        [Serializable] class Result { public int clipsValidated,sourcesCreated,clipsLinked,nullSourceClips,unresolvedMixerRoutes; public List<string> errors=new List<string>(); }
        static AnimationCurve Curve(CurveRow c) {
            // Infinity fields 2/4 from player serialization are not identical to all public WrapMode values.
            // Source curves are within a finite normalized distance range; preserve key data, use ClampForever outside it.
            var curve=new AnimationCurve(c.keys.Select(k=>new Keyframe(k.time,k.value,k.inTangent,k.outTangent,k.inWeight,k.outWeight){weightedMode=(WeightedMode)k.weightedMode}).ToArray());
            curve.preWrapMode=WrapMode.ClampForever;curve.postWrapMode=WrapMode.ClampForever;return curve;
        }
        [MenuItem("Park Project/Stage 35.7/Build all inspection scenes with decoded audio")]
        public static void Menu() { if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())BuildAllBatch(); }
        public static void BuildAllBatch() {
            Directory.CreateDirectory(Output+"/Scenes");Directory.CreateDirectory(Output+"/Reports");
            var result=new Result();
            try {
                var m=JsonUtility.FromJson<Root>(File.ReadAllText(Manifest));
                if(m==null||m.clips.Length!=173||m.sources.Length!=156)throw new InvalidDataException("Stage357 manifest mismatch");
                AssetDatabase.Refresh();var clips=new Dictionary<string,AudioClip>();
                foreach(var x in m.clips){
                    var importer=AssetImporter.GetAtPath(x.file) as AudioImporter;
                    if(!importer){result.errors.Add("Missing WAV importer: "+x.key);continue;}
                    var settings=importer.defaultSampleSettings;
                    settings.loadType=AudioClipLoadType.DecompressOnLoad;settings.compressionFormat=AudioCompressionFormat.PCM;settings.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
                    importer.defaultSampleSettings=settings;importer.forceToMono=false;importer.loadInBackground=false;importer.SaveAndReimport();
                    var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(x.file);
                    if(!clip||clip.channels!=x.channels||clip.frequency!=x.sampleRate||clip.samples!=x.samples){result.errors.Add("Imported AudioClip metadata mismatch: "+x.key);continue;}
                    clips.Add(x.key,clip);result.clipsValidated++;
                }
                if(result.errors.Count>0)throw new InvalidDataException("One or more WAV assets did not match original metadata");
                if(!Directory.Exists(Input)||Directory.GetFiles(Input,"*.unity").Length!=12)ParkStage356SceneImporter.BuildAllBatch();
                var scenes=Directory.GetFiles(Input,"*.unity").OrderBy(x=>x).ToArray();
                if(scenes.Length!=12)throw new InvalidDataException("Missing Stage356 inspection scenes");
                foreach(var path0 in scenes){
                    var path=path0.Replace('\\','/');int idx=int.Parse(Path.GetFileName(path).Substring(0,2));
                    var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
                    var refs=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Stage35SourceReference>(true)).ToDictionary(x=>x.originalGameObjectPathId);
                    foreach(var x in m.sources.Where(q=>q.scene==idx)){
                        if(!refs.TryGetValue(x.gameObject,out var r)){result.errors.Add("Missing source GameObject: "+idx+":"+x.gameObject);continue;}
                        var a=r.gameObject.AddComponent<AudioSource>();a.enabled=false;a.playOnAwake=false;
                        a.volume=x.volume;a.pitch=x.pitch;a.loop=x.loop;a.priority=x.priority;a.dopplerLevel=x.dopplerLevel;a.minDistance=x.minDistance;a.maxDistance=x.maxDistance;a.panStereo=x.panStereo;a.mute=x.mute;
                        a.spatialize=x.spatialize;a.spatializePostEffects=x.spatializePostEffects;a.bypassEffects=x.bypassEffects;a.bypassListenerEffects=x.bypassListenerEffects;a.bypassReverbZones=x.bypassReverbZones;
                        foreach(var c in x.curves){var cv=Curve(c);switch(c.name){case "rolloff":a.SetCustomCurve(AudioSourceCurveType.CustomRolloff,cv);break;case "spatialBlend":a.spatialBlend=cv.Evaluate(0);a.SetCustomCurve(AudioSourceCurveType.SpatialBlend,cv);break;case "spread":a.spread=cv.Evaluate(0);a.SetCustomCurve(AudioSourceCurveType.Spread,cv);break;case "reverbZoneMix":a.reverbZoneMix=cv.Evaluate(0);a.SetCustomCurve(AudioSourceCurveType.ReverbZoneMix,cv);break;}}
                        a.rolloffMode=(AudioRolloffMode)x.rolloffMode;
                        if(!string.IsNullOrEmpty(x.clip)){if(clips.TryGetValue(x.clip,out var clip)){a.clip=clip;result.clipsLinked++;}else result.errors.Add("Unresolved clip: "+x.clip);}else result.nullSourceClips++;
                        if(!string.IsNullOrEmpty(x.mixerGroup))result.unresolvedMixerRoutes++;
                        a.playOnAwake=x.playOnAwake;a.enabled=x.enabled;result.sourcesCreated++;
                    }
                    string target=Output+"/Scenes/"+Path.GetFileNameWithoutExtension(path)+"_Audio.unity";
                    if(!EditorSceneManager.SaveScene(scene,target,true))throw new IOException("Save failed: "+target);
                    // Discard modifications to the original inspection scene, whose saved copy remains unchanged.
                    EditorSceneManager.OpenScene(target,OpenSceneMode.Single);
                }
                if(result.errors.Count>0||result.sourcesCreated!=156||result.clipsLinked!=98)throw new InvalidDataException("Audio binding incomplete");
            } finally { File.WriteAllText(Output+"/Reports/AudioImport.json",JsonUtility.ToJson(result,true));AssetDatabase.SaveAssets();AssetDatabase.Refresh(); }
        }
    }
}
#endif
