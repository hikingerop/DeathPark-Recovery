// Ghidra 11.4.2 decompilation of IL2CPP class PaidSettings from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== PaidSettings$$add_OnPaidSettingChanged  @ VA 0xE88C74 (file offset 0xE84C74)
// il2cpp signature: void PaidSettings__add_OnPaidSettingChanged (PaidSettings_o* __this, System_Action_Product__o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PaidSettings__add_OnPaidSettingChanged
               (PaidSettings_o *__this,System_Action_Product__o *value,MethodInfo *method)

{
  undefined8 uVar1;
  bool bVar2;
  System_Delegate_o *pSVar3;
  long lVar4;
  System_Action_Product__o *pSVar5;
  System_Action_Product__o *a;
  
  if ((bRam000000000205a505 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5dd0);
    bRam000000000205a505 = 1;
  }
  a = (__this->fields).OnPaidSettingChanged;
  do {
    pSVar3 = System_Delegate__Combine
                       ((System_Delegate_o *)a,(System_Delegate_o *)value,(MethodInfo *)0x0);
    uVar1 = _DAT_01ed5dd0;
    if (pSVar3 == (System_Delegate_o *)0x0) {
      lVar4 = 0;
    }
    else {
      lVar4 = il2cpp_codegen_isinst(pSVar3,_DAT_01ed5dd0);
      if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_invalid_cast_exception(pSVar3,uVar1);
      }
    }
    pSVar5 = (System_Action_Product__o *)il2cpp_Interlocked_CompareExchange(&__this->fields,lVar4,a)
    ;
    bVar2 = pSVar5 != a;
    a = pSVar5;
  } while (bVar2);
  return;
}



// ===== PaidSettings$$remove_OnPaidSettingChanged  @ VA 0xE88D24 (file offset 0xE84D24)
// il2cpp signature: void PaidSettings__remove_OnPaidSettingChanged (PaidSettings_o* __this, System_Action_Product__o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PaidSettings__remove_OnPaidSettingChanged
               (PaidSettings_o *__this,System_Action_Product__o *value,MethodInfo *method)

{
  undefined8 uVar1;
  bool bVar2;
  System_Delegate_o *pSVar3;
  long lVar4;
  System_Action_Product__o *pSVar5;
  System_Action_Product__o *source;
  
  if ((bRam000000000205a506 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5dd0);
    bRam000000000205a506 = 1;
  }
  source = (__this->fields).OnPaidSettingChanged;
  do {
    pSVar3 = System_Delegate__Remove
                       ((System_Delegate_o *)source,(System_Delegate_o *)value,(MethodInfo *)0x0);
    uVar1 = _DAT_01ed5dd0;
    if (pSVar3 == (System_Delegate_o *)0x0) {
      lVar4 = 0;
    }
    else {
      lVar4 = il2cpp_codegen_isinst(pSVar3,_DAT_01ed5dd0);
      if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_invalid_cast_exception(pSVar3,uVar1);
      }
    }
    pSVar5 = (System_Action_Product__o *)
             il2cpp_Interlocked_CompareExchange(&__this->fields,lVar4,source);
    bVar2 = pSVar5 != source;
    source = pSVar5;
  } while (bVar2);
  return;
}



// ===== PaidSettings$$get_NoAds  @ VA 0xE88DD4 (file offset 0xE84DD4)
// il2cpp signature: bool PaidSettings__get_NoAds (PaidSettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool PaidSettings__get_NoAds(PaidSettings_o *__this,MethodInfo *method)

{
  return (__this->fields)._NoAds_k__BackingField;
}



// ===== PaidSettings$$set_NoAds  @ VA 0xE88DDC (file offset 0xE84DDC)
// il2cpp signature: void PaidSettings__set_NoAds (PaidSettings_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PaidSettings__set_NoAds(PaidSettings_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._NoAds_k__BackingField = value;
  return;
}



// ===== PaidSettings$$get_ClownControl  @ VA 0xE88DE4 (file offset 0xE84DE4)
// il2cpp signature: bool PaidSettings__get_ClownControl (PaidSettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool PaidSettings__get_ClownControl(PaidSettings_o *__this,MethodInfo *method)

{
  return (__this->fields)._ClownControl_k__BackingField;
}



// ===== PaidSettings$$set_ClownControl  @ VA 0xE88DEC (file offset 0xE84DEC)
// il2cpp signature: void PaidSettings__set_ClownControl (PaidSettings_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PaidSettings__set_ClownControl(PaidSettings_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._ClownControl_k__BackingField = value;
  return;
}



