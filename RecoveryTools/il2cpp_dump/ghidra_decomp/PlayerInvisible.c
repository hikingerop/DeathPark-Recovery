// Ghidra 11.4.2 decompilation of IL2CPP class PlayerInvisible from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== PlayerInvisible$$OnTriggerEnter  @ VA 0xE3BA5C (file offset 0xE37A5C)
// il2cpp signature: void PlayerInvisible__OnTriggerEnter (PlayerInvisible_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerInvisible__OnTriggerEnter
               (PlayerInvisible_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  System_Threading_CancellationTokenSource_o *pSVar2;
  System_Threading_SparselyPopulatedArray_CancellationCallbackInfo__array *__this_00;
  PlayerInvisible_o *pPStack_18;
  
  if ((bRam000000000205a1d3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<SoundSphere>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7407);
    __this = (PlayerInvisible_o *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a1d3 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    __this = (PlayerInvisible_o *)
             Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (((__this != (PlayerInvisible_o *)0x0) &&
        (pSVar2 = __this[1].fields.super.m_CancellationTokenSource,
        pSVar2 != (System_Threading_CancellationTokenSource_o *)0x0)) &&
       (__this_00 = (pSVar2->fields)._registeredCallbacksLists,
       __this_00 != (System_Threading_SparselyPopulatedArray_CancellationCallbackInfo__array *)0x0))
    {
      UnityEngine_Component__set_tag
                ((UnityEngine_Component_o *)__this_00,_StringLiteral_7407,(MethodInfo *)0x0);
      UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
                ((UnityEngine_Component_o *)__this_00,(MethodInfo_F0B99C *)&stack0xffffffffffffffe8)
      ;
      __this = pPStack_18;
      if (pPStack_18 != (PlayerInvisible_o *)0x0) {
        UnityEngine_Behaviour__set_enabled
                  ((UnityEngine_Behaviour_o *)pPStack_18,false,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== PlayerInvisible$$OnTriggerExit  @ VA 0xE3BB4C (file offset 0xE37B4C)
// il2cpp signature: void PlayerInvisible__OnTriggerExit (PlayerInvisible_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerInvisible__OnTriggerExit
               (PlayerInvisible_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  System_Threading_CancellationTokenSource_o *pSVar2;
  System_Threading_SparselyPopulatedArray_CancellationCallbackInfo__array *__this_00;
  PlayerInvisible_o *pPStack_18;
  
  if ((bRam000000000205a1d4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<SoundSphere>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7407);
    __this = (PlayerInvisible_o *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a1d4 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7407,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    __this = (PlayerInvisible_o *)
             Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (((__this != (PlayerInvisible_o *)0x0) &&
        (pSVar2 = __this[1].fields.super.m_CancellationTokenSource,
        pSVar2 != (System_Threading_CancellationTokenSource_o *)0x0)) &&
       (__this_00 = (pSVar2->fields)._registeredCallbacksLists,
       __this_00 != (System_Threading_SparselyPopulatedArray_CancellationCallbackInfo__array *)0x0))
    {
      UnityEngine_Component__set_tag
                ((UnityEngine_Component_o *)__this_00,_StringLiteral_7405,(MethodInfo *)0x0);
      UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
                ((UnityEngine_Component_o *)__this_00,(MethodInfo_F0B99C *)&stack0xffffffffffffffe8)
      ;
      __this = pPStack_18;
      if (pPStack_18 != (PlayerInvisible_o *)0x0) {
        UnityEngine_Behaviour__set_enabled
                  ((UnityEngine_Behaviour_o *)pPStack_18,true,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== PlayerInvisible$$.ctor  @ VA 0xE3BC3C (file offset 0xE37C3C)
// il2cpp signature: void PlayerInvisible___ctor (PlayerInvisible_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerInvisible___ctor(PlayerInvisible_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


