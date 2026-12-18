// Ghidra 11.4.2 decompilation of IL2CPP class ItemMoving from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ItemMoving$$Start  @ VA 0xE86050 (file offset 0xE82050)
// il2cpp signature: void ItemMoving__Start (ItemMoving_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ItemMoving__Start(ItemMoving_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  System_Boolean_array *source;
  System_Func_TSource__bool__o *predicate;
  UnityEngine_Rigidbody_o *pUStack_38;
  
  if ((bRam000000000205a4e0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Rigidbody>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ItemMoving_<>c_<Start>b__5_0__);
    il2cpp_codegen_initialize_runtime_metadata(&ItemMoving_<>c_TypeInfo);
    bRam000000000205a4e0 = 1;
    method = extraout_x1;
  }
  Screamer__Start((Screamer_o *)__this,method);
  source = (__this->fields).super.usedList;
  if (*(int *)(_ItemMoving_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  predicate = *(System_Func_TSource__bool__o **)(*(long *)(_ItemMoving_<>c_TypeInfo + 0xb8) + 8);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(_ItemMoving_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_ItemMoving_<>c_TypeInfo + 0xb8) + 8) = predicate;
  }
  bVar1 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                     _Method_System_Linq_Enumerable_All<bool>__);
  if (!bVar1) {
    return;
  }
  __this_00 = (__this->fields).itemToMove;
  if ((__this_00 != (UnityEngine_GameObject_o *)0x0) &&
     (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                (__this_00,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffc8),
     pUStack_38 != (UnityEngine_Rigidbody_o *)0x0)) {
    UnityEngine_Rigidbody__AddForce
              (pUStack_38,(__this->fields).thrustX,(__this->fields).thrustY,(__this->fields).thrustZ
               ,1,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ItemMoving$$OnTriggerEnter  @ VA 0xE861A4 (file offset 0xE821A4)
// il2cpp signature: void ItemMoving__OnTriggerEnter (ItemMoving_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ItemMoving__OnTriggerEnter
               (ItemMoving_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  UnityEngine_GameObject_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  MethodInfo *method_01;
  System_Boolean_array *pSVar2;
  UnityEngine_Rigidbody_o *pUStack_28;
  
  if ((bRam000000000205a4e1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<AudioSource>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Rigidbody>__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a4e1 = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)collider,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    pSVar2 = (__this->fields).super.usedList;
    if (pSVar2 != (System_Boolean_array *)0x0) {
      if ((int)pSVar2->max_length == 0) {
LAB_00e862e0:
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      if (pSVar2->m_Items[0] != false) {
        return;
      }
      __this_00 = (__this->fields).itemToMove;
      if ((__this_00 != (UnityEngine_GameObject_o *)0x0) &&
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (__this_00,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
         pUStack_28 != (UnityEngine_Rigidbody_o *)0x0)) {
        UnityEngine_Rigidbody__AddForce
                  (pUStack_28,(__this->fields).thrustX,(__this->fields).thrustY,
                   (__this->fields).thrustZ,1,(MethodInfo *)0x0);
        UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                  ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
        if (pUStack_28 != (UnityEngine_Rigidbody_o *)0x0) {
          UnityEngine_Behaviour__set_enabled
                    ((UnityEngine_Behaviour_o *)pUStack_28,true,(MethodInfo *)0x0);
          routine = ItemMoving__MakeFallSound(__this,method_00);
          UnityEngine_MonoBehaviour__StartCoroutine
                    ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
          pSVar2 = (__this->fields).super.usedList;
          if (pSVar2 != (System_Boolean_array *)0x0) {
            if ((int)pSVar2->max_length != 0) {
              pSVar2->m_Items[0] = true;
              Screamer__SaveChanges((Screamer_o *)__this,method_01);
              return;
            }
            goto LAB_00e862e0;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ItemMoving$$MakeFallSound  @ VA 0xE862E4 (file offset 0xE822E4)
// il2cpp signature: System_Collections_IEnumerator_o* ItemMoving__MakeFallSound (ItemMoving_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
ItemMoving__MakeFallSound(ItemMoving_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a4e2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&ItemMoving_<MakeFallSound>d__7_TypeInfo);
    bRam000000000205a4e2 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_ItemMoving_<MakeFallSound>d__7_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== ItemMoving.<MakeFallSound>d__7$$.ctor  @ VA 0xE86344 (file offset 0xE82344)
// il2cpp signature: void ItemMoving__MakeFallSound_d__7___ctor (ItemMoving__MakeFallSound_d__7_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ItemMoving_<MakeFallSound>d__7___ctor
               (ItemMoving__MakeFallSound_d__7_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== ItemMoving$$.ctor  @ VA 0xE8636C (file offset 0xE8236C)
// il2cpp signature: void ItemMoving___ctor (ItemMoving_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ItemMoving___ctor(ItemMoving_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== ItemMoving.<>c$$.cctor  @ VA 0xE86374 (file offset 0xE82374)
// il2cpp signature: void ItemMoving___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ItemMoving_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a4e3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&ItemMoving_<>c_TypeInfo);
    bRam000000000205a4e3 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_ItemMoving_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_ItemMoving_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== ItemMoving.<>c$$.ctor  @ VA 0xE863D0 (file offset 0xE823D0)
// il2cpp signature: void ItemMoving___c___ctor (ItemMoving___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ItemMoving_<>c___ctor(ItemMoving___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== ItemMoving.<>c$$<Start>b__5_0  @ VA 0xE863D8 (file offset 0xE823D8)
// il2cpp signature: bool ItemMoving___c___Start_b__5_0 (ItemMoving___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool ItemMoving_<>c__<Start>b__5_0(ItemMoving___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}



// ===== ItemMoving.<MakeFallSound>d__7$$System.IDisposable.Dispose  @ VA 0xE863E0 (file offset 0xE823E0)
// il2cpp signature: void ItemMoving__MakeFallSound_d__7__System_IDisposable_Dispose (ItemMoving__MakeFallSound_d__7_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ItemMoving_<MakeFallSound>d__7__System_IDisposable_Dispose
               (ItemMoving__MakeFallSound_d__7_o *__this,MethodInfo *method)

{
  return;
}



// ===== ItemMoving.<MakeFallSound>d__7$$MoveNext  @ VA 0xE863E4 (file offset 0xE823E4)
// il2cpp signature: bool ItemMoving__MakeFallSound_d__7__MoveNext (ItemMoving__MakeFallSound_d__7_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool ItemMoving_<MakeFallSound>d__7__MoveNext
               (ItemMoving__MakeFallSound_d__7_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_WaitForSeconds_o *__this_01;
  ItemMoving_o *pIVar2;
  float seconds;
  undefined1 auVar3 [16];
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  UnityEngine_Behaviour_o *pUStack_28;
  
  auVar3._8_8_ = method;
  auVar3._0_8_ = __this;
  if ((bRam000000000205a4e4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<AudioSource>__);
    auVar3 = il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a4e4 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pIVar2 = (__this->fields).__4__this;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    if (pIVar2 == (ItemMoving_o *)0x0) goto LAB_00e864c8;
    seconds = (pIVar2->fields).timeToWait;
    __this_01 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,auVar3._8_8_);
    UnityEngine_WaitForSeconds___ctor(__this_01,seconds,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_01;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if ((pIVar2 != (ItemMoving_o *)0x0) &&
       (__this_00 = (pIVar2->fields).itemToMove, auVar3._8_8_ = auVar3._8_8_,
       auVar3._0_8_ = __this_00, __this_00 != (UnityEngine_GameObject_o *)0x0)) {
      UVar4 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                        (__this_00,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
      auVar3._8_8_ = UVar4.monitor;
      auVar3._0_8_ = pUStack_28;
      if (pUStack_28 != (UnityEngine_Behaviour_o *)0x0) {
        UnityEngine_Behaviour__set_enabled(pUStack_28,true,(MethodInfo *)0x0);
        goto LAB_00e864b0;
      }
    }
LAB_00e864c8:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception(auVar3._0_8_,auVar3._8_8_);
  }
LAB_00e864b0:
  return iVar1 == 0;
}



// ===== ItemMoving.<MakeFallSound>d__7$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE864CC (file offset 0xE824CC)
// il2cpp signature: Il2CppObject* ItemMoving__MakeFallSound_d__7__System_Collections_Generic_IEnumerator_System_Object__get_Current (ItemMoving__MakeFallSound_d__7_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
ItemMoving_<MakeFallSound>d__7__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (ItemMoving__MakeFallSound_d__7_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== ItemMoving.<MakeFallSound>d__7$$System.Collections.IEnumerator.Reset  @ VA 0xE864D4 (file offset 0xE824D4)
// il2cpp signature: void ItemMoving__MakeFallSound_d__7__System_Collections_IEnumerator_Reset (ItemMoving__MakeFallSound_d__7_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ItemMoving_<MakeFallSound>d__7__System_Collections_IEnumerator_Reset
               (ItemMoving__MakeFallSound_d__7_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_ItemMoving_<MakeFallSound>d__7_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== ItemMoving.<MakeFallSound>d__7$$System.Collections.IEnumerator.get_Current  @ VA 0xE8650C (file offset 0xE8250C)
// il2cpp signature: Il2CppObject* ItemMoving__MakeFallSound_d__7__System_Collections_IEnumerator_get_Current (ItemMoving__MakeFallSound_d__7_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
ItemMoving_<MakeFallSound>d__7__System_Collections_IEnumerator_get_Current
          (ItemMoving__MakeFallSound_d__7_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


