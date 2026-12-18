// Ghidra 11.4.2 decompilation of IL2CPP class ParkFog from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ParkFog$$Start  @ VA 0xE273A4 (file offset 0xE233A4)
// il2cpp signature: void ParkFog__Start (ParkFog_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ParkFog__Start(ParkFog_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  UnityEngine_ParticleSystem_MainModule_Fields UStack_30;
  UnityEngine_ParticleSystem_o *pUStack_28;
  
  if ((bRam000000000205a0d4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<ParticleSystem>__);
    bRam000000000205a0d4 = 1;
    method = extraout_x1;
  }
  UStack_30.m_ParticleSystem = (UnityEngine_ParticleSystem_o *)0x0;
  if (cRam000000000205a1e0 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee06b8,method);
    cRam000000000205a1e0 = '\x01';
  }
  if (*(int *)(*(long *)(_DAT_01ee06b8 + 0xb8) + 4) == 0) {
    __this_00 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
      return;
    }
  }
  else {
    UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
              ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
    if (pUStack_28 != (UnityEngine_ParticleSystem_o *)0x0) {
      UStack_30.m_ParticleSystem =
           (UnityEngine_ParticleSystem_o *)
           UnityEngine_ParticleSystem__get_main(pUStack_28,(MethodInfo *)0x0);
      if (cRam000000000205a1e0 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee06b8);
        cRam000000000205a1e0 = '\x01';
      }
      UnityEngine_ParticleSystem_MainModule__set_maxParticles
                ((UnityEngine_ParticleSystem_MainModule_o)&UStack_30,
                 *(int32_t *)(*(long *)(_DAT_01ee06b8 + 0xb8) + 4),(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ParkFog$$.ctor  @ VA 0xE274AC (file offset 0xE234AC)
// il2cpp signature: void ParkFog___ctor (ParkFog_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ParkFog___ctor(ParkFog_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


