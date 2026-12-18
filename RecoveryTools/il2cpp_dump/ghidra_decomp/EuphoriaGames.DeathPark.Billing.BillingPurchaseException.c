// Ghidra 11.4.2 decompilation of IL2CPP class EuphoriaGames.DeathPark.Billing.BillingPurchaseException from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EuphoriaGames.DeathPark.Billing.BillingPurchaseException$$.ctor  @ VA 0xEBC294 (file offset 0xEB8294)
// il2cpp signature: void EuphoriaGames_DeathPark_Billing_BillingPurchaseException___ctor (EuphoriaGames_DeathPark_Billing_BillingPurchaseException_o* __this, int32_t error, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Billing_BillingPurchaseException___ctor
               (EuphoriaGames_DeathPark_Billing_BillingPurchaseException_o *__this,int32_t error,
               MethodInfo *method)

{
  int32_t iStack_24;
  
  if ((bRam000000000205a764 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_EuphoriaGames_DeathPark_Utils_EnumErrorException<PurchaseFailureReason>__ctor__
              );
    bRam000000000205a764 = 1;
  }
  iStack_24 = error;
  EuphoriaGames_DeathPark_Utils_EnumErrorException<__Il2CppFullySharedGenericStructType>___ctor
            (__this,&iStack_24,
             _Method_EuphoriaGames_DeathPark_Utils_EnumErrorException<PurchaseFailureReason>__ctor__
            );
  return;
}


