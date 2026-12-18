// Ghidra 11.4.2 decompilation of IL2CPP class IapManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== IapManager$$add_OnPurchaseConsumable  @ VA 0xE6554C (file offset 0xE6154C)
// il2cpp signature: void IapManager__add_OnPurchaseConsumable (IapManager_o* __this, IapManager_OnSuccessPurchase_o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager__add_OnPurchaseConsumable
               (IapManager_o *__this,IapManager_OnSuccessPurchase_o *value,MethodInfo *method)

{
  bool bVar1;
  System_Delegate_o *pSVar2;
  IapManager_OnSuccessPurchase_o *pIVar3;
  IapManager_OnSuccessPurchase_o **ppIVar4;
  IapManager_OnSuccessPurchase_o *a;
  
  if ((bRam000000000205a377 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnSuccessPurchase_TypeInfo);
    bRam000000000205a377 = 1;
  }
  ppIVar4 = &(__this->fields).OnPurchaseConsumable;
  a = *ppIVar4;
  while ((pSVar2 = System_Delegate__Combine
                             ((System_Delegate_o *)a,(System_Delegate_o *)value,(MethodInfo *)0x0),
         pSVar2 == (System_Delegate_o *)0x0 ||
         (pSVar2->klass == _IapManager_OnSuccessPurchase_TypeInfo))) {
    pIVar3 = (IapManager_OnSuccessPurchase_o *)il2cpp_Interlocked_CompareExchange(ppIVar4,pSVar2,a);
    bVar1 = pIVar3 == a;
    a = pIVar3;
    if (bVar1) {
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_invalid_cast_exception(pSVar2);
}



// ===== IapManager$$remove_OnPurchaseConsumable  @ VA 0xE655E8 (file offset 0xE615E8)
// il2cpp signature: void IapManager__remove_OnPurchaseConsumable (IapManager_o* __this, IapManager_OnSuccessPurchase_o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager__remove_OnPurchaseConsumable
               (IapManager_o *__this,IapManager_OnSuccessPurchase_o *value,MethodInfo *method)

{
  bool bVar1;
  System_Delegate_o *pSVar2;
  IapManager_OnSuccessPurchase_o *pIVar3;
  IapManager_OnSuccessPurchase_o **ppIVar4;
  IapManager_OnSuccessPurchase_o *source;
  
  if ((bRam000000000205a378 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnSuccessPurchase_TypeInfo);
    bRam000000000205a378 = 1;
  }
  ppIVar4 = &(__this->fields).OnPurchaseConsumable;
  source = *ppIVar4;
  while ((pSVar2 = System_Delegate__Remove
                             ((System_Delegate_o *)source,(System_Delegate_o *)value,
                              (MethodInfo *)0x0), pSVar2 == (System_Delegate_o *)0x0 ||
         (pSVar2->klass == _IapManager_OnSuccessPurchase_TypeInfo))) {
    pIVar3 = (IapManager_OnSuccessPurchase_o *)
             il2cpp_Interlocked_CompareExchange(ppIVar4,pSVar2,source);
    bVar1 = pIVar3 == source;
    source = pIVar3;
    if (bVar1) {
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_invalid_cast_exception(pSVar2);
}



// ===== IapManager$$add_OnPurchaseNonConsumable  @ VA 0xE65684 (file offset 0xE61684)
// il2cpp signature: void IapManager__add_OnPurchaseNonConsumable (IapManager_o* __this, IapManager_OnSuccessPurchase_o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager__add_OnPurchaseNonConsumable
               (IapManager_o *__this,IapManager_OnSuccessPurchase_o *value,MethodInfo *method)

{
  bool bVar1;
  System_Delegate_o *pSVar2;
  IapManager_OnSuccessPurchase_o *pIVar3;
  IapManager_OnSuccessPurchase_o **ppIVar4;
  IapManager_OnSuccessPurchase_o *a;
  
  if ((bRam000000000205a379 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnSuccessPurchase_TypeInfo);
    bRam000000000205a379 = 1;
  }
  ppIVar4 = &(__this->fields).OnPurchaseNonConsumable;
  a = *ppIVar4;
  while ((pSVar2 = System_Delegate__Combine
                             ((System_Delegate_o *)a,(System_Delegate_o *)value,(MethodInfo *)0x0),
         pSVar2 == (System_Delegate_o *)0x0 ||
         (pSVar2->klass == _IapManager_OnSuccessPurchase_TypeInfo))) {
    pIVar3 = (IapManager_OnSuccessPurchase_o *)il2cpp_Interlocked_CompareExchange(ppIVar4,pSVar2,a);
    bVar1 = pIVar3 == a;
    a = pIVar3;
    if (bVar1) {
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_invalid_cast_exception(pSVar2);
}



// ===== IapManager$$remove_OnPurchaseNonConsumable  @ VA 0xE65720 (file offset 0xE61720)
// il2cpp signature: void IapManager__remove_OnPurchaseNonConsumable (IapManager_o* __this, IapManager_OnSuccessPurchase_o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager__remove_OnPurchaseNonConsumable
               (IapManager_o *__this,IapManager_OnSuccessPurchase_o *value,MethodInfo *method)

{
  bool bVar1;
  System_Delegate_o *pSVar2;
  IapManager_OnSuccessPurchase_o *pIVar3;
  IapManager_OnSuccessPurchase_o **ppIVar4;
  IapManager_OnSuccessPurchase_o *source;
  
  if ((bRam000000000205a37a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnSuccessPurchase_TypeInfo);
    bRam000000000205a37a = 1;
  }
  ppIVar4 = &(__this->fields).OnPurchaseNonConsumable;
  source = *ppIVar4;
  while ((pSVar2 = System_Delegate__Remove
                             ((System_Delegate_o *)source,(System_Delegate_o *)value,
                              (MethodInfo *)0x0), pSVar2 == (System_Delegate_o *)0x0 ||
         (pSVar2->klass == _IapManager_OnSuccessPurchase_TypeInfo))) {
    pIVar3 = (IapManager_OnSuccessPurchase_o *)
             il2cpp_Interlocked_CompareExchange(ppIVar4,pSVar2,source);
    bVar1 = pIVar3 == source;
    source = pIVar3;
    if (bVar1) {
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_invalid_cast_exception(pSVar2);
}



// ===== IapManager$$add_PurchaseFailed  @ VA 0xE657BC (file offset 0xE617BC)
// il2cpp signature: void IapManager__add_PurchaseFailed (IapManager_o* __this, IapManager_OnFailedPurchase_o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager__add_PurchaseFailed
               (IapManager_o *__this,IapManager_OnFailedPurchase_o *value,MethodInfo *method)

{
  bool bVar1;
  System_Delegate_o *pSVar2;
  IapManager_OnFailedPurchase_o *pIVar3;
  IapManager_OnFailedPurchase_o **ppIVar4;
  IapManager_OnFailedPurchase_o *a;
  
  if ((bRam000000000205a37b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnFailedPurchase_TypeInfo);
    bRam000000000205a37b = 1;
  }
  ppIVar4 = &(__this->fields).PurchaseFailed;
  a = *ppIVar4;
  while ((pSVar2 = System_Delegate__Combine
                             ((System_Delegate_o *)a,(System_Delegate_o *)value,(MethodInfo *)0x0),
         pSVar2 == (System_Delegate_o *)0x0 ||
         (pSVar2->klass == _IapManager_OnFailedPurchase_TypeInfo))) {
    pIVar3 = (IapManager_OnFailedPurchase_o *)il2cpp_Interlocked_CompareExchange(ppIVar4,pSVar2,a);
    bVar1 = pIVar3 == a;
    a = pIVar3;
    if (bVar1) {
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_invalid_cast_exception(pSVar2);
}



// ===== IapManager$$remove_PurchaseFailed  @ VA 0xE65858 (file offset 0xE61858)
// il2cpp signature: void IapManager__remove_PurchaseFailed (IapManager_o* __this, IapManager_OnFailedPurchase_o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager__remove_PurchaseFailed
               (IapManager_o *__this,IapManager_OnFailedPurchase_o *value,MethodInfo *method)

{
  bool bVar1;
  System_Delegate_o *pSVar2;
  IapManager_OnFailedPurchase_o *pIVar3;
  IapManager_OnFailedPurchase_o **ppIVar4;
  IapManager_OnFailedPurchase_o *source;
  
  if ((bRam000000000205a37c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnFailedPurchase_TypeInfo);
    bRam000000000205a37c = 1;
  }
  ppIVar4 = &(__this->fields).PurchaseFailed;
  source = *ppIVar4;
  while ((pSVar2 = System_Delegate__Remove
                             ((System_Delegate_o *)source,(System_Delegate_o *)value,
                              (MethodInfo *)0x0), pSVar2 == (System_Delegate_o *)0x0 ||
         (pSVar2->klass == _IapManager_OnFailedPurchase_TypeInfo))) {
    pIVar3 = (IapManager_OnFailedPurchase_o *)
             il2cpp_Interlocked_CompareExchange(ppIVar4,pSVar2,source);
    bVar1 = pIVar3 == source;
    source = pIVar3;
    if (bVar1) {
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_invalid_cast_exception(pSVar2);
}



// ===== IapManager$$Start  @ VA 0xE658F4 (file offset 0xE618F4)
// il2cpp signature: void IapManager__Start (IapManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager__Start(IapManager_o *__this,MethodInfo *method)

{
  IapManager__Initialize(__this,method);
  return;
}



// ===== IapManager$$Initialize  @ VA 0xE658F8 (file offset 0xE618F8)
// il2cpp signature: void IapManager__Initialize (IapManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager__Initialize(IapManager_o *__this,MethodInfo *method)

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o SStack_80;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_60;
  System_Runtime_CompilerServices_IAsyncStateMachine_o *pSStack_50;
  System_Action_o *pSStack_48;
  System_Threading_Tasks_Task_o *pSStack_40;
  IapManager_o *pIStack_38;
  undefined8 uStack_30;
  
  if ((bRam000000000205a37d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<IapManager_<Initialize>d__13>__
              );
    bRam000000000205a37d = 1;
  }
  uStack_30 = 0;
  pSStack_48 = (System_Action_o *)0x0;
  pSStack_50 = (System_Runtime_CompilerServices_IAsyncStateMachine_o *)0x0;
  pIStack_38 = (IapManager_o *)0x0;
  pSStack_40 = (System_Threading_Tasks_Task_o *)0x0;
  UStack_60.monitor = (void *)0x0;
  UStack_60.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Create(&SStack_80,(MethodInfo *)0x0);
  pSStack_50 = SStack_80.fields.m_coreState.fields.m_stateMachine;
  UStack_60.monitor = SStack_80.fields.m_synchronizationContext;
  pSStack_40 = SStack_80.fields.m_task;
  pSStack_48 = SStack_80.fields.m_coreState.fields.m_defaultContextAction;
  UStack_60.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_60.klass._4_4_,0xffffffff);
  pIStack_38 = __this;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o *)((ulong)&UStack_60 | 8),
             &UStack_60,
             _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<IapManager_<Initialize>d__13>__
            );
  return;
}



// ===== IapManager$$InitializeUnityBilling  @ VA 0xE65988 (file offset 0xE61988)
// il2cpp signature: System_Threading_Tasks_Task_o* IapManager__InitializeUnityBilling (IapManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
IapManager__InitializeUnityBilling(IapManager_o *__this,MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  MethodInfo *extraout_x1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_68;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  System_Action_o *pSStack_40;
  System_Threading_Tasks_Task_TResult__o *pSStack_38;
  IapManager_o *pIStack_30;
  undefined8 uStack_28;
  
  if ((bRam000000000205a37e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<IapManager_<InitializeUnityBilling>d__14>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a37e = 1;
    method = extraout_x1;
  }
  uStack_28 = 0;
  pIStack_30 = (IapManager_o *)0x0;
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
  pIStack_30 = __this;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)((ulong)&UStack_50 | 8),
             &UStack_50,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<IapManager_<InitializeUnityBilling>d__14>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_50 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== IapManager$$InitializeRuStoreBilling  @ VA 0xE65A44 (file offset 0xE61A44)
// il2cpp signature: System_Threading_Tasks_Task_o* IapManager__InitializeRuStoreBilling (IapManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
IapManager__InitializeRuStoreBilling(IapManager_o *__this,MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  MethodInfo *extraout_x1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_68;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  System_Action_o *pSStack_40;
  System_Threading_Tasks_Task_TResult__o *pSStack_38;
  undefined8 uStack_30;
  
  if ((bRam000000000205a37f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<IapManager_<InitializeRuStoreBilling>d__15>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a37f = 1;
    method = extraout_x1;
  }
  uStack_30 = 0;
  UStack_50.monitor = (void *)0x0;
  UStack_50.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_38 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_40 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edbbc8,method);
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
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<IapManager_<InitializeRuStoreBilling>d__15>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_50 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== IapManager$$UseRuStore  @ VA 0xE65AFC (file offset 0xE61AFC)
// il2cpp signature: bool IapManager__UseRuStore (System_String_o* productId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool IapManager__UseRuStore(System_String_o *productId,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a380 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7631);
    bRam000000000205a380 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init
              (_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo,method);
  }
  bVar1 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsPlatformSupported((MethodInfo *)0x0);
  if (bVar1) {
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar1 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__IsRuStoreInstalled((MethodInfo *)0x0)
    ;
    if (!bVar1) {
      if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      a = EuphoriaGames_DeathPark_Billing_UnityBillingManager__GetCurrencyCode
                    (productId,(MethodInfo *)0x0);
      bVar1 = System_String__op_Equality(a,_StringLiteral_7631,(MethodInfo *)0x0);
      return bVar1;
    }
    bVar1 = true;
  }
  else {
    bVar1 = false;
  }
  return bVar1;
}



// ===== IapManager$$get_IsPurchaseInProgress  @ VA 0xE65BD8 (file offset 0xE61BD8)
// il2cpp signature: bool IapManager__get_IsPurchaseInProgress (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool IapManager__get_IsPurchaseInProgress(MethodInfo *method)

{
  if ((bRam000000000205a381 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edeba8);
    bRam000000000205a381 = 1;
  }
  if (*(int *)(_DAT_01edeba8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  return (bool)*(undefined1 *)(*(long *)(_DAT_01edeba8 + 0xb8) + 8);
}



// ===== IapManager$$set_IsPurchaseInProgress  @ VA 0xE65C30 (file offset 0xE61C30)
// il2cpp signature: void IapManager__set_IsPurchaseInProgress (bool value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager__set_IsPurchaseInProgress(bool value,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a382 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edeba8);
    bRam000000000205a382 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edeba8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edeba8,method);
  }
  *(bool *)(*(long *)(_DAT_01edeba8 + 0xb8) + 8) = value;
  return;
}



// ===== IapManager$$BuyProduct  @ VA 0xE65C90 (file offset 0xE61C90)
// il2cpp signature: void IapManager__BuyProduct (IapManager_o* __this, int32_t product, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager__BuyProduct(IapManager_o *__this,int32_t product,MethodInfo *method)

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o SStack_a0;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_80;
  System_Runtime_CompilerServices_IAsyncStateMachine_o *pSStack_70;
  System_Action_o *pSStack_68;
  System_Threading_Tasks_Task_o *pSStack_60;
  undefined8 uStack_58;
  IapManager_o *pIStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  
  if ((bRam000000000205a383 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<IapManager_<BuyProduct>d__21>__
              );
    bRam000000000205a383 = 1;
  }
  pSStack_68 = (System_Action_o *)0x0;
  pSStack_70 = (System_Runtime_CompilerServices_IAsyncStateMachine_o *)0x0;
  uStack_58 = 0;
  pSStack_60 = (System_Threading_Tasks_Task_o *)0x0;
  uStack_48 = 0;
  pIStack_50 = (IapManager_o *)0x0;
  uStack_38 = 0;
  uStack_40 = 0;
  UStack_80.monitor = (void *)0x0;
  UStack_80.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Create(&SStack_a0,(MethodInfo *)0x0);
  pSStack_70 = SStack_a0.fields.m_coreState.fields.m_stateMachine;
  UStack_80.monitor = SStack_a0.fields.m_synchronizationContext;
  pSStack_60 = SStack_a0.fields.m_task;
  pSStack_68 = SStack_a0.fields.m_coreState.fields.m_defaultContextAction;
  uStack_58 = CONCAT44(uStack_58._4_4_,product);
  UStack_80.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_80.klass._4_4_,0xffffffff);
  pIStack_50 = __this;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o *)((ulong)&UStack_80 | 8),
             &UStack_80,
             _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<IapManager_<BuyProduct>d__21>__
            );
  return;
}



// ===== IapManager$$OnUnityPendingOrder  @ VA 0xE65D30 (file offset 0xE61D30)
// il2cpp signature: void IapManager__OnUnityPendingOrder (IapManager_o* __this, UnityEngine_Purchasing_PendingOrder_o* order, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager__OnUnityPendingOrder
               (IapManager_o *__this,UnityEngine_Purchasing_PendingOrder_o *order,MethodInfo *method
               )

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o SStack_a0;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_80;
  System_Runtime_CompilerServices_IAsyncStateMachine_o *pSStack_70;
  System_Action_o *pSStack_68;
  System_Threading_Tasks_Task_o *pSStack_60;
  UnityEngine_Purchasing_PendingOrder_o *pUStack_58;
  IapManager_o *pIStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  
  if ((bRam000000000205a384 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<IapManager_<OnUnityPendingOrder>d__22>__
              );
    bRam000000000205a384 = 1;
  }
  uStack_40 = 0;
  UStack_80.monitor = (void *)0x0;
  UStack_80.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_68 = (System_Action_o *)0x0;
  pSStack_70 = (System_Runtime_CompilerServices_IAsyncStateMachine_o *)0x0;
  pUStack_58 = (UnityEngine_Purchasing_PendingOrder_o *)0x0;
  pSStack_60 = (System_Threading_Tasks_Task_o *)0x0;
  uStack_48 = 0;
  pIStack_50 = (IapManager_o *)0x0;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Create(&SStack_a0,(MethodInfo *)0x0);
  pSStack_70 = SStack_a0.fields.m_coreState.fields.m_stateMachine;
  UStack_80.monitor = SStack_a0.fields.m_synchronizationContext;
  pSStack_60 = SStack_a0.fields.m_task;
  pSStack_68 = SStack_a0.fields.m_coreState.fields.m_defaultContextAction;
  UStack_80.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_80.klass._4_4_,0xffffffff);
  pUStack_58 = order;
  pIStack_50 = __this;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o *)((ulong)&UStack_80 | 8),
             &UStack_80,
             _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<IapManager_<OnUnityPendingOrder>d__22>__
            );
  return;
}



