// Ghidra 11.4.2 decompilation of IL2CPP class FlashlightOff from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== FlashlightOff$$OnTriggerStay  @ VA 0xE43484 (file offset 0xE3F484)
// il2cpp signature: void FlashlightOff__OnTriggerStay (FlashlightOff_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FlashlightOff__OnTriggerStay
               (FlashlightOff_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  System_Threading_CancellationTokenSource_o *pSVar2;
  System_Threading_SparselyPopulatedArray_CancellationCallbackInfo__array *__this_00;
  System_Threading_CancellationTokenSource_c *__this_01;
  
  if ((bRam000000000205a240 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    __this = (FlashlightOff_o *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a240 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    __this = (FlashlightOff_o *)
             Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (((__this != (FlashlightOff_o *)0x0) &&
        (pSVar2 = __this[1].fields.super.m_CancellationTokenSource,
        pSVar2 != (System_Threading_CancellationTokenSource_o *)0x0)) &&
       (__this_00 = (pSVar2->fields)._registeredCallbacksLists,
       __this_00 != (System_Threading_SparselyPopulatedArray_CancellationCallbackInfo__array *)0x0))
    {
      bVar1 = Player__HaveFlashlight((Player_o *)__this_00,(MethodInfo *)0x0);
      if (!bVar1) {
        return;
      }
      if (*(char *)((long)__this_00->m_Items + 0x93) == '\0') {
        return;
      }
      if (*(int *)((long)&_DAT_01edd5a0[7].klass + 4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)((long)&_DAT_01edd5a0[7].klass + 4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      __this_01 = (_DAT_01edd5a0[5].fields.super.m_CancellationTokenSource)->klass;
      __this = _DAT_01edd5a0;
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        __this = (FlashlightOff_o *)il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
      }
      if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) &&
         (__this_01 != (System_Threading_CancellationTokenSource_c *)0x0)) {
        EventManager__SendEvent
                  ((EventManager_o *)__this_01,
                   *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x68),(MethodInfo *)0x0
                  );
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== FlashlightOff$$.ctor  @ VA 0xE435E4 (file offset 0xE3F5E4)
// il2cpp signature: void FlashlightOff___ctor (FlashlightOff_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void FlashlightOff___ctor(FlashlightOff_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


