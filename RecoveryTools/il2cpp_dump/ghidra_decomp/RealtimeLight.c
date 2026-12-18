// Ghidra 11.4.2 decompilation of IL2CPP class RealtimeLight from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== RealtimeLight$$Start  @ VA 0xE375C8 (file offset 0xE335C8)
// il2cpp signature: void RealtimeLight__Start (RealtimeLight_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RealtimeLight__Start(RealtimeLight_o *__this,MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  bool value;
  void *extraout_x1;
  void *extraout_x1_00;
  void *extraout_x1_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  UnityEngine_Behaviour_o *pUStack_28;
  void *pvVar2;
  
  if ((bRam000000000205a1a3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Light>__);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a1a3 = 1;
  }
  UVar3 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  pvVar2 = UVar3.monitor;
  if ((__this->fields).onlyHighQuality == false) {
    if (cRam000000000205a1e4 == '\0') {
      UVar3 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o)
              il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee06b8,pvVar2);
      cRam000000000205a1e4 = '\x01';
    }
    if (pUStack_28 == (UnityEngine_Behaviour_o *)0x0) goto LAB_00e376f0;
    value = **(char **)(_DAT_01ee06b8 + 0xb8) != '\0';
  }
  else {
    if (*(int *)&(_SettingsManager_TypeInfo->_2).field_0x1c == 0) {
      il2cpp_codegen_runtime_class_init();
      pvVar2 = extraout_x1;
    }
    if (cRam000000000205a0c9 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo,pvVar2);
      cRam000000000205a0c9 = '\x01';
      pvVar2 = extraout_x1_00;
    }
    if (*(int *)&(_SettingsManager_TypeInfo->_2).field_0x1c == 0) {
      il2cpp_codegen_runtime_class_init();
      pvVar2 = extraout_x1_01;
    }
    UVar1.monitor = pvVar2;
    UVar1.klass = _SettingsManager_TypeInfo;
    UVar3.monitor = pvVar2;
    UVar3.klass = _SettingsManager_TypeInfo;
                    /* WARNING: Load size is inaccurate */
    if ((*_SettingsManager_TypeInfo->static_fields == 0) ||
       (UVar3 = UVar1, pUStack_28 == (UnityEngine_Behaviour_o *)0x0)) {
LAB_00e376f0:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(UVar3.klass);
    }
    value = *(int *)(*_SettingsManager_TypeInfo->static_fields + 0x14) == 2;
  }
  UnityEngine_Behaviour__set_enabled(pUStack_28,value,(MethodInfo *)0x0);
  return;
}



// ===== RealtimeLight$$.ctor  @ VA 0xE376F4 (file offset 0xE336F4)
// il2cpp signature: void RealtimeLight___ctor (RealtimeLight_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RealtimeLight___ctor(RealtimeLight_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


