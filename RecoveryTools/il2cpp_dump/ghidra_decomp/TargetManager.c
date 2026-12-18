// Ghidra 11.4.2 decompilation of IL2CPP class TargetManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== TargetManager$$LoadProgress  @ VA 0xE71D1C (file offset 0xE6DD1C)
// il2cpp signature: void TargetManager__LoadProgress (TargetManager_o* __this, System_Collections_Generic_List_string__o* completedTargets, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetManager__LoadProgress
               (TargetManager_o *__this,System_Collections_Generic_List_string__o *completedTargets,
               MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  bool bVar4;
  long lVar5;
  long lVar6;
  undefined8 uVar7;
  System_Collections_Generic_Dictionary_string__bool__o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  void *in_x4;
  MethodInfo_FC7F20 *in_x5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  undefined1 auStack_60 [16];
  Il2CppObject *pIStack_50;
  undefined1 uStack_48;
  undefined7 uStack_47;
  
  method_00 = (MethodInfo *)completedTargets;
  if ((bRam000000000205a436 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_bool>_set_Item__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_GetEnumerator__);
    bRam000000000205a436 = 1;
    method_00 = extraout_x1;
  }
  auStack_60._0_8_ = (System_Collections_Generic_List_T__o *)0x0;
  auStack_60._8_8_ = (Il2CppMethodPointer)0x0;
  pIStack_50 = (Il2CppObject *)0x0;
  TargetManager__Init(__this,method_00);
  if (completedTargets != (System_Collections_Generic_List_string__o *)0x0) {
    System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
              ((System_Collections_Generic_List_Enumerator_T__o *)
               &Method_System_Collections_Generic_List<string>_GetEnumerator__,
               (System_Collections_Generic_List_T__o *)completedTargets,
               (MethodInfo_1017A40 *)auStack_60);
    while (bVar4 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                             ((System_Collections_Generic_List_Enumerator_T__o *)auStack_60,
                              _Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__)
          , lVar3 = _Method_System_Collections_Generic_List_Enumerator<string>_get_Current__, bVar4)
    {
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
                        (auStack_60,*(long *)(*(long *)(*(long *)(lVar5 + 0xc0) + 8) + 0x80) + 0x60)
      ;
      func_0x01d1c5e0(&uStack_48,uVar7,uVar1);
      __this_00 = (__this->fields)._targets;
      if (__this_00 == (System_Collections_Generic_Dictionary_string__bool__o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      key.klass._1_7_ = uStack_47;
      key.klass._0_1_ = uStack_48;
      uStack_48 = 1;
      key.monitor = &uStack_48;
      value.monitor = in_x4;
      value.klass = _Method_System_Collections_Generic_Dictionary<string,_bool>_set_Item__;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__set_Item
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key,value,in_x5)
      ;
    }
    System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
              ((System_Collections_Generic_List_Enumerator_T__o *)auStack_60,
               _Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
  }
  return;
}



// ===== TargetManager$$get_Targets  @ VA 0xE752F8 (file offset 0xE712F8)
// il2cpp signature: System_Collections_Generic_Dictionary_string__bool__o* TargetManager__get_Targets (TargetManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_Dictionary_string__bool__o *
TargetManager__get_Targets(TargetManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._targets;
}



// ===== TargetManager$$get_IsFirstTarget  @ VA 0xE75300 (file offset 0xE71300)
// il2cpp signature: bool TargetManager__get_IsFirstTarget (TargetManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TargetManager__get_IsFirstTarget(TargetManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._IsFirstTarget_k__BackingField;
}



// ===== TargetManager$$set_IsFirstTarget  @ VA 0xE75308 (file offset 0xE71308)
// il2cpp signature: void TargetManager__set_IsFirstTarget (TargetManager_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetManager__set_IsFirstTarget(TargetManager_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._IsFirstTarget_k__BackingField = value;
  return;
}