// ===== PaidSettings$$Init  @ VA 0xE88DF4 (file offset 0xE84DF4)
// il2cpp signature: void PaidSettings__Init (PaidSettings_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PaidSettings__Init(PaidSettings_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  IapManager_OnSuccessPurchase_o *value;
  Il2CppClass *__this_00;
  
  if ((bRam000000000205a507 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnSuccessPurchase_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PaidSettings_OnPurchaseNonConsumable__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a507 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    __this_00 = pIVar1[3].klass;
    value = (IapManager_OnSuccessPurchase_o *)
            il2cpp_codegen_object_new(_IapManager_OnSuccessPurchase_TypeInfo);
    IapManager_OnSuccessPurchase___ctor();
    if (__this_00 != (Il2CppClass *)0x0) {
      IapManager__add_OnPurchaseNonConsumable((IapManager_o *)__this_00,value,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PaidSettings$$CheckSettings  @ VA 0xE88E9C (file offset 0xE84E9C)
// il2cpp signature: void PaidSettings__CheckSettings (PaidSettings_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PaidSettings__CheckSettings(PaidSettings_o *__this,MethodInfo *method)

{
  bool bVar1;
  PaidSettings_o *pPVar2;
  PaidSettings_o *extraout_x0;
  MethodInfo *in_x2;
  System_Action_Product__o *pSVar3;
  undefined4 uStack_18;
  undefined4 uStack_14;
  
  pPVar2 = __this;
  if ((bRam000000000205a508 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3164);
    pPVar2 = (PaidSettings_o *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3165);
    bRam000000000205a508 = 1;
  }
  bVar1 = PaidSettings__CheckBuyState(pPVar2,0,in_x2);
  pPVar2 = (PaidSettings_o *)(ulong)bVar1;
  if (!bVar1) {
    bVar1 = PaidSettings__CheckBuyState(pPVar2,0xd,in_x2);
    pPVar2 = (PaidSettings_o *)(ulong)bVar1;
    if (!bVar1) {
      pPVar2 = (PaidSettings_o *)
               Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (pPVar2 == (PaidSettings_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      if (*(char *)((long)&pPVar2[1].klass + 2) == '\0') goto LAB_00e88f6c;
    }
  }
  if ((__this->fields)._NoAds_k__BackingField == false) {
    pSVar3 = (__this->fields).OnPaidSettingChanged;
    (__this->fields)._NoAds_k__BackingField = true;
    if (pSVar3 != (System_Action_Product__o *)0x0) {
      in_x2 = (MethodInfo *)(pSVar3->fields).super.super.method;
      uStack_18 = 0;
      (*(code *)(pSVar3->fields).super.super.invoke_impl)
                ((pSVar3->fields).super.super.method_code,&uStack_18);
    }
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log(_StringLiteral_3165,(MethodInfo *)0x0);
    pPVar2 = extraout_x0;
  }
LAB_00e88f6c:
  bVar1 = PaidSettings__CheckBuyState(pPVar2,1,in_x2);
  if ((bVar1) && ((__this->fields)._ClownControl_k__BackingField == false)) {
    pSVar3 = (__this->fields).OnPaidSettingChanged;
    (__this->fields)._ClownControl_k__BackingField = true;
    if (pSVar3 != (System_Action_Product__o *)0x0) {
      uStack_14 = 1;
      (*(code *)(pSVar3->fields).super.super.invoke_impl)
                ((pSVar3->fields).super.super.method_code,&uStack_14,
                 (pSVar3->fields).super.super.method);
    }
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log(_StringLiteral_3164,(MethodInfo *)0x0);
  }
  return;
}



// ===== PaidSettings$$CheckBuyState  @ VA 0xE8900C (file offset 0xE8500C)
// il2cpp signature: bool PaidSettings__CheckBuyState (PaidSettings_o* __this, int32_t product, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool PaidSettings__CheckBuyState(PaidSettings_o *__this,int32_t product,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  
  if ((bRam000000000205a509 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a509 = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[3].klass != (Il2CppClass *)0x0)) {
    bVar1 = IapManager__CheckBuyState((IapManager_o *)pIVar2[3].klass,product,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PaidSettings$$OnPurchaseNonConsumable  @ VA 0xE8906C (file offset 0xE8506C)
// il2cpp signature: void PaidSettings__OnPurchaseNonConsumable (PaidSettings_o* __this, int32_t product, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PaidSettings__OnPurchaseNonConsumable
               (PaidSettings_o *__this,int32_t product,MethodInfo *method)

{
  int iVar1;
  System_Action_Product__o *pSVar2;
  undefined8 *puVar3;
  undefined4 uStack_28;
  undefined4 uStack_24;
  
  if ((bRam000000000205a50a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7035);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7036);
    bRam000000000205a50a = 1;
  }
  if (product != 0xd) {
    if (product == 1) {
      pSVar2 = (__this->fields).OnPaidSettingChanged;
      (__this->fields)._ClownControl_k__BackingField = true;
      if (pSVar2 != (System_Action_Product__o *)0x0) {
        uStack_24 = 1;
        (*(code *)(pSVar2->fields).super.super.invoke_impl)
                  ((pSVar2->fields).super.super.method_code,&uStack_24,
                   (pSVar2->fields).super.super.method);
      }
      iVar1 = *(int *)(_DAT_01edce48 + 0xe4);
      puVar3 = (undefined8 *)&StringLiteral_7035;
      goto joined_r0x00e8910c;
    }
    if (product != 0) {
      return;
    }
  }
  pSVar2 = (__this->fields).OnPaidSettingChanged;
  (__this->fields)._NoAds_k__BackingField = true;
  if (pSVar2 != (System_Action_Product__o *)0x0) {
    uStack_28 = 0;
    (*(code *)(pSVar2->fields).super.super.invoke_impl)
              ((pSVar2->fields).super.super.method_code,&uStack_28,
               (pSVar2->fields).super.super.method);
  }
  iVar1 = *(int *)(_DAT_01edce48 + 0xe4);
  puVar3 = (undefined8 *)&StringLiteral_7036;
joined_r0x00e8910c:
  if (iVar1 == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Debug__Log((Il2CppObject *)*puVar3,(MethodInfo *)0x0);
  return;
}



// ===== PaidSettings$$.ctor  @ VA 0xE89178 (file offset 0xE85178)
// il2cpp signature: void PaidSettings___ctor (PaidSettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PaidSettings___ctor(PaidSettings_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}


