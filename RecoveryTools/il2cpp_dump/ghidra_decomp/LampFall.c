// Ghidra 11.4.2 decompilation of IL2CPP class LampFall from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== LampFall$$Start  @ VA 0xE86514 (file offset 0xE82514)
// il2cpp signature: void LampFall__Start (LampFall_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LampFall__Start(LampFall_o *__this,MethodInfo *method)

{
  bool bVar1;
  long lVar2;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_Collider_o *__this_01;
  MethodInfo *extraout_x1;
  void *pvVar3;
  void *extraout_x1_00;
  System_Boolean_array *source;
  System_Func_TSource__bool__o *predicate;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  UnityEngine_Rigidbody_o *pUStack_38;
  
  if ((bRam000000000205a4e5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<BoxCollider>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Rigidbody>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LampFall_<>c_<Start>b__2_0__);
    il2cpp_codegen_initialize_runtime_metadata(&LampFall_<>c_TypeInfo);
    bRam000000000205a4e5 = 1;
    method = extraout_x1;
  }
  Screamer__Start((Screamer_o *)__this,method);
  UVar4 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffc8
                    );
  lVar2 = _LampFall_<>c_TypeInfo;
  pvVar3 = UVar4.monitor;
  source = (__this->fields).super.usedList;
  (__this->fields)._boxCollider = (UnityEngine_BoxCollider_o *)pUStack_38;
  if (*(int *)(lVar2 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(lVar2,pvVar3);
    lVar2 = _LampFall_<>c_TypeInfo;
    pvVar3 = extraout_x1_00;
  }
  predicate = *(System_Func_TSource__bool__o **)(*(long *)(lVar2 + 0xb8) + 8);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(lVar2 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(lVar2,pvVar3);
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_LampFall_<>c_TypeInfo + 0xb8) + 8) = predicate;
  }
  bVar1 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                     _Method_System_Linq_Enumerable_All<bool>__);
  if (!bVar1) {
    return;
  }
  __this_00 = (__this->fields).lamp;
  if ((__this_00 != (UnityEngine_GameObject_o *)0x0) &&
     (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                (__this_00,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffc8),
     pUStack_38 != (UnityEngine_Rigidbody_o *)0x0)) {
    UnityEngine_Rigidbody__set_useGravity(pUStack_38,true,(MethodInfo *)0x0);
    __this_01 = (UnityEngine_Collider_o *)(__this->fields)._boxCollider;
    if (__this_01 != (UnityEngine_Collider_o *)0x0) {
      UnityEngine_Collider__set_enabled(__this_01,false,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LampFall$$OnTriggerEnter  @ VA 0xE866A0 (file offset 0xE826A0)
// il2cpp signature: void LampFall__OnTriggerEnter (LampFall_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LampFall__OnTriggerEnter
               (LampFall_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Collider_o *__this_01;
  MethodInfo *method_00;
  MethodInfo *method_01;
  System_Boolean_array *pSVar2;
  UnityEngine_Rigidbody_o *pUStack_28;
  
  if ((bRam000000000205a4e6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Rigidbody>__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a4e6 = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    bVar1 = UnityEngine_Component__CompareTag
                      ((UnityEngine_Component_o *)collider,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    __this_00 = (__this->fields).lamp;
    if ((__this_00 != (UnityEngine_GameObject_o *)0x0) &&
       (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                  (__this_00,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
       pUStack_28 != (UnityEngine_Rigidbody_o *)0x0)) {
      UnityEngine_Rigidbody__set_useGravity(pUStack_28,true,(MethodInfo *)0x0);
      routine = LampFall__LampFallSound(__this,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      __this_01 = (UnityEngine_Collider_o *)(__this->fields)._boxCollider;
      if (__this_01 != (UnityEngine_Collider_o *)0x0) {
        UnityEngine_Collider__set_enabled(__this_01,false,(MethodInfo *)0x0);
        pSVar2 = (__this->fields).super.usedList;
        if (pSVar2 != (System_Boolean_array *)0x0) {
          if ((int)pSVar2->max_length != 0) {
            pSVar2->m_Items[0] = true;
            Screamer__SaveChanges((Screamer_o *)__this,method_01);
            return;
          }
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LampFall$$LampFallSound  @ VA 0xE86794 (file offset 0xE82794)
// il2cpp signature: System_Collections_IEnumerator_o* LampFall__LampFallSound (LampFall_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * LampFall__LampFallSound(LampFall_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a4e7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&LampFall_<LampFallSound>d__4_TypeInfo);
    bRam000000000205a4e7 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_LampFall_<LampFallSound>d__4_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== LampFall.<LampFallSound>d__4$$.ctor  @ VA 0xE867F4 (file offset 0xE827F4)
// il2cpp signature: void LampFall__LampFallSound_d__4___ctor (LampFall__LampFallSound_d__4_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LampFall_<LampFallSound>d__4___ctor
               (LampFall__LampFallSound_d__4_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== LampFall$$.ctor  @ VA 0xE8681C (file offset 0xE8281C)
// il2cpp signature: void LampFall___ctor (LampFall_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LampFall___ctor(LampFall_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== LampFall.<>c$$.cctor  @ VA 0xE86824 (file offset 0xE82824)
// il2cpp signature: void LampFall___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LampFall_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a4e8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&LampFall_<>c_TypeInfo);
    bRam000000000205a4e8 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_LampFall_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_LampFall_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== LampFall.<>c$$.ctor  @ VA 0xE86880 (file offset 0xE82880)
// il2cpp signature: void LampFall___c___ctor (LampFall___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LampFall_<>c___ctor(LampFall___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== LampFall.<>c$$<Start>b__2_0  @ VA 0xE86888 (file offset 0xE82888)
// il2cpp signature: bool LampFall___c___Start_b__2_0 (LampFall___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LampFall_<>c__<Start>b__2_0(LampFall___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}



// ===== LampFall.<LampFallSound>d__4$$System.IDisposable.Dispose  @ VA 0xE86890 (file offset 0xE82890)
// il2cpp signature: void LampFall__LampFallSound_d__4__System_IDisposable_Dispose (LampFall__LampFallSound_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LampFall_<LampFallSound>d__4__System_IDisposable_Dispose
               (LampFall__LampFallSound_d__4_o *__this,MethodInfo *method)

{
  return;
}



// ===== LampFall.<LampFallSound>d__4$$MoveNext  @ VA 0xE86894 (file offset 0xE82894)
// il2cpp signature: bool LampFall__LampFallSound_d__4__MoveNext (LampFall__LampFallSound_d__4_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LampFall_<LampFallSound>d__4__MoveNext
               (LampFall__LampFallSound_d__4_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_WaitForSeconds_o *__this_01;
  LampFall_o *pLVar2;
  undefined1 auVar3 [16];
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  UnityEngine_Behaviour_o *pUStack_28;
  
  auVar3._8_8_ = method;
  auVar3._0_8_ = __this;
  if ((bRam000000000205a4e9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<AudioSource>__);
    auVar3 = il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a4e9 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    __this_01 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,auVar3._8_8_);
    UnityEngine_WaitForSeconds___ctor(__this_01,0.5,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_01;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    pLVar2 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if ((pLVar2 != (LampFall_o *)0x0) &&
       (__this_00 = (pLVar2->fields).lamp, auVar3._8_8_ = auVar3._8_8_, auVar3._0_8_ = __this_00,
       __this_00 != (UnityEngine_GameObject_o *)0x0)) {
      UVar4 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                        (__this_00,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
      auVar3._8_8_ = UVar4.monitor;
      auVar3._0_8_ = pUStack_28;
      if (pUStack_28 != (UnityEngine_Behaviour_o *)0x0) {
        UnityEngine_Behaviour__set_enabled(pUStack_28,true,(MethodInfo *)0x0);
        goto LAB_00e86958;
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception(auVar3._0_8_,auVar3._8_8_);
  }
LAB_00e86958:
  return iVar1 == 0;
}



// ===== LampFall.<LampFallSound>d__4$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE86974 (file offset 0xE82974)
// il2cpp signature: Il2CppObject* LampFall__LampFallSound_d__4__System_Collections_Generic_IEnumerator_System_Object__get_Current (LampFall__LampFallSound_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LampFall_<LampFallSound>d__4__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (LampFall__LampFallSound_d__4_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== LampFall.<LampFallSound>d__4$$System.Collections.IEnumerator.Reset  @ VA 0xE8697C (file offset 0xE8297C)
// il2cpp signature: void LampFall__LampFallSound_d__4__System_Collections_IEnumerator_Reset (LampFall__LampFallSound_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LampFall_<LampFallSound>d__4__System_Collections_IEnumerator_Reset
               (LampFall__LampFallSound_d__4_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_LampFall_<LampFallSound>d__4_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== LampFall.<LampFallSound>d__4$$System.Collections.IEnumerator.get_Current  @ VA 0xE869B4 (file offset 0xE829B4)
// il2cpp signature: Il2CppObject* LampFall__LampFallSound_d__4__System_Collections_IEnumerator_get_Current (LampFall__LampFallSound_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LampFall_<LampFallSound>d__4__System_Collections_IEnumerator_get_Current
          (LampFall__LampFallSound_d__4_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


