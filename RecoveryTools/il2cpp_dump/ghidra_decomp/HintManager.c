// Ghidra 11.4.2 decompilation of IL2CPP class HintManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== HintManager$$Done  @ VA 0xE53DA0 (file offset 0xE4FDA0)
// il2cpp signature: void HintManager__Done (HintManager_o* __this, System_String_o* hintId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintManager__Done(HintManager_o *__this,System_String_o *hintId,MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  System_String_o *extraout_x1;
  System_String_o *pSVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar2;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  long lStack_28;
  
  pSVar1 = hintId;
  if ((bRam000000000205a36f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_Hint>_get_Item__);
    bRam000000000205a36f = 1;
    pSVar1 = extraout_x1;
  }
  __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(__this->fields)._hints;
  UVar2.monitor = pSVar1;
  UVar2.klass = __this_00;
  if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
    key.monitor = &lStack_28;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)hintId;
    UVar2 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key,
                       _Method_System_Collections_Generic_Dictionary<string,_Hint>_get_Item__);
    if (lStack_28 != 0) {
      *(undefined1 *)(lStack_28 + 0x10) = 1;
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(UVar2.klass,UVar2.monitor);
}



// ===== HintManager$$Test  @ VA 0xE61290 (file offset 0xE5D290)
// il2cpp signature: void HintManager__Test (HintManager_o* __this, System_String_o* endHintId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintManager__Test(HintManager_o *__this,System_String_o *endHintId,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  System_Collections_Generic_List_T__c *hintId;
  bool bVar4;
  System_Collections_Generic_List_string__o *__this_00;
  long lVar5;
  long lVar6;
  undefined8 uVar7;
  MethodInfo *extraout_x1;
  MethodInfo *pMVar8;
  undefined1 auStack_58 [16];
  Il2CppObject *pIStack_48;
  System_Collections_Generic_List_T__c *pSStack_38;
  
  pMVar8 = (MethodInfo *)endHintId;
  if ((bRam000000000205a370 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_GetEnumerator__);
    bRam000000000205a370 = 1;
    pMVar8 = extraout_x1;
  }
  auStack_58._0_8_ = (System_Collections_Generic_List_T__o *)0x0;
  auStack_58._8_8_ = (Il2CppMethodPointer)0x0;
  pIStack_48 = (Il2CppObject *)0x0;
  HintManager__Init(__this,pMVar8);
  __this_00 = (__this->fields)._hintIds;
  if (__this_00 == (System_Collections_Generic_List_string__o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
            ((System_Collections_Generic_List_Enumerator_T__o *)
             &Method_System_Collections_Generic_List<string>_GetEnumerator__,
             (System_Collections_Generic_List_T__o *)__this_00,(MethodInfo_1017A40 *)auStack_58);
  while (bVar4 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                           ((System_Collections_Generic_List_Enumerator_T__o *)auStack_58,
                            _Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__),
        lVar3 = _Method_System_Collections_Generic_List_Enumerator<string>_get_Current__, bVar4) {
    lVar5 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<string>_get_Current__ +
                     0x20);
    uVar2 = *(ushort *)(lVar5 + 0x135);
    lVar6 = lVar5;
    if ((uVar2 & 1) == 0) {
      lVar6 = func_0x00d58bd8();
      lVar5 = *(long *)(lVar3 + 0x20);
      uVar2 = *(ushort *)(lVar5 + 0x135);
    }
    uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar6 + 0xc0) + 0x10) + 0xfc);
    if ((uVar2 & 1) == 0) {
      lVar5 = func_0x00d58bd8();
    }
    uVar7 = il2cpp_codegen_get_instance_field_address
                      (auStack_58,*(long *)(*(long *)(*(long *)(lVar5 + 0xc0) + 8) + 0x80) + 0x60);
    func_0x01d1c5e0(&pSStack_38,uVar7,uVar1);
    hintId = pSStack_38;
    pMVar8 = (MethodInfo *)0x0;
    bVar4 = System_String__op_Equality((System_String_o *)pSStack_38,endHintId,(MethodInfo *)0x0);
    if (bVar4) break;
    HintManager__Done(__this,(System_String_o *)hintId,pMVar8);
  }
  System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
            ((System_Collections_Generic_List_Enumerator_T__o *)auStack_58,
             _Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
  return;
}



