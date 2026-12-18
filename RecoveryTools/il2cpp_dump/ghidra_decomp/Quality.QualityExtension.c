// Ghidra 11.4.2 decompilation of IL2CPP class Quality.QualityExtension from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Quality.QualityExtension$$GetRecommendedQuality  @ VA 0xEA4C40 (file offset 0xEA0C40)
// il2cpp signature: int32_t Quality_QualityExtension__GetRecommendedQuality (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t Quality_QualityExtension__GetRecommendedQuality(MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  int32_t iVar4;
  Il2CppObject *__this;
  System_Func_TSource__bool__o *predicate;
  undefined8 uVar5;
  long lVar6;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar7;
  undefined1 auVar8 [16];
  Il2CppMethodPointer pIStack_30;
  int32_t iStack_24;
  
  if ((bRam000000000205a64d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Last<KeyValuePair<int,_QualityType>>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7750);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<int,_QualityType>_get_Value__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee06b0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_Quality_QualityExtension_<>c__DisplayClass6_0_<GetRecommendedQuality>b__0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_Quality_QualityExtension_<>c__DisplayClass6_0_<GetRecommendedQuality>b__1__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Quality_QualityExtension_<>c__DisplayClass6_0_TypeInfo);
    bRam000000000205a64d = 1;
  }
  pIStack_30 = (Il2CppMethodPointer)0x0;
  __this = (Il2CppObject *)
           il2cpp_codegen_object_new(_Quality_QualityExtension_<>c__DisplayClass6_0_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  iVar4 = UnityEngine_SystemInfo__get_systemMemorySize((MethodInfo *)0x0);
  if (__this != (Il2CppObject *)0x0) {
    *(int32_t *)&__this[1].klass = iVar4;
    iVar4 = UnityEngine_SystemInfo__get_graphicsDeviceType((MethodInfo *)0x0);
    if (iVar4 == 8) {
      iStack_24 = 0;
    }
    else {
      if (iVar4 == 0x10) {
        if (*(int *)(_DAT_01ee06b0 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        source = *(System_Collections_Generic_IEnumerable_TSource__o **)
                  (*(long *)(_DAT_01ee06b0 + 0xb8) + 0x10);
        predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7750);
      }
      else {
        if (iVar4 != 0xb) {
          return 1;
        }
        if (*(int *)(_DAT_01ee06b0 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        source = *(System_Collections_Generic_IEnumerable_TSource__o **)
                  (*(long *)(_DAT_01ee06b0 + 0xb8) + 8);
        predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7750);
      }
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      UVar7 = System_Linq_Enumerable__Last<__Il2CppFullySharedGenericType>
                        (source,predicate,(MethodInfo_F1BF0C *)&stack0xffffffffffffffd0);
      lVar3 = _Method_System_Collections_Generic_KeyValuePair<int,_QualityType>_get_Value__;
      lVar6 = *(long *)(
                       _Method_System_Collections_Generic_KeyValuePair<int,_QualityType>_get_Value__
                       + 0x20);
      auVar8._8_8_ = UVar7.monitor;
      auVar8._0_8_ = lVar6;
      uVar2 = *(ushort *)(lVar6 + 0x135);
      if ((uVar2 & 1) == 0) {
        auVar8 = func_0x00d58bd8(lVar6,UVar7.monitor);
        lVar6 = *(long *)(lVar3 + 0x20);
        uVar2 = *(ushort *)(lVar6 + 0x135);
      }
      uVar1 = *(undefined4 *)(*(long *)(*(long *)(auVar8._0_8_ + 0xc0) + 0x10) + 0xfc);
      if ((uVar2 & 1) == 0) {
        lVar6 = func_0x00d58bd8(lVar6,auVar8._8_8_);
      }
      uVar5 = il2cpp_codegen_get_instance_field_address
                        (&stack0xffffffffffffffd0,
                         *(long *)(*(long *)(*(long *)(lVar6 + 0xc0) + 8) + 0x80) + 0x20);
      func_0x01d1c5e0(&stack0xffffffffffffffdc,uVar5,uVar1);
    }
    return iStack_24;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Quality.QualityExtension.<>c__DisplayClass6_0$$.ctor  @ VA 0xEA4E54 (file offset 0xEA0E54)
// il2cpp signature: void Quality_QualityExtension___c__DisplayClass6_0___ctor (Quality_QualityExtension___c__DisplayClass6_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Quality_QualityExtension_<>c__DisplayClass6_0___ctor
               (Quality_QualityExtension___c__DisplayClass6_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Quality.QualityExtension$$.ctor  @ VA 0xEA4E5C (file offset 0xEA0E5C)
// il2cpp signature: void Quality_QualityExtension___ctor (Quality_QualityExtension_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Quality_QualityExtension___ctor(Quality_QualityExtension_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Quality.QualityExtension$$.cctor  @ VA 0xEA4E64 (file offset 0xEA0E64)
// il2cpp signature: void Quality_QualityExtension___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Quality_QualityExtension___cctor(MethodInfo *method)

{
  System_RuntimeTypeHandle_o handle;
  undefined8 uVar1;
  System_Type_o *enumType;
  System_Collections_IEnumerable_o *source;
  System_Collections_Generic_IEnumerable_TResult__o *source_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar2;
  System_Collections_Generic_SortedDictionary_TKey__TValue__o *pSVar3;
  void *in_x4;
  MethodInfo_1054DD4 *in_x5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_03;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_03;
  undefined1 auStack_48 [8];
  
  if ((bRam000000000205a64e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Cast<QualityType>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_ToArray<QualityType>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee06b0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed4ff0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_SortedDictionary<int,_QualityType>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_SortedDictionary<int,_QualityType>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9d88);
    bRam000000000205a64e = 1;
  }
  handle.fields.value = _DAT_01ed4ff0;
  if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  enumType = System_Type__GetTypeFromHandle(handle,(MethodInfo *)0x0);
  if (*(int *)(lRam00000000020673d0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(lRam00000000020673d0);
  }
  source = (System_Collections_IEnumerable_o *)System_Enum__GetValues(enumType,(MethodInfo *)0x0);
  source_00 = System_Linq_Enumerable__Cast<__Il2CppFullySharedGenericType>
                        (source,_Method_System_Linq_Enumerable_Cast<QualityType>__);
  pUVar2 = System_Linq_Enumerable__ToArray<__Il2CppFullySharedGenericType>
                     ((System_Collections_Generic_IEnumerable_TSource__o *)source_00,
                      _Method_System_Linq_Enumerable_ToArray<QualityType>__);
  **(undefined8 **)(_DAT_01ee06b0 + 0xb8) = pUVar2;
  pSVar3 = (System_Collections_Generic_SortedDictionary_TKey__TValue__o *)
           il2cpp_codegen_object_new(_DAT_01ed9d88);
  System_Collections_Generic_SortedDictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
            (pSVar3,_Method_System_Collections_Generic_SortedDictionary<int,_QualityType>__ctor__);
  if (pSVar3 != (System_Collections_Generic_SortedDictionary_TKey__TValue__o *)0x0) {
    auStack_48 = (undefined1  [8])0x0;
    key.monitor = auStack_48;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_48 + 4);
    value.monitor = in_x4;
    value.klass = _Method_System_Collections_Generic_SortedDictionary<int,_QualityType>_Add__;
    System_Collections_Generic_SortedDictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              (pSVar3,key,value,in_x5);
    auStack_48 = (undefined1  [8])0x80000000001;
    key_00.monitor = auStack_48;
    key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_48 + 4);
    value_00.monitor = in_x4;
    value_00.klass = _Method_System_Collections_Generic_SortedDictionary<int,_QualityType>_Add__;
    System_Collections_Generic_SortedDictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              (pSVar3,key_00,value_00,in_x5);
    auStack_48 = (undefined1  [8])0xc0000000002;
    key_01.monitor = auStack_48;
    key_01.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_48 + 4);
    value_01.monitor = in_x4;
    value_01.klass = _Method_System_Collections_Generic_SortedDictionary<int,_QualityType>_Add__;
    System_Collections_Generic_SortedDictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              (pSVar3,key_01,value_01,in_x5);
    uVar1 = _DAT_01ed9d88;
    *(System_Collections_Generic_SortedDictionary_TKey__TValue__o **)
     (*(long *)(_DAT_01ee06b0 + 0xb8) + 8) = pSVar3;
    pSVar3 = (System_Collections_Generic_SortedDictionary_TKey__TValue__o *)
             il2cpp_codegen_object_new(uVar1);
    System_Collections_Generic_SortedDictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
              (pSVar3,_Method_System_Collections_Generic_SortedDictionary<int,_QualityType>__ctor__)
    ;
    if (pSVar3 != (System_Collections_Generic_SortedDictionary_TKey__TValue__o *)0x0) {
      auStack_48 = (undefined1  [8])0x0;
      key_02.monitor = auStack_48;
      key_02.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_48 + 4);
      value_02.monitor = in_x4;
      value_02.klass = _Method_System_Collections_Generic_SortedDictionary<int,_QualityType>_Add__;
      System_Collections_Generic_SortedDictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                (pSVar3,key_02,value_02,in_x5);
      auStack_48 = (undefined1  [8])0x80000000002;
      key_03.monitor = auStack_48;
      key_03.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_48 + 4);
      value_03.monitor = in_x4;
      value_03.klass = _Method_System_Collections_Generic_SortedDictionary<int,_QualityType>_Add__;
      System_Collections_Generic_SortedDictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                (pSVar3,key_03,value_03,in_x5);
      *(System_Collections_Generic_SortedDictionary_TKey__TValue__o **)
       (*(long *)(_DAT_01ee06b0 + 0xb8) + 0x10) = pSVar3;
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Quality.QualityExtension.<>c__DisplayClass6_0$$<GetRecommendedQuality>b__0  @ VA 0xEA506C (file offset 0xEA106C)
// il2cpp signature: bool Quality_QualityExtension___c__DisplayClass6_0___GetRecommendedQuality_b__0 (Quality_QualityExtension___c__DisplayClass6_0_o* __this, System_Collections_Generic_KeyValuePair_int__QualityType__o level, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Quality_QualityExtension_<>c__DisplayClass6_0__<GetRecommendedQuality>b__0
               (Quality_QualityExtension___c__DisplayClass6_0_o *__this,
               System_Collections_Generic_KeyValuePair_int__QualityType__o level,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  long lVar4;
  undefined8 uVar5;
  long lVar6;
  System_Collections_Generic_KeyValuePair_int__QualityType__Fields SStack_30;
  int iStack_24;
  
  SStack_30 = level.fields;
  if ((bRam000000000205a64f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<int,_QualityType>_get_Key__);
    bRam000000000205a64f = 1;
  }
  lVar3 = _Method_System_Collections_Generic_KeyValuePair<int,_QualityType>_get_Key__;
  lVar6 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<int,_QualityType>_get_Key__ +
                   0x20);
  uVar2 = *(ushort *)(lVar6 + 0x135);
  lVar4 = lVar6;
  if ((uVar2 & 1) == 0) {
    lVar6 = func_0x00d58bd8(lVar6);
    uVar2 = *(ushort *)(*(long *)(lVar3 + 0x20) + 0x135);
    lVar4 = *(long *)(lVar3 + 0x20);
  }
  uVar1 = *(undefined4 *)(**(long **)(lVar6 + 0xc0) + 0xfc);
  if ((uVar2 & 1) == 0) {
    lVar4 = func_0x00d58bd8(lVar4);
  }
  uVar5 = il2cpp_codegen_get_instance_field_address
                    (&SStack_30,*(undefined8 *)(*(long *)(*(long *)(lVar4 + 0xc0) + 8) + 0x80));
  func_0x01d1c5e0(&iStack_24,uVar5,uVar1);
  return iStack_24 <= (__this->fields).memorySize;
}



// ===== Quality.QualityExtension.<>c__DisplayClass6_0$$<GetRecommendedQuality>b__1  @ VA 0xEA5138 (file offset 0xEA1138)
// il2cpp signature: bool Quality_QualityExtension___c__DisplayClass6_0___GetRecommendedQuality_b__1 (Quality_QualityExtension___c__DisplayClass6_0_o* __this, System_Collections_Generic_KeyValuePair_int__QualityType__o level, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Quality_QualityExtension_<>c__DisplayClass6_0__<GetRecommendedQuality>b__1
               (Quality_QualityExtension___c__DisplayClass6_0_o *__this,
               System_Collections_Generic_KeyValuePair_int__QualityType__o level,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  long lVar4;
  undefined8 uVar5;
  long lVar6;
  System_Collections_Generic_KeyValuePair_int__QualityType__Fields SStack_30;
  int iStack_24;
  
  SStack_30 = level.fields;
  if ((bRam000000000205a650 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_KeyValuePair<int,_QualityType>_get_Key__);
    bRam000000000205a650 = 1;
  }
  lVar3 = _Method_System_Collections_Generic_KeyValuePair<int,_QualityType>_get_Key__;
  lVar6 = *(long *)(_Method_System_Collections_Generic_KeyValuePair<int,_QualityType>_get_Key__ +
                   0x20);
  uVar2 = *(ushort *)(lVar6 + 0x135);
  lVar4 = lVar6;
  if ((uVar2 & 1) == 0) {
    lVar6 = func_0x00d58bd8(lVar6);
    uVar2 = *(ushort *)(*(long *)(lVar3 + 0x20) + 0x135);
    lVar4 = *(long *)(lVar3 + 0x20);
  }
  uVar1 = *(undefined4 *)(**(long **)(lVar6 + 0xc0) + 0xfc);
  if ((uVar2 & 1) == 0) {
    lVar4 = func_0x00d58bd8(lVar4);
  }
  uVar5 = il2cpp_codegen_get_instance_field_address
                    (&SStack_30,*(undefined8 *)(*(long *)(*(long *)(lVar4 + 0xc0) + 8) + 0x80));
  func_0x01d1c5e0(&iStack_24,uVar5,uVar1);
  return iStack_24 <= (__this->fields).memorySize;
}