// ===== IapManager$$GetProductPriceFromStore  @ VA 0xE65DCC (file offset 0xE61DCC)
// il2cpp signature: System_String_o* IapManager__GetProductPriceFromStore (IapManager_o* __this, System_String_o* productId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
IapManager__GetProductPriceFromStore
          (IapManager_o *__this,System_String_o *productId,MethodInfo *method)

{
  bool bVar1;
  System_String_o *pSVar2;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_00;
  
  method_00 = (MethodInfo *)productId;
  if ((bRam000000000205a385 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edeba8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    bRam000000000205a385 = 1;
    method_00 = extraout_x1;
  }
  if (*(int *)(_DAT_01edeba8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method_00 = extraout_x1_00;
  }
  bVar1 = IapManager__UseRuStore(productId,method_00);
  if (bVar1) {
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pSVar2 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__GetPriceString
                       (productId,(MethodInfo *)0x0);
    if (pSVar2 != (System_String_o *)0x0) {
      return pSVar2;
    }
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pSVar2 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__GetPriceString
                     (productId,(MethodInfo *)0x0);
  if (pSVar2 == (System_String_o *)0x0) {
    pSVar2 = (System_String_o *)**(undefined8 **)(lRam00000000020673c8 + 0xb8);
  }
  return pSVar2;
}



// ===== IapManager$$GetProductDecimalPriceFromStore  @ VA 0xE65EA4 (file offset 0xE61EA4)
// il2cpp signature: System_Decimal_o IapManager__GetProductDecimalPriceFromStore (IapManager_o* __this, System_String_o* productId, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Decimal_o
IapManager__GetProductDecimalPriceFromStore
          (IapManager_o *__this,System_String_o *productId,MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  long lVar3;
  bool bVar4;
  long lVar5;
  char *pcVar6;
  long lVar7;
  undefined8 uVar8;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_00;
  long lVar9;
  System_Nullable_T__o __this_00;
  System_Decimal_o SVar10;
  undefined1 auStack_98 [16];
  undefined8 uStack_88;
  Il2CppClass *pIStack_80;
  void *pvStack_78;
  undefined8 uStack_70;
  Il2CppClass *pIStack_60;
  void *pvStack_58;
  undefined8 uStack_50;
  Il2CppClass *pIStack_48;
  void *pvStack_40;
  long lStack_38;
  
  lVar3 = tpidr_el0;
  lStack_38 = *(long *)(lVar3 + 0x28);
  method_00 = (MethodInfo *)productId;
  if ((bRam000000000205a386 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edeba8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Nullable<Decimal>_GetValueOrDefault__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Nullable<Decimal>_get_HasValue__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Nullable<Decimal>_get_Value__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    bRam000000000205a386 = 1;
    method_00 = extraout_x1;
  }
  pIStack_60 = (Il2CppClass *)0x0;
  pvStack_58 = (void *)0x0;
  uStack_50 = 0;
  pIStack_80 = (Il2CppClass *)0x0;
  pvStack_78 = (void *)0x0;
  uStack_70 = 0;
  if (*(int *)(_DAT_01edeba8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method_00 = extraout_x1_00;
  }
  bVar4 = IapManager__UseRuStore(productId,method_00);
  if (bVar4) {
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    EuphoriaGames_DeathPark_RuStore_RuStorePayManager__GetPriceDecimal
              ((System_Nullable_Decimal__o *)auStack_98,productId,(MethodInfo *)0x0);
    lVar5 = *(long *)(_Method_System_Nullable<Decimal>_get_HasValue__ + 0x20);
    pvStack_58 = (void *)auStack_98._8_8_;
    pIStack_60 = (Il2CppClass *)auStack_98._0_8_;
    uStack_50 = uStack_88;
    if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
      lVar5 = func_0x00d58bd8();
    }
    pcVar6 = (char *)il2cpp_codegen_get_instance_field_address
                               (&pIStack_60,
                                *(undefined8 *)(*(long *)(*(long *)(lVar5 + 0xc0) + 8) + 0x80));
    if (*pcVar6 != '\0') {
      __this_00.fields.value = (Il2CppObject *)auStack_98;
      __this_00.fields._0_8_ = &pIStack_60;
      System_Nullable<__Il2CppFullySharedGenericStructType>__get_Value
                (__this_00,_Method_System_Nullable<Decimal>_get_Value__);
      goto LAB_00e6609c;
    }
  }
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  EuphoriaGames_DeathPark_Billing_UnityBillingManager__GetPriceDecimal
            ((System_Nullable_Decimal__o *)auStack_98,productId,(MethodInfo *)0x0);
  lVar5 = _Method_System_Nullable<Decimal>_GetValueOrDefault__;
  lVar9 = *(long *)(_Method_System_Nullable<Decimal>_GetValueOrDefault__ + 0x20);
  pvStack_78 = (void *)auStack_98._8_8_;
  pIStack_80 = (Il2CppClass *)auStack_98._0_8_;
  uStack_70 = uStack_88;
  uVar2 = *(ushort *)(lVar9 + 0x135);
  lVar7 = lVar9;
  if ((uVar2 & 1) == 0) {
    lVar9 = func_0x00d58bd8(lVar9);
    uVar2 = *(ushort *)(*(long *)(lVar5 + 0x20) + 0x135);
    lVar7 = *(long *)(lVar5 + 0x20);
  }
  uVar1 = *(undefined4 *)(**(long **)(lVar9 + 0xc0) + 0xfc);
  if ((uVar2 & 1) == 0) {
    lVar7 = func_0x00d58bd8(lVar7);
  }
  uVar8 = il2cpp_codegen_get_instance_field_address
                    (&pIStack_80,*(long *)(*(long *)(*(long *)(lVar7 + 0xc0) + 8) + 0x80) + 0x20);
  func_0x01d1c5e0(&pIStack_48,uVar8,uVar1);
  auStack_98._0_8_ = pIStack_48;
  auStack_98._8_8_ = pvStack_40;
LAB_00e6609c:
  if (*(long *)(lVar3 + 0x28) != lStack_38) {
                    /* WARNING: Subroutine does not return */
    __stack_chk_fail();
  }
  SVar10.fields._8_8_ = auStack_98._8_8_;
  SVar10.fields._0_8_ = auStack_98._0_8_;
  return (System_Decimal_o)SVar10.fields;
}



// ===== IapManager$$CheckBuyState  @ VA 0xE660C4 (file offset 0xE620C4)
// il2cpp signature: bool IapManager__CheckBuyState (IapManager_o* __this, int32_t product, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool IapManager__CheckBuyState(IapManager_o *__this,int32_t product,MethodInfo *method)

{
  bool bVar1;
  System_Enum_o *value;
  System_String_o *storeId;
  int32_t iStack_24;
  
  if ((bRam000000000205a387 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0448);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    bRam000000000205a387 = 1;
  }
  iStack_24 = product;
  value = (System_Enum_o *)func_0x00d216f0(_DAT_01ee0448,&iStack_24);
  storeId = EnumExtention__GetPurchaseId(value,(MethodInfo *)0x0);
  if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo)
    ;
  }
  bVar1 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__HasPurchase
                    (storeId,(MethodInfo *)0x0);
  if (bVar1) {
    bVar1 = true;
  }
  else {
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar1 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__HasPurchase
                      (storeId,(MethodInfo *)0x0);
  }
  return bVar1;
}



// ===== IapManager$$RestorePurchases  @ VA 0xE6619C (file offset 0xE6219C)
// il2cpp signature: void IapManager__RestorePurchases (IapManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager__RestorePurchases(IapManager_o *__this,MethodInfo *method)

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o SStack_70;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  System_Runtime_CompilerServices_IAsyncStateMachine_o *pSStack_40;
  System_Action_o *pSStack_38;
  System_Threading_Tasks_Task_o *pSStack_30;
  undefined8 uStack_28;
  
  if ((bRam000000000205a388 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<IapManager_<RestorePurchases>d__26>__
              );
    bRam000000000205a388 = 1;
  }
  pSStack_38 = (System_Action_o *)0x0;
  pSStack_40 = (System_Runtime_CompilerServices_IAsyncStateMachine_o *)0x0;
  uStack_28 = 0;
  pSStack_30 = (System_Threading_Tasks_Task_o *)0x0;
  UStack_50.monitor = (void *)0x0;
  UStack_50.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Create(&SStack_70,(MethodInfo *)0x0);
  UStack_50.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_50.klass._4_4_,0xffffffff);
  pSStack_40 = SStack_70.fields.m_coreState.fields.m_stateMachine;
  UStack_50.monitor = SStack_70.fields.m_synchronizationContext;
  pSStack_30 = SStack_70.fields.m_task;
  pSStack_38 = SStack_70.fields.m_coreState.fields.m_defaultContextAction;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o *)((ulong)&UStack_50 | 8),
             &UStack_50,
             _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<IapManager_<RestorePurchases>d__26>__
            );
  return;
}