// ===== TargetManager$$Init  @ VA 0xE75310 (file offset 0xE71310)
// il2cpp signature: void TargetManager__Init (TargetManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetManager__Init(TargetManager_o *__this,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  bool bVar4;
  System_Collections_Generic_Dictionary_string__bool__o *pSVar5;
  System_Collections_Generic_Dictionary_string__int__o *__this_00;
  long lVar6;
  long lVar7;
  undefined8 uVar8;
  MethodInfo *extraout_x1;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  undefined1 auStack_c0 [72];
  Il2CppRGCTXData *pIStack_78;
  InvokerMethod pIStack_70;
  char *pcStack_68;
  System_Collections_Generic_Dictionary_TKey__TValue__c *pSStack_60;
  
  if ((bRam000000000205a430 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_bool>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_int>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_bool>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6a90);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<string,_int>_get_Key__);
    bRam000000000205a430 = 1;
    method = extraout_x1;
  }
  pSStack_60 = (System_Collections_Generic_Dictionary_TKey__TValue__c *)0x0;
  auStack_c0._48_8_ = (Il2CppType **)0x0;
  auStack_c0._56_8_ = (Il2CppRGCTXData *)0x0;
  pIStack_78 = (Il2CppRGCTXData *)0x0;
  auStack_c0._64_8_ = (void *)0x0;
  pcStack_68 = (char *)0x0;
  pIStack_70 = (InvokerMethod)0x0;
  pSVar5 = (System_Collections_Generic_Dictionary_string__bool__o *)
           il2cpp_codegen_object_new(_DAT_01ed6a90,method);
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar5,
             _Method_System_Collections_Generic_Dictionary<string,_bool>__ctor__);
  __this_00 = (__this->fields)._targetIds;
  (__this->fields)._targets = pSVar5;
  if (__this_00 == (System_Collections_Generic_Dictionary_string__int__o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__GetEnumerator
            ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)
             &Method_System_Collections_Generic_Dictionary<string,_int>_GetEnumerator__,
             (System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,
             (MethodInfo_FC93D0 *)auStack_c0);
  pSStack_60 = (System_Collections_Generic_Dictionary_TKey__TValue__c *)auStack_c0._32_8_;
  pIStack_78 = (Il2CppRGCTXData *)auStack_c0._8_8_;
  pcStack_68 = (char *)auStack_c0._24_8_;
  pIStack_70 = (InvokerMethod)auStack_c0._16_8_;
  while( true ) {
    bVar4 = System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__MoveNext
                      ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)
                       (auStack_c0 + 0x40),
                       _Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_MoveNext__
                      );
    lVar3 = _Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_get_Current__;
    if (!bVar4) {
      System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Dispose
                ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)
                 (auStack_c0 + 0x40),
                 _Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_Dispose__);
      (__this->fields)._IsFirstTarget_k__BackingField = true;
      return;
    }
    lVar6 = *(long *)(
                     _Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_get_Current__
                     + 0x20);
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
                      (auStack_c0 + 0x40,
                       *(long *)(*(long *)(*(long *)(lVar6 + 0xc0) + 8) + 0x80) + 0x60);
    func_0x01d1c5e0(auStack_c0,uVar8,uVar1);
    lVar3 = _Method_System_Collections_Generic_KeyValuePair<string,_int>_get_Key__;
    auStack_c0._48_8_ = CONCAT71(auStack_c0._1_7_,auStack_c0[0]);
    pSVar5 = (__this->fields)._targets;
    lVar6 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<string,_int>_get_Key__ + 0x20)
    ;
    auStack_c0._56_8_ = auStack_c0._8_8_;
    uVar2 = *(ushort *)(lVar6 + 0x135);
    lVar7 = lVar6;
    if ((uVar2 & 1) == 0) {
      lVar7 = func_0x00d58bd8();
      lVar6 = *(long *)(lVar3 + 0x20);
      uVar2 = *(ushort *)(lVar6 + 0x135);
    }
    uVar1 = *(undefined4 *)(**(long **)(lVar7 + 0xc0) + 0xfc);
    if ((uVar2 & 1) == 0) {
      lVar6 = func_0x00d58bd8();
    }
    uVar8 = il2cpp_codegen_get_instance_field_address
                      (auStack_c0 + 0x30,
                       *(undefined8 *)(*(long *)(*(long *)(lVar6 + 0xc0) + 8) + 0x80));
    func_0x01d1c5e0(auStack_c0,uVar8,uVar1);
    if (pSVar5 == (System_Collections_Generic_Dictionary_string__bool__o *)0x0) break;
    key.klass._1_7_ = auStack_c0._1_7_;
    key.klass._0_1_ = auStack_c0[0];
    auStack_c0[0] = 0;
    key.monitor = auStack_c0;
    value.monitor = in_x4;
    value.klass = _Method_System_Collections_Generic_Dictionary<string,_bool>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar5,key,value,in_x5);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TargetManager$$GetNextTarget  @ VA 0xE755D8 (file offset 0xE715D8)
