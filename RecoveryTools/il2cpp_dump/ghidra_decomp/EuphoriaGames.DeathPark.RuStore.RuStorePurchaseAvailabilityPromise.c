// Ghidra 11.4.2 decompilation of IL2CPP class EuphoriaGames.DeathPark.RuStore.RuStorePurchaseAvailabilityPromise from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EuphoriaGames.DeathPark.RuStore.RuStorePurchaseAvailabilityPromise$$TryResolve  @ VA 0xEBB76C (file offset 0xEB776C)
// il2cpp signature: bool EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise__TryResolve (EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise_o* __this, RuStore_PayClient_PurchaseAvailabilityResult_o* result, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise__TryResolve
               (EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise_o *__this,
               RuStore_PayClient_PurchaseAvailabilityResult_o *result,MethodInfo *method)

{
  bool bVar1;
  MethodInfo_1037E58 *in_x3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o result_00;
  undefined1 uStack_24;
  
  if ((bRam000000000205a759 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise<bool>_TryResolve__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<bool>_TryReject__);
    bRam000000000205a759 = 1;
  }
  if (result != (RuStore_PayClient_PurchaseAvailabilityResult_o *)0x0) {
    if ((result->fields).isAvailable != false) {
      uStack_24 = 1;
      result_00.monitor = _Method_EuphoriaGames_DeathPark_Utils_Promise<bool>_TryResolve__;
      result_00.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffdc;
      bVar1 = EuphoriaGames_DeathPark_Utils_Promise<__Il2CppFullySharedGenericType>__TryResolve
                        ((EuphoriaGames_DeathPark_Utils_Promise_T__o *)__this,result_00,in_x3);
      return bVar1;
    }
    bVar1 = EuphoriaGames_DeathPark_RuStore_RuStorePromise<__Il2CppFullySharedGenericType>__TryReject
                      ((EuphoriaGames_DeathPark_RuStore_RuStorePromise_T__o *)__this,
                       (result->fields).cause,
                       _Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<bool>_TryReject__);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePurchaseAvailabilityPromise$$.ctor  @ VA 0xEBB814 (file offset 0xEB7814)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise___ctor (EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise___ctor
               (EuphoriaGames_DeathPark_RuStore_RuStorePurchaseAvailabilityPromise_o *__this,
               MethodInfo *method)

{
  if ((bRam000000000205a75a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<bool>__ctor__);
    bRam000000000205a75a = 1;
  }
  EuphoriaGames_DeathPark_RuStore_RuStorePromise<__Il2CppFullySharedGenericType>___ctor
            ((EuphoriaGames_DeathPark_RuStore_RuStorePromise_T__o *)__this,
             _Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise<bool>__ctor__);
  return;
}