// ===== HintManager$$get_Hints  @ VA 0xE64310 (file offset 0xE60310)
// il2cpp signature: System_Collections_Generic_Dictionary_string__Hint__o* HintManager__get_Hints (HintManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_Dictionary_string__Hint__o *
HintManager__get_Hints(HintManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._hints;
}



// ===== HintManager$$Init  @ VA 0xE64318 (file offset 0xE60318)
// il2cpp signature: void HintManager__Init (HintManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintManager__Init(HintManager_o *__this,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  Il2CppClass *pIVar4;
  bool bVar5;
  System_Collections_Generic_Dictionary_string__Hint__o *pSVar6;
  System_Collections_Generic_List_string__o *__this_00;
  Il2CppObject *__this_01;
  long lVar7;
  long lVar8;
  undefined8 uVar9;
  System_Func_TSource__bool__o *predicate;
  Hint_o *__this_02;
  MethodInfo *extraout_x1;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  HintInfo_array *source;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar10;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar11;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  System_Collections_Generic_List_T__o *pSStack_98;
  System_Collections_Generic_List_T__c *pSStack_90;
  Il2CppType *pIStack_88;
  undefined1 auStack_80 [8];
  System_Collections_Generic_List_T__c *pSStack_78;
  Il2CppType *pIStack_70;
  Il2CppClass *pIStack_68;
  
  if ((bRam000000000205a36d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_Hint>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_Hint>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6af0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Single<HintInfo>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7a38);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edde58);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_HintManager_<>c__DisplayClass5_0_<Init>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&HintManager_<>c__DisplayClass5_0_TypeInfo);
    bRam000000000205a36d = 1;
    method = extraout_x1;
  }
  auStack_80 = (undefined1  [8])0x0;
  pSStack_78 = (System_Collections_Generic_List_T__c *)0x0;
  pIStack_70 = (Il2CppType *)0x0;
  pSVar6 = (System_Collections_Generic_Dictionary_string__Hint__o *)
           il2cpp_codegen_object_new(_DAT_01ed6af0,method);
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar6,
             _Method_System_Collections_Generic_Dictionary<string,_Hint>__ctor__);
  __this_00 = (__this->fields)._hintIds;
  (__this->fields)._hints = pSVar6;
  if (__this_00 == (System_Collections_Generic_List_string__o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
            ((System_Collections_Generic_List_Enumerator_T__o *)
             &Method_System_Collections_Generic_List<string>_GetEnumerator__,
             (System_Collections_Generic_List_T__o *)__this_00,(MethodInfo_1017A40 *)&pSStack_98);
  pIStack_70 = pIStack_88;
  pSStack_78 = pSStack_90;
  auStack_80 = (undefined1  [8])pSStack_98;
  pSStack_98 = (System_Collections_Generic_List_T__o *)0x0;
  pSStack_90 = (System_Collections_Generic_List_T__c *)auStack_80;
  while( true ) {
    bVar5 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                      ((System_Collections_Generic_List_Enumerator_T__o *)auStack_80,
                       _Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__);
    if (!bVar5) {
      System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
                ((System_Collections_Generic_List_Enumerator_T__o *)auStack_80,
                 _Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
      return;
    }
    __this_01 = (Il2CppObject *)
                il2cpp_codegen_object_new(_HintManager_<>c__DisplayClass5_0_TypeInfo);
    System_Object___ctor(__this_01,(MethodInfo *)0x0);
    lVar3 = _Method_System_Collections_Generic_List_Enumerator<string>_get_Current__;
    lVar7 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<string>_get_Current__ +
                     0x20);
    uVar2 = *(ushort *)(lVar7 + 0x135);
    lVar8 = lVar7;
    if ((uVar2 & 1) == 0) {
      lVar8 = func_0x00d58bd8();
      lVar7 = *(long *)(lVar3 + 0x20);
      uVar2 = *(ushort *)(lVar7 + 0x135);
    }
    uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar8 + 0xc0) + 0x10) + 0xfc);
    if ((uVar2 & 1) == 0) {
      lVar7 = func_0x00d58bd8();
    }
    uVar9 = il2cpp_codegen_get_instance_field_address
                      (auStack_80,*(long *)(*(long *)(*(long *)(lVar7 + 0xc0) + 8) + 0x80) + 0x60);
    func_0x01d1c5e0(&pIStack_68,uVar9,uVar1);
    uVar9 = _DAT_01ed7a38;
    if (__this_01 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_01[1].klass = pIStack_68;
    source = (__this->fields).hintsInfo;
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(uVar9);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    UVar11 = System_Linq_Enumerable__Single<__Il2CppFullySharedGenericType>
                       ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                        (MethodInfo_F1E490 *)&pIStack_68);
    pIVar4 = pIStack_68;
    if (pIStack_68 == (Il2CppClass *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(UVar11.klass,UVar11.monitor);
    }
    pSVar6 = (__this->fields)._hints;
    pUVar10 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(pIStack_68->_1).namespaze;
    __this_02 = (Hint_o *)il2cpp_codegen_object_new(_DAT_01edde58);
    Hint___ctor(__this_02,(MethodInfo *)0x0);
    if (__this_02 == (Hint_o *)0x0) break;
    (__this_02->fields).isDone = false;
    (__this_02->fields).hintInfo = (HintInfo_o *)pIVar4;
    if (pSVar6 == (System_Collections_Generic_Dictionary_string__Hint__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UVar11.monitor = __this_02;
    UVar11.klass = pUVar10;
    value.monitor = in_x4;
    value.klass = _Method_System_Collections_Generic_Dictionary<string,_Hint>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar6,UVar11,value,in_x5);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HintManager.<>c__DisplayClass5_0$$.ctor  @ VA 0xE64664 (file offset 0xE60664)
// il2cpp signature: void HintManager___c__DisplayClass5_0___ctor (HintManager___c__DisplayClass5_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintManager_<>c__DisplayClass5_0___ctor
               (HintManager___c__DisplayClass5_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== HintManager$$NextHint  @ VA 0xE6466C (file offset 0xE6066C)
// il2cpp signature: Hint_o* HintManager__NextHint (HintManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Hint_o * HintManager__NextHint(HintManager_o *__this,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  undefined8 uVar4;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  long lVar5;
  System_Collections_Generic_Dictionary_string__Hint__o *source;
  System_Func_TSource__bool__o *predicate;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar6;
  undefined1 auVar7 [16];
  Hint_o *pHStack_60;
  Il2CppMethodPointer pIStack_58;
  Hint_o *pHStack_50;
  Il2CppMethodPointer pIStack_48;
  
  if ((bRam000000000205a36e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_First<KeyValuePair<string,_Hint>>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7770);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<string,_Hint>_get_Value__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HintManager_<>c_<NextHint>b__6_0__);
    il2cpp_codegen_initialize_runtime_metadata(&HintManager_<>c_TypeInfo);
    bRam000000000205a36e = 1;
    method = extraout_x1;
  }
  source = (__this->fields)._hints;
  pHStack_60 = (Hint_o *)0x0;
  pIStack_58 = (Il2CppMethodPointer)0x0;
  if (*(int *)(_HintManager_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_HintManager_<>c_TypeInfo,method);
    method = extraout_x1_00;
  }
  predicate = *(System_Func_TSource__bool__o **)(*(long *)(_HintManager_<>c_TypeInfo + 0xb8) + 8);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(_HintManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_HintManager_<>c_TypeInfo,method);
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7770);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_HintManager_<>c_TypeInfo + 0xb8) + 8) = predicate;
  }
  UVar6 = System_Linq_Enumerable__First<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                     (MethodInfo_F1A9DC *)&stack0xffffffffffffffb0);
  lVar3 = _Method_System_Collections_Generic_KeyValuePair<string,_Hint>_get_Value__;
  lVar5 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<string,_Hint>_get_Value__ + 0x20
                   );
  auVar7._8_8_ = UVar6.monitor;
  auVar7._0_8_ = lVar5;
  pIStack_58 = pIStack_48;
  pHStack_60 = pHStack_50;
  uVar2 = *(ushort *)(lVar5 + 0x135);
  if ((uVar2 & 1) == 0) {
    auVar7 = func_0x00d58bd8(lVar5,UVar6.monitor);
    lVar5 = *(long *)(lVar3 + 0x20);
    uVar2 = *(ushort *)(lVar5 + 0x135);
  }
  uVar1 = *(undefined4 *)(*(long *)(*(long *)(auVar7._0_8_ + 0xc0) + 0x10) + 0xfc);
  if ((uVar2 & 1) == 0) {
    lVar5 = func_0x00d58bd8(lVar5,auVar7._8_8_);
  }
  uVar4 = il2cpp_codegen_get_instance_field_address
                    (&pHStack_60,*(long *)(*(long *)(*(long *)(lVar5 + 0xc0) + 8) + 0x80) + 0x20);
  func_0x01d1c5e0(&stack0xffffffffffffffb0,uVar4,uVar1);
  return pHStack_50;
}