// il2cpp signature: System_String_o* TargetManager__GetNextTarget (TargetManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o * TargetManager__GetNextTarget(TargetManager_o *__this,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  undefined8 uVar4;
  System_String_o *pSVar5;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  long lVar6;
  System_Collections_Generic_Dictionary_string__bool__o *source;
  System_Func_TSource__bool__o *predicate;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar7;
  undefined1 auVar8 [16];
  System_String_o *pSStack_60;
  Il2CppMethodPointer pIStack_58;
  System_String_o *pSStack_50;
  Il2CppMethodPointer pIStack_48;
  
  if ((bRam000000000205a431 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_First<KeyValuePair<string,_bool>>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7760);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Key__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TargetManager_<>c_<GetNextTarget>b__9_0__);
    il2cpp_codegen_initialize_runtime_metadata(&TargetManager_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8760);
    bRam000000000205a431 = 1;
    method = extraout_x1;
  }
  source = (__this->fields)._targets;
  pSStack_60 = (System_String_o *)0x0;
  pIStack_58 = (Il2CppMethodPointer)0x0;
  if (*(int *)(_TargetManager_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_TargetManager_<>c_TypeInfo,method);
    method = extraout_x1_00;
  }
  pSVar5 = _StringLiteral_8760;
  predicate = *(System_Func_TSource__bool__o **)(*(long *)(_TargetManager_<>c_TypeInfo + 0xb8) + 8);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(_TargetManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_TargetManager_<>c_TypeInfo,method);
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7760);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_TargetManager_<>c_TypeInfo + 0xb8) + 8) =
         predicate;
  }
  UVar7 = System_Linq_Enumerable__First<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                     (MethodInfo_F1A9DC *)&stack0xffffffffffffffb0);
  lVar3 = _Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Key__;
  lVar6 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Key__ + 0x20);
  auVar8._8_8_ = UVar7.monitor;
  auVar8._0_8_ = lVar6;
  pIStack_58 = pIStack_48;
  pSStack_60 = pSStack_50;
  uVar2 = *(ushort *)(lVar6 + 0x135);
  if ((uVar2 & 1) == 0) {
    auVar8 = func_0x00d58bd8(lVar6,UVar7.monitor);
    lVar6 = *(long *)(lVar3 + 0x20);
    uVar2 = *(ushort *)(lVar6 + 0x135);
  }
  uVar1 = *(undefined4 *)(**(long **)(auVar8._0_8_ + 0xc0) + 0xfc);
  if ((uVar2 & 1) == 0) {
    lVar6 = func_0x00d58bd8(lVar6,auVar8._8_8_);
  }
  uVar4 = il2cpp_codegen_get_instance_field_address
                    (&pSStack_60,*(undefined8 *)(*(long *)(*(long *)(lVar6 + 0xc0) + 8) + 0x80));
  func_0x01d1c5e0(&stack0xffffffffffffffb0,uVar4,uVar1);
  pSVar5 = System_String__Concat(pSVar5,pSStack_50,(MethodInfo *)0x0);
  return pSVar5;
}



// ===== TargetManager$$GetCoinsForTarget  @ VA 0xE7579C (file offset 0xE7179C)
// il2cpp signature: int32_t TargetManager__GetCoinsForTarget (TargetManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t TargetManager__GetCoinsForTarget(TargetManager_o *__this,MethodInfo *method)

{
  int32_t iVar1;
  undefined4 uVar2;
  ushort uVar3;
  long lVar4;
  undefined8 uVar5;
  System_Collections_Generic_Dictionary_string__int__o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  long lVar6;
  System_Collections_Generic_Dictionary_string__bool__o *source;
  System_Func_TSource__bool__o *predicate;
  float fVar7;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar8;
  undefined1 auVar9 [16];
  undefined8 uStack_70;
  Il2CppMethodPointer pIStack_68;
  int iStack_60;
  undefined4 uStack_5c;
  Il2CppMethodPointer pIStack_58;
  
  if ((bRam000000000205a432 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_int>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_First<KeyValuePair<string,_bool>>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7760);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Key__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_TargetManager_<>c_<GetCoinsForTarget>b__10_0__);
    il2cpp_codegen_initialize_runtime_metadata(&TargetManager_<>c_TypeInfo);
    bRam000000000205a432 = 1;
    method = extraout_x1;
  }
  source = (__this->fields)._targets;
  uStack_70 = 0;
  pIStack_68 = (Il2CppMethodPointer)0x0;
  if (*(int *)(_TargetManager_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_TargetManager_<>c_TypeInfo,method);
    method = extraout_x1_00;
  }
  predicate = *(System_Func_TSource__bool__o **)
               (*(long *)(_TargetManager_<>c_TypeInfo + 0xb8) + 0x10);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(_TargetManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_TargetManager_<>c_TypeInfo,method);
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7760);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_TargetManager_<>c_TypeInfo + 0xb8) + 0x10) =
         predicate;
  }
  UVar8 = System_Linq_Enumerable__First<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                     (MethodInfo_F1A9DC *)&iStack_60);
  lVar4 = _Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Key__;
  lVar6 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Key__ + 0x20);
  auVar9._8_8_ = UVar8.monitor;
  auVar9._0_8_ = lVar6;
  pIStack_68 = pIStack_58;
  uVar3 = *(ushort *)(lVar6 + 0x135);
  if ((uVar3 & 1) == 0) {
    auVar9 = func_0x00d58bd8(lVar6,UVar8.monitor);
    lVar6 = *(long *)(lVar4 + 0x20);
    uVar3 = *(ushort *)(lVar6 + 0x135);
  }
  uVar2 = *(undefined4 *)(**(long **)(auVar9._0_8_ + 0xc0) + 0xfc);
  if ((uVar3 & 1) == 0) {
    lVar6 = func_0x00d58bd8(lVar6,auVar9._8_8_);
  }
  uVar5 = il2cpp_codegen_get_instance_field_address
                    (&uStack_70,*(undefined8 *)(*(long *)(*(long *)(lVar6 + 0xc0) + 8) + 0x80));
  func_0x01d1c5e0(&iStack_60,uVar5,uVar2);
  __this_00 = (__this->fields)._targetIds;
  if (__this_00 != (System_Collections_Generic_Dictionary_string__int__o *)0x0) {
    UVar8.klass._4_4_ = uStack_5c;
    UVar8.klass._0_4_ = iStack_60;
    UVar8.monitor = &iStack_60;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,UVar8,
               _Method_System_Collections_Generic_Dictionary<string,_int>_get_Item__);
    fVar7 = DifficultySettings__GetCoinsCoeff((MethodInfo *)0x0);
    iVar1 = -0x80000000;
    if (fVar7 * (float)iStack_60 != INFINITY) {
      iVar1 = (int)(fVar7 * (float)iStack_60);
    }
    return iVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TargetManager$$Done  @ VA 0xE7599C (file offset 0xE7199C)
