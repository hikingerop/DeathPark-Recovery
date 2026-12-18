// Ghidra 11.4.2 decompilation of IL2CPP class Perk from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Perk$$Awake  @ VA 0xE58F7C (file offset 0xE54F7C)
// il2cpp signature: void Perk__Awake (Perk_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Perk__Awake(Perk_o *__this,MethodInfo *method)

{
  UnityEngine_UI_Image_o *pUStack_28;
  
  if ((bRam000000000205a2fd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<Image>__);
    bRam000000000205a2fd = 1;
  }
  UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B99C *)&stack0xffffffffffffffd8);
  (__this->fields)._image = pUStack_28;
  return;
}



// ===== Perk$$SetVisible  @ VA 0xE59080 (file offset 0xE55080)
// il2cpp signature: void Perk__SetVisible (Perk_o* __this, float alpha, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Perk__SetVisible(Perk_o *__this,float alpha,MethodInfo *method)

{
  UnityEngine_UI_Image_o *pUVar1;
  undefined8 uVar2;
  undefined8 extraout_x1;
  undefined8 extraout_x1_00;
  undefined8 extraout_x1_01;
  UnityEngine_UI_Image_array *pUVar3;
  UnityEngine_UI_Image_o *pUVar4;
  long lVar5;
  uint uVar6;
  undefined4 uVar7;
  undefined4 extraout_s0;
  undefined4 in_s1;
  undefined1 in_q2 [16];
  undefined1 auVar8 [16];
  
  auVar8._8_8_ = method;
  auVar8._0_8_ = __this;
  pUVar4 = (__this->fields)._image;
  if (pUVar4 != (UnityEngine_UI_Image_o *)0x0) {
    uVar7 = (*(pUVar4->klass->vtable)._22_get_color.methodPtr)
                      (pUVar4,(pUVar4->klass->vtable)._22_get_color.method);
    pUVar1 = (__this->fields)._image;
    auVar8._8_8_ = extraout_x1;
    auVar8._0_8_ = pUVar1;
    if (pUVar1 != (UnityEngine_UI_Image_o *)0x0) {
      (*(pUVar1->klass->vtable)._22_get_color.methodPtr)
                (pUVar1,(pUVar1->klass->vtable)._22_get_color.method);
      pUVar1 = (__this->fields)._image;
      auVar8._8_8_ = extraout_x1_00;
      auVar8._0_8_ = pUVar1;
      if (pUVar1 != (UnityEngine_UI_Image_o *)0x0) {
        (*(pUVar1->klass->vtable)._22_get_color.methodPtr)
                  (pUVar1,(pUVar1->klass->vtable)._22_get_color.method);
        auVar8 = (*(pUVar4->klass->vtable)._23_set_color.methodPtr)
                           (uVar7,in_s1,in_q2,alpha,pUVar4,
                            (pUVar4->klass->vtable)._23_set_color.method);
        if (((__this->fields).level != (UnityEngine_UI_Image_array *)0x0) &&
           (0 < (__this->fields)._currentLevel)) {
          lVar5 = 4;
          do {
            pUVar3 = (__this->fields).level;
            if (pUVar3 == (UnityEngine_UI_Image_array *)0x0) goto LAB_00e59208;
            uVar6 = (int)lVar5 - 4;
            if ((uint)pUVar3->max_length <= uVar6) {
LAB_00e5920c:
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_index_out_of_range_exception();
            }
            pUVar4 = pUVar3->m_Items[lVar5 + -4];
            if (pUVar4 == (UnityEngine_UI_Image_o *)0x0) goto LAB_00e59208;
            uVar2 = (*(pUVar4->klass->vtable)._22_get_color.methodPtr)
                              (pUVar4,(pUVar4->klass->vtable)._22_get_color.method);
            auVar8._8_8_ = extraout_x1_01;
            auVar8._0_8_ = uVar2;
            pUVar3 = (__this->fields).level;
            if (pUVar3 == (UnityEngine_UI_Image_array *)0x0) goto LAB_00e59208;
            if ((uint)pUVar3->max_length <= uVar6) goto LAB_00e5920c;
            pUVar1 = pUVar3->m_Items[lVar5 + -4];
            auVar8._0_8_ = pUVar1;
            if (pUVar1 == (UnityEngine_UI_Image_o *)0x0) goto LAB_00e59208;
            auVar8 = (*(pUVar1->klass->vtable)._22_get_color.methodPtr)
                               (pUVar1,(pUVar1->klass->vtable)._22_get_color.method);
            pUVar3 = (__this->fields).level;
            if (pUVar3 == (UnityEngine_UI_Image_array *)0x0) goto LAB_00e59208;
            if ((uint)pUVar3->max_length <= uVar6) goto LAB_00e5920c;
            pUVar1 = pUVar3->m_Items[lVar5 + -4];
            auVar8._8_8_ = auVar8._8_8_;
            auVar8._0_8_ = pUVar1;
            if (pUVar1 == (UnityEngine_UI_Image_o *)0x0) goto LAB_00e59208;
            (*(pUVar1->klass->vtable)._22_get_color.methodPtr)
                      (pUVar1,(pUVar1->klass->vtable)._22_get_color.method);
            auVar8 = (*(pUVar4->klass->vtable)._23_set_color.methodPtr)
                               (extraout_s0,in_s1,in_q2,alpha,pUVar4,
                                (pUVar4->klass->vtable)._23_set_color.method);
            lVar5 = lVar5 + 1;
          } while ((int)lVar5 + -4 < (__this->fields)._currentLevel);
        }
        return;
      }
    }
  }
LAB_00e59208:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(auVar8._0_8_,auVar8._8_8_);
}