// ===== HintManager$$LoadProgress  @ VA 0xE64810 (file offset 0xE60810)
// il2cpp signature: void HintManager__LoadProgress (HintManager_o* __this, System_Collections_Generic_List_string__o* usedHints, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintManager__LoadProgress
               (HintManager_o *__this,System_Collections_Generic_List_string__o *usedHints,
               MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  bool bVar4;
  long lVar5;
  long lVar6;
  undefined8 uVar7;
  System_Collections_Generic_Dictionary_string__Hint__o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar8;
  undefined1 auStack_60 [16];
  Il2CppObject *pIStack_50;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_48;
  
  method_00 = (MethodInfo *)usedHints;
  if ((bRam000000000205a371 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_Hint>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_GetEnumerator__);
    bRam000000000205a371 = 1;
    method_00 = extraout_x1;
  }
  auStack_60._0_8_ = (System_Collections_Generic_List_T__o *)0x0;
  auStack_60._8_8_ = (Il2CppMethodPointer)0x0;
  pIStack_50 = (Il2CppObject *)0x0;
  HintManager__Init(__this,method_00);
  if (usedHints == (System_Collections_Generic_List_string__o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
            ((System_Collections_Generic_List_Enumerator_T__o *)
             &Method_System_Collections_Generic_List<string>_GetEnumerator__,
             (System_Collections_Generic_List_T__o *)usedHints,(MethodInfo_1017A40 *)auStack_60);
  while( true ) {
    bVar4 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                      ((System_Collections_Generic_List_Enumerator_T__o *)auStack_60,
                       _Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__);
    lVar3 = _Method_System_Collections_Generic_List_Enumerator<string>_get_Current__;
    if (!bVar4) {
      System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
                ((System_Collections_Generic_List_Enumerator_T__o *)auStack_60,
                 _Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
      return;
    }
    lVar5 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<string>_get_Current__ +
                     0x20);
    uVar2 = *(ushort *)(lVar5 + 0x135);
    lVar6 = lVar5;
    if ((uVar2 & 1) == 0) {
      lVar6 = func_0x00d58bd8();
      lVar5 = *(long *)(lVar3 + 0x20);
      uVar2 = *(ushort *)(lVar5 + 0x135);
    }
    uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar6 + 0xc0) + 0x10) + 0xfc);
    if ((uVar2 & 1) == 0) {
      lVar5 = func_0x00d58bd8();
    }
    uVar7 = il2cpp_codegen_get_instance_field_address
                      (auStack_60,*(long *)(*(long *)(*(long *)(lVar5 + 0xc0) + 8) + 0x80) + 0x60);
    func_0x01d1c5e0(&pUStack_48,uVar7,uVar1);
    __this_00 = (__this->fields)._hints;
    if (__this_00 == (System_Collections_Generic_Dictionary_string__Hint__o *)0x0) break;
    UVar8.monitor = &pUStack_48;
    UVar8.klass = pUStack_48;
    UVar8 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,UVar8,
                       _Method_System_Collections_Generic_Dictionary<string,_Hint>_get_Item__);
    if (pUStack_48 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(UVar8.klass,UVar8.monitor);
    }
    *(undefined1 *)&(pUStack_48->_1).name = 1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HintManager$$GetPercentProgress  @ VA 0xE64A08 (file offset 0xE60A08)