// il2cpp signature: void TargetManager__Done (TargetManager_o* __this, System_String_o* doneTargetId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetManager__Done(TargetManager_o *__this,System_String_o *doneTargetId,MethodInfo *method)

{
  int32_t count;
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  bool bVar4;
  System_Collections_Generic_Dictionary_string__bool__o *pSVar5;
  System_Collections_Generic_Dictionary_string__int__o *pSVar6;
  long lVar7;
  long lVar8;
  undefined8 uVar9;
  System_Action_o *action;
  void *in_x4;
  MethodInfo_FC7F20 *in_x5;
  GeneralProgressManager_o *__this_00;
  float fVar10;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  undefined1 auStack_c0 [72];
  Il2CppRGCTXData *pIStack_78;
  InvokerMethod pIStack_70;
  char *pcStack_68;
  System_Collections_Generic_Dictionary_TKey__TValue__c *pSStack_60;
  undefined1 auStack_54 [4];
  
  if ((bRam000000000205a433 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_int>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_int>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_bool>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_bool>_set_Item__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<string,_int>_get_Key__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TargetManager_ShowNextTarget__);
    bRam000000000205a433 = 1;
  }
  pSVar5 = (__this->fields)._targets;
  pSStack_60 = (System_Collections_Generic_Dictionary_TKey__TValue__c *)0x0;
  auStack_c0._48_8_ = (Il2CppType **)0x0;
  auStack_c0._56_8_ = (Il2CppRGCTXData *)0x0;
  pIStack_78 = (Il2CppRGCTXData *)0x0;
  auStack_c0._64_8_ = (void *)0x0;
  pcStack_68 = (char *)0x0;
  pIStack_70 = (InvokerMethod)0x0;
  if (pSVar5 != (System_Collections_Generic_Dictionary_string__bool__o *)0x0) {
    key.monitor = auStack_c0;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)doneTargetId;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar5,key,
               _Method_System_Collections_Generic_Dictionary<string,_bool>_get_Item__);
    if (auStack_c0[0] != '\0') {
      return;
    }
    pSVar6 = (__this->fields)._targetIds;
    if (pSVar6 != (System_Collections_Generic_Dictionary_string__int__o *)0x0) {
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__GetEnumerator
                ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)
                 &Method_System_Collections_Generic_Dictionary<string,_int>_GetEnumerator__,
                 (System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar6,
                 (MethodInfo_FC93D0 *)auStack_c0);
      auStack_c0._68_4_ = auStack_c0._4_4_;
      auStack_c0._64_4_ = auStack_c0._0_4_;
      pIStack_78 = (Il2CppRGCTXData *)auStack_c0._8_8_;
      pcStack_68 = (char *)auStack_c0._24_8_;
      pIStack_70 = (InvokerMethod)auStack_c0._16_8_;
      pSStack_60 = (System_Collections_Generic_Dictionary_TKey__TValue__c *)auStack_c0._32_8_;
      do {
        bVar4 = System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__MoveNext
                          ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)
                           (auStack_c0 + 0x40),
                           _Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_MoveNext__
                          );
        lVar3 = _Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_get_Current__;
        if (!bVar4) break;
        lVar7 = *(long *)(
                         _Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_get_Current__
                         + 0x20);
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
                          (auStack_c0 + 0x40,
                           *(long *)(*(long *)(*(long *)(lVar7 + 0xc0) + 8) + 0x80) + 0x60);
        func_0x01d1c5e0(auStack_c0,uVar9,uVar1);
        lVar3 = _Method_System_Collections_Generic_KeyValuePair<string,_int>_get_Key__;
        auStack_c0._48_8_ = CONCAT44(auStack_c0._4_4_,auStack_c0._0_4_);
        pSVar5 = (__this->fields)._targets;
        lVar7 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<string,_int>_get_Key__ +
                         0x20);
        auStack_c0._56_8_ = auStack_c0._8_8_;
        uVar2 = *(ushort *)(lVar7 + 0x135);
        lVar8 = lVar7;
        if ((uVar2 & 1) == 0) {
          lVar8 = func_0x00d58bd8();
          lVar7 = *(long *)(lVar3 + 0x20);
          uVar2 = *(ushort *)(lVar7 + 0x135);
        }
        uVar1 = *(undefined4 *)(**(long **)(lVar8 + 0xc0) + 0xfc);
        if ((uVar2 & 1) == 0) {
          lVar7 = func_0x00d58bd8();
        }
        uVar9 = il2cpp_codegen_get_instance_field_address
                          (auStack_c0 + 0x30,
                           *(undefined8 *)(*(long *)(*(long *)(lVar7 + 0xc0) + 8) + 0x80));
        func_0x01d1c5e0(auStack_c0,uVar9,uVar1);
        if (pSVar5 == (System_Collections_Generic_Dictionary_string__bool__o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        key_00.klass._4_4_ = auStack_c0._4_4_;
        key_00.klass._0_4_ = auStack_c0._0_4_;
        auStack_54[0] = 1;
        key_00.monitor = auStack_54;
        value.monitor = in_x4;
        value.klass = _Method_System_Collections_Generic_Dictionary<string,_bool>_set_Item__;
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__set_Item
                  ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar5,key_00,value,
                   in_x5);
        lVar3 = _Method_System_Collections_Generic_KeyValuePair<string,_int>_get_Key__;
        lVar7 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<string,_int>_get_Key__ +
                         0x20);
        uVar2 = *(ushort *)(lVar7 + 0x135);
        lVar8 = lVar7;
        if ((uVar2 & 1) == 0) {
          lVar8 = func_0x00d58bd8();
          lVar7 = *(long *)(lVar3 + 0x20);
          uVar2 = *(ushort *)(lVar7 + 0x135);
        }
        uVar1 = *(undefined4 *)(**(long **)(lVar8 + 0xc0) + 0xfc);
        if ((uVar2 & 1) == 0) {
          lVar7 = func_0x00d58bd8();
        }
        uVar9 = il2cpp_codegen_get_instance_field_address
                          (auStack_c0 + 0x30,
                           *(undefined8 *)(*(long *)(*(long *)(lVar7 + 0xc0) + 8) + 0x80));
        func_0x01d1c5e0(auStack_c0,uVar9,uVar1);
        bVar4 = System_String__op_Equality
                          ((System_String_o *)CONCAT44(auStack_c0._4_4_,auStack_c0._0_4_),
                           doneTargetId,(MethodInfo *)0x0);
      } while (!bVar4);
      System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Dispose
                ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)
                 (auStack_c0 + 0x40),
                 _Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_Dispose__);
      if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (cRam000000000205a0d0 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
        cRam000000000205a0d0 = '\x01';
      }
      if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pSVar6 = (__this->fields)._targetIds;
      if (pSVar6 != (System_Collections_Generic_Dictionary_string__int__o *)0x0) {
        __this_00 = (GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8);
        key_01.monitor = auStack_c0;
        key_01.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)doneTargetId;
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__get_Item
                  ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar6,key_01,
                   _Method_System_Collections_Generic_Dictionary<string,_int>_get_Item__);
        fVar10 = DifficultySettings__GetCoinsCoeff((MethodInfo *)0x0);
        if (__this_00 != (GeneralProgressManager_o *)0x0) {
          count = -0x80000000;
          if (fVar10 * (float)(int)auStack_c0._0_4_ != INFINITY) {
            count = (int)(fVar10 * (float)(int)auStack_c0._0_4_);
          }
          GeneralProgressManager__AddCoins(__this_00,count,(MethodInfo *)0x0);
          action = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
          System_Action___ctor();
          MonoBehaviourExtention__Invoke
                    ((UnityEngine_MonoBehaviour_o *)__this,action,0.5,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TargetManager$$ShowNextTarget  @ VA 0xE75E04 (file offset 0xE71E04)
// il2cpp signature: void TargetManager__ShowNextTarget (TargetManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetManager__ShowNextTarget(TargetManager_o *__this,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  bool bVar3;
  undefined8 uVar4;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  long lVar5;
  long lVar6;
  System_Collections_Generic_Dictionary_string__bool__o *source;
  EventManager_o *__this_00;
  System_Func_TSource__bool__o *predicate;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar7;
  undefined1 auVar8 [16];
  System_String_o *pSStack_60;
  Il2CppMethodPointer pIStack_58;
  System_String_o *pSStack_50;
  Il2CppMethodPointer pIStack_48;
  
  if ((bRam000000000205a434 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_First<KeyValuePair<string,_bool>>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7760);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Key__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TargetManager_<>c_<ShowNextTarget>b__12_0__);
    il2cpp_codegen_initialize_runtime_metadata(&TargetManager_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6835);
    bRam000000000205a434 = 1;
    method = extraout_x1;
  }
  source = (__this->fields)._targets;
  pSStack_60 = (System_String_o *)0x0;
  pIStack_58 = (Il2CppMethodPointer)0x0;
  if (*(int *)(_TargetManager_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_TargetManager_<>c_TypeInfo,method);
    method = extraout_x1_00;
  }
  predicate = *(System_Func_TSource__bool__o **)
               (*(long *)(_TargetManager_<>c_TypeInfo + 0xb8) + 0x18);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(_TargetManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_TargetManager_<>c_TypeInfo,method);
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7760);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_TargetManager_<>c_TypeInfo + 0xb8) + 0x18) =
         predicate;
  }
  UVar7 = System_Linq_Enumerable__First<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                     (MethodInfo_F1A9DC *)&stack0xffffffffffffffb0);
  lVar6 = _Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Key__;
  lVar5 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Key__ + 0x20);
  auVar8._8_8_ = UVar7.monitor;
  auVar8._0_8_ = lVar5;
  pIStack_58 = pIStack_48;
  pSStack_60 = pSStack_50;
  uVar2 = *(ushort *)(lVar5 + 0x135);
  if ((uVar2 & 1) == 0) {
    auVar8 = func_0x00d58bd8(lVar5,UVar7.monitor);
    lVar5 = *(long *)(lVar6 + 0x20);
    uVar2 = *(ushort *)(lVar5 + 0x135);
  }
  uVar1 = *(undefined4 *)(**(long **)(auVar8._0_8_ + 0xc0) + 0xfc);
  if ((uVar2 & 1) == 0) {
    lVar5 = func_0x00d58bd8(lVar5,auVar8._8_8_);
  }
  uVar4 = il2cpp_codegen_get_instance_field_address
                    (&pSStack_60,*(undefined8 *)(*(long *)(*(long *)(lVar5 + 0xc0) + 8) + 0x80));
  func_0x01d1c5e0(&stack0xffffffffffffffb0,uVar4,uVar1);
  bVar3 = System_String__op_Inequality(pSStack_50,_StringLiteral_6835,(MethodInfo *)0x0);
  if (bVar3) {
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a0cb == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
      cRam000000000205a0cb = '\x01';
    }
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    lVar6 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
    if ((lVar6 == 0) || (__this_00 == (EventManager_o *)0x0)) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    EventManager__SendEvent(__this_00,*(System_String_o **)(lVar6 + 0xe8),(MethodInfo *)0x0);
  }
  return;
}



