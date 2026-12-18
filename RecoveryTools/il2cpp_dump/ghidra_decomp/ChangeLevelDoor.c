// Ghidra 11.4.2 decompilation of IL2CPP class ChangeLevelDoor from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ChangeLevelDoor$$Unlock  @ VA 0xE2EFA0 (file offset 0xE2AFA0)
// il2cpp signature: void ChangeLevelDoor__Unlock (ChangeLevelDoor_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ChangeLevelDoor__Unlock(ChangeLevelDoor_o *__this,MethodInfo *method)

{
  bool bVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar2;
  UnityEngine_Object_o *pUStack_28;
  
  if ((bRam000000000205a13d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Door>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a13d = 1;
  }
  (__this->fields).Locked = false;
  UVar2 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,UVar2.monitor);
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    (pUStack_28,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Object__Destroy(pUStack_28,(MethodInfo *)0x0);
  }
  return;
}



// ===== ChangeLevelDoor$$.ctor  @ VA 0xE2F1B8 (file offset 0xE2B1B8)
// il2cpp signature: void ChangeLevelDoor___ctor (ChangeLevelDoor_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ChangeLevelDoor___ctor(ChangeLevelDoor_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


