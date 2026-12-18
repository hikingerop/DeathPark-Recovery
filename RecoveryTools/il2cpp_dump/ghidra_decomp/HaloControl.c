// Ghidra 11.4.2 decompilation of IL2CPP class HaloControl from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== HaloControl$$Start  @ VA 0xE46F04 (file offset 0xE42F04)
// il2cpp signature: void HaloControl__Start (HaloControl_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HaloControl__Start(HaloControl_o *__this,MethodInfo *method)

{
  UnityEngine_Light_o *__this_00;
  long lVar1;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  UnityEngine_Light_o *pUStack_28;
  
  if ((bRam000000000205a269 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Light>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a269 = 1;
  }
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
  method_00 = _Method_UnityEngine_Component_GetComponent<MeshRenderer>__;
  (__this->fields).halo = pUStack_28;
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
  __this_00 = (__this->fields).halo;
  if (__this_00 == (UnityEngine_Light_o *)0x0) goto LAB_00e4712c;
  UnityEngine_Light__set_range(__this_00,0.0,(MethodInfo *)0x0);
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
  if (**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) goto LAB_00e4712c;
  if (*(int *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18) == 0) {
LAB_00e47050:
    lVar1 = _SettingsManager_TypeInfo;
    (__this->fields)._delay = 2.5;
  }
  else {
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
    if (**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) goto LAB_00e4712c;
    lVar1 = _SettingsManager_TypeInfo;
    if (*(int *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18) == 1) goto LAB_00e47050;
  }
  if (*(int *)(lVar1 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
    if (*(int *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18) != 3) {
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
      if (**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) goto LAB_00e4712c;
      if (*(int *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18) != 4) {
        routine = HaloControl__HaloBlink(__this,(UnityEngine_MeshRenderer_o *)pUStack_28,method_00);
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      }
    }
    return;
  }
LAB_00e4712c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HaloControl$$HaloBlink  @ VA 0xE47130 (file offset 0xE43130)
// il2cpp signature: System_Collections_IEnumerator_o* HaloControl__HaloBlink (HaloControl_o* __this, UnityEngine_MeshRenderer_o* renderer, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
HaloControl__HaloBlink
          (HaloControl_o *__this,UnityEngine_MeshRenderer_o *renderer,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a26a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&HaloControl_<HaloBlink>d__8_TypeInfo);
    bRam000000000205a26a = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_HaloControl_<HaloBlink>d__8_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)renderer;
  __this_00[2].monitor = __this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== HaloControl.<HaloBlink>d__8$$.ctor  @ VA 0xE4719C (file offset 0xE4319C)
// il2cpp signature: void HaloControl__HaloBlink_d__8___ctor (HaloControl__HaloBlink_d__8_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HaloControl_<HaloBlink>d__8___ctor
               (HaloControl__HaloBlink_d__8_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== HaloControl$$.ctor  @ VA 0xE471C4 (file offset 0xE431C4)
// il2cpp signature: void HaloControl___ctor (HaloControl_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HaloControl___ctor(HaloControl_o *__this,MethodInfo *method)

{
  (__this->fields).flashSpeed = 0.04;
  (__this->fields).maxSize = 0.5;
  (__this->fields)._delay = 4.0;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== HaloControl.<HaloBlink>d__8$$System.IDisposable.Dispose  @ VA 0xE471E4 (file offset 0xE431E4)
// il2cpp signature: void HaloControl__HaloBlink_d__8__System_IDisposable_Dispose (HaloControl__HaloBlink_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HaloControl_<HaloBlink>d__8__System_IDisposable_Dispose
               (HaloControl__HaloBlink_d__8_o *__this,MethodInfo *method)

{
  return;
}



// ===== HaloControl.<HaloBlink>d__8$$MoveNext  @ VA 0xE471E8 (file offset 0xE431E8)
// il2cpp signature: bool HaloControl__HaloBlink_d__8__MoveNext (HaloControl__HaloBlink_d__8_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HaloControl_<HaloBlink>d__8__MoveNext(HaloControl__HaloBlink_d__8_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  UnityEngine_Light_o *pUVar3;
  UnityEngine_Renderer_o *__this_00;
  UnityEngine_WaitForSeconds_o *__this_01;
  int32_t iVar4;
  HaloControl_o *pHVar5;
  float fVar6;
  
  if ((bRam000000000205a26b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a26b = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pHVar5 = (__this->fields).__4__this;
  if (iVar1 < 2) {
    if (iVar1 == 0) {
LAB_00e472b0:
      (__this->fields).__1__state = -1;
    }
    else {
      if (iVar1 != 1) {
        return false;
      }
      (__this->fields).__1__state = -1;
      if (pHVar5 == (HaloControl_o *)0x0) goto LAB_00e473cc;
      if ((pHVar5->fields).flashingIn == false) goto LAB_00e472cc;
      pUVar3 = (pHVar5->fields).halo;
      if (pUVar3 == (UnityEngine_Light_o *)0x0) goto LAB_00e473cc;
      fVar6 = UnityEngine_Light__get_range(pUVar3,(MethodInfo *)0x0);
      if (fVar6 <= (pHVar5->fields).minSize) {
        fVar6 = (pHVar5->fields)._delay;
        __this_01 = (UnityEngine_WaitForSeconds_o *)
                    il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
        UnityEngine_WaitForSeconds___ctor(__this_01,fVar6,(MethodInfo *)0x0);
        iVar4 = 2;
        goto LAB_00e47384;
      }
      pUVar3 = (pHVar5->fields).halo;
      if (pUVar3 == (UnityEngine_Light_o *)0x0) goto LAB_00e473cc;
      fVar6 = UnityEngine_Light__get_range(pUVar3,(MethodInfo *)0x0);
      UnityEngine_Light__set_range(pUVar3,fVar6 + -0.025,(MethodInfo *)0x0);
      if ((pHVar5->fields).flashingIn == false) goto LAB_00e472cc;
    }
  }
  else {
    if (iVar1 != 2) {
      if (iVar1 != 3) {
        return false;
      }
      goto LAB_00e472b0;
    }
    (__this->fields).__1__state = -1;
    if (pHVar5 == (HaloControl_o *)0x0) goto LAB_00e473cc;
    (pHVar5->fields).flashingIn = false;
LAB_00e472cc:
    pUVar3 = (pHVar5->fields).halo;
    if (pUVar3 == (UnityEngine_Light_o *)0x0) goto LAB_00e473cc;
    fVar6 = UnityEngine_Light__get_range(pUVar3,(MethodInfo *)0x0);
    if ((pHVar5->fields).maxSize <= fVar6) {
      (pHVar5->fields).flashingIn = true;
    }
    else {
      pUVar3 = (pHVar5->fields).halo;
      if (pUVar3 == (UnityEngine_Light_o *)0x0) goto LAB_00e473cc;
      fVar6 = UnityEngine_Light__get_range(pUVar3,(MethodInfo *)0x0);
      UnityEngine_Light__set_range(pUVar3,fVar6 + 0.025,(MethodInfo *)0x0);
    }
  }
  __this_00 = (UnityEngine_Renderer_o *)(__this->fields).renderer;
  if (__this_00 != (UnityEngine_Renderer_o *)0x0) {
    bVar2 = UnityEngine_Renderer__get_enabled(__this_00,(MethodInfo *)0x0);
    if (bVar2) {
      if (pHVar5 == (HaloControl_o *)0x0) goto LAB_00e473cc;
      fVar6 = (pHVar5->fields).flashSpeed;
      __this_01 = (UnityEngine_WaitForSeconds_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(__this_01,fVar6,(MethodInfo *)0x0);
      iVar4 = 1;
    }
    else {
      if ((pHVar5 == (HaloControl_o *)0x0) ||
         (pUVar3 = (pHVar5->fields).halo, pUVar3 == (UnityEngine_Light_o *)0x0)) goto LAB_00e473cc;
      UnityEngine_Light__set_range(pUVar3,0.0,(MethodInfo *)0x0);
      __this_01 = (UnityEngine_WaitForSeconds_o *)0x0;
      iVar4 = 3;
    }
LAB_00e47384:
    (__this->fields).__2__current = (Il2CppObject *)__this_01;
    (__this->fields).__1__state = iVar4;
    return true;
  }
LAB_00e473cc:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HaloControl.<HaloBlink>d__8$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE473D0 (file offset 0xE433D0)
// il2cpp signature: Il2CppObject* HaloControl__HaloBlink_d__8__System_Collections_Generic_IEnumerator_System_Object__get_Current (HaloControl__HaloBlink_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HaloControl_<HaloBlink>d__8__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (HaloControl__HaloBlink_d__8_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== HaloControl.<HaloBlink>d__8$$System.Collections.IEnumerator.Reset  @ VA 0xE473D8 (file offset 0xE433D8)
// il2cpp signature: void HaloControl__HaloBlink_d__8__System_Collections_IEnumerator_Reset (HaloControl__HaloBlink_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HaloControl_<HaloBlink>d__8__System_Collections_IEnumerator_Reset
               (HaloControl__HaloBlink_d__8_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_HaloControl_<HaloBlink>d__8_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== HaloControl.<HaloBlink>d__8$$System.Collections.IEnumerator.get_Current  @ VA 0xE47410 (file offset 0xE43410)
// il2cpp signature: Il2CppObject* HaloControl__HaloBlink_d__8__System_Collections_IEnumerator_get_Current (HaloControl__HaloBlink_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HaloControl_<HaloBlink>d__8__System_Collections_IEnumerator_get_Current
          (HaloControl__HaloBlink_d__8_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


