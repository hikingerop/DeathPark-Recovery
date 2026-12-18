// Ghidra 11.4.2 decompilation of IL2CPP class PerkPanel from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== PerkPanel$$ShowPerks  @ VA 0xE595B4 (file offset 0xE555B4)
// il2cpp signature: void PerkPanel__ShowPerks (PerkPanel_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PerkPanel__ShowPerks(PerkPanel_o *__this,MethodInfo *method)

{
  uint uVar1;
  UnityEngine_GameObject_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Coroutine_o *pUVar2;
  MethodInfo *method_00;
  MethodInfo *extraout_x1;
  Perk_o *__this_01;
  Perk_array *pPVar3;
  long lVar4;
  undefined1 auVar5 [16];
  
  auVar5._8_8_ = method;
  auVar5._0_8_ = __this;
  pPVar3 = (__this->fields).perks;
  if (pPVar3 != (Perk_array *)0x0) {
    uVar1 = (uint)pPVar3->max_length;
    if (0 < (int)uVar1) {
      lVar4 = 0;
      do {
        if (uVar1 <= (uint)lVar4) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception(auVar5._0_8_,auVar5._8_8_);
        }
        __this_01 = pPVar3->m_Items[lVar4];
        if ((__this_01 == (Perk_o *)0x0) ||
           (__this_00 = UnityEngine_Component__get_gameObject
                                  ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0),
           __this_00 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e59680;
        UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
        auVar5 = (*(__this_01->klass->vtable)._5_SetActivePerk.methodPtr)
                           (0x3f333333,__this_01,(__this_01->klass->vtable)._5_SetActivePerk.method)
        ;
        uVar1 = (uint)pPVar3->max_length;
        lVar4 = lVar4 + 1;
      } while ((int)lVar4 < (int)uVar1);
    }
    method_00 = (MethodInfo *)(__this->fields)._hidePerks;
    if (method_00 != (MethodInfo *)0x0) {
      UnityEngine_MonoBehaviour__StopCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,(UnityEngine_Coroutine_o *)method_00,
                 (MethodInfo *)0x0);
      method_00 = extraout_x1;
    }
    routine = PerkPanel__HidePerks(__this,method_00);
    pUVar2 = UnityEngine_MonoBehaviour__StartCoroutine
                       ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    (__this->fields)._hidePerks = pUVar2;
    return;
  }
LAB_00e59680:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PerkPanel$$HidePerks  @ VA 0xE59688 (file offset 0xE55688)
// il2cpp signature: System_Collections_IEnumerator_o* PerkPanel__HidePerks (PerkPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * PerkPanel__HidePerks(PerkPanel_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a2ff & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&PerkPanel_<HidePerks>d__4_TypeInfo);
    bRam000000000205a2ff = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_PerkPanel_<HidePerks>d__4_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== PerkPanel.<HidePerks>d__4$$.ctor  @ VA 0xE596E8 (file offset 0xE556E8)
