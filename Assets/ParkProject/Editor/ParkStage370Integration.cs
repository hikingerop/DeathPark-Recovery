#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using ParkProject.Recovery35;
using ParkProject.Recovery370;
namespace ParkProject.EditorTools {
    // One-command inspection build. Original gameplay remains unresolved.
    public static class ParkStage370Integration {
        const string Root="Assets/ParkProject/Stage370_Generated";
        const string Input="Assets/ParkProject/Stage357_Generated/Scenes";
        [Serializable] class Gameplay {public GameRow[] components;}
        [Serializable] class GameRow {public int scene,startPointCode;public string gameObject,name,scriptClass;public bool enabled;}
        [Serializable] class SceneRow {public int index,sourceObjects,spawnCount;public string path,walkPreview;}
        [Serializable] class RunReport {public bool completed;public string error;public List<SceneRow> scenes=new List<SceneRow>(); public string limitation="Inspection build only; no original story, controllers or runtime equivalence.";}
        [MenuItem("Park Project/Build Complete Game (inspection only)")]
        public static void Menu(){if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())BuildAllBatch();}
        public static void BuildAllBatch(){
            // Fresh extraction only. Never overwrite earlier generated scene/mesh assets.
            foreach(var d in new[]{Root,"Assets/ParkProject/Stage356_Generated","Assets/ParkProject/Stage357_Generated"})if(Directory.Exists(d)&&Directory.EnumerateFiles(d,"*",SearchOption.AllDirectories).Any())throw new IOException("Generated files already exist: "+d+". Open a fresh project copy.");
            Directory.CreateDirectory(Root+"/Reports");Directory.CreateDirectory(Root+"/WalkScenes");AssetDatabase.Refresh();
            var report=new RunReport();
            try{
                ParkStage356SceneImporter.BuildAllBatch();ParkStage357AudioImporter.BuildAllBatch();ParkStage370TransformImporter.Build();
                var inputs=Directory.GetFiles(Input,"*.unity").OrderBy(x=>x).ToArray();if(inputs.Length!=12)throw new InvalidDataException("Expected 12 audio inspection scenes");
                var g=JsonUtility.FromJson<Gameplay>(File.ReadAllText("Assets/ParkProject/Recovery370/GameplayFields.json"));
                foreach(var f in inputs){
                    string path=f.Replace('\\','/');int idx=int.Parse(Path.GetFileName(path).Substring(0,2));
                    var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
                    var refs=scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<Stage35SourceReference>(true)).ToDictionary(x=>x.originalGameObjectPathId);
                    var row=new SceneRow{index=idx,path=path,sourceObjects=refs.Count};report.scenes.Add(row);
                    if(idx<2||idx>6)continue;
                    var spawnRows=g.components.Where(x=>x.scene==idx&&x.scriptClass=="PlayerLevelStart").OrderBy(x=>x.name=="PlayerLevelStart"?0:1).ThenBy(x=>refs.ContainsKey(x.gameObject)&&refs[x.gameObject].gameObject.activeInHierarchy?0:1).ThenBy(x=>x.gameObject).ToArray();
                    if(spawnRows.Length==0||spawnRows.Any(x=>!refs.ContainsKey(x.gameObject)))throw new InvalidDataException("Missing source spawn in "+idx);
                    foreach(var root in scene.GetRootGameObjects()){
                        foreach(var c in root.GetComponentsInChildren<Camera>(true))c.enabled=false;
                        foreach(var a in root.GetComponentsInChildren<AudioListener>(true))a.enabled=false;
                    }
                    var player=new GameObject("Stage370 reconstructed inspection player");
                    var motor=player.AddComponent<CharacterController>();motor.height=1.75f;motor.radius=0.30f;motor.center=new Vector3(0,0.875f,0);
                    var cameraObject=new GameObject("Inspection camera");cameraObject.transform.SetParent(player.transform,false);cameraObject.transform.localPosition=new Vector3(0,1.62f,0);
                    var camera=cameraObject.AddComponent<Camera>();camera.nearClipPlane=0.05f;camera.farClipPlane=500f;cameraObject.AddComponent<AudioListener>();
                    var controller=player.AddComponent<Stage370WalkPreview>();controller.viewCamera=camera;controller.markers=spawnRows.Select(x=>refs[x.gameObject].transform).ToArray();controller.labels=spawnRows.Select(x=>x.name+" [code "+x.startPointCode+", source "+x.gameObject+"]").ToArray();
                    player.transform.position=controller.markers[0].position+Vector3.up*0.1f;player.transform.rotation=Quaternion.Euler(0,controller.markers[0].eulerAngles.y,0);
                    string target=Root+"/WalkScenes/"+Path.GetFileNameWithoutExtension(path)+"_Walk.unity";
                    if(!EditorSceneManager.SaveScene(scene,target,true))throw new IOException("Walk scene save failed: "+target);
                    row.walkPreview=target;row.spawnCount=spawnRows.Length;
                    EditorSceneManager.OpenScene(target,OpenSceneMode.Single);
                }
                if(report.scenes.Count!=12||report.scenes.Sum(x=>x.sourceObjects)!=9074||report.scenes.Count(x=>!string.IsNullOrEmpty(x.walkPreview))!=5)throw new InvalidDataException("Unexpected scene coverage");
                report.completed=true;Debug.Log("Stage37 generated inspection scenes and walk copies. No story-mode equivalence verified.");
            }catch(Exception e){report.error=e.ToString();throw;}
            finally{File.WriteAllText(Root+"/Reports/Integration.json",JsonUtility.ToJson(report,true));AssetDatabase.SaveAssets();AssetDatabase.Refresh();}
        }
        [MenuItem("Park Project/Stage 37/Set Build Settings to five walk previews")]
        public static void SetWalkBuildSettings(){
            var scenes=Directory.GetFiles(Root+"/WalkScenes","*.unity").OrderBy(x=>x).Select(x=>new EditorBuildSettingsScene(x.Replace('\\','/'),true)).ToArray();
            if(scenes.Length!=5)throw new InvalidDataException("Generate the walk scenes first");
            EditorBuildSettings.scenes=scenes;Debug.Log("Build Settings now target reconstructed walk previews, not original story mode.");
        }
    }
}
#endif
