// Ghidra 11.4.2 decompilation of IL2CPP class BackgroundGradient from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== BackgroundGradient$$OnEnable  @ VA 0xE13214 (file offset 0xE0F214)
// il2cpp signature: void BackgroundGradient__OnEnable (BackgroundGradient_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BackgroundGradient__OnEnable(BackgroundGradient_o *__this,MethodInfo *method)

{
  bool bVar1;
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Coroutine_o *pUVar2;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_00;
  Coffee_UIExtensions_UIHsvModifier_o *x;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  Coffee_UIExtensions_UIHsvModifier_o *pCStack_28;
  
  if ((bRam0000000002059fdd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<UIHsvModifier>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam0000000002059fdd = 1;
    method = extraout_x1;
  }
  x = (__this->fields)._modifier;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar1 = UnityEngine_Object__op_Equality
                    ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  method_00 = extraout_x1_00;
  if (bVar1) {
    UVar3 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                      ((UnityEngine_Component_o *)__this,
                       (MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
    method_00 = (MethodInfo *)UVar3.monitor;
    (__this->fields)._modifier = pCStack_28;
  }
  routine = BackgroundGradient__Gradient(__this,method_00);
  pUVar2 = UnityEngine_MonoBehaviour__StartCoroutine
                     ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  (__this->fields)._gradient = pUVar2;
  return;
}



// ===== BackgroundGradient$$Gradient  @ VA 0xE132CC (file offset 0xE0F2CC)
// il2cpp signature: System_Collections_IEnumerator_o* BackgroundGradient__Gradient (BackgroundGradient_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
BackgroundGradient__Gradient(BackgroundGradient_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam0000000002059fdf & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&BackgroundGradient_<Gradient>d__5_TypeInfo);
    bRam0000000002059fdf = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_BackgroundGradient_<Gradient>d__5_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== BackgroundGradient$$OnDisable  @ VA 0xE1332C (file offset 0xE0F32C)
// il2cpp signature: void BackgroundGradient__OnDisable (BackgroundGradient_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BackgroundGradient__OnDisable(BackgroundGradient_o *__this,MethodInfo *method)

{
  Coffee_UIExtensions_UIHsvModifier_o *pCVar1;
  
  if ((bRam0000000002059fde & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbce8);
    bRam0000000002059fde = 1;
  }
  UnityEngine_MonoBehaviour__StopCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,(__this->fields)._gradient,(MethodInfo *)0x0);
  pCVar1 = (__this->fields)._modifier;
  if (pCVar1 != (Coffee_UIExtensions_UIHsvModifier_o *)0x0) {
    **(float **)(_DAT_01edbce8 + 0xb8) = (pCVar1->fields).m_Range;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BackgroundGradient.<Gradient>d__5$$.ctor  @ VA 0xE13398 (file offset 0xE0F398)
// il2cpp signature: void BackgroundGradient__Gradient_d__5___ctor (BackgroundGradient__Gradient_d__5_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BackgroundGradient_<Gradient>d__5___ctor
               (BackgroundGradient__Gradient_d__5_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== BackgroundGradient$$.ctor  @ VA 0xE133C0 (file offset 0xE0F3C0)
// il2cpp signature: void BackgroundGradient___ctor (BackgroundGradient_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BackgroundGradient___ctor(BackgroundGradient_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== BackgroundGradient.<Gradient>d__5$$System.IDisposable.Dispose  @ VA 0xE133C8 (file offset 0xE0F3C8)
// il2cpp signature: void BackgroundGradient__Gradient_d__5__System_IDisposable_Dispose (BackgroundGradient__Gradient_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BackgroundGradient_<Gradient>d__5__System_IDisposable_Dispose
               (BackgroundGradient__Gradient_d__5_o *__this,MethodInfo *method)

{
  return;
}



// ===== BackgroundGradient.<Gradient>d__5$$MoveNext  @ VA 0xE133CC (file offset 0xE0F3CC)
// il2cpp signature: bool BackgroundGradient__Gradient_d__5__MoveNext (BackgroundGradient__Gradient_d__5_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool BackgroundGradient_<Gradient>d__5__MoveNext
               (BackgroundGradient__Gradient_d__5_o *__this,MethodInfo *method)

{
  int iVar1;
  Coffee_UIExtensions_UIHsvModifier_o *pCVar2;
  UnityEngine_WaitForSecondsRealtime_o *__this_00;
  BackgroundGradient_o *pBVar3;
  float fVar4;
  
  if ((bRam0000000002059fe0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbce8);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam0000000002059fe0 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pBVar3 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if (pBVar3 == (BackgroundGradient_o *)0x0) goto LAB_00e134a0;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    (__this->fields)._speed_5__2 = 0.15;
    if ((pBVar3 == (BackgroundGradient_o *)0x0) ||
       (pCVar2 = (pBVar3->fields)._modifier, pCVar2 == (Coffee_UIExtensions_UIHsvModifier_o *)0x0))
    goto LAB_00e134a0;
    Coffee_UIExtensions_UIHsvModifier__set_hue
              (pCVar2,**(float **)(_DAT_01edbce8 + 0xb8),(MethodInfo *)0x0);
  }
  pCVar2 = (pBVar3->fields)._modifier;
  while (pCVar2 != (Coffee_UIExtensions_UIHsvModifier_o *)0x0) {
    fVar4 = (pCVar2->fields).m_Range;
    if (fVar4 < 0.49) {
      Coffee_UIExtensions_UIHsvModifier__set_hue(pCVar2,fVar4 + 0.01,(MethodInfo *)0x0);
      fVar4 = (__this->fields)._speed_5__2;
      __this_00 = (UnityEngine_WaitForSecondsRealtime_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
      UnityEngine_WaitForSecondsRealtime___ctor(__this_00,fVar4,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_00;
      (__this->fields).__1__state = 1;
      return true;
    }
    Coffee_UIExtensions_UIHsvModifier__set_hue(pCVar2,-0.5,(MethodInfo *)0x0);
    pCVar2 = (pBVar3->fields)._modifier;
  }
LAB_00e134a0:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BackgroundGradient.<Gradient>d__5$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE134F8 (file offset 0xE0F4F8)
// il2cpp signature: Il2CppObject* BackgroundGradient__Gradient_d__5__System_Collections_Generic_IEnumerator_System_Object__get_Current (BackgroundGradient__Gradient_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
BackgroundGradient_<Gradient>d__5__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (BackgroundGradient__Gradient_d__5_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== BackgroundGradient.<Gradient>d__5$$System.Collections.IEnumerator.Reset  @ VA 0xE13500 (file offset 0xE0F500)
// il2cpp signature: void BackgroundGradient__Gradient_d__5__System_Collections_IEnumerator_Reset (BackgroundGradient__Gradient_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BackgroundGradient_<Gradient>d__5__System_Collections_IEnumerator_Reset
               (BackgroundGradient__Gradient_d__5_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_BackgroundGradient_<Gradient>d__5_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== BackgroundGradient.<Gradient>d__5$$System.Collections.IEnumerator.get_Current  @ VA 0xE13538 (file offset 0xE0F538)
// il2cpp signature: Il2CppObject* BackgroundGradient__Gradient_d__5__System_Collections_IEnumerator_get_Current (BackgroundGradient__Gradient_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
BackgroundGradient_<Gradient>d__5__System_Collections_IEnumerator_get_Current
          (BackgroundGradient__Gradient_d__5_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


