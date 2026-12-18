// Ghidra 11.4.2 decompilation of IL2CPP class EuphoriaGames.DeathPark.Billing.BillingPurchasePromise from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EuphoriaGames.DeathPark.Billing.BillingPurchasePromise$$.ctor  @ VA 0xEBC2F4 (file offset 0xEB82F4)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_BillingPurchasePromise___ctor (EuphoriaGames_DeathPark_Billing_BillingPurchasePromise_o* __this, UnityEngine_Purchasing_Product_o* product, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_BillingPurchasePromise___ctor
               (EuphoriaGames_DeathPark_Billing_BillingPurchasePromise_o *__this,
               UnityEngine_Purchasing_Product_o *product,MethodInfo *method)

{
  if ((bRam000000000205a765 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_Utils_EnumErrorPromise<PendingOrder,_PurchaseFailureReason>__ctor__
              );
    bRam000000000205a765 = 1;
  }
  EuphoriaGames_DeathPark_Utils_EnumErrorPromise<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericStructType>___ctor
            ((EuphoriaGames_DeathPark_Utils_EnumErrorPromise_TResult__TError__o *)__this,
             _Method_EuphoriaGames_DeathPark_Utils_EnumErrorPromise<PendingOrder,_PurchaseFailureReason>__ctor__
            );
  (__this->fields).product = product;
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.BillingPurchasePromise$$Reject  @ VA 0xEBC350 (file offset 0xEB8350)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_BillingPurchasePromise__Reject (EuphoriaGames_DeathPark_Billing_BillingPurchasePromise_o* __this, int32_t error, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_BillingPurchasePromise__Reject
               (EuphoriaGames_DeathPark_Billing_BillingPurchasePromise_o *__this,int32_t error,
               MethodInfo *method)

{
  int32_t iStack_24;
  
  if ((bRam000000000205a766 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_Utils_EnumErrorPromise<PendingOrder,_PurchaseFailureReason>_Reject__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<PendingOrder>_Cancel__);
    bRam000000000205a766 = 1;
  }
  if (error == 4) {
    EuphoriaGames_DeathPark_Utils_Promise<__Il2CppFullySharedGenericType>__Cancel
              ((EuphoriaGames_DeathPark_Utils_Promise_T__o *)__this,
               _Method_EuphoriaGames_DeathPark_Utils_Promise<PendingOrder>_Cancel__);
    return;
  }
  iStack_24 = error;
  EuphoriaGames_DeathPark_Utils_EnumErrorPromise<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericStructType>__Reject
            (__this,&iStack_24,
             _Method_EuphoriaGames_DeathPark_Utils_EnumErrorPromise<PendingOrder,_PurchaseFailureReason>_Reject__
            );
  return;
}



// ===== EuphoriaGames.DeathPark.Billing.BillingPurchasePromise$$TryReject  @ VA 0xEBC3E4 (file offset 0xEB83E4)
// il2cpp signature: bool EuphoriaGames_DeathPark_Billing_BillingPurchasePromise__TryReject (EuphoriaGames_DeathPark_Billing_BillingPurchasePromise_o* __this, int32_t error, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Billing_BillingPurchasePromise__TryReject
               (EuphoriaGames_DeathPark_Billing_BillingPurchasePromise_o *__this,int32_t error,
               MethodInfo *method)

{
  bool bVar1;
  int32_t iStack_24;
  
  if ((bRam000000000205a767 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_Utils_EnumErrorPromise<PendingOrder,_PurchaseFailureReason>_TryReject__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<PendingOrder>_TryCancel__);
    bRam000000000205a767 = 1;
  }
  if (error == 4) {
    bVar1 = EuphoriaGames_DeathPark_Utils_Promise<__Il2CppFullySharedGenericType>__TryCancel
                      ((EuphoriaGames_DeathPark_Utils_Promise_T__o *)__this,
                       _Method_EuphoriaGames_DeathPark_Utils_Promise<PendingOrder>_TryCancel__);
    return bVar1;
  }
  iStack_24 = error;
  bVar1 = EuphoriaGames_DeathPark_Utils_EnumErrorPromise<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericStructType>__TryReject
                    (__this,&iStack_24,
                     _Method_EuphoriaGames_DeathPark_Utils_EnumErrorPromise<PendingOrder,_PurchaseFailureReason>_TryReject__
                    );
  return bVar1;
}