// il2cpp signature: int32_t HintManager__GetPercentProgress (HintManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t HintManager__GetPercentProgress(HintManager_o *__this,MethodInfo *method)

{
  int iVar1;
  int32_t iVar2;
  int32_t iVar3;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  System_Collections_Generic_Dictionary_string__Hint__o *pSVar4;
  System_Func_TSource__bool__o *predicate;
  
  if ((bRam000000000205a372 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_Hint>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Count<KeyValuePair<string,_Hint>>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7770);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_HintManager_<>c_<GetPercentProgress>b__10_0__);
    il2cpp_codegen_initialize_runtime_metadata(&HintManager_<>c_TypeInfo);
    bRam000000000205a372 = 1;
    method = extraout_x1;
  }
  pSVar4 = (__this->fields)._hints;
  if (*(int *)(_HintManager_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_HintManager_<>c_TypeInfo,method);
    method = extraout_x1_00;
  }
  predicate = *(System_Func_TSource__bool__o **)(*(long *)(_HintManager_<>c_TypeInfo + 0xb8) + 0x10)
  ;
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(_HintManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_HintManager_<>c_TypeInfo,method);
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7770);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_HintManager_<>c_TypeInfo + 0xb8) + 0x10) =
         predicate;
  }
  iVar2 = System_Linq_Enumerable__Count<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)pSVar4,predicate,
                     _Method_System_Linq_Enumerable_Count<KeyValuePair<string,_Hint>>__);
  pSVar4 = (__this->fields)._hints;
  if (pSVar4 != (System_Collections_Generic_Dictionary_string__Hint__o *)0x0) {
    iVar3 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Count
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar4,
                       _Method_System_Collections_Generic_Dictionary<string,_Hint>_get_Count__);
    iVar1 = 0;
    if (iVar3 != 0) {
      iVar1 = (iVar2 * 100) / iVar3;
    }
    return iVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HintManager$$.ctor  @ VA 0xE64B44 (file offset 0xE60B44)