// ===== TargetManager$$Test  @ VA 0xE76078 (file offset 0xE72078)
// il2cpp signature: void TargetManager__Test (TargetManager_o* __this, System_String_o* endTargetId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetManager__Test(TargetManager_o *__this,System_String_o *endTargetId,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  bool bVar4;
  System_Collections_Generic_Dictionary_string__int__o *__this_00;
  long lVar5;
  long lVar6;
  undefined8 uVar7;
  MethodInfo *extraout_x1;
  MethodInfo *pMVar8;
  _union_89953 _Stack_b0;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  _union_89953 _Stack_80;
  undefined8 uStack_78;
  _union_89953 _Stack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  
  pMVar8 = (MethodInfo *)endTargetId;
  if ((bRam000000000205a435 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_int>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<string,_int>_get_Key__);
    bRam000000000205a435 = 1;
    pMVar8 = extraout_x1;
  }
  uStack_50 = 0;
  _Stack_80.genericMethod = (System_String_o *)0x0;
  uStack_78 = 0;
  uStack_68 = 0;
  _Stack_70.genericMethod = (void *)0x0;
  uStack_58 = 0;
  uStack_60 = 0;
  TargetManager__Init(__this,pMVar8);
  __this_00 = (__this->fields)._targetIds;
  if (__this_00 == (System_Collections_Generic_Dictionary_string__int__o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__GetEnumerator
            ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)
             &Method_System_Collections_Generic_Dictionary<string,_int>_GetEnumerator__,
             (System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,
             (MethodInfo_FC93D0 *)&_Stack_b0);
  uStack_50 = uStack_90;
  uStack_68 = uStack_a8;
  _Stack_70 = _Stack_b0;
  uStack_58 = uStack_98;
  uStack_60 = uStack_a0;
  while (bVar4 = System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__MoveNext
                           ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)
                            &_Stack_70,
                            _Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_MoveNext__
                           ),
        lVar3 = _Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_get_Current__,
        bVar4) {
    lVar5 = *(long *)(
                     _Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_get_Current__
                     + 0x20);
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
                      (&_Stack_70,*(long *)(*(long *)(*(long *)(lVar5 + 0xc0) + 8) + 0x80) + 0x60);
    func_0x01d1c5e0(&_Stack_b0,uVar7,uVar1);
    lVar3 = _Method_System_Collections_Generic_KeyValuePair<string,_int>_get_Key__;
    lVar5 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<string,_int>_get_Key__ + 0x20)
    ;
    uStack_78 = uStack_a8;
    _Stack_80.genericMethod = _Stack_b0.genericMethod;
    uVar2 = *(ushort *)(lVar5 + 0x135);
    lVar6 = lVar5;
    if ((uVar2 & 1) == 0) {
      lVar6 = func_0x00d58bd8();
      lVar5 = *(long *)(lVar3 + 0x20);
      uVar2 = *(ushort *)(lVar5 + 0x135);
    }
    uVar1 = *(undefined4 *)(**(long **)(lVar6 + 0xc0) + 0xfc);
    if ((uVar2 & 1) == 0) {
      lVar5 = func_0x00d58bd8();
    }
    uVar7 = il2cpp_codegen_get_instance_field_address
                      (&_Stack_80,*(undefined8 *)(*(long *)(*(long *)(lVar5 + 0xc0) + 8) + 0x80));
    func_0x01d1c5e0(&_Stack_b0,uVar7,uVar1);
    bVar4 = System_String__op_Equality
                      ((System_String_o *)_Stack_b0.genericMethod,endTargetId,(MethodInfo *)0x0);
    lVar3 = _Method_System_Collections_Generic_KeyValuePair<string,_int>_get_Key__;
    if (bVar4) break;
    lVar5 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<string,_int>_get_Key__ + 0x20)
    ;
    uVar2 = *(ushort *)(lVar5 + 0x135);
    lVar6 = lVar5;
    if ((uVar2 & 1) == 0) {
      lVar6 = func_0x00d58bd8();
      lVar5 = *(long *)(lVar3 + 0x20);
      uVar2 = *(ushort *)(lVar5 + 0x135);
    }
    pMVar8 = (MethodInfo *)(ulong)*(uint *)(**(long **)(lVar6 + 0xc0) + 0xfc);
    if ((uVar2 & 1) == 0) {
      lVar5 = func_0x00d58bd8();
    }
    uVar7 = il2cpp_codegen_get_instance_field_address
                      (&_Stack_80,*(undefined8 *)(*(long *)(*(long *)(lVar5 + 0xc0) + 8) + 0x80));
    func_0x01d1c5e0(&_Stack_b0,uVar7);
    TargetManager__Done(__this,(System_String_o *)_Stack_b0.genericMethod,pMVar8);
  }
  System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Dispose
            ((System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o *)&_Stack_70,
             _Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_Dispose__);
  return;
}



