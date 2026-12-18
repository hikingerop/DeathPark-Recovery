// Ghidra 11.4.2 decompilation of IL2CPP class DropdownLocalized from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== DropdownLocalized$$Start  @ VA 0xE778B4 (file offset 0xE738B4)
// il2cpp signature: void DropdownLocalized__Start (DropdownLocalized_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DropdownLocalized__Start(DropdownLocalized_o *__this,MethodInfo *method)

{
  System_Delegate_c *pSVar1;
  System_Delegate_o *pSVar2;
  UnityEngine_Events_UnityAction_T0__o *call;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Dropdown_o *pUVar3;
  System_Delegate_o *a;
  UnityEngine_UI_Dropdown_DropdownEvent_o *__this_00;
  
  if ((bRam000000000205a449 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_DropdownLocalized_OnValueChanged__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_DropdownLocalized_UpdateOptions__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf250);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda858);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Events_UnityEvent<int>_AddListener__);
    bRam000000000205a449 = 1;
    method = extraout_x1;
  }
  DropdownLocalized__UpdateOptions(__this,method);
  if (*(int *)(_DAT_01edf250 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  a = *(System_Delegate_o **)(*(long *)(_DAT_01edf250 + 0xb8) + 0x20);
  pSVar2 = (System_Delegate_o *)il2cpp_codegen_object_new(_DAT_01edb680);
  System_Action___ctor();
  pSVar2 = System_Delegate__Combine(a,pSVar2,(MethodInfo *)0x0);
  pSVar1 = _DAT_01edb680;
  if (pSVar2 != (System_Delegate_o *)0x0) {
    if (pSVar2->klass == _DAT_01edb680) {
      *(System_Delegate_o **)(*(long *)(_DAT_01edf250 + 0xb8) + 0x20) = pSVar2;
      if (pSVar2->klass == pSVar1) goto LAB_00e779c4;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_invalid_cast_exception();
  }
  *(undefined8 *)(*(long *)(_DAT_01edf250 + 0xb8) + 0x20) = 0;
LAB_00e779c4:
  pUVar3 = (__this->fields).dropdown;
  if (pUVar3 != (UnityEngine_UI_Dropdown_o *)0x0) {
    __this_00 = (pUVar3->fields).m_OnValueChanged;
    call = (UnityEngine_Events_UnityAction_T0__o *)il2cpp_codegen_object_new(_DAT_01eda858);
    UnityEngine_Events_UnityAction<__Il2CppFullySharedGenericType>___ctor();
    if (__this_00 != (UnityEngine_UI_Dropdown_DropdownEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent<__Il2CppFullySharedGenericType>__AddListener
                ((UnityEngine_Events_UnityEvent_T0__o *)__this_00,call,
                 _Method_UnityEngine_Events_UnityEvent<int>_AddListener__);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== DropdownLocalized$$UpdateOptions  @ VA 0xE77A28 (file offset 0xE73A28)
// il2cpp signature: void DropdownLocalized__UpdateOptions (DropdownLocalized_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DropdownLocalized__UpdateOptions(DropdownLocalized_o *__this,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  _union_90116 name;
  bool bVar4;
  System_Collections_Generic_List_string__o *options;
  UnityEngine_UI_Dropdown_o *pUVar5;
  System_Collections_Generic_List_string__o *__this_00;
  long lVar6;
  long lVar7;
  undefined8 uVar8;
  System_String_o *pSVar9;
  MethodInfo *extraout_x1;
  System_Collections_Generic_List_T__o *pSStack_88;
  System_Collections_Generic_List_T__c *pSStack_80;
  Il2CppType *pIStack_78;
  undefined1 auStack_70 [32];
  _union_90116 _Stack_48;
  
  if ((bRam000000000205a44a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf250);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9380);
    bRam000000000205a44a = 1;
    method = extraout_x1;
  }
  auStack_70._0_8_ = (System_Collections_Generic_List_T__o *)0x0;
  auStack_70._8_8_ = (System_Collections_Generic_List_T__c *)0x0;
  auStack_70._16_8_ = (Il2CppType *)0x0;
  options = (System_Collections_Generic_List_string__o *)
            il2cpp_codegen_object_new(_DAT_01ed9380,method);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_List_T__o *)options,
             _Method_System_Collections_Generic_List<string>__ctor__);
  pUVar5 = (__this->fields).dropdown;
  if (pUVar5 != (UnityEngine_UI_Dropdown_o *)0x0) {
    UnityEngine_UI_Dropdown__ClearOptions(pUVar5,(MethodInfo *)0x0);
    __this_00 = (__this->fields).optionPhraseNames;
    if (__this_00 != (System_Collections_Generic_List_string__o *)0x0) {
      System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
                ((System_Collections_Generic_List_Enumerator_T__o *)
                 &Method_System_Collections_Generic_List<string>_GetEnumerator__,
                 (System_Collections_Generic_List_T__o *)__this_00,(MethodInfo_1017A40 *)&pSStack_88
                );
      auStack_70._16_8_ = pIStack_78;
      auStack_70._8_8_ = pSStack_80;
      auStack_70._0_8_ = pSStack_88;
      pSStack_88 = (System_Collections_Generic_List_T__o *)0x0;
      pSStack_80 = (System_Collections_Generic_List_T__c *)auStack_70;
      while (bVar4 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                               ((System_Collections_Generic_List_Enumerator_T__o *)auStack_70,
                                _Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__
                               ),
            lVar3 = _Method_System_Collections_Generic_List_Enumerator<string>_get_Current__, bVar4)
      {
        lVar6 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<string>_get_Current__ +
                         0x20);
        uVar2 = *(ushort *)(lVar6 + 0x135);
        lVar7 = lVar6;
        if ((uVar2 & 1) == 0) {
          lVar7 = func_0x00d58bd8();
          lVar6 = *(long *)(lVar3 + 0x20);
          uVar2 = *(ushort *)(lVar6 + 0x135);
        }
        uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar7 + 0xc0) + 0x10) + 0xfc);
        if ((uVar2 & 1) == 0) {
          lVar6 = func_0x00d58bd8();
        }
        uVar8 = il2cpp_codegen_get_instance_field_address
                          (auStack_70,
                           *(long *)(*(long *)(*(long *)(lVar6 + 0xc0) + 8) + 0x80) + 0x60);
        func_0x01d1c5e0(&_Stack_48,uVar8,uVar1);
        name = _Stack_48;
        if (*(int *)(_DAT_01edf250 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        pSVar9 = Lean_Localization_LeanLocalization__GetTranslationText
                           ((System_String_o *)name.genericMethod,(System_String_o *)0x0,
                            (MethodInfo *)0x0);
        if (options == (System_Collections_Generic_List_string__o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception(pSVar9,pSVar9);
        }
        func_0x00e271f8(options,pSVar9,_Method_System_Collections_Generic_List<string>_Add__);
      }
      System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
                ((System_Collections_Generic_List_Enumerator_T__o *)auStack_70,
                 _Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
      pUVar5 = (__this->fields).dropdown;
      if (pUVar5 != (UnityEngine_UI_Dropdown_o *)0x0) {
        UnityEngine_UI_Dropdown__AddOptions(pUVar5,options,(MethodInfo *)0x0);
        pUVar5 = (__this->fields).dropdown;
        if (pUVar5 != (UnityEngine_UI_Dropdown_o *)0x0) {
          UnityEngine_UI_Dropdown__set_value
                    (pUVar5,(__this->fields).currentOption,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== DropdownLocalized$$OnValueChanged  @ VA 0xE77CB8 (file offset 0xE73CB8)
// il2cpp signature: void DropdownLocalized__OnValueChanged (DropdownLocalized_o* __this, int32_t index, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DropdownLocalized__OnValueChanged(DropdownLocalized_o *__this,int32_t index,MethodInfo *method)

{
  (__this->fields).currentOption = index;
  return;
}



// ===== DropdownLocalized$$.ctor  @ VA 0xE77CC0 (file offset 0xE73CC0)
// il2cpp signature: void DropdownLocalized___ctor (DropdownLocalized_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DropdownLocalized___ctor(DropdownLocalized_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