// il2cpp signature: void HintManager___ctor (HintManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintManager___ctor(HintManager_o *__this,MethodInfo *method)

{
  System_Collections_Generic_List_string__o *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a373 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9380);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4831);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10253);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4813);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10255);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4851);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10254);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4839);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4868);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4853);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10250);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10233);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10239);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10247);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10256);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10245);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4321);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10251);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10260);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_9493);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10246);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10237);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4854);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4830);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10235);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8105);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4836);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4834);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10259);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4812);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4855);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10258);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4878);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5078);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10234);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10249);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10261);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4810);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4605);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4852);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4858);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4806);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4548);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10240);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4832);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10238);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4668);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10248);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4809);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4824);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4816);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10257);
    bRam000000000205a373 = 1;
    method = extraout_x1;
  }
  __this_00 = (System_Collections_Generic_List_string__o *)
              il2cpp_codegen_object_new(_DAT_01ed9380,method);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_List_T__o *)__this_00,
             _Method_System_Collections_Generic_List<string>__ctor__);
  if (__this_00 != (System_Collections_Generic_List_string__o *)0x0) {
    func_0x00e271f8(__this_00,_StringLiteral_5078,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4830,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10245,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4858,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10260,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4809,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10234,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4810,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10235,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10239,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4832,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10247,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4605,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_8105,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_9493,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4668,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4548,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4824,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10254,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4868,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10261,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4816,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10240,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4839,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4321,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4831,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10246,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4836,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10251,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4851,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10253,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4806,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4852,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4853,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4854,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4855,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10255,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10256,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10257,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10258,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10259,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4813,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4812,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4834,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10237,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10238,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10250,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10248,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10249,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_4878,
                    _Method_System_Collections_Generic_List<string>_Add__);
    func_0x00e271f8(__this_00,_StringLiteral_10233,
                    _Method_System_Collections_Generic_List<string>_Add__);
    (__this->fields)._hintIds = __this_00;
    UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HintManager.<>c$$.cctor  @ VA 0xE65328 (file offset 0xE61328)
// il2cpp signature: void HintManager___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintManager_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a374 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&HintManager_<>c_TypeInfo);
    bRam000000000205a374 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_HintManager_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_HintManager_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== HintManager.<>c$$.ctor  @ VA 0xE65384 (file offset 0xE61384)
// il2cpp signature: void HintManager___c___ctor (HintManager___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintManager_<>c___ctor(HintManager___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== HintManager.<>c$$<NextHint>b__6_0  @ VA 0xE6538C (file offset 0xE6138C)
// il2cpp signature: bool HintManager___c___NextHint_b__6_0 (HintManager___c_o* __this, System_Collections_Generic_KeyValuePair_string__Hint__o x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HintManager_<>c__<NextHint>b__6_0
               (HintManager___c_o *__this,System_Collections_Generic_KeyValuePair_string__Hint__o x,
               MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  long lVar4;
  undefined8 uVar5;
  long lVar6;
  System_String_o *pSStack_30;
  Hint_o *pHStack_28;
  long lStack_18;
  
  pHStack_28 = x.fields.value;
  pSStack_30 = x.fields.key;
  if ((bRam000000000205a375 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<string,_Hint>_get_Value__);
    bRam000000000205a375 = 1;
  }
  lVar3 = _Method_System_Collections_Generic_KeyValuePair<string,_Hint>_get_Value__;
  lVar6 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<string,_Hint>_get_Value__ + 0x20
                   );
  uVar2 = *(ushort *)(lVar6 + 0x135);
  lVar4 = lVar6;
  if ((uVar2 & 1) == 0) {
    lVar6 = func_0x00d58bd8(lVar6);
    uVar2 = *(ushort *)(*(long *)(lVar3 + 0x20) + 0x135);
    lVar4 = *(long *)(lVar3 + 0x20);
  }
  uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar6 + 0xc0) + 0x10) + 0xfc);
  if ((uVar2 & 1) == 0) {
    lVar4 = func_0x00d58bd8(lVar4);
  }
  uVar5 = il2cpp_codegen_get_instance_field_address
                    (&pSStack_30,*(long *)(*(long *)(*(long *)(lVar4 + 0xc0) + 8) + 0x80) + 0x20);
  func_0x01d1c5e0(&lStack_18,uVar5,uVar1);
  if (lStack_18 == 0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return *(char *)(lStack_18 + 0x10) == '\0';
}



