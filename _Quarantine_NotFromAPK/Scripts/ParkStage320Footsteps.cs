using System;
using UnityEngine;
[RequireComponent(typeof(CharacterController),typeof(AudioSource))]
public sealed class ParkStage320Footsteps : MonoBehaviour {
    [Serializable] public class Bank {public string name; public AudioClip[] clips;}
    public Bank[] banks;
    public bool previewEnabled;
    public int bankIndex;
    [Min(.1f)] public float stride=.70f;
    CharacterController motor;AudioSource player;Vector3 last;float distance;AudioClip previous;
    void Awake(){motor=GetComponent<CharacterController>();player=GetComponent<AudioSource>();last=transform.position;}
    void LateUpdate(){
        var delta=transform.position-last;last=transform.position;delta.y=0;
        if(!previewEnabled||motor==null||!motor.isGrounded||delta.sqrMagnitude>4f){distance=0;return;}
        distance+=delta.magnitude;if(distance<stride)return;distance%=Mathf.Max(.1f,stride);
        if(banks==null||bankIndex<0||bankIndex>=banks.Length)return;var clips=banks[bankIndex].clips;if(clips==null||clips.Length==0)return;
        int i=UnityEngine.Random.Range(0,clips.Length);if(clips.Length>1&&clips[i]==previous)i=(i+1)%clips.Length;
        previous=clips[i];if(previous!=null)player.PlayOneShot(previous);
    }
    void OnGUI(){
        if(GUI.Button(new Rect(12,300,280,44),previewEnabled?"Procedural footsteps ON":"Procedural footsteps OFF")){previewEnabled=!previewEnabled;distance=0;}
        if(banks!=null&&banks.Length>0&&GUI.Button(new Rect(12,348,280,44),"Manual surface: "+banks[bankIndex].name)){bankIndex=(bankIndex+1)%banks.Length;distance=0;}
    }
}
