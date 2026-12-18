// Ghidra 11.4.2 decompilation of IL2CPP class EuphoriaGames.DeathPark.RuStore.RuStorePayManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$Initialize  @ VA 0xEB4914 (file offset 0xEB0914)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Initialize (System_String_array* productIds, int32_t payMode, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Initialize
          (System_String_array *productIds,int32_t payMode,MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_88;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_70;
  System_Action_o *pSStack_60;
  System_Threading_Tasks_Task_TResult__o *pSStack_58;
  System_String_array *pSStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  
  if ((bRam000000000205a720 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<RuStorePayManager_<Initialize>d__9>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a720 = 1;
  }
  uStack_48 = 0;
  pSStack_50 = (System_String_array *)0x0;
  uStack_38 = 0;
  uStack_40 = 0;
  UStack_70.monitor = (void *)0x0;
  UStack_70.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_58 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_60 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Create(&SStack_88,(MethodInfo *)0x0);
  uStack_48 = CONCAT44(uStack_48._4_4_,payMode);
  pSStack_58 = SStack_88.fields.m_builder.fields.m_task;
  pSStack_60 = SStack_88.fields.m_builder.fields.m_coreState.fields.m_defaultContextAction;
  UStack_70.monitor = SStack_88.fields.m_builder.fields.m_coreState.fields.m_stateMachine;
  UStack_70.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_70.klass._4_4_,0xffffffff);
  pSStack_50 = productIds;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)((ulong)&UStack_70 | 8),
             &UStack_70,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<RuStorePayManager_<Initialize>d__9>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_70 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$RegisterLoggingFormatters  @ VA 0xEB49E0 (file offset 0xEB09E0)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RegisterLoggingFormatters (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RegisterLoggingFormatters
               (MethodInfo *method)

{
  System_Func_T__string__o *pSVar1;
  
  if ((bRam000000000205a721 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7a70);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7bd8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Logger_RegisterFormatter<IPurchase>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Logger_RegisterFormatter<Product>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf530);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c_<RegisterLoggingFormatters>b__10_0__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c_<RegisterLoggingFormatters>b__10_1__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c_TypeInfo);
    bRam000000000205a721 = 1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pSVar1 = *(System_Func_T__string__o **)
            (*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c_TypeInfo + 0xb8) + 8);
  if (pSVar1 == (System_Func_T__string__o *)0x0) {
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pSVar1 = (System_Func_T__string__o *)il2cpp_codegen_object_new(_DAT_01ed7bd8);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_T__string__o **)
     (*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c_TypeInfo + 0xb8) + 8) =
         pSVar1;
  }
  if (*(int *)(_DAT_01edf530 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  EuphoriaGames_DeathPark_Utils_Logger__RegisterFormatter<__Il2CppFullySharedGenericType>
            (pSVar1,_Method_EuphoriaGames_DeathPark_Utils_Logger_RegisterFormatter<Product>__);
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pSVar1 = *(System_Func_T__string__o **)
            (*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c_TypeInfo + 0xb8) +
            0x10);
  if (pSVar1 == (System_Func_T__string__o *)0x0) {
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pSVar1 = (System_Func_T__string__o *)il2cpp_codegen_object_new(_DAT_01ed7a70);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_T__string__o **)
     (*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c_TypeInfo + 0xb8) + 0x10) =
         pSVar1;
  }
  if (*(int *)(_DAT_01edf530 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  EuphoriaGames_DeathPark_Utils_Logger__RegisterFormatter<__Il2CppFullySharedGenericType>
            (pSVar1,_Method_EuphoriaGames_DeathPark_Utils_Logger_RegisterFormatter<IPurchase>__);
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$IsRuStoreInstalled  @ VA 0xEB4BA4 (file offset 0xEB0BA4)
// il2cpp signature: bool EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsRuStoreInstalled (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsRuStoreInstalled(MethodInfo *method)

{
  bool bVar1;
  RuStore_CoreClient_RuStoreCoreClient_o *__this;
  
  if ((bRam000000000205a722 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_CoreClient_RuStoreCoreClient_TypeInfo);
    bRam000000000205a722 = 1;
  }
  if (*(int *)(_RuStore_CoreClient_RuStoreCoreClient_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this = RuStore_CoreClient_RuStoreCoreClient__get_Instance((MethodInfo *)0x0);
  if (__this != (RuStore_CoreClient_RuStoreCoreClient_o *)0x0) {
    bVar1 = RuStore_CoreClient_RuStoreCoreClient__IsRuStoreInstalled(__this,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$HasProduct  @ VA 0xEB4C04 (file offset 0xEB0C04)
// il2cpp signature: bool EuphoriaGames_DeathPark_RuStore_RuStorePayManager__HasProduct (System_String_o* productId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_RuStore_RuStorePayManager__HasProduct
               (System_String_o *productId,MethodInfo *method)

{
  RuStore_PayClient_Product_o *pRVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  
  if ((bRam000000000205a723 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    bRam000000000205a723 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  pRVar1 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__FindProduct(productId,method);
  return pRVar1 != (RuStore_PayClient_Product_o *)0x0;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$FindProduct  @ VA 0xEB4C64 (file offset 0xEB0C64)
// il2cpp signature: RuStore_PayClient_Product_o* EuphoriaGames_DeathPark_RuStore_RuStorePayManager__FindProduct (System_String_o* productId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

RuStore_PayClient_Product_o *
EuphoriaGames_DeathPark_RuStore_RuStorePayManager__FindProduct
          (System_String_o *productId,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  bool bVar4;
  System_Collections_Generic_List_T__o *__this;
  long lVar5;
  long lVar6;
  undefined8 uVar7;
  RuStore_PayClient_ProductId_o *pRVar8;
  MethodInfo *extraout_x1;
  long *plVar9;
  RuStore_PayClient_Product_o *pRVar10;
  System_Collections_Generic_List_T__o *pSStack_78;
  System_Collections_Generic_List_T__c *pSStack_70;
  Il2CppType *pIStack_68;
  undefined1 auStack_60 [8];
  System_Collections_Generic_List_T__c *pSStack_58;
  Il2CppType *pIStack_50;
  RuStore_PayClient_Product_o *pRStack_48;
  
  if ((bRam000000000205a72c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_RuStore_PayClient_BaseValue<string>_get_value__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Product>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Product>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Product>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Product>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    bRam000000000205a72c = 1;
    method = extraout_x1;
  }
  auStack_60 = (undefined1  [8])0x0;
  pSStack_58 = (System_Collections_Generic_List_T__c *)0x0;
  pIStack_50 = (Il2CppType *)0x0;
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,method);
  }
  __this = *(System_Collections_Generic_List_T__o **)
            (*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) + 8);
  if (__this == (System_Collections_Generic_List_T__o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
            ((System_Collections_Generic_List_Enumerator_T__o *)
             &Method_System_Collections_Generic_List<Product>_GetEnumerator__,__this,
             (MethodInfo_1017A40 *)&pSStack_78);
  pIStack_50 = pIStack_68;
  pSStack_58 = pSStack_70;
  auStack_60 = (undefined1  [8])pSStack_78;
  pSStack_78 = (System_Collections_Generic_List_T__o *)0x0;
  pSStack_70 = (System_Collections_Generic_List_T__c *)auStack_60;
  do {
    bVar4 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                      ((System_Collections_Generic_List_Enumerator_T__o *)auStack_60,
                       _Method_System_Collections_Generic_List_Enumerator<Product>_MoveNext__);
    lVar3 = _Method_System_Collections_Generic_List_Enumerator<Product>_get_Current__;
    if (!bVar4) {
      pRVar10 = (RuStore_PayClient_Product_o *)0x0;
      break;
    }
    lVar5 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<Product>_get_Current__ +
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
    func_0x01d1c5e0(&pRStack_48,uVar7,uVar1);
    pRVar10 = pRStack_48;
    if (pRStack_48 == (RuStore_PayClient_Product_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pRVar8 = (pRStack_48->fields)._productId_k__BackingField;
    if (pRVar8 == (RuStore_PayClient_ProductId_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    plVar9 = *(long **)(*(long *)(_Method_RuStore_PayClient_BaseValue<string>_get_value__ + 0x20) +
                       0xc0);
    uVar1 = *(undefined4 *)(plVar9[1] + 0xfc);
    uVar7 = il2cpp_codegen_get_instance_field_address(pRVar8,*(undefined8 *)(*plVar9 + 0x80));
    func_0x01d1c5e0(&pRStack_48,uVar7,uVar1);
    bVar4 = System_String__op_Equality((System_String_o *)pRStack_48,productId,(MethodInfo *)0x0);
  } while (!bVar4);
  System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
            ((System_Collections_Generic_List_Enumerator_T__o *)auStack_60,
             _Method_System_Collections_Generic_List_Enumerator<Product>_Dispose__);
  return pRVar10;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$GetPriceString  @ VA 0xEB4EC8 (file offset 0xEB0EC8)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_RuStore_RuStorePayManager__GetPriceString (System_String_o* productId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_RuStore_RuStorePayManager__GetPriceString
          (System_String_o *productId,MethodInfo *method)

{
  undefined4 uVar1;
  RuStore_PayClient_Product_o *pRVar2;
  RuStore_PayClient_AmountLabel_o *pRVar3;
  undefined8 uVar4;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  long *plVar5;
  RuStore_PayClient_Product_o *pRStack_28;
  
  if ((bRam000000000205a724 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_RuStore_PayClient_BaseValue<string>_get_value__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    bRam000000000205a724 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  pRVar2 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__FindProduct(productId,method);
  if (pRVar2 != (RuStore_PayClient_Product_o *)0x0) {
    pRVar3 = (pRVar2->fields)._amountLabel_k__BackingField;
    if (pRVar3 == (RuStore_PayClient_AmountLabel_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    plVar5 = *(long **)(*(long *)(_Method_RuStore_PayClient_BaseValue<string>_get_value__ + 0x20) +
                       0xc0);
    uVar1 = *(undefined4 *)(plVar5[1] + 0xfc);
    uVar4 = il2cpp_codegen_get_instance_field_address(pRVar3,*(undefined8 *)(*plVar5 + 0x80));
    func_0x01d1c5e0(&pRStack_28,uVar4,uVar1);
    pRVar2 = pRStack_28;
  }
  return (System_String_o *)pRVar2;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$GetPriceDecimal  @ VA 0xEB4F7C (file offset 0xEB0F7C)
// il2cpp signature: System_Nullable_Decimal__o EuphoriaGames_DeathPark_RuStore_RuStorePayManager__GetPriceDecimal (System_String_o* productId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__GetPriceDecimal
               (System_Nullable_Decimal__o *__return_storage_ptr__,System_String_o *productId,
               MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  System_Decimal_o d2;
  undefined1 auVar4 [16];
  int32_t value;
  RuStore_PayClient_Product_o *pRVar5;
  RuStore_PayClient_Price_o *pRVar6;
  undefined8 uVar7;
  long lVar8;
  char *pcVar9;
  long lVar10;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *in_x3;
  long *plVar11;
  long lVar12;
  System_Decimal_o d1;
  System_Decimal_o __this;
  System_Decimal_Fields SStack_60;
  undefined8 uStack_50;
  System_Decimal_Fields SStack_48;
  long lStack_38;
  
  lVar3 = tpidr_el0;
  lStack_38 = *(long *)(lVar3 + 0x28);
  if ((bRam000000000205a725 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_RuStore_PayClient_BaseValue<int>_get_value__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edced0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Nullable<int>_GetValueOrDefault__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Nullable<int>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Nullable<Decimal>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Nullable<int>_get_HasValue__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    bRam000000000205a725 = 1;
    method = extraout_x1;
  }
  SStack_60.flags = 0;
  SStack_60.hi = 0;
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  pRVar5 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__FindProduct(productId,method);
  if ((pRVar5 == (RuStore_PayClient_Product_o *)0x0) ||
     (pRVar6 = (pRVar5->fields)._price_k__BackingField, pRVar6 == (RuStore_PayClient_Price_o *)0x0))
  {
    SStack_60.flags = 0;
    SStack_60.hi = 0;
  }
  else {
    plVar11 = *(long **)(*(long *)(_Method_RuStore_PayClient_BaseValue<int>_get_value__ + 0x20) +
                        0xc0);
    uVar1 = *(undefined4 *)(plVar11[1] + 0xfc);
    uVar7 = il2cpp_codegen_get_instance_field_address(pRVar6,*(undefined8 *)(*plVar11 + 0x80));
    func_0x01d1c5e0(&SStack_48,uVar7,uVar1);
    SStack_60.lo = SStack_48.flags;
    auVar4._8_8_ = 0;
    auVar4._0_4_ = SStack_48.lo;
    auVar4._4_4_ = SStack_48.mid;
    SStack_48 = (System_Decimal_Fields)(auVar4 << 0x40);
    System_Nullable<__Il2CppFullySharedGenericStructType>___ctor
              (&SStack_48,&SStack_60.lo,_Method_System_Nullable<int>__ctor__);
    SStack_60._0_8_ = SStack_48._0_8_;
  }
  lVar8 = *(long *)(_Method_System_Nullable<int>_get_HasValue__ + 0x20);
  if ((*(ushort *)(lVar8 + 0x135) & 1) == 0) {
    lVar8 = func_0x00d58bd8();
  }
  pcVar9 = (char *)il2cpp_codegen_get_instance_field_address
                             (&SStack_60,
                              *(undefined8 *)(*(long *)(*(long *)(lVar8 + 0xc0) + 8) + 0x80));
  lVar8 = _Method_System_Nullable<int>_GetValueOrDefault__;
  if (*pcVar9 == '\0') {
    (__return_storage_ptr__->fields).hasValue = false;
    *(undefined3 *)&(__return_storage_ptr__->fields).field_0x1 = 0;
    (__return_storage_ptr__->fields).value.fields.flags = 0;
    (__return_storage_ptr__->fields).value.fields.hi = 0;
    (__return_storage_ptr__->fields).value.fields.lo = 0;
    *(undefined8 *)&(__return_storage_ptr__->fields).value.fields.mid = 0;
  }
  else {
    lVar12 = *(long *)(_Method_System_Nullable<int>_GetValueOrDefault__ + 0x20);
    uVar2 = *(ushort *)(lVar12 + 0x135);
    lVar10 = lVar12;
    if ((uVar2 & 1) == 0) {
      lVar12 = func_0x00d58bd8(lVar12);
      uVar2 = *(ushort *)(*(long *)(lVar8 + 0x20) + 0x135);
      lVar10 = *(long *)(lVar8 + 0x20);
    }
    uVar1 = *(undefined4 *)(**(long **)(lVar12 + 0xc0) + 0xfc);
    if ((uVar2 & 1) == 0) {
      lVar10 = func_0x00d58bd8(lVar10);
    }
    uVar7 = il2cpp_codegen_get_instance_field_address
                      (&SStack_60,*(long *)(*(long *)(*(long *)(lVar10 + 0xc0) + 8) + 0x80) + 0x20);
    func_0x01d1c5e0(&SStack_48,uVar7,uVar1);
    value = SStack_48.flags;
    if (*(int *)(_DAT_01edced0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    d1 = System_Decimal__op_Implicit(value,(MethodInfo *)0x0);
    SStack_60.lo = 0;
    SStack_60.mid = 0;
    uStack_50 = 0;
    __this.fields.lo = 100;
    __this.fields.mid = 0;
    __this.fields._0_8_ = &SStack_60.lo;
    System_Decimal___ctor(__this,0,in_x3);
    d2.fields.hi = SStack_60.mid;
    d2.fields.flags = SStack_60.lo;
    d2.fields.lo = (undefined4)uStack_50;
    d2.fields.mid = uStack_50._4_4_;
    SStack_48 = (System_Decimal_Fields)System_Decimal__op_Division(d1,d2,(MethodInfo *)0x0);
    uVar7 = _Method_System_Nullable<Decimal>__ctor__;
    (__return_storage_ptr__->fields).value.fields.hi = 0;
    (__return_storage_ptr__->fields).value.fields.lo = 0;
    *(undefined8 *)&(__return_storage_ptr__->fields).value.fields.mid = 0;
    (__return_storage_ptr__->fields).hasValue = false;
    *(undefined3 *)&(__return_storage_ptr__->fields).field_0x1 = 0;
    (__return_storage_ptr__->fields).value.fields.flags = 0;
    System_Nullable<__Il2CppFullySharedGenericStructType>___ctor
              (__return_storage_ptr__,&SStack_48,uVar7);
  }
  if (*(long *)(lVar3 + 0x28) != lStack_38) {
                    /* WARNING: Subroutine does not return */
    __stack_chk_fail();
  }
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$HasPurchase  @ VA 0xEB5208 (file offset 0xEB1208)
// il2cpp signature: bool EuphoriaGames_DeathPark_RuStore_RuStorePayManager__HasPurchase (System_String_o* productId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_RuStore_RuStorePayManager__HasPurchase
               (System_String_o *productId,MethodInfo *method)

{
  RuStore_PayClient_IPurchase_o *pRVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  
  if ((bRam000000000205a726 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    bRam000000000205a726 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  pRVar1 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__FindPurchase(productId,method);
  return pRVar1 != (RuStore_PayClient_IPurchase_o *)0x0;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$FindPurchase  @ VA 0xEB5268 (file offset 0xEB1268)
// il2cpp signature: RuStore_PayClient_IPurchase_o* EuphoriaGames_DeathPark_RuStore_RuStorePayManager__FindPurchase (System_String_o* productId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

RuStore_PayClient_IPurchase_o *
EuphoriaGames_DeathPark_RuStore_RuStorePayManager__FindPurchase
          (System_String_o *productId,MethodInfo *method)

{
  int iVar1;
  EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c__DisplayClass23_0_o *__this;
  long lVar2;
  System_Predicate_T__o *match;
  MethodInfo *extraout_x1;
  System_Collections_Generic_List_T__o *__this_00;
  RuStore_PayClient_IPurchase_o *pRStack_38;
  
  if ((bRam000000000205a72d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<IPurchase>_Find__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9a60);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c__DisplayClass23_0_<FindPurchase>b__0__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c__DisplayClass23_0_TypeInfo);
    bRam000000000205a72d = 1;
    method = extraout_x1;
  }
  __this = (EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c__DisplayClass23_0_o *)
           il2cpp_codegen_object_new
                     (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c__DisplayClass23_0_TypeInfo
                      ,method);
  EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c__DisplayClass23_0___ctor
            (__this,(MethodInfo *)0x0);
  lVar2 = _EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo;
  if (__this != (EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c__DisplayClass23_0_o *)0x0) {
    iVar1 = *(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4);
    (__this->fields).productId = productId;
    if (iVar1 == 0) {
      il2cpp_codegen_runtime_class_init();
      lVar2 = _EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo;
    }
    __this_00 = *(System_Collections_Generic_List_T__o **)(*(long *)(lVar2 + 0xb8) + 0x10);
    match = (System_Predicate_T__o *)il2cpp_codegen_object_new(_DAT_01ed9a60);
    System_Predicate<__Il2CppFullySharedGenericType>___ctor();
    if (__this_00 != (System_Collections_Generic_List_T__o *)0x0) {
      System_Collections_Generic_List<__Il2CppFullySharedGenericType>__Find
                (__this_00,match,(MethodInfo_101738C *)&stack0xffffffffffffffc8);
      return pRStack_38;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$GetPaidPurchases  @ VA 0xEB537C (file offset 0xEB137C)
// il2cpp signature: RuStore_PayClient_ProductPurchase_array* EuphoriaGames_DeathPark_RuStore_RuStorePayManager__GetPaidPurchases (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

RuStore_PayClient_ProductPurchase_array *
EuphoriaGames_DeathPark_RuStore_RuStorePayManager__GetPaidPurchases(MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  bool bVar4;
  System_Collections_Generic_List_T__o *__this;
  System_Collections_Generic_List_T__o *__this_00;
  long lVar5;
  long lVar6;
  undefined8 uVar7;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar8;
  System_Collections_Generic_List_T__o *pSStack_88;
  System_Collections_Generic_List_T__c *pSStack_80;
  Il2CppType *pIStack_78;
  undefined1 auStack_70 [32];
  _union_90116 _Stack_48;
  
  if ((bRam000000000205a727 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<IPurchase>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<IPurchase>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<IPurchase>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<ProductPurchase>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<IPurchase>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<ProductPurchase>_ToArray__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<ProductPurchase>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9208);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee04c0);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    bRam000000000205a727 = 1;
  }
  auStack_70._0_8_ = (System_Collections_Generic_List_T__o *)0x0;
  auStack_70._8_8_ = (System_Collections_Generic_List_T__c *)0x0;
  auStack_70._16_8_ = (Il2CppType *)0x0;
  __this = (System_Collections_Generic_List_T__o *)il2cpp_codegen_object_new(_DAT_01ed9208);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            (__this,_Method_System_Collections_Generic_List<ProductPurchase>__ctor__);
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = *(System_Collections_Generic_List_T__o **)
               (*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) + 0x10
               );
  if (__this_00 != (System_Collections_Generic_List_T__o *)0x0) {
    System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
              ((System_Collections_Generic_List_Enumerator_T__o *)
               &Method_System_Collections_Generic_List<IPurchase>_GetEnumerator__,__this_00,
               (MethodInfo_1017A40 *)&pSStack_88);
    auStack_70._16_8_ = pIStack_78;
    auStack_70._8_8_ = pSStack_80;
    auStack_70._0_8_ = pSStack_88;
    pSStack_88 = (System_Collections_Generic_List_T__o *)0x0;
    pSStack_80 = (System_Collections_Generic_List_T__c *)auStack_70;
    while (bVar4 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                             ((System_Collections_Generic_List_Enumerator_T__o *)auStack_70,
                              _Method_System_Collections_Generic_List_Enumerator<IPurchase>_MoveNext__
                             ),
          lVar3 = _Method_System_Collections_Generic_List_Enumerator<IPurchase>_get_Current__, bVar4
          ) {
      lVar5 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<IPurchase>_get_Current__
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
                        (auStack_70,*(long *)(*(long *)(*(long *)(lVar5 + 0xc0) + 8) + 0x80) + 0x60)
      ;
      func_0x01d1c5e0(&_Stack_48,uVar7,uVar1);
      if ((long *)_Stack_48.genericMethod != (long *)0x0) {
                    /* WARNING: Load size is inaccurate */
        if (((*(byte *)(_DAT_01ee04c0 + 0x130) <= *(byte *)(*_Stack_48.genericMethod + 0x130)) &&
            (*(long *)(*(long *)(*_Stack_48.genericMethod + 200) +
                       (ulong)*(byte *)(_DAT_01ee04c0 + 0x130) * 8 + -8) == _DAT_01ee04c0)) &&
           (*(int *)((long)_Stack_48.genericMethod + 0x80) == 9)) {
          if (__this == (System_Collections_Generic_List_T__o *)0x0) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          func_0x00e271f8(__this,_Stack_48.genericMethod,
                          _Method_System_Collections_Generic_List<ProductPurchase>_Add__);
        }
      }
    }
    System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
              ((System_Collections_Generic_List_Enumerator_T__o *)auStack_70,
               _Method_System_Collections_Generic_List_Enumerator<IPurchase>_Dispose__);
    if (__this != (System_Collections_Generic_List_T__o *)0x0) {
      pUVar8 = System_Collections_Generic_List<__Il2CppFullySharedGenericType>__ToArray
                         (__this,_Method_System_Collections_Generic_List<ProductPurchase>_ToArray__)
      ;
      return (RuStore_PayClient_ProductPurchase_array *)pUVar8;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$PurchaseProduct  @ VA 0xEB563C (file offset 0xEB163C)
// il2cpp signature: System_Threading_Tasks_Task_IPurchase__o* EuphoriaGames_DeathPark_RuStore_RuStorePayManager__PurchaseProduct (System_String_o* productId, System_String_o* orderId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_IPurchase__o *
EuphoriaGames_DeathPark_RuStore_RuStorePayManager__PurchaseProduct
          (System_String_o *productId,System_String_o *orderId,MethodInfo *method)

{
  System_Threading_Tasks_Task_IPurchase__o *pSVar1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_b8;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_a0;
  System_Action_o *pSStack_90;
  System_Threading_Tasks_Task_TResult__o *pSStack_88;
  System_String_o *pSStack_80;
  System_String_o *pSStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  
  if ((bRam000000000205a728 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_Create__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_Start<RuStorePayManager_<PurchaseProduct>d__17>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_get_Task__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60e8);
    bRam000000000205a728 = 1;
  }
  uStack_40 = 0;
  uStack_58 = 0;
  uStack_60 = 0;
  uStack_48 = 0;
  uStack_50 = 0;
  pSStack_78 = (System_String_o *)0x0;
  pSStack_80 = (System_String_o *)0x0;
  uStack_68 = 0;
  uStack_70 = 0;
  UStack_a0.monitor = (void *)0x0;
  UStack_a0.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_88 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_90 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01ed60e8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Create
            (&SStack_b8,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_Create__);
  pSStack_88 = SStack_b8.fields.m_task;
  pSStack_90 = SStack_b8.fields.m_coreState.fields.m_defaultContextAction;
  UStack_a0.monitor = SStack_b8.fields.m_coreState.fields.m_stateMachine;
  UStack_a0.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_a0.klass._4_4_,0xffffffff);
  pSStack_80 = productId;
  pSStack_78 = orderId;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             ((ulong)&UStack_a0 | 8),&UStack_a0,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_Start<RuStorePayManager_<PurchaseProduct>d__17>__
            );
  pSVar1 = (System_Threading_Tasks_Task_IPurchase__o *)
           System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                      ((ulong)&UStack_a0 | 8),
                      _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_get_Task__
                     );
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$ConfirmPurchase  @ VA 0xEB5738 (file offset 0xEB1738)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_RuStore_RuStorePayManager__ConfirmPurchase (RuStore_PayClient_ProductPurchase_o* purchase, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_RuStore_RuStorePayManager__ConfirmPurchase
          (RuStore_PayClient_ProductPurchase_o *purchase,MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  MethodInfo *extraout_x1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_68;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  System_Action_o *pSStack_40;
  System_Threading_Tasks_Task_TResult__o *pSStack_38;
  RuStore_PayClient_ProductPurchase_o *pRStack_30;
  undefined8 uStack_28;
  
  if ((bRam000000000205a729 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<RuStorePayManager_<ConfirmPurchase>d__18>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a729 = 1;
    method = extraout_x1;
  }
  uStack_28 = 0;
  pRStack_30 = (RuStore_PayClient_ProductPurchase_o *)0x0;
  UStack_50.monitor = (void *)0x0;
  UStack_50.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_38 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_40 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edbbc8,method);
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Create(&SStack_68,(MethodInfo *)0x0);
  pSStack_38 = SStack_68.fields.m_builder.fields.m_task;
  pSStack_40 = SStack_68.fields.m_builder.fields.m_coreState.fields.m_defaultContextAction;
  UStack_50.monitor = SStack_68.fields.m_builder.fields.m_coreState.fields.m_stateMachine;
  UStack_50.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_50.klass._4_4_,0xffffffff);
  pRStack_30 = purchase;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)((ulong)&UStack_50 | 8),
             &UStack_50,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<RuStorePayManager_<ConfirmPurchase>d__18>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_50 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$IsPurchaseSuccessful  @ VA 0xEB57F4 (file offset 0xEB17F4)
// il2cpp signature: bool EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsPurchaseSuccessful (RuStore_PayClient_IPurchase_o* purchase, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsPurchaseSuccessful
               (RuStore_PayClient_IPurchase_o *purchase,MethodInfo *method)

{
  byte bVar1;
  
  if ((bRam000000000205a72a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee04c0);
    bRam000000000205a72a = 1;
  }
  if (purchase != (RuStore_PayClient_IPurchase_o *)0x0) {
    bVar1 = (_DAT_01ee04c0->_2).naturalAligment;
    if ((bVar1 <= (purchase->klass->_2).naturalAligment) &&
       ((purchase->klass->_2).typeHierarchy[(ulong)bVar1 - 1] == _DAT_01ee04c0)) {
      return *(int *)&purchase[8].klass == 9 || *(int *)&purchase[8].klass == 4;
    }
  }
  return false;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$IsPlatformSupported  @ VA 0xEB587C (file offset 0xEB187C)
// il2cpp signature: bool EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsPlatformSupported (const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsPlatformSupported(MethodInfo *method)

{
  return true;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$CheckPurchasesAvailabilityQuiet  @ VA 0xEB5884 (file offset 0xEB1884)
// il2cpp signature: System_Threading_Tasks_Task_bool__o* EuphoriaGames_DeathPark_RuStore_RuStorePayManager__CheckPurchasesAvailabilityQuiet (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_bool__o *
EuphoriaGames_DeathPark_RuStore_RuStorePayManager__CheckPurchasesAvailabilityQuiet
          (MethodInfo *method)

{
  System_Threading_Tasks_Task_bool__o *pSVar1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_68;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  System_Action_o *pSStack_40;
  System_Threading_Tasks_Task_TResult__o *pSStack_38;
  undefined8 uStack_30;
  
  if ((bRam000000000205a72b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Create__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<RuStorePayManager_<CheckPurchasesAvailabilityQuiet>d__21>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    bRam000000000205a72b = 1;
  }
  uStack_30 = 0;
  UStack_50.monitor = (void *)0x0;
  UStack_50.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_38 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_40 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01ed60c8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Create
            (&SStack_68,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Create__);
  pSStack_40 = SStack_68.fields.m_coreState.fields.m_defaultContextAction;
  UStack_50.monitor = SStack_68.fields.m_coreState.fields.m_stateMachine;
  pSStack_38 = SStack_68.fields.m_task;
  UStack_50.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_50.klass._4_4_,0xffffffff);
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             ((ulong)&UStack_50 | 8),&UStack_50,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<RuStorePayManager_<CheckPurchasesAvailabilityQuiet>d__21>__
            );
  pSVar1 = (System_Threading_Tasks_Task_bool__o *)
           System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                      ((ulong)&UStack_50 | 8),
                      _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__
                     );
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$GetProductId  @ VA 0xEB5964 (file offset 0xEB1964)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_RuStore_RuStorePayManager__GetProductId (RuStore_PayClient_IPurchase_o* purchase, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_RuStore_RuStorePayManager__GetProductId
          (RuStore_PayClient_IPurchase_o *purchase,MethodInfo *method)

{
  undefined4 uVar1;
  byte bVar2;
  byte bVar3;
  undefined8 uVar4;
  System_Type_o *pSVar5;
  Il2CppObject *actualValue;
  System_ArgumentOutOfRangeException_o *__this;
  System_String_o *paramName;
  System_String_o *message;
  MethodInfo *extraout_x1;
  long *plVar6;
  RuStore_PayClient_IPurchase_c *pRVar7;
  System_String_o *pSStack_28;
  
  if ((bRam000000000205a72e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_RuStore_PayClient_BaseValue<string>_get_value__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee04c0);
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_PayClient_SubscriptionPurchase_TypeInfo);
    bRam000000000205a72e = 1;
    method = extraout_x1;
  }
  if (purchase == (RuStore_PayClient_IPurchase_o *)0x0) {
LAB_00eb5a6c:
    func_0x00c48be4(purchase,method);
    pSVar5 = System_Object__GetType((Il2CppObject *)purchase,(MethodInfo *)0x0);
    func_0x00c48be4();
    actualValue = (Il2CppObject *)
                  (*(pSVar5->klass->vtable)._8_unknown.methodPtr)
                            (pSVar5,(pSVar5->klass->vtable)._8_unknown.method);
    il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edba70);
    __this = (System_ArgumentOutOfRangeException_o *)il2cpp_codegen_object_new();
    paramName = (System_String_o *)
                il2cpp_codegen_initialize_runtime_metadata_b(&StringLiteral_14182);
    message = (System_String_o *)il2cpp_codegen_initialize_runtime_metadata_b(&StringLiteral_15194);
    System_ArgumentOutOfRangeException___ctor
              (__this,paramName,actualValue,message,(MethodInfo *)0x0);
    uVar4 = il2cpp_codegen_initialize_runtime_metadata_b
                      (&Method_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_GetProductId__);
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception(__this,uVar4);
  }
  pRVar7 = purchase->klass;
  bVar2 = (pRVar7->_2).naturalAligment;
  bVar3 = (_DAT_01ee04c0->_2).naturalAligment;
  if ((bVar2 < bVar3) || ((pRVar7->_2).typeHierarchy[(ulong)bVar3 - 1] != _DAT_01ee04c0)) {
    bVar3 = (_RuStore_PayClient_SubscriptionPurchase_TypeInfo->_2).naturalAligment;
    if ((bVar2 < bVar3) ||
       ((pRVar7->_2).typeHierarchy[(ulong)bVar3 - 1] !=
        _RuStore_PayClient_SubscriptionPurchase_TypeInfo)) goto LAB_00eb5a6c;
    pRVar7 = purchase[7].klass;
  }
  else {
    pRVar7 = (RuStore_PayClient_IPurchase_c *)purchase[4].monitor;
  }
  if (pRVar7 != (RuStore_PayClient_IPurchase_c *)0x0) {
    plVar6 = *(long **)(*(long *)(_Method_RuStore_PayClient_BaseValue<string>_get_value__ + 0x20) +
                       0xc0);
    uVar1 = *(undefined4 *)(plVar6[1] + 0xfc);
    uVar4 = il2cpp_codegen_get_instance_field_address(pRVar7,*(undefined8 *)(*plVar6 + 0x80));
    func_0x01d1c5e0(&pSStack_28,uVar4,uVar1);
    return pSStack_28;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$RetrieveProducts  @ VA 0xEB5AFC (file offset 0xEB1AFC)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrieveProducts (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrieveProducts(MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_68;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  System_Action_o *pSStack_40;
  System_Threading_Tasks_Task_TResult__o *pSStack_38;
  undefined8 uStack_30;
  
  if ((bRam000000000205a72f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<RuStorePayManager_<RetrieveProducts>d__25>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a72f = 1;
  }
  uStack_30 = 0;
  UStack_50.monitor = (void *)0x0;
  UStack_50.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_38 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_40 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Create(&SStack_68,(MethodInfo *)0x0);
  pSStack_40 = SStack_68.fields.m_builder.fields.m_coreState.fields.m_defaultContextAction;
  UStack_50.monitor = SStack_68.fields.m_builder.fields.m_coreState.fields.m_stateMachine;
  pSStack_38 = SStack_68.fields.m_builder.fields.m_task;
  UStack_50.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_50.klass._4_4_,0xffffffff);
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)((ulong)&UStack_50 | 8),
             &UStack_50,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<RuStorePayManager_<RetrieveProducts>d__25>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_50 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$RetrievePurchases  @ VA 0xEB5BB4 (file offset 0xEB1BB4)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrievePurchases (bool force, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrievePurchases(bool force,MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  MethodInfo *extraout_x1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_78;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_60;
  System_Action_o *pSStack_50;
  System_Threading_Tasks_Task_TResult__o *pSStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  
  if ((bRam000000000205a730 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<RuStorePayManager_<RetrievePurchases>d__26>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a730 = 1;
    method = extraout_x1;
  }
  uStack_30 = 0;
  uStack_38 = 0;
  uStack_40 = 0;
  UStack_60.monitor = (void *)0x0;
  UStack_60.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_48 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_50 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edbbc8,method);
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Create(&SStack_78,(MethodInfo *)0x0);
  uStack_40 = CONCAT71(uStack_40._1_7_,force);
  pSStack_50 = SStack_78.fields.m_builder.fields.m_coreState.fields.m_defaultContextAction;
  UStack_60.monitor = SStack_78.fields.m_builder.fields.m_coreState.fields.m_stateMachine;
  pSStack_48 = SStack_78.fields.m_builder.fields.m_task;
  UStack_60.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_60.klass._4_4_,0xffffffff);
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)((ulong)&UStack_60 | 8),
             &UStack_60,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<RuStorePayManager_<RetrievePurchases>d__26>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_60 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$HandlePurchase  @ VA 0xEB5C7C (file offset 0xEB1C7C)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__HandlePurchase (RuStore_PayClient_IPurchase_o* purchase, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__HandlePurchase
               (RuStore_PayClient_IPurchase_o *purchase,MethodInfo *method)

{
  byte bVar1;
  byte bVar2;
  System_Type_o *pSVar3;
  Il2CppObject *actualValue;
  System_ArgumentOutOfRangeException_o *__this;
  System_String_o *paramName;
  System_String_o *message;
  undefined8 uVar4;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  RuStore_PayClient_IPurchase_c *pRVar5;
  
  if ((bRam000000000205a731 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee04c0);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_PayClient_SubscriptionPurchase_TypeInfo);
    bRam000000000205a731 = 1;
    method = extraout_x1;
  }
  if (purchase != (RuStore_PayClient_IPurchase_o *)0x0) {
    pRVar5 = purchase->klass;
    bVar1 = (pRVar5->_2).naturalAligment;
    bVar2 = (_DAT_01ee04c0->_2).naturalAligment;
    if ((bVar2 <= bVar1) && ((pRVar5->_2).typeHierarchy[(ulong)bVar2 - 1] == _DAT_01ee04c0)) {
      if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
        method = extraout_x1_01;
      }
      EuphoriaGames_DeathPark_RuStore_RuStorePayManager__HandlePurchase
                ((RuStore_PayClient_ProductPurchase_o *)purchase,method);
      return;
    }
    bVar2 = (_RuStore_PayClient_SubscriptionPurchase_TypeInfo->_2).naturalAligment;
    if ((bVar2 <= bVar1) &&
       ((pRVar5->_2).typeHierarchy[(ulong)bVar2 - 1] ==
        _RuStore_PayClient_SubscriptionPurchase_TypeInfo)) {
      if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
        method = extraout_x1_00;
      }
      EuphoriaGames_DeathPark_RuStore_RuStorePayManager__HandlePurchase
                ((RuStore_PayClient_SubscriptionPurchase_o *)purchase,method);
      return;
    }
  }
  func_0x00c48be4(purchase);
  pSVar3 = System_Object__GetType((Il2CppObject *)purchase,(MethodInfo *)0x0);
  func_0x00c48be4();
  actualValue = (Il2CppObject *)
                (*(pSVar3->klass->vtable)._8_unknown.methodPtr)
                          (pSVar3,(pSVar3->klass->vtable)._8_unknown.method);
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edba70);
  __this = (System_ArgumentOutOfRangeException_o *)il2cpp_codegen_object_new();
  paramName = (System_String_o *)il2cpp_codegen_initialize_runtime_metadata_b(&StringLiteral_14182);
  message = (System_String_o *)il2cpp_codegen_initialize_runtime_metadata_b(&StringLiteral_15194);
  System_ArgumentOutOfRangeException___ctor(__this,paramName,actualValue,message,(MethodInfo *)0x0);
  uVar4 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_HandlePurchase__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this,uVar4);
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$HandlePurchase  @ VA 0xEB5DFC (file offset 0xEB1DFC)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__HandlePurchase (RuStore_PayClient_ProductPurchase_o* purchase, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__HandlePurchase
               (RuStore_PayClient_ProductPurchase_o *purchase,MethodInfo *method)

{
  undefined4 uVar1;
  uint uVar2;
  System_Object_array *pSVar3;
  long lVar4;
  RuStore_PayClient_ProductId_o *pRVar5;
  undefined8 uVar6;
  Il2CppObject *pIVar7;
  MethodInfo *extraout_x1;
  MethodInfo *in_x4;
  long *plVar8;
  ulong uVar9;
  EuphoriaGames_DeathPark_Utils_Logger_o *pEVar10;
  int32_t iStack_48;
  undefined4 uStack_44;
  
  if ((bRam000000000205a732 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_RuStore_PayClient_BaseValue<string>_get_value__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<IPurchase>_Add__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee04e0);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15045);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5025);
    bRam000000000205a732 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,method);
  }
  pEVar10 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
            **(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
  pSVar3 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,3);
  if (pSVar3 == (System_Object_array *)0x0) goto LAB_00eb6124;
  if ((_StringLiteral_5025 != (Il2CppObject *)0x0) &&
     (lVar4 = il2cpp_codegen_isinst(_StringLiteral_5025,(((pSVar3->obj).klass)->_1).element_class),
     lVar4 == 0)) goto LAB_00eb612c;
  if ((int)pSVar3->max_length == 0) goto LAB_00eb6128;
  pSVar3->m_Items[0] = _StringLiteral_5025;
  if ((purchase == (RuStore_PayClient_ProductPurchase_o *)0x0) ||
     (pRVar5 = (purchase->fields)._productId_k__BackingField,
     pRVar5 == (RuStore_PayClient_ProductId_o *)0x0)) goto LAB_00eb6124;
  plVar8 = *(long **)(*(long *)(_Method_RuStore_PayClient_BaseValue<string>_get_value__ + 0x20) +
                     0xc0);
  uVar1 = *(undefined4 *)(plVar8[1] + 0xfc);
  uVar6 = il2cpp_codegen_get_instance_field_address(pRVar5,*(undefined8 *)(*plVar8 + 0x80));
  func_0x01d1c5e0(&iStack_48,uVar6,uVar1);
  pIVar7 = (Il2CppObject *)CONCAT44(uStack_44,iStack_48);
  if ((pIVar7 != (Il2CppObject *)0x0) &&
     (lVar4 = il2cpp_codegen_isinst(pIVar7,(((pSVar3->obj).klass)->_1).element_class), lVar4 == 0))
  {
LAB_00eb612c:
    uVar6 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception(uVar6,0);
  }
  if ((pSVar3->max_length & 0xfffffffe) != 0) {
    pSVar3->m_Items[1] = pIVar7;
    iStack_48 = (purchase->fields)._status_k__BackingField;
    pIVar7 = (Il2CppObject *)func_0x00d216f0(_DAT_01ee04e0,&iStack_48);
    if ((pIVar7 != (Il2CppObject *)0x0) &&
       (lVar4 = il2cpp_codegen_isinst(pIVar7,(((pSVar3->obj).klass)->_1).element_class), lVar4 == 0)
       ) goto LAB_00eb612c;
    if (2 < (uint)pSVar3->max_length) {
      pSVar3->m_Items[2] = pIVar7;
      if (pEVar10 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
        EuphoriaGames_DeathPark_Utils_Logger__LogInternal(pEVar10,1,3,pSVar3,in_x4);
        uVar2 = (purchase->fields)._status_k__BackingField;
        if (uVar2 < 0xb) {
          if (((1 << (ulong)(uVar2 & 0x1f) & 0x5efU) == 0) &&
             ((uVar2 != 4 || ((purchase->fields)._productType_k__BackingField != 1)))) {
            if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            lVar4 = *(long *)(*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo
                                       + 0xb8) + 0x10);
            if (lVar4 == 0) goto LAB_00eb6124;
            func_0x00e271f8(lVar4,purchase,_Method_System_Collections_Generic_List<IPurchase>_Add__)
            ;
          }
          return;
        }
        if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        pEVar10 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
                  **(undefined8 **)
                    (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
        pSVar3 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,3);
        if (pSVar3 != (System_Object_array *)0x0) {
          if ((_StringLiteral_5025 != (Il2CppObject *)0x0) &&
             (lVar4 = il2cpp_codegen_isinst
                                (_StringLiteral_5025,(((pSVar3->obj).klass)->_1).element_class),
             lVar4 == 0)) goto LAB_00eb612c;
          uVar9 = (ulong)(uint)pSVar3->max_length;
          if (uVar9 == 0) goto LAB_00eb6128;
          pSVar3->m_Items[0] = _StringLiteral_5025;
          if (_StringLiteral_15045 != (Il2CppObject *)0x0) {
            lVar4 = il2cpp_codegen_isinst
                              (_StringLiteral_15045,(((pSVar3->obj).klass)->_1).element_class);
            if (lVar4 == 0) goto LAB_00eb612c;
            uVar9 = pSVar3->max_length;
          }
          if ((uVar9 & 0xfffffffe) != 0) {
            pSVar3->m_Items[1] = _StringLiteral_15045;
            iStack_48 = (purchase->fields)._status_k__BackingField;
            pIVar7 = (Il2CppObject *)func_0x00d216f0(_DAT_01ee04e0,&iStack_48);
            if ((pIVar7 != (Il2CppObject *)0x0) &&
               (lVar4 = il2cpp_codegen_isinst(pIVar7,(((pSVar3->obj).klass)->_1).element_class),
               lVar4 == 0)) goto LAB_00eb612c;
            if (2 < (uint)pSVar3->max_length) {
              pSVar3->m_Items[2] = pIVar7;
              if (pEVar10 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
                EuphoriaGames_DeathPark_Utils_Logger__LogInternal(pEVar10,2,2,pSVar3,in_x4);
                return;
              }
              goto LAB_00eb6124;
            }
          }
          goto LAB_00eb6128;
        }
      }
LAB_00eb6124:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
LAB_00eb6128:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_index_out_of_range_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$HandlePurchase  @ VA 0xEB6138 (file offset 0xEB2138)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__HandlePurchase (RuStore_PayClient_SubscriptionPurchase_o* purchase, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__HandlePurchase
               (RuStore_PayClient_SubscriptionPurchase_o *purchase,MethodInfo *method)

{
  undefined4 uVar1;
  System_Object_array *pSVar2;
  long lVar3;
  RuStore_PayClient_ProductId_o *pRVar4;
  undefined8 uVar5;
  Il2CppObject *pIVar6;
  MethodInfo *extraout_x1;
  MethodInfo *in_x4;
  long *plVar7;
  ulong uVar8;
  EuphoriaGames_DeathPark_Utils_Logger_o *pEVar9;
  int32_t iStack_4c;
  Il2CppObject *pIStack_48;
  
  if ((bRam000000000205a733 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_RuStore_PayClient_BaseValue<string>_get_value__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&RuStore_PayClient_SubscriptionPurchaseStatus_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5025);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14753);
    bRam000000000205a733 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,method);
  }
  pEVar9 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
           **(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
  pSVar2 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,3);
  if (pSVar2 == (System_Object_array *)0x0) {
LAB_00eb6394:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if ((_StringLiteral_5025 != (Il2CppObject *)0x0) &&
     (lVar3 = il2cpp_codegen_isinst(_StringLiteral_5025,(((pSVar2->obj).klass)->_1).element_class),
     lVar3 == 0)) goto LAB_00eb639c;
  if ((int)pSVar2->max_length == 0) goto LAB_00eb6398;
  pSVar2->m_Items[0] = _StringLiteral_5025;
  if ((purchase == (RuStore_PayClient_SubscriptionPurchase_o *)0x0) ||
     (pRVar4 = (purchase->fields)._productId_k__BackingField,
     pRVar4 == (RuStore_PayClient_ProductId_o *)0x0)) goto LAB_00eb6394;
  plVar7 = *(long **)(*(long *)(_Method_RuStore_PayClient_BaseValue<string>_get_value__ + 0x20) +
                     0xc0);
  uVar1 = *(undefined4 *)(plVar7[1] + 0xfc);
  uVar5 = il2cpp_codegen_get_instance_field_address(pRVar4,*(undefined8 *)(*plVar7 + 0x80));
  func_0x01d1c5e0(&pIStack_48,uVar5,uVar1);
  if ((pIStack_48 != (Il2CppObject *)0x0) &&
     (lVar3 = il2cpp_codegen_isinst(pIStack_48,(((pSVar2->obj).klass)->_1).element_class),
     lVar3 == 0)) {
LAB_00eb639c:
    uVar5 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception(uVar5,0);
  }
  if ((pSVar2->max_length & 0xfffffffe) != 0) {
    pSVar2->m_Items[1] = pIStack_48;
    iStack_4c = (purchase->fields)._status_k__BackingField;
    pIVar6 = (Il2CppObject *)
             func_0x00d216f0(_RuStore_PayClient_SubscriptionPurchaseStatus_TypeInfo,&iStack_4c);
    if ((pIVar6 != (Il2CppObject *)0x0) &&
       (lVar3 = il2cpp_codegen_isinst(pIVar6,(((pSVar2->obj).klass)->_1).element_class), lVar3 == 0)
       ) goto LAB_00eb639c;
    if (2 < (uint)pSVar2->max_length) {
      pSVar2->m_Items[2] = pIVar6;
      if (pEVar9 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
        EuphoriaGames_DeathPark_Utils_Logger__LogInternal(pEVar9,1,3,pSVar2,in_x4);
        pEVar9 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
                 **(undefined8 **)
                   (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
        pSVar2 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
        if (pSVar2 != (System_Object_array *)0x0) {
          if ((_StringLiteral_5025 != (Il2CppObject *)0x0) &&
             (lVar3 = il2cpp_codegen_isinst
                                (_StringLiteral_5025,(((pSVar2->obj).klass)->_1).element_class),
             lVar3 == 0)) goto LAB_00eb639c;
          uVar8 = (ulong)(uint)pSVar2->max_length;
          if (uVar8 == 0) goto LAB_00eb6398;
          pSVar2->m_Items[0] = _StringLiteral_5025;
          if (_StringLiteral_14753 != (Il2CppObject *)0x0) {
            lVar3 = il2cpp_codegen_isinst
                              (_StringLiteral_14753,(((pSVar2->obj).klass)->_1).element_class);
            if (lVar3 == 0) goto LAB_00eb639c;
            uVar8 = pSVar2->max_length;
          }
          if ((uVar8 & 0xfffffffe) == 0) goto LAB_00eb6398;
          pSVar2->m_Items[1] = _StringLiteral_14753;
          if (pEVar9 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
            EuphoriaGames_DeathPark_Utils_Logger__LogInternal(pEVar9,2,2,pSVar2,in_x4);
            return;
          }
        }
      }
      goto LAB_00eb6394;
    }
  }
LAB_00eb6398:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_index_out_of_range_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$EnsureAuthorized  @ VA 0xEB63A8 (file offset 0xEB23A8)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_RuStore_RuStorePayManager__EnsureAuthorized (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_RuStore_RuStorePayManager__EnsureAuthorized(MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_68;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  System_Action_o *pSStack_40;
  System_Threading_Tasks_Task_TResult__o *pSStack_38;
  undefined8 uStack_30;
  
  if ((bRam000000000205a734 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<RuStorePayManager_<EnsureAuthorized>d__30>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a734 = 1;
  }
  uStack_30 = 0;
  UStack_50.monitor = (void *)0x0;
  UStack_50.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_38 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_40 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Create(&SStack_68,(MethodInfo *)0x0);
  pSStack_40 = SStack_68.fields.m_builder.fields.m_coreState.fields.m_defaultContextAction;
  UStack_50.monitor = SStack_68.fields.m_builder.fields.m_coreState.fields.m_stateMachine;
  pSStack_38 = SStack_68.fields.m_builder.fields.m_task;
  UStack_50.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_50.klass._4_4_,0xffffffff);
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)((ulong)&UStack_50 | 8),
             &UStack_50,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<RuStorePayManager_<EnsureAuthorized>d__30>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_50 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$IsAuthorized  @ VA 0xEB6460 (file offset 0xEB2460)
// il2cpp signature: System_Threading_Tasks_Task_bool__o* EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsAuthorized (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_bool__o *
EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsAuthorized(MethodInfo *method)

{
  System_Threading_Tasks_Task_bool__o *pSVar1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_68;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  System_Action_o *pSStack_40;
  System_Threading_Tasks_Task_TResult__o *pSStack_38;
  undefined8 uStack_30;
  
  if ((bRam000000000205a735 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Create__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<RuStorePayManager_<IsAuthorized>d__31>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    bRam000000000205a735 = 1;
  }
  uStack_30 = 0;
  UStack_50.monitor = (void *)0x0;
  UStack_50.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_38 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_40 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01ed60c8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Create
            (&SStack_68,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Create__);
  pSStack_40 = SStack_68.fields.m_coreState.fields.m_defaultContextAction;
  UStack_50.monitor = SStack_68.fields.m_coreState.fields.m_stateMachine;
  pSStack_38 = SStack_68.fields.m_task;
  UStack_50.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_50.klass._4_4_,0xffffffff);
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             ((ulong)&UStack_50 | 8),&UStack_50,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<RuStorePayManager_<IsAuthorized>d__31>__
            );
  pSVar1 = (System_Threading_Tasks_Task_bool__o *)
           System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                      ((ulong)&UStack_50 | 8),
                      _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__
                     );
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$Test  @ VA 0xEB6540 (file offset 0xEB2540)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Test (System_String_o* productId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Test
          (System_String_o *productId,MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  MethodInfo *extraout_x1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_78;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_60;
  System_Action_o *pSStack_50;
  System_Threading_Tasks_Task_TResult__o *pSStack_48;
  System_String_o *pSStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  undefined8 uStack_28;
  
  if ((bRam000000000205a736 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<RuStorePayManager_<Test>d__33>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a736 = 1;
    method = extraout_x1;
  }
  uStack_38 = 0;
  pSStack_40 = (System_String_o *)0x0;
  uStack_28 = 0;
  uStack_30 = 0;
  UStack_60.monitor = (void *)0x0;
  UStack_60.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_48 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_50 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edbbc8,method);
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Create(&SStack_78,(MethodInfo *)0x0);
  pSStack_48 = SStack_78.fields.m_builder.fields.m_task;
  pSStack_50 = SStack_78.fields.m_builder.fields.m_coreState.fields.m_defaultContextAction;
  UStack_60.monitor = SStack_78.fields.m_builder.fields.m_coreState.fields.m_stateMachine;
  UStack_60.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_60.klass._4_4_,0xffffffff);
  pSStack_40 = productId;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)((ulong)&UStack_60 | 8),
             &UStack_60,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<RuStorePayManager_<Test>d__33>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_60 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager$$.cctor  @ VA 0xEB65FC (file offset 0xEB25FC)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager___cctor(MethodInfo *method)

{
  System_RuntimeTypeHandle_o handle;
  undefined8 uVar1;
  System_Type_o *type;
  EuphoriaGames_DeathPark_Utils_Logger_o *pEVar2;
  System_Collections_Generic_List_T__o *pSVar3;
  MethodInfo *in_x2;
  
  if ((bRam000000000205a737 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<IPurchase>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Product>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed91d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8f38);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf530);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5128);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    bRam000000000205a737 = 1;
  }
  handle.fields.value = _DAT_01ed5128;
  if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  type = System_Type__GetTypeFromHandle(handle,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edf530 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edf530);
  }
  pEVar2 = EuphoriaGames_DeathPark_Utils_Logger__Create(type,0,in_x2);
  **(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) = pEVar2;
  pSVar3 = (System_Collections_Generic_List_T__o *)il2cpp_codegen_object_new(_DAT_01ed91d8);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            (pSVar3,_Method_System_Collections_Generic_List<Product>__ctor__);
  uVar1 = _DAT_01ed8f38;
  *(System_Collections_Generic_List_T__o **)
   (*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) + 8) = pSVar3;
  pSVar3 = (System_Collections_Generic_List_T__o *)il2cpp_codegen_object_new(uVar1);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            (pSVar3,_Method_System_Collections_Generic_List<IPurchase>__ctor__);
  *(System_Collections_Generic_List_T__o **)
   (*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) + 0x10) = pSVar3;
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<>c$$.cctor  @ VA 0xEB6758 (file offset 0xEB2758)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a741 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c_TypeInfo);
    bRam000000000205a741 = 1;
  }
  __this = (Il2CppObject *)
           il2cpp_codegen_object_new
                     (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c_TypeInfo + 0xb8) = __this
  ;
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<>c$$.ctor  @ VA 0xEB67B4 (file offset 0xEB27B4)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c___ctor (EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c___ctor
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<>c$$<RegisterLoggingFormatters>b__10_0  @ VA 0xEB67BC (file offset 0xEB27BC)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c___RegisterLoggingFormatters_b__10_0 (EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c_o* __this, RuStore_PayClient_Product_o* product, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c__<RegisterLoggingFormatters>b__10_0
          (EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c_o *__this,
          RuStore_PayClient_Product_o *product,MethodInfo *method)

{
  undefined4 uVar1;
  int32_t iVar2;
  System_String_o *value;
  RuStore_PayClient_ProductId_o *pRVar3;
  undefined8 uVar4;
  RuStore_PayClient_AmountLabel_o *pRVar5;
  System_Text_StringBuilder_o *pSVar6;
  Il2CppObject *value_00;
  System_String_o *pSVar7;
  long *plVar8;
  int32_t iStack_28;
  undefined4 uStack_24;
  
  if ((bRam000000000205a742 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_RuStore_PayClient_BaseValue<string>_get_value__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0510);
    il2cpp_codegen_initialize_runtime_metadata(&System_Text_StringBuilder_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7505);
    bRam000000000205a742 = 1;
  }
  if ((product != (RuStore_PayClient_Product_o *)0x0) &&
     (pRVar3 = (product->fields)._productId_k__BackingField,
     pRVar3 != (RuStore_PayClient_ProductId_o *)0x0)) {
    plVar8 = *(long **)(*(long *)(_Method_RuStore_PayClient_BaseValue<string>_get_value__ + 0x20) +
                       0xc0);
    uVar1 = *(undefined4 *)(plVar8[1] + 0xfc);
    uVar4 = il2cpp_codegen_get_instance_field_address(pRVar3,*(undefined8 *)(*plVar8 + 0x80));
    func_0x01d1c5e0(&iStack_28,uVar4,uVar1);
    pRVar5 = (product->fields)._amountLabel_k__BackingField;
    if (pRVar5 != (RuStore_PayClient_AmountLabel_o *)0x0) {
      plVar8 = *(long **)(*(long *)(_Method_RuStore_PayClient_BaseValue<string>_get_value__ + 0x20)
                         + 0xc0);
      pSVar7 = (System_String_o *)CONCAT44(uStack_24,iStack_28);
      iVar2 = (product->fields)._type_k__BackingField;
      uVar1 = *(undefined4 *)(plVar8[1] + 0xfc);
      uVar4 = il2cpp_codegen_get_instance_field_address(pRVar5,*(undefined8 *)(*plVar8 + 0x80));
      func_0x01d1c5e0(&iStack_28,uVar4,uVar1);
      value = (System_String_o *)CONCAT44(uStack_24,iStack_28);
      pSVar6 = (System_Text_StringBuilder_o *)
               il2cpp_codegen_object_new(_System_Text_StringBuilder_TypeInfo);
      System_Text_StringBuilder___ctor(pSVar6,(MethodInfo *)0x0);
      if (((pSVar6 != (System_Text_StringBuilder_o *)0x0) &&
          (pSVar6 = System_Text_StringBuilder__Append(pSVar6,_StringLiteral_7505,(MethodInfo *)0x0),
          pSVar6 != (System_Text_StringBuilder_o *)0x0)) &&
         (pSVar6 = System_Text_StringBuilder__Append(pSVar6,pSVar7,(MethodInfo *)0x0),
         pSVar6 != (System_Text_StringBuilder_o *)0x0)) {
        pSVar6 = System_Text_StringBuilder__Append(pSVar6,0x20,(MethodInfo *)0x0);
        iStack_28 = iVar2;
        value_00 = (Il2CppObject *)func_0x00d216f0(_DAT_01ee0510,&iStack_28);
        if (((pSVar6 != (System_Text_StringBuilder_o *)0x0) &&
            (pSVar6 = System_Text_StringBuilder__Append(pSVar6,value_00,(MethodInfo *)0x0),
            pSVar6 != (System_Text_StringBuilder_o *)0x0)) &&
           ((pSVar6 = System_Text_StringBuilder__Append(pSVar6,0x20,(MethodInfo *)0x0),
            pSVar6 != (System_Text_StringBuilder_o *)0x0 &&
            (pSVar6 = System_Text_StringBuilder__Append(pSVar6,value,(MethodInfo *)0x0),
            pSVar6 != (System_Text_StringBuilder_o *)0x0)))) {
          pSVar7 = (System_String_o *)
                   (*(pSVar6->klass->vtable)._3_ToString.methodPtr)
                             (pSVar6,(pSVar6->klass->vtable)._3_ToString.method);
          return pSVar7;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<>c$$<RegisterLoggingFormatters>b__10_1  @ VA 0xEB695C (file offset 0xEB295C)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c___RegisterLoggingFormatters_b__10_1 (EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c_o* __this, RuStore_PayClient_IPurchase_o* purchase, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c__<RegisterLoggingFormatters>b__10_1
          (EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c_o *__this,
          RuStore_PayClient_IPurchase_o *purchase,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  ushort uVar3;
  System_String_o *pSVar4;
  System_String_o *value;
  VirtualInvokeData *pVVar5;
  Il2CppObject *value_00;
  long lVar6;
  undefined8 uVar7;
  System_Text_StringBuilder_o *pSVar8;
  RuStore_PayClient_IPurchase_c *pRVar9;
  long *plVar10;
  ulong uVar11;
  int32_t *piVar12;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o self;
  System_String_o *pSStack_38;
  
  if ((bRam000000000205a743 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_RuStore_PayClient_BaseValue<string>_get_value__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede788);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_ObjectExtension_GetDisplayTypeName<IPurchase>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&System_Text_StringBuilder_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1541);
    bRam000000000205a743 = 1;
  }
  self.monitor = 
  _Method_EuphoriaGames_DeathPark_Utils_ObjectExtension_GetDisplayTypeName<IPurchase>__;
  self.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)purchase;
  pSVar4 = EuphoriaGames_DeathPark_Utils_ObjectExtension__GetDisplayTypeName<__Il2CppFullySharedGenericType>
                     (self,(MethodInfo_F462EC *)method);
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
  }
  value = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__GetProductId
                    (purchase,(MethodInfo *)0x0);
  if (purchase != (RuStore_PayClient_IPurchase_o *)0x0) {
    pRVar9 = purchase->klass;
    uVar2._0_1_ = (pRVar9->_2).rank;
    uVar2._1_1_ = (pRVar9->_2).minimumAlignment;
    uVar11 = (ulong)uVar2;
    if (uVar11 != 0) {
      piVar12 = &((pRVar9->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2))->interfaceType == _DAT_01ede788) {
          pVVar5 = pRVar9->vtable + (*piVar12 + 4);
          goto LAB_00eb6a6c;
        }
        uVar11 = uVar11 - 1;
        piVar12 = piVar12 + 4;
      } while (uVar11 != 0);
    }
    pVVar5 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(purchase,_DAT_01ede788,4)
    ;
LAB_00eb6a6c:
    value_00 = (Il2CppObject *)(*pVVar5->methodPtr)(purchase,pVVar5->method);
    pRVar9 = purchase->klass;
    uVar3._0_1_ = (pRVar9->_2).rank;
    uVar3._1_1_ = (pRVar9->_2).minimumAlignment;
    uVar11 = (ulong)uVar3;
    if (uVar11 != 0) {
      piVar12 = &((pRVar9->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2))->interfaceType == _DAT_01ede788) {
          pVVar5 = pRVar9->vtable + (*piVar12 + 1);
          goto LAB_00eb6acc;
        }
        uVar11 = uVar11 - 1;
        piVar12 = piVar12 + 4;
      } while (uVar11 != 0);
    }
    pVVar5 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(purchase,_DAT_01ede788,1)
    ;
LAB_00eb6acc:
    lVar6 = (*pVVar5->methodPtr)(purchase,pVVar5->method);
    if (lVar6 != 0) {
      plVar10 = *(long **)(*(long *)(_Method_RuStore_PayClient_BaseValue<string>_get_value__ + 0x20)
                          + 0xc0);
      uVar1 = *(undefined4 *)(plVar10[1] + 0xfc);
      uVar7 = il2cpp_codegen_get_instance_field_address(lVar6,*(undefined8 *)(*plVar10 + 0x80));
      func_0x01d1c5e0(&pSStack_38,uVar7,uVar1);
      pSVar8 = (System_Text_StringBuilder_o *)
               il2cpp_codegen_object_new(_System_Text_StringBuilder_TypeInfo);
      System_Text_StringBuilder___ctor(pSVar8,(MethodInfo *)0x0);
      if ((((((pSVar8 != (System_Text_StringBuilder_o *)0x0) &&
             (pSVar8 = System_Text_StringBuilder__Append(pSVar8,pSVar4,(MethodInfo *)0x0),
             pSVar8 != (System_Text_StringBuilder_o *)0x0)) &&
            (pSVar8 = System_Text_StringBuilder__Append
                                (pSVar8,_StringLiteral_1541,(MethodInfo *)0x0),
            pSVar8 != (System_Text_StringBuilder_o *)0x0)) &&
           ((pSVar8 = System_Text_StringBuilder__Append(pSVar8,value,(MethodInfo *)0x0),
            pSVar8 != (System_Text_StringBuilder_o *)0x0 &&
            (pSVar8 = System_Text_StringBuilder__Append(pSVar8,0x20,(MethodInfo *)0x0),
            pSVar8 != (System_Text_StringBuilder_o *)0x0)))) &&
          ((pSVar8 = System_Text_StringBuilder__Append(pSVar8,pSVar4,(MethodInfo *)0x0),
           pSVar8 != (System_Text_StringBuilder_o *)0x0 &&
           ((pSVar8 = System_Text_StringBuilder__Append(pSVar8,0x20,(MethodInfo *)0x0),
            pSVar8 != (System_Text_StringBuilder_o *)0x0 &&
            (pSVar8 = System_Text_StringBuilder__Append(pSVar8,value_00,(MethodInfo *)0x0),
            pSVar8 != (System_Text_StringBuilder_o *)0x0)))))) &&
         ((pSVar8 = System_Text_StringBuilder__Append(pSVar8,0x20,(MethodInfo *)0x0),
          pSVar8 != (System_Text_StringBuilder_o *)0x0 &&
          (pSVar8 = System_Text_StringBuilder__Append(pSVar8,pSStack_38,(MethodInfo *)0x0),
          pSVar8 != (System_Text_StringBuilder_o *)0x0)))) {
                    /* WARNING: Could not recover jumptable at 0x00eb6be8. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        pSVar4 = (System_String_o *)
                 (*(pSVar8->klass->vtable)._3_ToString.methodPtr)
                           (pSVar8,(pSVar8->klass->vtable)._3_ToString.method);
        return pSVar4;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<>c__DisplayClass23_0$$.ctor  @ VA 0xEB6BF0 (file offset 0xEB2BF0)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c__DisplayClass23_0___ctor (EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c__DisplayClass23_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c__DisplayClass23_0___ctor
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c__DisplayClass23_0_o *__this,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<>c__DisplayClass23_0$$<FindPurchase>b__0  @ VA 0xEB6BF8 (file offset 0xEB2BF8)
// il2cpp signature: bool EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c__DisplayClass23_0___FindPurchase_b__0 (EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c__DisplayClass23_0_o* __this, RuStore_PayClient_IPurchase_o* p, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<>c__DisplayClass23_0__<FindPurchase>b__0
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager___c__DisplayClass23_0_o *__this,
               RuStore_PayClient_IPurchase_o *p,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  
  if ((bRam000000000205a744 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    bRam000000000205a744 = 1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  a = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__GetProductId(p,(MethodInfo *)0x0);
  bVar1 = System_String__op_Equality(a,(__this->fields).productId,(MethodInfo *)0x0);
  return bVar1;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<CheckPurchasesAvailabilityQuiet>d__21$$MoveNext  @ VA 0xEB6C68 (file offset 0xEB2C68)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__CheckPurchasesAvailabilityQuiet_d__21__MoveNext (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__CheckPurchasesAvailabilityQuiet_d__21_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<CheckPurchasesAvailabilityQuiet>d__21__MoveNext
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__CheckPurchasesAvailabilityQuiet_d__21_o
                *__this,MethodInfo *method)

{
  long lVar1;
  bool bVar2;
  System_Threading_Tasks_Task_bool__o *__this_00;
  MethodInfo_F905DC *in_x3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  System_Runtime_CompilerServices_TaskAwaiter_TResult__Fields SStack_48;
  undefined1 auStack_38 [8];
  
  if ((bRam000000000205a745 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_RuStorePayManager_<CheckPurchasesAvailabilityQuiet>d__21>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
    bRam000000000205a745 = 1;
  }
  SStack_48.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
  if ((__this->fields).__1__state == 0) {
    SStack_48.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    __this_00 = EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__CheckPurchasesAvailability
                          ((MethodInfo *)0x0);
    if (__this_00 == (System_Threading_Tasks_Task_bool__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_48.m_task =
         (System_Threading_Tasks_Task_TResult__o *)
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   ((System_Threading_Tasks_Task_TResult__o *)__this_00,
                    _Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
    bVar2 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&SStack_48,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
    if (!bVar2) {
      (__this->fields).__1__state = 0;
      lVar1 = _DAT_01ed60c8;
      (__this->fields).__u__1.fields.m_task = SStack_48.m_task;
      if (*(int *)(lVar1 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                 &(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_48,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_RuStorePayManager_<CheckPurchasesAvailabilityQuiet>d__21>__
                );
      return;
    }
  }
  UVar3 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                    ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&SStack_48,
                     (MethodInfo_10646A8 *)auStack_38);
  auStack_38[4] = auStack_38[0] != '\0';
  (__this->fields).__1__state = -2;
  if (*(int *)(_DAT_01ed60c8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ed60c8,UVar3.monitor);
  }
  UVar3.monitor = _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__;
  UVar3.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_38 + 4);
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetResult
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,UVar3,in_x3);
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<CheckPurchasesAvailabilityQuiet>d__21$$SetStateMachine  @ VA 0xEB7098 (file offset 0xEB3098)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__CheckPurchasesAvailabilityQuiet_d__21__SetStateMachine (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__CheckPurchasesAvailabilityQuiet_d__21_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<CheckPurchasesAvailabilityQuiet>d__21__SetStateMachine
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__CheckPurchasesAvailabilityQuiet_d__21_o
                *__this,System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,
               MethodInfo *method)

{
  if ((bRam000000000205a746 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetStateMachine__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    bRam000000000205a746 = 1;
  }
  if (*(int *)(_DAT_01ed60c8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetStateMachine
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,stateMachine,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetStateMachine__)
  ;
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<ConfirmPurchase>d__18$$MoveNext  @ VA 0xEB7114 (file offset 0xEB3114)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__ConfirmPurchase_d__18__MoveNext (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__ConfirmPurchase_d__18_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<ConfirmPurchase>d__18__MoveNext
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__ConfirmPurchase_d__18_o *__this,
               MethodInfo *method)

{
  undefined4 uVar1;
  long lVar2;
  bool bVar3;
  RuStore_PayClient_PurchaseId_o *pRVar4;
  undefined8 uVar5;
  System_Threading_Tasks_Task_o *__this_00;
  System_Collections_Generic_List_T__o *__this_01;
  System_ArgumentException_o *__this_02;
  System_String_o *message;
  System_String_o *paramName;
  MethodInfo *extraout_x1;
  MethodInfo_10188A8 *in_x3;
  RuStore_PayClient_ProductPurchase_o *pRVar6;
  long *plVar7;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o item;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_30;
  
  if ((bRam000000000205a747 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_RuStorePayManager_<ConfirmPurchase>d__18>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_RuStore_PayClient_BaseValue<string>_get_value__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<IPurchase>_Remove__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    bRam000000000205a747 = 1;
    method = extraout_x1;
  }
  UStack_30.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  if ((__this->fields).__1__state == 0) {
    UStack_30.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
         (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    pRVar6 = (__this->fields).purchase;
    if ((pRVar6 == (RuStore_PayClient_ProductPurchase_o *)0x0) ||
       ((pRVar6->fields)._status_k__BackingField != 9)) {
      il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edba60,method);
      __this_02 = (System_ArgumentException_o *)il2cpp_codegen_object_new();
      message = (System_String_o *)
                il2cpp_codegen_initialize_runtime_metadata_b(&StringLiteral_15207);
      paramName = (System_String_o *)
                  il2cpp_codegen_initialize_runtime_metadata_b(&StringLiteral_14182);
      System_ArgumentException___ctor(__this_02,message,paramName,(MethodInfo *)0x0);
      uVar5 = il2cpp_codegen_initialize_runtime_metadata_b
                        (&
                         Method_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<ConfirmPurchase>d__18_MoveNext__
                        );
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(__this_02,uVar5);
    }
    pRVar4 = (pRVar6->fields)._purchaseId_k__BackingField;
    if (pRVar4 == (RuStore_PayClient_PurchaseId_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    plVar7 = *(long **)(*(long *)(_Method_RuStore_PayClient_BaseValue<string>_get_value__ + 0x20) +
                       0xc0);
    uVar1 = *(undefined4 *)(plVar7[1] + 0xfc);
    uVar5 = il2cpp_codegen_get_instance_field_address(pRVar4,*(undefined8 *)(*plVar7 + 0x80));
    func_0x01d1c5e0(&UStack_30.monitor,uVar5,uVar1);
    __this_00 = EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__ConfirmPurchase
                          ((System_String_o *)UStack_30.monitor,(MethodInfo *)0x0);
    if (__this_00 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UStack_30.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
         System_Threading_Tasks_Task__GetAwaiter(__this_00,(MethodInfo *)0x0);
    bVar3 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_o)&UStack_30,(MethodInfo *)0x0);
    lVar2 = _DAT_01edbbc8;
    if (!bVar3) {
      (__this->fields).__1__state = 0;
      (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)UStack_30.klass;
      if (*(int *)(lVar2 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,&UStack_30,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_RuStorePayManager_<ConfirmPurchase>d__18>__
                );
      return;
    }
  }
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&UStack_30,(MethodInfo *)0x0);
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_01 = *(System_Collections_Generic_List_T__o **)
               (*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) + 0x10
               );
  if (__this_01 != (System_Collections_Generic_List_T__o *)0x0) {
    item.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(__this->fields).purchase
    ;
    item.monitor = _Method_System_Collections_Generic_List<IPurchase>_Remove__;
    System_Collections_Generic_List<__Il2CppFullySharedGenericType>__Remove(__this_01,item,in_x3);
    lVar2 = _DAT_01edbbc8;
    (__this->fields).__1__state = -2;
    if (*(int *)(lVar2 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
              (&(__this->fields).__t__builder,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<ConfirmPurchase>d__18$$SetStateMachine  @ VA 0xEB741C (file offset 0xEB341C)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__ConfirmPurchase_d__18__SetStateMachine (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__ConfirmPurchase_d__18_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<ConfirmPurchase>d__18__SetStateMachine
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__ConfirmPurchase_d__18_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a748 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a748 = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<EnsureAuthorized>d__30$$MoveNext  @ VA 0xEB7484 (file offset 0xEB3484)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__EnsureAuthorized_d__30__MoveNext (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__EnsureAuthorized_d__30_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<EnsureAuthorized>d__30__MoveNext
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__EnsureAuthorized_d__30_o *__this,
               MethodInfo *method)

{
  bool bVar1;
  System_Threading_Tasks_Task_UserAuthorizationStatus__o *__this_00;
  long lVar2;
  RuStore_CoreClient_RuStoreCoreClient_o *pRVar3;
  EuphoriaGames_DeathPark_RuStore_RuStoreException_o *pEVar4;
  System_String_o *pSVar5;
  undefined8 uVar6;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar7;
  undefined1 auStack_30 [16];
  
  if ((bRam000000000205a749 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<UserAuthorizationStatus>,_RuStorePayManager_<EnsureAuthorized>d__30>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_TaskAwaiter<UserAuthorizationStatus>_GetResult__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_TaskAwaiter<UserAuthorizationStatus>_get_IsCompleted__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<UserAuthorizationStatus>_GetAwaiter__);
    bRam000000000205a749 = 1;
  }
  auStack_30._0_8_ = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  if ((__this->fields).__1__state == 0) {
    auStack_30._0_8_ = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    __this_00 = EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__GetUserAuthorizationStatus
                          ((MethodInfo *)0x0);
    if (__this_00 == (System_Threading_Tasks_Task_UserAuthorizationStatus__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    auStack_30._0_8_ =
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   ((System_Threading_Tasks_Task_TResult__o *)__this_00,
                    _Method_System_Threading_Tasks_Task<UserAuthorizationStatus>_GetAwaiter__);
    bVar1 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_30,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<UserAuthorizationStatus>_get_IsCompleted__
                      );
    lVar2 = _DAT_01edbbc8;
    if (!bVar1) {
      (__this->fields).__1__state = 0;
      (__this->fields).__u__1.fields.m_task =
           (System_Threading_Tasks_Task_TResult__o *)auStack_30._0_8_;
      if (*(int *)(lVar2 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_30,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<UserAuthorizationStatus>,_RuStorePayManager_<EnsureAuthorized>d__30>__
                );
      return;
    }
  }
  UVar7 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                    ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_30,
                     (MethodInfo_10646A8 *)(auStack_30 + 0xc));
  lVar2 = _DAT_01edbbc8;
  if (auStack_30._12_4_ == 0) {
    (__this->fields).__1__state = -2;
    if (*(int *)(lVar2 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
              (&(__this->fields).__t__builder,(MethodInfo *)0x0);
    return;
  }
  lVar2 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,UVar7.monitor);
  if (*(int *)(lVar2 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsRuStoreInstalled((MethodInfo *)0x0);
  if (!bVar1) {
    lVar2 = il2cpp_codegen_initialize_runtime_metadata_b
                      (&RuStore_CoreClient_RuStoreCoreClient_TypeInfo);
    if (*(int *)(lVar2 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pRVar3 = RuStore_CoreClient_RuStoreCoreClient__get_Instance((MethodInfo *)0x0);
    if (pRVar3 != (RuStore_CoreClient_RuStoreCoreClient_o *)0x0) {
      RuStore_CoreClient_RuStoreCoreClient__openRuStoreDownloadInstruction(pRVar3,(MethodInfo *)0x0)
      ;
      il2cpp_codegen_initialize_runtime_metadata_b
                (&EuphoriaGames_DeathPark_RuStore_RuStoreException_TypeInfo);
      pEVar4 = (EuphoriaGames_DeathPark_RuStore_RuStoreException_o *)il2cpp_codegen_object_new();
      pSVar5 = (System_String_o *)il2cpp_codegen_initialize_runtime_metadata_b(&StringLiteral_4221);
      EuphoriaGames_DeathPark_RuStore_RuStoreException___ctor(pEVar4,pSVar5,2,(MethodInfo *)0x0);
      uVar6 = il2cpp_codegen_initialize_runtime_metadata_b
                        (&
                         Method_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<EnsureAuthorized>d__30_MoveNext__
                        );
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(pEVar4,uVar6);
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  lVar2 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&RuStore_CoreClient_RuStoreCoreClient_TypeInfo);
  if (*(int *)(lVar2 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pRVar3 = RuStore_CoreClient_RuStoreCoreClient__get_Instance((MethodInfo *)0x0);
  if (pRVar3 != (RuStore_CoreClient_RuStoreCoreClient_o *)0x0) {
    RuStore_CoreClient_RuStoreCoreClient__openRuStoreAuthorization(pRVar3,(MethodInfo *)0x0);
    il2cpp_codegen_initialize_runtime_metadata_b
              (&EuphoriaGames_DeathPark_RuStore_RuStoreException_TypeInfo);
    pEVar4 = (EuphoriaGames_DeathPark_RuStore_RuStoreException_o *)il2cpp_codegen_object_new();
    pSVar5 = (System_String_o *)il2cpp_codegen_initialize_runtime_metadata_b(&StringLiteral_4221);
    EuphoriaGames_DeathPark_RuStore_RuStoreException___ctor(pEVar4,pSVar5,3,(MethodInfo *)0x0);
    uVar6 = il2cpp_codegen_initialize_runtime_metadata_b
                      (&
                       Method_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<EnsureAuthorized>d__30_MoveNext__
                      );
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception(pEVar4,uVar6);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<EnsureAuthorized>d__30$$SetStateMachine  @ VA 0xEB77DC (file offset 0xEB37DC)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__EnsureAuthorized_d__30__SetStateMachine (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__EnsureAuthorized_d__30_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<EnsureAuthorized>d__30__SetStateMachine
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__EnsureAuthorized_d__30_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a74a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a74a = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<Initialize>d__9$$MoveNext  @ VA 0xEB7844 (file offset 0xEB3844)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Initialize_d__9__MoveNext (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Initialize_d__9_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<Initialize>d__9__MoveNext
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Initialize_d__9_o *__this,
               MethodInfo *method)

{
  int iVar1;
  int32_t iVar2;
  bool bVar3;
  System_Threading_Tasks_Task_o *pSVar4;
  System_Threading_Tasks_Task_bool__o *__this_00;
  MethodInfo *extraout_x1;
  long lVar5;
  long lVar6;
  System_String_array *pSVar7;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar8;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_40;
  undefined1 uStack_24;
  
  if ((bRam000000000205a74b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_RuStorePayManager_<Initialize>d__9>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_RuStorePayManager_<Initialize>d__9>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
    bRam000000000205a74b = 1;
    method = extraout_x1;
  }
  UStack_40.monitor = (System_Threading_Tasks_Task_TResult__o *)0x0;
  iVar1 = (__this->fields).__1__state;
  UStack_40.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  if (iVar1 == 0) {
    UStack_40.monitor = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
LAB_00eb7948:
    UVar8 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&UStack_40.monitor,
                       (MethodInfo_10646A8 *)&stack0xffffffffffffffdc);
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init
                (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,UVar8.monitor);
    }
    lVar5 = _EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo;
    *(undefined1 *)
     (*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) + 0x25) =
         uStack_24;
LAB_00eb79f8:
    if (*(int *)(lVar5 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      lVar5 = _EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo;
    }
    lVar6 = *(long *)(lVar5 + 0xb8);
    if (*(char *)(lVar6 + 0x25) == '\0') goto LAB_00eb7aa8;
    if (*(int *)(lVar5 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      lVar6 = *(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
      lVar5 = _EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo;
    }
    if (*(char *)(lVar6 + 0x26) == '\0') {
      if (*(int *)(lVar5 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pSVar4 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrieveProducts
                         ((MethodInfo *)0x0);
      if (pSVar4 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      UStack_40.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
           System_Threading_Tasks_Task__GetAwaiter(pSVar4,(MethodInfo *)0x0);
      bVar3 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                        ((System_Runtime_CompilerServices_TaskAwaiter_o)&UStack_40,(MethodInfo *)0x0
                        );
      lVar5 = _DAT_01edbbc8;
      if (!bVar3) {
        (__this->fields).__1__state = 1;
        (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)UStack_40.klass;
        if (*(int *)(lVar5 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                  (&(__this->fields).__t__builder,&UStack_40,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                   _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_RuStorePayManager_<Initialize>d__9>__
                  );
        return;
      }
      goto LAB_00eb7918;
    }
LAB_00eb7a40:
    if (*(int *)(lVar5 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      lVar5 = _EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo;
    }
    if (*(char *)(*(long *)(lVar5 + 0xb8) + 0x27) != '\0') goto LAB_00eb7aa8;
    if (*(int *)(lVar5 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pSVar4 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrievePurchases
                       (false,(MethodInfo *)0x0);
    if (pSVar4 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UStack_40.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
         System_Threading_Tasks_Task__GetAwaiter(pSVar4,(MethodInfo *)0x0);
    bVar3 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_o)&UStack_40,(MethodInfo *)0x0);
    lVar5 = _DAT_01edbbc8;
    if (!bVar3) {
      (__this->fields).__1__state = 2;
      (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)UStack_40.klass;
      if (*(int *)(lVar5 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,&UStack_40,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_RuStorePayManager_<Initialize>d__9>__
                );
      return;
    }
  }
  else {
    if (iVar1 == 1) {
      UStack_40.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
           (__this->fields).__u__2.fields.m_task;
      (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
      (__this->fields).__1__state = -1;
LAB_00eb7918:
      System_Runtime_CompilerServices_TaskAwaiter__GetResult
                ((System_Runtime_CompilerServices_TaskAwaiter_o)&UStack_40,(MethodInfo *)0x0);
      lVar5 = _EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo;
      goto LAB_00eb7a40;
    }
    if (iVar1 != 2) {
      if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init
                  (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,method);
      }
      bVar3 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsPlatformSupported
                        ((MethodInfo *)0x0);
      if (!bVar3) goto LAB_00eb7aa8;
      pSVar7 = (__this->fields).productIds;
      if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar5 = *(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
      iVar2 = (__this->fields).payMode;
      *(System_String_array **)(lVar5 + 0x18) = pSVar7;
      *(int32_t *)(lVar5 + 0x20) = iVar2;
      EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RegisterLoggingFormatters
                ((MethodInfo *)0x0);
      lVar5 = _EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo;
      lVar6 = *(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
      *(undefined1 *)(lVar6 + 0x24) = 1;
      if (*(char *)(lVar6 + 0x25) == '\0') {
        if (*(int *)(lVar5 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        __this_00 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__CheckPurchasesAvailabilityQuiet
                              ((MethodInfo *)0x0);
        if (__this_00 == (System_Threading_Tasks_Task_bool__o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        UStack_40.monitor =
             (void *)System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                               ((System_Threading_Tasks_Task_TResult__o *)__this_00,
                                _Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
        bVar3 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                          ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)
                           &UStack_40.monitor,
                           _Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__
                          );
        lVar5 = _DAT_01edbbc8;
        if (!bVar3) {
          (__this->fields).__1__state = 0;
          (__this->fields).__u__1.fields.m_task =
               (System_Threading_Tasks_Task_TResult__o *)UStack_40.monitor;
          if (*(int *)(lVar5 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                    (&(__this->fields).__t__builder,
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&UStack_40.monitor,
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                     _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_RuStorePayManager_<Initialize>d__9>__
                    );
          return;
        }
        goto LAB_00eb7948;
      }
      goto LAB_00eb79f8;
    }
    UStack_40.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
         (__this->fields).__u__2.fields.m_task;
    (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
  }
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&UStack_40,(MethodInfo *)0x0);
LAB_00eb7aa8:
  lVar5 = _DAT_01edbbc8;
  (__this->fields).__1__state = -2;
  if (*(int *)(lVar5 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<Initialize>d__9$$SetStateMachine  @ VA 0xEB7D1C (file offset 0xEB3D1C)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Initialize_d__9__SetStateMachine (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Initialize_d__9_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<Initialize>d__9__SetStateMachine
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Initialize_d__9_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a74c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a74c = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<IsAuthorized>d__31$$MoveNext  @ VA 0xEB7D84 (file offset 0xEB3D84)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsAuthorized_d__31__MoveNext (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsAuthorized_d__31_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<IsAuthorized>d__31__MoveNext
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsAuthorized_d__31_o *__this,
               MethodInfo *method)

{
  bool bVar1;
  System_Threading_Tasks_Task_UserAuthorizationStatus__o *__this_00;
  System_Object_array *args;
  long lVar2;
  Il2CppObject *pIVar3;
  undefined8 uVar4;
  MethodInfo_F905DC *in_x3;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar5;
  System_Runtime_CompilerServices_TaskAwaiter_TResult__Fields SStack_48;
  undefined1 auStack_38 [8];
  
  if ((bRam000000000205a74d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<UserAuthorizationStatus>,_RuStorePayManager_<IsAuthorized>d__31>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_TaskAwaiter<UserAuthorizationStatus>_GetResult__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_TaskAwaiter<UserAuthorizationStatus>_get_IsCompleted__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<UserAuthorizationStatus>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_PayClient_UserAuthorizationStatus_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5713);
    bRam000000000205a74d = 1;
  }
  SStack_48.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
  if ((__this->fields).__1__state == 0) {
    SStack_48.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    __this_00 = EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__GetUserAuthorizationStatus
                          ((MethodInfo *)0x0);
    if (__this_00 == (System_Threading_Tasks_Task_UserAuthorizationStatus__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_48.m_task =
         (System_Threading_Tasks_Task_TResult__o *)
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   ((System_Threading_Tasks_Task_TResult__o *)__this_00,
                    _Method_System_Threading_Tasks_Task<UserAuthorizationStatus>_GetAwaiter__);
    bVar1 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&SStack_48,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<UserAuthorizationStatus>_get_IsCompleted__
                      );
    if (!bVar1) {
      (__this->fields).__1__state = 0;
      lVar2 = _DAT_01ed60c8;
      (__this->fields).__u__1.fields.m_task = SStack_48.m_task;
      if (*(int *)(lVar2 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                 &(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_48,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<UserAuthorizationStatus>,_RuStorePayManager_<IsAuthorized>d__31>__
                );
      return;
    }
  }
  UVar5 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                    ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&SStack_48,
                     (MethodInfo_10646A8 *)auStack_38);
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,UVar5.monitor);
  }
  __this_01 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
              **(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
  args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
  if (args == (System_Object_array *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if ((_StringLiteral_5713 != (Il2CppObject *)0x0) &&
     (lVar2 = il2cpp_codegen_isinst(_StringLiteral_5713,(((args->obj).klass)->_1).element_class),
     lVar2 == 0)) {
    uVar4 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception(uVar4,0);
  }
  if ((int)args->max_length == 0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_index_out_of_range_exception();
  }
  args->m_Items[0] = _StringLiteral_5713;
  pIVar3 = (Il2CppObject *)
           func_0x00d216f0(_RuStore_PayClient_UserAuthorizationStatus_TypeInfo,auStack_38);
  if ((pIVar3 != (Il2CppObject *)0x0) &&
     (lVar2 = il2cpp_codegen_isinst(pIVar3,(((args->obj).klass)->_1).element_class), lVar2 == 0)) {
    uVar4 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception(uVar4,0);
  }
  if ((args->max_length & 0xfffffffe) == 0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_index_out_of_range_exception();
  }
  args->m_Items[1] = pIVar3;
  if (__this_01 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
    EuphoriaGames_DeathPark_Utils_Logger__Log(__this_01,args,(MethodInfo *)0x0);
    auStack_38[4] = auStack_38._0_4_ == 0;
    (__this->fields).__1__state = -2;
    if (*(int *)(_DAT_01ed60c8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UVar5.monitor = _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__
    ;
    UVar5.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_38 + 4);
    System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetResult
              ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
               &(__this->fields).__t__builder,UVar5,in_x3);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<IsAuthorized>d__31$$SetStateMachine  @ VA 0xEB82E0 (file offset 0xEB42E0)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsAuthorized_d__31__SetStateMachine (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsAuthorized_d__31_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<IsAuthorized>d__31__SetStateMachine
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsAuthorized_d__31_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a74e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetStateMachine__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    bRam000000000205a74e = 1;
  }
  if (*(int *)(_DAT_01ed60c8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetStateMachine
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,stateMachine,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetStateMachine__)
  ;
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<PurchaseProduct>d__17$$MoveNext  @ VA 0xEB835C (file offset 0xEB435C)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__PurchaseProduct_d__17__MoveNext (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__PurchaseProduct_d__17_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<PurchaseProduct>d__17__MoveNext
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__PurchaseProduct_d__17_o *__this,
               MethodInfo *method)

{
  undefined4 uVar1;
  bool bVar2;
  System_Object_array *pSVar3;
  long lVar4;
  System_Threading_Tasks_Task_o *pSVar5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar6;
  System_Threading_Tasks_Task_IPurchase__o *pSVar7;
  EuphoriaGames_DeathPark_RuStore_RuStoreException_o *pEVar8;
  System_Threading_Tasks_Task_ProductPurchaseResult__o *pSVar9;
  RuStore_PayClient_PurchaseId_o *pRVar10;
  System_Threading_Tasks_Task_bool__o *__this_00;
  System_String_o *pSVar11;
  System_OperationCanceledException_o *__this_01;
  undefined8 uVar12;
  MethodInfo *extraout_x1;
  MethodInfo_F905DC *in_x3;
  uint uVar13;
  ulong uVar14;
  RuStore_PayClient_ProductPurchaseResult_o *pRVar15;
  long *plVar16;
  EuphoriaGames_DeathPark_Utils_Logger_o *pEVar17;
  int iVar18;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar19;
  undefined1 auStack_70 [16];
  undefined1 auStack_60 [16];
  undefined1 auStack_50 [16];
  
  if ((bRam000000000205a74f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_RuStorePayManager_<PurchaseProduct>d__17>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_AwaitUnsafeOnCompleted<TaskAwaiter<ProductPurchaseResult>,_RuStorePayManager_<PurchaseProduct>d__17>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_AwaitUnsafeOnCompleted<TaskAwaiter<IPurchase>,_RuStorePayManager_<PurchaseProduct>d__17>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_AwaitUnsafeOnCompleted<TaskAwaiter,_RuStorePayManager_<PurchaseProduct>d__17>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_SetResult__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60e8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_RuStore_PayClient_BaseValue<string>_get_value__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_TaskAwaiter<ProductPurchaseResult>_GetResult__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<IPurchase>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_TaskAwaiter<ProductPurchaseResult>_get_IsCompleted__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<IPurchase>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<ProductPurchaseResult>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<IPurchase>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7568);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4666);
    bRam000000000205a74f = 1;
    method = extraout_x1;
  }
  auStack_60._0_8_ = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  auStack_60._8_8_ = (System_Threading_Tasks_Task_TResult__o *)0x0;
  iVar18 = (__this->fields).__1__state;
  auStack_70._0_8_ = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  auStack_70._8_8_ = (System_Threading_Tasks_Task_TResult__o *)0x0;
  if (iVar18 < 4) {
    if (iVar18 < 2) {
      if (iVar18 == 0) {
        auStack_60._8_8_ = (__this->fields).__u__1.fields.m_task;
        iVar18 = -1;
        (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
        (__this->fields).__1__state = -1;
LAB_00eb8564:
        System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                  ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)((long)auStack_60 + 8),
                   (MethodInfo_10646A8 *)(auStack_50 + 8));
LAB_00eb8718:
        if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        if (*(int *)(*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) +
                    0x20) == 0) {
          if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          pSVar5 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__EnsureAuthorized
                             ((MethodInfo *)0x0);
          if (pSVar5 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          auStack_60._0_8_ = System_Threading_Tasks_Task__GetAwaiter(pSVar5,(MethodInfo *)0x0);
          bVar2 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                            ((System_Runtime_CompilerServices_TaskAwaiter_o)auStack_60,
                             (MethodInfo *)0x0);
          if (!bVar2) {
            (__this->fields).__1__state = 1;
            lVar4 = _DAT_01ed60e8;
            (__this->fields).__u__2.fields.m_task =
                 (System_Threading_Tasks_Task_o *)auStack_60._0_8_;
            if (*(int *)(lVar4 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                      ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                       &(__this->fields).__t__builder,
                       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_60,
                       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                       _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_AwaitUnsafeOnCompleted<TaskAwaiter,_RuStorePayManager_<PurchaseProduct>d__17>__
                      );
            return;
          }
          goto LAB_00eb8770;
        }
      }
      else {
        if (iVar18 != 1) {
LAB_00eb8610:
          if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init
                      (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,method);
          }
          pEVar17 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
                    **(undefined8 **)
                      (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
          pSVar3 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,3);
          if (pSVar3 == (System_Object_array *)0x0) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          if ((_StringLiteral_7568 != (Il2CppObject *)0x0) &&
             (lVar4 = il2cpp_codegen_isinst
                                (_StringLiteral_7568,(((pSVar3->obj).klass)->_1).element_class),
             lVar4 == 0)) {
            uVar12 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_exception(uVar12,0);
          }
          uVar14 = (ulong)(uint)pSVar3->max_length;
          if (uVar14 == 0) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_index_out_of_range_exception();
          }
          pSVar3->m_Items[0] = _StringLiteral_7568;
          pSVar11 = (__this->fields).productId;
          if (pSVar11 != (System_String_o *)0x0) {
            lVar4 = il2cpp_codegen_isinst(pSVar11,(((pSVar3->obj).klass)->_1).element_class);
            if (lVar4 == 0) {
              uVar12 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_exception(uVar12,0);
            }
            uVar14 = pSVar3->max_length;
          }
          uVar13 = (uint)uVar14;
          if ((uVar14 & 0xfffffffe) == 0) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_index_out_of_range_exception();
          }
          pSVar3->m_Items[1] = (Il2CppObject *)pSVar11;
          pSVar11 = (__this->fields).orderId;
          if (pSVar11 != (System_String_o *)0x0) {
            lVar4 = il2cpp_codegen_isinst(pSVar11,(((pSVar3->obj).klass)->_1).element_class);
            if (lVar4 == 0) {
              uVar12 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_exception(uVar12,0);
            }
            uVar13 = (uint)pSVar3->max_length;
          }
          if (uVar13 < 3) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_index_out_of_range_exception();
          }
          pSVar3->m_Items[2] = (Il2CppObject *)pSVar11;
          if (pEVar17 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          EuphoriaGames_DeathPark_Utils_Logger__Log(pEVar17,pSVar3,(MethodInfo *)0x0);
          lVar4 = *(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
          if (*(char *)(lVar4 + 0x24) == '\0') {
            il2cpp_codegen_initialize_runtime_metadata_b
                      (&EuphoriaGames_DeathPark_RuStore_RuStoreException_TypeInfo);
            pEVar8 = (EuphoriaGames_DeathPark_RuStore_RuStoreException_o *)
                     il2cpp_codegen_object_new();
            pSVar11 = (System_String_o *)
                      il2cpp_codegen_initialize_runtime_metadata_b(&StringLiteral_7568);
            EuphoriaGames_DeathPark_RuStore_RuStoreException___ctor
                      (pEVar8,pSVar11,1,(MethodInfo *)0x0);
            uVar12 = il2cpp_codegen_initialize_runtime_metadata_b
                               (&
                                Method_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<PurchaseProduct>d__17_MoveNext__
                               );
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_exception(pEVar8,uVar12);
          }
          if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
            lVar4 = *(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
          }
          if (*(char *)(lVar4 + 0x25) == '\0') {
            __this_00 = EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__CheckPurchasesAvailability
                                  ((MethodInfo *)0x0);
            if (__this_00 == (System_Threading_Tasks_Task_bool__o *)0x0) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_null_reference_exception();
            }
            auStack_60._8_8_ =
                 System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                           ((System_Threading_Tasks_Task_TResult__o *)__this_00,
                            _Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
            bVar2 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                              ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)
                               ((long)auStack_60 + 8),
                               _Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__
                              );
            if (!bVar2) {
              (__this->fields).__1__state = 0;
              lVar4 = _DAT_01ed60e8;
              (__this->fields).__u__1.fields.m_task =
                   (System_Threading_Tasks_Task_TResult__o *)auStack_60._8_8_;
              if (*(int *)(lVar4 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                        ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                         &(__this->fields).__t__builder,
                         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)(auStack_60 + 8),
                         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                         _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_RuStorePayManager_<PurchaseProduct>d__17>__
                        );
              return;
            }
            goto LAB_00eb8564;
          }
          goto LAB_00eb8718;
        }
        auStack_60._0_8_ = (__this->fields).__u__2.fields.m_task;
        iVar18 = -1;
        (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
        (__this->fields).__1__state = -1;
LAB_00eb8770:
        System_Runtime_CompilerServices_TaskAwaiter__GetResult
                  ((System_Runtime_CompilerServices_TaskAwaiter_o)auStack_60,(MethodInfo *)0x0);
      }
      if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (*(char *)(*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) +
                   0x26) == '\0') {
        if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        pSVar5 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrieveProducts
                           ((MethodInfo *)0x0);
        if (pSVar5 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        auStack_60._0_8_ = System_Threading_Tasks_Task__GetAwaiter(pSVar5,(MethodInfo *)0x0);
        bVar2 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                          ((System_Runtime_CompilerServices_TaskAwaiter_o)auStack_60,
                           (MethodInfo *)0x0);
        if (!bVar2) {
          (__this->fields).__1__state = 2;
          lVar4 = _DAT_01ed60e8;
          (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)auStack_60._0_8_;
          if (*(int *)(lVar4 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                    ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                     &(__this->fields).__t__builder,
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_60,
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                     _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_AwaitUnsafeOnCompleted<TaskAwaiter,_RuStorePayManager_<PurchaseProduct>d__17>__
                    );
          return;
        }
LAB_00eb87e0:
        System_Runtime_CompilerServices_TaskAwaiter__GetResult
                  ((System_Runtime_CompilerServices_TaskAwaiter_o)auStack_60,(MethodInfo *)0x0);
      }
      if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (*(char *)(*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) +
                   0x27) == '\0') {
        if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        pSVar5 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrievePurchases
                           (true,(MethodInfo *)0x0);
        if (pSVar5 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        auStack_60._0_8_ = System_Threading_Tasks_Task__GetAwaiter(pSVar5,(MethodInfo *)0x0);
        bVar2 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                          ((System_Runtime_CompilerServices_TaskAwaiter_o)auStack_60,
                           (MethodInfo *)0x0);
        if (!bVar2) {
          (__this->fields).__1__state = 3;
          lVar4 = _DAT_01ed60e8;
          (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)auStack_60._0_8_;
          if (*(int *)(lVar4 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                    ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                     &(__this->fields).__t__builder,
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_60,
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                     _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_AwaitUnsafeOnCompleted<TaskAwaiter,_RuStorePayManager_<PurchaseProduct>d__17>__
                    );
          return;
        }
        goto LAB_00eb8854;
      }
    }
    else {
      if (iVar18 == 2) {
        auStack_60._0_8_ = (__this->fields).__u__2.fields.m_task;
        iVar18 = -1;
        (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
        (__this->fields).__1__state = -1;
        goto LAB_00eb87e0;
      }
      if (iVar18 != 3) goto LAB_00eb8610;
      auStack_60._0_8_ = (__this->fields).__u__2.fields.m_task;
      iVar18 = -1;
      (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
      (__this->fields).__1__state = -1;
LAB_00eb8854:
      System_Runtime_CompilerServices_TaskAwaiter__GetResult
                ((System_Runtime_CompilerServices_TaskAwaiter_o)auStack_60,(MethodInfo *)0x0);
    }
    pSVar11 = (__this->fields).productId;
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pUVar6 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
             EuphoriaGames_DeathPark_RuStore_RuStorePayManager__FindPurchase
                       (pSVar11,(MethodInfo *)0x0);
    if (pUVar6 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
      if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pEVar17 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
                **(undefined8 **)
                  (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
      pSVar3 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,1);
      if (pSVar3 == (System_Object_array *)0x0) {
LAB_00eb8e74:
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      if ((_StringLiteral_4666 != (Il2CppObject *)0x0) &&
         (lVar4 = il2cpp_codegen_isinst
                            (_StringLiteral_4666,(((pSVar3->obj).klass)->_1).element_class),
         lVar4 == 0)) {
        uVar12 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(uVar12,0);
      }
      if ((int)pSVar3->max_length == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pSVar3->m_Items[0] = _StringLiteral_4666;
      if (pEVar17 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) goto LAB_00eb8e74;
      EuphoriaGames_DeathPark_Utils_Logger__Warn(pEVar17,pSVar3,(MethodInfo *)0x0);
      goto LAB_00eb9264;
    }
    (__this->fields).__7__wrap2 = 0;
LAB_00eb891c:
    if (iVar18 == 4) {
      auStack_70._8_8_ = (__this->fields).__u__3.fields.m_task;
      (__this->fields).__u__3.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
      (__this->fields).__1__state = -1;
LAB_00eb8970:
      UVar19 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                         ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)
                          ((long)auStack_70 + 8),(MethodInfo_10646A8 *)auStack_50);
    }
    else {
      if (iVar18 == 5) {
        auStack_70._8_8_ = (__this->fields).__u__3.fields.m_task;
        (__this->fields).__u__3.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
        (__this->fields).__1__state = -1;
      }
      else {
        if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        pSVar11 = (__this->fields).productId;
        if (*(int *)(*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) +
                    0x20) == 1) {
          pSVar9 = EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__PurchaseProduct
                             (pSVar11,(__this->fields).orderId,(MethodInfo *)0x0);
          if (pSVar9 == (System_Threading_Tasks_Task_ProductPurchaseResult__o *)0x0) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          auStack_70._8_8_ =
               System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                         ((System_Threading_Tasks_Task_TResult__o *)pSVar9,
                          _Method_System_Threading_Tasks_Task<ProductPurchaseResult>_GetAwaiter__);
          bVar2 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                            ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)
                             ((long)auStack_70 + 8),
                             _Method_System_Runtime_CompilerServices_TaskAwaiter<ProductPurchaseResult>_get_IsCompleted__
                            );
          if (!bVar2) {
            (__this->fields).__1__state = 4;
            lVar4 = _DAT_01ed60e8;
            (__this->fields).__u__3.fields.m_task =
                 (System_Threading_Tasks_Task_TResult__o *)auStack_70._8_8_;
            if (*(int *)(lVar4 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                      ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                       &(__this->fields).__t__builder,
                       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)(auStack_70 + 8),
                       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                       _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_AwaitUnsafeOnCompleted<TaskAwaiter<ProductPurchaseResult>,_RuStorePayManager_<PurchaseProduct>d__17>__
                      );
            return;
          }
          goto LAB_00eb8970;
        }
        pSVar9 = EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__PurchaseProduct
                           (pSVar11,(MethodInfo *)0x0);
        if (pSVar9 == (System_Threading_Tasks_Task_ProductPurchaseResult__o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        auStack_70._8_8_ =
             System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                       ((System_Threading_Tasks_Task_TResult__o *)pSVar9,
                        _Method_System_Threading_Tasks_Task<ProductPurchaseResult>_GetAwaiter__);
        bVar2 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                          ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)
                           ((long)auStack_70 + 8),
                           _Method_System_Runtime_CompilerServices_TaskAwaiter<ProductPurchaseResult>_get_IsCompleted__
                          );
        if (!bVar2) {
          (__this->fields).__1__state = 5;
          lVar4 = _DAT_01ed60e8;
          (__this->fields).__u__3.fields.m_task =
               (System_Threading_Tasks_Task_TResult__o *)auStack_70._8_8_;
          if (*(int *)(lVar4 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                    ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                     &(__this->fields).__t__builder,
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)(auStack_70 + 8),
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                     _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_AwaitUnsafeOnCompleted<TaskAwaiter<ProductPurchaseResult>,_RuStorePayManager_<PurchaseProduct>d__17>__
                    );
          return;
        }
      }
      UVar19 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                         ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)
                          ((long)auStack_70 + 8),(MethodInfo_10646A8 *)auStack_50);
    }
    iVar18 = (__this->fields).__7__wrap2;
    (__this->fields)._result_5__2 = (RuStore_PayClient_ProductPurchaseResult_o *)auStack_50._0_8_;
    if (iVar18 == 2) {
      if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init
                  (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,UVar19.monitor);
      }
      pSVar5 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrievePurchases
                         (true,(MethodInfo *)0x0);
      if (pSVar5 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      auStack_60._0_8_ = System_Threading_Tasks_Task__GetAwaiter(pSVar5,(MethodInfo *)0x0);
      bVar2 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                        ((System_Runtime_CompilerServices_TaskAwaiter_o)auStack_60,(MethodInfo *)0x0
                        );
      if (!bVar2) {
        (__this->fields).__1__state = 8;
        lVar4 = _DAT_01ed60e8;
        (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)auStack_60._0_8_;
        if (*(int *)(lVar4 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                  ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                   &(__this->fields).__t__builder,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_60,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                   _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_AwaitUnsafeOnCompleted<TaskAwaiter,_RuStorePayManager_<PurchaseProduct>d__17>__
                  );
        return;
      }
LAB_00eb922c:
      System_Runtime_CompilerServices_TaskAwaiter__GetResult
                ((System_Runtime_CompilerServices_TaskAwaiter_o)auStack_60,(MethodInfo *)0x0);
      pSVar11 = (__this->fields).productId;
      if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pUVar6 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
               EuphoriaGames_DeathPark_RuStore_RuStorePayManager__FindPurchase
                         (pSVar11,(MethodInfo *)0x0);
      goto LAB_00eb9264;
    }
    if (iVar18 != 1) {
      pRVar15 = (__this->fields)._result_5__2;
      (__this->fields)._e_5__4 = (EuphoriaGames_DeathPark_RuStore_RuStoreException_o *)0x0;
      if (pRVar15 == (RuStore_PayClient_ProductPurchaseResult_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception(UVar19.klass);
      }
      pRVar10 = (pRVar15->fields)._purchaseId_k__BackingField;
      if (pRVar10 == (RuStore_PayClient_PurchaseId_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      plVar16 = *(long **)(*(long *)(_Method_RuStore_PayClient_BaseValue<string>_get_value__ + 0x20)
                          + 0xc0);
      uVar1 = *(undefined4 *)(plVar16[1] + 0xfc);
      uVar12 = il2cpp_codegen_get_instance_field_address(pRVar10,*(undefined8 *)(*plVar16 + 0x80));
      func_0x01d1c5e0(auStack_50 + 8,uVar12,uVar1);
      pSVar7 = EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__GetPurchase
                         ((System_String_o *)auStack_50._8_8_,(MethodInfo *)0x0);
      if (pSVar7 == (System_Threading_Tasks_Task_IPurchase__o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      auStack_70._0_8_ =
           System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                     ((System_Threading_Tasks_Task_TResult__o *)pSVar7,
                      _Method_System_Threading_Tasks_Task<IPurchase>_GetAwaiter__);
      bVar2 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                        ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_70,
                         _Method_System_Runtime_CompilerServices_TaskAwaiter<IPurchase>_get_IsCompleted__
                        );
      if (!bVar2) {
        (__this->fields).__1__state = 9;
        lVar4 = _DAT_01ed60e8;
        (__this->fields).__u__4.fields.m_task =
             (System_Threading_Tasks_Task_TResult__o *)auStack_70._0_8_;
        if (*(int *)(lVar4 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                  ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                   &(__this->fields).__t__builder,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_70,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                   _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_AwaitUnsafeOnCompleted<TaskAwaiter<IPurchase>,_RuStorePayManager_<PurchaseProduct>d__17>__
                  );
        return;
      }
LAB_00eb8b80:
      UVar19 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                         ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_70,
                          (MethodInfo_10646A8 *)(auStack_50 + 8));
      if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init
                  (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,UVar19.monitor);
      }
      EuphoriaGames_DeathPark_RuStore_RuStorePayManager__HandlePurchase
                ((RuStore_PayClient_IPurchase_o *)auStack_50._8_8_,(MethodInfo *)0x0);
      pUVar6 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_50._8_8_;
      goto LAB_00eb9264;
    }
    pEVar8 = (__this->fields)._e_5__4;
    if (pEVar8 == (EuphoriaGames_DeathPark_RuStore_RuStoreException_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar11 = EuphoriaGames_DeathPark_RuStore_RuStoreException__GetCancelledPurchaseId
                        (pEVar8,(MethodInfo *)0x0);
    if (pSVar11 == (System_String_o *)0x0) {
      if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pSVar5 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrievePurchases
                         (true,(MethodInfo *)0x0);
      if (pSVar5 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      auStack_60._0_8_ = System_Threading_Tasks_Task__GetAwaiter(pSVar5,(MethodInfo *)0x0);
      bVar2 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                        ((System_Runtime_CompilerServices_TaskAwaiter_o)auStack_60,(MethodInfo *)0x0
                        );
      if (!bVar2) {
        (__this->fields).__1__state = 7;
        lVar4 = _DAT_01ed60e8;
        (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)auStack_60._0_8_;
        if (*(int *)(lVar4 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                  ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                   &(__this->fields).__t__builder,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_60,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                   _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_AwaitUnsafeOnCompleted<TaskAwaiter,_RuStorePayManager_<PurchaseProduct>d__17>__
                  );
        return;
      }
      goto LAB_00eb85b8;
    }
    pSVar7 = EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__GetPurchase
                       (pSVar11,(MethodInfo *)0x0);
    if (pSVar7 == (System_Threading_Tasks_Task_IPurchase__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    auStack_70._0_8_ =
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   ((System_Threading_Tasks_Task_TResult__o *)pSVar7,
                    _Method_System_Threading_Tasks_Task<IPurchase>_GetAwaiter__);
    bVar2 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_70,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<IPurchase>_get_IsCompleted__
                      );
    if (!bVar2) {
      (__this->fields).__1__state = 6;
      lVar4 = _DAT_01ed60e8;
      (__this->fields).__u__4.fields.m_task =
           (System_Threading_Tasks_Task_TResult__o *)auStack_70._0_8_;
      if (*(int *)(lVar4 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                 &(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_70,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_AwaitUnsafeOnCompleted<TaskAwaiter<IPurchase>,_RuStorePayManager_<PurchaseProduct>d__17>__
                );
      return;
    }
  }
  else {
    if (6 < iVar18) {
      if (iVar18 == 7) {
        auStack_60._0_8_ = (__this->fields).__u__2.fields.m_task;
        (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
        (__this->fields).__1__state = -1;
LAB_00eb85b8:
        System_Runtime_CompilerServices_TaskAwaiter__GetResult
                  ((System_Runtime_CompilerServices_TaskAwaiter_o)auStack_60,(MethodInfo *)0x0);
        pSVar11 = (__this->fields).productId;
        if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        pUVar6 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                 EuphoriaGames_DeathPark_RuStore_RuStorePayManager__FindPurchase
                           (pSVar11,(MethodInfo *)0x0);
        if (pUVar6 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)
        goto LAB_00eb8a44;
        goto LAB_00eb9264;
      }
      if (iVar18 != 8) {
        if (iVar18 != 9) goto LAB_00eb8610;
        auStack_70._0_8_ = (__this->fields).__u__4.fields.m_task;
        (__this->fields).__u__4.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
        (__this->fields).__1__state = -1;
        goto LAB_00eb8b80;
      }
      auStack_60._0_8_ = (__this->fields).__u__2.fields.m_task;
      (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
      (__this->fields).__1__state = -1;
      goto LAB_00eb922c;
    }
    if (iVar18 - 4U < 2) goto LAB_00eb891c;
    if (iVar18 != 6) goto LAB_00eb8610;
    auStack_70._0_8_ = (__this->fields).__u__4.fields.m_task;
    (__this->fields).__u__4.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  UVar19 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                     ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_70,
                      (MethodInfo_10646A8 *)(auStack_50 + 8));
  if ((Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_50._8_8_ !=
      (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init
                (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,UVar19.monitor);
    }
    EuphoriaGames_DeathPark_RuStore_RuStorePayManager__HandlePurchase
              ((RuStore_PayClient_IPurchase_o *)auStack_50._8_8_,(MethodInfo *)0x0);
    bVar2 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsPurchaseSuccessful
                      ((RuStore_PayClient_IPurchase_o *)auStack_50._8_8_,(MethodInfo *)0x0);
    pUVar6 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_50._8_8_;
    if (bVar2) {
LAB_00eb9264:
      (__this->fields)._result_5__2 = (RuStore_PayClient_ProductPurchaseResult_o *)0x0;
      (__this->fields).__1__state = -2;
      if (*(int *)(_DAT_01ed60e8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      UVar19.monitor =
           _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_SetResult__;
      UVar19.klass = pUVar6;
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetResult
                ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                 &(__this->fields).__t__builder,UVar19,in_x3);
      return;
    }
  }
LAB_00eb8a44:
  pEVar8 = (__this->fields)._e_5__4;
  if (pEVar8 == (EuphoriaGames_DeathPark_RuStore_RuStoreException_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  pSVar11 = (System_String_o *)
            (*(pEVar8->klass->vtable)._5_get_Message.methodPtr)
                      (pEVar8,(pEVar8->klass->vtable)._5_get_Message.method);
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfea8);
  __this_01 = (System_OperationCanceledException_o *)il2cpp_codegen_object_new();
  System_OperationCanceledException___ctor(__this_01,pSVar11,(MethodInfo *)0x0);
  uVar12 = il2cpp_codegen_initialize_runtime_metadata_b
                     (&
                      Method_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<PurchaseProduct>d__17_MoveNext__
                     );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_01,uVar12);
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<PurchaseProduct>d__17$$SetStateMachine  @ VA 0xEB9498 (file offset 0xEB5498)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__PurchaseProduct_d__17__SetStateMachine (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__PurchaseProduct_d__17_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<PurchaseProduct>d__17__SetStateMachine
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__PurchaseProduct_d__17_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a750 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_SetStateMachine__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60e8);
    bRam000000000205a750 = 1;
  }
  if (*(int *)(_DAT_01ed60e8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetStateMachine
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,stateMachine,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<IPurchase>_SetStateMachine__
            );
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<RetrieveProducts>d__25$$MoveNext  @ VA 0xEB9514 (file offset 0xEB5514)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrieveProducts_d__25__MoveNext (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrieveProducts_d__25_o __this, const MethodInfo* method);

/* WARNING: Removing unreachable block (ram,0x00eb9b14) */
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<RetrieveProducts>d__25__MoveNext
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrieveProducts_d__25_o *__this,
               MethodInfo *method)

{
  int32_t length;
  undefined4 uVar1;
  ushort uVar2;
  undefined8 uVar3;
  bool bVar4;
  System_Object_array *pSVar5;
  long lVar6;
  System_Threading_Tasks_Task_List_Product___o *__this_00;
  ulong uVar7;
  System_Collections_Generic_List_T__o *__this_01;
  Il2CppObject *pIVar8;
  long lVar9;
  undefined8 uVar10;
  MethodInfo *extraout_x1;
  uint uVar11;
  EuphoriaGames_DeathPark_Utils_Logger_o *pEVar12;
  long lVar13;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar14;
  undefined1 auStack_a8 [48];
  Il2CppType **ppIStack_78;
  Il2CppRGCTXData *pIStack_70;
  _union_89053 _Stack_68;
  int iStack_5c;
  int32_t aiStack_58 [2];
  
  if ((bRam000000000205a751 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<List<Product>>,_RuStorePayManager_<RetrieveProducts>d__25>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Product>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Product>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Product>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Product>_AddRange__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Product>_Clear__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Product>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Product>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<List<Product>>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<List<Product>>_get_IsCompleted__)
    ;
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<List<Product>>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14155);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7843);
    bRam000000000205a751 = 1;
    method = extraout_x1;
  }
  _Stack_68.genericMethod = (void *)0x0;
  ppIStack_78 = (Il2CppType **)0x0;
  auStack_a8._40_8_ = (Il2CppType *)0x0;
  iStack_5c = (__this->fields).__1__state;
  pIStack_70 = (Il2CppRGCTXData *)0x0;
  auStack_a8._32_4_ = 0;
  if (iStack_5c == 0) {
    _Stack_68 = (_union_89053)(__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    iStack_5c = -1;
    (__this->fields).__1__state = -1;
LAB_00eb9750:
    UVar14 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                       ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&_Stack_68,
                        (MethodInfo_10646A8 *)auStack_a8);
    uVar10 = auStack_a8._0_8_;
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init
                (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,UVar14.monitor);
    }
    lVar6 = _Method_System_Collections_Generic_List<Product>_Clear__;
    lVar13 = *(long *)(*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8)
                      + 8);
    if (lVar13 == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    *(int *)(lVar13 + 0x1c) = *(int *)(lVar13 + 0x1c) + 1;
    uVar7 = func_0x00d22300(*(undefined8 *)(*(long *)(*(long *)(lVar6 + 0x20) + 0xc0) + 200));
    if ((uVar7 & 1) == 0) {
      *(undefined4 *)(lVar13 + 0x18) = 0;
    }
    else {
      length = *(int32_t *)(lVar13 + 0x18);
      *(undefined4 *)(lVar13 + 0x18) = 0;
      if (0 < length) {
        System_Array__Clear(*(System_Array_o **)(lVar13 + 0x10),0,length,(MethodInfo *)0x0);
      }
    }
    __this_01 = *(System_Collections_Generic_List_T__o **)
                 (*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) + 8)
    ;
    if (__this_01 == (System_Collections_Generic_List_T__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    System_Collections_Generic_List<__Il2CppFullySharedGenericType>__AddRange
              (__this_01,(System_Collections_Generic_IEnumerable_T__o *)uVar10,
               _Method_System_Collections_Generic_List<Product>_AddRange__);
    uVar3 = _DAT_01edafe8;
    pEVar12 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
              **(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
    *(undefined1 *)
     ((long)*(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) +
     0x26) = 1;
    pSVar5 = (System_Object_array *)il2cpp_codegen_array_new(uVar3,3);
    if (pSVar5 == (System_Object_array *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if ((_StringLiteral_7843 != (Il2CppObject *)0x0) &&
       (lVar6 = il2cpp_codegen_isinst(_StringLiteral_7843,(((pSVar5->obj).klass)->_1).element_class)
       , lVar6 == 0)) {
      uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar10,0);
    }
    if ((int)pSVar5->max_length == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    pSVar5->m_Items[0] = _StringLiteral_7843;
    if ((System_Collections_Generic_List_T__o *)uVar10 !=
        (System_Collections_Generic_List_T__o *)0x0) {
      aiStack_58[0] = ((System_Collections_Generic_List_T__Fields *)(uVar10 + 0x10))->_size;
      pIVar8 = (Il2CppObject *)func_0x00d216f0(uRam0000000002067380,aiStack_58);
      if ((pIVar8 != (Il2CppObject *)0x0) &&
         (lVar6 = il2cpp_codegen_isinst(pIVar8,(((pSVar5->obj).klass)->_1).element_class),
         lVar6 == 0)) {
        uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(uVar10,0);
      }
      uVar11 = (uint)pSVar5->max_length;
      if ((pSVar5->max_length & 0xfffffffe) == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pSVar5->m_Items[1] = pIVar8;
      if (_StringLiteral_14155 != (Il2CppObject *)0x0) {
        lVar6 = il2cpp_codegen_isinst
                          (_StringLiteral_14155,(((pSVar5->obj).klass)->_1).element_class);
        if (lVar6 == 0) {
          uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_exception(uVar10,0);
        }
        uVar11 = (uint)pSVar5->max_length;
      }
      if (2 < uVar11) {
        pSVar5->m_Items[2] = _StringLiteral_14155;
        if (pEVar12 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        EuphoriaGames_DeathPark_Utils_Logger__Log(pEVar12,pSVar5,(MethodInfo *)0x0);
        System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
                  ((System_Collections_Generic_List_Enumerator_T__o *)
                   &Method_System_Collections_Generic_List<Product>_GetEnumerator__,
                   (System_Collections_Generic_List_T__o *)uVar10,(MethodInfo_1017A40 *)auStack_a8);
        ppIStack_78 = (Il2CppType **)auStack_a8._8_8_;
        auStack_a8._40_8_ = auStack_a8._0_8_;
        pIStack_70 = (Il2CppRGCTXData *)auStack_a8._16_8_;
        auStack_a8._8_8_ = &iStack_5c;
        auStack_a8._0_8_ = (Il2CppMethodPointer)0x0;
        auStack_a8._16_8_ = auStack_a8 + 0x28;
        while( true ) {
          bVar4 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                            ((System_Collections_Generic_List_Enumerator_T__o *)(auStack_a8 + 0x28),
                             _Method_System_Collections_Generic_List_Enumerator<Product>_MoveNext__)
          ;
          lVar6 = _Method_System_Collections_Generic_List_Enumerator<Product>_get_Current__;
          if (!bVar4) {
            if (iStack_5c < 0) {
              System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
                        ((System_Collections_Generic_List_Enumerator_T__o *)auStack_a8._16_8_,
                         _Method_System_Collections_Generic_List_Enumerator<Product>_Dispose__);
            }
            (__this->fields).__1__state = -2;
            if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
                      (&(__this->fields).__t__builder,(MethodInfo *)0x0);
            return;
          }
          lVar9 = *(long *)(
                           _Method_System_Collections_Generic_List_Enumerator<Product>_get_Current__
                           + 0x20);
          uVar2 = *(ushort *)(lVar9 + 0x135);
          lVar13 = lVar9;
          if ((uVar2 & 1) == 0) {
            lVar13 = func_0x00d58bd8();
            lVar9 = *(long *)(lVar6 + 0x20);
            uVar2 = *(ushort *)(lVar9 + 0x135);
          }
          uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar13 + 0xc0) + 0x10) + 0xfc);
          if ((uVar2 & 1) == 0) {
            lVar9 = func_0x00d58bd8();
          }
          uVar10 = il2cpp_codegen_get_instance_field_address
                             (auStack_a8 + 0x28,
                              *(long *)(*(long *)(*(long *)(lVar9 + 0xc0) + 8) + 0x80) + 0x60);
          func_0x01d1c5e0(aiStack_58,uVar10,uVar1);
          pIVar8 = (Il2CppObject *)CONCAT44(aiStack_58[1],aiStack_58[0]);
          if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          pEVar12 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
                    **(undefined8 **)
                      (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
          pSVar5 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
          if (pSVar5 == (System_Object_array *)0x0) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          if ((_StringLiteral_7843 != (Il2CppObject *)0x0) &&
             (lVar6 = il2cpp_codegen_isinst
                                (_StringLiteral_7843,(((pSVar5->obj).klass)->_1).element_class),
             lVar6 == 0)) {
            uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_exception(uVar10,0);
          }
          uVar7 = (ulong)(uint)pSVar5->max_length;
          if (uVar7 == 0) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_index_out_of_range_exception();
          }
          pSVar5->m_Items[0] = _StringLiteral_7843;
          if (pIVar8 != (Il2CppObject *)0x0) {
            lVar6 = il2cpp_codegen_isinst(pIVar8,(((pSVar5->obj).klass)->_1).element_class);
            if (lVar6 == 0) {
              uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_exception(uVar10,0);
            }
            uVar7 = pSVar5->max_length;
          }
          if ((uVar7 & 0xfffffffe) == 0) break;
          pSVar5->m_Items[1] = pIVar8;
          if (pEVar12 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          EuphoriaGames_DeathPark_Utils_Logger__Log(pEVar12,pSVar5,(MethodInfo *)0x0);
        }
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,method);
  }
  pEVar12 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
            **(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
  pSVar5 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,1);
  if (pSVar5 != (System_Object_array *)0x0) {
    if ((_StringLiteral_7843 != (Il2CppObject *)0x0) &&
       (lVar6 = il2cpp_codegen_isinst(_StringLiteral_7843,(((pSVar5->obj).klass)->_1).element_class)
       , lVar6 == 0)) {
      uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar10,0);
    }
    if ((int)pSVar5->max_length == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    pSVar5->m_Items[0] = _StringLiteral_7843;
    if (pEVar12 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
      EuphoriaGames_DeathPark_Utils_Logger__Log(pEVar12,pSVar5,(MethodInfo *)0x0);
      __this_00 = EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__GetProducts
                            (*(System_String_array **)
                              (*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo
                                        + 0xb8) + 0x18),(MethodInfo *)0x0);
      if (__this_00 == (System_Threading_Tasks_Task_List_Product___o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      _Stack_68 = (_union_89053)
                  System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                            ((System_Threading_Tasks_Task_TResult__o *)__this_00,
                             _Method_System_Threading_Tasks_Task<List<Product>>_GetAwaiter__);
      bVar4 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                        ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&_Stack_68,
                         _Method_System_Runtime_CompilerServices_TaskAwaiter<List<Product>>_get_IsCompleted__
                        );
      if (!bVar4) {
        (__this->fields).__1__state = 0;
        lVar6 = _DAT_01edbbc8;
        iStack_5c._0_2_ = 0;
        iStack_5c._2_2_ = 0;
        (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)_Stack_68;
        if (*(int *)(lVar6 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                  (&(__this->fields).__t__builder,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&_Stack_68,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                   _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<List<Product>>,_RuStorePayManager_<RetrieveProducts>d__25>__
                  );
        return;
      }
      goto LAB_00eb9750;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<RetrieveProducts>d__25$$SetStateMachine  @ VA 0xEB9CB0 (file offset 0xEB5CB0)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrieveProducts_d__25__SetStateMachine (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrieveProducts_d__25_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<RetrieveProducts>d__25__SetStateMachine
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrieveProducts_d__25_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a752 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a752 = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<RetrievePurchases>d__26$$MoveNext  @ VA 0xEB9D18 (file offset 0xEB5D18)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrievePurchases_d__26__MoveNext (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrievePurchases_d__26_o __this, const MethodInfo* method);

/* WARNING: Removing unreachable block (ram,0x00eba198) */
/* WARNING: Removing unreachable block (ram,0x00eba5a0) */
/* WARNING: Removing unreachable block (ram,0x00eba580) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<RetrievePurchases>d__26__MoveNext
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrievePurchases_d__26_o *__this
               ,MethodInfo *method)

{
  int32_t length;
  undefined4 uVar1;
  ushort uVar2;
  RuStore_PayClient_IPurchase_o *purchase;
  Il2CppRGCTXData __this_00;
  bool bVar3;
  System_String_o *pSVar4;
  System_Threading_Tasks_Task_List_IPurchase___o *__this_01;
  ulong uVar5;
  long lVar6;
  undefined8 uVar7;
  System_Object_array *pSVar8;
  long lVar9;
  Il2CppObject *pIVar10;
  System_Threading_Tasks_Task_bool__o *__this_02;
  MethodInfo *extraout_x1;
  uint uVar11;
  System_Collections_Generic_List_Enumerator_T__o *extraout_x8;
  System_Collections_Generic_List_Enumerator_T__o *extraout_x8_00;
  System_Collections_Generic_List_Enumerator_T__o *pSVar12;
  System_Collections_Generic_List_Enumerator_T__o *__return_storage_ptr__;
  long lVar13;
  EuphoriaGames_DeathPark_Utils_Logger_o *pEVar14;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar15;
  Il2CppRGCTXData IStack_c8;
  int *piStack_c0;
  Il2CppRGCTXData *pIStack_b8;
  undefined4 uStack_a8;
  Il2CppRGCTXData IStack_a0;
  int *piStack_98;
  Il2CppRGCTXData *pIStack_90;
  undefined1 auStack_80 [20];
  int iStack_6c;
  int32_t iStack_68;
  undefined4 uStack_64;
  
  if ((bRam000000000205a753 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_RuStorePayManager_<RetrievePurchases>d__26>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<List<IPurchase>>,_RuStorePayManager_<RetrievePurchases>d__26>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<IPurchase>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<IPurchase>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<IPurchase>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<IPurchase>_Clear__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<IPurchase>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<IPurchase>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<List<IPurchase>>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_TaskAwaiter<List<IPurchase>>_get_IsCompleted__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<List<IPurchase>>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_12659);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14188);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7844);
    bRam000000000205a753 = 1;
    method = extraout_x1;
  }
  iStack_6c = (__this->fields).__1__state;
  auStack_80._0_8_ = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  auStack_80._8_8_ = (System_Threading_Tasks_Task_TResult__o *)0x0;
  IStack_a0.rgctxDataDummy = (void *)0x0;
  piStack_98 = (int *)0x0;
  pIStack_90 = (Il2CppRGCTXData *)0x0;
  uStack_a8 = 0;
  if (iStack_6c == 0) {
    auStack_80._8_8_ = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    iStack_6c = -1;
    (__this->fields).__1__state = -1;
LAB_00eb9ea0:
    System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
              ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)((long)auStack_80 + 8),
               (MethodInfo_10646A8 *)&IStack_c8);
    if (IStack_c8._0_1_ == '\0') goto LAB_00eba428;
LAB_00eb9fb0:
    __this_01 = EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__GetPurchases
                          ((MethodInfo *)0x0);
    if (__this_01 == (System_Threading_Tasks_Task_List_IPurchase___o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    auStack_80._0_8_ =
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   ((System_Threading_Tasks_Task_TResult__o *)__this_01,
                    _Method_System_Threading_Tasks_Task<List<IPurchase>>_GetAwaiter__);
    bVar3 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_80,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<List<IPurchase>>_get_IsCompleted__
                      );
    if (!bVar3) {
      (__this->fields).__1__state = 1;
      lVar9 = _DAT_01edbbc8;
      iStack_6c = 1;
      (__this->fields).__u__2.fields.m_task =
           (System_Threading_Tasks_Task_TResult__o *)auStack_80._0_8_;
      if (*(int *)(lVar9 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_80,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<List<IPurchase>>,_RuStorePayManager_<RetrievePurchases>d__26>__
                );
      return;
    }
  }
  else {
    if (iStack_6c != 1) {
      if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init
                  (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,method);
      }
      pEVar14 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
                **(undefined8 **)
                  (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
      pSVar8 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
      if (pSVar8 == (System_Object_array *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      if ((_StringLiteral_7844 != (Il2CppObject *)0x0) &&
         (lVar9 = il2cpp_codegen_isinst
                            (_StringLiteral_7844,(((pSVar8->obj).klass)->_1).element_class),
         lVar9 == 0)) {
        uVar7 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(uVar7,0);
      }
      if ((int)pSVar8->max_length == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pSVar8->m_Items[0] = _StringLiteral_7844;
      pSVar4 = EuphoriaGames_DeathPark_Utils_BoolExtension__ToFlagString
                         ((__this->fields).force,_StringLiteral_12659,(MethodInfo *)0x0);
      if ((pSVar4 != (System_String_o *)0x0) &&
         (lVar9 = il2cpp_codegen_isinst(pSVar4,(((pSVar8->obj).klass)->_1).element_class),
         lVar9 == 0)) {
        uVar7 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(uVar7,0);
      }
      if ((pSVar8->max_length & 0xfffffffe) == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pSVar8->m_Items[1] = (Il2CppObject *)pSVar4;
      if (pEVar14 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      EuphoriaGames_DeathPark_Utils_Logger__Log(pEVar14,pSVar8,(MethodInfo *)0x0);
      if ((__this->fields).force == false) {
        if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        if (*(int *)(*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) +
                    0x20) != 1) {
          if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          __this_02 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsAuthorized
                                ((MethodInfo *)0x0);
          if (__this_02 == (System_Threading_Tasks_Task_bool__o *)0x0) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          auStack_80._8_8_ =
               System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                         ((System_Threading_Tasks_Task_TResult__o *)__this_02,
                          _Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
          bVar3 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                            ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)
                             ((long)auStack_80 + 8),
                             _Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__
                            );
          if (!bVar3) {
            (__this->fields).__1__state = 0;
            lVar9 = _DAT_01edbbc8;
            iStack_6c = 0;
            (__this->fields).__u__1.fields.m_task =
                 (System_Threading_Tasks_Task_TResult__o *)auStack_80._8_8_;
            if (*(int *)(lVar9 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                      (&(__this->fields).__t__builder,
                       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)(auStack_80 + 8),
                       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                       _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_RuStorePayManager_<RetrievePurchases>d__26>__
                      );
            return;
          }
          goto LAB_00eb9ea0;
        }
      }
      goto LAB_00eb9fb0;
    }
    auStack_80._0_8_ = (__this->fields).__u__2.fields.m_task;
    (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    iStack_6c = -1;
    (__this->fields).__1__state = -1;
  }
  UVar15 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                     ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_80,
                      (MethodInfo_10646A8 *)&IStack_c8);
  __this_00 = IStack_c8;
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,UVar15.monitor);
  }
  lVar9 = _Method_System_Collections_Generic_List<IPurchase>_Clear__;
  lVar13 = *(long *)(*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) +
                    0x10);
  if (lVar13 == 0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  *(int *)(lVar13 + 0x1c) = *(int *)(lVar13 + 0x1c) + 1;
  uVar5 = func_0x00d22300(*(undefined8 *)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 200));
  pSVar12 = extraout_x8;
  if ((uVar5 & 1) == 0) {
    *(undefined4 *)(lVar13 + 0x18) = 0;
  }
  else {
    length = *(int32_t *)(lVar13 + 0x18);
    *(undefined4 *)(lVar13 + 0x18) = 0;
    if (0 < length) {
      System_Array__Clear(*(System_Array_o **)(lVar13 + 0x10),0,length,(MethodInfo *)0x0);
      pSVar12 = extraout_x8_00;
    }
  }
  if ((System_Collections_Generic_List_T__o *)__this_00.rgctxDataDummy ==
      (System_Collections_Generic_List_T__o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
            (pSVar12,(System_Collections_Generic_List_T__o *)__this_00.method,
             (MethodInfo_1017A40 *)&IStack_c8);
  piStack_98 = piStack_c0;
  IStack_a0.rgctxDataDummy = IStack_c8.rgctxDataDummy;
  pIStack_90 = pIStack_b8;
  piStack_c0 = &iStack_6c;
  IStack_c8.rgctxDataDummy = (void *)0x0;
  pIStack_b8 = &IStack_a0;
  while (bVar3 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                           ((System_Collections_Generic_List_Enumerator_T__o *)&IStack_a0,
                            _Method_System_Collections_Generic_List_Enumerator<IPurchase>_MoveNext__
                           ),
        lVar9 = _Method_System_Collections_Generic_List_Enumerator<IPurchase>_get_Current__, bVar3)
  {
    lVar6 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<IPurchase>_get_Current__ +
                     0x20);
    uVar2 = *(ushort *)(lVar6 + 0x135);
    lVar13 = lVar6;
    if ((uVar2 & 1) == 0) {
      lVar13 = func_0x00d58bd8();
      lVar6 = *(long *)(lVar9 + 0x20);
      uVar2 = *(ushort *)(lVar6 + 0x135);
    }
    uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar13 + 0xc0) + 0x10) + 0xfc);
    if ((uVar2 & 1) == 0) {
      lVar6 = func_0x00d58bd8();
    }
    uVar7 = il2cpp_codegen_get_instance_field_address
                      (&IStack_a0,*(long *)(*(long *)(*(long *)(lVar6 + 0xc0) + 8) + 0x80) + 0x60);
    func_0x01d1c5e0(&iStack_68,uVar7,uVar1);
    purchase = (RuStore_PayClient_IPurchase_o *)CONCAT44(uStack_64,iStack_68);
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    EuphoriaGames_DeathPark_RuStore_RuStorePayManager__HandlePurchase(purchase,(MethodInfo *)0x0);
  }
  if (iStack_6c < 0) {
    System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
              ((System_Collections_Generic_List_Enumerator_T__o *)pIStack_b8,
               _Method_System_Collections_Generic_List_Enumerator<IPurchase>_Dispose__);
  }
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pEVar14 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
            **(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
  *(undefined1 *)
   ((long)*(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) +
   0x27) = 1;
  pSVar8 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,3);
  if (pSVar8 == (System_Object_array *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if ((_StringLiteral_7844 != (Il2CppObject *)0x0) &&
     (lVar9 = il2cpp_codegen_isinst(_StringLiteral_7844,(((pSVar8->obj).klass)->_1).element_class),
     lVar9 == 0)) {
    uVar7 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception(uVar7,0);
  }
  if ((int)pSVar8->max_length == 0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_index_out_of_range_exception();
  }
  pSVar8->m_Items[0] = _StringLiteral_7844;
  iStack_68 = *(int32_t *)&(__this_00.method)->name;
  pIVar10 = (Il2CppObject *)func_0x00d216f0(uRam0000000002067380,&iStack_68);
  if ((pIVar10 != (Il2CppObject *)0x0) &&
     (lVar9 = il2cpp_codegen_isinst(pIVar10,(((pSVar8->obj).klass)->_1).element_class), lVar9 == 0))
  {
    uVar7 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception(uVar7,0);
  }
  uVar11 = (uint)pSVar8->max_length;
  if ((pSVar8->max_length & 0xfffffffe) == 0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_index_out_of_range_exception();
  }
  pSVar8->m_Items[1] = pIVar10;
  if (_StringLiteral_14188 != (Il2CppObject *)0x0) {
    lVar9 = il2cpp_codegen_isinst(_StringLiteral_14188,(((pSVar8->obj).klass)->_1).element_class);
    if (lVar9 == 0) {
      uVar7 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar7,0);
    }
    uVar11 = (uint)pSVar8->max_length;
  }
  if (uVar11 < 3) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_index_out_of_range_exception();
  }
  pSVar8->m_Items[2] = _StringLiteral_14188;
  if (pEVar14 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  EuphoriaGames_DeathPark_Utils_Logger__Log(pEVar14,pSVar8,(MethodInfo *)0x0);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
            (__return_storage_ptr__,(System_Collections_Generic_List_T__o *)__this_00.method,
             (MethodInfo_1017A40 *)&IStack_c8);
  IStack_a0 = IStack_c8;
  pIStack_90 = pIStack_b8;
  IStack_c8.rgctxDataDummy = (System_Collections_Generic_List_T__o *)0x0;
  pIStack_b8 = &IStack_a0;
  piStack_98 = piStack_c0;
  piStack_c0 = &iStack_6c;
  while (bVar3 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                           ((System_Collections_Generic_List_Enumerator_T__o *)&IStack_a0,
                            _Method_System_Collections_Generic_List_Enumerator<IPurchase>_MoveNext__
                           ),
        lVar9 = _Method_System_Collections_Generic_List_Enumerator<IPurchase>_get_Current__, bVar3)
  {
    lVar6 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<IPurchase>_get_Current__ +
                     0x20);
    uVar2 = *(ushort *)(lVar6 + 0x135);
    lVar13 = lVar6;
    if ((uVar2 & 1) == 0) {
      lVar13 = func_0x00d58bd8();
      lVar6 = *(long *)(lVar9 + 0x20);
      uVar2 = *(ushort *)(lVar6 + 0x135);
    }
    uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar13 + 0xc0) + 0x10) + 0xfc);
    if ((uVar2 & 1) == 0) {
      lVar6 = func_0x00d58bd8();
    }
    uVar7 = il2cpp_codegen_get_instance_field_address
                      (&IStack_a0,*(long *)(*(long *)(*(long *)(lVar6 + 0xc0) + 8) + 0x80) + 0x60);
    func_0x01d1c5e0(&iStack_68,uVar7,uVar1);
    pIVar10 = (Il2CppObject *)CONCAT44(uStack_64,iStack_68);
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pEVar14 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
              **(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
    pSVar8 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
    if (pSVar8 == (System_Object_array *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if ((_StringLiteral_7844 != (Il2CppObject *)0x0) &&
       (lVar9 = il2cpp_codegen_isinst(_StringLiteral_7844,(((pSVar8->obj).klass)->_1).element_class)
       , lVar9 == 0)) {
      uVar7 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar7,0);
    }
    uVar5 = (ulong)(uint)pSVar8->max_length;
    if (uVar5 == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    pSVar8->m_Items[0] = _StringLiteral_7844;
    if (pIVar10 != (Il2CppObject *)0x0) {
      lVar9 = il2cpp_codegen_isinst(pIVar10,(((pSVar8->obj).klass)->_1).element_class);
      if (lVar9 == 0) {
        uVar7 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(uVar7,0);
      }
      uVar5 = pSVar8->max_length;
    }
    if ((uVar5 & 0xfffffffe) == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    pSVar8->m_Items[1] = pIVar10;
    if (pEVar14 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    EuphoriaGames_DeathPark_Utils_Logger__Log(pEVar14,pSVar8,(MethodInfo *)0x0);
  }
  if (iStack_6c < 0) {
    System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
              ((System_Collections_Generic_List_Enumerator_T__o *)pIStack_b8,
               _Method_System_Collections_Generic_List_Enumerator<IPurchase>_Dispose__);
  }
LAB_00eba428:
  (__this->fields).__1__state = -2;
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<RetrievePurchases>d__26$$SetStateMachine  @ VA 0xEBA7D0 (file offset 0xEB67D0)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrievePurchases_d__26__SetStateMachine (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrievePurchases_d__26_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<RetrievePurchases>d__26__SetStateMachine
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__RetrievePurchases_d__26_o *__this
               ,System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,
               MethodInfo *method)

{
  if ((bRam000000000205a754 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a754 = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<Test>d__33$$MoveNext  @ VA 0xEBA838 (file offset 0xEB6838)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Test_d__33__MoveNext (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Test_d__33_o __this, const MethodInfo* method);

/* WARNING: Removing unreachable block (ram,0x00ebb3ac) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<Test>d__33__MoveNext
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Test_d__33_o *__this,
               MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  int iVar3;
  bool bVar4;
  System_Object_array *pSVar5;
  Il2CppObject *pIVar6;
  long lVar7;
  long lVar8;
  long lVar9;
  undefined8 uVar10;
  char *pcVar11;
  System_Threading_Tasks_Task_List_IPurchase___o *__this_00;
  System_Threading_Tasks_Task_ProductPurchaseResult__o *__this_01;
  System_Threading_Tasks_Task_List_Product___o *__this_02;
  MethodInfo *extraout_x1;
  long *plVar12;
  long *plVar13;
  undefined8 *puVar14;
  ulong uVar15;
  EuphoriaGames_DeathPark_Utils_Logger_o *pEVar16;
  System_String_o *pSVar17;
  Il2CppRGCTXData IVar18;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar19;
  Il2CppRGCTXData IStack_c8;
  undefined1 *puStack_c0;
  Il2CppRGCTXData *pIStack_b8;
  undefined4 uStack_a8;
  Il2CppRGCTXData IStack_a0;
  undefined1 *puStack_98;
  Il2CppRGCTXData *pIStack_90;
  undefined1 auStack_80 [16];
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_70;
  int32_t iStack_58;
  undefined4 uStack_54;
  
  if ((bRam000000000205a755 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<ProductPurchaseResult>,_RuStorePayManager_<Test>d__33>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<List<Product>>,_RuStorePayManager_<Test>d__33>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<List<IPurchase>>,_RuStorePayManager_<Test>d__33>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_RuStore_PayClient_BaseValue<string>_get_value__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<IPurchase>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<IPurchase>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<IPurchase>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<IPurchase>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Product>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<IPurchase>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee04e0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee04c0);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_TaskAwaiter<ProductPurchaseResult>_GetResult__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<List<Product>>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<List<IPurchase>>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_TaskAwaiter<ProductPurchaseResult>_get_IsCompleted__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<List<Product>>_get_IsCompleted__)
    ;
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_TaskAwaiter<List<IPurchase>>_get_IsCompleted__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<ProductPurchaseResult>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<List<Product>>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<List<IPurchase>>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7568);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4844);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4842);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8795);
    bRam000000000205a755 = 1;
    method = extraout_x1;
  }
  UStack_70.monitor._4_4_ = (__this->fields).__1__state;
  auStack_80._8_8_ = (System_Threading_Tasks_Task_TResult__o *)0x0;
  UStack_70.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  auStack_80._0_8_ = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  IStack_a0.rgctxDataDummy = (System_Collections_Generic_List_T__o *)0x0;
  puStack_98 = (undefined1 *)0x0;
  pIStack_90 = (Il2CppRGCTXData *)0x0;
  uStack_a8 = 0;
  if (UStack_70.monitor._4_4_ == 0) {
    UStack_70.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
         (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    UStack_70.monitor._4_4_ = -1;
    (__this->fields).__1__state = -1;
LAB_00ebad98:
    UVar19 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                       ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&UStack_70,
                        (MethodInfo_10646A8 *)&IStack_c8);
    IVar18 = IStack_c8;
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init
                (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,UVar19.monitor);
    }
    pEVar16 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
              **(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
    pSVar5 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,1);
    if ((System_Collections_Generic_List_T__o *)IVar18.rgctxDataDummy ==
        (System_Collections_Generic_List_T__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    IStack_c8._0_4_ = *(int32_t *)&(IVar18.method)->name;
    pIVar6 = (Il2CppObject *)func_0x00d216f0(uRam0000000002067380,&IStack_c8);
    if (pSVar5 != (System_Object_array *)0x0) {
      if ((pIVar6 != (Il2CppObject *)0x0) &&
         (lVar7 = il2cpp_codegen_isinst(pIVar6,(((pSVar5->obj).klass)->_1).element_class),
         lVar7 == 0)) {
        uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(uVar10,0);
      }
      if ((int)pSVar5->max_length == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pSVar5->m_Items[0] = pIVar6;
      if (pEVar16 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
        EuphoriaGames_DeathPark_Utils_Logger__Trace(pEVar16,pSVar5,(MethodInfo *)0x0);
        goto LAB_00ebb340;
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if (UStack_70.monitor._4_4_ == 1) {
    auStack_80._8_8_ = (__this->fields).__u__2.fields.m_task;
    (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    UStack_70.monitor._4_4_ = -1;
    (__this->fields).__1__state = -1;
LAB_00ebacbc:
    UVar19 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                       ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)
                        ((long)auStack_80 + 8),(MethodInfo_10646A8 *)&IStack_c8);
    IVar18 = IStack_c8;
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init
                (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,UVar19.monitor);
    }
    pEVar16 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
              **(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
    pSVar5 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,1);
    if ((System_Collections_Generic_List_T__o *)IVar18.rgctxDataDummy ==
        (System_Collections_Generic_List_T__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pcVar11 = (IVar18.method)->name;
    if (pcVar11 == (char *)0x0) {
      if (pSVar5 == (System_Object_array *)0x0) goto LAB_00ebb388;
      IVar18.rgctxDataDummy = (System_Collections_Generic_List_T__o *)0x0;
    }
    else {
      plVar13 = *(long **)(*(long *)(_Method_RuStore_PayClient_BaseValue<string>_get_value__ + 0x20)
                          + 0xc0);
      uVar1 = *(undefined4 *)(plVar13[1] + 0xfc);
      uVar10 = il2cpp_codegen_get_instance_field_address(pcVar11,*(undefined8 *)(*plVar13 + 0x80));
      func_0x01d1c5e0(&IStack_c8,uVar10,uVar1);
      IVar18 = IStack_c8;
      if (pSVar5 == (System_Object_array *)0x0) goto LAB_00ebb388;
      if (((System_Collections_Generic_List_T__o *)IStack_c8.rgctxDataDummy !=
           (System_Collections_Generic_List_T__o *)0x0) &&
         (lVar7 = il2cpp_codegen_isinst
                            (IStack_c8.rgctxDataDummy,(((pSVar5->obj).klass)->_1).element_class),
         lVar7 == 0)) {
        uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(uVar10,0);
      }
    }
    if ((int)pSVar5->max_length == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    pSVar5->m_Items[0] = (Il2CppObject *)IVar18;
    if (pEVar16 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
LAB_00ebb388:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    EuphoriaGames_DeathPark_Utils_Logger__Trace(pEVar16,pSVar5,(MethodInfo *)0x0);
    goto LAB_00ebb340;
  }
  if (UStack_70.monitor._4_4_ == 2) {
    auStack_80._0_8_ = (__this->fields).__u__3.fields.m_task;
    (__this->fields).__u__3.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    UStack_70.monitor._4_4_ = -1;
    (__this->fields).__1__state = -1;
  }
  else {
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init
                (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,method);
    }
    uVar10 = _DAT_01edafe8;
    puVar14 = *(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
    pEVar16 = (EuphoriaGames_DeathPark_Utils_Logger_o *)*puVar14;
    *(int *)(puVar14 + 5) = *(int *)(puVar14 + 5) + 1;
    pSVar5 = (System_Object_array *)il2cpp_codegen_array_new(uVar10,3);
    if (pSVar5 == (System_Object_array *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if ((_StringLiteral_8795 != (Il2CppObject *)0x0) &&
       (lVar7 = il2cpp_codegen_isinst(_StringLiteral_8795,(((pSVar5->obj).klass)->_1).element_class)
       , lVar7 == 0)) {
      uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar10,0);
    }
    uVar15 = (ulong)(uint)pSVar5->max_length;
    if (uVar15 == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    pSVar5->m_Items[0] = _StringLiteral_8795;
    pSVar17 = (__this->fields).productId;
    if (pSVar17 != (System_String_o *)0x0) {
      lVar7 = il2cpp_codegen_isinst(pSVar17,(((pSVar5->obj).klass)->_1).element_class);
      if (lVar7 == 0) {
        uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(uVar10,0);
      }
      uVar15 = pSVar5->max_length;
    }
    if ((uVar15 & 0xfffffffe) == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    pSVar5->m_Items[1] = (Il2CppObject *)pSVar17;
    IStack_c8._0_4_ =
         *(undefined4 *)
          (*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8) + 0x28);
    pIVar6 = (Il2CppObject *)func_0x00d216f0(uRam0000000002067380,&IStack_c8);
    if ((pIVar6 != (Il2CppObject *)0x0) &&
       (lVar7 = il2cpp_codegen_isinst(pIVar6,(((pSVar5->obj).klass)->_1).element_class), lVar7 == 0)
       ) {
      uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar10,0);
    }
    if ((uint)pSVar5->max_length < 3) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    pSVar5->m_Items[2] = pIVar6;
    if (pEVar16 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    EuphoriaGames_DeathPark_Utils_Logger__Log(pEVar16,pSVar5,(MethodInfo *)0x0);
    puVar14 = *(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
    iVar3 = (*(int *)(puVar14 + 5) + -1) % 3;
    if (iVar3 == 0) {
      if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
        puVar14 = *(undefined8 **)
                   (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
      }
      pEVar16 = (EuphoriaGames_DeathPark_Utils_Logger_o *)*puVar14;
      pSVar5 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,1);
      if (pSVar5 == (System_Object_array *)0x0) {
LAB_00ebb40c:
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      if ((_StringLiteral_4842 != (Il2CppObject *)0x0) &&
         (lVar7 = il2cpp_codegen_isinst
                            (_StringLiteral_4842,(((pSVar5->obj).klass)->_1).element_class),
         lVar7 == 0)) {
        uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(uVar10,0);
      }
      if ((int)pSVar5->max_length == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pSVar5->m_Items[0] = _StringLiteral_4842;
      if (pEVar16 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) goto LAB_00ebb40c;
      EuphoriaGames_DeathPark_Utils_Logger__Trace(pEVar16,pSVar5,(MethodInfo *)0x0);
      __this_02 = EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__GetProducts
                            (*(System_String_array **)
                              (*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo
                                        + 0xb8) + 0x18),(MethodInfo *)0x0);
      if (__this_02 == (System_Threading_Tasks_Task_List_Product___o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      UStack_70.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
           System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                     ((System_Threading_Tasks_Task_TResult__o *)__this_02,
                      _Method_System_Threading_Tasks_Task<List<Product>>_GetAwaiter__);
      bVar4 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                        ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&UStack_70,
                         _Method_System_Runtime_CompilerServices_TaskAwaiter<List<Product>>_get_IsCompleted__
                        );
      if (!bVar4) {
        (__this->fields).__1__state = 0;
        lVar7 = _DAT_01edbbc8;
        UStack_70.monitor._4_4_ = 0;
        (__this->fields).__u__1.fields.m_task =
             (System_Threading_Tasks_Task_TResult__o *)UStack_70.klass;
        if (*(int *)(lVar7 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                  (&(__this->fields).__t__builder,&UStack_70,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                   _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<List<Product>>,_RuStorePayManager_<Test>d__33>__
                  );
        return;
      }
      goto LAB_00ebad98;
    }
    if (iVar3 == 1) {
      if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
        puVar14 = *(undefined8 **)
                   (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
      }
      pEVar16 = (EuphoriaGames_DeathPark_Utils_Logger_o *)*puVar14;
      pSVar5 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,1);
      if (pSVar5 == (System_Object_array *)0x0) {
LAB_00ebb408:
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      if ((_StringLiteral_7568 != (Il2CppObject *)0x0) &&
         (lVar7 = il2cpp_codegen_isinst
                            (_StringLiteral_7568,(((pSVar5->obj).klass)->_1).element_class),
         lVar7 == 0)) {
        uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(uVar10,0);
      }
      if ((int)pSVar5->max_length == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pSVar5->m_Items[0] = _StringLiteral_7568;
      if (pEVar16 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) goto LAB_00ebb408;
      EuphoriaGames_DeathPark_Utils_Logger__Trace(pEVar16,pSVar5,(MethodInfo *)0x0);
      __this_01 = EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__PurchaseProduct
                            ((__this->fields).productId,(MethodInfo *)0x0);
      if (__this_01 == (System_Threading_Tasks_Task_ProductPurchaseResult__o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      auStack_80._8_8_ =
           System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                     ((System_Threading_Tasks_Task_TResult__o *)__this_01,
                      _Method_System_Threading_Tasks_Task<ProductPurchaseResult>_GetAwaiter__);
      bVar4 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                        ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)
                         ((long)auStack_80 + 8),
                         _Method_System_Runtime_CompilerServices_TaskAwaiter<ProductPurchaseResult>_get_IsCompleted__
                        );
      if (!bVar4) {
        (__this->fields).__1__state = 1;
        lVar7 = _DAT_01edbbc8;
        (__this->fields).__u__2.fields.m_task =
             (System_Threading_Tasks_Task_TResult__o *)auStack_80._8_8_;
        UStack_70.monitor._4_4_ = 1;
        if (*(int *)(lVar7 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                  (&(__this->fields).__t__builder,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)(auStack_80 + 8),
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                   _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<ProductPurchaseResult>,_RuStorePayManager_<Test>d__33>__
                  );
        return;
      }
      goto LAB_00ebacbc;
    }
    if (iVar3 != 2) goto LAB_00ebb340;
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      puVar14 = *(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8)
      ;
    }
    pEVar16 = (EuphoriaGames_DeathPark_Utils_Logger_o *)*puVar14;
    pSVar5 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,1);
    if (pSVar5 == (System_Object_array *)0x0) {
LAB_00ebb404:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if ((_StringLiteral_4844 != (Il2CppObject *)0x0) &&
       (lVar7 = il2cpp_codegen_isinst(_StringLiteral_4844,(((pSVar5->obj).klass)->_1).element_class)
       , lVar7 == 0)) {
      uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar10,0);
    }
    if ((int)pSVar5->max_length == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    pSVar5->m_Items[0] = _StringLiteral_4844;
    if (pEVar16 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) goto LAB_00ebb404;
    EuphoriaGames_DeathPark_Utils_Logger__Trace(pEVar16,pSVar5,(MethodInfo *)0x0);
    __this_00 = EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__GetPurchases
                          ((MethodInfo *)0x0);
    if (__this_00 == (System_Threading_Tasks_Task_List_IPurchase___o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    auStack_80._0_8_ =
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   ((System_Threading_Tasks_Task_TResult__o *)__this_00,
                    _Method_System_Threading_Tasks_Task<List<IPurchase>>_GetAwaiter__);
    bVar4 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_80,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<List<IPurchase>>_get_IsCompleted__
                      );
    if (!bVar4) {
      (__this->fields).__1__state = 2;
      lVar7 = _DAT_01edbbc8;
      (__this->fields).__u__3.fields.m_task =
           (System_Threading_Tasks_Task_TResult__o *)auStack_80._0_8_;
      UStack_70.monitor._4_4_ = 2;
      if (*(int *)(lVar7 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_80,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<List<IPurchase>>,_RuStorePayManager_<Test>d__33>__
                );
      return;
    }
  }
  UVar19 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                     ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_80,
                      (MethodInfo_10646A8 *)&IStack_c8);
  IVar18 = IStack_c8;
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,UVar19.monitor);
  }
  pEVar16 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
            **(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
  pSVar5 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,1);
  if ((System_Collections_Generic_List_T__o *)IVar18.rgctxDataDummy ==
      (System_Collections_Generic_List_T__o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  iStack_58 = *(int32_t *)&(IVar18.method)->name;
  pIVar6 = (Il2CppObject *)func_0x00d216f0(uRam0000000002067380,&iStack_58);
  if (pSVar5 != (System_Object_array *)0x0) {
    if ((pIVar6 != (Il2CppObject *)0x0) &&
       (lVar7 = il2cpp_codegen_isinst(pIVar6,(((pSVar5->obj).klass)->_1).element_class), lVar7 == 0)
       ) {
      uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar10,0);
    }
    if ((int)pSVar5->max_length == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    pSVar5->m_Items[0] = pIVar6;
    if (pEVar16 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
      EuphoriaGames_DeathPark_Utils_Logger__Trace(pEVar16,pSVar5,(MethodInfo *)0x0);
      System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
                ((System_Collections_Generic_List_Enumerator_T__o *)
                 &Method_System_Collections_Generic_List<IPurchase>_GetEnumerator__,
                 (System_Collections_Generic_List_T__o *)IVar18.method,
                 (MethodInfo_1017A40 *)&IStack_c8);
      puStack_98 = puStack_c0;
      IStack_a0 = IStack_c8;
      pIStack_90 = pIStack_b8;
      pIStack_b8 = &IStack_a0;
      IStack_c8.rgctxDataDummy = (System_Collections_Generic_List_T__o *)0x0;
      puStack_c0 = (undefined1 *)((long)&UStack_70.monitor + 4);
      do {
        do {
          do {
            bVar4 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                              ((System_Collections_Generic_List_Enumerator_T__o *)&IStack_a0,
                               _Method_System_Collections_Generic_List_Enumerator<IPurchase>_MoveNext__
                              );
            lVar7 = _Method_System_Collections_Generic_List_Enumerator<IPurchase>_get_Current__;
            if (!bVar4) goto LAB_00ebb308;
            lVar8 = *(long *)(
                             _Method_System_Collections_Generic_List_Enumerator<IPurchase>_get_Current__
                             + 0x20);
            uVar2 = *(ushort *)(lVar8 + 0x135);
            lVar9 = lVar8;
            if ((uVar2 & 1) == 0) {
              lVar9 = func_0x00d58bd8();
              lVar8 = *(long *)(lVar7 + 0x20);
              uVar2 = *(ushort *)(lVar8 + 0x135);
            }
            uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar9 + 0xc0) + 0x10) + 0xfc);
            if ((uVar2 & 1) == 0) {
              lVar8 = func_0x00d58bd8();
            }
            uVar10 = il2cpp_codegen_get_instance_field_address
                               (&IStack_a0,
                                *(long *)(*(long *)(*(long *)(lVar8 + 0xc0) + 8) + 0x80) + 0x60);
            func_0x01d1c5e0(&iStack_58,uVar10,uVar1);
            plVar13 = (long *)CONCAT44(uStack_54,iStack_58);
          } while (plVar13 == (long *)0x0);
        } while ((*(byte *)(*plVar13 + 0x130) < *(byte *)(_DAT_01ee04c0 + 0x130)) ||
                (*(long *)(*(long *)(*plVar13 + 200) + (ulong)*(byte *)(_DAT_01ee04c0 + 0x130) * 8 +
                          -8) != _DAT_01ee04c0));
        if (plVar13[9] == 0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        plVar12 = *(long **)(*(long *)(_Method_RuStore_PayClient_BaseValue<string>_get_value__ +
                                      0x20) + 0xc0);
        uVar1 = *(undefined4 *)(plVar12[1] + 0xfc);
        uVar10 = il2cpp_codegen_get_instance_field_address
                           (plVar13[9],*(undefined8 *)(*plVar12 + 0x80));
        func_0x01d1c5e0(&iStack_58,uVar10,uVar1);
        bVar4 = System_String__op_Inequality
                          ((System_String_o *)CONCAT44(uStack_54,iStack_58),
                           (__this->fields).productId,(MethodInfo *)0x0);
      } while (bVar4);
      if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pEVar16 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
                **(undefined8 **)
                  (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xb8);
      pSVar5 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
      if (plVar13[7] == 0) {
        if (pSVar5 == (System_Object_array *)0x0) goto LAB_00ebb44c;
        pIVar6 = (Il2CppObject *)0x0;
      }
      else {
        plVar12 = *(long **)(*(long *)(_Method_RuStore_PayClient_BaseValue<string>_get_value__ +
                                      0x20) + 0xc0);
        uVar1 = *(undefined4 *)(plVar12[1] + 0xfc);
        uVar10 = il2cpp_codegen_get_instance_field_address
                           (plVar13[7],*(undefined8 *)(*plVar12 + 0x80));
        func_0x01d1c5e0(&iStack_58,uVar10,uVar1);
        if (pSVar5 == (System_Object_array *)0x0) {
LAB_00ebb44c:
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        pIVar6 = (Il2CppObject *)CONCAT44(uStack_54,iStack_58);
        if ((pIVar6 != (Il2CppObject *)0x0) &&
           (lVar7 = il2cpp_codegen_isinst(pIVar6,(((pSVar5->obj).klass)->_1).element_class),
           lVar7 == 0)) {
          uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_exception(uVar10,0);
        }
      }
      if ((int)pSVar5->max_length == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pSVar5->m_Items[0] = pIVar6;
      iStack_58 = (int32_t)plVar13[0x10];
      pIVar6 = (Il2CppObject *)func_0x00d216f0(_DAT_01ee04e0,&iStack_58);
      if ((pIVar6 != (Il2CppObject *)0x0) &&
         (lVar7 = il2cpp_codegen_isinst(pIVar6,(((pSVar5->obj).klass)->_1).element_class),
         lVar7 == 0)) {
        uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(uVar10,0);
      }
      if ((pSVar5->max_length & 0xfffffffe) == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pSVar5->m_Items[1] = pIVar6;
      if (pEVar16 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      EuphoriaGames_DeathPark_Utils_Logger__Trace(pEVar16,pSVar5,(MethodInfo *)0x0);
LAB_00ebb308:
      if (UStack_70.monitor._4_4_ < 0) {
        System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
                  ((System_Collections_Generic_List_Enumerator_T__o *)pIStack_b8,
                   _Method_System_Collections_Generic_List_Enumerator<IPurchase>_Dispose__);
      }
LAB_00ebb340:
      (__this->fields).__1__state = -2;
      if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
                (&(__this->fields).__t__builder,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayManager.<Test>d__33$$SetStateMachine  @ VA 0xEBB61C (file offset 0xEB761C)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Test_d__33__SetStateMachine (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Test_d__33_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayManager_<Test>d__33__SetStateMachine
               (EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Test_d__33_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a756 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a756 = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}


