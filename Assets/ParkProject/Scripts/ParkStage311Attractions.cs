using UnityEngine;
// Original geometry and known recovery pivots; motion is a visual approximation, not recovered clips.
public sealed class ParkStage311Attractions : MonoBehaviour
{
    public Transform rotor,boat;
    public Transform[] cabins;
    public Vector3 pivot,boatPivot;
    public Vector3[] anchors;
    public float rpm=.75f,boatDegrees=8f,boatPeriod=6f;
    public bool animateWheel,animateBoat;
    float angle,boatTime;
    void Update(){
        if(Input.GetKeyDown(KeyCode.F9))animateWheel=!animateWheel;
        if(Input.GetKeyDown(KeyCode.F6))animateBoat=!animateBoat;
        if(animateWheel){angle=Mathf.Repeat(angle-6f*rpm*Time.deltaTime,360f);SetWheelAngle(angle);}
        if(animateBoat&&boat!=null){boatTime+=Time.deltaTime;var r=Quaternion.AngleAxis(boatDegrees*Mathf.Sin(boatTime*2f*Mathf.PI/Mathf.Max(2f,boatPeriod)),Vector3.forward);boat.localRotation=r;boat.localPosition=boatPivot-r*boatPivot;}
    }
    public void SetWheelAngle(float degrees){
        var r=Quaternion.AngleAxis(degrees,Vector3.right);
        if(rotor!=null){rotor.localRotation=r;rotor.localPosition=pivot-r*pivot;}
        if(cabins==null||anchors==null||cabins.Length!=anchors.Length)return;
        for(int i=0;i<cabins.Length;i++)if(cabins[i]!=null){cabins[i].localPosition=pivot+r*(anchors[i]-pivot)-anchors[i];cabins[i].localRotation=Quaternion.identity;}
    }
    public void ResetPreview(){animateWheel=false;animateBoat=false;angle=0;boatTime=0;SetWheelAngle(0);if(boat!=null){boat.localRotation=Quaternion.identity;boat.localPosition=Vector3.zero;}}
    void OnGUI(){if(GUI.Button(new Rect(12,156,280,44),animateWheel?"Wheel preview ON [F9]":"Wheel preview OFF [F9]"))animateWheel=!animateWheel;
        if(GUI.Button(new Rect(Mathf.Max(12,Screen.width-252),12,240,44),animateBoat?"Boat preview ON [F6]":"Boat preview OFF [F6]"))animateBoat=!animateBoat;
        if(GUI.Button(new Rect(Mathf.Max(12,Screen.width-252),60,240,44),"Reset attraction preview"))ResetPreview();}
}