// ===== Perk$$.ctor  @ VA 0xE59338 (file offset 0xE55338)
// il2cpp signature: void Perk___ctor (Perk_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Perk___ctor(Perk_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Perk$$SetActivePerk  @ VA 0xE59340 (file offset 0xE55340)
// il2cpp signature: void Perk__SetActivePerk (Perk_o* __this, float visibleAlpha, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Perk__SetActivePerk(Perk_o *__this,float visibleAlpha,MethodInfo *method)

{
  bool bVar1;
  System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar2;
  UnityEngine_GameObject_o *pUVar3;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *method_00;
  MethodInfo_FC8ACC *in_x3;
  long lVar4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  undefined1 auStack_34 [4];
  int32_t iStack_28;
  int32_t iStack_24;
  
  if ((bRam000000000205a2fe & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_ContainsKey__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a2fe = 1;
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
  if (((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
      (lVar4 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar4 != 0)) &&
     (pSVar2 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar4 + 0x28),
     pSVar2 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0)) {
    auStack_34 = (undefined1  [4])(__this->fields).type;
    key.monitor = _Method_System_Collections_Generic_Dictionary<PerkType,_int>_ContainsKey__;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_34;
    bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__ContainsKey
                      (pSVar2,key,in_x3);
    if (bVar1) {
      if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (cRam000000000205a0ca == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
        cRam000000000205a0ca = '\x01';
      }
      if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
          (lVar4 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar4 != 0)) &&
         (pSVar2 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar4 + 0x28),
         pSVar2 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0)) {
        iStack_24 = (__this->fields).type;
        key_00.monitor = &stack0xffffffffffffffd8;
        key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                       &stack0xffffffffffffffdc;
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
                  (pSVar2,key_00,
                   _Method_System_Collections_Generic_Dictionary<PerkType,_int>_get_Item__);
        pUVar3 = UnityEngine_Component__get_gameObject
                           ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
          method_00 = (MethodInfo *)0x0;
          UnityEngine_GameObject__SetActive(pUVar3,true,(MethodInfo *)0x0);
          Perk__SetLevel(__this,iStack_28,method_00);
          (*(__this->klass->vtable)._6_SetVisible.methodPtr)
                    (visibleAlpha,__this,(__this->klass->vtable)._6_SetVisible.method);
          return;
        }
      }
    }
    else {
      pUVar3 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Perk$$SetLevel  @ VA 0xE5950C (file offset 0xE5550C)
// il2cpp signature: void Perk__SetLevel (Perk_o* __this, int32_t lvl, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Perk__SetLevel(Perk_o *__this,int32_t lvl,MethodInfo *method)

{
  uint uVar1;
  UnityEngine_GameObject_o *__this_00;
  bool value;
  UnityEngine_UI_Image_array *pUVar2;
  ulong uVar3;
  
  pUVar2 = (__this->fields).level;
  if (pUVar2 == (UnityEngine_UI_Image_array *)0x0) {
    return;
  }
  uVar3 = 0;
  (__this->fields)._currentLevel = lvl;
  do {
    uVar1 = (uint)pUVar2->max_length;
    if ((long)(int)uVar1 <= (long)uVar3) {
      return;
    }
    if ((long)uVar3 < (long)lvl) {
      if (uVar1 <= uVar3) {
LAB_00e595b0:
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      if ((pUVar2->m_Items[uVar3] == (UnityEngine_UI_Image_o *)0x0) ||
         (__this_00 = UnityEngine_Component__get_gameObject
                                ((UnityEngine_Component_o *)pUVar2->m_Items[uVar3],(MethodInfo *)0x0
                                ), __this_00 == (UnityEngine_GameObject_o *)0x0)) break;
      value = true;
    }
    else {
      if (uVar1 <= uVar3) goto LAB_00e595b0;
      if ((pUVar2->m_Items[uVar3] == (UnityEngine_UI_Image_o *)0x0) ||
         (__this_00 = UnityEngine_Component__get_gameObject
                                ((UnityEngine_Component_o *)pUVar2->m_Items[uVar3],(MethodInfo *)0x0
                                ), __this_00 == (UnityEngine_GameObject_o *)0x0)) break;
      value = false;
    }
    UnityEngine_GameObject__SetActive(__this_00,value,(MethodInfo *)0x0);
    pUVar2 = (__this->fields).level;
    uVar3 = uVar3 + 1;
  } while (pUVar2 != (UnityEngine_UI_Image_array *)0x0);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


