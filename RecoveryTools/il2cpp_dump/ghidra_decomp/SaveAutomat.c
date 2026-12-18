// Ghidra 11.4.2 decompilation of IL2CPP class SaveAutomat from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== SaveAutomat$$get_SavePoint  @ VA 0xE34898 (file offset 0xE30898)
// il2cpp signature: int32_t SaveAutomat__get_SavePoint (SaveAutomat_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t SaveAutomat__get_SavePoint(SaveAutomat_o *__this,MethodInfo *method)

{
  return (__this->fields)._SavePoint_k__BackingField;
}



// ===== SaveAutomat$$set_SavePoint  @ VA 0xE348A0 (file offset 0xE308A0)
// il2cpp signature: void SaveAutomat__set_SavePoint (SaveAutomat_o* __this, int32_t value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveAutomat__set_SavePoint(SaveAutomat_o *__this,int32_t value,MethodInfo *method)

{
  (__this->fields)._SavePoint_k__BackingField = value;
  return;
}



// ===== SaveAutomat$$Start  @ VA 0xE348A8 (file offset 0xE308A8)
// il2cpp signature: void SaveAutomat__Start (SaveAutomat_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveAutomat__Start(SaveAutomat_o *__this,MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  Il2CppMethodPointer pIStack_28;
  
  if ((bRam000000000205a185 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<PlayerLevelStart>__);
    bRam000000000205a185 = 1;
  }
  UVar1 = UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B99C *)&stack0xffffffffffffffd8
                    );
  if (pIStack_28 != (Il2CppMethodPointer)0x0) {
    (__this->fields)._SavePoint_k__BackingField = *(int32_t *)(pIStack_28 + 0x20);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(UVar1.klass,UVar1.monitor);
}



// ===== SaveAutomat$$.ctor  @ VA 0xE34914 (file offset 0xE30914)
// il2cpp signature: void SaveAutomat___ctor (SaveAutomat_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveAutomat___ctor(SaveAutomat_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


