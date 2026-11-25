#if UNITY_EDITOR
using System;
using UnityEngine;
namespace ParkProject.EditorTools {
    // Preserve original built-in shader identity where Unity offers the same name.
    // EG variants remain source-informed approximations, not recovered ShaderLab.
    public static class ParkStage370MaterialPolicy {
        public static string Candidate(string original) {
            switch(original) {
                case "EG/Normal Specular": return "ParkProject/Stage34/EGNormalSpecularApprox";
                case "EG/Diffuse": case "EG/Diffuse Color": case "EG/Cutout": case "Mobile/DiffuseX":
                    return "ParkProject/Stage307/SourceInformedDiffuse";
                case "": case null: return "Standard";
                default: return original;
            }
        }
        public static void ApplyStandardMode(Material material,string original,int mode) {
            if(original!="Standard" && original!="Standard (Specular setup)")return;
            if(mode<0||mode>3)return;
            // Respect serialized blend floats and queue. Only reconstruct the matching RenderType tag.
            material.SetOverrideTag("RenderType",mode==1?"TransparentCutout":mode>=2?"Transparent":"Opaque");
        }
    }
}
#endif