// ===== TargetManager$$.ctor  @ VA 0xE76350 (file offset 0xE72350)
// il2cpp signature: void TargetManager___ctor (TargetManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetManager___ctor(TargetManager_o *__this,MethodInfo *method)

{
  System_Collections_Generic_Dictionary_string__int__o *__this_00;
  MethodInfo *extraout_x1;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_03;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_04;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_05;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_06;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_07;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_08;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_09;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_10;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_11;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_12;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_13;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_14;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_15;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_16;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_03;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_04;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_05;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_06;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_07;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_08;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_09;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_10;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_11;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_12;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_13;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_14;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_15;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_16;
  undefined4 uStack_64;
  
  if ((bRam000000000205a437 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_int>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_int>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b30);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8742);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8735);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8744);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8757);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8737);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8753);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6835);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8758);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8748);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8756);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8745);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8743);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8746);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8736);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8741);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8740);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8759);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8754);
    bRam000000000205a437 = 1;
    method = extraout_x1;
  }
  __this_00 = (System_Collections_Generic_Dictionary_string__int__o *)
              il2cpp_codegen_object_new(_DAT_01ed6b30,method);
  System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,
             _Method_System_Collections_Generic_Dictionary<string,_int>__ctor__);
  if (__this_00 != (System_Collections_Generic_Dictionary_string__int__o *)0x0) {
    uStack_64 = 0;
    key.monitor = &uStack_64;
    key.klass = _StringLiteral_6835;
    value.monitor = in_x4;
    value.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key,value,in_x5);
    uStack_64 = 8;
    key_00.monitor = &uStack_64;
    key_00.klass = _StringLiteral_8742;
    value_00.monitor = in_x4;
    value_00.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_00,value_00,
               in_x5);
    uStack_64 = 0x10;
    key_01.monitor = &uStack_64;
    key_01.klass = _StringLiteral_8759;
    value_01.monitor = in_x4;
    value_01.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_01,value_01,
               in_x5);
    uStack_64 = 0x14;
    key_02.monitor = &uStack_64;
    key_02.klass = _StringLiteral_8737;
    value_02.monitor = in_x4;
    value_02.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_02,value_02,
               in_x5);
    uStack_64 = 0x14;
    key_03.monitor = &uStack_64;
    key_03.klass = _StringLiteral_8754;
    value_03.monitor = in_x4;
    value_03.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_03,value_03,
               in_x5);
    uStack_64 = 0x14;
    key_04.monitor = &uStack_64;
    key_04.klass = _StringLiteral_8748;
    value_04.monitor = in_x4;
    value_04.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_04,value_04,
               in_x5);
    uStack_64 = 0x10;
    key_05.monitor = &uStack_64;
    key_05.klass = _StringLiteral_8756;
    value_05.monitor = in_x4;
    value_05.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_05,value_05,
               in_x5);
    uStack_64 = 0x10;
    key_06.monitor = &uStack_64;
    key_06.klass = _StringLiteral_8740;
    value_06.monitor = in_x4;
    value_06.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_06,value_06,
               in_x5);
    uStack_64 = 0x10;
    key_07.monitor = &uStack_64;
    key_07.klass = _StringLiteral_8753;
    value_07.monitor = in_x4;
    value_07.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_07,value_07,
               in_x5);
    uStack_64 = 0x10;
    key_08.monitor = &uStack_64;
    key_08.klass = _StringLiteral_8744;
    value_08.monitor = in_x4;
    value_08.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_08,value_08,
               in_x5);
    uStack_64 = 0x14;
    key_09.monitor = &uStack_64;
    key_09.klass = _StringLiteral_8736;
    value_09.monitor = in_x4;
    value_09.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_09,value_09,
               in_x5);
    uStack_64 = 0x10;
    key_10.monitor = &uStack_64;
    key_10.klass = _StringLiteral_8758;
    value_10.monitor = in_x4;
    value_10.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_10,value_10,
               in_x5);
    uStack_64 = 0x14;
    key_11.monitor = &uStack_64;
    key_11.klass = _StringLiteral_8735;
    value_11.monitor = in_x4;
    value_11.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_11,value_11,
               in_x5);
    uStack_64 = 0x10;
    key_12.monitor = &uStack_64;
    key_12.klass = _StringLiteral_8757;
    value_12.monitor = in_x4;
    value_12.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_12,value_12,
               in_x5);
    uStack_64 = 0x10;
    key_13.monitor = &uStack_64;
    key_13.klass = _StringLiteral_8743;
    value_13.monitor = in_x4;
    value_13.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_13,value_13,
               in_x5);
    uStack_64 = 0x10;
    key_14.monitor = &uStack_64;
    key_14.klass = _StringLiteral_8745;
    value_14.monitor = in_x4;
    value_14.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_14,value_14,
               in_x5);
    uStack_64 = 8;
    key_15.monitor = &uStack_64;
    key_15.klass = _StringLiteral_8746;
    value_15.monitor = in_x4;
    value_15.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_15,value_15,
               in_x5);
    uStack_64 = 0;
    key_16.monitor = &uStack_64;
    key_16.klass = _StringLiteral_8741;
    value_16.monitor = in_x4;
    value_16.klass = _Method_System_Collections_Generic_Dictionary<string,_int>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key_16,value_16,
               in_x5);
    (__this->fields)._targetIds = __this_00;
    UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TargetManager.<>c$$.cctor  @ VA 0xE76730 (file offset 0xE72730)
