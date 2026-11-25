using UnityEngine;
// Opt-in source-component experiment. Never combines the previous merged catalog with the new lights.
public sealed class ParkStage310Lights : MonoBehaviour
{
    public ParkLightBudget baseline;
    public Light[] candidates;
    public Transform viewer;
    [Range(1,16)] public int maxActive=8;
    public bool useSourceComponents;
    public bool enableSourceShadows;
    public LightShadows[] savedShadows;
    readonly int[] selected=new int[16];
    float next;
    void Start(){Apply();}
    void Update(){if(Input.GetKeyDown(KeyCode.F8)){useSourceComponents=!useSourceComponents;Apply();} if(Time.unscaledTime>=next){next=Time.unscaledTime+.3f;Apply();}}
    public void Apply(){
        if(baseline!=null){ if(useSourceComponents){baseline.SetRecoveryLighting(false);baseline.enabled=false;} else if(!baseline.enabled){baseline.enabled=true;baseline.SetRecoveryLighting(true);} }
        if(candidates==null)return;
        int n=0;int limit=Mathf.Clamp(maxActive,1,selected.Length);
        if(useSourceComponents&&viewer!=null){
            for(int k=0;k<limit;k++){
                int best=-1;float score=float.PositiveInfinity;
                for(int i=0;i<candidates.Length;i++){
                    var l=candidates[i];if(l==null)continue;bool used=false;for(int j=0;j<n;j++)if(selected[j]==i){used=true;break;}if(used)continue;
                    float s=l.type==LightType.Directional?-1f:(l.transform.position-viewer.position).sqrMagnitude;
                    if(s<score){best=i;score=s;}
                }
                if(best<0)break;selected[n++]=best;
            }
        }
        for(int i=0;i<candidates.Length;i++){
            var l=candidates[i];if(l==null)continue;bool on=false;for(int j=0;j<n;j++)if(selected[j]==i){on=true;break;}
            l.enabled=on;l.shadows=on&&enableSourceShadows&&savedShadows!=null&&i<savedShadows.Length?savedShadows[i]:LightShadows.None;
        }
    }
    void OnGUI(){if(GUI.Button(new Rect(12,108,280,44),useSourceComponents?"Source lights ON [F8]":"Source lights OFF [F8]")){useSourceComponents=!useSourceComponents;Apply();}}
}
