#if UNITY_EDITOR
using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
namespace ParkProject.EditorTools {
    public static class ParkStage370TransformImporter {
        [Serializable] class Root {public ClipRow[] clips;}
        [Serializable] class ClipRow {public string key,name;public float frameRate,duration;public float[] times;public CurveRow[] curves;public bool partial;}
        [Serializable] class CurveRow {public string path,name;public float[] values;}
        [MenuItem("Park Project/Stage 37/Build transform animation previews")]
        public static void Build() {
            const string dest="Assets/ParkProject/Stage370_Generated/TransformPreviews";
            Directory.CreateDirectory(dest);AssetDatabase.Refresh();
            var manifest=JsonUtility.FromJson<Root>(File.ReadAllText("Assets/ParkProject/Recovery370/TransformClips.json"));
            if(manifest==null||manifest.clips==null||manifest.clips.Length!=104)throw new InvalidDataException("Transform manifest mismatch");
            foreach(var x in manifest.clips){
                string asset=dest+"/"+Regex.Replace(x.key,"[^A-Za-z0-9_-]","_")+".anim";
                if(AssetDatabase.LoadAssetAtPath<AnimationClip>(asset))throw new IOException("Existing preview: "+asset+"; use a fresh project copy.");
                var clip=new AnimationClip {name=x.name+(x.partial?" [partial transform preview]":" [transform preview]"),frameRate=x.frameRate};
                foreach(var c in x.curves){
                    if(c.values.Length!=x.times.Length||c.values.Length<2)throw new InvalidDataException(x.key);
                    for(int j=1;j<x.times.Length;j++)if(x.times[j]<=x.times[j-1])throw new InvalidDataException("Non-increasing time: "+x.key);
                    var keys=new Keyframe[c.values.Length];
                    for(int i=0;i<keys.Length;i++){
                        float l=i>0?(c.values[i]-c.values[i-1])/(x.times[i]-x.times[i-1]):0;
                        float r=i+1<keys.Length?(c.values[i+1]-c.values[i])/(x.times[i+1]-x.times[i]):0;
                        keys[i]=new Keyframe(x.times[i],c.values[i],l,r);
                    }
                    AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve(c.path,typeof(Transform),c.name),new AnimationCurve(keys));
                }
                AssetDatabase.CreateAsset(clip,asset);
                if(AnimationUtility.GetCurveBindings(clip).Length!=x.curves.Length)throw new InvalidDataException("Curve count mismatch: "+x.key);
            }
            AssetDatabase.SaveAssets();AssetDatabase.Refresh();Debug.Log("Stage37: created 104 transform previews. Not full character animation or original controllers.");
        }
    }
}
#endif
