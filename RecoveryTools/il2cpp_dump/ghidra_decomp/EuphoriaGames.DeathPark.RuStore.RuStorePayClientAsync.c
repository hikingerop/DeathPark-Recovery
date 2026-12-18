// Ghidra 11.4.2 decompilation of IL2CPP class EuphoriaGames.DeathPark.RuStore.RuStorePayClientAsync from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayClientAsync$$CheckPurchasesAvailability  @ VA 0xEB3874 (file offset 0xEAF874)
// il2cpp signature: System_Threading_Tasks_Task_bool__o* EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__CheckPurchasesAvailability (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_bool__o *
EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__CheckPurchasesAvailability
          (MethodInfo *method)

{
  int iVar1;
  Il2CppObject *__this;
  Il2CppClass *__this_00;
  RuStore_PayClient_RuStorePayClient_o *__this_01;
  System_Action_RuStoreError__o *onFailure;
  System_Action_PurchaseAvailabilityResult__o *onSuccess;
  System_Threading_Tasks_Task_T__o *pSVar2;
  
  if ((bRam000000000205a714 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e18);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5df0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<bool>_TryRejectAfterTimeout__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<bool>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_PayClient_RuStorePayClient_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c__DisplayClass1_0_<CheckPurchasesAvailability>b__0__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c__DisplayClass1_0_<CheckPurchasesAvailability>b__1__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c__DisplayClass1_0_TypeInfo)
    ;
    bRam000000000205a714 = 1;
  }
  __this = (Il2CppObject *)
           il2cpp_codegen_object_new
                     (
                     _EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c__DisplayClass1_0_TypeInfo
                     );
  System_Object___ctor(__this,(MethodInfo *)0x0);
  __this_00 = (Il2CppClass *)
              il2cpp_codegen_object_new
                        (
                        _EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise_TypeInfo
                        );
  EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise___ctor
            ((EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise_o *)__this_00,
             (MethodInfo *)0x0);
  if (__this != (Il2CppObject *)0x0) {
    iVar1 = *(int *)(_RuStore_PayClient_RuStorePayClient_TypeInfo + 0xe4);
    __this[1].klass = __this_00;
    if (iVar1 == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_01 = RuStore_PayClient_RuStorePayClient__get_Instance((MethodInfo *)0x0);
    onFailure = (System_Action_RuStoreError__o *)il2cpp_codegen_object_new(_DAT_01ed5e18);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    onSuccess = (System_Action_PurchaseAvailabilityResult__o *)
                il2cpp_codegen_object_new(_DAT_01ed5df0);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (__this_01 != (RuStore_PayClient_RuStorePayClient_o *)0x0) {
      RuStore_PayClient_RuStorePayClient__GetPurchaseAvailability
                (__this_01,onFailure,onSuccess,(MethodInfo *)0x0);
      if (__this[1].klass != (Il2CppClass *)0x0) {
        EuphoriaGames_DeathPark_Utils_Promise<__Il2CppFullySharedGenericType>__TryRejectAfterTimeout
                  ((EuphoriaGames_DeathPark_Utils_Promise_T__o *)__this[1].klass,5000,
                   _Method_EuphoriaGames_DeathPark_Utils_Promise<bool>_TryRejectAfterTimeout__);
        if (__this[1].klass != (Il2CppClass *)0x0) {
          pSVar2 = EuphoriaGames_DeathPark_Utils_Promise<__Il2CppFullySharedGenericType>__get_Task
                             ((EuphoriaGames_DeathPark_Utils_Promise_T__o *)__this[1].klass,
                              _Method_EuphoriaGames_DeathPark_Utils_Promise<bool>_get_Task__);
          return (System_Threading_Tasks_Task_bool__o *)pSVar2;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayClientAsync.<>c__DisplayClass1_0$$.ctor  @ VA 0xEB3A24 (file offset 0xEAFA24)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync___c__DisplayClass1_0___ctor (EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync___c__DisplayClass1_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c__DisplayClass1_0___ctor
               (EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync___c__DisplayClass1_0_o *__this
               ,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayClientAsync$$GetUserAuthorizationStatus  @ VA 0xEB3A2C (file offset 0xEAFA2C)
// il2cpp signature: System_Threading_Tasks_Task_UserAuthorizationStatus__o* EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__GetUserAuthorizationStatus (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_UserAuthorizationStatus__o *
EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__GetUserAuthorizationStatus
          (MethodInfo *method)

{
  EuphoriaGames_DeathPark_Utils_Promise_T__o *__this;
  RuStore_PayClient_RuStorePayClient_o *__this_00;
  System_Action_RuStoreError__o *onFailure;
  System_Action_UserAuthorizationStatus__o *onSuccess;
  System_Threading_Tasks_Task_T__o *pSVar1;
  
  if ((bRam000000000205a715 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5ea8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e18);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<UserAuthorizationStatus>_Resolve__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<UserAuthorizationStatus>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_PayClient_RuStorePayClient_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<UserAuthorizationStatus>_Reject__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<UserAuthorizationStatus>__ctor__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9d00);
    bRam000000000205a715 = 1;
  }
  __this = (EuphoriaGames_DeathPark_Utils_Promise_T__o *)il2cpp_codegen_object_new(_DAT_01ed9d00);
  EuphoriaGames_DeathPark_RuStore_RuStorePromise<__Il2CppFullySharedGenericType>___ctor
            ((EuphoriaGames_DeathPark_RuStore_RuStorePromise_T__o *)__this,
             _Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<UserAuthorizationStatus>__ctor__
            );
  if (*(int *)(_RuStore_PayClient_RuStorePayClient_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = RuStore_PayClient_RuStorePayClient__get_Instance((MethodInfo *)0x0);
  onFailure = (System_Action_RuStoreError__o *)il2cpp_codegen_object_new(_DAT_01ed5e18);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  onSuccess = (System_Action_UserAuthorizationStatus__o *)il2cpp_codegen_object_new(_DAT_01ed5ea8);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  if ((__this_00 != (RuStore_PayClient_RuStorePayClient_o *)0x0) &&
     (RuStore_PayClient_RuStorePayClient__GetUserAuthorizationStatus
                (__this_00,onFailure,onSuccess,(MethodInfo *)0x0),
     __this != (EuphoriaGames_DeathPark_Utils_Promise_T__o *)0x0)) {
    pSVar1 = EuphoriaGames_DeathPark_Utils_Promise<__Il2CppFullySharedGenericType>__get_Task
                       (__this,
                        _Method_EuphoriaGames_DeathPark_Utils_Promise<UserAuthorizationStatus>_get_Task__
                       );
    return (System_Threading_Tasks_Task_UserAuthorizationStatus__o *)pSVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayClientAsync$$GetPurchases  @ VA 0xEB3B98 (file offset 0xEAFB98)
// il2cpp signature: System_Threading_Tasks_Task_List_IPurchase___o* EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__GetPurchases (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_List_IPurchase___o *
EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__GetPurchases(MethodInfo *method)

{
  EuphoriaGames_DeathPark_Utils_Promise_T__o *__this;
  RuStore_PayClient_RuStorePayClient_o *__this_00;
  System_Action_RuStoreError__o *onFailure;
  System_Action_List_IPurchase___o *onSuccess;
  System_Threading_Tasks_Task_List_IPurchase___o *pSVar1;
  
  if ((bRam000000000205a716 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e18);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5bc0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<List<IPurchase>>_Resolve__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<List<IPurchase>>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_PayClient_RuStorePayClient_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<List<IPurchase>>_Reject__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<List<IPurchase>>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9ce8);
    bRam000000000205a716 = 1;
  }
  __this = (EuphoriaGames_DeathPark_Utils_Promise_T__o *)il2cpp_codegen_object_new(_DAT_01ed9ce8);
  EuphoriaGames_DeathPark_RuStore_RuStorePromise<__Il2CppFullySharedGenericType>___ctor
            ((EuphoriaGames_DeathPark_RuStore_RuStorePromise_T__o *)__this,
             _Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<List<IPurchase>>__ctor__);
  if (*(int *)(_RuStore_PayClient_RuStorePayClient_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = RuStore_PayClient_RuStorePayClient__get_Instance((MethodInfo *)0x0);
  onFailure = (System_Action_RuStoreError__o *)il2cpp_codegen_object_new(_DAT_01ed5e18);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  onSuccess = (System_Action_List_IPurchase___o *)il2cpp_codegen_object_new(_DAT_01ed5bc0);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  if ((__this_00 != (RuStore_PayClient_RuStorePayClient_o *)0x0) &&
     (RuStore_PayClient_RuStorePayClient__GetPurchases
                (__this_00,onFailure,onSuccess,(MethodInfo *)0x0),
     __this != (EuphoriaGames_DeathPark_Utils_Promise_T__o *)0x0)) {
    pSVar1 = (System_Threading_Tasks_Task_List_IPurchase___o *)
             EuphoriaGames_DeathPark_Utils_Promise<__Il2CppFullySharedGenericType>__get_Task
                       (__this,
                        _Method_EuphoriaGames_DeathPark_Utils_Promise<List<IPurchase>>_get_Task__);
    return pSVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayClientAsync$$GetPurchase  @ VA 0xEB3D04 (file offset 0xEAFD04)
// il2cpp signature: System_Threading_Tasks_Task_IPurchase__o* EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__GetPurchase (System_String_o* purchaseId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_IPurchase__o *
EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__GetPurchase
          (System_String_o *purchaseId,MethodInfo *method)

{
  EuphoriaGames_DeathPark_Utils_Promise_T__o *__this;
  RuStore_PayClient_RuStorePayClient_o *__this_00;
  RuStore_PayClient_PurchaseId_o *__this_01;
  System_Action_RuStoreError__o *onFailure;
  System_Action_IPurchase__o *onSuccess;
  System_Threading_Tasks_Task_T__o *pSVar1;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a717 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d18);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e18);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<IPurchase>_Resolve__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<IPurchase>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0648);
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_PayClient_RuStorePayClient_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<IPurchase>_Reject__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<IPurchase>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9cf8);
    bRam000000000205a717 = 1;
    method = extraout_x1;
  }
  __this = (EuphoriaGames_DeathPark_Utils_Promise_T__o *)
           il2cpp_codegen_object_new(_DAT_01ed9cf8,method);
  EuphoriaGames_DeathPark_RuStore_RuStorePromise<__Il2CppFullySharedGenericType>___ctor
            ((EuphoriaGames_DeathPark_RuStore_RuStorePromise_T__o *)__this,
             _Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<IPurchase>__ctor__);
  if (*(int *)(_RuStore_PayClient_RuStorePayClient_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = RuStore_PayClient_RuStorePayClient__get_Instance((MethodInfo *)0x0);
  __this_01 = (RuStore_PayClient_PurchaseId_o *)il2cpp_codegen_object_new(_DAT_01ee0648);
  RuStore_PayClient_PurchaseId___ctor(__this_01,purchaseId,(MethodInfo *)0x0);
  onFailure = (System_Action_RuStoreError__o *)il2cpp_codegen_object_new(_DAT_01ed5e18);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  onSuccess = (System_Action_IPurchase__o *)il2cpp_codegen_object_new(_DAT_01ed5d18);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  if ((__this_00 != (RuStore_PayClient_RuStorePayClient_o *)0x0) &&
     (RuStore_PayClient_RuStorePayClient__GetPurchase
                (__this_00,__this_01,onFailure,onSuccess,(MethodInfo *)0x0),
     __this != (EuphoriaGames_DeathPark_Utils_Promise_T__o *)0x0)) {
    pSVar1 = EuphoriaGames_DeathPark_Utils_Promise<__Il2CppFullySharedGenericType>__get_Task
                       (__this,_Method_EuphoriaGames_DeathPark_Utils_Promise<IPurchase>_get_Task__);
    return (System_Threading_Tasks_Task_IPurchase__o *)pSVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayClientAsync$$GetProducts  @ VA 0xEB3EAC (file offset 0xEAFEAC)
// il2cpp signature: System_Threading_Tasks_Task_List_Product___o* EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__GetProducts (System_String_array* productIds, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_List_Product___o *
EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__GetProducts
          (System_String_array *productIds,MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *productsId;
  EuphoriaGames_DeathPark_Utils_Promise_T__o *__this;
  RuStore_PayClient_RuStorePayClient_o *__this_00;
  System_Action_RuStoreError__o *onFailure;
  System_Action_List_Product___o *onSuccess;
  System_Threading_Tasks_Task_List_Product___o *pSVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  System_Converter_TInput__TOutput__o *converter;
  
  if ((bRam000000000205a718 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5bd0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e18);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Array_ConvertAll<string,_ProductId>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6618);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<List<Product>>_Resolve__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<List<Product>>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_PayClient_RuStorePayClient_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<List<Product>>_Reject__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<List<Product>>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9cf0);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c_<GetProducts>b__5_0__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c_TypeInfo);
    bRam000000000205a718 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c_TypeInfo,method);
    method = extraout_x1_00;
  }
  converter = *(System_Converter_TInput__TOutput__o **)
               (*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c_TypeInfo + 0xb8
                         ) + 8);
  if (converter == (System_Converter_TInput__TOutput__o *)0x0) {
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init
                (_EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c_TypeInfo,method);
    }
    converter = (System_Converter_TInput__TOutput__o *)il2cpp_codegen_object_new(_DAT_01ed6618);
    System_Converter<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Converter_TInput__TOutput__o **)
     (*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c_TypeInfo + 0xb8) + 8) =
         converter;
  }
  productsId = System_Array__ConvertAll<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                         ((Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *)productIds,
                          converter,_Method_System_Array_ConvertAll<string,_ProductId>__);
  __this = (EuphoriaGames_DeathPark_Utils_Promise_T__o *)il2cpp_codegen_object_new(_DAT_01ed9cf0);
  EuphoriaGames_DeathPark_RuStore_RuStorePromise<__Il2CppFullySharedGenericType>___ctor
            ((EuphoriaGames_DeathPark_RuStore_RuStorePromise_T__o *)__this,
             _Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<List<Product>>__ctor__);
  if (*(int *)(_RuStore_PayClient_RuStorePayClient_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = RuStore_PayClient_RuStorePayClient__get_Instance((MethodInfo *)0x0);
  onFailure = (System_Action_RuStoreError__o *)il2cpp_codegen_object_new(_DAT_01ed5e18);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  onSuccess = (System_Action_List_Product___o *)il2cpp_codegen_object_new(_DAT_01ed5bd0);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  if ((__this_00 != (RuStore_PayClient_RuStorePayClient_o *)0x0) &&
     (RuStore_PayClient_RuStorePayClient__GetProducts
                (__this_00,(RuStore_PayClient_ProductId_array *)productsId,onFailure,onSuccess,
                 (MethodInfo *)0x0), __this != (EuphoriaGames_DeathPark_Utils_Promise_T__o *)0x0)) {
    pSVar1 = (System_Threading_Tasks_Task_List_Product___o *)
             EuphoriaGames_DeathPark_Utils_Promise<__Il2CppFullySharedGenericType>__get_Task
                       (__this,
                        _Method_EuphoriaGames_DeathPark_Utils_Promise<List<Product>>_get_Task__);
    return pSVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayClientAsync$$PurchaseProduct  @ VA 0xEB40F8 (file offset 0xEB00F8)
// il2cpp signature: System_Threading_Tasks_Task_ProductPurchaseResult__o* EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__PurchaseProduct (System_String_o* productId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_ProductPurchaseResult__o *
EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__PurchaseProduct
          (System_String_o *productId,MethodInfo *method)

{
  RuStore_PayClient_ProductId_o *__this;
  RuStore_PayClient_ProductPurchaseParams_o *__this_00;
  EuphoriaGames_DeathPark_RuStore_RuStorePurchasePromise_o *__this_01;
  RuStore_PayClient_RuStorePayClient_o *__this_02;
  System_Action_RuStoreError__o *onFailure;
  System_Action_ProductPurchaseResult__o *onSuccess;
  System_Threading_Tasks_Task_ProductPurchaseResult__o *pSVar1;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a719 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e18);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5de0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee04b0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee04c8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<ProductPurchaseResult>_Resolve__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<ProductPurchaseResult>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_PayClient_RuStorePayClient_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<ProductPurchaseResult>_Reject__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePurchasePromise_TypeInfo);
    bRam000000000205a719 = 1;
    method = extraout_x1;
  }
  __this = (RuStore_PayClient_ProductId_o *)il2cpp_codegen_object_new(_DAT_01ee04b0,method);
  RuStore_PayClient_ProductId___ctor(__this,productId,(MethodInfo *)0x0);
  __this_00 = (RuStore_PayClient_ProductPurchaseParams_o *)il2cpp_codegen_object_new(_DAT_01ee04c8);
  RuStore_PayClient_ProductPurchaseParams___ctor
            (__this_00,__this,(RuStore_PayClient_AppUserEmail_o *)0x0,
             (RuStore_PayClient_AppUserId_o *)0x0,(RuStore_PayClient_DeveloperPayload_o *)0x0,
             (RuStore_PayClient_OrderId_o *)0x0,(RuStore_PayClient_Quantity_o *)0x0,
             (MethodInfo *)0x0);
  __this_01 = (EuphoriaGames_DeathPark_RuStore_RuStorePurchasePromise_o *)
              il2cpp_codegen_object_new
                        (_EuphoriaGames_DeathPark_RuStore_RuStorePurchasePromise_TypeInfo);
  EuphoriaGames_DeathPark_RuStore_RuStorePurchasePromise___ctor(__this_01,(MethodInfo *)0x0);
  if (*(int *)(_RuStore_PayClient_RuStorePayClient_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_02 = RuStore_PayClient_RuStorePayClient__get_Instance((MethodInfo *)0x0);
  onFailure = (System_Action_RuStoreError__o *)il2cpp_codegen_object_new(_DAT_01ed5e18);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  onSuccess = (System_Action_ProductPurchaseResult__o *)il2cpp_codegen_object_new(_DAT_01ed5de0);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  if ((__this_02 != (RuStore_PayClient_RuStorePayClient_o *)0x0) &&
     (RuStore_PayClient_RuStorePayClient__Purchase
                (__this_02,__this_00,0,onFailure,onSuccess,
                 (RuStore_PayClient_PurchaseEventListener_o *)0x0,(MethodInfo *)0x0),
     __this_01 != (EuphoriaGames_DeathPark_RuStore_RuStorePurchasePromise_o *)0x0)) {
    pSVar1 = (System_Threading_Tasks_Task_ProductPurchaseResult__o *)
             EuphoriaGames_DeathPark_Utils_Promise<__Il2CppFullySharedGenericType>__get_Task
                       ((EuphoriaGames_DeathPark_Utils_Promise_T__o *)__this_01,
                        _Method_EuphoriaGames_DeathPark_Utils_Promise<ProductPurchaseResult>_get_Task__
                       );
    return pSVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayClientAsync$$PurchaseProduct  @ VA 0xEB42D4 (file offset 0xEB02D4)
// il2cpp signature: System_Threading_Tasks_Task_ProductPurchaseResult__o* EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__PurchaseProduct (System_String_o* productId, System_String_o* orderId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_ProductPurchaseResult__o *
EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__PurchaseProduct
          (System_String_o *productId,System_String_o *orderId,MethodInfo *method)

{
  RuStore_PayClient_ProductId_o *__this;
  RuStore_PayClient_OrderId_o *__this_00;
  RuStore_PayClient_ProductPurchaseParams_o *__this_01;
  EuphoriaGames_DeathPark_RuStore_RuStorePurchasePromise_o *__this_02;
  RuStore_PayClient_RuStorePayClient_o *__this_03;
  System_Action_RuStoreError__o *onFailure;
  System_Action_ProductPurchaseResult__o *onSuccess;
  System_Threading_Tasks_Task_ProductPurchaseResult__o *pSVar1;
  
  if ((bRam000000000205a71a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e18);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5de0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfed8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee04b0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee04c8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<ProductPurchaseResult>_Resolve__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<ProductPurchaseResult>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_PayClient_RuStorePayClient_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<ProductPurchaseResult>_Reject__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePurchasePromise_TypeInfo);
    bRam000000000205a71a = 1;
  }
  __this = (RuStore_PayClient_ProductId_o *)il2cpp_codegen_object_new(_DAT_01ee04b0);
  RuStore_PayClient_ProductId___ctor(__this,productId,(MethodInfo *)0x0);
  __this_00 = (RuStore_PayClient_OrderId_o *)il2cpp_codegen_object_new(_DAT_01edfed8);
  RuStore_PayClient_OrderId___ctor(__this_00,orderId,(MethodInfo *)0x0);
  __this_01 = (RuStore_PayClient_ProductPurchaseParams_o *)il2cpp_codegen_object_new(_DAT_01ee04c8);
  RuStore_PayClient_ProductPurchaseParams___ctor
            (__this_01,__this,(RuStore_PayClient_AppUserEmail_o *)0x0,
             (RuStore_PayClient_AppUserId_o *)0x0,(RuStore_PayClient_DeveloperPayload_o *)0x0,
             __this_00,(RuStore_PayClient_Quantity_o *)0x0,(MethodInfo *)0x0);
  __this_02 = (EuphoriaGames_DeathPark_RuStore_RuStorePurchasePromise_o *)
              il2cpp_codegen_object_new
                        (_EuphoriaGames_DeathPark_RuStore_RuStorePurchasePromise_TypeInfo);
  EuphoriaGames_DeathPark_RuStore_RuStorePurchasePromise___ctor(__this_02,(MethodInfo *)0x0);
  if (*(int *)(_RuStore_PayClient_RuStorePayClient_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_03 = RuStore_PayClient_RuStorePayClient__get_Instance((MethodInfo *)0x0);
  onFailure = (System_Action_RuStoreError__o *)il2cpp_codegen_object_new(_DAT_01ed5e18);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  onSuccess = (System_Action_ProductPurchaseResult__o *)il2cpp_codegen_object_new(_DAT_01ed5de0);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  if ((__this_03 != (RuStore_PayClient_RuStorePayClient_o *)0x0) &&
     (RuStore_PayClient_RuStorePayClient__Purchase
                (__this_03,__this_01,1,onFailure,onSuccess,
                 (RuStore_PayClient_PurchaseEventListener_o *)0x0,(MethodInfo *)0x0),
     __this_02 != (EuphoriaGames_DeathPark_RuStore_RuStorePurchasePromise_o *)0x0)) {
    pSVar1 = (System_Threading_Tasks_Task_ProductPurchaseResult__o *)
             EuphoriaGames_DeathPark_Utils_Promise<__Il2CppFullySharedGenericType>__get_Task
                       ((EuphoriaGames_DeathPark_Utils_Promise_T__o *)__this_02,
                        _Method_EuphoriaGames_DeathPark_Utils_Promise<ProductPurchaseResult>_get_Task__
                       );
    return pSVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayClientAsync$$ConfirmPurchase  @ VA 0xEB44E8 (file offset 0xEB04E8)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__ConfirmPurchase (System_String_o* purchaseId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__ConfirmPurchase
          (System_String_o *purchaseId,MethodInfo *method)

{
  EuphoriaGames_DeathPark_Utils_Promise_o *__this;
  RuStore_PayClient_RuStorePayClient_o *__this_00;
  RuStore_PayClient_PurchaseId_o *__this_01;
  System_Action_RuStoreError__o *onFailure;
  System_Action_o *onSuccess;
  System_Threading_Tasks_Task_o *pSVar1;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  
  if ((bRam000000000205a71b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e18);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise_Resolve__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0648);
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_PayClient_RuStorePayClient_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise_Reject__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePromise_TypeInfo);
    bRam000000000205a71b = 1;
    method = extraout_x1;
  }
  __this = (EuphoriaGames_DeathPark_Utils_Promise_o *)
           il2cpp_codegen_object_new
                     (_EuphoriaGames_DeathPark_RuStore_RuStorePromise_TypeInfo,method);
  EuphoriaGames_DeathPark_RuStore_RuStorePromise___ctor
            ((EuphoriaGames_DeathPark_RuStore_RuStorePromise_o *)__this,(MethodInfo *)0x0);
  if (*(int *)(_RuStore_PayClient_RuStorePayClient_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = RuStore_PayClient_RuStorePayClient__get_Instance((MethodInfo *)0x0);
  __this_01 = (RuStore_PayClient_PurchaseId_o *)il2cpp_codegen_object_new(_DAT_01ee0648);
  RuStore_PayClient_PurchaseId___ctor(__this_01,purchaseId,(MethodInfo *)0x0);
  onFailure = (System_Action_RuStoreError__o *)il2cpp_codegen_object_new(_DAT_01ed5e18);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  onSuccess = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
  System_Action___ctor();
  if ((__this_00 != (RuStore_PayClient_RuStorePayClient_o *)0x0) &&
     (RuStore_PayClient_RuStorePayClient__ConfirmTwoStepPurchase
                (__this_00,__this_01,(RuStore_PayClient_DeveloperPayload_o *)0x0,onFailure,onSuccess
                 ,(MethodInfo *)0x0), __this != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0)) {
    pSVar1 = EuphoriaGames_DeathPark_Utils_Promise__get_Task(__this,method_00);
    return pSVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayClientAsync$$DeletePurchase  @ VA 0xEB4668 (file offset 0xEB0668)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__DeletePurchase (System_String_o* purchaseId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync__DeletePurchase
          (System_String_o *purchaseId,MethodInfo *method)

{
  EuphoriaGames_DeathPark_Utils_Promise_o *__this;
  RuStore_PayClient_RuStorePayClient_o *__this_00;
  RuStore_PayClient_PurchaseId_o *__this_01;
  System_Action_RuStoreError__o *onFailure;
  System_Action_o *onSuccess;
  System_Threading_Tasks_Task_o *pSVar1;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  
  if ((bRam000000000205a71c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e18);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise_Resolve__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0648);
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_PayClient_RuStorePayClient_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise_Reject__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePromise_TypeInfo);
    bRam000000000205a71c = 1;
    method = extraout_x1;
  }
  __this = (EuphoriaGames_DeathPark_Utils_Promise_o *)
           il2cpp_codegen_object_new
                     (_EuphoriaGames_DeathPark_RuStore_RuStorePromise_TypeInfo,method);
  EuphoriaGames_DeathPark_RuStore_RuStorePromise___ctor
            ((EuphoriaGames_DeathPark_RuStore_RuStorePromise_o *)__this,(MethodInfo *)0x0);
  if (*(int *)(_RuStore_PayClient_RuStorePayClient_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = RuStore_PayClient_RuStorePayClient__get_Instance((MethodInfo *)0x0);
  __this_01 = (RuStore_PayClient_PurchaseId_o *)il2cpp_codegen_object_new(_DAT_01ee0648);
  RuStore_PayClient_PurchaseId___ctor(__this_01,purchaseId,(MethodInfo *)0x0);
  onFailure = (System_Action_RuStoreError__o *)il2cpp_codegen_object_new(_DAT_01ed5e18);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  onSuccess = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
  System_Action___ctor();
  if ((__this_00 != (RuStore_PayClient_RuStorePayClient_o *)0x0) &&
     (RuStore_PayClient_RuStorePayClient__CancelTwoStepPurchase
                (__this_00,__this_01,onFailure,onSuccess,(MethodInfo *)0x0),
     __this != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0)) {
    pSVar1 = EuphoriaGames_DeathPark_Utils_Promise__get_Task(__this,method_00);
    return pSVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayClientAsync.<>c$$.cctor  @ VA 0xEB47E4 (file offset 0xEB07E4)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a71d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c_TypeInfo);
    bRam000000000205a71d = 1;
  }
  __this = (Il2CppObject *)
           il2cpp_codegen_object_new
                     (_EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c_TypeInfo + 0xb8) =
       __this;
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayClientAsync.<>c$$.ctor  @ VA 0xEB4840 (file offset 0xEB0840)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync___c___ctor (EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c___ctor
               (EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync___c_o *__this,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayClientAsync.<>c$$<GetProducts>b__5_0  @ VA 0xEB4848 (file offset 0xEB0848)
// il2cpp signature: RuStore_PayClient_ProductId_o* EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync___c___GetProducts_b__5_0 (EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync___c_o* __this, System_String_o* id, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

RuStore_PayClient_ProductId_o *
EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c__<GetProducts>b__5_0
          (EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync___c_o *__this,System_String_o *id,
          MethodInfo *method)

{
  RuStore_PayClient_ProductId_o *__this_00;
  
  if ((bRam000000000205a71e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee04b0);
    bRam000000000205a71e = 1;
  }
  __this_00 = (RuStore_PayClient_ProductId_o *)il2cpp_codegen_object_new(_DAT_01ee04b0);
  RuStore_PayClient_ProductId___ctor(__this_00,id,(MethodInfo *)0x0);
  return __this_00;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayClientAsync.<>c__DisplayClass1_0$$<CheckPurchasesAvailability>b__0  @ VA 0xEB48A4 (file offset 0xEB08A4)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync___c__DisplayClass1_0___CheckPurchasesAvailability_b__0 (EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync___c__DisplayClass1_0_o* __this, RuStore_RuStoreError_o* error, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c__DisplayClass1_0__<CheckPurchasesAvailability>b__0
               (EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync___c__DisplayClass1_0_o *__this
               ,RuStore_RuStoreError_o *error,MethodInfo *method)

{
  EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise_o *__this_00;
  
  if ((bRam000000000205a71f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<bool>_TryReject__);
    bRam000000000205a71f = 1;
  }
  __this_00 = (__this->fields).promise;
  if (__this_00 != (EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise_o *)0x0) {
    EuphoriaGames_DeathPark_RuStore_RuStorePromise<__Il2CppFullySharedGenericType>__TryReject
              ((EuphoriaGames_DeathPark_RuStore_RuStorePromise_T__o *)__this_00,error,
               _Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<bool>_TryReject__);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePayClientAsync.<>c__DisplayClass1_0$$<CheckPurchasesAvailability>b__1  @ VA 0xEB48FC (file offset 0xEB08FC)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync___c__DisplayClass1_0___CheckPurchasesAvailability_b__1 (EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync___c__DisplayClass1_0_o* __this, RuStore_PayClient_PurchaseAvailabilityResult_o* result, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync_<>c__DisplayClass1_0__<CheckPurchasesAvailability>b__1
               (EuphoriaGames_DeathPark_RuStore_RuStorePayClientAsync___c__DisplayClass1_0_o *__this
               ,RuStore_PayClient_PurchaseAvailabilityResult_o *result,MethodInfo *method)

{
  EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise_o *__this_00;
  
  __this_00 = (__this->fields).promise;
  if (__this_00 != (EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise_o *)0x0) {
    EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise__TryResolve
              (__this_00,result,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


