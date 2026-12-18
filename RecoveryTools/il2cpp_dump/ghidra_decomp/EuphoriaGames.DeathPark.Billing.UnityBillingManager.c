// Ghidra 11.4.2 decompilation of IL2CPP class EuphoriaGames.DeathPark.Billing.UnityBillingManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$get_Products  @ VA 0xEBC4C4 (file offset 0xEB84C4)
// il2cpp signature: UnityEngine_Purchasing_Product_array* EuphoriaGames_DeathPark_Billing_UnityBillingManager__get_Products (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Purchasing_Product_array *
EuphoriaGames_DeathPark_Billing_UnityBillingManager__get_Products(MethodInfo *method)

{
  System_Collections_ObjectModel_ReadOnlyObservableCollection_Product__o *source;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar1;
  long lVar2;
  long lVar3;
  
  if ((bRam000000000205a769 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Array_Empty<Product>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_ToArray<Product>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    bRam000000000205a769 = 1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  lVar2 = _Method_System_Array_Empty<Product>__;
  lVar3 = *(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
  if (*(char *)(lVar3 + 0x18) != '\0') {
    if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      lVar3 = *(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
    }
    if (*(UnityEngine_Purchasing_StoreController_o **)(lVar3 + 0x10) !=
        (UnityEngine_Purchasing_StoreController_o *)0x0) {
      source = UnityEngine_Purchasing_StoreController__GetProducts
                         (*(UnityEngine_Purchasing_StoreController_o **)(lVar3 + 0x10),
                          (MethodInfo *)0x0);
      pUVar1 = System_Linq_Enumerable__ToArray<__Il2CppFullySharedGenericType>
                         ((System_Collections_Generic_IEnumerable_TSource__o *)source,
                          _Method_System_Linq_Enumerable_ToArray<Product>__);
      return (UnityEngine_Purchasing_Product_array *)pUVar1;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  lVar3 = *(long *)(_Method_System_Array_Empty<Product>__ + 0x38);
  if (lVar3 == 0) {
    func_0x00d58c34(_Method_System_Array_Empty<Product>__);
    lVar3 = *(long *)(lVar2 + 0x38);
  }
  lVar3 = *(long *)(lVar3 + 0x10);
  if ((*(ushort *)(lVar3 + 0x135) & 1) == 0) {
    lVar3 = func_0x00d58bd8();
  }
  if (*(int *)(lVar3 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  lVar2 = *(long *)(*(long *)(lVar2 + 0x38) + 0x10);
  if ((*(ushort *)(lVar2 + 0x135) & 1) == 0) {
    lVar2 = func_0x00d58bd8();
  }
  return (UnityEngine_Purchasing_Product_array *)**(undefined8 **)(lVar2 + 0xb8);
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$get_Purchases  @ VA 0xEBC5D8 (file offset 0xEB85D8)
// il2cpp signature: UnityEngine_Purchasing_Order_array* EuphoriaGames_DeathPark_Billing_UnityBillingManager__get_Purchases (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Purchasing_Order_array *
EuphoriaGames_DeathPark_Billing_UnityBillingManager__get_Purchases(MethodInfo *method)

{
  System_Collections_ObjectModel_ReadOnlyObservableCollection_Order__o *source;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar1;
  long lVar2;
  long lVar3;
  
  if ((bRam000000000205a76a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Array_Empty<Order>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_ToArray<Order>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    bRam000000000205a76a = 1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  lVar2 = _Method_System_Array_Empty<Order>__;
  lVar3 = *(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
  if (*(char *)(lVar3 + 0x19) != '\0') {
    if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      lVar3 = *(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
    }
    if (*(UnityEngine_Purchasing_StoreController_o **)(lVar3 + 0x10) !=
        (UnityEngine_Purchasing_StoreController_o *)0x0) {
      source = UnityEngine_Purchasing_StoreController__GetPurchases
                         (*(UnityEngine_Purchasing_StoreController_o **)(lVar3 + 0x10),
                          (MethodInfo *)0x0);
      pUVar1 = System_Linq_Enumerable__ToArray<__Il2CppFullySharedGenericType>
                         ((System_Collections_Generic_IEnumerable_TSource__o *)source,
                          _Method_System_Linq_Enumerable_ToArray<Order>__);
      return (UnityEngine_Purchasing_Order_array *)pUVar1;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  lVar3 = *(long *)(_Method_System_Array_Empty<Order>__ + 0x38);
  if (lVar3 == 0) {
    func_0x00d58c34(_Method_System_Array_Empty<Order>__);
    lVar3 = *(long *)(lVar2 + 0x38);
  }
  lVar3 = *(long *)(lVar3 + 0x10);
  if ((*(ushort *)(lVar3 + 0x135) & 1) == 0) {
    lVar3 = func_0x00d58bd8();
  }
  if (*(int *)(lVar3 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  lVar2 = *(long *)(*(long *)(lVar2 + 0x38) + 0x10);
  if ((*(ushort *)(lVar2 + 0x135) & 1) == 0) {
    lVar2 = func_0x00d58bd8();
  }
  return (UnityEngine_Purchasing_Order_array *)**(undefined8 **)(lVar2 + 0xb8);
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$Initialize  @ VA 0xEBC6EC (file offset 0xEB86EC)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_Billing_UnityBillingManager__Initialize (System_Collections_Generic_List_ProductDefinition__o* definitions, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager__Initialize
          (System_Collections_Generic_List_ProductDefinition__o *definitions,MethodInfo *method)

{
  System_Object_array *args;
  long lVar1;
  Il2CppObject *pIVar2;
  System_Threading_Tasks_Task_o *pSVar3;
  undefined8 uVar4;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *method_00;
  ulong uVar5;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this;
  int32_t iStack_34;
  
  if ((bRam000000000205a76b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<ProductDefinition>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata(&System_Threading_Tasks_Task_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_12231);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5364);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15380);
    bRam000000000205a76b = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
  }
  __this = (EuphoriaGames_DeathPark_Utils_Logger_o *)
           **(undefined8 **)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
  args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,4);
  if (args == (System_Object_array *)0x0) {
LAB_00ebc934:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if ((_StringLiteral_5364 != (Il2CppObject *)0x0) &&
     (lVar1 = il2cpp_codegen_isinst(_StringLiteral_5364,(((args->obj).klass)->_1).element_class),
     lVar1 == 0)) goto LAB_00ebc938;
  uVar5 = (ulong)(uint)args->max_length;
  if (uVar5 != 0) {
    args->m_Items[0] = _StringLiteral_5364;
    if (_StringLiteral_15380 != (Il2CppObject *)0x0) {
      lVar1 = il2cpp_codegen_isinst(_StringLiteral_15380,(((args->obj).klass)->_1).element_class);
      if (lVar1 == 0) goto LAB_00ebc938;
      uVar5 = args->max_length;
    }
    if ((uVar5 & 0xfffffffe) != 0) {
      args->m_Items[1] = _StringLiteral_15380;
      if (definitions == (System_Collections_Generic_List_ProductDefinition__o *)0x0)
      goto LAB_00ebc934;
      iStack_34 = (definitions->fields)._size;
      pIVar2 = (Il2CppObject *)func_0x00d216f0(uRam0000000002067380,&iStack_34);
      if ((pIVar2 != (Il2CppObject *)0x0) &&
         (lVar1 = il2cpp_codegen_isinst(pIVar2,(((args->obj).klass)->_1).element_class), lVar1 == 0)
         ) {
LAB_00ebc938:
        uVar4 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(uVar4,0);
      }
      uVar5 = args->max_length;
      if (2 < (uint)uVar5) {
        args->m_Items[2] = pIVar2;
        if (_StringLiteral_12231 != (Il2CppObject *)0x0) {
          lVar1 = il2cpp_codegen_isinst
                            (_StringLiteral_12231,(((args->obj).klass)->_1).element_class);
          if (lVar1 == 0) goto LAB_00ebc938;
          uVar5 = args->max_length;
        }
        if ((uVar5 & 0xfffffffc) != 0) {
          args->m_Items[3] = _StringLiteral_12231;
          if (__this != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
            EuphoriaGames_DeathPark_Utils_Logger__Trace(__this,args,(MethodInfo *)0x0);
            if (*(char *)(*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo +
                                   0xb8) + 0x18) == '\0') {
              method_00 = extraout_x1_00;
              if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) ==
                  0) {
                il2cpp_codegen_runtime_class_init();
                method_00 = extraout_x1_01;
              }
              pSVar3 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__InitializeInternal
                                 (definitions,method_00);
            }
            else {
              if (*(int *)(_System_Threading_Tasks_Task_TypeInfo + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              if (cRam000000000205a79a == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&System_Threading_Tasks_Task_TypeInfo);
                cRam000000000205a79a = '\x01';
              }
              if (*(int *)(_System_Threading_Tasks_Task_TypeInfo + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              pSVar3 = *(System_Threading_Tasks_Task_o **)
                        (*(long *)(_System_Threading_Tasks_Task_TypeInfo + 0xb8) + 0x30);
            }
            return pSVar3;
          }
          goto LAB_00ebc934;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_index_out_of_range_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$InitializeInternal  @ VA 0xEBC944 (file offset 0xEB8944)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_Billing_UnityBillingManager__InitializeInternal (System_Collections_Generic_List_ProductDefinition__o* definitions, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager__InitializeInternal
          (System_Collections_Generic_List_ProductDefinition__o *definitions,MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  MethodInfo *extraout_x1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_68;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  System_Action_o *pSStack_40;
  System_Threading_Tasks_Task_TResult__o *pSStack_38;
  System_Collections_Generic_List_ProductDefinition__o *pSStack_30;
  undefined8 uStack_28;
  
  if ((bRam000000000205a76c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<UnityBillingManager_<InitializeInternal>d__18>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a76c = 1;
    method = extraout_x1;
  }
  uStack_28 = 0;
  pSStack_30 = (System_Collections_Generic_List_ProductDefinition__o *)0x0;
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
  pSStack_30 = definitions;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)((ulong)&UStack_50 | 8),
             &UStack_50,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<UnityBillingManager_<InitializeInternal>d__18>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_50 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$RegisterLoggingFormatters  @ VA 0xEBCA00 (file offset 0xEB8A00)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__RegisterLoggingFormatters (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager__RegisterLoggingFormatters
               (MethodInfo *method)

{
  System_Func_T__string__o *pSVar1;
  
  if ((bRam000000000205a76d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ba0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ba8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7bf0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Logger_RegisterFormatter<Order>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Logger_RegisterFormatter<Orders>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Logger_RegisterFormatter<Product>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf530);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_<RegisterLoggingFormatters>b__19_0__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_<RegisterLoggingFormatters>b__19_1__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_<RegisterLoggingFormatters>b__19_2__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo);
    bRam000000000205a76d = 1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pSVar1 = *(System_Func_T__string__o **)
            (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xb8) + 8
            );
  if (pSVar1 == (System_Func_T__string__o *)0x0) {
    if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pSVar1 = (System_Func_T__string__o *)il2cpp_codegen_object_new(_DAT_01ed7bf0);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_T__string__o **)
     (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xb8) + 8) =
         pSVar1;
  }
  if (*(int *)(_DAT_01edf530 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  EuphoriaGames_DeathPark_Utils_Logger__RegisterFormatter<__Il2CppFullySharedGenericType>
            (pSVar1,_Method_EuphoriaGames_DeathPark_Utils_Logger_RegisterFormatter<Product>__);
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pSVar1 = *(System_Func_T__string__o **)
            (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xb8) +
            0x18);
  if (pSVar1 == (System_Func_T__string__o *)0x0) {
    if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pSVar1 = (System_Func_T__string__o *)il2cpp_codegen_object_new(_DAT_01ed7ba0);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_T__string__o **)
     (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xb8) + 0x18) =
         pSVar1;
  }
  if (*(int *)(_DAT_01edf530 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  EuphoriaGames_DeathPark_Utils_Logger__RegisterFormatter<__Il2CppFullySharedGenericType>
            (pSVar1,_Method_EuphoriaGames_DeathPark_Utils_Logger_RegisterFormatter<Order>__);
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pSVar1 = *(System_Func_T__string__o **)
            (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xb8) +
            0x20);
  if (pSVar1 == (System_Func_T__string__o *)0x0) {
    if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pSVar1 = (System_Func_T__string__o *)il2cpp_codegen_object_new(_DAT_01ed7ba8);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_T__string__o **)
     (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xb8) + 0x20) =
         pSVar1;
  }
  if (*(int *)(_DAT_01edf530 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  EuphoriaGames_DeathPark_Utils_Logger__RegisterFormatter<__Il2CppFullySharedGenericType>
            (pSVar1,_Method_EuphoriaGames_DeathPark_Utils_Logger_RegisterFormatter<Orders>__);
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$ConnectAsync  @ VA 0xEBCC7C (file offset 0xEB8C7C)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_Billing_UnityBillingManager__ConnectAsync (int32_t timeoutMs, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager__ConnectAsync
          (int32_t timeoutMs,MethodInfo *method)

{
  EuphoriaGames_DeathPark_Utils_Promise_o *pEVar1;
  long lVar2;
  UnityEngine_Purchasing_StoreController_o *__this;
  System_Threading_Tasks_Task_o *pSVar3;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a76e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0550);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    bRam000000000205a76e = 1;
    method = extraout_x1;
  }
  pEVar1 = (EuphoriaGames_DeathPark_Utils_Promise_o *)
           il2cpp_codegen_object_new(_DAT_01ee0550,method);
  EuphoriaGames_DeathPark_Utils_Promise___ctor(pEVar1,(MethodInfo *)0x0);
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  lVar2 = _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo;
  *(EuphoriaGames_DeathPark_Utils_Promise_o **)
   (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x20) = pEVar1
  ;
  if (0 < timeoutMs) {
    if (*(int *)(lVar2 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      pEVar1 = *(EuphoriaGames_DeathPark_Utils_Promise_o **)
                (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
                0x20);
    }
    if (pEVar1 == (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) goto LAB_00ebcd78;
    EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout(pEVar1,timeoutMs,(MethodInfo *)0x0)
    ;
    lVar2 = _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo;
  }
  if (*(int *)(lVar2 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    lVar2 = _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo;
  }
  __this = *(UnityEngine_Purchasing_StoreController_o **)(*(long *)(lVar2 + 0xb8) + 0x10);
  if (__this != (UnityEngine_Purchasing_StoreController_o *)0x0) {
    UnityEngine_Purchasing_StoreController__Connect(__this,(MethodInfo *)0x0);
    pEVar1 = *(EuphoriaGames_DeathPark_Utils_Promise_o **)
              (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
              0x20);
    if (pEVar1 != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
      pSVar3 = EuphoriaGames_DeathPark_Utils_Promise__get_Task(pEVar1,(MethodInfo *)0x0);
      return pSVar3;
    }
  }
LAB_00ebcd78:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$FetchProductsAsync  @ VA 0xEBCD7C (file offset 0xEB8D7C)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_Billing_UnityBillingManager__FetchProductsAsync (System_Collections_Generic_List_ProductDefinition__o* definitions, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager__FetchProductsAsync
          (System_Collections_Generic_List_ProductDefinition__o *definitions,MethodInfo *method)

{
  EuphoriaGames_DeathPark_Utils_Promise_o *pEVar1;
  UnityEngine_Purchasing_StoreController_o *__this;
  System_Threading_Tasks_Task_o *pSVar2;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a76f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0550);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    bRam000000000205a76f = 1;
    method = extraout_x1;
  }
  pEVar1 = (EuphoriaGames_DeathPark_Utils_Promise_o *)
           il2cpp_codegen_object_new(_DAT_01ee0550,method);
  EuphoriaGames_DeathPark_Utils_Promise___ctor(pEVar1,(MethodInfo *)0x0);
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this = *(UnityEngine_Purchasing_StoreController_o **)
            (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x10)
  ;
  *(EuphoriaGames_DeathPark_Utils_Promise_o **)
   (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x28) = pEVar1
  ;
  if (__this != (UnityEngine_Purchasing_StoreController_o *)0x0) {
    UnityEngine_Purchasing_StoreController__FetchProducts
              (__this,definitions,(UnityEngine_Purchasing_IRetryPolicy_o *)0x0,(MethodInfo *)0x0);
    pEVar1 = *(EuphoriaGames_DeathPark_Utils_Promise_o **)
              (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
              0x28);
    if (pEVar1 != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
      pSVar2 = EuphoriaGames_DeathPark_Utils_Promise__get_Task(pEVar1,(MethodInfo *)0x0);
      return pSVar2;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$FetchPurchasesBestEffort  @ VA 0xEBCE38 (file offset 0xEB8E38)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_Billing_UnityBillingManager__FetchPurchasesBestEffort (System_String_o* caller, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager__FetchPurchasesBestEffort
          (System_String_o *caller,MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  MethodInfo *extraout_x1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_68;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  System_Action_o *pSStack_40;
  System_Threading_Tasks_Task_TResult__o *pSStack_38;
  System_String_o *pSStack_30;
  undefined8 uStack_28;
  
  if ((bRam000000000205a770 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<UnityBillingManager_<FetchPurchasesBestEffort>d__22>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a770 = 1;
    method = extraout_x1;
  }
  uStack_28 = 0;
  pSStack_30 = (System_String_o *)0x0;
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
  pSStack_30 = caller;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)((ulong)&UStack_50 | 8),
             &UStack_50,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<UnityBillingManager_<FetchPurchasesBestEffort>d__22>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_50 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$FetchPurchasesAsync  @ VA 0xEBCEF4 (file offset 0xEB8EF4)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_Billing_UnityBillingManager__FetchPurchasesAsync (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager__FetchPurchasesAsync(MethodInfo *method)

{
  EuphoriaGames_DeathPark_Utils_Promise_o *pEVar1;
  UnityEngine_Purchasing_StoreController_o *__this;
  System_Threading_Tasks_Task_o *pSVar2;
  
  if ((bRam000000000205a771 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0550);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    bRam000000000205a771 = 1;
  }
  pEVar1 = (EuphoriaGames_DeathPark_Utils_Promise_o *)il2cpp_codegen_object_new(_DAT_01ee0550);
  EuphoriaGames_DeathPark_Utils_Promise___ctor(pEVar1,(MethodInfo *)0x0);
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this = *(UnityEngine_Purchasing_StoreController_o **)
            (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x10)
  ;
  *(EuphoriaGames_DeathPark_Utils_Promise_o **)
   (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x30) = pEVar1
  ;
  if (__this != (UnityEngine_Purchasing_StoreController_o *)0x0) {
    UnityEngine_Purchasing_StoreController__FetchPurchases(__this,(MethodInfo *)0x0);
    pEVar1 = *(EuphoriaGames_DeathPark_Utils_Promise_o **)
              (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
              0x30);
    if (pEVar1 != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
      pSVar2 = EuphoriaGames_DeathPark_Utils_Promise__get_Task(pEVar1,(MethodInfo *)0x0);
      return pSVar2;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$HasPurchase  @ VA 0xEBCF9C (file offset 0xEB8F9C)
// il2cpp signature: bool EuphoriaGames_DeathPark_Billing_UnityBillingManager__HasPurchase (System_String_o* storeId, const MethodInfo* method);

/* WARNING: Removing unreachable block (ram,0x00ebd3d4) */
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Billing_UnityBillingManager__HasPurchase
               (System_String_o *storeId,MethodInfo *method)

{
  byte bVar1;
  ushort uVar2;
  bool bVar3;
  MethodInfo *method_00;
  UnityEngine_Purchasing_Order_array *pUVar4;
  VirtualInvokeData *pVVar5;
  long *plVar6;
  undefined8 *puVar7;
  MethodInfo *extraout_x1;
  ulong uVar8;
  UnityEngine_Purchasing_Order_o *pUVar9;
  UnityEngine_Purchasing_ICart_c *pUVar10;
  long lVar11;
  int32_t *piVar12;
  int *piVar13;
  UnityEngine_Purchasing_ICart_o *pUVar14;
  bool bVar15;
  ulong uVar16;
  uint uVar17;
  
  if ((bRam000000000205a772 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc740);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede010);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8378);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8598);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede2e0);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    bRam000000000205a772 = 1;
    method = extraout_x1;
  }
  method_00 = _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo;
  if (*(int *)((long)&_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo[2].parameters +
              4) == 0) {
    method_00 = (MethodInfo *)
                il2cpp_codegen_runtime_class_init
                          (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
  }
  pUVar4 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__get_Purchases(method_00);
  if (pUVar4 == (UnityEngine_Purchasing_Order_array *)0x0) {
LAB_00ebd3d0:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if (0 < (int)pUVar4->max_length) {
    bVar15 = false;
    uVar16 = 0;
    uVar8 = pUVar4->max_length & 0xffffffff;
    do {
      if (uVar8 <= uVar16) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pUVar9 = pUVar4->m_Items[uVar16];
      if (pUVar9 != (UnityEngine_Purchasing_Order_o *)0x0) {
        bVar1 = (_DAT_01edc740->_2).naturalAligment;
        if ((bVar1 <= (pUVar9->klass->_2).naturalAligment) &&
           ((pUVar9->klass->_2).typeHierarchy[(ulong)bVar1 - 1] == _DAT_01edc740)) {
          pUVar14 = (pUVar9->fields)._CartOrdered_k__BackingField;
          if (pUVar14 == (UnityEngine_Purchasing_ICart_o *)0x0) goto LAB_00ebd3d0;
          pUVar10 = pUVar14->klass;
          uVar2._0_1_ = (pUVar10->_2).rank;
          uVar2._1_1_ = (pUVar10->_2).minimumAlignment;
          uVar8 = (ulong)uVar2;
          if (uVar8 != 0) {
            piVar12 = &((pUVar10->_1).interfaceOffsets)->offset;
            do {
              if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2))->interfaceType ==
                  _DAT_01ede010) {
                pVVar5 = pUVar10->vtable + *piVar12;
                goto LAB_00ebd11c;
              }
              uVar8 = uVar8 - 1;
              piVar12 = piVar12 + 4;
            } while (uVar8 != 0);
          }
          pVVar5 = (VirtualInvokeData *)
                   il2cpp_codegen_get_interface_invoke_data(pUVar14,_DAT_01ede010,0);
LAB_00ebd11c:
          plVar6 = (long *)(*pVVar5->methodPtr)(pUVar14,pVVar5->method);
          if (plVar6 == (long *)0x0) goto LAB_00ebd3d0;
          lVar11 = *plVar6;
          uVar8 = (ulong)*(ushort *)(lVar11 + 0x12e);
          if (uVar8 != 0) {
            piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
            do {
              if (*(long *)(piVar13 + -2) == _DAT_01ed8378) {
                puVar7 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
                goto LAB_00ebd184;
              }
              uVar8 = uVar8 - 1;
              piVar13 = piVar13 + 4;
            } while (uVar8 != 0);
          }
          puVar7 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar6,_DAT_01ed8378,0);
LAB_00ebd184:
          plVar6 = (long *)(*(code *)*puVar7)(plVar6,puVar7[1]);
          do {
            if (plVar6 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_null_reference_exception();
            }
            lVar11 = *plVar6;
            uVar8 = (ulong)*(ushort *)(lVar11 + 0x12e);
            if (uVar8 != 0) {
              piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
              do {
                if (*(long *)(piVar13 + -2) == _DAT_01ede2e0) {
                  puVar7 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
                  goto LAB_00ebd1ec;
                }
                uVar8 = uVar8 - 1;
                piVar13 = piVar13 + 4;
              } while (uVar8 != 0);
            }
            puVar7 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar6,_DAT_01ede2e0,0);
LAB_00ebd1ec:
            uVar8 = (*(code *)*puVar7)(plVar6,puVar7[1]);
            if ((uVar8 & 1) == 0) {
              uVar17 = 4;
              goto LAB_00ebd2ac;
            }
            if (plVar6 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_null_reference_exception();
            }
            lVar11 = *plVar6;
            uVar8 = (ulong)*(ushort *)(lVar11 + 0x12e);
            if (uVar8 != 0) {
              piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
              do {
                if (*(long *)(piVar13 + -2) == _DAT_01ed8598) {
                  puVar7 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
                  goto LAB_00ebd250;
                }
                uVar8 = uVar8 - 1;
                piVar13 = piVar13 + 4;
              } while (uVar8 != 0);
            }
            puVar7 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar6,_DAT_01ed8598,0);
LAB_00ebd250:
            lVar11 = (*(code *)*puVar7)(plVar6,puVar7[1]);
            if (lVar11 == 0) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_null_reference_exception();
            }
            if (*(long *)(lVar11 + 0x10) == 0) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_null_reference_exception();
            }
            lVar11 = *(long *)(*(long *)(lVar11 + 0x10) + 0x10);
            if (lVar11 == 0) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_null_reference_exception();
            }
            bVar3 = System_String__op_Equality
                              (*(System_String_o **)(lVar11 + 0x10),storeId,(MethodInfo *)0x0);
          } while (!bVar3);
          bVar15 = true;
          uVar17 = 7;
LAB_00ebd2ac:
          if (plVar6 != (long *)0x0) {
            lVar11 = *plVar6;
            uVar8 = (ulong)*(ushort *)(lVar11 + 0x12e);
            if (uVar8 != 0) {
              piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
              do {
                if (*(long *)(piVar13 + -2) == _DAT_01ede240) {
                  puVar7 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
                  goto LAB_00ebd30c;
                }
                uVar8 = uVar8 - 1;
                piVar13 = piVar13 + 4;
              } while (uVar8 != 0);
            }
            puVar7 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar6,_DAT_01ede240,0);
LAB_00ebd30c:
            (*(code *)*puVar7)(plVar6,puVar7[1]);
          }
          if ((uVar17 | 4) != 4) {
            return bVar15;
          }
        }
      }
      uVar17 = (uint)pUVar4->max_length;
      uVar8 = (ulong)uVar17;
      uVar16 = uVar16 + 1;
    } while ((long)uVar16 < (long)(int)uVar17);
  }
  return false;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$HasProduct  @ VA 0xEBD3F4 (file offset 0xEB93F4)
// il2cpp signature: bool EuphoriaGames_DeathPark_Billing_UnityBillingManager__HasProduct (System_String_o* storeId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Billing_UnityBillingManager__HasProduct
               (System_String_o *storeId,MethodInfo *method)

{
  UnityEngine_Purchasing_Product_o *pUVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  
  if ((bRam000000000205a773 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    bRam000000000205a773 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  pUVar1 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__FindProduct(storeId,method);
  if (pUVar1 != (UnityEngine_Purchasing_Product_o *)0x0) {
    pUVar1 = (UnityEngine_Purchasing_Product_o *)
             (ulong)((pUVar1->fields)._availableToPurchase_k__BackingField != false);
  }
  return SUB81(pUVar1,0);
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$FindProduct  @ VA 0xEBD45C (file offset 0xEB945C)
// il2cpp signature: UnityEngine_Purchasing_Product_o* EuphoriaGames_DeathPark_Billing_UnityBillingManager__FindProduct (System_String_o* storeId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Purchasing_Product_o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager__FindProduct
          (System_String_o *storeId,MethodInfo *method)

{
  uint uVar1;
  bool bVar2;
  MethodInfo *method_00;
  UnityEngine_Purchasing_Product_array *pUVar3;
  MethodInfo *extraout_x1;
  UnityEngine_Purchasing_ProductDefinition_o *pUVar4;
  UnityEngine_Purchasing_Product_o *pUVar5;
  long lVar6;
  
  if ((bRam000000000205a77b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    bRam000000000205a77b = 1;
    method = extraout_x1;
  }
  method_00 = _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo;
  if (*(int *)((long)&_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo[2].parameters +
              4) == 0) {
    method_00 = (MethodInfo *)
                il2cpp_codegen_runtime_class_init
                          (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
  }
  pUVar3 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__get_Products(method_00);
  if (pUVar3 == (UnityEngine_Purchasing_Product_array *)0x0) {
LAB_00ebd518:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  uVar1 = (uint)pUVar3->max_length;
  if (0 < (int)uVar1) {
    lVar6 = 0;
    do {
      if (uVar1 <= (uint)lVar6) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pUVar5 = pUVar3->m_Items[lVar6];
      if ((pUVar5 == (UnityEngine_Purchasing_Product_o *)0x0) ||
         (pUVar4 = (pUVar5->fields)._definition_k__BackingField,
         pUVar4 == (UnityEngine_Purchasing_ProductDefinition_o *)0x0)) goto LAB_00ebd518;
      bVar2 = System_String__op_Equality
                        ((pUVar4->fields)._id_k__BackingField,storeId,(MethodInfo *)0x0);
      if (bVar2) {
        return pUVar5;
      }
      uVar1 = (uint)pUVar3->max_length;
      lVar6 = lVar6 + 1;
    } while ((int)lVar6 < (int)uVar1);
  }
  return (UnityEngine_Purchasing_Product_o *)0x0;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$GetPriceString  @ VA 0xEBD520 (file offset 0xEB9520)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Billing_UnityBillingManager__GetPriceString (System_String_o* storeId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager__GetPriceString
          (System_String_o *storeId,MethodInfo *method)

{
  UnityEngine_Purchasing_Product_o *pUVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  UnityEngine_Purchasing_ProductMetadata_o *pUVar2;
  
  if ((bRam000000000205a774 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    bRam000000000205a774 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  pUVar1 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__FindProduct(storeId,method);
  if (pUVar1 != (UnityEngine_Purchasing_Product_o *)0x0) {
    pUVar2 = (pUVar1->fields)._metadata_k__BackingField;
    if (pUVar2 == (UnityEngine_Purchasing_ProductMetadata_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pUVar1 = (UnityEngine_Purchasing_Product_o *)
             (pUVar2->fields)._localizedPriceString_k__BackingField;
  }
  return (System_String_o *)pUVar1;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$GetCurrencyCode  @ VA 0xEBD58C (file offset 0xEB958C)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Billing_UnityBillingManager__GetCurrencyCode (System_String_o* storeId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager__GetCurrencyCode
          (System_String_o *storeId,MethodInfo *method)

{
  UnityEngine_Purchasing_Product_o *pUVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  UnityEngine_Purchasing_ProductMetadata_o *pUVar2;
  
  if ((bRam000000000205a775 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    bRam000000000205a775 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  pUVar1 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__FindProduct(storeId,method);
  if (pUVar1 != (UnityEngine_Purchasing_Product_o *)0x0) {
    pUVar2 = (pUVar1->fields)._metadata_k__BackingField;
    if (pUVar2 == (UnityEngine_Purchasing_ProductMetadata_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pUVar1 = (UnityEngine_Purchasing_Product_o *)(pUVar2->fields)._isoCurrencyCode_k__BackingField;
  }
  return (System_String_o *)pUVar1;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$GetPriceDecimal  @ VA 0xEBD5F8 (file offset 0xEB95F8)
// il2cpp signature: System_Nullable_Decimal__o EuphoriaGames_DeathPark_Billing_UnityBillingManager__GetPriceDecimal (System_String_o* storeId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager__GetPriceDecimal
               (System_Nullable_Decimal__o *__return_storage_ptr__,System_String_o *storeId,
               MethodInfo *method)

{
  long lVar1;
  UnityEngine_Purchasing_Product_o *pUVar2;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  UnityEngine_Purchasing_ProductMetadata_o *pUVar3;
  undefined8 uStack_50;
  undefined8 uStack_48;
  long lStack_38;
  
  lVar1 = tpidr_el0;
  lStack_38 = *(long *)(lVar1 + 0x28);
  if ((bRam000000000205a776 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Nullable<Decimal>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    bRam000000000205a776 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  pUVar2 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__FindProduct(storeId,method);
  if (pUVar2 == (UnityEngine_Purchasing_Product_o *)0x0) {
    if (*(long *)(lVar1 + 0x28) == lStack_38) {
      (__return_storage_ptr__->fields).hasValue = false;
      *(undefined3 *)&(__return_storage_ptr__->fields).field_0x1 = 0;
      (__return_storage_ptr__->fields).value.fields.flags = 0;
      (__return_storage_ptr__->fields).value.fields.hi = 0;
      (__return_storage_ptr__->fields).value.fields.lo = 0;
      *(undefined8 *)&(__return_storage_ptr__->fields).value.fields.mid = 0;
      return;
    }
  }
  else {
    pUVar3 = (pUVar2->fields)._metadata_k__BackingField;
    if (pUVar3 == (UnityEngine_Purchasing_ProductMetadata_o *)0x0) {
      if (*(long *)(lVar1 + 0x28) == lStack_38) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
    }
    else {
      uStack_48._0_4_ = (pUVar3->fields)._localizedPrice_k__BackingField.fields.lo;
      uStack_48._4_4_ = (pUVar3->fields)._localizedPrice_k__BackingField.fields.mid;
      uStack_50._0_4_ = (pUVar3->fields)._localizedPrice_k__BackingField.fields.flags;
      uStack_50._4_4_ = (pUVar3->fields)._localizedPrice_k__BackingField.fields.hi;
      (__return_storage_ptr__->fields).hasValue = false;
      *(undefined3 *)&(__return_storage_ptr__->fields).field_0x1 = 0;
      (__return_storage_ptr__->fields).value.fields.flags = 0;
      (__return_storage_ptr__->fields).value.fields.hi = 0;
      (__return_storage_ptr__->fields).value.fields.lo = 0;
      *(undefined8 *)&(__return_storage_ptr__->fields).value.fields.mid = 0;
      System_Nullable<__Il2CppFullySharedGenericStructType>___ctor
                (__return_storage_ptr__,&uStack_50,_Method_System_Nullable<Decimal>__ctor__);
      if (*(long *)(lVar1 + 0x28) == lStack_38) {
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$PurchaseProduct  @ VA 0xEBD6F4 (file offset 0xEB96F4)
// il2cpp signature: System_Threading_Tasks_Task_PendingOrder__o* EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct (System_String_o* storeId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_PendingOrder__o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct
          (System_String_o *storeId,MethodInfo *method)

{
  System_Threading_Tasks_Task_PendingOrder__o *pSVar1;
  MethodInfo *extraout_x1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_78;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_60;
  System_Action_o *pSStack_50;
  System_Threading_Tasks_Task_TResult__o *pSStack_48;
  System_String_o *pSStack_40;
  undefined8 uStack_38;
  
  if ((bRam000000000205a777 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_Create__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_Start<UnityBillingManager_<PurchaseProduct>d__29>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_get_Task__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6108);
    bRam000000000205a777 = 1;
    method = extraout_x1;
  }
  uStack_38 = 0;
  pSStack_40 = (System_String_o *)0x0;
  UStack_60.monitor = (void *)0x0;
  UStack_60.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_48 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_50 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01ed6108 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ed6108,method);
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Create
            (&SStack_78,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_Create__);
  pSStack_48 = SStack_78.fields.m_task;
  pSStack_50 = SStack_78.fields.m_coreState.fields.m_defaultContextAction;
  UStack_60.monitor = SStack_78.fields.m_coreState.fields.m_stateMachine;
  UStack_60.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_60.klass._4_4_,0xffffffff);
  pSStack_40 = storeId;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             ((ulong)&UStack_60 | 8),&UStack_60,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_Start<UnityBillingManager_<PurchaseProduct>d__29>__
            );
  pSVar1 = (System_Threading_Tasks_Task_PendingOrder__o *)
           System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                      ((ulong)&UStack_60 | 8),
                      _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_get_Task__
                     );
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$PurchaseProduct  @ VA 0xEBD7E0 (file offset 0xEB97E0)
// il2cpp signature: System_Threading_Tasks_Task_PendingOrder__o* EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct (UnityEngine_Purchasing_Product_o* product, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_PendingOrder__o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct
          (UnityEngine_Purchasing_Product_o *product,MethodInfo *method)

{
  System_Threading_Tasks_Task_PendingOrder__o *pSVar1;
  MethodInfo *extraout_x1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_88;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_70;
  System_Action_o *pSStack_60;
  System_Threading_Tasks_Task_TResult__o *pSStack_58;
  UnityEngine_Purchasing_Product_o *pUStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  
  if ((bRam000000000205a778 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_Create__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_Start<UnityBillingManager_<PurchaseProduct>d__30>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_get_Task__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6108);
    bRam000000000205a778 = 1;
    method = extraout_x1;
  }
  uStack_40 = 0;
  uStack_48 = 0;
  pUStack_50 = (UnityEngine_Purchasing_Product_o *)0x0;
  UStack_70.monitor = (void *)0x0;
  UStack_70.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_58 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_60 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01ed6108 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ed6108,method);
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Create
            (&SStack_88,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_Create__);
  pSStack_58 = SStack_88.fields.m_task;
  pSStack_60 = SStack_88.fields.m_coreState.fields.m_defaultContextAction;
  UStack_70.monitor = SStack_88.fields.m_coreState.fields.m_stateMachine;
  UStack_70.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_70.klass._4_4_,0xffffffff);
  pUStack_50 = product;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             ((ulong)&UStack_70 | 8),&UStack_70,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_Start<UnityBillingManager_<PurchaseProduct>d__30>__
            );
  pSVar1 = (System_Threading_Tasks_Task_PendingOrder__o *)
           System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                      ((ulong)&UStack_70 | 8),
                      _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_get_Task__
                     );
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$ConfirmPurchase  @ VA 0xEBD8D0 (file offset 0xEB98D0)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_Billing_UnityBillingManager__ConfirmPurchase (UnityEngine_Purchasing_PendingOrder_o* order, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager__ConfirmPurchase
          (UnityEngine_Purchasing_PendingOrder_o *order,MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  MethodInfo *extraout_x1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_68;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  System_Action_o *pSStack_40;
  System_Threading_Tasks_Task_TResult__o *pSStack_38;
  UnityEngine_Purchasing_PendingOrder_o *pUStack_30;
  undefined8 uStack_28;
  
  if ((bRam000000000205a779 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<UnityBillingManager_<ConfirmPurchase>d__31>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a779 = 1;
    method = extraout_x1;
  }
  uStack_28 = 0;
  pUStack_30 = (UnityEngine_Purchasing_PendingOrder_o *)0x0;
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
  pUStack_30 = order;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)((ulong)&UStack_50 | 8),
             &UStack_50,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<UnityBillingManager_<ConfirmPurchase>d__31>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_50 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$RestorePurchases  @ VA 0xEBD98C (file offset 0xEB998C)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_Billing_UnityBillingManager__RestorePurchases (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager__RestorePurchases(MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_68;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  System_Action_o *pSStack_40;
  System_Threading_Tasks_Task_TResult__o *pSStack_38;
  undefined8 uStack_30;
  undefined8 uStack_28;
  
  if ((bRam000000000205a77a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<UnityBillingManager_<RestorePurchases>d__32>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a77a = 1;
  }
  uStack_28 = 0;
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
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<UnityBillingManager_<RestorePurchases>d__32>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_50 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$OnStoreConnected  @ VA 0xEBDA44 (file offset 0xEB9A44)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnStoreConnected (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnStoreConnected(MethodInfo *method)

{
  System_Object_array *args;
  long lVar1;
  EuphoriaGames_DeathPark_Utils_Promise_o *__this;
  undefined8 uVar2;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this_00;
  
  if ((bRam000000000205a77c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7051);
    bRam000000000205a77c = 1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
              **(undefined8 **)
                (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
  args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,1);
  if (args != (System_Object_array *)0x0) {
    if ((_StringLiteral_7051 != (Il2CppObject *)0x0) &&
       (lVar1 = il2cpp_codegen_isinst(_StringLiteral_7051,(((args->obj).klass)->_1).element_class),
       lVar1 == 0)) {
      uVar2 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar2,0);
    }
    if ((int)args->max_length == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    args->m_Items[0] = _StringLiteral_7051;
    if (__this_00 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
      EuphoriaGames_DeathPark_Utils_Logger__Trace(__this_00,args,(MethodInfo *)0x0);
      __this = *(EuphoriaGames_DeathPark_Utils_Promise_o **)
                (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
                0x20);
      *(undefined1 *)
       (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x1b) = 1;
      if (__this != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
        EuphoriaGames_DeathPark_Utils_Promise__TryResolve(__this,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$OnStoreDisconnected  @ VA 0xEBDB4C (file offset 0xEB9B4C)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnStoreDisconnected (UnityEngine_Purchasing_StoreConnectionFailureDescription_o* failure, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnStoreDisconnected
               (UnityEngine_Purchasing_StoreConnectionFailureDescription_o *failure,
               MethodInfo *method)

{
  System_Object_array *args;
  long lVar1;
  System_Exception_o *__this;
  undefined8 uVar2;
  MethodInfo *extraout_x1;
  ulong uVar3;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this_00;
  EuphoriaGames_DeathPark_Utils_Promise_o *__this_01;
  System_String_o *pSVar4;
  
  if ((bRam000000000205a77d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5e0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7052);
    bRam000000000205a77d = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
  }
  __this_00 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
              **(undefined8 **)
                (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
  args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
  if (args == (System_Object_array *)0x0) goto LAB_00ebdca8;
  if ((_StringLiteral_7052 != (Il2CppObject *)0x0) &&
     (lVar1 = il2cpp_codegen_isinst(_StringLiteral_7052,(((args->obj).klass)->_1).element_class),
     lVar1 == 0)) {
LAB_00ebdcb0:
    uVar2 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception(uVar2,0);
  }
  uVar3 = (ulong)(uint)args->max_length;
  if (uVar3 != 0) {
    args->m_Items[0] = _StringLiteral_7052;
    if (failure != (UnityEngine_Purchasing_StoreConnectionFailureDescription_o *)0x0) {
      pSVar4 = (failure->fields).message;
      if (pSVar4 != (System_String_o *)0x0) {
        lVar1 = il2cpp_codegen_isinst(pSVar4,(((args->obj).klass)->_1).element_class);
        if (lVar1 == 0) goto LAB_00ebdcb0;
        uVar3 = args->max_length;
      }
      if ((uVar3 & 0xfffffffe) == 0) goto LAB_00ebdcac;
      args->m_Items[1] = (Il2CppObject *)pSVar4;
      if (__this_00 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
        EuphoriaGames_DeathPark_Utils_Logger__Error(__this_00,args,(MethodInfo *)0x0);
        uVar2 = _DAT_01edd5e0;
        pSVar4 = (failure->fields).message;
        __this_01 = *(EuphoriaGames_DeathPark_Utils_Promise_o **)
                     (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8
                               ) + 0x20);
        *(undefined1 *)
         (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x1b) =
             0;
        __this = (System_Exception_o *)il2cpp_codegen_object_new(uVar2);
        System_Exception___ctor(__this,pSVar4,(MethodInfo *)0x0);
        if (__this_01 != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
          EuphoriaGames_DeathPark_Utils_Promise__TryReject(__this_01,__this,(MethodInfo *)0x0);
          return;
        }
      }
    }
LAB_00ebdca8:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
LAB_00ebdcac:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_index_out_of_range_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$OnProductsFetched  @ VA 0xEBDCBC (file offset 0xEB9CBC)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnProductsFetched (System_Collections_Generic_List_Product__o* products, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnProductsFetched
               (System_Collections_Generic_List_Product__o *products,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  bool bVar3;
  System_Object_array *pSVar4;
  long lVar5;
  Il2CppObject *pIVar6;
  long lVar7;
  long lVar8;
  undefined8 uVar9;
  EuphoriaGames_DeathPark_Utils_Promise_o *__this;
  MethodInfo *extraout_x1;
  uint uVar10;
  System_Collections_Generic_List_Enumerator_T__o *__return_storage_ptr__;
  ulong uVar11;
  EuphoriaGames_DeathPark_Utils_Logger_o *pEVar12;
  System_Collections_Generic_List_T__o *pSStack_98;
  System_Collections_Generic_List_T__c *pSStack_90;
  Il2CppType *pIStack_88;
  undefined1 auStack_80 [32];
  undefined4 uStack_58;
  undefined4 uStack_54;
  
  if ((bRam000000000205a77e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Product>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Product>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Product>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Product>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Product>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14155);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7039);
    bRam000000000205a77e = 1;
    method = extraout_x1;
  }
  auStack_80._8_8_ = (System_Collections_Generic_List_T__c *)0x0;
  auStack_80._0_8_ = (System_Collections_Generic_List_T__o *)0x0;
  auStack_80._16_8_ = (Il2CppType *)0x0;
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
  }
  pEVar12 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
            **(undefined8 **)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
  pSVar4 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,3);
  if (pSVar4 == (System_Object_array *)0x0) {
LAB_00ebe050:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if ((_StringLiteral_7039 != (Il2CppObject *)0x0) &&
     (lVar5 = il2cpp_codegen_isinst(_StringLiteral_7039,(((pSVar4->obj).klass)->_1).element_class),
     lVar5 == 0)) {
LAB_00ebe058:
    uVar9 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception(uVar9,0);
  }
  if ((int)pSVar4->max_length != 0) {
    pSVar4->m_Items[0] = _StringLiteral_7039;
    if (products == (System_Collections_Generic_List_Product__o *)0x0) goto LAB_00ebe050;
    uStack_58 = (products->fields)._size;
    pIVar6 = (Il2CppObject *)func_0x00d216f0(uRam0000000002067380,&stack0xffffffffffffffa8);
    if ((pIVar6 != (Il2CppObject *)0x0) &&
       (lVar5 = il2cpp_codegen_isinst(pIVar6,(((pSVar4->obj).klass)->_1).element_class), lVar5 == 0)
       ) goto LAB_00ebe058;
    uVar10 = (uint)pSVar4->max_length;
    if ((pSVar4->max_length & 0xfffffffe) != 0) {
      pSVar4->m_Items[1] = pIVar6;
      if (_StringLiteral_14155 != (Il2CppObject *)0x0) {
        lVar5 = il2cpp_codegen_isinst
                          (_StringLiteral_14155,(((pSVar4->obj).klass)->_1).element_class);
        if (lVar5 == 0) goto LAB_00ebe058;
        uVar10 = (uint)pSVar4->max_length;
      }
      if (2 < uVar10) {
        pSVar4->m_Items[2] = _StringLiteral_14155;
        if (pEVar12 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
          EuphoriaGames_DeathPark_Utils_Logger__Log(pEVar12,pSVar4,(MethodInfo *)0x0);
          System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
                    (__return_storage_ptr__,(System_Collections_Generic_List_T__o *)products,
                     (MethodInfo_1017A40 *)&pSStack_98);
          auStack_80._16_8_ = pIStack_88;
          auStack_80._8_8_ = pSStack_90;
          auStack_80._0_8_ = pSStack_98;
          pSStack_98 = (System_Collections_Generic_List_T__o *)0x0;
          pSStack_90 = (System_Collections_Generic_List_T__c *)auStack_80;
          while (bVar3 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                                   ((System_Collections_Generic_List_Enumerator_T__o *)auStack_80,
                                    _Method_System_Collections_Generic_List_Enumerator<Product>_MoveNext__
                                   ),
                lVar5 = _Method_System_Collections_Generic_List_Enumerator<Product>_get_Current__,
                bVar3) {
            lVar7 = *(long *)(
                             _Method_System_Collections_Generic_List_Enumerator<Product>_get_Current__
                             + 0x20);
            uVar2 = *(ushort *)(lVar7 + 0x135);
            lVar8 = lVar7;
            if ((uVar2 & 1) == 0) {
              lVar8 = func_0x00d58bd8();
              lVar7 = *(long *)(lVar5 + 0x20);
              uVar2 = *(ushort *)(lVar7 + 0x135);
            }
            uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar8 + 0xc0) + 0x10) + 0xfc);
            if ((uVar2 & 1) == 0) {
              lVar7 = func_0x00d58bd8();
            }
            uVar9 = il2cpp_codegen_get_instance_field_address
                              (auStack_80,
                               *(long *)(*(long *)(*(long *)(lVar7 + 0xc0) + 8) + 0x80) + 0x60);
            func_0x01d1c5e0(&stack0xffffffffffffffa8,uVar9,uVar1);
            pIVar6 = (Il2CppObject *)CONCAT44(uStack_54,uStack_58);
            if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0)
            {
              il2cpp_codegen_runtime_class_init();
            }
            pEVar12 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
                      **(undefined8 **)
                        (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
            pSVar4 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
            if (pSVar4 == (System_Object_array *)0x0) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_null_reference_exception();
            }
            if ((_StringLiteral_7039 != (Il2CppObject *)0x0) &&
               (lVar5 = il2cpp_codegen_isinst
                                  (_StringLiteral_7039,(((pSVar4->obj).klass)->_1).element_class),
               lVar5 == 0)) {
              uVar9 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_exception(uVar9,0);
            }
            uVar11 = (ulong)(uint)pSVar4->max_length;
            if (uVar11 == 0) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_index_out_of_range_exception();
            }
            pSVar4->m_Items[0] = _StringLiteral_7039;
            if (pIVar6 != (Il2CppObject *)0x0) {
              lVar5 = il2cpp_codegen_isinst(pIVar6,(((pSVar4->obj).klass)->_1).element_class);
              if (lVar5 == 0) {
                uVar9 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
                il2cpp_codegen_raise_exception(uVar9,0);
              }
              uVar11 = pSVar4->max_length;
            }
            if ((uVar11 & 0xfffffffe) == 0) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_index_out_of_range_exception();
            }
            pSVar4->m_Items[1] = pIVar6;
            if (pEVar12 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_null_reference_exception();
            }
            EuphoriaGames_DeathPark_Utils_Logger__Log(pEVar12,pSVar4,(MethodInfo *)0x0);
          }
          System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
                    ((System_Collections_Generic_List_Enumerator_T__o *)auStack_80,
                     _Method_System_Collections_Generic_List_Enumerator<Product>_Dispose__);
          if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          __this = *(EuphoriaGames_DeathPark_Utils_Promise_o **)
                    (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8)
                    + 0x28);
          *(undefined1 *)
           (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x18)
               = 1;
          if (__this != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
            EuphoriaGames_DeathPark_Utils_Promise__TryResolve(__this,(MethodInfo *)0x0);
            return;
          }
        }
        goto LAB_00ebe050;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_index_out_of_range_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$OnProductsFetchFailed  @ VA 0xEBE0CC (file offset 0xEBA0CC)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnProductsFetchFailed (UnityEngine_Purchasing_ProductFetchFailed_o* failure, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnProductsFetchFailed
               (UnityEngine_Purchasing_ProductFetchFailed_o *failure,MethodInfo *method)

{
  System_Object_array *args;
  long lVar1;
  System_Exception_o *__this;
  undefined8 uVar2;
  MethodInfo *extraout_x1;
  ulong uVar3;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this_00;
  EuphoriaGames_DeathPark_Utils_Promise_o *__this_01;
  System_String_o *pSVar4;
  
  if ((bRam000000000205a77f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5e0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7038);
    bRam000000000205a77f = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
  }
  __this_00 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
              **(undefined8 **)
                (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
  args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
  if (args == (System_Object_array *)0x0) goto LAB_00ebe224;
  if ((_StringLiteral_7038 != (Il2CppObject *)0x0) &&
     (lVar1 = il2cpp_codegen_isinst(_StringLiteral_7038,(((args->obj).klass)->_1).element_class),
     lVar1 == 0)) {
LAB_00ebe22c:
    uVar2 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception(uVar2,0);
  }
  uVar3 = (ulong)(uint)args->max_length;
  if (uVar3 != 0) {
    args->m_Items[0] = _StringLiteral_7038;
    if (failure != (UnityEngine_Purchasing_ProductFetchFailed_o *)0x0) {
      pSVar4 = (failure->fields)._FailureReason_k__BackingField;
      if (pSVar4 != (System_String_o *)0x0) {
        lVar1 = il2cpp_codegen_isinst(pSVar4,(((args->obj).klass)->_1).element_class);
        if (lVar1 == 0) goto LAB_00ebe22c;
        uVar3 = args->max_length;
      }
      if ((uVar3 & 0xfffffffe) == 0) goto LAB_00ebe228;
      args->m_Items[1] = (Il2CppObject *)pSVar4;
      if (__this_00 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
        EuphoriaGames_DeathPark_Utils_Logger__Error(__this_00,args,(MethodInfo *)0x0);
        pSVar4 = (failure->fields)._FailureReason_k__BackingField;
        __this_01 = *(EuphoriaGames_DeathPark_Utils_Promise_o **)
                     (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8
                               ) + 0x28);
        __this = (System_Exception_o *)il2cpp_codegen_object_new(_DAT_01edd5e0);
        System_Exception___ctor(__this,pSVar4,(MethodInfo *)0x0);
        if (__this_01 != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
          EuphoriaGames_DeathPark_Utils_Promise__TryReject(__this_01,__this,(MethodInfo *)0x0);
          return;
        }
      }
    }
LAB_00ebe224:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
LAB_00ebe228:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_index_out_of_range_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$OnPurchasesFetched  @ VA 0xEBE238 (file offset 0xEBA238)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnPurchasesFetched (UnityEngine_Purchasing_Orders_o* orders, const MethodInfo* method);

/* WARNING: Removing unreachable block (ram,0x00ebe5d8) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnPurchasesFetched
               (UnityEngine_Purchasing_Orders_o *orders,MethodInfo *method)

{
  ushort uVar1;
  System_Object_array *args;
  long lVar2;
  VirtualInvokeData *pVVar3;
  long *plVar4;
  undefined8 *puVar5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar6;
  UnityEngine_Events_UnityEvent_T0__o *__this;
  EuphoriaGames_DeathPark_Utils_Promise_o *__this_00;
  undefined8 uVar7;
  MethodInfo *extraout_x1;
  MethodInfo_10829C8 *in_x3;
  ulong uVar8;
  System_Collections_Generic_IReadOnlyList_PendingOrder__c *pSVar9;
  int32_t *piVar10;
  int *piVar11;
  System_Collections_Generic_IReadOnlyList_PendingOrder__o *pSVar12;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o arg0;
  
  if ((bRam000000000205a780 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8448);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8690);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede2e0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Events_UnityEvent<PendingOrder>_Invoke__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7049);
    bRam000000000205a780 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
  }
  __this_01 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
              **(undefined8 **)
                (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
  args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
  if (args != (System_Object_array *)0x0) {
    if ((_StringLiteral_7049 != (Il2CppObject *)0x0) &&
       (lVar2 = il2cpp_codegen_isinst(_StringLiteral_7049,(((args->obj).klass)->_1).element_class),
       lVar2 == 0)) {
LAB_00ebe5cc:
      uVar7 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar7,0);
    }
    uVar8 = (ulong)(uint)args->max_length;
    if (uVar8 != 0) {
      args->m_Items[0] = _StringLiteral_7049;
      if (orders != (UnityEngine_Purchasing_Orders_o *)0x0) {
        lVar2 = il2cpp_codegen_isinst(orders,(((args->obj).klass)->_1).element_class);
        if (lVar2 == 0) goto LAB_00ebe5cc;
        uVar8 = args->max_length;
      }
      if ((uVar8 & 0xfffffffe) != 0) {
        args->m_Items[1] = (Il2CppObject *)orders;
        if (((__this_01 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) &&
            (EuphoriaGames_DeathPark_Utils_Logger__Log(__this_01,args,(MethodInfo *)0x0),
            orders != (UnityEngine_Purchasing_Orders_o *)0x0)) &&
           (pSVar12 = (orders->fields)._PendingOrders_k__BackingField,
           pSVar12 != (System_Collections_Generic_IReadOnlyList_PendingOrder__o *)0x0)) {
          pSVar9 = pSVar12->klass;
          uVar1._0_1_ = (pSVar9->_2).rank;
          uVar1._1_1_ = (pSVar9->_2).minimumAlignment;
          uVar8 = (ulong)uVar1;
          if (uVar8 != 0) {
            piVar10 = &((pSVar9->_1).interfaceOffsets)->offset;
            do {
              if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2))->interfaceType ==
                  _DAT_01ed8448) {
                pVVar3 = pSVar9->vtable + *piVar10;
                goto LAB_00ebe3d4;
              }
              uVar8 = uVar8 - 1;
              piVar10 = piVar10 + 4;
            } while (uVar8 != 0);
          }
          pVVar3 = (VirtualInvokeData *)
                   il2cpp_codegen_get_interface_invoke_data(pSVar12,_DAT_01ed8448,0);
LAB_00ebe3d4:
          plVar4 = (long *)(*pVVar3->methodPtr)(pSVar12,pVVar3->method);
          do {
            if (plVar4 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_null_reference_exception();
            }
            lVar2 = *plVar4;
            uVar8 = (ulong)*(ushort *)(lVar2 + 0x12e);
            if (uVar8 != 0) {
              piVar11 = (int *)(*(long *)(lVar2 + 0xb0) + 8);
              do {
                if (*(long *)(piVar11 + -2) == _DAT_01ede2e0) {
                  puVar5 = (undefined8 *)(lVar2 + (long)*piVar11 * 0x10 + 0x138);
                  goto LAB_00ebe460;
                }
                uVar8 = uVar8 - 1;
                piVar11 = piVar11 + 4;
              } while (uVar8 != 0);
            }
            puVar5 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar4,_DAT_01ede2e0,0);
LAB_00ebe460:
            uVar8 = (*(code *)*puVar5)(plVar4,puVar5[1]);
            if ((uVar8 & 1) == 0) {
              if (plVar4 == (long *)0x0) goto LAB_00ebe56c;
              lVar2 = *plVar4;
              uVar8 = (ulong)*(ushort *)(lVar2 + 0x12e);
              if (uVar8 == 0) goto LAB_00ebe544;
              piVar11 = (int *)(*(long *)(lVar2 + 0xb0) + 8);
              goto LAB_00ebe52c;
            }
            if (plVar4 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_null_reference_exception();
            }
            lVar2 = *plVar4;
            uVar8 = (ulong)*(ushort *)(lVar2 + 0x12e);
            if (uVar8 != 0) {
              piVar11 = (int *)(*(long *)(lVar2 + 0xb0) + 8);
              do {
                if (*(long *)(piVar11 + -2) == _DAT_01ed8690) {
                  puVar5 = (undefined8 *)(lVar2 + (long)*piVar11 * 0x10 + 0x138);
                  goto LAB_00ebe4c4;
                }
                uVar8 = uVar8 - 1;
                piVar11 = piVar11 + 4;
              } while (uVar8 != 0);
            }
            puVar5 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar4,_DAT_01ed8690,0);
LAB_00ebe4c4:
            pUVar6 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                     (*(code *)*puVar5)(plVar4,puVar5[1]);
            if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0)
            {
              il2cpp_codegen_runtime_class_init();
            }
            __this = *(UnityEngine_Events_UnityEvent_T0__o **)
                      (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo +
                                0xb8) + 8);
            if (__this == (UnityEngine_Events_UnityEvent_T0__o *)0x0) {
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_null_reference_exception();
            }
            arg0.monitor = _Method_UnityEngine_Events_UnityEvent<PendingOrder>_Invoke__;
            arg0.klass = pUVar6;
            UnityEngine_Events_UnityEvent<__Il2CppFullySharedGenericType>__Invoke(__this,arg0,in_x3)
            ;
          } while( true );
        }
        goto LAB_00ebe5c4;
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_index_out_of_range_exception();
  }
  goto LAB_00ebe5c4;
  while( true ) {
    uVar8 = uVar8 - 1;
    piVar11 = piVar11 + 4;
    if (uVar8 == 0) break;
LAB_00ebe52c:
    if (*(long *)(piVar11 + -2) == _DAT_01ede240) {
      puVar5 = (undefined8 *)(lVar2 + (long)*piVar11 * 0x10 + 0x138);
      goto LAB_00ebe560;
    }
  }
LAB_00ebe544:
  puVar5 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar4,_DAT_01ede240,0);
LAB_00ebe560:
  (*(code *)*puVar5)(plVar4,puVar5[1]);
LAB_00ebe56c:
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = *(EuphoriaGames_DeathPark_Utils_Promise_o **)
               (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
               0x30);
  *(undefined1 *)
   (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x19) = 1;
  if (__this_00 != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
    EuphoriaGames_DeathPark_Utils_Promise__TryResolve(__this_00,(MethodInfo *)0x0);
    return;
  }
LAB_00ebe5c4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$OnPurchasesFetchFailed  @ VA 0xEBE634 (file offset 0xEBA634)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnPurchasesFetchFailed (UnityEngine_Purchasing_PurchasesFetchFailureDescription_o* failure, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnPurchasesFetchFailed
               (UnityEngine_Purchasing_PurchasesFetchFailureDescription_o *failure,
               MethodInfo *method)

{
  System_Object_array *args;
  long lVar1;
  Il2CppObject *pIVar2;
  System_Exception_o *__this;
  undefined8 uVar3;
  MethodInfo *extraout_x1;
  uint uVar4;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this_00;
  EuphoriaGames_DeathPark_Utils_Promise_o *__this_01;
  System_String_o *pSVar5;
  int32_t iStack_48;
  int32_t iStack_44;
  
  if ((bRam000000000205a781 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5e0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0690);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7048);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15654);
    bRam000000000205a781 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
  }
  __this_00 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
              **(undefined8 **)
                (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
  args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,3);
  if (args != (System_Object_array *)0x0) {
    if ((_StringLiteral_7048 != (Il2CppObject *)0x0) &&
       (lVar1 = il2cpp_codegen_isinst(_StringLiteral_7048,(((args->obj).klass)->_1).element_class),
       lVar1 == 0)) {
LAB_00ebe840:
      uVar3 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar3,0);
    }
    if ((int)args->max_length != 0) {
      args->m_Items[0] = _StringLiteral_7048;
      if (failure == (UnityEngine_Purchasing_PurchasesFetchFailureDescription_o *)0x0)
      goto LAB_00ebe838;
      iStack_44 = (failure->fields).failureReason;
      pIVar2 = (Il2CppObject *)func_0x00d216f0(_DAT_01ee0690,&iStack_44);
      if ((pIVar2 != (Il2CppObject *)0x0) &&
         (lVar1 = il2cpp_codegen_isinst(pIVar2,(((args->obj).klass)->_1).element_class), lVar1 == 0)
         ) goto LAB_00ebe840;
      uVar4 = (uint)args->max_length;
      if ((args->max_length & 0xfffffffe) != 0) {
        args->m_Items[1] = pIVar2;
        pSVar5 = (failure->fields).message;
        if (pSVar5 != (System_String_o *)0x0) {
          lVar1 = il2cpp_codegen_isinst(pSVar5,(((args->obj).klass)->_1).element_class);
          if (lVar1 == 0) goto LAB_00ebe840;
          uVar4 = (uint)args->max_length;
        }
        if (2 < uVar4) {
          args->m_Items[2] = (Il2CppObject *)pSVar5;
          if (__this_00 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
            EuphoriaGames_DeathPark_Utils_Logger__Warn(__this_00,args,(MethodInfo *)0x0);
            iStack_48 = (failure->fields).failureReason;
            __this_01 = *(EuphoriaGames_DeathPark_Utils_Promise_o **)
                         (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo +
                                   0xb8) + 0x30);
            pIVar2 = (Il2CppObject *)func_0x00d216f0(_DAT_01ee0690,&iStack_48);
            pSVar5 = System_String__Format
                               (_StringLiteral_15654,pIVar2,
                                (Il2CppObject *)(failure->fields).message,(MethodInfo *)0x0);
            __this = (System_Exception_o *)il2cpp_codegen_object_new(_DAT_01edd5e0);
            System_Exception___ctor(__this,pSVar5,(MethodInfo *)0x0);
            if (__this_01 != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
              EuphoriaGames_DeathPark_Utils_Promise__TryReject(__this_01,__this,(MethodInfo *)0x0);
              return;
            }
          }
          goto LAB_00ebe838;
        }
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_index_out_of_range_exception();
  }
LAB_00ebe838:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$OnPurchasePending  @ VA 0xEBE84C (file offset 0xEBA84C)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnPurchasePending (UnityEngine_Purchasing_PendingOrder_o* order, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnPurchasePending
               (UnityEngine_Purchasing_PendingOrder_o *order,MethodInfo *method)

{
  ushort uVar1;
  bool bVar2;
  System_Object_array *args;
  long lVar3;
  Il2CppMethodPointer *ppIVar4;
  long *plVar5;
  undefined8 *puVar6;
  EuphoriaGames_DeathPark_Utils_Promise_T__o *__this;
  UnityEngine_Events_UnityEvent_T0__o *__this_00;
  undefined8 uVar7;
  MethodInfo *extraout_x1;
  MethodInfo_10829C8 *in_x3;
  ulong uVar8;
  UnityEngine_Purchasing_ICart_c *pUVar9;
  long lVar10;
  int32_t *piVar11;
  int *piVar12;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this_01;
  UnityEngine_Purchasing_ICart_o *pUVar13;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o result;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o arg0;
  
  if ((bRam000000000205a782 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede010);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8948);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<PendingOrder>_TryResolve__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Events_UnityEvent<PendingOrder>_Invoke__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7045);
    bRam000000000205a782 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
  }
  __this_01 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
              **(undefined8 **)
                (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
  args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
  if (args == (System_Object_array *)0x0) goto LAB_00ebeaf8;
  if ((_StringLiteral_7045 != (Il2CppObject *)0x0) &&
     (lVar3 = il2cpp_codegen_isinst(_StringLiteral_7045,(((args->obj).klass)->_1).element_class),
     lVar3 == 0)) {
LAB_00ebeb00:
    uVar7 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception(uVar7,0);
  }
  uVar8 = (ulong)(uint)args->max_length;
  if (uVar8 != 0) {
    args->m_Items[0] = _StringLiteral_7045;
    if (order != (UnityEngine_Purchasing_PendingOrder_o *)0x0) {
      lVar3 = il2cpp_codegen_isinst(order,(((args->obj).klass)->_1).element_class);
      if (lVar3 == 0) goto LAB_00ebeb00;
      uVar8 = args->max_length;
    }
    if ((uVar8 & 0xfffffffe) != 0) {
      args->m_Items[1] = (Il2CppObject *)order;
      if (((__this_01 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) &&
          (EuphoriaGames_DeathPark_Utils_Logger__Trace(__this_01,args,(MethodInfo *)0x0),
          order != (UnityEngine_Purchasing_PendingOrder_o *)0x0)) &&
         (pUVar13 = (order->fields).super._CartOrdered_k__BackingField,
         pUVar13 != (UnityEngine_Purchasing_ICart_o *)0x0)) {
        pUVar9 = pUVar13->klass;
        uVar1._0_1_ = (pUVar9->_2).rank;
        uVar1._1_1_ = (pUVar9->_2).minimumAlignment;
        uVar8 = (ulong)uVar1;
        if (uVar8 != 0) {
          piVar11 = &((pUVar9->_1).interfaceOffsets)->offset;
          do {
            if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2))->interfaceType == _DAT_01ede010
               ) {
              ppIVar4 = &pUVar9->vtable[*piVar11].methodPtr;
              goto LAB_00ebe9d0;
            }
            uVar8 = uVar8 - 1;
            piVar11 = piVar11 + 4;
          } while (uVar8 != 0);
        }
        ppIVar4 = (Il2CppMethodPointer *)
                  il2cpp_codegen_get_interface_invoke_data(pUVar13,_DAT_01ede010,0);
LAB_00ebe9d0:
        plVar5 = (long *)(**ppIVar4)(pUVar13,(MethodInfo *)ppIVar4[1]);
        if (plVar5 != (long *)0x0) {
          lVar3 = *plVar5;
          uVar8 = (ulong)*(ushort *)(lVar3 + 0x12e);
          if (uVar8 != 0) {
            piVar12 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
            do {
              if (*(long *)(piVar12 + -2) == _DAT_01ed8948) {
                puVar6 = (undefined8 *)(lVar3 + (long)*piVar12 * 0x10 + 0x138);
                goto LAB_00ebea38;
              }
              uVar8 = uVar8 - 1;
              piVar12 = piVar12 + 4;
            } while (uVar8 != 0);
          }
          puVar6 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar5,_DAT_01ed8948,0);
LAB_00ebea38:
          lVar3 = (*(code *)*puVar6)(plVar5,0,puVar6[1]);
          if ((lVar3 != 0) &&
             (lVar10 = *(long *)(*(long *)(
                                          _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo
                                          + 0xb8) + 0x38), lVar10 != 0)) {
            bVar2 = System_Object__Equals
                              (*(Il2CppObject **)(lVar10 + 0x18),*(Il2CppObject **)(lVar3 + 0x10),
                               (MethodInfo *)0x0);
            if (bVar2) {
              if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) ==
                  0) {
                il2cpp_codegen_runtime_class_init();
              }
              __this = *(EuphoriaGames_DeathPark_Utils_Promise_T__o **)
                        (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo +
                                  0xb8) + 0x38);
              if (__this == (EuphoriaGames_DeathPark_Utils_Promise_T__o *)0x0) goto LAB_00ebeaf8;
              result.monitor =
                   _Method_EuphoriaGames_DeathPark_Utils_Promise<PendingOrder>_TryResolve__;
              result.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)order;
              bVar2 = EuphoriaGames_DeathPark_Utils_Promise<__Il2CppFullySharedGenericType>__TryResolve
                                (__this,result,(MethodInfo_1037E58 *)in_x3);
              if (bVar2) {
                return;
              }
            }
            if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0)
            {
              il2cpp_codegen_runtime_class_init();
            }
            __this_00 = *(UnityEngine_Events_UnityEvent_T0__o **)
                         (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo +
                                   0xb8) + 8);
            if (__this_00 != (UnityEngine_Events_UnityEvent_T0__o *)0x0) {
              arg0.monitor = _Method_UnityEngine_Events_UnityEvent<PendingOrder>_Invoke__;
              arg0.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)order;
              UnityEngine_Events_UnityEvent<__Il2CppFullySharedGenericType>__Invoke
                        (__this_00,arg0,in_x3);
              return;
            }
          }
        }
      }
LAB_00ebeaf8:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_index_out_of_range_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$OnPurchaseConfirmed  @ VA 0xEBEB0C (file offset 0xEBAB0C)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnPurchaseConfirmed (UnityEngine_Purchasing_Order_o* order, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnPurchaseConfirmed
               (UnityEngine_Purchasing_Order_o *order,MethodInfo *method)

{
  int32_t error;
  byte bVar1;
  byte bVar2;
  System_Object_array *args;
  long lVar3;
  EuphoriaGames_DeathPark_Billing_BillingPurchaseException_o *__this;
  undefined8 uVar4;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  ulong uVar5;
  UnityEngine_Purchasing_Order_c *pUVar6;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this_00;
  EuphoriaGames_DeathPark_Utils_Promise_o *pEVar7;
  
  if ((bRam000000000205a783 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbe70);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc740);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd720);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7042);
    bRam000000000205a783 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
  }
  __this_00 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
              **(undefined8 **)
                (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
  args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
  if (args == (System_Object_array *)0x0) {
LAB_00ebed28:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if ((_StringLiteral_7042 != (Il2CppObject *)0x0) &&
     (lVar3 = il2cpp_codegen_isinst(_StringLiteral_7042,(((args->obj).klass)->_1).element_class),
     lVar3 == 0)) {
LAB_00ebed30:
    uVar4 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception(uVar4,0);
  }
  uVar5 = (ulong)(uint)args->max_length;
  if (uVar5 != 0) {
    args->m_Items[0] = _StringLiteral_7042;
    if (order != (UnityEngine_Purchasing_Order_o *)0x0) {
      lVar3 = il2cpp_codegen_isinst(order,(((args->obj).klass)->_1).element_class);
      if (lVar3 == 0) goto LAB_00ebed30;
      uVar5 = args->max_length;
    }
    if ((uVar5 & 0xfffffffe) != 0) {
      args->m_Items[1] = (Il2CppObject *)order;
      if (__this_00 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
        method_00 = (MethodInfo *)0x0;
        EuphoriaGames_DeathPark_Utils_Logger__Trace(__this_00,args,(MethodInfo *)0x0);
        if (order == (UnityEngine_Purchasing_Order_o *)0x0) {
          return;
        }
        pUVar6 = order->klass;
        bVar1 = (pUVar6->_2).naturalAligment;
        bVar2 = (_DAT_01edc740->_2).naturalAligment;
        if ((bVar1 < bVar2) || ((pUVar6->_2).typeHierarchy[(ulong)bVar2 - 1] != _DAT_01edc740)) {
          bVar2 = (_DAT_01edd720->_2).naturalAligment;
          if (bVar1 < bVar2) {
            return;
          }
          if ((pUVar6->_2).typeHierarchy[(ulong)bVar2 - 1] != _DAT_01edd720) {
            return;
          }
          if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          error = *(int32_t *)&order[1].klass;
          pEVar7 = *(EuphoriaGames_DeathPark_Utils_Promise_o **)
                    (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8)
                    + 0x40);
          __this = (EuphoriaGames_DeathPark_Billing_BillingPurchaseException_o *)
                   il2cpp_codegen_object_new(_DAT_01edbe70);
          EuphoriaGames_DeathPark_Billing_BillingPurchaseException___ctor(__this,error,method_00);
          if (pEVar7 != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
            EuphoriaGames_DeathPark_Utils_Promise__TryReject
                      (pEVar7,(System_Exception_o *)__this,(MethodInfo *)0x0);
            return;
          }
        }
        else {
          if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          pEVar7 = *(EuphoriaGames_DeathPark_Utils_Promise_o **)
                    (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8)
                    + 0x40);
          if (pEVar7 != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
            EuphoriaGames_DeathPark_Utils_Promise__TryResolve(pEVar7,(MethodInfo *)0x0);
            return;
          }
        }
      }
      goto LAB_00ebed28;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_index_out_of_range_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$OnPurchaseFailed  @ VA 0xEBED3C (file offset 0xEBAD3C)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnPurchaseFailed (UnityEngine_Purchasing_FailedOrder_o* order, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnPurchaseFailed
               (UnityEngine_Purchasing_FailedOrder_o *order,MethodInfo *method)

{
  ushort uVar1;
  bool bVar2;
  System_Object_array *args;
  long lVar3;
  Il2CppMethodPointer *ppIVar4;
  long *plVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  MethodInfo *extraout_x1;
  ulong uVar8;
  UnityEngine_Purchasing_ICart_c *pUVar9;
  long lVar10;
  int32_t *piVar11;
  int *piVar12;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this;
  UnityEngine_Purchasing_ICart_o *pUVar13;
  
  if ((bRam000000000205a784 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede010);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8948);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7044);
    bRam000000000205a784 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
  }
  __this = (EuphoriaGames_DeathPark_Utils_Logger_o *)
           **(undefined8 **)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
  args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
  if (args == (System_Object_array *)0x0) {
LAB_00ebef94:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if ((_StringLiteral_7044 != (Il2CppObject *)0x0) &&
     (lVar3 = il2cpp_codegen_isinst(_StringLiteral_7044,(((args->obj).klass)->_1).element_class),
     lVar3 == 0)) {
LAB_00ebef9c:
    uVar7 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception(uVar7,0);
  }
  uVar8 = (ulong)(uint)args->max_length;
  if (uVar8 != 0) {
    args->m_Items[0] = _StringLiteral_7044;
    if (order != (UnityEngine_Purchasing_FailedOrder_o *)0x0) {
      lVar3 = il2cpp_codegen_isinst(order,(((args->obj).klass)->_1).element_class);
      if (lVar3 == 0) goto LAB_00ebef9c;
      uVar8 = args->max_length;
    }
    if ((uVar8 & 0xfffffffe) != 0) {
      args->m_Items[1] = (Il2CppObject *)order;
      if (((__this != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) &&
          (EuphoriaGames_DeathPark_Utils_Logger__Error(__this,args,(MethodInfo *)0x0),
          order != (UnityEngine_Purchasing_FailedOrder_o *)0x0)) &&
         (pUVar13 = (order->fields).super._CartOrdered_k__BackingField,
         pUVar13 != (UnityEngine_Purchasing_ICart_o *)0x0)) {
        pUVar9 = pUVar13->klass;
        uVar1._0_1_ = (pUVar9->_2).rank;
        uVar1._1_1_ = (pUVar9->_2).minimumAlignment;
        uVar8 = (ulong)uVar1;
        if (uVar8 != 0) {
          piVar11 = &((pUVar9->_1).interfaceOffsets)->offset;
          do {
            if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2))->interfaceType == _DAT_01ede010
               ) {
              ppIVar4 = &pUVar9->vtable[*piVar11].methodPtr;
              goto LAB_00ebeea8;
            }
            uVar8 = uVar8 - 1;
            piVar11 = piVar11 + 4;
          } while (uVar8 != 0);
        }
        ppIVar4 = (Il2CppMethodPointer *)
                  il2cpp_codegen_get_interface_invoke_data(pUVar13,_DAT_01ede010,0);
LAB_00ebeea8:
        plVar5 = (long *)(**ppIVar4)(pUVar13,(MethodInfo *)ppIVar4[1]);
        if (plVar5 != (long *)0x0) {
          lVar3 = *plVar5;
          uVar8 = (ulong)*(ushort *)(lVar3 + 0x12e);
          if (uVar8 != 0) {
            piVar12 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
            do {
              if (*(long *)(piVar12 + -2) == _DAT_01ed8948) {
                puVar6 = (undefined8 *)(lVar3 + (long)*piVar12 * 0x10 + 0x138);
                goto LAB_00ebef10;
              }
              uVar8 = uVar8 - 1;
              piVar12 = piVar12 + 4;
            } while (uVar8 != 0);
          }
          puVar6 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar5,_DAT_01ed8948,0);
LAB_00ebef10:
          lVar3 = (*(code *)*puVar6)(plVar5,0,puVar6[1]);
          if ((lVar3 != 0) &&
             (lVar10 = *(long *)(*(long *)(
                                          _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo
                                          + 0xb8) + 0x38), lVar10 != 0)) {
            bVar2 = System_Object__Equals
                              (*(Il2CppObject **)(lVar10 + 0x18),*(Il2CppObject **)(lVar3 + 0x10),
                               (MethodInfo *)0x0);
            if (!bVar2) {
              return;
            }
            if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0)
            {
              il2cpp_codegen_runtime_class_init();
            }
            plVar5 = *(long **)(*(long *)(
                                         _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo
                                         + 0xb8) + 0x38);
            if (plVar5 != (long *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00ebef80. Too many branches */
                    /* WARNING: Treating indirect jump as call */
              (**(code **)(*plVar5 + 0x188))
                        (plVar5,(order->fields).m_FailureReason,*(undefined8 *)(*plVar5 + 400));
              return;
            }
          }
        }
      }
      goto LAB_00ebef94;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_index_out_of_range_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$OnPurchaseDeferred  @ VA 0xEBEFA8 (file offset 0xEBAFA8)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnPurchaseDeferred (UnityEngine_Purchasing_DeferredOrder_o* order, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager__OnPurchaseDeferred
               (UnityEngine_Purchasing_DeferredOrder_o *order,MethodInfo *method)

{
  ushort uVar1;
  bool bVar2;
  System_Object_array *args;
  long lVar3;
  Il2CppMethodPointer *ppIVar4;
  long *plVar5;
  undefined8 *puVar6;
  EuphoriaGames_DeathPark_Utils_Promise_T__o *__this;
  undefined8 uVar7;
  MethodInfo *extraout_x1;
  ulong uVar8;
  UnityEngine_Purchasing_ICart_c *pUVar9;
  long lVar10;
  int32_t *piVar11;
  int *piVar12;
  UnityEngine_Purchasing_ICart_o *pUVar13;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this_00;
  
  if ((bRam000000000205a785 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede010);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8948);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<PendingOrder>_TryCancel__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7043);
    bRam000000000205a785 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
  }
  __this_00 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
              **(undefined8 **)
                (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
  args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
  if (args == (System_Object_array *)0x0) {
LAB_00ebf20c:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if ((_StringLiteral_7043 != (Il2CppObject *)0x0) &&
     (lVar3 = il2cpp_codegen_isinst(_StringLiteral_7043,(((args->obj).klass)->_1).element_class),
     lVar3 == 0)) {
LAB_00ebf214:
    uVar7 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception(uVar7,0);
  }
  uVar8 = (ulong)(uint)args->max_length;
  if (uVar8 != 0) {
    args->m_Items[0] = _StringLiteral_7043;
    if (order != (UnityEngine_Purchasing_DeferredOrder_o *)0x0) {
      lVar3 = il2cpp_codegen_isinst(order,(((args->obj).klass)->_1).element_class);
      if (lVar3 == 0) goto LAB_00ebf214;
      uVar8 = args->max_length;
    }
    if ((uVar8 & 0xfffffffe) != 0) {
      args->m_Items[1] = (Il2CppObject *)order;
      if (((__this_00 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) &&
          (EuphoriaGames_DeathPark_Utils_Logger__Trace(__this_00,args,(MethodInfo *)0x0),
          order != (UnityEngine_Purchasing_DeferredOrder_o *)0x0)) &&
         (pUVar13 = (order->fields).super._CartOrdered_k__BackingField,
         pUVar13 != (UnityEngine_Purchasing_ICart_o *)0x0)) {
        pUVar9 = pUVar13->klass;
        uVar1._0_1_ = (pUVar9->_2).rank;
        uVar1._1_1_ = (pUVar9->_2).minimumAlignment;
        uVar8 = (ulong)uVar1;
        if (uVar8 != 0) {
          piVar11 = &((pUVar9->_1).interfaceOffsets)->offset;
          do {
            if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2))->interfaceType == _DAT_01ede010
               ) {
              ppIVar4 = &pUVar9->vtable[*piVar11].methodPtr;
              goto LAB_00ebf120;
            }
            uVar8 = uVar8 - 1;
            piVar11 = piVar11 + 4;
          } while (uVar8 != 0);
        }
        ppIVar4 = (Il2CppMethodPointer *)
                  il2cpp_codegen_get_interface_invoke_data(pUVar13,_DAT_01ede010,0);
LAB_00ebf120:
        plVar5 = (long *)(**ppIVar4)(pUVar13,(MethodInfo *)ppIVar4[1]);
        if (plVar5 != (long *)0x0) {
          lVar3 = *plVar5;
          uVar8 = (ulong)*(ushort *)(lVar3 + 0x12e);
          if (uVar8 != 0) {
            piVar12 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
            do {
              if (*(long *)(piVar12 + -2) == _DAT_01ed8948) {
                puVar6 = (undefined8 *)(lVar3 + (long)*piVar12 * 0x10 + 0x138);
                goto LAB_00ebf188;
              }
              uVar8 = uVar8 - 1;
              piVar12 = piVar12 + 4;
            } while (uVar8 != 0);
          }
          puVar6 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar5,_DAT_01ed8948,0);
LAB_00ebf188:
          lVar3 = (*(code *)*puVar6)(plVar5,0,puVar6[1]);
          if ((lVar3 != 0) &&
             (lVar10 = *(long *)(*(long *)(
                                          _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo
                                          + 0xb8) + 0x38), lVar10 != 0)) {
            bVar2 = System_Object__Equals
                              (*(Il2CppObject **)(lVar10 + 0x18),*(Il2CppObject **)(lVar3 + 0x10),
                               (MethodInfo *)0x0);
            if (!bVar2) {
              return;
            }
            if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0)
            {
              il2cpp_codegen_runtime_class_init();
            }
            __this = *(EuphoriaGames_DeathPark_Utils_Promise_T__o **)
                      (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo +
                                0xb8) + 0x38);
            if (__this != (EuphoriaGames_DeathPark_Utils_Promise_T__o *)0x0) {
              EuphoriaGames_DeathPark_Utils_Promise<__Il2CppFullySharedGenericType>__TryCancel
                        (__this,
                         _Method_EuphoriaGames_DeathPark_Utils_Promise<PendingOrder>_TryCancel__);
              return;
            }
          }
        }
      }
      goto LAB_00ebf20c;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_index_out_of_range_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager$$.cctor  @ VA 0xEBF220 (file offset 0xEBB220)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager___cctor(MethodInfo *method)

{
  System_RuntimeTypeHandle_o handle;
  undefined8 uVar1;
  System_Type_o *type;
  EuphoriaGames_DeathPark_Utils_Logger_o *pEVar2;
  UnityEngine_Events_UnityEvent_T0__o *__this;
  void *pvVar3;
  System_Action_T__o *block;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o self;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o self_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o self_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o self_02;
  System_Action_T__c *pSStack_68;
  
  if ((bRam000000000205a786 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c38);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5de8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbe78);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf530);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_ObjectExtension_Also<BillingPurchasePromise>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_ObjectExtension_Also<Promise>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0550);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_<_cctor>b__44_0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_<_cctor>b__44_1__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_<_cctor>b__44_2__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_<_cctor>b__44_3__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_<_cctor>b__44_4__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5510);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Events_UnityEvent<PendingOrder>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda8a0);
    bRam000000000205a786 = 1;
  }
  handle.fields.value = _DAT_01ed5510;
  if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  type = System_Type__GetTypeFromHandle(handle,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edf530 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edf530);
  }
  pEVar2 = EuphoriaGames_DeathPark_Utils_Logger__Create(type,0,(MethodInfo *)0x0);
  **(undefined8 **)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) = pEVar2;
  __this = (UnityEngine_Events_UnityEvent_T0__o *)il2cpp_codegen_object_new(_DAT_01eda8a0);
  UnityEngine_Events_UnityEvent<__Il2CppFullySharedGenericType>___ctor
            (__this,_Method_UnityEngine_Events_UnityEvent<PendingOrder>__ctor__);
  uVar1 = _DAT_01ee0550;
  *(UnityEngine_Events_UnityEvent_T0__o **)
   (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 8) = __this;
  UVar4.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                il2cpp_codegen_object_new(uVar1);
  EuphoriaGames_DeathPark_Utils_Promise___ctor
            ((EuphoriaGames_DeathPark_Utils_Promise_o *)UVar4.klass,(MethodInfo *)0x0);
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pvVar3 = (void *)il2cpp_codegen_object_new(_DAT_01ed5de8);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  UVar4.monitor = pvVar3;
  UVar4 = EuphoriaGames_DeathPark_Utils_ObjectExtension__Also<__Il2CppFullySharedGenericType>
                    (UVar4,(System_Action_T__o *)&stack0xffffffffffffff98,
                     _Method_EuphoriaGames_DeathPark_Utils_ObjectExtension_Also<Promise>__);
  uVar1 = _DAT_01ee0550;
  *(System_Action_T__c **)
   (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x20) =
       pSStack_68;
  self.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
               il2cpp_codegen_object_new(uVar1,UVar4.monitor);
  EuphoriaGames_DeathPark_Utils_Promise___ctor
            ((EuphoriaGames_DeathPark_Utils_Promise_o *)self.klass,(MethodInfo *)0x0);
  pvVar3 = (void *)il2cpp_codegen_object_new(_DAT_01ed5de8);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  self.monitor = pvVar3;
  UVar4 = EuphoriaGames_DeathPark_Utils_ObjectExtension__Also<__Il2CppFullySharedGenericType>
                    (self,(System_Action_T__o *)&stack0xffffffffffffff98,
                     _Method_EuphoriaGames_DeathPark_Utils_ObjectExtension_Also<Promise>__);
  uVar1 = _DAT_01ee0550;
  *(System_Action_T__c **)
   (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x28) =
       pSStack_68;
  self_00.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       il2cpp_codegen_object_new(uVar1,UVar4.monitor);
  EuphoriaGames_DeathPark_Utils_Promise___ctor
            ((EuphoriaGames_DeathPark_Utils_Promise_o *)self_00.klass,(MethodInfo *)0x0);
  pvVar3 = (void *)il2cpp_codegen_object_new(_DAT_01ed5de8);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  block = (System_Action_T__o *)&stack0xffffffffffffff98;
  self_00.monitor = pvVar3;
  UVar4 = EuphoriaGames_DeathPark_Utils_ObjectExtension__Also<__Il2CppFullySharedGenericType>
                    (self_00,block,
                     _Method_EuphoriaGames_DeathPark_Utils_ObjectExtension_Also<Promise>__);
  uVar1 = _DAT_01edbe78;
  *(System_Action_T__c **)
   (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x30) =
       pSStack_68;
  self_01.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       il2cpp_codegen_object_new(uVar1,UVar4.monitor);
  EuphoriaGames_DeathPark_Billing_BillingPurchasePromise___ctor
            ((EuphoriaGames_DeathPark_Billing_BillingPurchasePromise_o *)self_01.klass,
             (UnityEngine_Purchasing_Product_o *)0x0,(MethodInfo *)block);
  pvVar3 = (void *)il2cpp_codegen_object_new(_DAT_01ed5c38);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  self_01.monitor = pvVar3;
  UVar4 = EuphoriaGames_DeathPark_Utils_ObjectExtension__Also<__Il2CppFullySharedGenericType>
                    (self_01,(System_Action_T__o *)&stack0xffffffffffffff98,
                     _Method_EuphoriaGames_DeathPark_Utils_ObjectExtension_Also<BillingPurchasePromise>__
                    );
  uVar1 = _DAT_01ee0550;
  *(System_Action_T__c **)
   (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x38) =
       pSStack_68;
  self_02.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       il2cpp_codegen_object_new(uVar1,UVar4.monitor);
  EuphoriaGames_DeathPark_Utils_Promise___ctor
            ((EuphoriaGames_DeathPark_Utils_Promise_o *)self_02.klass,(MethodInfo *)0x0);
  pvVar3 = (void *)il2cpp_codegen_object_new(_DAT_01ed5de8);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  self_02.monitor = pvVar3;
  EuphoriaGames_DeathPark_Utils_ObjectExtension__Also<__Il2CppFullySharedGenericType>
            (self_02,(System_Action_T__o *)&stack0xffffffffffffff98,
             _Method_EuphoriaGames_DeathPark_Utils_ObjectExtension_Also<Promise>__);
  *(System_Action_T__c **)
   (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x40) =
       pSStack_68;
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<>c$$.cctor  @ VA 0xEBF630 (file offset 0xEBB630)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a787 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo);
    bRam000000000205a787 = 1;
  }
  __this = (Il2CppObject *)
           il2cpp_codegen_object_new
                     (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xb8) =
       __this;
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<>c$$.ctor  @ VA 0xEBF68C (file offset 0xEBB68C)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager___c___ctor (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c___ctor
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o *__this,MethodInfo *method
               )

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<>c$$<RegisterLoggingFormatters>b__19_0  @ VA 0xEBF694 (file offset 0xEBB694)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Billing_UnityBillingManager___c___RegisterLoggingFormatters_b__19_0 (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o* __this, UnityEngine_Purchasing_Product_o* product, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c__<RegisterLoggingFormatters>b__19_0
          (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o *__this,
          UnityEngine_Purchasing_Product_o *product,MethodInfo *method)

{
  undefined8 *puVar1;
  bool_conflict bVar2;
  bool bVar3;
  System_Text_StringBuilder_o *pSVar4;
  System_Text_StringBuilder_o *__this_00;
  UnityEngine_Purchasing_ProductDefinition_o *pUVar5;
  UnityEngine_Purchasing_ProductMetadata_o *pUVar6;
  System_String_o *pSVar7;
  System_String_o *value;
  
  if ((bRam000000000205a788 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&System_Text_StringBuilder_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_126);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_207);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7505);
    bRam000000000205a788 = 1;
  }
  if (((product != (UnityEngine_Purchasing_Product_o *)0x0) &&
      (pUVar5 = (product->fields)._definition_k__BackingField,
      pUVar5 != (UnityEngine_Purchasing_ProductDefinition_o *)0x0)) &&
     (pUVar6 = (product->fields)._metadata_k__BackingField,
     pUVar6 != (UnityEngine_Purchasing_ProductMetadata_o *)0x0)) {
    value = (pUVar5->fields)._id_k__BackingField;
    bVar2 = (product->fields)._availableToPurchase_k__BackingField;
    pSVar7 = (pUVar6->fields)._localizedPriceString_k__BackingField;
    pSVar4 = (System_Text_StringBuilder_o *)
             il2cpp_codegen_object_new(_System_Text_StringBuilder_TypeInfo);
    System_Text_StringBuilder___ctor(pSVar4,(MethodInfo *)0x0);
    if (((pSVar4 != (System_Text_StringBuilder_o *)0x0) &&
        (pSVar4 = System_Text_StringBuilder__Append(pSVar4,_StringLiteral_7505,(MethodInfo *)0x0),
        pSVar4 != (System_Text_StringBuilder_o *)0x0)) &&
       (pSVar4 = System_Text_StringBuilder__Append(pSVar4,value,(MethodInfo *)0x0),
       pSVar4 != (System_Text_StringBuilder_o *)0x0)) {
      puVar1 = (undefined8 *)&StringLiteral_126;
      if (bVar2 != false) {
        puVar1 = (undefined8 *)&StringLiteral_207;
      }
      pSVar4 = System_Text_StringBuilder__Append
                         (pSVar4,(System_String_o *)*puVar1,(MethodInfo *)0x0);
      bVar3 = System_String__IsNullOrEmpty(pSVar7,(MethodInfo *)0x0);
      if (bVar3) {
        if (pSVar4 != (System_Text_StringBuilder_o *)0x0) {
LAB_00ebf7b8:
                    /* WARNING: Could not recover jumptable at 0x00ebf7d0. Too many branches */
                    /* WARNING: Treating indirect jump as call */
          pSVar7 = (System_String_o *)
                   (*(pSVar4->klass->vtable)._3_ToString.methodPtr)
                             (pSVar4,(pSVar4->klass->vtable)._3_ToString.method);
          return pSVar7;
        }
      }
      else if ((pSVar4 != (System_Text_StringBuilder_o *)0x0) &&
              (__this_00 = System_Text_StringBuilder__Append(pSVar4,0x20,(MethodInfo *)0x0),
              __this_00 != (System_Text_StringBuilder_o *)0x0)) {
        System_Text_StringBuilder__Append(__this_00,pSVar7,(MethodInfo *)0x0);
        goto LAB_00ebf7b8;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<>c$$<RegisterLoggingFormatters>b__19_1  @ VA 0xEBF7D8 (file offset 0xEBB7D8)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Billing_UnityBillingManager___c___RegisterLoggingFormatters_b__19_1 (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o* __this, UnityEngine_Purchasing_Order_o* order, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c__<RegisterLoggingFormatters>b__19_1
          (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o *__this,
          UnityEngine_Purchasing_Order_o *order,MethodInfo *method)

{
  ushort uVar1;
  System_String_o *pSVar2;
  VirtualInvokeData *pVVar3;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  System_Text_StringBuilder_o *pSVar4;
  System_Collections_Generic_IEnumerable_TResult__o *enumerable;
  UnityEngine_Purchasing_ICart_c *pUVar5;
  ulong uVar6;
  int32_t *piVar7;
  UnityEngine_Purchasing_ICart_o *pUVar8;
  System_Func_TSource__TResult__o *selector;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o self;
  
  if ((bRam000000000205a789 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_EnumerableExtension_ToString<string>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd490);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Select<CartItem,_string>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed78a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede010);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_ObjectExtension_GetDisplayTypeName<Order>__);
    il2cpp_codegen_initialize_runtime_metadata(&System_Text_StringBuilder_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_<RegisterLoggingFormatters>b__19_3__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1541);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_789);
    bRam000000000205a789 = 1;
  }
  self.monitor = _Method_EuphoriaGames_DeathPark_Utils_ObjectExtension_GetDisplayTypeName<Order>__;
  self.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)order;
  pSVar2 = EuphoriaGames_DeathPark_Utils_ObjectExtension__GetDisplayTypeName<__Il2CppFullySharedGenericType>
                     (self,(MethodInfo_F462EC *)method);
  if ((order != (UnityEngine_Purchasing_Order_o *)0x0) &&
     (pUVar8 = (order->fields)._CartOrdered_k__BackingField,
     pUVar8 != (UnityEngine_Purchasing_ICart_o *)0x0)) {
    pUVar5 = pUVar8->klass;
    uVar1._0_1_ = (pUVar5->_2).rank;
    uVar1._1_1_ = (pUVar5->_2).minimumAlignment;
    uVar6 = (ulong)uVar1;
    if (uVar6 != 0) {
      piVar7 = &((pUVar5->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2))->interfaceType == _DAT_01ede010) {
          pVVar3 = pUVar5->vtable + *piVar7;
          goto LAB_00ebf904;
        }
        uVar6 = uVar6 - 1;
        piVar7 = piVar7 + 4;
      } while (uVar6 != 0);
    }
    pVVar3 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(pUVar8,_DAT_01ede010,0);
LAB_00ebf904:
    source = (System_Collections_Generic_IEnumerable_TSource__o *)
             (*pVVar3->methodPtr)(pUVar8,pVVar3->method);
    pSVar4 = (System_Text_StringBuilder_o *)
             il2cpp_codegen_object_new(_System_Text_StringBuilder_TypeInfo);
    System_Text_StringBuilder___ctor(pSVar4,(MethodInfo *)0x0);
    if ((pSVar4 != (System_Text_StringBuilder_o *)0x0) &&
       (pSVar4 = System_Text_StringBuilder__Append(pSVar4,pSVar2,(MethodInfo *)0x0),
       pSVar4 != (System_Text_StringBuilder_o *)0x0)) {
      pSVar4 = System_Text_StringBuilder__Append(pSVar4,_StringLiteral_1541,(MethodInfo *)0x0);
      if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init
                  (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo);
      }
      selector = *(System_Func_TSource__TResult__o **)
                  (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo +
                            0xb8) + 0x10);
      if (selector == (System_Func_TSource__TResult__o *)0x0) {
        if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xe4) == 0)
        {
          il2cpp_codegen_runtime_class_init
                    (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo);
        }
        selector = (System_Func_TSource__TResult__o *)il2cpp_codegen_object_new(_DAT_01ed78a0);
        System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
        *(System_Func_TSource__TResult__o **)
         (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c_TypeInfo + 0xb8) + 0x10
         ) = selector;
      }
      enumerable = System_Linq_Enumerable__Select<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                             (source,selector,
                              _Method_System_Linq_Enumerable_Select<CartItem,_string>__);
      if (*(int *)(_DAT_01edd490 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edd490);
      }
      pSVar2 = EuphoriaGames_DeathPark_Utils_EnumerableExtension__ToString<__Il2CppFullySharedGenericType>
                         ((System_Collections_Generic_IEnumerable_T__o *)enumerable,
                          _StringLiteral_789,
                          _Method_EuphoriaGames_DeathPark_Utils_EnumerableExtension_ToString<string>__
                         );
      if ((pSVar4 != (System_Text_StringBuilder_o *)0x0) &&
         (pSVar4 = System_Text_StringBuilder__Append(pSVar4,pSVar2,(MethodInfo *)0x0),
         pSVar4 != (System_Text_StringBuilder_o *)0x0)) {
                    /* WARNING: Could not recover jumptable at 0x00ebfa64. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        pSVar2 = (System_String_o *)
                 (*(pSVar4->klass->vtable)._3_ToString.methodPtr)
                           (pSVar4,(pSVar4->klass->vtable)._3_ToString.method);
        return pSVar2;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<>c$$<RegisterLoggingFormatters>b__19_3  @ VA 0xEBFA6C (file offset 0xEBBA6C)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Billing_UnityBillingManager___c___RegisterLoggingFormatters_b__19_3 (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o* __this, UnityEngine_Purchasing_CartItem_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c__<RegisterLoggingFormatters>b__19_3
          (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o *__this,
          UnityEngine_Purchasing_CartItem_o *item,MethodInfo *method)

{
  Il2CppObject *arg1;
  UnityEngine_Purchasing_Product_o *pUVar1;
  UnityEngine_Purchasing_ProductDefinition_o *pUVar2;
  System_String_o *pSVar3;
  int32_t iStack_14;
  
  if ((bRam000000000205a78a & 1) == 0) {
    __this = (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o *)
             il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15665);
    bRam000000000205a78a = 1;
  }
  if (((item != (UnityEngine_Purchasing_CartItem_o *)0x0) &&
      (pUVar1 = (item->fields)._Product_k__BackingField,
      pUVar1 != (UnityEngine_Purchasing_Product_o *)0x0)) &&
     (pUVar2 = (pUVar1->fields)._definition_k__BackingField,
     pUVar2 != (UnityEngine_Purchasing_ProductDefinition_o *)0x0)) {
    iStack_14 = (item->fields)._Quantity_k__BackingField;
    pSVar3 = (pUVar2->fields)._id_k__BackingField;
    arg1 = (Il2CppObject *)func_0x00d216f0(uRam0000000002067380,&iStack_14);
    pSVar3 = System_String__Format
                       (_StringLiteral_15665,(Il2CppObject *)pSVar3,arg1,(MethodInfo *)0x0);
    return pSVar3;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<>c$$<RegisterLoggingFormatters>b__19_2  @ VA 0xEBFAFC (file offset 0xEBBAFC)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_Billing_UnityBillingManager___c___RegisterLoggingFormatters_b__19_2 (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o* __this, UnityEngine_Purchasing_Orders_o* orders, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c__<RegisterLoggingFormatters>b__19_2
          (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o *__this,
          UnityEngine_Purchasing_Orders_o *orders,MethodInfo *method)

{
  ushort uVar1;
  ushort uVar2;
  ushort uVar3;
  int32_t iVar4;
  System_Text_StringBuilder_o *pSVar5;
  VirtualInvokeData *pVVar6;
  System_String_o *pSVar7;
  System_Collections_Generic_IReadOnlyList_PendingOrder__c *pSVar8;
  System_Collections_Generic_IReadOnlyList_DeferredOrder__c *pSVar9;
  System_Collections_Generic_IReadOnlyList_ConfirmedOrder__c *pSVar10;
  ulong uVar11;
  int32_t *piVar12;
  System_Collections_Generic_IReadOnlyList_ConfirmedOrder__o *pSVar13;
  System_Collections_Generic_IReadOnlyList_PendingOrder__o *pSVar14;
  System_Collections_Generic_IReadOnlyList_DeferredOrder__o *pSVar15;
  
  if ((bRam000000000205a78b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed88e8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed88e0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8910);
    il2cpp_codegen_initialize_runtime_metadata(&System_Text_StringBuilder_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1541);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7347);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3323);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_789);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3882);
    bRam000000000205a78b = 1;
  }
  pSVar5 = (System_Text_StringBuilder_o *)
           il2cpp_codegen_object_new(_System_Text_StringBuilder_TypeInfo);
  System_Text_StringBuilder___ctor(pSVar5,(MethodInfo *)0x0);
  if ((pSVar5 != (System_Text_StringBuilder_o *)0x0) &&
     (pSVar5 = System_Text_StringBuilder__Append(pSVar5,_StringLiteral_7347,(MethodInfo *)0x0),
     pSVar5 != (System_Text_StringBuilder_o *)0x0)) {
    pSVar5 = System_Text_StringBuilder__Append(pSVar5,_StringLiteral_1541,(MethodInfo *)0x0);
    if ((orders != (UnityEngine_Purchasing_Orders_o *)0x0) &&
       (pSVar14 = (orders->fields)._PendingOrders_k__BackingField,
       pSVar14 != (System_Collections_Generic_IReadOnlyList_PendingOrder__o *)0x0)) {
      pSVar8 = pSVar14->klass;
      uVar1._0_1_ = (pSVar8->_2).rank;
      uVar1._1_1_ = (pSVar8->_2).minimumAlignment;
      uVar11 = (ulong)uVar1;
      if (uVar11 != 0) {
        piVar12 = &((pSVar8->_1).interfaceOffsets)->offset;
        do {
          if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2))->interfaceType == _DAT_01ed8910)
          {
            pVVar6 = pSVar8->vtable + *piVar12;
            goto LAB_00ebfc40;
          }
          uVar11 = uVar11 - 1;
          piVar12 = piVar12 + 4;
        } while (uVar11 != 0);
      }
      pVVar6 = (VirtualInvokeData *)
               il2cpp_codegen_get_interface_invoke_data(pSVar14,_DAT_01ed8910,0);
LAB_00ebfc40:
      iVar4 = (*pVVar6->methodPtr)(pSVar14,pVVar6->method);
      if ((pSVar5 != (System_Text_StringBuilder_o *)0x0) &&
         (pSVar5 = System_Text_StringBuilder__Append(pSVar5,iVar4,(MethodInfo *)0x0),
         pSVar5 != (System_Text_StringBuilder_o *)0x0)) {
        pSVar5 = System_Text_StringBuilder__Append(pSVar5,_StringLiteral_789,(MethodInfo *)0x0);
        if ((pSVar5 != (System_Text_StringBuilder_o *)0x0) &&
           (pSVar5 = System_Text_StringBuilder__Append(pSVar5,_StringLiteral_3882,(MethodInfo *)0x0)
           , pSVar5 != (System_Text_StringBuilder_o *)0x0)) {
          pSVar5 = System_Text_StringBuilder__Append(pSVar5,_StringLiteral_1541,(MethodInfo *)0x0);
          pSVar15 = (orders->fields)._DeferredOrders_k__BackingField;
          if (pSVar15 != (System_Collections_Generic_IReadOnlyList_DeferredOrder__o *)0x0) {
            pSVar9 = pSVar15->klass;
            uVar2._0_1_ = (pSVar9->_2).rank;
            uVar2._1_1_ = (pSVar9->_2).minimumAlignment;
            uVar11 = (ulong)uVar2;
            if (uVar11 != 0) {
              piVar12 = &((pSVar9->_1).interfaceOffsets)->offset;
              do {
                if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2))->interfaceType ==
                    _DAT_01ed88e8) {
                  pVVar6 = pSVar9->vtable + *piVar12;
                  goto LAB_00ebfd00;
                }
                uVar11 = uVar11 - 1;
                piVar12 = piVar12 + 4;
              } while (uVar11 != 0);
            }
            pVVar6 = (VirtualInvokeData *)
                     il2cpp_codegen_get_interface_invoke_data(pSVar15,_DAT_01ed88e8,0);
LAB_00ebfd00:
            iVar4 = (*pVVar6->methodPtr)(pSVar15,pVVar6->method);
            if ((((pSVar5 != (System_Text_StringBuilder_o *)0x0) &&
                 (pSVar5 = System_Text_StringBuilder__Append(pSVar5,iVar4,(MethodInfo *)0x0),
                 pSVar5 != (System_Text_StringBuilder_o *)0x0)) &&
                (pSVar5 = System_Text_StringBuilder__Append
                                    (pSVar5,_StringLiteral_789,(MethodInfo *)0x0),
                pSVar5 != (System_Text_StringBuilder_o *)0x0)) &&
               (pSVar5 = System_Text_StringBuilder__Append
                                   (pSVar5,_StringLiteral_3323,(MethodInfo *)0x0),
               pSVar5 != (System_Text_StringBuilder_o *)0x0)) {
              pSVar5 = System_Text_StringBuilder__Append
                                 (pSVar5,_StringLiteral_1541,(MethodInfo *)0x0);
              pSVar13 = (orders->fields)._ConfirmedOrders_k__BackingField;
              if (pSVar13 != (System_Collections_Generic_IReadOnlyList_ConfirmedOrder__o *)0x0) {
                pSVar10 = pSVar13->klass;
                uVar3._0_1_ = (pSVar10->_2).rank;
                uVar3._1_1_ = (pSVar10->_2).minimumAlignment;
                uVar11 = (ulong)uVar3;
                if (uVar11 != 0) {
                  piVar12 = &((pSVar10->_1).interfaceOffsets)->offset;
                  do {
                    if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2))->interfaceType ==
                        _DAT_01ed88e0) {
                      pVVar6 = pSVar10->vtable + *piVar12;
                      goto LAB_00ebfdb8;
                    }
                    uVar11 = uVar11 - 1;
                    piVar12 = piVar12 + 4;
                  } while (uVar11 != 0);
                }
                pVVar6 = (VirtualInvokeData *)
                         il2cpp_codegen_get_interface_invoke_data(pSVar13,_DAT_01ed88e0,0);
LAB_00ebfdb8:
                iVar4 = (*pVVar6->methodPtr)(pSVar13,pVVar6->method);
                if ((pSVar5 != (System_Text_StringBuilder_o *)0x0) &&
                   (pSVar5 = System_Text_StringBuilder__Append(pSVar5,iVar4,(MethodInfo *)0x0),
                   pSVar5 != (System_Text_StringBuilder_o *)0x0)) {
                    /* WARNING: Could not recover jumptable at 0x00ebfdf0. Too many branches */
                    /* WARNING: Treating indirect jump as call */
                  pSVar7 = (System_String_o *)
                           (*(pSVar5->klass->vtable)._3_ToString.methodPtr)
                                     (pSVar5,(pSVar5->klass->vtable)._3_ToString.method);
                  return pSVar7;
                }
              }
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<>c$$<.cctor>b__44_0  @ VA 0xEBFDF8 (file offset 0xEBBDF8)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager___c____cctor_b__44_0 (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o* __this, EuphoriaGames_DeathPark_Utils_Promise_o* it, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c__<_cctor>b__44_0
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o *__this,
               EuphoriaGames_DeathPark_Utils_Promise_o *it,MethodInfo *method)

{
  if (it != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
    EuphoriaGames_DeathPark_Utils_Promise__Cancel(it,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<>c$$<.cctor>b__44_1  @ VA 0xEBFE10 (file offset 0xEBBE10)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager___c____cctor_b__44_1 (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o* __this, EuphoriaGames_DeathPark_Utils_Promise_o* it, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c__<_cctor>b__44_1
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o *__this,
               EuphoriaGames_DeathPark_Utils_Promise_o *it,MethodInfo *method)

{
  if (it != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
    EuphoriaGames_DeathPark_Utils_Promise__Cancel(it,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<>c$$<.cctor>b__44_2  @ VA 0xEBFE28 (file offset 0xEBBE28)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager___c____cctor_b__44_2 (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o* __this, EuphoriaGames_DeathPark_Utils_Promise_o* it, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c__<_cctor>b__44_2
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o *__this,
               EuphoriaGames_DeathPark_Utils_Promise_o *it,MethodInfo *method)

{
  if (it != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
    EuphoriaGames_DeathPark_Utils_Promise__Cancel(it,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<>c$$<.cctor>b__44_3  @ VA 0xEBFE40 (file offset 0xEBBE40)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager___c____cctor_b__44_3 (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o* __this, EuphoriaGames_DeathPark_Billing_BillingPurchasePromise_o* it, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c__<_cctor>b__44_3
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o *__this,
               EuphoriaGames_DeathPark_Billing_BillingPurchasePromise_o *it,MethodInfo *method)

{
  if ((bRam000000000205a78c & 1) == 0) {
    __this = (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o *)
             il2cpp_codegen_initialize_runtime_metadata
                       (&Method_EuphoriaGames_DeathPark_Utils_Promise<PendingOrder>_Cancel__);
    bRam000000000205a78c = 1;
  }
  if (it != (EuphoriaGames_DeathPark_Billing_BillingPurchasePromise_o *)0x0) {
    EuphoriaGames_DeathPark_Utils_Promise<__Il2CppFullySharedGenericType>__Cancel
              ((EuphoriaGames_DeathPark_Utils_Promise_T__o *)it,
               _Method_EuphoriaGames_DeathPark_Utils_Promise<PendingOrder>_Cancel__);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<>c$$<.cctor>b__44_4  @ VA 0xEBFE90 (file offset 0xEBBE90)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager___c____cctor_b__44_4 (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o* __this, EuphoriaGames_DeathPark_Utils_Promise_o* it, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c__<_cctor>b__44_4
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c_o *__this,
               EuphoriaGames_DeathPark_Utils_Promise_o *it,MethodInfo *method)

{
  if (it != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
    EuphoriaGames_DeathPark_Utils_Promise__Cancel(it,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<>c__DisplayClass32_0$$.ctor  @ VA 0xEBFEA8 (file offset 0xEBBEA8)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager___c__DisplayClass32_0___ctor (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c__DisplayClass32_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c__DisplayClass32_0___ctor
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c__DisplayClass32_0_o *__this,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<>c__DisplayClass32_0$$<RestorePurchases>b__0  @ VA 0xEBFEB0 (file offset 0xEBBEB0)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager___c__DisplayClass32_0___RestorePurchases_b__0 (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c__DisplayClass32_0_o* __this, bool result, System_String_o* errorMessage, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c__DisplayClass32_0__<RestorePurchases>b__0
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c__DisplayClass32_0_o *__this,
               bool result,System_String_o *errorMessage,MethodInfo *method)

{
  EuphoriaGames_DeathPark_Utils_EnumErrorPromise_PurchaseFailureReason__o *pEVar1;
  System_Object_array *args;
  long lVar2;
  undefined8 uVar3;
  ulong uVar4;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this_00;
  
  if ((bRam000000000205a78d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7833);
    bRam000000000205a78d = 1;
  }
  if (result) {
    pEVar1 = (__this->fields).promise;
    if (pEVar1 != (EuphoriaGames_DeathPark_Utils_EnumErrorPromise_PurchaseFailureReason__o *)0x0) {
      EuphoriaGames_DeathPark_Utils_Promise__TryResolve
                ((EuphoriaGames_DeathPark_Utils_Promise_o *)pEVar1,(MethodInfo *)0x0);
      return;
    }
  }
  else {
    if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_00 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
                **(undefined8 **)
                  (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
    args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
    if (args != (System_Object_array *)0x0) {
      if ((_StringLiteral_7833 != (Il2CppObject *)0x0) &&
         (lVar2 = il2cpp_codegen_isinst(_StringLiteral_7833,(((args->obj).klass)->_1).element_class)
         , lVar2 == 0)) {
LAB_00ebfff8:
        uVar3 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(uVar3,0);
      }
      uVar4 = (ulong)(uint)args->max_length;
      if (uVar4 != 0) {
        args->m_Items[0] = _StringLiteral_7833;
        if (errorMessage != (System_String_o *)0x0) {
          lVar2 = il2cpp_codegen_isinst(errorMessage,(((args->obj).klass)->_1).element_class);
          if (lVar2 == 0) goto LAB_00ebfff8;
          uVar4 = args->max_length;
        }
        if ((uVar4 & 0xfffffffe) != 0) {
          args->m_Items[1] = (Il2CppObject *)errorMessage;
          if (__this_00 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
            EuphoriaGames_DeathPark_Utils_Logger__Warn(__this_00,args,(MethodInfo *)0x0);
            pEVar1 = (__this->fields).promise;
            if (pEVar1 != (EuphoriaGames_DeathPark_Utils_EnumErrorPromise_PurchaseFailureReason__o *
                          )0x0) {
                    /* WARNING: Could not recover jumptable at 0x00ebffec. Too many branches */
                    /* WARNING: Treating indirect jump as call */
              (*(pEVar1->klass->vtable)._4_Reject.methodPtr)
                        (pEVar1,10,(pEVar1->klass->vtable)._4_Reject.method);
              return;
            }
          }
          goto LAB_00ebfff0;
        }
      }
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
  }
LAB_00ebfff0:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<ConfirmPurchase>d__31$$MoveNext  @ VA 0xEC0004 (file offset 0xEBC004)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__ConfirmPurchase_d__31__MoveNext (EuphoriaGames_DeathPark_Billing_UnityBillingManager__ConfirmPurchase_d__31_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<ConfirmPurchase>d__31__MoveNext
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager__ConfirmPurchase_d__31_o *__this
               ,MethodInfo *method)

{
  int iVar1;
  ushort uVar2;
  bool bVar3;
  System_Object_array *args;
  long lVar4;
  Il2CppMethodPointer *ppIVar5;
  long *plVar6;
  undefined8 *puVar7;
  EuphoriaGames_DeathPark_Utils_Promise_o *pEVar8;
  UnityEngine_Purchasing_StoreController_o *__this_00;
  System_Threading_Tasks_Task_o *pSVar9;
  undefined8 uVar10;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *method_00;
  UnityEngine_Purchasing_PendingOrder_o *pUVar11;
  UnityEngine_Purchasing_ICart_c *pUVar12;
  ulong uVar13;
  int32_t *piVar14;
  int *piVar15;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this_01;
  UnityEngine_Purchasing_ICart_o *pUVar16;
  Il2CppObject *pIVar17;
  System_Runtime_CompilerServices_TaskAwaiter_Fields SStack_38;
  
  if ((bRam000000000205a78e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_UnityBillingManager_<ConfirmPurchase>d__31>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede010);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8948);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0550);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3322);
    bRam000000000205a78e = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  SStack_38.m_task = (System_Threading_Tasks_Task_o *)0x0;
  if (iVar1 == 0) {
    SStack_38.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
LAB_00ec00e4:
    System_Runtime_CompilerServices_TaskAwaiter__GetResult
              ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0);
  }
  else {
    if (iVar1 == 1) {
      SStack_38.m_task = (__this->fields).__u__1.fields.m_task;
      (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
      (__this->fields).__1__state = -1;
      goto LAB_00ec0320;
    }
    if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init
                (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
    }
    __this_01 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
                **(undefined8 **)
                  (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
    args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
    if (args == (System_Object_array *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if ((_StringLiteral_3322 != (Il2CppObject *)0x0) &&
       (lVar4 = il2cpp_codegen_isinst(_StringLiteral_3322,(((args->obj).klass)->_1).element_class),
       lVar4 == 0)) {
      uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar10,0);
    }
    if ((int)args->max_length == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    args->m_Items[0] = _StringLiteral_3322;
    pUVar11 = (__this->fields).order;
    if (pUVar11 == (UnityEngine_Purchasing_PendingOrder_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pUVar16 = (pUVar11->fields).super._CartOrdered_k__BackingField;
    if (pUVar16 == (UnityEngine_Purchasing_ICart_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pUVar12 = pUVar16->klass;
    uVar2._0_1_ = (pUVar12->_2).rank;
    uVar2._1_1_ = (pUVar12->_2).minimumAlignment;
    uVar13 = (ulong)uVar2;
    if (uVar13 != 0) {
      piVar14 = &((pUVar12->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2))->interfaceType == _DAT_01ede010) {
          ppIVar5 = &pUVar12->vtable[*piVar14].methodPtr;
          goto LAB_00ec01c0;
        }
        uVar13 = uVar13 - 1;
        piVar14 = piVar14 + 4;
      } while (uVar13 != 0);
    }
    ppIVar5 = (Il2CppMethodPointer *)
              il2cpp_codegen_get_interface_invoke_data(pUVar16,_DAT_01ede010,0);
LAB_00ec01c0:
    plVar6 = (long *)(**ppIVar5)(pUVar16,(MethodInfo *)ppIVar5[1]);
    if (plVar6 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    lVar4 = *plVar6;
    uVar13 = (ulong)*(ushort *)(lVar4 + 0x12e);
    if (uVar13 != 0) {
      piVar15 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
      do {
        if (*(long *)(piVar15 + -2) == _DAT_01ed8948) {
          puVar7 = (undefined8 *)(lVar4 + (long)*piVar15 * 0x10 + 0x138);
          goto LAB_00ec0228;
        }
        uVar13 = uVar13 - 1;
        piVar15 = piVar15 + 4;
      } while (uVar13 != 0);
    }
    puVar7 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar6,_DAT_01ed8948,0);
LAB_00ec0228:
    lVar4 = (*(code *)*puVar7)(plVar6,0,puVar7[1]);
    if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if (*(long *)(lVar4 + 0x10) == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    lVar4 = *(long *)(*(long *)(lVar4 + 0x10) + 0x10);
    if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pIVar17 = *(Il2CppObject **)(lVar4 + 0x10);
    if ((pIVar17 != (Il2CppObject *)0x0) &&
       (lVar4 = il2cpp_codegen_isinst(pIVar17,(((args->obj).klass)->_1).element_class), lVar4 == 0))
    {
      uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar10,0);
    }
    if ((args->max_length & 0xfffffffe) == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    args->m_Items[1] = pIVar17;
    if (__this_01 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    EuphoriaGames_DeathPark_Utils_Logger__Trace(__this_01,args,(MethodInfo *)0x0);
    if (*(char *)(*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
                 0x1b) == '\0') {
      method_00 = extraout_x1_00;
      if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
        method_00 = extraout_x1_01;
      }
      pSVar9 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__ConnectAsync(5000,method_00);
      if (pSVar9 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      SStack_38.m_task =
           (System_Threading_Tasks_Task_o *)
           System_Threading_Tasks_Task__GetAwaiter(pSVar9,(MethodInfo *)0x0);
      bVar3 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                        ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0
                        );
      lVar4 = _DAT_01edbbc8;
      if (!bVar3) {
        (__this->fields).__1__state = 0;
        (__this->fields).__u__1.fields.m_task = SStack_38.m_task;
        if (*(int *)(lVar4 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                  (&(__this->fields).__t__builder,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_38,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                   _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_UnityBillingManager_<ConfirmPurchase>d__31>__
                  );
        return;
      }
      goto LAB_00ec00e4;
    }
  }
  pEVar8 = (EuphoriaGames_DeathPark_Utils_Promise_o *)il2cpp_codegen_object_new(_DAT_01ee0550);
  EuphoriaGames_DeathPark_Utils_Promise___ctor(pEVar8,(MethodInfo *)0x0);
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = *(UnityEngine_Purchasing_StoreController_o **)
               (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
               0x10);
  *(EuphoriaGames_DeathPark_Utils_Promise_o **)
   (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x40) = pEVar8
  ;
  if (__this_00 == (UnityEngine_Purchasing_StoreController_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  UnityEngine_Purchasing_StoreController__ConfirmPurchase
            (__this_00,(__this->fields).order,(MethodInfo *)0x0);
  pEVar8 = *(EuphoriaGames_DeathPark_Utils_Promise_o **)
            (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x40)
  ;
  if (pEVar8 == (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  pSVar9 = EuphoriaGames_DeathPark_Utils_Promise__get_Task(pEVar8,(MethodInfo *)0x0);
  if (pSVar9 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  SStack_38.m_task =
       (System_Threading_Tasks_Task_o *)
       System_Threading_Tasks_Task__GetAwaiter(pSVar9,(MethodInfo *)0x0);
  bVar3 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                    ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0);
  lVar4 = _DAT_01edbbc8;
  if (!bVar3) {
    (__this->fields).__1__state = 1;
    (__this->fields).__u__1.fields.m_task = SStack_38.m_task;
    if (*(int *)(lVar4 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
              (&(__this->fields).__t__builder,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_38,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
               _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_UnityBillingManager_<ConfirmPurchase>d__31>__
              );
    return;
  }
LAB_00ec0320:
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0);
  lVar4 = _DAT_01edbbc8;
  (__this->fields).__1__state = -2;
  if (*(int *)(lVar4 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<ConfirmPurchase>d__31$$SetStateMachine  @ VA 0xEC0574 (file offset 0xEBC574)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__ConfirmPurchase_d__31__SetStateMachine (EuphoriaGames_DeathPark_Billing_UnityBillingManager__ConfirmPurchase_d__31_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<ConfirmPurchase>d__31__SetStateMachine
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager__ConfirmPurchase_d__31_o *__this
               ,System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,
               MethodInfo *method)

{
  if ((bRam000000000205a78f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a78f = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<FetchPurchasesBestEffort>d__22$$MoveNext  @ VA 0xEC05DC (file offset 0xEBC5DC)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__FetchPurchasesBestEffort_d__22__MoveNext (EuphoriaGames_DeathPark_Billing_UnityBillingManager__FetchPurchasesBestEffort_d__22_o __this, const MethodInfo* method);

/* WARNING: Removing unreachable block (ram,0x00ec07d8) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Restarted to delay deadcode elimination for space: stack */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<FetchPurchasesBestEffort>d__22__MoveNext
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager__FetchPurchasesBestEffort_d__22_o
                *__this,MethodInfo *method)

{
  long lVar1;
  bool bVar2;
  MethodInfo *method_00;
  System_Threading_Tasks_Task_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  Il2CppMethodPointer pIVar3;
  int iVar4;
  System_Runtime_CompilerServices_TaskAwaiter_Fields SStack_48;
  int iStack_34;
  
  if ((bRam000000000205a790 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_UnityBillingManager_<FetchPurchasesBestEffort>d__22>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    bRam000000000205a790 = 1;
    method = extraout_x1;
  }
  iStack_34 = (__this->fields).__1__state;
  SStack_48.m_task = (System_Threading_Tasks_Task_o *)0x0;
  if (iStack_34 == 0) {
LAB_00ec0738:
    SStack_48.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    iStack_34 = -1;
    (__this->fields).__1__state = -1;
LAB_00ec0750:
    System_Runtime_CompilerServices_TaskAwaiter__GetResult
              ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_48,(MethodInfo *)0x0);
    iVar4 = 0xb;
  }
  else {
    if (*(int *)((long)&_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo[2].parameters
                + 4) == 0) {
      il2cpp_codegen_runtime_class_init
                (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
      method = extraout_x1_00;
    }
    pIVar3 = _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo[2].virtualMethodPointer;
    if (pIVar3[0x19] != (Il2CppMethodPointer)0x0) goto LAB_00ec079c;
    if (*(int *)((long)&_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo[2].parameters
                + 4) == 0) {
      il2cpp_codegen_runtime_class_init
                (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
      pIVar3 = _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo[2].virtualMethodPointer
      ;
      method = extraout_x1_01;
    }
    if (pIVar3[0x1a] != (Il2CppMethodPointer)0x0) goto LAB_00ec079c;
    if (*(int *)((long)&_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo[2].parameters
                + 4) == 0) {
      il2cpp_codegen_runtime_class_init
                (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
      pIVar3 = _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo[2].virtualMethodPointer
      ;
      method = extraout_x1_02;
    }
    method_00 = _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo;
    pIVar3[0x1a] = (code)0x1;
    if (iStack_34 == 0) goto LAB_00ec0738;
    if (*(int *)((long)&method_00[2].parameters + 4) == 0) {
      method_00 = (MethodInfo *)il2cpp_codegen_runtime_class_init(method_00,method);
    }
    __this_00 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__FetchPurchasesAsync(method_00);
    if (__this_00 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_48.m_task =
         (System_Threading_Tasks_Task_o *)
         System_Threading_Tasks_Task__GetAwaiter(__this_00,(MethodInfo *)0x0);
    bVar2 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_48,(MethodInfo *)0x0);
    lVar1 = _DAT_01edbbc8;
    if (bVar2) goto LAB_00ec0750;
    iStack_34 = 0;
    (__this->fields).__1__state = 0;
    (__this->fields).__u__1.fields.m_task = SStack_48.m_task;
    if (*(int *)(lVar1 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
              (&(__this->fields).__t__builder,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_48,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
               _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_UnityBillingManager_<FetchPurchasesBestEffort>d__22>__
              );
    iVar4 = 8;
  }
  if (iStack_34 < 0) {
    if (*(int *)((long)&_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo[2].parameters
                + 4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo[2].virtualMethodPointer[0x1a] =
         (code)0x0;
  }
  if ((iVar4 != 0) && (iVar4 != 0xb)) {
    return;
  }
LAB_00ec079c:
  lVar1 = _DAT_01edbbc8;
  (__this->fields).__1__state = -2;
  if (*(int *)(lVar1 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<FetchPurchasesBestEffort>d__22$$SetStateMachine  @ VA 0xEC0AC0 (file offset 0xEBCAC0)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__FetchPurchasesBestEffort_d__22__SetStateMachine (EuphoriaGames_DeathPark_Billing_UnityBillingManager__FetchPurchasesBestEffort_d__22_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<FetchPurchasesBestEffort>d__22__SetStateMachine
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager__FetchPurchasesBestEffort_d__22_o
                *__this,System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,
               MethodInfo *method)

{
  if ((bRam000000000205a791 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a791 = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<InitializeInternal>d__18$$MoveNext  @ VA 0xEC0B28 (file offset 0xEBCB28)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__InitializeInternal_d__18__MoveNext (EuphoriaGames_DeathPark_Billing_UnityBillingManager__InitializeInternal_d__18_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<InitializeInternal>d__18__MoveNext
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager__InitializeInternal_d__18_o
                *__this,MethodInfo *method)

{
  int iVar1;
  undefined8 uVar2;
  long lVar3;
  bool bVar4;
  UnityEngine_Purchasing_StoreController_o *pUVar5;
  System_Action_o *value;
  System_Action_StoreConnectionFailureDescription__o *value_00;
  System_Action_List_Product___o *value_01;
  System_Action_ProductFetchFailed__o *value_02;
  System_Action_Orders__o *value_03;
  System_Action_PurchasesFetchFailureDescription__o *value_04;
  System_Action_PendingOrder__o *value_05;
  System_Action_Order__o *value_06;
  System_Action_FailedOrder__o *value_07;
  System_Action_DeferredOrder__o *value_08;
  MethodInfo *method_00;
  System_Threading_Tasks_Task_o *pSVar6;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *extraout_x1_03;
  MethodInfo *extraout_x1_04;
  MethodInfo *extraout_x1_05;
  MethodInfo *extraout_x1_06;
  MethodInfo *pMVar7;
  System_Collections_Generic_List_ProductDefinition__o *definitions;
  System_Runtime_CompilerServices_TaskAwaiter_Fields SStack_28;
  
  if ((bRam000000000205a792 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5bd8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d98);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5dd8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c78);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d88);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d90);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5ca0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5df8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e50);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_UnityBillingManager_<InitializeInternal>d__18>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_OnProductsFetchFailed__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_OnProductsFetched__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_OnPurchaseConfirmed__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_OnPurchaseDeferred__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_OnPurchaseFailed__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_OnPurchasePending__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_OnPurchasesFetchFailed__)
    ;
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_OnPurchasesFetched__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_OnStoreConnected__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_OnStoreDisconnected__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5366);
    bRam000000000205a792 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  SStack_28.m_task = (System_Threading_Tasks_Task_o *)0x0;
  if (iVar1 == 0) {
    SStack_28.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
LAB_00ec1054:
    System_Runtime_CompilerServices_TaskAwaiter__GetResult
              ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_28,(MethodInfo *)0x0);
    definitions = (__this->fields).definitions;
    pMVar7 = extraout_x1_03;
    if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      pMVar7 = extraout_x1_04;
    }
    pSVar6 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__FetchProductsAsync
                       (definitions,pMVar7);
    if (pSVar6 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_28.m_task =
         (System_Threading_Tasks_Task_o *)
         System_Threading_Tasks_Task__GetAwaiter(pSVar6,(MethodInfo *)0x0);
    bVar4 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_28,(MethodInfo *)0x0);
    lVar3 = _DAT_01edbbc8;
    if (!bVar4) {
      (__this->fields).__u__1.fields.m_task = SStack_28.m_task;
      (__this->fields).__1__state = 1;
      if (*(int *)(lVar3 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_28,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_UnityBillingManager_<InitializeInternal>d__18>__
                );
      return;
    }
  }
  else {
    if (iVar1 != 1) {
      if (iVar1 == 2) {
        SStack_28.m_task = (__this->fields).__u__1.fields.m_task;
        (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
        (__this->fields).__1__state = -1;
        goto LAB_00ec10f8;
      }
      if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
        method = extraout_x1_00;
      }
      if (*(long *)(*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8)
                   + 0x10) == 0) {
        pUVar5 = UnityEngine_Purchasing_UnityIAPServices__StoreController
                           ((System_String_o *)0x0,(MethodInfo *)0x0);
        if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        uVar2 = _DAT_01edb680;
        *(UnityEngine_Purchasing_StoreController_o **)
         (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x10) =
             pUVar5;
        value = (System_Action_o *)il2cpp_codegen_object_new(uVar2);
        System_Action___ctor();
        if (pUVar5 == (UnityEngine_Purchasing_StoreController_o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        UnityEngine_Purchasing_StoreController__add_OnStoreConnected(pUVar5,value,(MethodInfo *)0x0)
        ;
        pUVar5 = *(UnityEngine_Purchasing_StoreController_o **)
                  (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
                  0x10);
        value_00 = (System_Action_StoreConnectionFailureDescription__o *)
                   il2cpp_codegen_object_new(_DAT_01ed5e50);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pUVar5 == (UnityEngine_Purchasing_StoreController_o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        UnityEngine_Purchasing_StoreController__add_OnStoreDisconnected
                  (pUVar5,value_00,(MethodInfo *)0x0);
        pUVar5 = *(UnityEngine_Purchasing_StoreController_o **)
                  (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
                  0x10);
        value_01 = (System_Action_List_Product___o *)il2cpp_codegen_object_new(_DAT_01ed5bd8);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pUVar5 == (UnityEngine_Purchasing_StoreController_o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        UnityEngine_Purchasing_StoreController__add_OnProductsFetched
                  (pUVar5,value_01,(MethodInfo *)0x0);
        pUVar5 = *(UnityEngine_Purchasing_StoreController_o **)
                  (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
                  0x10);
        value_02 = (System_Action_ProductFetchFailed__o *)il2cpp_codegen_object_new(_DAT_01ed5dd8);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pUVar5 == (UnityEngine_Purchasing_StoreController_o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        UnityEngine_Purchasing_StoreController__add_OnProductsFetchFailed
                  (pUVar5,value_02,(MethodInfo *)0x0);
        pUVar5 = *(UnityEngine_Purchasing_StoreController_o **)
                  (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
                  0x10);
        value_03 = (System_Action_Orders__o *)il2cpp_codegen_object_new(_DAT_01ed5d90);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pUVar5 == (UnityEngine_Purchasing_StoreController_o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        UnityEngine_Purchasing_StoreController__add_OnPurchasesFetched
                  (pUVar5,value_03,(MethodInfo *)0x0);
        pUVar5 = *(UnityEngine_Purchasing_StoreController_o **)
                  (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
                  0x10);
        value_04 = (System_Action_PurchasesFetchFailureDescription__o *)
                   il2cpp_codegen_object_new(_DAT_01ed5df8);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pUVar5 == (UnityEngine_Purchasing_StoreController_o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        UnityEngine_Purchasing_StoreController__add_OnPurchasesFetchFailed
                  (pUVar5,value_04,(MethodInfo *)0x0);
        pUVar5 = *(UnityEngine_Purchasing_StoreController_o **)
                  (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
                  0x10);
        value_05 = (System_Action_PendingOrder__o *)il2cpp_codegen_object_new(_DAT_01ed5d98);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pUVar5 == (UnityEngine_Purchasing_StoreController_o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        UnityEngine_Purchasing_StoreController__add_OnPurchasePending
                  (pUVar5,value_05,(MethodInfo *)0x0);
        pUVar5 = *(UnityEngine_Purchasing_StoreController_o **)
                  (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
                  0x10);
        value_06 = (System_Action_Order__o *)il2cpp_codegen_object_new(_DAT_01ed5d88);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pUVar5 == (UnityEngine_Purchasing_StoreController_o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        UnityEngine_Purchasing_StoreController__add_OnPurchaseConfirmed
                  (pUVar5,value_06,(MethodInfo *)0x0);
        pUVar5 = *(UnityEngine_Purchasing_StoreController_o **)
                  (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
                  0x10);
        value_07 = (System_Action_FailedOrder__o *)il2cpp_codegen_object_new(_DAT_01ed5ca0);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pUVar5 == (UnityEngine_Purchasing_StoreController_o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        UnityEngine_Purchasing_StoreController__add_OnPurchaseFailed
                  (pUVar5,value_07,(MethodInfo *)0x0);
        pUVar5 = *(UnityEngine_Purchasing_StoreController_o **)
                  (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
                  0x10);
        value_08 = (System_Action_DeferredOrder__o *)il2cpp_codegen_object_new(_DAT_01ed5c78);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pUVar5 == (UnityEngine_Purchasing_StoreController_o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        UnityEngine_Purchasing_StoreController__add_OnPurchaseDeferred
                  (pUVar5,value_08,(MethodInfo *)0x0);
        EuphoriaGames_DeathPark_Billing_UnityBillingManager__RegisterLoggingFormatters(method_00);
        method = extraout_x1_01;
      }
      if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
        method = extraout_x1_02;
      }
      pSVar6 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__ConnectAsync(0,method);
      if (pSVar6 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      SStack_28.m_task =
           (System_Threading_Tasks_Task_o *)
           System_Threading_Tasks_Task__GetAwaiter(pSVar6,(MethodInfo *)0x0);
      bVar4 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                        ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_28,(MethodInfo *)0x0
                        );
      if (!bVar4) {
        (__this->fields).__1__state = 0;
        lVar3 = _DAT_01edbbc8;
        (__this->fields).__u__1.fields.m_task = SStack_28.m_task;
        if (*(int *)(lVar3 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                  (&(__this->fields).__t__builder,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_28,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                   _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_UnityBillingManager_<InitializeInternal>d__18>__
                  );
        return;
      }
      goto LAB_00ec1054;
    }
    SStack_28.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
  }
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_28,(MethodInfo *)0x0);
  pMVar7 = extraout_x1_05;
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    pMVar7 = extraout_x1_06;
  }
  pSVar6 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__FetchPurchasesBestEffort
                     (_StringLiteral_5366,pMVar7);
  if (pSVar6 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  SStack_28.m_task =
       (System_Threading_Tasks_Task_o *)
       System_Threading_Tasks_Task__GetAwaiter(pSVar6,(MethodInfo *)0x0);
  bVar4 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                    ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_28,(MethodInfo *)0x0);
  lVar3 = _DAT_01edbbc8;
  if (!bVar4) {
    (__this->fields).__u__1.fields.m_task = SStack_28.m_task;
    (__this->fields).__1__state = 2;
    if (*(int *)(lVar3 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
              (&(__this->fields).__t__builder,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_28,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
               _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_UnityBillingManager_<InitializeInternal>d__18>__
              );
    return;
  }
LAB_00ec10f8:
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_28,(MethodInfo *)0x0);
  (__this->fields).__1__state = -2;
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<InitializeInternal>d__18$$SetStateMachine  @ VA 0xEC1368 (file offset 0xEBD368)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__InitializeInternal_d__18__SetStateMachine (EuphoriaGames_DeathPark_Billing_UnityBillingManager__InitializeInternal_d__18_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<InitializeInternal>d__18__SetStateMachine
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager__InitializeInternal_d__18_o
                *__this,System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,
               MethodInfo *method)

{
  if ((bRam000000000205a793 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a793 = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<PurchaseProduct>d__29$$MoveNext  @ VA 0xEC13D0 (file offset 0xEBD3D0)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct_d__29__MoveNext (EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct_d__29_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<PurchaseProduct>d__29__MoveNext
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct_d__29_o *__this
               ,MethodInfo *method)

{
  int iVar1;
  long lVar2;
  bool bVar3;
  UnityEngine_Purchasing_Product_o *product;
  System_Threading_Tasks_Task_PendingOrder__o *__this_00;
  EuphoriaGames_DeathPark_Billing_BillingPurchaseException_o *__this_01;
  undefined8 uVar4;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *method_00;
  MethodInfo *in_x2;
  MethodInfo_F905DC *in_x3;
  System_String_o *storeId;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar5;
  System_Runtime_CompilerServices_TaskAwaiter_TResult__Fields SStack_38;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_28;
  
  if ((bRam000000000205a794 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_AwaitUnsafeOnCompleted<TaskAwaiter<PendingOrder>,_UnityBillingManager_<PurchaseProduct>d__29>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_SetResult__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6108);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<PendingOrder>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<PendingOrder>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<PendingOrder>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    bRam000000000205a794 = 1;
    method = extraout_x1;
  }
  SStack_38.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
  if ((__this->fields).__1__state == 0) {
    SStack_38.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    storeId = (__this->fields).storeId;
    if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      method = extraout_x1_00;
    }
    product = EuphoriaGames_DeathPark_Billing_UnityBillingManager__FindProduct(storeId,method);
    if (product == (UnityEngine_Purchasing_Product_o *)0x0) {
      il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edbe70);
      __this_01 = (EuphoriaGames_DeathPark_Billing_BillingPurchaseException_o *)
                  il2cpp_codegen_object_new();
      EuphoriaGames_DeathPark_Billing_BillingPurchaseException___ctor(__this_01,2,in_x2);
      uVar4 = il2cpp_codegen_initialize_runtime_metadata_b
                        (&
                         Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<PurchaseProduct>d__29_MoveNext__
                        );
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(__this_01,uVar4);
    }
    method_00 = extraout_x1_01;
    if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      method_00 = extraout_x1_02;
    }
    __this_00 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct
                          (product,method_00);
    if (__this_00 == (System_Threading_Tasks_Task_PendingOrder__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_38.m_task =
         (System_Threading_Tasks_Task_TResult__o *)
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   ((System_Threading_Tasks_Task_TResult__o *)__this_00,
                    _Method_System_Threading_Tasks_Task<PendingOrder>_GetAwaiter__);
    bVar3 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&SStack_38,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<PendingOrder>_get_IsCompleted__
                      );
    lVar2 = _DAT_01ed6108;
    if (!bVar3) {
      (__this->fields).__1__state = 0;
      (__this->fields).__u__1.fields.m_task = SStack_38.m_task;
      if (*(int *)(lVar2 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                 &(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_38,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_AwaitUnsafeOnCompleted<TaskAwaiter<PendingOrder>,_UnityBillingManager_<PurchaseProduct>d__29>__
                );
      return;
    }
  }
  UVar5 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                    ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&SStack_38,
                     (MethodInfo_10646A8 *)&stack0xffffffffffffffd8);
  lVar2 = _DAT_01ed6108;
  iVar1 = *(int *)(_DAT_01ed6108 + 0xe4);
  (__this->fields).__1__state = -2;
  if (iVar1 == 0) {
    il2cpp_codegen_runtime_class_init(lVar2,UVar5.monitor);
  }
  UVar5.monitor =
       _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_SetResult__;
  UVar5.klass = pUStack_28;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetResult
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,UVar5,in_x3);
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<PurchaseProduct>d__29$$SetStateMachine  @ VA 0xEC16A8 (file offset 0xEBD6A8)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct_d__29__SetStateMachine (EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct_d__29_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<PurchaseProduct>d__29__SetStateMachine
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct_d__29_o *__this
               ,System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,
               MethodInfo *method)

{
  if ((bRam000000000205a795 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_SetStateMachine__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6108);
    bRam000000000205a795 = 1;
  }
  if (*(int *)(_DAT_01ed6108 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetStateMachine
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,stateMachine,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_SetStateMachine__
            );
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<PurchaseProduct>d__30$$MoveNext  @ VA 0xEC1724 (file offset 0xEBD724)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct_d__30__MoveNext (EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct_d__30_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<PurchaseProduct>d__30__MoveNext
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct_d__30_o *__this
               ,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  System_Object_array *args;
  long lVar3;
  System_Threading_Tasks_Task_o *pSVar4;
  EuphoriaGames_DeathPark_Billing_BillingPurchasePromise_o *__this_00;
  UnityEngine_Purchasing_StoreController_o *__this_01;
  EuphoriaGames_DeathPark_Utils_Promise_T__o *__this_02;
  System_Threading_Tasks_Task_T__o *__this_03;
  EuphoriaGames_DeathPark_Billing_BillingPurchaseException_o *__this_04;
  undefined8 uVar5;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *extraout_x1_03;
  MethodInfo *extraout_x1_04;
  MethodInfo *method_00;
  MethodInfo *in_x2;
  MethodInfo_F905DC *in_x3;
  ulong uVar6;
  UnityEngine_Purchasing_Product_o *pUVar7;
  UnityEngine_Purchasing_ProductDefinition_o *pUVar8;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this_05;
  System_String_o *pSVar9;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar10;
  undefined1 auStack_48 [16];
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_38;
  
  if ((bRam000000000205a796 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_AwaitUnsafeOnCompleted<TaskAwaiter<PendingOrder>,_UnityBillingManager_<PurchaseProduct>d__30>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_AwaitUnsafeOnCompleted<TaskAwaiter,_UnityBillingManager_<PurchaseProduct>d__30>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_SetResult__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6108);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbe78);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<PendingOrder>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<PendingOrder>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<PendingOrder>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<PendingOrder>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7568);
    bRam000000000205a796 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  auStack_48._0_8_ = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  auStack_48._8_8_ = (System_Threading_Tasks_Task_o *)0x0;
  if (iVar1 == 0) {
    auStack_48._8_8_ = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
LAB_00ec1840:
    System_Runtime_CompilerServices_TaskAwaiter__GetResult
              ((System_Runtime_CompilerServices_TaskAwaiter_o)((long)auStack_48 + 8),
               (MethodInfo *)0x0);
    method_00 = extraout_x1_00;
LAB_00ec194c:
    if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      method_00 = extraout_x1_03;
    }
    pSVar4 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__FetchPurchasesBestEffort
                       (_StringLiteral_7568,method_00);
    if (pSVar4 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    auStack_48._8_8_ = System_Threading_Tasks_Task__GetAwaiter(pSVar4,(MethodInfo *)0x0);
    bVar2 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_o)((long)auStack_48 + 8),
                       (MethodInfo *)0x0);
    lVar3 = _DAT_01ed6108;
    if (!bVar2) {
      (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)auStack_48._8_8_;
      (__this->fields).__1__state = 1;
      if (*(int *)(lVar3 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                 &(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)(auStack_48 + 8),
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_AwaitUnsafeOnCompleted<TaskAwaiter,_UnityBillingManager_<PurchaseProduct>d__30>__
                );
      return;
    }
  }
  else {
    if (iVar1 != 1) {
      if (iVar1 == 2) {
        auStack_48._0_8_ = (__this->fields).__u__2.fields.m_task;
        (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
        (__this->fields).__1__state = -1;
        goto LAB_00ec1a3c;
      }
      if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init
                  (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
      }
      __this_05 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
                  **(undefined8 **)
                    (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8);
      args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
      if (args == (System_Object_array *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      if ((_StringLiteral_7568 != (System_String_o *)0x0) &&
         (lVar3 = il2cpp_codegen_isinst(_StringLiteral_7568,(((args->obj).klass)->_1).element_class)
         , lVar3 == 0)) {
        uVar5 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(uVar5,0);
      }
      uVar6 = (ulong)(uint)args->max_length;
      if (uVar6 == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      args->m_Items[0] = (Il2CppObject *)_StringLiteral_7568;
      pUVar7 = (__this->fields).product;
      if (pUVar7 == (UnityEngine_Purchasing_Product_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      pUVar8 = (pUVar7->fields)._definition_k__BackingField;
      if (pUVar8 == (UnityEngine_Purchasing_ProductDefinition_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      pSVar9 = (pUVar8->fields)._id_k__BackingField;
      if (pSVar9 != (System_String_o *)0x0) {
        lVar3 = il2cpp_codegen_isinst(pSVar9,(((args->obj).klass)->_1).element_class);
        if (lVar3 == 0) {
          uVar5 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_exception(uVar5,0);
        }
        uVar6 = args->max_length;
      }
      if ((uVar6 & 0xfffffffe) == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      args->m_Items[1] = (Il2CppObject *)pSVar9;
      if (__this_05 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      in_x2 = (MethodInfo *)0x0;
      EuphoriaGames_DeathPark_Utils_Logger__Trace(__this_05,args,(MethodInfo *)0x0);
      pUVar7 = (__this->fields).product;
      if (pUVar7 == (UnityEngine_Purchasing_Product_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      if ((pUVar7->fields)._availableToPurchase_k__BackingField == false) {
        il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edbe70);
        __this_04 = (EuphoriaGames_DeathPark_Billing_BillingPurchaseException_o *)
                    il2cpp_codegen_object_new();
        EuphoriaGames_DeathPark_Billing_BillingPurchaseException___ctor(__this_04,2,in_x2);
        uVar5 = il2cpp_codegen_initialize_runtime_metadata_b
                          (&
                           Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<PurchaseProduct>d__30_MoveNext__
                          );
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(__this_04,uVar5);
      }
      method_00 = extraout_x1_01;
      if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
        method_00 = extraout_x1_02;
      }
      if (*(char *)(*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8)
                   + 0x1b) == '\0') {
        if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
          method_00 = extraout_x1_04;
        }
        pSVar4 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__ConnectAsync(5000,method_00);
        if (pSVar4 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        auStack_48._8_8_ = System_Threading_Tasks_Task__GetAwaiter(pSVar4,(MethodInfo *)0x0);
        bVar2 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                          ((System_Runtime_CompilerServices_TaskAwaiter_o)((long)auStack_48 + 8),
                           (MethodInfo *)0x0);
        if (!bVar2) {
          (__this->fields).__1__state = 0;
          lVar3 = _DAT_01ed6108;
          (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)auStack_48._8_8_;
          if (*(int *)(lVar3 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                    ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                     &(__this->fields).__t__builder,
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)(auStack_48 + 8),
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                     _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_AwaitUnsafeOnCompleted<TaskAwaiter,_UnityBillingManager_<PurchaseProduct>d__30>__
                    );
          return;
        }
        goto LAB_00ec1840;
      }
      goto LAB_00ec194c;
    }
    auStack_48._8_8_ = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
  }
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)((long)auStack_48 + 8),(MethodInfo *)0x0
            );
  pUVar7 = (__this->fields).product;
  __this_00 = (EuphoriaGames_DeathPark_Billing_BillingPurchasePromise_o *)
              il2cpp_codegen_object_new(_DAT_01edbe78);
  EuphoriaGames_DeathPark_Billing_BillingPurchasePromise___ctor(__this_00,pUVar7,in_x2);
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_01 = *(UnityEngine_Purchasing_StoreController_o **)
               (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
               0x10);
  *(EuphoriaGames_DeathPark_Billing_BillingPurchasePromise_o **)
   (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) + 0x38) =
       __this_00;
  if (__this_01 == (UnityEngine_Purchasing_StoreController_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  UnityEngine_Purchasing_StoreController__PurchaseProduct
            (__this_01,(__this->fields).product,(MethodInfo *)0x0);
  __this_02 = *(EuphoriaGames_DeathPark_Utils_Promise_T__o **)
               (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
               0x38);
  if (__this_02 == (EuphoriaGames_DeathPark_Utils_Promise_T__o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  __this_03 = EuphoriaGames_DeathPark_Utils_Promise<__Il2CppFullySharedGenericType>__get_Task
                        (__this_02,
                         _Method_EuphoriaGames_DeathPark_Utils_Promise<PendingOrder>_get_Task__);
  if (__this_03 == (System_Threading_Tasks_Task_T__o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  auStack_48._0_8_ =
       System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                 ((System_Threading_Tasks_Task_TResult__o *)__this_03,
                  _Method_System_Threading_Tasks_Task<PendingOrder>_GetAwaiter__);
  bVar2 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                    ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_48,
                     _Method_System_Runtime_CompilerServices_TaskAwaiter<PendingOrder>_get_IsCompleted__
                    );
  lVar3 = _DAT_01ed6108;
  if (!bVar2) {
    (__this->fields).__u__2.fields.m_task =
         (System_Threading_Tasks_Task_TResult__o *)auStack_48._0_8_;
    (__this->fields).__1__state = 2;
    if (*(int *)(lVar3 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
              ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
               &(__this->fields).__t__builder,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_48,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
               _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_AwaitUnsafeOnCompleted<TaskAwaiter<PendingOrder>,_UnityBillingManager_<PurchaseProduct>d__30>__
              );
    return;
  }
LAB_00ec1a3c:
  UVar10 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                     ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_48,
                      (MethodInfo_10646A8 *)&stack0xffffffffffffffc8);
  (__this->fields).__1__state = -2;
  if (*(int *)(_DAT_01ed6108 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ed6108,UVar10.monitor);
  }
  UVar10.monitor =
       _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_SetResult__;
  UVar10.klass = pUStack_38;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetResult
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,UVar10,in_x3);
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<PurchaseProduct>d__30$$SetStateMachine  @ VA 0xEC1D4C (file offset 0xEBDD4C)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct_d__30__SetStateMachine (EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct_d__30_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<PurchaseProduct>d__30__SetStateMachine
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct_d__30_o *__this
               ,System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,
               MethodInfo *method)

{
  if ((bRam000000000205a797 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_SetStateMachine__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6108);
    bRam000000000205a797 = 1;
  }
  if (*(int *)(_DAT_01ed6108 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetStateMachine
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,stateMachine,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<PendingOrder>_SetStateMachine__
            );
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<RestorePurchases>d__32$$MoveNext  @ VA 0xEC1DC8 (file offset 0xEBDDC8)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__RestorePurchases_d__32__MoveNext (EuphoriaGames_DeathPark_Billing_UnityBillingManager__RestorePurchases_d__32_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<RestorePurchases>d__32__MoveNext
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager__RestorePurchases_d__32_o
                *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  int32_t iVar3;
  EuphoriaGames_DeathPark_Billing_UnityBillingManager___c__DisplayClass32_0_o *pEVar4;
  System_Object_array *args;
  long lVar5;
  EuphoriaGames_DeathPark_Utils_EnumErrorPromise_PurchaseFailureReason__o *pEVar6;
  System_Action_bool__string__o *callback;
  System_Threading_Tasks_Task_o *pSVar7;
  EuphoriaGames_DeathPark_Billing_BillingPurchaseException_o *__this_00;
  undefined8 uVar8;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *pMVar9;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this_01;
  UnityEngine_Purchasing_StoreController_o *__this_02;
  System_Runtime_CompilerServices_TaskAwaiter_Fields SStack_38;
  
  if ((bRam000000000205a798 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5f48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edba30);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_UnityBillingManager_<RestorePurchases>d__32>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_EnumErrorPromise<PurchaseFailureReason>__ctor__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6ed8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c__DisplayClass32_0_<RestorePurchases>b__0__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c__DisplayClass32_0_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7833);
    bRam000000000205a798 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  SStack_38.m_task = (System_Threading_Tasks_Task_o *)0x0;
  if (iVar1 == 0) {
    SStack_38.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
LAB_00ec1ecc:
    System_Runtime_CompilerServices_TaskAwaiter__GetResult
              ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0);
  }
  else {
    if (iVar1 == 1) {
      SStack_38.m_task = (__this->fields).__u__1.fields.m_task;
      (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
      (__this->fields).__1__state = -1;
      goto LAB_00ec2088;
    }
    pEVar4 = (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c__DisplayClass32_0_o *)
             il2cpp_codegen_object_new
                       (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<>c__DisplayClass32_0_TypeInfo
                        ,method);
    System_Object___ctor((Il2CppObject *)pEVar4,(MethodInfo *)0x0);
    lVar5 = _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo;
    (__this->fields).__8__1 = pEVar4;
    if (*(int *)(lVar5 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      lVar5 = _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo;
    }
    __this_01 = (EuphoriaGames_DeathPark_Utils_Logger_o *)**(undefined8 **)(lVar5 + 0xb8);
    args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,1);
    if (args == (System_Object_array *)0x0) {
LAB_00ec2184:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if ((_StringLiteral_7833 != (Il2CppObject *)0x0) &&
       (lVar5 = il2cpp_codegen_isinst(_StringLiteral_7833,(((args->obj).klass)->_1).element_class),
       lVar5 == 0)) {
      uVar8 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar8,0);
    }
    if ((int)args->max_length == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    args->m_Items[0] = _StringLiteral_7833;
    if (__this_01 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) goto LAB_00ec2184;
    pMVar9 = (MethodInfo *)0x0;
    EuphoriaGames_DeathPark_Utils_Logger__Trace(__this_01,args,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edba30 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    iVar3 = UnityEngine_Application__get_platform((MethodInfo *)0x0);
    if (iVar3 != 8) {
      il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edbe70);
      __this_00 = (EuphoriaGames_DeathPark_Billing_BillingPurchaseException_o *)
                  il2cpp_codegen_object_new();
      EuphoriaGames_DeathPark_Billing_BillingPurchaseException___ctor(__this_00,0,pMVar9);
      uVar8 = il2cpp_codegen_initialize_runtime_metadata_b
                        (&
                         Method_EuphoriaGames_DeathPark_Billing_UnityBillingManager_<RestorePurchases>d__32_MoveNext__
                        );
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(__this_00,uVar8);
    }
    pMVar9 = extraout_x1_00;
    if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
      pMVar9 = extraout_x1_01;
    }
    if (*(char *)(*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
                 0x1b) == '\0') {
      if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
        pMVar9 = extraout_x1_02;
      }
      pSVar7 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__ConnectAsync(5000,pMVar9);
      if (pSVar7 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      SStack_38.m_task =
           (System_Threading_Tasks_Task_o *)
           System_Threading_Tasks_Task__GetAwaiter(pSVar7,(MethodInfo *)0x0);
      bVar2 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                        ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0
                        );
      lVar5 = _DAT_01edbbc8;
      if (!bVar2) {
        (__this->fields).__1__state = 0;
        (__this->fields).__u__1.fields.m_task = SStack_38.m_task;
        if (*(int *)(lVar5 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                  (&(__this->fields).__t__builder,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_38,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                   _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_UnityBillingManager_<RestorePurchases>d__32>__
                  );
        return;
      }
      goto LAB_00ec1ecc;
    }
  }
  pEVar4 = (__this->fields).__8__1;
  pEVar6 = (EuphoriaGames_DeathPark_Utils_EnumErrorPromise_PurchaseFailureReason__o *)
           il2cpp_codegen_object_new(_DAT_01ed6ed8);
  EuphoriaGames_DeathPark_Utils_EnumErrorPromise<__Il2CppFullySharedGenericStructType>___ctor
            ((EuphoriaGames_DeathPark_Utils_EnumErrorPromise_TError__o *)pEVar6,
             _Method_EuphoriaGames_DeathPark_Utils_EnumErrorPromise<PurchaseFailureReason>__ctor__);
  lVar5 = _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo;
  if (pEVar4 == (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c__DisplayClass32_0_o *)0x0)
  {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  (pEVar4->fields).promise = pEVar6;
  if (*(int *)(lVar5 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    lVar5 = _EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo;
  }
  __this_02 = *(UnityEngine_Purchasing_StoreController_o **)(*(long *)(lVar5 + 0xb8) + 0x10);
  callback = (System_Action_bool__string__o *)il2cpp_codegen_object_new(_DAT_01ed5f48);
  System_Action<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
  if (__this_02 == (UnityEngine_Purchasing_StoreController_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  UnityEngine_Purchasing_StoreController__RestoreTransactions(__this_02,callback,(MethodInfo *)0x0);
  pEVar4 = (__this->fields).__8__1;
  if (pEVar4 == (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c__DisplayClass32_0_o *)0x0)
  {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  pEVar6 = (pEVar4->fields).promise;
  if (pEVar6 == (EuphoriaGames_DeathPark_Utils_EnumErrorPromise_PurchaseFailureReason__o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  pSVar7 = EuphoriaGames_DeathPark_Utils_Promise__get_Task
                     ((EuphoriaGames_DeathPark_Utils_Promise_o *)pEVar6,(MethodInfo *)0x0);
  if (pSVar7 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  SStack_38.m_task =
       (System_Threading_Tasks_Task_o *)
       System_Threading_Tasks_Task__GetAwaiter(pSVar7,(MethodInfo *)0x0);
  bVar2 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                    ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0);
  lVar5 = _DAT_01edbbc8;
  if (!bVar2) {
    (__this->fields).__1__state = 1;
    (__this->fields).__u__1.fields.m_task = SStack_38.m_task;
    if (*(int *)(lVar5 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
              (&(__this->fields).__t__builder,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_38,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
               _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_UnityBillingManager_<RestorePurchases>d__32>__
              );
    return;
  }
LAB_00ec2088:
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0);
  lVar5 = _DAT_01edbbc8;
  (__this->fields).__8__1 =
       (EuphoriaGames_DeathPark_Billing_UnityBillingManager___c__DisplayClass32_0_o *)0x0;
  (__this->fields).__1__state = -2;
  if (*(int *)(lVar5 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.UnityBillingManager.<RestorePurchases>d__32$$SetStateMachine  @ VA 0xEC22E8 (file offset 0xEBE2E8)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_UnityBillingManager__RestorePurchases_d__32__SetStateMachine (EuphoriaGames_DeathPark_Billing_UnityBillingManager__RestorePurchases_d__32_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_UnityBillingManager_<RestorePurchases>d__32__SetStateMachine
               (EuphoriaGames_DeathPark_Billing_UnityBillingManager__RestorePurchases_d__32_o
                *__this,System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,
               MethodInfo *method)

{
  if ((bRam000000000205a799 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a799 = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}


