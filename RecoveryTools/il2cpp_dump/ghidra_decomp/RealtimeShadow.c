// Ghidra 11.4.2 decompilation of IL2CPP class RealtimeShadow from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== RealtimeShadow$$Start  @ VA 0xE376FC (file offset 0xE336FC)
// il2cpp signature: void RealtimeShadow__Start (RealtimeShadow_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RealtimeShadow__Start(RealtimeShadow_o *__this,MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  UnityEngine_Light_o *pUStack_28;
  
  if ((bRam000000000205a1a4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Light>__);
    bRam000000000205a1a4 = 1;
  }
  UVar1 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  if (cRam000000000205a1e5 == '\0') {
    UVar1 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o)
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee06b8,UVar1.monitor);
    cRam000000000205a1e5 = '\x01';
  }
  if (pUStack_28 != (UnityEngine_Light_o *)0x0) {
    UnityEngine_Light__set_shadows
              (pUStack_28,(uint)*(byte *)(*(long *)(_DAT_01ee06b8 + 0xb8) + 1),(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(UVar1.klass);
}



// ===== RealtimeShadow$$.ctor  @ VA 0xE377A0 (file offset 0xE337A0)
// il2cpp signature: void RealtimeShadow___ctor (RealtimeShadow_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void RealtimeShadow___ctor(RealtimeShadow_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


