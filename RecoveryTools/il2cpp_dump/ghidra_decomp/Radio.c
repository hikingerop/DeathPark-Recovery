// Ghidra 11.4.2 decompilation of IL2CPP class Radio from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Radio$$Start  @ VA 0xE87168 (file offset 0xE83168)
// il2cpp signature: void Radio__Start (Radio_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Radio__Start(Radio_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  UnityEngine_AudioSource_o *pUStack_28;
  
  if ((bRam000000000205a4f0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<AudioSource>__);
    bRam000000000205a4f0 = 1;
  }
  UVar1 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  (__this->fields)._audioSource = pUStack_28;
  routine = Radio__RadioPlay(__this,(MethodInfo *)UVar1.monitor);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== Radio$$RadioPlay  @ VA 0xE871E0 (file offset 0xE831E0)
// il2cpp signature: System_Collections_IEnumerator_o* Radio__RadioPlay (Radio_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * Radio__RadioPlay(Radio_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a4f1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Radio_<RadioPlay>d__6_TypeInfo);
    bRam000000000205a4f1 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_Radio_<RadioPlay>d__6_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Radio.<RadioPlay>d__6$$.ctor  @ VA 0xE87240 (file offset 0xE83240)
// il2cpp signature: void Radio__RadioPlay_d__6___ctor (Radio__RadioPlay_d__6_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Radio_<RadioPlay>d__6___ctor
               (Radio__RadioPlay_d__6_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Radio$$.ctor  @ VA 0xE87268 (file offset 0xE83268)
// il2cpp signature: void Radio___ctor (Radio_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Radio___ctor(Radio_o *__this,MethodInfo *method)

{
  (__this->fields).radioIsActive = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Radio.<RadioPlay>d__6$$System.IDisposable.Dispose  @ VA 0xE87278 (file offset 0xE83278)
// il2cpp signature: void Radio__RadioPlay_d__6__System_IDisposable_Dispose (Radio__RadioPlay_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Radio_<RadioPlay>d__6__System_IDisposable_Dispose
               (Radio__RadioPlay_d__6_o *__this,MethodInfo *method)

{
  return;
}



// ===== Radio.<RadioPlay>d__6$$MoveNext  @ VA 0xE8727C (file offset 0xE8327C)
// il2cpp signature: bool Radio__RadioPlay_d__6__MoveNext (Radio__RadioPlay_d__6_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Radio_<RadioPlay>d__6__MoveNext(Radio__RadioPlay_d__6_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  uint uVar3;
  UnityEngine_WaitForSeconds_o *__this_00;
  MethodInfo *extraout_x1;
  int32_t iVar4;
  UnityEngine_Object_o *x;
  UnityEngine_AudioSource_o *pUVar5;
  Radio_o *pRVar6;
  UnityEngine_AudioClip_array *pUVar7;
  float seconds;
  
  if ((bRam000000000205a4f2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a4f2 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  pRVar6 = (__this->fields).__4__this;
  if (iVar1 == 2) {
LAB_00e872d8:
    (__this->fields).__1__state = -1;
    if (pRVar6 == (Radio_o *)0x0) {
LAB_00e873e0:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if ((pRVar6->fields).radioIsActive != false) {
      seconds = UnityEngine_Random__Range
                          ((pRVar6->fields).minPause,(pRVar6->fields).maxPause,(MethodInfo *)0x0);
      __this_00 = (UnityEngine_WaitForSeconds_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(__this_00,seconds,(MethodInfo *)0x0);
      iVar4 = 1;
      goto LAB_00e873b8;
    }
  }
  else {
    if (iVar1 != 1) {
      if (iVar1 != 0) {
        return false;
      }
      goto LAB_00e872d8;
    }
    (__this->fields).__1__state = -1;
    if (pRVar6 == (Radio_o *)0x0) goto LAB_00e873e0;
    x = (UnityEngine_Object_o *)(pRVar6->fields)._audioSource;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
    }
    bVar2 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if (bVar2) {
      pUVar7 = (pRVar6->fields).radioSongs;
      if (pUVar7 == (UnityEngine_AudioClip_array *)0x0) goto LAB_00e873e0;
      pUVar5 = (pRVar6->fields)._audioSource;
      uVar3 = UnityEngine_Random__Range(0,(int32_t)pUVar7->max_length,(MethodInfo *)0x0);
      if ((uint)pUVar7->max_length <= uVar3) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      if (pUVar5 == (UnityEngine_AudioSource_o *)0x0) goto LAB_00e873e0;
      UnityEngine_AudioSource__set_clip(pUVar5,pUVar7->m_Items[(int)uVar3],(MethodInfo *)0x0);
      pUVar5 = (pRVar6->fields)._audioSource;
      if (pUVar5 == (UnityEngine_AudioSource_o *)0x0) goto LAB_00e873e0;
      UnityEngine_AudioSource__Play(pUVar5,(MethodInfo *)0x0);
    }
  }
  __this_00 = (UnityEngine_WaitForSeconds_o *)0x0;
  iVar4 = 2;
LAB_00e873b8:
  (__this->fields).__2__current = (Il2CppObject *)__this_00;
  (__this->fields).__1__state = iVar4;
  return true;
}



// ===== Radio.<RadioPlay>d__6$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE873E8 (file offset 0xE833E8)
// il2cpp signature: Il2CppObject* Radio__RadioPlay_d__6__System_Collections_Generic_IEnumerator_System_Object__get_Current (Radio__RadioPlay_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Radio_<RadioPlay>d__6__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Radio__RadioPlay_d__6_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Radio.<RadioPlay>d__6$$System.Collections.IEnumerator.Reset  @ VA 0xE873F0 (file offset 0xE833F0)
// il2cpp signature: void Radio__RadioPlay_d__6__System_Collections_IEnumerator_Reset (Radio__RadioPlay_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Radio_<RadioPlay>d__6__System_Collections_IEnumerator_Reset
               (Radio__RadioPlay_d__6_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_Radio_<RadioPlay>d__6_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Radio.<RadioPlay>d__6$$System.Collections.IEnumerator.get_Current  @ VA 0xE87428 (file offset 0xE83428)
// il2cpp signature: Il2CppObject* Radio__RadioPlay_d__6__System_Collections_IEnumerator_get_Current (Radio__RadioPlay_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Radio_<RadioPlay>d__6__System_Collections_IEnumerator_get_Current
          (Radio__RadioPlay_d__6_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