// ===== HintManager.<>c$$<GetPercentProgress>b__10_0  @ VA 0xE65460 (file offset 0xE61460)
// il2cpp signature: bool HintManager___c___GetPercentProgress_b__10_0 (HintManager___c_o* __this, System_Collections_Generic_KeyValuePair_string__Hint__o x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HintManager_<>c__<GetPercentProgress>b__10_0
               (HintManager___c_o *__this,System_Collections_Generic_KeyValuePair_string__Hint__o x,
               MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  long lVar4;
  undefined8 uVar5;
  long lVar6;
  System_String_o *pSStack_30;
  Hint_o *pHStack_28;
  long lStack_18;
  
  pHStack_28 = x.fields.value;
  pSStack_30 = x.fields.key;
  if ((bRam000000000205a376 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<string,_Hint>_get_Value__);
    bRam000000000205a376 = 1;
  }
  lVar3 = _Method_System_Collections_Generic_KeyValuePair<string,_Hint>_get_Value__;
  lVar6 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<string,_Hint>_get_Value__ + 0x20
                   );
  uVar2 = *(ushort *)(lVar6 + 0x135);
  lVar4 = lVar6;
  if ((uVar2 & 1) == 0) {
    lVar6 = func_0x00d58bd8(lVar6);
    uVar2 = *(ushort *)(*(long *)(lVar3 + 0x20) + 0x135);
    lVar4 = *(long *)(lVar3 + 0x20);
  }
  uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar6 + 0xc0) + 0x10) + 0xfc);
  if ((uVar2 & 1) == 0) {
    lVar4 = func_0x00d58bd8(lVar4);
  }
  uVar5 = il2cpp_codegen_get_instance_field_address
                    (&pSStack_30,*(long *)(*(long *)(*(long *)(lVar4 + 0xc0) + 8) + 0x80) + 0x20);
  func_0x01d1c5e0(&lStack_18,uVar5,uVar1);
  if (lStack_18 == 0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return (bool)*(undefined1 *)(lStack_18 + 0x10);
}



// ===== HintManager.<>c__DisplayClass5_0$$<Init>b__0  @ VA 0xE6552C (file offset 0xE6152C)
// il2cpp signature: bool HintManager___c__DisplayClass5_0___Init_b__0 (HintManager___c__DisplayClass5_0_o* __this, HintInfo_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HintManager_<>c__DisplayClass5_0__<Init>b__0
               (HintManager___c__DisplayClass5_0_o *__this,HintInfo_o *x,MethodInfo *method)

{
  bool bVar1;
  
  if (x != (HintInfo_o *)0x0) {
    bVar1 = System_String__op_Equality((x->fields).hintId,(__this->fields).hintId,(MethodInfo *)0x0)
    ;
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