// il2cpp signature: void TargetManager___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetManager_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a438 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TargetManager_<>c_TypeInfo);
    bRam000000000205a438 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_TargetManager_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_TargetManager_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== TargetManager.<>c$$.ctor  @ VA 0xE7678C (file offset 0xE7278C)
// il2cpp signature: void TargetManager___c___ctor (TargetManager___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TargetManager_<>c___ctor(TargetManager___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== TargetManager.<>c$$<GetNextTarget>b__9_0  @ VA 0xE76794 (file offset 0xE72794)
// il2cpp signature: bool TargetManager___c___GetNextTarget_b__9_0 (TargetManager___c_o* __this, System_Collections_Generic_KeyValuePair_string__bool__o x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TargetManager_<>c__<GetNextTarget>b__9_0
               (TargetManager___c_o *__this,
               System_Collections_Generic_KeyValuePair_string__bool__o x,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  long lVar4;
  undefined8 uVar5;
  long lVar6;
  System_String_o *pSStack_30;
  undefined8 uStack_28;
  char acStack_14 [4];
  
  uStack_28 = x.fields._8_8_;
  pSStack_30 = x.fields.key;
  if ((bRam000000000205a439 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Value__);
    bRam000000000205a439 = 1;
  }
  lVar3 = _Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Value__;
  lVar6 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Value__ + 0x20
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
  func_0x01d1c5e0(acStack_14,uVar5,uVar1);
  return acStack_14[0] == '\0';
}



