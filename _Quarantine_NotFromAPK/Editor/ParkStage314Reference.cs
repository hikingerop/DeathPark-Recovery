#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class ParkStage314Reference {
    const string Base="Assets/ParkProject/Metadata/";
    [Serializable] class Graph {public Node[] nodes;}
    [Serializable] class Node {public int id,gameObject,parent,layer; public bool rect,active; public float[] position,rotation,scale,rectFields; public int[] children,componentTypes;}
    [Serializable] class AudioRows {public AudioRow[] sources;}
    [Serializable] class AudioRow {public int id,transformId,priority,rolloffMode;public string clipKey;public bool loop,playOnAwake,mute,sourceEnabled;public float volume,pitch,minDistance,maxDistance,doppler;}
    [Serializable] class ColliderRows {public ColliderRow[] colliders;}
    [Serializable] class ColliderRow {public int id,gameObject,classId,direction;public float[] center,size;public float radius,height;}
    [Serializable] class AnimationRows {public AnimationRow[] animators;}
    [Serializable] class AnimationRow {public int id,gameObject,transformId;public bool sourceEnabled;public string avatarKey,controllerKey;}
    static Vector3 V(float[] a){if(a==null||a.Length!=3)throw new InvalidDataException("Vector size");return new Vector3(a[0],a[1],a[2]);}
    [MenuItem("Park Project/Build Stage 31.4 Source Reference Scene")]
    public static void Build(){
        var cfg=JsonUtility.FromJson<Graph>(File.ReadAllText(Base+"stage314_hierarchy.json"));
        if(cfg==null||cfg.nodes==null||cfg.nodes.Length!=2439)throw new InvalidDataException("Source hierarchy count");
        Directory.CreateDirectory("Assets/ParkProject/Scenes");AssetDatabase.Refresh();
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("INACTIVE_SourceReference_NotGameplay");root.SetActive(false);
        var byId=new Dictionary<int,Transform>();var byGo=new Dictionary<int,Transform>();
        foreach(var n in cfg.nodes){var go=new GameObject("Source_"+n.id+"_GO_"+n.gameObject+(n.rect?"_RectMetadata":""));go.transform.SetParent(root.transform,false);byId.Add(n.id,go.transform);byGo.Add(n.gameObject,go.transform);go.layer=n.layer;go.SetActive(n.active);}
        foreach(var n in cfg.nodes){var t=byId[n.id];if(n.parent!=0)t.SetParent(byId[n.parent],false);t.localPosition=V(n.position);t.localRotation=new Quaternion(n.rotation[0],n.rotation[1],n.rotation[2],n.rotation[3]);t.localScale=V(n.scale);}
        foreach(var n in cfg.nodes)for(int j=0;j<n.children.Length;j++)byId[n.children[j]].SetSiblingIndex(j);
        // RectTransform-specific fields stay in JSON: plain Transform reference, not reconstructed UI.
        // Verified Animator references only; authorized user assets may be assigned without inventing clips.
        var animations=JsonUtility.FromJson<AnimationRows>(File.ReadAllText(Base+"stage331_animation_slots.json"));if(animations==null||animations.animators.Length!=120)throw new InvalidDataException("Animator inventory mismatch");
        foreach(var a in animations.animators){var tr=byId[a.transformId];if(tr!=byGo[a.gameObject])throw new InvalidDataException("Animator hierarchy mismatch");var animator=tr.gameObject.AddComponent<Animator>();animator.enabled=false;animator.applyRootMotion=false;
            if(!string.IsNullOrEmpty(a.avatarKey))animator.avatar=AssetDatabase.LoadAssetAtPath<Avatar>("Assets/ParkProject/Animation/Authorized/Avatar_"+a.avatarKey+".asset");
            if(!string.IsNullOrEmpty(a.controllerKey))animator.runtimeAnimatorController=AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/ParkProject/Animation/Authorized/Controller_"+a.controllerKey+".controller");
        }
        var ar=JsonUtility.FromJson<AudioRows>(File.ReadAllText(Base+"stage318_audio_sources.json"));if(ar.sources.Length!=26)throw new InvalidDataException("Audio count");
        foreach(var a in ar.sources){var go=new GameObject("Disabled_Audio_"+a.id);go.transform.SetParent(byId[a.transformId],false);var s=go.AddComponent<AudioSource>();s.enabled=false;s.playOnAwake=false;s.volume=a.volume;s.pitch=a.pitch;s.loop=a.loop;s.mute=a.mute;s.priority=a.priority;s.dopplerLevel=a.doppler;s.minDistance=a.minDistance;s.maxDistance=a.maxDistance;
            // Source custom rolloff/spatial blend not confirmed. Leave unassigned; optional authorized clip import by numeric key only.
            if(!string.IsNullOrEmpty(a.clipKey))s.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/ParkProject/Audio/Authorized/"+a.clipKey+".wav");
        }
        var cr=JsonUtility.FromJson<ColliderRows>(File.ReadAllText(Base+"stage319_collider_candidates.json"));if(cr.colliders.Length!=1271)throw new InvalidDataException("Collider count");int created=0;
        foreach(var c in cr.colliders){if(c.classId==64)continue;var go=byGo[c.gameObject].gameObject;Collider col;
            if(c.classId==65){var b=go.AddComponent<BoxCollider>();b.size=V(c.size);b.center=V(c.center);col=b;}
            else if(c.classId==135){var b=go.AddComponent<SphereCollider>();b.radius=c.radius;b.center=V(c.center);col=b;}
            else if(c.classId==136){var b=go.AddComponent<CapsuleCollider>();b.radius=c.radius;b.height=c.height;b.direction=c.direction;b.center=V(c.center);col=b;}
            else throw new InvalidDataException("Unknown collider type");col.enabled=false;created++;
        }
        if(created!=1152)throw new InvalidDataException("Primitive collider count");
        EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene,"Assets/ParkProject/Scenes/Stage31_4_SourceReference.unity"))throw new IOException("Reference save failed");
        Debug.Log("Stage31.4 inactive reference: 2439 transforms, 120 disabled Animator slots, 26 audio placeholders, 1152 disabled collider candidates. Not full scene reconstruction.");
    }
}
#endif
