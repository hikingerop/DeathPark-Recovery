#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class ParkStage310Builder
{
    const string Base="Assets/ParkProject/Metadata/";
    [Serializable] class LightConfig{public LightRow[] lights;}
    [Serializable] class LightRow{public int pathId,type,shadowType;public bool eligible;public float[] position,rotation,color;public float intensity,range,spotAngle,innerSpotAngle,shadowStrength,shadowBias,shadowNormalBias,shadowNearPlane;}
    [Serializable] class AttractionConfig{public float[] pivot,boatPivot;public Anchor[] anchors;public float rpm,boatDegrees,boatPeriod;}
    [Serializable] class Anchor{public string node;public float[] position;}
    static Vector3 V(float[] a){if(a==null||a.Length!=3)throw new InvalidDataException("Vector length");return new Vector3(a[0],a[1],a[2]);}
    public static void Apply(bool attractions){
        var c=JsonUtility.FromJson<LightConfig>(File.ReadAllText(Base+"stage310_lights.json"));if(c==null||c.lights==null||c.lights.Length!=121)throw new InvalidDataException("Source light inventory");
        var root=new GameObject("Stage310_IndividualSourceLightExperiment");var ctrl=root.AddComponent<ParkStage310Lights>();
        ctrl.baseline=UnityEngine.Object.FindFirstObjectByType<ParkLightBudget>();ctrl.viewer=Camera.main.transform;
        var lights=new List<Light>();var shadows=new List<LightShadows>();
        foreach(var x in c.lights){if(!x.eligible)continue;
            var go=new GameObject("SourceComponent_"+x.pathId);go.transform.SetParent(root.transform,false);go.transform.position=V(x.position);go.transform.rotation=new Quaternion(x.rotation[0],x.rotation[1],x.rotation[2],x.rotation[3]);
            var l=go.AddComponent<Light>();l.type=(LightType)x.type;l.color=new Color(x.color[0],x.color[1],x.color[2],x.color[3]);l.intensity=x.intensity;l.range=Mathf.Max(.01f,x.range);
            if(l.type==LightType.Spot){l.spotAngle=x.spotAngle;l.innerSpotAngle=Mathf.Clamp(x.innerSpotAngle,0,l.spotAngle);}
            l.shadowStrength=x.shadowStrength;l.shadowBias=x.shadowBias;l.shadowNormalBias=x.shadowNormalBias;l.shadowNearPlane=x.shadowNearPlane;l.shadows=LightShadows.None;l.enabled=false;l.lightmapBakeType=LightmapBakeType.Realtime;
            lights.Add(l);shadows.Add((LightShadows)x.shadowType);
        }
        if(lights.Count!=53)throw new InvalidDataException("Unexpected eligible light count");ctrl.candidates=lights.ToArray();ctrl.savedShadows=shadows.ToArray();ctrl.useSourceComponents=false;
        if(attractions){
            var a=JsonUtility.FromJson<AttractionConfig>(File.ReadAllText(Base+"stage311_attractions.json"));if(a==null||a.anchors==null||a.anchors.Length!=10)throw new InvalidDataException("Cabin count");
            var g=GameObject.Find("Geometry_RenderFixed").transform;var anim=new GameObject("Stage311_VisualAttractions").AddComponent<ParkStage311Attractions>();
            anim.pivot=V(a.pivot);anim.boatPivot=V(a.boatPivot);anim.rotor=g.Find("Stage23_Ferris_Rotor");anim.boat=g.Find("Stage23_BoatSwing");anim.rpm=a.rpm;anim.boatDegrees=a.boatDegrees;anim.boatPeriod=a.boatPeriod;
            anim.cabins=new Transform[a.anchors.Length];anim.anchors=new Vector3[a.anchors.Length];
            for(int i=0;i<a.anchors.Length;i++){anim.cabins[i]=g.Find(a.anchors[i].node);anim.anchors[i]=V(a.anchors[i].position);}
            var moving=new List<Transform>(anim.cabins){anim.rotor,anim.boat};foreach(var tr in moving){if(tr==null||tr.localPosition.sqrMagnitude>1e-8f||Quaternion.Angle(tr.localRotation,Quaternion.identity)>1e-3f|| (tr.localScale-Vector3.one).sqrMagnitude>1e-8f)throw new InvalidDataException("Unexpected attraction rest transform");tr.gameObject.isStatic=false;}
        }
        var scene=EditorSceneManager.GetActiveScene();EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Stage310/311 save failed");
    }
}
#endif
