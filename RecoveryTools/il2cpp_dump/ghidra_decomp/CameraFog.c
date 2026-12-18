// Ghidra 11.4.2 decompilation of IL2CPP class CameraFog from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== CameraFog$$Start  @ VA 0xE1BFF0 (file offset 0xE17FF0)
// il2cpp signature: void CameraFog__Start (CameraFog_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraFog__Start(CameraFog_o *__this,MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  UnityEngine_Color_o value;
  UnityEngine_Camera_o *pUStack_28;
  
  if ((bRam000000000205a031 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Camera>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a031 = 1;
  }
  UVar1 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  __this_00 = UVar1.klass;
  if (pUStack_28 != (UnityEngine_Camera_o *)0x0) {
    UnityEngine_Camera__set_clearFlags(pUStack_28,2,(MethodInfo *)0x0);
    if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a0c9 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
      cRam000000000205a0c9 = '\x01';
    }
    if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                **(undefined8 **)(_SettingsManager_TypeInfo + 0xb8);
    if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
      value = SettingsManager__get_FogColor((SettingsManager_o *)__this_00,(MethodInfo *)0x0);
      UnityEngine_Camera__set_backgroundColor(pUStack_28,value,(MethodInfo *)0x0);
      if (cRam000000000205a0d1 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee06b8);
        cRam000000000205a0d1 = '\x01';
      }
      UnityEngine_Camera__set_farClipPlane
                (pUStack_28,*(float *)(*(long *)(_DAT_01ee06b8 + 0xb8) + 8),(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this_00);
}



// ===== CameraFog$$.ctor  @ VA 0xE1C11C (file offset 0xE1811C)
// il2cpp signature: void CameraFog___ctor (CameraFog_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraFog___ctor(CameraFog_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


