#if UNITY_EDITOR
using System;
using UnityEngine;
namespace ParkProject.EditorTools {
    // Preserve original shader identity: Unity built-ins by name, and the game's own shaders (Mobile/DiffuseX,
    // EG/Diffuse, EG/Diffuse Color, EG/Cutout, EG/Normal Specular, EG/Specular) by the shaders restored from the
    // APK in Assets/ParkProject/Shaders/Original (Stage37.1; the Stage30.7/Stage34 approximations are no longer used).
    public static class ParkStage370MaterialPolicy {
        public static string Candidate(string original) {
            switch(original) {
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