// il2cpp signature: void PerkPanel__HidePerks_d__4___ctor (PerkPanel__HidePerks_d__4_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PerkPanel_<HidePerks>d__4___ctor
               (PerkPanel__HidePerks_d__4_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== PerkPanel$$.ctor  @ VA 0xE59710 (file offset 0xE55710)
// il2cpp signature: void PerkPanel___ctor (PerkPanel_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PerkPanel___ctor(PerkPanel_o *__this,MethodInfo *method)

{
  (__this->fields)._showItemLives = 5.0;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== PerkPanel.<HidePerks>d__4$$System.IDisposable.Dispose  @ VA 0xE59720 (file offset 0xE55720)
// il2cpp signature: void PerkPanel__HidePerks_d__4__System_IDisposable_Dispose (PerkPanel__HidePerks_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PerkPanel_<HidePerks>d__4__System_IDisposable_Dispose
               (PerkPanel__HidePerks_d__4_o *__this,MethodInfo *method)

{
  return;
}



// ===== PerkPanel.<HidePerks>d__4$$MoveNext  @ VA 0xE59724 (file offset 0xE55724)
// il2cpp signature: bool PerkPanel__HidePerks_d__4__MoveNext (PerkPanel__HidePerks_d__4_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool PerkPanel_<HidePerks>d__4__MoveNext(PerkPanel__HidePerks_d__4_o *__this,MethodInfo *method)

{
  int iVar1;
  uint uVar2;
  UnityEngine_WaitForSeconds_o *__this_00;
  Perk_o *pPVar3;
  MethodInfo *extraout_x1;
  int32_t iVar4;
  PerkPanel_o *pPVar5;
  Perk_array *pPVar6;
  long lVar7;
  float fVar8;
  float fVar9;
  float fVar10;
  
  if ((bRam000000000205a300 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a300 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  pPVar5 = (__this->fields).__4__this;
  if (iVar1 == 2) {
    fVar10 = (__this->fields)._counter_5__3;
    (__this->fields).__1__state = -1;
    if ((__this->fields)._speed_5__2 <= fVar10) {
      return false;
    }
  }
  else {
    if (iVar1 != 1) {
      if (iVar1 != 0) {
        return false;
      }
      (__this->fields).__1__state = -1;
      if (pPVar5 == (PerkPanel_o *)0x0) goto LAB_00e59880;
      fVar10 = (pPVar5->fields)._showItemLives;
      __this_00 = (UnityEngine_WaitForSeconds_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,method);
      UnityEngine_WaitForSeconds___ctor(__this_00,fVar10,(MethodInfo *)0x0);
      iVar4 = 1;
      goto LAB_00e59858;
    }
    fVar10 = 0.0;
    (__this->fields).__1__state = -1;
    (__this->fields)._speed_5__2 = 1.0;
    (__this->fields)._counter_5__3 = 0.0;
  }
  fVar8 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
  (__this->fields)._counter_5__3 = fVar10 + fVar8;
  if ((pPVar5 == (PerkPanel_o *)0x0) ||
     (pPVar6 = (pPVar5->fields).perks, pPVar6 == (Perk_array *)0x0)) {
LAB_00e59880:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  uVar2 = (uint)pPVar6->max_length;
  if (0 < (int)uVar2) {
    fVar9 = (__this->fields)._speed_5__2;
    lVar7 = 0;
    do {
      if (uVar2 <= (uint)lVar7) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pPVar3 = pPVar6->m_Items[lVar7];
      if (pPVar3 == (Perk_o *)0x0) goto LAB_00e59880;
      (*(pPVar3->klass->vtable)._6_SetVisible.methodPtr)
                ((ulong)(uint)(0.7 - (fVar10 + fVar8) / fVar9),pPVar3,
                 (pPVar3->klass->vtable)._6_SetVisible.method);
      uVar2 = (uint)pPVar6->max_length;
      lVar7 = lVar7 + 1;
    } while ((int)lVar7 < (int)uVar2);
  }
  __this_00 = (UnityEngine_WaitForSeconds_o *)0x0;
  iVar4 = 2;
LAB_00e59858:
  (__this->fields).__2__current = (Il2CppObject *)__this_00;
  (__this->fields).__1__state = iVar4;
  return true;
}



// ===== PerkPanel.<HidePerks>d__4$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE59888 (file offset 0xE55888)
// il2cpp signature: Il2CppObject* PerkPanel__HidePerks_d__4__System_Collections_Generic_IEnumerator_System_Object__get_Current (PerkPanel__HidePerks_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
PerkPanel_<HidePerks>d__4__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (PerkPanel__HidePerks_d__4_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== PerkPanel.<HidePerks>d__4$$System.Collections.IEnumerator.Reset  @ VA 0xE59890 (file offset 0xE55890)
// il2cpp signature: void PerkPanel__HidePerks_d__4__System_Collections_IEnumerator_Reset (PerkPanel__HidePerks_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PerkPanel_<HidePerks>d__4__System_Collections_IEnumerator_Reset
               (PerkPanel__HidePerks_d__4_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_PerkPanel_<HidePerks>d__4_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== PerkPanel.<HidePerks>d__4$$System.Collections.IEnumerator.get_Current  @ VA 0xE598C8 (file offset 0xE558C8)
// il2cpp signature: Il2CppObject* PerkPanel__HidePerks_d__4__System_Collections_IEnumerator_get_Current (PerkPanel__HidePerks_d__4_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
PerkPanel_<HidePerks>d__4__System_Collections_IEnumerator_get_Current
          (PerkPanel__HidePerks_d__4_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