// ===== IapManager$$OnPurchaseSuccess  @ VA 0xE66220 (file offset 0xE62220)
// il2cpp signature: void IapManager__OnPurchaseSuccess (IapManager_o* __this, int32_t product, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager__OnPurchaseSuccess(IapManager_o *__this,int32_t product,MethodInfo *method)

{
  int32_t iVar1;
  System_Enum_o *value;
  System_Object_array *args;
  long lVar2;
  Il2CppObject *pIVar3;
  undefined8 uVar4;
  System_ArgumentOutOfRangeException_o *__this_00;
  System_String_o *paramName;
  System_String_o *message;
  IapManager_OnSuccessPurchase_o *pIVar5;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this_01;
  int32_t iStack_4c;
  int32_t iStack_48;
  int32_t iStack_44;
  
  if ((bRam000000000205a389 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edeba8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0518);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0448);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7047);
    bRam000000000205a389 = 1;
  }
  iStack_44 = product;
  value = (System_Enum_o *)func_0x00d216f0(_DAT_01ee0448,&iStack_44);
  iVar1 = EnumExtention__GetPurchaseType(value,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edeba8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edeba8);
  }
  __this_01 = (EuphoriaGames_DeathPark_Utils_Logger_o *)**(undefined8 **)(_DAT_01edeba8 + 0xb8);
  args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,3);
  if (args == (System_Object_array *)0x0) {
LAB_00e663cc:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if ((_StringLiteral_7047 != (Il2CppObject *)0x0) &&
     (lVar2 = il2cpp_codegen_isinst(_StringLiteral_7047,(((args->obj).klass)->_1).element_class),
     lVar2 == 0)) {
LAB_00e66408:
    uVar4 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_exception(uVar4,0);
  }
  if ((int)args->max_length != 0) {
    args->m_Items[0] = _StringLiteral_7047;
    iStack_48 = product;
    pIVar3 = (Il2CppObject *)func_0x00d216f0(_DAT_01ee0448,&iStack_48);
    if ((pIVar3 != (Il2CppObject *)0x0) &&
       (lVar2 = il2cpp_codegen_isinst(pIVar3,(((args->obj).klass)->_1).element_class), lVar2 == 0))
    goto LAB_00e66408;
    if ((args->max_length & 0xfffffffe) != 0) {
      args->m_Items[1] = pIVar3;
      iStack_4c = iVar1;
      pIVar3 = (Il2CppObject *)func_0x00d216f0(_DAT_01ee0518,&iStack_4c);
      if ((pIVar3 != (Il2CppObject *)0x0) &&
         (lVar2 = il2cpp_codegen_isinst(pIVar3,(((args->obj).klass)->_1).element_class), lVar2 == 0)
         ) goto LAB_00e66408;
      if (2 < (uint)args->max_length) {
        args->m_Items[2] = pIVar3;
        if (__this_01 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
          EuphoriaGames_DeathPark_Utils_Logger__Log(__this_01,args,(MethodInfo *)0x0);
          if (iVar1 == 1) {
            pIVar5 = (__this->fields).OnPurchaseNonConsumable;
          }
          else {
            if (iVar1 != 0) {
              iStack_44 = iVar1;
              uVar4 = il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01ee0518);
              pIVar3 = (Il2CppObject *)func_0x00d216f0(uVar4,&iStack_44);
              il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edba70);
              __this_00 = (System_ArgumentOutOfRangeException_o *)il2cpp_codegen_object_new();
              paramName = (System_String_o *)
                          il2cpp_codegen_initialize_runtime_metadata_b(&StringLiteral_14995);
              message = (System_String_o *)
                        il2cpp_codegen_initialize_runtime_metadata_b(&StringLiteral_10194);
              System_ArgumentOutOfRangeException___ctor
                        (__this_00,paramName,pIVar3,message,(MethodInfo *)0x0);
              uVar4 = il2cpp_codegen_initialize_runtime_metadata_b
                                (&Method_IapManager_OnPurchaseSuccess__);
                    /* WARNING: Subroutine does not return */
              il2cpp_codegen_raise_exception(__this_00,uVar4);
            }
            pIVar5 = (__this->fields).OnPurchaseConsumable;
          }
          if (pIVar5 != (IapManager_OnSuccessPurchase_o *)0x0) {
            (*(code *)(pIVar5->fields).super.super.invoke_impl)
                      ((pIVar5->fields).super.super.method_code,product,
                       (pIVar5->fields).super.super.method);
            return;
          }
        }
        goto LAB_00e663cc;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_index_out_of_range_exception();
}



// ===== IapManager$$.ctor  @ VA 0xE66490 (file offset 0xE62490)
// il2cpp signature: void IapManager___ctor (IapManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager___ctor(IapManager_o *__this,MethodInfo *method)

{
  int iVar1;
  long lVar2;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  IapManager_OnSuccessPurchase_o *pIVar3;
  IapManager_OnFailedPurchase_o *pIVar4;
  
  if ((bRam000000000205a38a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnFailedPurchase_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnSuccessPurchase_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_IapManager_<>c_<_ctor>b__28_0__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_IapManager_<>c_<_ctor>b__28_1__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_IapManager_<>c_<_ctor>b__28_2__);
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_<>c_TypeInfo);
    bRam000000000205a38a = 1;
    method = extraout_x1;
  }
  if (*(int *)(_IapManager_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_IapManager_<>c_TypeInfo,method);
    method = extraout_x1_00;
  }
  pIVar3 = *(IapManager_OnSuccessPurchase_o **)(*(long *)(_IapManager_<>c_TypeInfo + 0xb8) + 0x18);
  lVar2 = _IapManager_<>c_TypeInfo;
  if (pIVar3 == (IapManager_OnSuccessPurchase_o *)0x0) {
    if (*(int *)(_IapManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_IapManager_<>c_TypeInfo,method);
    }
    pIVar3 = (IapManager_OnSuccessPurchase_o *)
             il2cpp_codegen_object_new(_IapManager_OnSuccessPurchase_TypeInfo);
    IapManager_OnSuccessPurchase___ctor();
    lVar2 = _IapManager_<>c_TypeInfo;
    *(IapManager_OnSuccessPurchase_o **)(*(long *)(_IapManager_<>c_TypeInfo + 0xb8) + 0x18) = pIVar3
    ;
  }
  if (__this != (IapManager_o *)0x0) {
    iVar1 = *(int *)(lVar2 + 0xe4);
    (__this->fields).OnPurchaseConsumable = pIVar3;
    if (iVar1 == 0) {
      il2cpp_codegen_runtime_class_init();
      lVar2 = _IapManager_<>c_TypeInfo;
    }
    pIVar3 = *(IapManager_OnSuccessPurchase_o **)(*(long *)(lVar2 + 0xb8) + 0x20);
    if (pIVar3 == (IapManager_OnSuccessPurchase_o *)0x0) {
      if (*(int *)(lVar2 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pIVar3 = (IapManager_OnSuccessPurchase_o *)
               il2cpp_codegen_object_new(_IapManager_OnSuccessPurchase_TypeInfo);
      IapManager_OnSuccessPurchase___ctor();
      lVar2 = _IapManager_<>c_TypeInfo;
      *(IapManager_OnSuccessPurchase_o **)(*(long *)(_IapManager_<>c_TypeInfo + 0xb8) + 0x20) =
           pIVar3;
    }
    iVar1 = *(int *)(lVar2 + 0xe4);
    (__this->fields).OnPurchaseNonConsumable = pIVar3;
    if (iVar1 == 0) {
      il2cpp_codegen_runtime_class_init();
      lVar2 = _IapManager_<>c_TypeInfo;
    }
    pIVar4 = *(IapManager_OnFailedPurchase_o **)(*(long *)(lVar2 + 0xb8) + 0x28);
    if (pIVar4 == (IapManager_OnFailedPurchase_o *)0x0) {
      if (*(int *)(lVar2 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pIVar4 = (IapManager_OnFailedPurchase_o *)
               il2cpp_codegen_object_new(_IapManager_OnFailedPurchase_TypeInfo);
      IapManager_OnFailedPurchase___ctor();
      *(IapManager_OnFailedPurchase_o **)(*(long *)(_IapManager_<>c_TypeInfo + 0xb8) + 0x28) =
           pIVar4;
    }
    (__this->fields).PurchaseFailed = pIVar4;
    UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== IapManager$$.cctor  @ VA 0xE66780 (file offset 0xE62780)
// il2cpp signature: void IapManager___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager___cctor(MethodInfo *method)

{
  System_RuntimeTypeHandle_o handle;
  System_Type_o *type;
  EuphoriaGames_DeathPark_Utils_Logger_o *pEVar1;
  
  if ((bRam000000000205a38b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed4be8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edeba8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf530);
    bRam000000000205a38b = 1;
  }
  handle.fields.value = _DAT_01ed4be8;
  if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  type = System_Type__GetTypeFromHandle(handle,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edf530 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edf530);
  }
  pEVar1 = EuphoriaGames_DeathPark_Utils_Logger__Create(type,0,(MethodInfo *)0x0);
  **(undefined8 **)(_DAT_01edeba8 + 0xb8) = pEVar1;
  return;
}



// ===== IapManager.<>c$$.cctor  @ VA 0xE66920 (file offset 0xE62920)
// il2cpp signature: void IapManager___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a38d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_<>c_TypeInfo);
    bRam000000000205a38d = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_IapManager_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_IapManager_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== IapManager.<>c$$.ctor  @ VA 0xE6697C (file offset 0xE6297C)
// il2cpp signature: void IapManager___c___ctor (IapManager___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<>c___ctor(IapManager___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== IapManager.<>c$$<InitializeUnityBilling>b__14_0  @ VA 0xE66984 (file offset 0xE62984)
// il2cpp signature: UnityEngine_Purchasing_ProductDefinition_o* IapManager___c___InitializeUnityBilling_b__14_0 (IapManager___c_o* __this, int32_t p, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Purchasing_ProductDefinition_o *
IapManager_<>c__<InitializeUnityBilling>b__14_0
          (IapManager___c_o *__this,int32_t p,MethodInfo *method)

{
  int32_t type;
  System_Enum_o *pSVar1;
  System_String_o *id;
  UnityEngine_Purchasing_ProductDefinition_o *__this_00;
  int32_t iStack_28;
  int32_t iStack_24;
  
  if ((bRam000000000205a38e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0470);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0448);
    bRam000000000205a38e = 1;
  }
  iStack_24 = p;
  pSVar1 = (System_Enum_o *)func_0x00d216f0(_DAT_01ee0448,&iStack_24);
  id = EnumExtention__GetPurchaseId(pSVar1,(MethodInfo *)0x0);
  iStack_28 = p;
  pSVar1 = (System_Enum_o *)func_0x00d216f0(_DAT_01ee0448,&iStack_28);
  type = EnumExtention__GetPurchaseType(pSVar1,(MethodInfo *)0x0);
  __this_00 = (UnityEngine_Purchasing_ProductDefinition_o *)il2cpp_codegen_object_new(_DAT_01ee0470)
  ;
  UnityEngine_Purchasing_ProductDefinition___ctor(__this_00,id,type,(MethodInfo *)0x0);
  return __this_00;
}



// ===== IapManager.<>c$$<InitializeRuStoreBilling>b__15_0  @ VA 0xE66A3C (file offset 0xE62A3C)
// il2cpp signature: System_String_o* IapManager___c___InitializeRuStoreBilling_b__15_0 (IapManager___c_o* __this, int32_t p, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
IapManager_<>c__<InitializeRuStoreBilling>b__15_0
          (IapManager___c_o *__this,int32_t p,MethodInfo *method)

{
  System_Enum_o *value;
  System_String_o *pSVar1;
  int32_t iStack_24;
  
  if ((bRam000000000205a38f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0448);
    bRam000000000205a38f = 1;
  }
  iStack_24 = p;
  value = (System_Enum_o *)func_0x00d216f0(_DAT_01ee0448,&iStack_24);
  pSVar1 = EnumExtention__GetPurchaseId(value,(MethodInfo *)0x0);
  return pSVar1;
}



// ===== IapManager.<>c$$<.ctor>b__28_0  @ VA 0xE66A9C (file offset 0xE62A9C)
// il2cpp signature: void IapManager___c____ctor_b__28_0 (IapManager___c_o* __this, int32_t _p0_, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<>c__<_ctor>b__28_0(IapManager___c_o *__this,int32_t _p0_,MethodInfo *method)

{
  return;
}



// ===== IapManager.<>c$$<.ctor>b__28_1  @ VA 0xE66AA0 (file offset 0xE62AA0)
// il2cpp signature: void IapManager___c____ctor_b__28_1 (IapManager___c_o* __this, int32_t _p0_, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<>c__<_ctor>b__28_1(IapManager___c_o *__this,int32_t _p0_,MethodInfo *method)

{
  return;
}



// ===== IapManager.<>c$$<.ctor>b__28_2  @ VA 0xE66AA4 (file offset 0xE62AA4)
// il2cpp signature: void IapManager___c____ctor_b__28_2 (IapManager___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<>c__<_ctor>b__28_2(IapManager___c_o *__this,MethodInfo *method)

{
  return;
}



// ===== IapManager.<BuyProduct>d__21$$MoveNext  @ VA 0xE66AA8 (file offset 0xE62AA8)
// il2cpp signature: void IapManager__BuyProduct_d__21__MoveNext (IapManager__BuyProduct_d__21_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<BuyProduct>d__21__MoveNext
               (IapManager__BuyProduct_d__21_o *__this,MethodInfo *method)

{
  UnityEngine_Purchasing_PendingOrder_o *order;
  MethodInfo_F05764 *pMVar1;
  bool bVar2;
  System_Threading_Tasks_Task_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *extraout_x0;
  System_Object_array *args;
  long lVar3;
  Il2CppObject *pIVar4;
  System_Enum_o *value;
  System_String_o *productId;
  System_Threading_Tasks_Task_IPurchase__o *__this_01;
  System_Threading_Tasks_Task_PendingOrder__o *__this_02;
  undefined8 uVar5;
  MethodInfo *extraout_x1;
  void *extraout_x1_00;
  MethodInfo *method_00;
  MethodInfo *in_x2;
  int iVar6;
  IapManager_o *__this_03;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this_04;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar7;
  int32_t iStack_94;
  long lStack_90;
  int *piStack_88;
  undefined4 uStack_70;
  undefined1 auStack_68 [16];
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_58;
  int32_t iStack_48;
  undefined4 uStack_44;
  
  if ((bRam000000000205a390 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<PendingOrder>,_IapManager_<BuyProduct>d__21>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<IPurchase>,_IapManager_<BuyProduct>d__21>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_IapManager_<BuyProduct>d__21>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edeba8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0448);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<PendingOrder>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<IPurchase>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<IPurchase>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<PendingOrder>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<PendingOrder>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<IPurchase>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2578);
    bRam000000000205a390 = 1;
    method = extraout_x1;
  }
  UStack_58.monitor._4_4_ = (__this->fields).__1__state;
  __this_03 = (__this->fields).__4__this;
  piStack_88 = (int *)((long)&UStack_58.monitor + 4);
  auStack_68._8_8_ = (System_Threading_Tasks_Task_TResult__o *)0x0;
  UStack_58.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  auStack_68._0_8_ = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  uStack_70 = 0;
  lStack_90 = 0;
  if (UStack_58.monitor._4_4_ == 0) {
    UStack_58.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
         (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    UStack_58.monitor._4_4_ = -1;
    (__this->fields).__1__state = -1;
LAB_00e66c7c:
    in_x2 = _Method_System_Runtime_CompilerServices_TaskAwaiter<IPurchase>_GetResult__;
    UVar7 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&UStack_58,
                       (MethodInfo_10646A8 *)&stack0xffffffffffffffb8);
  }
  else {
    if (UStack_58.monitor._4_4_ == 1) {
      auStack_68._8_8_ = (__this->fields).__u__2.fields.m_task;
      (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
      UStack_58.monitor._4_4_ = -1;
      (__this->fields).__1__state = -1;
LAB_00e66bf4:
      in_x2 = _Method_System_Runtime_CompilerServices_TaskAwaiter<PendingOrder>_GetResult__;
      UVar7 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                        ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)
                         ((long)auStack_68 + 8),(MethodInfo_10646A8 *)&stack0xffffffffffffffb8);
      order = (UnityEngine_Purchasing_PendingOrder_o *)CONCAT44(uStack_44,iStack_48);
      if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init
                  (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,UVar7.monitor);
      }
      __this_00 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__ConfirmPurchase
                            (order,(MethodInfo *)0x0);
      if (__this_00 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      auStack_68._0_8_ = System_Threading_Tasks_Task__GetAwaiter(__this_00,(MethodInfo *)0x0);
      bVar2 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                        ((System_Runtime_CompilerServices_TaskAwaiter_o)auStack_68,(MethodInfo *)0x0
                        );
      if (!bVar2) {
        (__this->fields).__1__state = 2;
        pMVar1 = 
        _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_IapManager_<BuyProduct>d__21>__
        ;
        UStack_58.monitor._4_4_ = 2;
        (__this->fields).__u__3.fields.m_task = (System_Threading_Tasks_Task_o *)auStack_68._0_8_;
        System_Runtime_CompilerServices_AsyncVoidMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                  (&(__this->fields).__t__builder,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_68,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,pMVar1);
LAB_00e66f20:
        iVar6 = 8;
        goto LAB_00e66f24;
      }
    }
    else {
      if (UStack_58.monitor._4_4_ != 2) {
        if (*(int *)(_DAT_01edeba8 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(_DAT_01edeba8,method);
        }
        __this_04 = (EuphoriaGames_DeathPark_Utils_Logger_o *)
                    **(undefined8 **)(_DAT_01edeba8 + 0xb8);
        args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
        if (args == (System_Object_array *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        if ((_StringLiteral_2578 != (Il2CppObject *)0x0) &&
           (lVar3 = il2cpp_codegen_isinst
                              (_StringLiteral_2578,(((args->obj).klass)->_1).element_class),
           lVar3 == 0)) {
          uVar5 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_exception(uVar5,0);
        }
        if ((int)args->max_length == 0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
        args->m_Items[0] = _StringLiteral_2578;
        iStack_48 = (__this->fields).product;
        pIVar4 = (Il2CppObject *)func_0x00d216f0(_DAT_01ee0448,&stack0xffffffffffffffb8);
        if ((pIVar4 != (Il2CppObject *)0x0) &&
           (lVar3 = il2cpp_codegen_isinst(pIVar4,(((args->obj).klass)->_1).element_class),
           lVar3 == 0)) {
          uVar5 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_exception(uVar5,0);
        }
        if ((args->max_length & 0xfffffffe) == 0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
        args->m_Items[1] = pIVar4;
        if (__this_04 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        EuphoriaGames_DeathPark_Utils_Logger__Log(__this_04,args,(MethodInfo *)0x0);
        if (cRam000000000205a3dd == '\0') {
          il2cpp_codegen_initialize_runtime_metadata(&DAT_01edeba8);
          cRam000000000205a3dd = '\x01';
        }
        if (*(int *)(_DAT_01edeba8 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        uVar5 = _DAT_01ee0448;
        *(undefined1 *)(*(long *)(_DAT_01edeba8 + 0xb8) + 8) = 1;
        iStack_94 = (__this->fields).product;
        value = (System_Enum_o *)func_0x00d216f0(uVar5,&iStack_94);
        productId = EnumExtention__GetPurchaseId(value,(MethodInfo *)0x0);
        bVar2 = IapManager__UseRuStore(productId,method_00);
        if (bVar2) {
          if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          __this_01 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__PurchaseProduct
                                (productId,(System_String_o *)0x0,(MethodInfo *)0x0);
          if (__this_01 == (System_Threading_Tasks_Task_IPurchase__o *)0x0) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          UStack_58.klass =
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
               System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                         ((System_Threading_Tasks_Task_TResult__o *)__this_01,
                          _Method_System_Threading_Tasks_Task<IPurchase>_GetAwaiter__);
          bVar2 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                            ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&UStack_58,
                             _Method_System_Runtime_CompilerServices_TaskAwaiter<IPurchase>_get_IsCompleted__
                            );
          if (bVar2) goto LAB_00e66c7c;
          (__this->fields).__1__state = 0;
          pMVar1 = 
          _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<IPurchase>,_IapManager_<BuyProduct>d__21>__
          ;
          UStack_58.monitor._4_4_ = 0;
          (__this->fields).__u__1.fields.m_task =
               (System_Threading_Tasks_Task_TResult__o *)UStack_58.klass;
          System_Runtime_CompilerServices_AsyncVoidMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                    (&(__this->fields).__t__builder,&UStack_58,
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,pMVar1);
        }
        else {
          if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          __this_02 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__PurchaseProduct
                                (productId,(MethodInfo *)0x0);
          if (__this_02 == (System_Threading_Tasks_Task_PendingOrder__o *)0x0) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          auStack_68._8_8_ =
               System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                         ((System_Threading_Tasks_Task_TResult__o *)__this_02,
                          _Method_System_Threading_Tasks_Task<PendingOrder>_GetAwaiter__);
          bVar2 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                            ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)
                             ((long)auStack_68 + 8),
                             _Method_System_Runtime_CompilerServices_TaskAwaiter<PendingOrder>_get_IsCompleted__
                            );
          if (bVar2) goto LAB_00e66bf4;
          (__this->fields).__1__state = 1;
          pMVar1 = 
          _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<PendingOrder>,_IapManager_<BuyProduct>d__21>__
          ;
          UStack_58.monitor._4_4_ = 1;
          (__this->fields).__u__2.fields.m_task =
               (System_Threading_Tasks_Task_TResult__o *)auStack_68._8_8_;
          System_Runtime_CompilerServices_AsyncVoidMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                    (&(__this->fields).__t__builder,
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)(auStack_68 + 8),
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,pMVar1);
        }
        goto LAB_00e66f20;
      }
      auStack_68._0_8_ = (__this->fields).__u__3.fields.m_task;
      (__this->fields).__u__3.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
      UStack_58.monitor._4_4_ = -1;
      (__this->fields).__1__state = -1;
    }
    System_Runtime_CompilerServices_TaskAwaiter__GetResult
              ((System_Runtime_CompilerServices_TaskAwaiter_o)auStack_68,(MethodInfo *)0x0);
    UVar7.monitor = extraout_x1_00;
    UVar7.klass = extraout_x0;
  }
  if (__this_03 == (IapManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception(UVar7.klass,UVar7.monitor);
  }
  IapManager__OnPurchaseSuccess(__this_03,(__this->fields).product,in_x2);
  iVar6 = 0xf;
LAB_00e66f24:
  if (*piStack_88 < 0) {
    if (*(int *)(_DAT_01edeba8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a3dd == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edeba8);
      cRam000000000205a3dd = '\x01';
    }
    if (*(int *)(_DAT_01edeba8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    *(undefined1 *)(*(long *)(_DAT_01edeba8 + 0xb8) + 8) = 0;
  }
  if (lStack_90 == 0) {
    if ((iVar6 == 0) || (iVar6 == 0xf)) {
      (__this->fields).__1__state = -2;
      System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetResult
                (&(__this->fields).__t__builder,(MethodInfo *)0x0);
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception_d684f8();
}



// ===== IapManager.<BuyProduct>d__21$$SetStateMachine  @ VA 0xE6736C (file offset 0xE6336C)
// il2cpp signature: void IapManager__BuyProduct_d__21__SetStateMachine (IapManager__BuyProduct_d__21_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<BuyProduct>d__21__SetStateMachine
               (IapManager__BuyProduct_d__21_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== IapManager.<Initialize>d__13$$MoveNext  @ VA 0xE67378 (file offset 0xE63378)
// il2cpp signature: void IapManager__Initialize_d__13__MoveNext (IapManager__Initialize_d__13_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<Initialize>d__13__MoveNext
               (IapManager__Initialize_d__13_o *__this,MethodInfo *method)

{
  MethodInfo_F05764 *method_00;
  bool bVar1;
  System_Threading_Tasks_Task_o *pSVar2;
  long lVar3;
  undefined8 uVar4;
  undefined8 extraout_x1;
  int iVar5;
  IapManager_o *__this_00;
  undefined1 auVar6 [16];
  undefined8 uStack_58;
  undefined1 *puStack_50;
  undefined4 uStack_38;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_30;
  System_Threading_Tasks_Task_array *tasks;
  
  if ((bRam000000000205a391 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_IapManager_<Initialize>d__13>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb1f8);
    il2cpp_codegen_initialize_runtime_metadata(&System_Threading_Tasks_Task_TypeInfo);
    bRam000000000205a391 = 1;
  }
  UStack_30.monitor._4_4_ = (__this->fields).__1__state;
  __this_00 = (__this->fields).__4__this;
  puStack_50 = (undefined1 *)((long)&UStack_30.monitor + 4);
  UStack_30.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  uStack_38 = 0;
  uStack_58 = 0;
  if (UStack_30.monitor._4_4_ == 0) {
    UStack_30.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
         (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    UStack_30.monitor._4_4_ = -1;
    (__this->fields).__1__state = -1;
  }
  else {
    auVar6 = il2cpp_codegen_array_new(_DAT_01edb1f8,2);
    tasks = auVar6._0_8_;
    if (__this_00 == (IapManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar2 = IapManager__InitializeUnityBilling(__this_00,auVar6._8_8_);
    auVar6._8_8_ = extraout_x1;
    auVar6._0_8_ = pSVar2;
    if (tasks == (System_Threading_Tasks_Task_array *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if ((pSVar2 != (System_Threading_Tasks_Task_o *)0x0) &&
       (auVar6 = il2cpp_codegen_isinst(pSVar2,(((tasks->obj).klass)->_1).element_class),
       auVar6._0_8_ == 0)) {
      uVar4 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar4,0);
    }
    if ((int)tasks->max_length == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    tasks->m_Items[0] = pSVar2;
    pSVar2 = IapManager__InitializeRuStoreBilling(auVar6._0_8_,auVar6._8_8_);
    if ((pSVar2 != (System_Threading_Tasks_Task_o *)0x0) &&
       (lVar3 = il2cpp_codegen_isinst(pSVar2,(((tasks->obj).klass)->_1).element_class), lVar3 == 0))
    {
      uVar4 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar4,0);
    }
    if ((tasks->max_length & 0xfffffffe) == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    tasks->m_Items[1] = pSVar2;
    if (*(int *)(_System_Threading_Tasks_Task_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pSVar2 = System_Threading_Tasks_Task__WhenAll(tasks,(MethodInfo *)0x0);
    if (pSVar2 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UStack_30.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
         System_Threading_Tasks_Task__GetAwaiter(pSVar2,(MethodInfo *)0x0);
    bVar1 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_o)&UStack_30,(MethodInfo *)0x0);
    if (!bVar1) {
      UStack_30.monitor._4_4_ = 0;
      (__this->fields).__1__state = 0;
      method_00 = 
      _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_IapManager_<Initialize>d__13>__
      ;
      (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)UStack_30.klass;
      System_Runtime_CompilerServices_AsyncVoidMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,&UStack_30,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,method_00);
      iVar5 = 4;
      goto LAB_00e67510;
    }
  }
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&UStack_30,(MethodInfo *)0x0);
  iVar5 = 7;
LAB_00e67510:
  func_0x00c487ec(&uStack_58);
  if ((iVar5 == 0) || (iVar5 == 7)) {
    (__this->fields).__1__state = -2;
    System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetResult
              (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  }
  return;
}



// ===== IapManager.<Initialize>d__13$$SetStateMachine  @ VA 0xE67764 (file offset 0xE63764)
// il2cpp signature: void IapManager__Initialize_d__13__SetStateMachine (IapManager__Initialize_d__13_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<Initialize>d__13__SetStateMachine
               (IapManager__Initialize_d__13_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== IapManager.<InitializeRuStoreBilling>d__15$$MoveNext  @ VA 0xE67770 (file offset 0xE63770)
// il2cpp signature: void IapManager__InitializeRuStoreBilling_d__15__MoveNext (IapManager__InitializeRuStoreBilling_d__15_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<InitializeRuStoreBilling>d__15__MoveNext
               (IapManager__InitializeRuStoreBilling_d__15_o *__this,MethodInfo *method)

{
  long lVar1;
  bool bVar2;
  Shop_Product_array *source;
  System_Collections_Generic_IEnumerable_TResult__o *source_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *productIds;
  System_Threading_Tasks_Task_o *__this_00;
  System_Func_TSource__TResult__o *selector;
  System_Runtime_CompilerServices_TaskAwaiter_Fields SStack_38;
  
  if ((bRam000000000205a392 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_IapManager_<InitializeRuStoreBilling>d__15>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Select<Product,_string>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_ToArray<string>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7be8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_IapManager_<>c_<InitializeRuStoreBilling>b__15_0__);
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_<>c_TypeInfo);
    bRam000000000205a392 = 1;
  }
  SStack_38.m_task = (System_Threading_Tasks_Task_o *)0x0;
  if ((__this->fields).__1__state == 0) {
    SStack_38.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    source = Shop_ProductConverter__GetAllProducts((MethodInfo *)0x0);
    if (*(int *)(_IapManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    selector = *(System_Func_TSource__TResult__o **)
                (*(long *)(_IapManager_<>c_TypeInfo + 0xb8) + 0x10);
    if (selector == (System_Func_TSource__TResult__o *)0x0) {
      if (*(int *)(_IapManager_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      selector = (System_Func_TSource__TResult__o *)il2cpp_codegen_object_new(_DAT_01ed7be8);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      *(System_Func_TSource__TResult__o **)(*(long *)(_IapManager_<>c_TypeInfo + 0xb8) + 0x10) =
           selector;
    }
    source_00 = System_Linq_Enumerable__Select<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                          ((System_Collections_Generic_IEnumerable_TSource__o *)source,selector,
                           _Method_System_Linq_Enumerable_Select<Product,_string>__);
    productIds = System_Linq_Enumerable__ToArray<__Il2CppFullySharedGenericType>
                           ((System_Collections_Generic_IEnumerable_TSource__o *)source_00,
                            _Method_System_Linq_Enumerable_ToArray<string>__);
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStorePayManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_00 = EuphoriaGames_DeathPark_RuStore_RuStorePayManager__Initialize
                          ((System_String_array *)productIds,0,(MethodInfo *)0x0);
    if (__this_00 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_38.m_task =
         (System_Threading_Tasks_Task_o *)
         System_Threading_Tasks_Task__GetAwaiter(__this_00,(MethodInfo *)0x0);
    bVar2 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0);
    lVar1 = _DAT_01edbbc8;
    if (!bVar2) {
      (__this->fields).__1__state = 0;
      (__this->fields).__u__1.fields.m_task = SStack_38.m_task;
      if (*(int *)(lVar1 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_38,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_IapManager_<InitializeRuStoreBilling>d__15>__
                );
      return;
    }
  }
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0);
  lVar1 = _DAT_01edbbc8;
  (__this->fields).__1__state = -2;
  if (*(int *)(lVar1 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== IapManager.<InitializeRuStoreBilling>d__15$$SetStateMachine  @ VA 0xE67B68 (file offset 0xE63B68)
// il2cpp signature: void IapManager__InitializeRuStoreBilling_d__15__SetStateMachine (IapManager__InitializeRuStoreBilling_d__15_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<InitializeRuStoreBilling>d__15__SetStateMachine
               (IapManager__InitializeRuStoreBilling_d__15_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a393 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a393 = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== IapManager.<InitializeUnityBilling>d__14$$MoveNext  @ VA 0xE67BD0 (file offset 0xE63BD0)
// il2cpp signature: void IapManager__InitializeUnityBilling_d__14__MoveNext (IapManager__InitializeUnityBilling_d__14_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<InitializeUnityBilling>d__14__MoveNext
               (IapManager__InitializeUnityBilling_d__14_o *__this,MethodInfo *method)

{
  long lVar1;
  bool bVar2;
  UnityEngine_Events_UnityAction_T0__o *call;
  Shop_Product_array *source;
  System_Collections_Generic_IEnumerable_TResult__o *source_00;
  System_Collections_Generic_List_ProductDefinition__o *definitions;
  System_Threading_Tasks_Task_o *__this_00;
  MethodInfo *extraout_x1;
  UnityEngine_Events_UnityEvent_T0__o *__this_01;
  System_Func_TSource__TResult__o *selector;
  System_Runtime_CompilerServices_TaskAwaiter_Fields SStack_48;
  
  if ((bRam000000000205a394 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_IapManager_<InitializeUnityBilling>d__14>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Select<Product,_ProductDefinition>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_ToList<ProductDefinition>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7be0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_IapManager_OnUnityPendingOrder__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_IapManager_<>c_<InitializeUnityBilling>b__14_0__);
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda868);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Events_UnityEvent<PendingOrder>_AddListener__);
    bRam000000000205a394 = 1;
    method = extraout_x1;
  }
  SStack_48.m_task = (System_Threading_Tasks_Task_o *)0x0;
  if ((__this->fields).__1__state == 0) {
    SStack_48.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init
                (_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo,method);
    }
    __this_01 = *(UnityEngine_Events_UnityEvent_T0__o **)
                 (*(long *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xb8) +
                 8);
    call = (UnityEngine_Events_UnityAction_T0__o *)il2cpp_codegen_object_new(_DAT_01eda868);
    UnityEngine_Events_UnityAction<__Il2CppFullySharedGenericType>___ctor();
    if (__this_01 == (UnityEngine_Events_UnityEvent_T0__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_Events_UnityEvent<__Il2CppFullySharedGenericType>__AddListener
              (__this_01,call,_Method_UnityEngine_Events_UnityEvent<PendingOrder>_AddListener__);
    source = Shop_ProductConverter__GetAllProducts((MethodInfo *)0x0);
    if (*(int *)(_IapManager_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    selector = *(System_Func_TSource__TResult__o **)(*(long *)(_IapManager_<>c_TypeInfo + 0xb8) + 8)
    ;
    if (selector == (System_Func_TSource__TResult__o *)0x0) {
      if (*(int *)(_IapManager_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      selector = (System_Func_TSource__TResult__o *)il2cpp_codegen_object_new(_DAT_01ed7be0);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      *(System_Func_TSource__TResult__o **)(*(long *)(_IapManager_<>c_TypeInfo + 0xb8) + 8) =
           selector;
    }
    source_00 = System_Linq_Enumerable__Select<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                          ((System_Collections_Generic_IEnumerable_TSource__o *)source,selector,
                           _Method_System_Linq_Enumerable_Select<Product,_ProductDefinition>__);
    definitions = (System_Collections_Generic_List_ProductDefinition__o *)
                  System_Linq_Enumerable__ToList<__Il2CppFullySharedGenericType>
                            ((System_Collections_Generic_IEnumerable_TSource__o *)source_00,
                             _Method_System_Linq_Enumerable_ToList<ProductDefinition>__);
    if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_00 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__Initialize
                          (definitions,(MethodInfo *)0x0);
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
    if (!bVar2) {
      (__this->fields).__1__state = 0;
      (__this->fields).__u__1.fields.m_task = SStack_48.m_task;
      if (*(int *)(lVar1 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_48,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_IapManager_<InitializeUnityBilling>d__14>__
                );
      return;
    }
  }
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_48,(MethodInfo *)0x0);
  lVar1 = _DAT_01edbbc8;
  (__this->fields).__1__state = -2;
  if (*(int *)(lVar1 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== IapManager.<InitializeUnityBilling>d__14$$SetStateMachine  @ VA 0xE68058 (file offset 0xE64058)
// il2cpp signature: void IapManager__InitializeUnityBilling_d__14__SetStateMachine (IapManager__InitializeUnityBilling_d__14_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<InitializeUnityBilling>d__14__SetStateMachine
               (IapManager__InitializeUnityBilling_d__14_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a395 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a395 = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== IapManager.<OnUnityPendingOrder>d__22$$MoveNext  @ VA 0xE680C0 (file offset 0xE640C0)
// il2cpp signature: void IapManager__OnUnityPendingOrder_d__22__MoveNext (IapManager__OnUnityPendingOrder_d__22_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<OnUnityPendingOrder>d__22__MoveNext
               (IapManager__OnUnityPendingOrder_d__22_o *__this,MethodInfo *method)

{
  ushort uVar1;
  MethodInfo_F05764 *method_00;
  bool bVar2;
  System_Object_array *pSVar3;
  long lVar4;
  Il2CppMethodPointer *ppIVar5;
  long *plVar6;
  undefined8 *puVar7;
  System_Nullable_Product__Fields SVar8;
  char *pcVar9;
  System_Threading_Tasks_Task_o *__this_00;
  undefined8 uVar10;
  MethodInfo *extraout_x1;
  MethodInfo *method_01;
  uint uVar11;
  ulong uVar12;
  UnityEngine_Purchasing_ICart_c *pUVar13;
  int32_t *piVar14;
  int *piVar15;
  IapManager_o *__this_01;
  EuphoriaGames_DeathPark_Utils_Logger_o *pEVar16;
  UnityEngine_Purchasing_ICart_o *pUVar17;
  System_String_o *id;
  System_Nullable_Product__o *pSVar18;
  UnityEngine_Purchasing_PendingOrder_o *pUVar19;
  System_Nullable_T__o __this_02;
  System_Runtime_CompilerServices_TaskAwaiter_Fields SStack_58;
  int32_t iStack_44;
  
  if ((bRam000000000205a396 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_IapManager_<OnUnityPendingOrder>d__22>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede010);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8948);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edeba8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Nullable<Product>_get_HasValue__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Nullable<Product>_get_Value__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7055);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15198);
    bRam000000000205a396 = 1;
    method = extraout_x1;
  }
  __this_01 = (__this->fields).__4__this;
  SStack_58.m_task = (System_Threading_Tasks_Task_o *)0x0;
  if ((__this->fields).__1__state == 0) {
    SStack_58.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    if (*(int *)(_DAT_01edeba8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edeba8,method);
    }
    pEVar16 = (EuphoriaGames_DeathPark_Utils_Logger_o *)**(undefined8 **)(_DAT_01edeba8 + 0xb8);
    pSVar3 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,2);
    if (pSVar3 == (System_Object_array *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if ((_StringLiteral_7055 != (Il2CppObject *)0x0) &&
       (lVar4 = il2cpp_codegen_isinst(_StringLiteral_7055,(((pSVar3->obj).klass)->_1).element_class)
       , lVar4 == 0)) {
      uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar10,0);
    }
    uVar12 = (ulong)(uint)pSVar3->max_length;
    if (uVar12 == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    pSVar3->m_Items[0] = _StringLiteral_7055;
    pUVar19 = (__this->fields).order;
    if (pUVar19 != (UnityEngine_Purchasing_PendingOrder_o *)0x0) {
      lVar4 = il2cpp_codegen_isinst(pUVar19,(((pSVar3->obj).klass)->_1).element_class);
      if (lVar4 == 0) {
        uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(uVar10,0);
      }
      uVar12 = pSVar3->max_length;
    }
    if ((uVar12 & 0xfffffffe) == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    pSVar3->m_Items[1] = (Il2CppObject *)pUVar19;
    if (pEVar16 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    EuphoriaGames_DeathPark_Utils_Logger__Log(pEVar16,pSVar3,(MethodInfo *)0x0);
    pUVar19 = (__this->fields).order;
    if (pUVar19 == (UnityEngine_Purchasing_PendingOrder_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pUVar17 = (pUVar19->fields).super._CartOrdered_k__BackingField;
    if (pUVar17 == (UnityEngine_Purchasing_ICart_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pUVar13 = pUVar17->klass;
    uVar1._0_1_ = (pUVar13->_2).rank;
    uVar1._1_1_ = (pUVar13->_2).minimumAlignment;
    uVar12 = (ulong)uVar1;
    if (uVar12 != 0) {
      piVar14 = &((pUVar13->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2))->interfaceType == _DAT_01ede010) {
          ppIVar5 = &pUVar13->vtable[*piVar14].methodPtr;
          goto LAB_00e682a8;
        }
        uVar12 = uVar12 - 1;
        piVar14 = piVar14 + 4;
      } while (uVar12 != 0);
    }
    ppIVar5 = (Il2CppMethodPointer *)
              il2cpp_codegen_get_interface_invoke_data(pUVar17,_DAT_01ede010,0);
LAB_00e682a8:
    plVar6 = (long *)(**ppIVar5)(pUVar17,(MethodInfo *)ppIVar5[1]);
    if (plVar6 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    lVar4 = *plVar6;
    uVar12 = (ulong)*(ushort *)(lVar4 + 0x12e);
    if (uVar12 != 0) {
      piVar15 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
      do {
        if (*(long *)(piVar15 + -2) == _DAT_01ed8948) {
          puVar7 = (undefined8 *)(lVar4 + (long)*piVar15 * 0x10 + 0x138);
          goto LAB_00e68310;
        }
        uVar12 = uVar12 - 1;
        piVar15 = piVar15 + 4;
      } while (uVar12 != 0);
    }
    puVar7 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar6,_DAT_01ed8948,0);
LAB_00e68310:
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
    id = *(System_String_o **)(lVar4 + 0x10);
    SVar8 = (System_Nullable_Product__Fields)
            Shop_ProductConverter__GetProductByPurchaseId(id,(MethodInfo *)0x0);
    pSVar18 = &(__this->fields)._product_5__2;
    pSVar18->fields = SVar8;
    lVar4 = *(long *)(_Method_System_Nullable<Product>_get_HasValue__ + 0x20);
    if ((*(ushort *)(lVar4 + 0x135) & 1) == 0) {
      lVar4 = func_0x00d58bd8();
    }
    pcVar9 = (char *)il2cpp_codegen_get_instance_field_address
                               (pSVar18,*(undefined8 *)
                                         (*(long *)(*(long *)(lVar4 + 0xc0) + 8) + 0x80));
    if (*pcVar9 == '\0') {
      if (*(int *)(_DAT_01edeba8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pEVar16 = (EuphoriaGames_DeathPark_Utils_Logger_o *)**(undefined8 **)(_DAT_01edeba8 + 0xb8);
      pSVar3 = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,3);
      if (pSVar3 == (System_Object_array *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      if ((_StringLiteral_7055 != (Il2CppObject *)0x0) &&
         (lVar4 = il2cpp_codegen_isinst
                            (_StringLiteral_7055,(((pSVar3->obj).klass)->_1).element_class),
         lVar4 == 0)) {
        uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_exception(uVar10,0);
      }
      uVar12 = (ulong)(uint)pSVar3->max_length;
      if (uVar12 == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pSVar3->m_Items[0] = _StringLiteral_7055;
      if (_StringLiteral_15198 != (Il2CppObject *)0x0) {
        lVar4 = il2cpp_codegen_isinst
                          (_StringLiteral_15198,(((pSVar3->obj).klass)->_1).element_class);
        if (lVar4 == 0) {
          uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_exception(uVar10,0);
        }
        uVar12 = pSVar3->max_length;
      }
      uVar11 = (uint)uVar12;
      if ((uVar12 & 0xfffffffe) == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pSVar3->m_Items[1] = _StringLiteral_15198;
      if (id != (System_String_o *)0x0) {
        lVar4 = il2cpp_codegen_isinst(id,(((pSVar3->obj).klass)->_1).element_class);
        if (lVar4 == 0) {
          uVar10 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_exception(uVar10,0);
        }
        uVar11 = (uint)pSVar3->max_length;
      }
      if (uVar11 < 3) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      pSVar3->m_Items[2] = (Il2CppObject *)id;
      if (pEVar16 == (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      EuphoriaGames_DeathPark_Utils_Logger__Warn(pEVar16,pSVar3,(MethodInfo *)0x0);
      goto LAB_00e684d4;
    }
    pUVar19 = (__this->fields).order;
    if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_00 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__ConfirmPurchase
                          (pUVar19,(MethodInfo *)0x0);
    if (__this_00 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_58.m_task =
         (System_Threading_Tasks_Task_o *)
         System_Threading_Tasks_Task__GetAwaiter(__this_00,(MethodInfo *)0x0);
    bVar2 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_58,(MethodInfo *)0x0);
    if (!bVar2) {
      (__this->fields).__1__state = 0;
      method_00 = 
      _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_IapManager_<OnUnityPendingOrder>d__22>__
      ;
      (__this->fields).__u__1.fields.m_task = SStack_58.m_task;
      System_Runtime_CompilerServices_AsyncVoidMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_58,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,method_00);
      return;
    }
  }
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_58,(MethodInfo *)0x0);
  __this_02.fields.value = (Il2CppObject *)&iStack_44;
  __this_02.fields._0_8_ = &(__this->fields)._product_5__2;
  method_01 = _Method_System_Nullable<Product>_get_Value__;
  System_Nullable<__Il2CppFullySharedGenericStructType>__get_Value
            (__this_02,(MethodInfo_1028080 *)_Method_System_Nullable<Product>_get_Value__);
  if (__this_01 == (IapManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  IapManager__OnPurchaseSuccess(__this_01,iStack_44,method_01);
  (__this->fields)._product_5__2.fields = (System_Nullable_Product__Fields)0x0;
LAB_00e684d4:
  (__this->fields).__1__state = -2;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== IapManager.<OnUnityPendingOrder>d__22$$SetStateMachine  @ VA 0xE6878C (file offset 0xE6478C)
// il2cpp signature: void IapManager__OnUnityPendingOrder_d__22__SetStateMachine (IapManager__OnUnityPendingOrder_d__22_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<OnUnityPendingOrder>d__22__SetStateMachine
               (IapManager__OnUnityPendingOrder_d__22_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== IapManager.<RestorePurchases>d__26$$MoveNext  @ VA 0xE68798 (file offset 0xE64798)
// il2cpp signature: void IapManager__RestorePurchases_d__26__MoveNext (IapManager__RestorePurchases_d__26_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<RestorePurchases>d__26__MoveNext
               (IapManager__RestorePurchases_d__26_o *__this,MethodInfo *method)

{
  MethodInfo_F05764 *method_00;
  bool bVar1;
  System_Object_array *args;
  long lVar2;
  System_Threading_Tasks_Task_o *__this_00;
  undefined8 uVar3;
  MethodInfo *extraout_x1;
  EuphoriaGames_DeathPark_Utils_Logger_o *__this_01;
  System_Runtime_CompilerServices_TaskAwaiter_Fields SStack_28;
  
  if ((bRam000000000205a397 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_IapManager_<RestorePurchases>d__26>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edeba8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edafe8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7833);
    bRam000000000205a397 = 1;
    method = extraout_x1;
  }
  SStack_28.m_task = (System_Threading_Tasks_Task_o *)0x0;
  if ((__this->fields).__1__state == 0) {
    SStack_28.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
LAB_00e68910:
    System_Runtime_CompilerServices_TaskAwaiter__GetResult
              ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_28,(MethodInfo *)0x0);
    (__this->fields).__1__state = -2;
    System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetResult
              (&(__this->fields).__t__builder,(MethodInfo *)0x0);
    return;
  }
  if (*(int *)(_DAT_01edeba8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edeba8,method);
  }
  __this_01 = (EuphoriaGames_DeathPark_Utils_Logger_o *)**(undefined8 **)(_DAT_01edeba8 + 0xb8);
  args = (System_Object_array *)il2cpp_codegen_array_new(_DAT_01edafe8,1);
  if (args != (System_Object_array *)0x0) {
    if ((_StringLiteral_7833 != (Il2CppObject *)0x0) &&
       (lVar2 = il2cpp_codegen_isinst(_StringLiteral_7833,(((args->obj).klass)->_1).element_class),
       lVar2 == 0)) {
      uVar3 = func_0x00d21838();
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_exception(uVar3,0);
    }
    if ((int)args->max_length == 0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    args->m_Items[0] = _StringLiteral_7833;
    if (__this_01 != (EuphoriaGames_DeathPark_Utils_Logger_o *)0x0) {
      EuphoriaGames_DeathPark_Utils_Logger__Log(__this_01,args,(MethodInfo *)0x0);
      if (*(int *)(_EuphoriaGames_DeathPark_Billing_UnityBillingManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      __this_00 = EuphoriaGames_DeathPark_Billing_UnityBillingManager__RestorePurchases
                            ((MethodInfo *)0x0);
      if (__this_00 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      SStack_28.m_task =
           (System_Threading_Tasks_Task_o *)
           System_Threading_Tasks_Task__GetAwaiter(__this_00,(MethodInfo *)0x0);
      bVar1 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                        ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_28,(MethodInfo *)0x0
                        );
      if (!bVar1) {
        (__this->fields).__1__state = 0;
        method_00 = 
        _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_IapManager_<RestorePurchases>d__26>__
        ;
        (__this->fields).__u__1.fields.m_task = SStack_28.m_task;
        System_Runtime_CompilerServices_AsyncVoidMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                  (&(__this->fields).__t__builder,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_28,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,method_00);
        return;
      }
      goto LAB_00e68910;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== IapManager.<RestorePurchases>d__26$$SetStateMachine  @ VA 0xE68AFC (file offset 0xE64AFC)
// il2cpp signature: void IapManager__RestorePurchases_d__26__SetStateMachine (IapManager__RestorePurchases_d__26_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void IapManager_<RestorePurchases>d__26__SetStateMachine
               (IapManager__RestorePurchases_d__26_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}


