using UnityEngine;
namespace ParkProject.Recovery370 {
    // RECONSTRUCTED inspection controller only, not the original gameplay implementation.
    [RequireComponent(typeof(CharacterController))]
    public sealed class Stage370WalkPreview : MonoBehaviour {
        public Camera viewCamera;
        public Transform[] markers;
        public string[] labels;
        public float walkSpeed=2.5f,runSpeed=4.0f,lookSensitivity=2.0f;
        CharacterController motor;
        float vertical,pitch;
        int current,moveFinger=-1,lookFinger=-1;
        Vector2 moveOrigin;
        void Awake(){motor=GetComponent<CharacterController>();ResetAt(0);}
        public void ResetAt(int index){
            if(markers==null||markers.Length==0)return;
            current=(index+markers.Length)%markers.Length;
            motor.enabled=false;
            transform.SetPositionAndRotation(markers[current].position+Vector3.up*0.10f,Quaternion.Euler(0,markers[current].eulerAngles.y,0));
            motor.enabled=true;vertical=0;pitch=0;
            if(viewCamera)viewCamera.transform.localRotation=Quaternion.identity;
        }
        void Update(){
            if(!motor||!viewCamera)return;
            if(Input.GetKeyDown(KeyCode.R))ResetAt(current);
            if(Input.GetKeyDown(KeyCode.Tab))ResetAt(current+1);
            Vector2 move=new Vector2((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),(Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0));
            Vector2 look=Input.GetMouseButton(1)?new Vector2(Input.GetAxisRaw("Mouse X"),Input.GetAxisRaw("Mouse Y"))*lookSensitivity:Vector2.zero;
            foreach(var t in Input.touches){
                if(t.phase==TouchPhase.Began){if(t.position.x<Screen.width*0.5f&&moveFinger<0){moveFinger=t.fingerId;moveOrigin=t.position;}else if(t.position.x>=Screen.width*0.5f&&lookFinger<0)lookFinger=t.fingerId;}
                if(t.fingerId==moveFinger){if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)moveFinger=-1;else move=Vector2.ClampMagnitude((t.position-moveOrigin)/Mathf.Max(80,Screen.height*0.15f),1);}
                if(t.fingerId==lookFinger){if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)lookFinger=-1;else if(t.phase==TouchPhase.Moved)look+=t.deltaPosition*0.15f;}
            }
            transform.Rotate(0,look.x,0);pitch=Mathf.Clamp(pitch-look.y,-80,80);viewCamera.transform.localRotation=Quaternion.Euler(pitch,0,0);
            Vector3 velocity=transform.TransformDirection(new Vector3(move.x,0,move.y).normalized)*(Input.GetKey(KeyCode.LeftShift)?runSpeed:walkSpeed);
            vertical=motor.isGrounded?-1:Mathf.Max(-25,vertical-9.81f*Time.deltaTime);velocity.y=vertical;
            motor.Move(velocity*Time.deltaTime);
            if(markers!=null&&markers.Length>0&&transform.position.y<markers[current].position.y-30)ResetAt(current);
        }
        void OnGUI(){
            GUILayout.BeginArea(new Rect(12,12,Mathf.Min(Screen.width-24,510),144),GUI.skin.box);
            GUILayout.Label("RECONSTRUCTED MAP INSPECTION — not story mode");
            GUILayout.Label("WASD / right mouse / Shift; mobile: left/right drag");
            if(labels!=null&&current<labels.Length)GUILayout.Label("Spawn: "+labels[current]);
            GUILayout.BeginHorizontal();if(GUILayout.Button("Reset (R)"))ResetAt(current);if(GUILayout.Button("Next spawn (Tab)"))ResetAt(current+1);GUILayout.EndHorizontal();GUILayout.EndArea();
        }
    }
}
