// Ghidra 11.4.2 decompilation of IL2CPP class EuphoriaGames.DeathPark.RuStore.RuStorePromise from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EuphoriaGames.DeathPark.RuStore.RuStorePromise$$Reject  @ VA 0xEBB684 (file offset 0xEB7684)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePromise__Reject (EuphoriaGames_DeathPark_RuStore_RuStorePromise_o* __this, RuStore_RuStoreError_o* error, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePromise__Reject
               (EuphoriaGames_DeathPark_RuStore_RuStorePromise_o *__this,
               RuStore_RuStoreError_o *error,MethodInfo *method)

{
  EuphoriaGames_DeathPark_RuStore_RuStoreException_o *__this_00;
  
  if ((bRam000000000205a757 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStoreException_TypeInfo);
    bRam000000000205a757 = 1;
  }
  __this_00 = (EuphoriaGames_DeathPark_RuStore_RuStoreException_o *)
              il2cpp_codegen_object_new(_EuphoriaGames_DeathPark_RuStore_RuStoreException_TypeInfo);
  EuphoriaGames_DeathPark_RuStore_RuStoreException___ctor(__this_00,error,(MethodInfo *)0x0);
  EuphoriaGames_DeathPark_Utils_Promise__Reject
            ((EuphoriaGames_DeathPark_Utils_Promise_o *)__this,(System_Exception_o *)__this_00,
             (MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePromise$$TryReject  @ VA 0xEBB6F4 (file offset 0xEB76F4)
// il2cpp signature: bool EuphoriaGames_DeathPark_RuStore_RuStorePromise__TryReject (EuphoriaGames_DeathPark_RuStore_RuStorePromise_o* __this, RuStore_RuStoreError_o* error, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_RuStore_RuStorePromise__TryReject
               (EuphoriaGames_DeathPark_RuStore_RuStorePromise_o *__this,
               RuStore_RuStoreError_o *error,MethodInfo *method)

{
  bool bVar1;
  EuphoriaGames_DeathPark_RuStore_RuStoreException_o *__this_00;
  
  if ((bRam000000000205a758 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStoreException_TypeInfo);
    bRam000000000205a758 = 1;
  }
  __this_00 = (EuphoriaGames_DeathPark_RuStore_RuStoreException_o *)
              il2cpp_codegen_object_new(_EuphoriaGames_DeathPark_RuStore_RuStoreException_TypeInfo);
  EuphoriaGames_DeathPark_RuStore_RuStoreException___ctor(__this_00,error,(MethodInfo *)0x0);
  bVar1 = EuphoriaGames_DeathPark_Utils_Promise__TryReject
                    ((EuphoriaGames_DeathPark_Utils_Promise_o *)__this,
                     (System_Exception_o *)__this_00,(MethodInfo *)0x0);
  return bVar1;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStorePromise$$.ctor  @ VA 0xEBB764 (file offset 0xEB7764)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStorePromise___ctor (EuphoriaGames_DeathPark_RuStore_RuStorePromise_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStorePromise___ctor
               (EuphoriaGames_DeathPark_RuStore_RuStorePromise_o *__this,MethodInfo *method)

{
  EuphoriaGames_DeathPark_Utils_Promise___ctor
            ((EuphoriaGames_DeathPark_Utils_Promise_o *)__this,(MethodInfo *)0x0);
  return;
}


