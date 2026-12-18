// Ghidra 11.4.2 decompilation of IL2CPP class DoorKnock from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== DoorKnock$$Start  @ VA 0xE15688 (file offset 0xE11688)
// il2cpp signature: void DoorKnock__Start (DoorKnock_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorKnock__Start(DoorKnock_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  long lVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar2;
  UnityEngine_AudioSource_o *pUStack_28;
  
  if ((bRam0000000002059ff4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<AudioSource>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam0000000002059ff4 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0ca == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a0ca = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
  }
  if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
     (lVar1 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar1 != 0)) {
    if (*(char *)(lVar1 + 0x1c) == '\0') {
      UVar2 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                        ((UnityEngine_Component_o *)__this,
                         (MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
      (__this->fields)._audio = pUStack_28;
      routine = DoorKnock__SettingsKnocksSession(__this,(MethodInfo *)UVar2.monitor);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== DoorKnock$$SettingsKnocksSession  @ VA 0xE15778 (file offset 0xE11778)
// il2cpp signature: System_Collections_IEnumerator_o* DoorKnock__SettingsKnocksSession (DoorKnock_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
DoorKnock__SettingsKnocksSession(DoorKnock_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam0000000002059ff5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DoorKnock_<SettingsKnocksSession>d__14_TypeInfo);
    bRam0000000002059ff5 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_DoorKnock_<SettingsKnocksSession>d__14_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== DoorKnock.<SettingsKnocksSession>d__14$$.ctor  @ VA 0xE157D8 (file offset 0xE117D8)
// il2cpp signature: void DoorKnock__SettingsKnocksSession_d__14___ctor (DoorKnock__SettingsKnocksSession_d__14_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorKnock_<SettingsKnocksSession>d__14___ctor
               (DoorKnock__SettingsKnocksSession_d__14_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== DoorKnock$$KnockSession  @ VA 0xE15800 (file offset 0xE11800)
// il2cpp signature: System_Collections_IEnumerator_o* DoorKnock__KnockSession (DoorKnock_o* __this, int32_t knockCount, float pauseSession, float pauseKnock, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
DoorKnock__KnockSession
          (DoorKnock_o *__this,int32_t knockCount,float pauseSession,float pauseKnock,
          MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam0000000002059ff6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DoorKnock_<KnockSession>d__15_TypeInfo);
    bRam0000000002059ff6 = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_DoorKnock_<KnockSession>d__15_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  *(int32_t *)((long)&__this_00[2].monitor + 4) = knockCount;
  *(float *)&__this_00[3].klass = pauseSession;
  *(float *)&__this_00[2].monitor = pauseKnock;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== DoorKnock.<KnockSession>d__15$$.ctor  @ VA 0xE15888 (file offset 0xE11888)
// il2cpp signature: void DoorKnock__KnockSession_d__15___ctor (DoorKnock__KnockSession_d__15_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorKnock_<KnockSession>d__15___ctor
               (DoorKnock__KnockSession_d__15_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== DoorKnock$$.ctor  @ VA 0xE158B0 (file offset 0xE118B0)
// il2cpp signature: void DoorKnock___ctor (DoorKnock_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorKnock___ctor(DoorKnock_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== DoorKnock.<KnockSession>d__15$$System.IDisposable.Dispose  @ VA 0xE158B8 (file offset 0xE118B8)
// il2cpp signature: void DoorKnock__KnockSession_d__15__System_IDisposable_Dispose (DoorKnock__KnockSession_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorKnock_<KnockSession>d__15__System_IDisposable_Dispose
               (DoorKnock__KnockSession_d__15_o *__this,MethodInfo *method)

{
  return;
}



// ===== DoorKnock.<KnockSession>d__15$$MoveNext  @ VA 0xE158BC (file offset 0xE118BC)
// il2cpp signature: bool DoorKnock__KnockSession_d__15__MoveNext (DoorKnock__KnockSession_d__15_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool DoorKnock_<KnockSession>d__15__MoveNext
               (DoorKnock__KnockSession_d__15_o *__this,MethodInfo *method)

{
  int iVar1;
  uint uVar2;
  undefined8 uVar3;
  bool bVar4;
  int32_t iVar5;
  UnityEngine_Material_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Behaviour_o *__this_01;
  UnityEngine_WaitForSeconds_o *pUVar6;
  MethodInfo *extraout_x1;
  UnityEngine_AudioClip_array *pUVar7;
  DoorKnock_o *__this_02;
  UnityEngine_AudioSource_o *pUVar8;
  float fVar9;
  
  if ((bRam0000000002059ff7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_11133);
    bRam0000000002059ff7 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_02 = (__this->fields).__4__this;
  if (iVar1 < 2) {
    if (iVar1 == 0) {
      (__this->fields).__1__state = -1;
      if ((__this_02 != (DoorKnock_o *)0x0) &&
         (__this_01 = (UnityEngine_Behaviour_o *)(__this_02->fields)._audio,
         __this_01 != (UnityEngine_Behaviour_o *)0x0)) {
        bVar4 = UnityEngine_Behaviour__get_enabled(__this_01,(MethodInfo *)0x0);
        if (!bVar4) {
          return false;
        }
        pUVar6 = (UnityEngine_WaitForSeconds_o *)
                 il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
        UnityEngine_WaitForSeconds___ctor(pUVar6,1.5,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)pUVar6;
        (__this->fields).__1__state = 1;
        return true;
      }
      goto LAB_00e15af0;
    }
    if (iVar1 != 1) {
      return false;
    }
    (__this->fields).__1__state = -1;
    __this_00 = UnityEngine_RenderSettings__get_skybox((MethodInfo *)0x0);
    if (__this_00 == (UnityEngine_Material_o *)0x0) goto LAB_00e15af0;
    UnityEngine_Material__SetFloat(__this_00,_StringLiteral_11133,0.0,(MethodInfo *)0x0);
    iVar5 = 0;
    (__this->fields)._count_5__2 = 0;
  }
  else {
    if (iVar1 != 2) {
      if (iVar1 != 3) {
        return false;
      }
      (__this->fields).__1__state = -1;
      if (__this_02 != (DoorKnock_o *)0x0) {
        routine = DoorKnock__SettingsKnocksSession(__this_02,method);
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this_02,routine,(MethodInfo *)0x0);
        return false;
      }
      goto LAB_00e15af0;
    }
    iVar5 = (__this->fields)._count_5__2;
    (__this->fields).__1__state = -1;
  }
  if (iVar5 <= (__this->fields).knockCount) {
    if ((__this_02 != (DoorKnock_o *)0x0) &&
       (pUVar7 = (__this_02->fields).knocks, pUVar7 != (UnityEngine_AudioClip_array *)0x0)) {
      iVar5 = UnityEngine_Random__Range(0,(int32_t)pUVar7->max_length,(MethodInfo *)0x0);
      pUVar8 = (__this_02->fields)._audio;
      (__this_02->fields).knockNumber = iVar5;
      fVar9 = UnityEngine_Random__Range(0.9,1.0,(MethodInfo *)0x0);
      if (pUVar8 != (UnityEngine_AudioSource_o *)0x0) {
        UnityEngine_AudioSource__set_volume(pUVar8,fVar9,(MethodInfo *)0x0);
        pUVar7 = (__this_02->fields).knocks;
        if (pUVar7 != (UnityEngine_AudioClip_array *)0x0) {
          uVar2 = (__this_02->fields).knockNumber;
          if ((uint)pUVar7->max_length <= uVar2) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_index_out_of_range_exception();
          }
          pUVar8 = (__this_02->fields)._audio;
          if (pUVar8 != (UnityEngine_AudioSource_o *)0x0) {
            UnityEngine_AudioSource__PlayOneShot
                      (pUVar8,pUVar7->m_Items[(int)uVar2],(MethodInfo *)0x0);
            uVar3 = _UnityEngine_WaitForSeconds_TypeInfo;
            fVar9 = (__this->fields).pauseKnock;
            (__this->fields)._count_5__2 = (__this->fields)._count_5__2 + 1;
            pUVar6 = (UnityEngine_WaitForSeconds_o *)il2cpp_codegen_object_new(uVar3);
            UnityEngine_WaitForSeconds___ctor(pUVar6,fVar9,(MethodInfo *)0x0);
            (__this->fields).__2__current = (Il2CppObject *)pUVar6;
            iVar5 = 2;
            goto LAB_00e15ad8;
          }
        }
      }
    }
LAB_00e15af0:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  fVar9 = (__this->fields).pauseSession;
  pUVar6 = (UnityEngine_WaitForSeconds_o *)
           il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
  UnityEngine_WaitForSeconds___ctor(pUVar6,fVar9,(MethodInfo *)0x0);
  iVar5 = 3;
  (__this->fields).__2__current = (Il2CppObject *)pUVar6;
LAB_00e15ad8:
  (__this->fields).__1__state = iVar5;
  return true;
}



// ===== DoorKnock.<KnockSession>d__15$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE15AF8 (file offset 0xE11AF8)
// il2cpp signature: Il2CppObject* DoorKnock__KnockSession_d__15__System_Collections_Generic_IEnumerator_System_Object__get_Current (DoorKnock__KnockSession_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
DoorKnock_<KnockSession>d__15__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (DoorKnock__KnockSession_d__15_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== DoorKnock.<KnockSession>d__15$$System.Collections.IEnumerator.Reset  @ VA 0xE15B00 (file offset 0xE11B00)
// il2cpp signature: void DoorKnock__KnockSession_d__15__System_Collections_IEnumerator_Reset (DoorKnock__KnockSession_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorKnock_<KnockSession>d__15__System_Collections_IEnumerator_Reset
               (DoorKnock__KnockSession_d__15_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_DoorKnock_<KnockSession>d__15_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== DoorKnock.<KnockSession>d__15$$System.Collections.IEnumerator.get_Current  @ VA 0xE15B38 (file offset 0xE11B38)
// il2cpp signature: Il2CppObject* DoorKnock__KnockSession_d__15__System_Collections_IEnumerator_get_Current (DoorKnock__KnockSession_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
DoorKnock_<KnockSession>d__15__System_Collections_IEnumerator_get_Current
          (DoorKnock__KnockSession_d__15_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== DoorKnock.<SettingsKnocksSession>d__14$$System.IDisposable.Dispose  @ VA 0xE15B40 (file offset 0xE11B40)
// il2cpp signature: void DoorKnock__SettingsKnocksSession_d__14__System_IDisposable_Dispose (DoorKnock__SettingsKnocksSession_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorKnock_<SettingsKnocksSession>d__14__System_IDisposable_Dispose
               (DoorKnock__SettingsKnocksSession_d__14_o *__this,MethodInfo *method)

{
  return;
}



// ===== DoorKnock.<SettingsKnocksSession>d__14$$MoveNext  @ VA 0xE15B44 (file offset 0xE11B44)
// il2cpp signature: bool DoorKnock__SettingsKnocksSession_d__14__MoveNext (DoorKnock__SettingsKnocksSession_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool DoorKnock_<SettingsKnocksSession>d__14__MoveNext
               (DoorKnock__SettingsKnocksSession_d__14_o *__this,MethodInfo *method)

{
  int iVar1;
  int32_t iVar2;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  DoorKnock_o *__this_00;
  UnityEngine_AudioSource_o *__this_01;
  float fVar3;
  
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    __this_00 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if (__this_00 == (DoorKnock_o *)0x0) {
LAB_00e15c1c:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_01 = (__this_00->fields)._audio;
    fVar3 = UnityEngine_Random__Range(0.85,1.0,(MethodInfo *)0x0);
    if (__this_01 == (UnityEngine_AudioSource_o *)0x0) goto LAB_00e15c1c;
    UnityEngine_AudioSource__set_pitch(__this_01,fVar3,(MethodInfo *)0x0);
    method_00 = (MethodInfo *)0x0;
    iVar2 = UnityEngine_Random__Range
                      ((__this_00->fields).minKnockCount,(__this_00->fields).maxKnockCount,
                       (MethodInfo *)0x0);
    (__this_00->fields).knockCount = iVar2;
    fVar3 = UnityEngine_Random__Range
                      ((__this_00->fields).minPauseKnock,(__this_00->fields).maxPauseKnock,
                       (MethodInfo *)0x0);
    (__this_00->fields).pauseKnock = fVar3;
    fVar3 = UnityEngine_Random__Range
                      ((__this_00->fields).minPauseSession,(__this_00->fields).maxPauseSession,
                       (MethodInfo *)0x0);
    (__this_00->fields).pauseSession = fVar3;
    routine = DoorKnock__KnockSession
                        (__this_00,(__this_00->fields).knockCount,fVar3,
                         (__this_00->fields).pauseKnock,method_00);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this_00,routine,(MethodInfo *)0x0);
    iVar2 = 1;
    (__this->fields).__2__current = (Il2CppObject *)0x0;
  }
  else {
    if (iVar1 != 1) goto LAB_00e15c04;
    iVar2 = -1;
  }
  (__this->fields).__1__state = iVar2;
LAB_00e15c04:
  return iVar1 == 0;
}



// ===== DoorKnock.<SettingsKnocksSession>d__14$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE15C20 (file offset 0xE11C20)
// il2cpp signature: Il2CppObject* DoorKnock__SettingsKnocksSession_d__14__System_Collections_Generic_IEnumerator_System_Object__get_Current (DoorKnock__SettingsKnocksSession_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
DoorKnock_<SettingsKnocksSession>d__14__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (DoorKnock__SettingsKnocksSession_d__14_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== DoorKnock.<SettingsKnocksSession>d__14$$System.Collections.IEnumerator.Reset  @ VA 0xE15C28 (file offset 0xE11C28)
// il2cpp signature: void DoorKnock__SettingsKnocksSession_d__14__System_Collections_IEnumerator_Reset (DoorKnock__SettingsKnocksSession_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorKnock_<SettingsKnocksSession>d__14__System_Collections_IEnumerator_Reset
               (DoorKnock__SettingsKnocksSession_d__14_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_DoorKnock_<SettingsKnocksSession>d__14_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== DoorKnock.<SettingsKnocksSession>d__14$$System.Collections.IEnumerator.get_Current  @ VA 0xE15C60 (file offset 0xE11C60)
// il2cpp signature: Il2CppObject* DoorKnock__SettingsKnocksSession_d__14__System_Collections_IEnumerator_get_Current (DoorKnock__SettingsKnocksSession_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
DoorKnock_<SettingsKnocksSession>d__14__System_Collections_IEnumerator_get_Current
          (DoorKnock__SettingsKnocksSession_d__14_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