// ===== TargetManager.<>c$$<GetCoinsForTarget>b__10_0  @ VA 0xE7685C (file offset 0xE7285C)
// il2cpp signature: bool TargetManager___c___GetCoinsForTarget_b__10_0 (TargetManager___c_o* __this, System_Collections_Generic_KeyValuePair_string__bool__o x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TargetManager_<>c__<GetCoinsForTarget>b__10_0
               (TargetManager___c_o *__this,
               System_Collections_Generic_KeyValuePair_string__bool__o x,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  long lVar4;
  undefined8 uVar5;
  long lVar6;
  System_String_o *pSStack_30;
  undefined8 uStack_28;
  char acStack_14 [4];
  
  uStack_28 = x.fields._8_8_;
  pSStack_30 = x.fields.key;
  if ((bRam000000000205a43a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Value__);
    bRam000000000205a43a = 1;
  }
  lVar3 = _Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Value__;
  lVar6 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Value__ + 0x20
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
  func_0x01d1c5e0(acStack_14,uVar5,uVar1);
  return acStack_14[0] == '\0';
}



// ===== TargetManager.<>c$$<ShowNextTarget>b__12_0  @ VA 0xE76924 (file offset 0xE72924)
// il2cpp signature: bool TargetManager___c___ShowNextTarget_b__12_0 (TargetManager___c_o* __this, System_Collections_Generic_KeyValuePair_string__bool__o x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TargetManager_<>c__<ShowNextTarget>b__12_0
               (TargetManager___c_o *__this,
               System_Collections_Generic_KeyValuePair_string__bool__o x,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  long lVar4;
  undefined8 uVar5;
  long lVar6;
  System_String_o *pSStack_30;
  undefined8 uStack_28;
  char acStack_14 [4];
  
  uStack_28 = x.fields._8_8_;
  pSStack_30 = x.fields.key;
  if ((bRam000000000205a43b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Value__);
    bRam000000000205a43b = 1;
  }
  lVar3 = _Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Value__;
  lVar6 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<string,_bool>_get_Value__ + 0x20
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
  func_0x01d1c5e0(acStack_14,uVar5,uVar1);
  return acStack_14[0] == '\0';
}


