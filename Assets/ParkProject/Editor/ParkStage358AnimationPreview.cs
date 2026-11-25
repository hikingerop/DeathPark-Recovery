#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
namespace ParkProject.EditorTools {
    // Frame-rate preview assets for root-only transform curves. No original controller or scene assignments.
    public static class ParkStage358AnimationPreview {
        [Serializable] class Root {public ClipRow[] clips;}
        [Serializable] class ClipRow {public string key,name; public float frameRate,duration; public float[] times; public CurveRow[] curves;}
        [Serializable] class CurveRow {public string name;public float[] values;}
        [MenuItem("Park Project/Stage 35.8/Build root animation previews")]
        public static void Build() {
            const string output="Assets/ParkProject/Stage358_Generated/RootPreviews";
            Directory.CreateDirectory(output);AssetDatabase.Refresh();
            var m=JsonUtility.FromJson<Root>(File.ReadAllText("Assets/ParkProject/Recovery360/RootAnimationPreview.json"));
            foreach(var x in m.clips) {
                var clip=new AnimationClip {name=x.name,frameRate=x.frameRate};
                foreach(var c in x.curves){
                    if(x.times.Length!=c.values.Length)throw new InvalidDataException(x.key);
                    var k=new Keyframe[x.times.Length];
                    for(int i=0;i<k.Length;i++){
                        float left=i>0?(c.values[i]-c.values[i-1])/(x.times[i]-x.times[i-1]):0;
                        float right=i+1<k.Length?(c.values[i+1]-c.values[i])/(x.times[i+1]-x.times[i]):0;
                        k[i]=new Keyframe(x.times[i],c.values[i],left,right);
                    }
                    AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve("",typeof(Transform),c.name),new AnimationCurve(k));
                }
                var path=output+"/"+Regex.Replace(x.key,"[^A-Za-z0-9_-]","_")+".anim";
                if(AssetDatabase.LoadAssetAtPath<AnimationClip>(path)) UnityEngine.Object.DestroyImmediate(clip);else AssetDatabase.CreateAsset(clip,path);
            }
            AssetDatabase.SaveAssets();AssetDatabase.Refresh();Debug.Log("Stage35.8 generated root preview assets: "+m.clips.Length+"; controllers and gameplay not restored.");
        }
    }
}
#endif
