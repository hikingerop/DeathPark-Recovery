// Ghidra 11.4.2 decompilation of IL2CPP class EuphoriaGames.DeathPark.RuStore.RuStoreException from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EuphoriaGames.DeathPark.RuStore.RuStoreException$$get_Error  @ VA 0xEB31D8 (file offset 0xEAF1D8)
// il2cpp signature: RuStore_RuStoreError_o* EuphoriaGames_DeathPark_RuStore_RuStoreException__get_Error (EuphoriaGames_DeathPark_RuStore_RuStoreException_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

RuStore_RuStoreError_o *
EuphoriaGames_DeathPark_RuStore_RuStoreException__get_Error
          (EuphoriaGames_DeathPark_RuStore_RuStoreException_o *__this,MethodInfo *method)

{
  return (__this->fields)._Error_k__BackingField;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStoreException$$.ctor  @ VA 0xEB31E0 (file offset 0xEAF1E0)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStoreException___ctor (EuphoriaGames_DeathPark_RuStore_RuStoreException_o* __this, RuStore_RuStoreError_o* error, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStoreException___ctor
               (EuphoriaGames_DeathPark_RuStore_RuStoreException_o *__this,
               RuStore_RuStoreError_o *error,MethodInfo *method)

{
  uint uVar1;
  System_String_array *values;
  System_String_o *pSVar2;
  undefined1 auVar3 [16];
  
  if ((bRam000000000205a70d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5e0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb1d8);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_187);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10822);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_963);
    bRam000000000205a70d = 1;
  }
  auVar3 = il2cpp_codegen_array_new(_DAT_01edb1d8,6);
  values = auVar3._0_8_;
  if ((error != (RuStore_RuStoreError_o *)0x0) && (values != (System_String_array *)0x0)) {
    uVar1 = (uint)values->max_length;
    if ((((uVar1 != 0) && (values->m_Items[0] = (error->fields).description, uVar1 != 1)) &&
        (values->m_Items[1] = _StringLiteral_187, 2 < uVar1)) &&
       (values->m_Items[2] = (error->fields).name, uVar1 != 3)) {
      values->m_Items[3] = _StringLiteral_963;
      pSVar2 = EuphoriaGames_DeathPark_RuStore_RuStoreException__GetCode(error,auVar3._8_8_);
      uVar1 = (uint)values->max_length;
      if ((4 < uVar1) && (values->m_Items[4] = pSVar2, uVar1 != 5)) {
        values->m_Items[5] = _StringLiteral_10822;
        pSVar2 = System_String__Concat(values,(MethodInfo *)0x0);
        if (*(int *)(_DAT_01edd5e0 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(_DAT_01edd5e0);
        }
        System_Exception___ctor((System_Exception_o *)__this,pSVar2,(MethodInfo *)0x0);
        (__this->fields)._Error_k__BackingField = error;
        return;
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_index_out_of_range_exception();
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStoreException$$GetCode  @ VA 0xEB333C (file offset 0xEAF33C)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_RuStore_RuStoreException__GetCode (RuStore_RuStoreError_o* error, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_RuStore_RuStoreException__GetCode
          (RuStore_RuStoreError_o *error,MethodInfo *method)

{
  byte bVar1;
  System_String_o *pSVar2;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  System_String_o *pSVar3;
  System_Enum_o SStack_38;
  int32_t iStack_28;
  
  if ((bRam000000000205a711 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayErrorCode_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&RuStore_PayClient_RuStorePaymentException_RuStorePaymentNetworkException_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_Utils_StringExtension_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10122);
    bRam000000000205a711 = 1;
    method = extraout_x1;
  }
  if (error == (RuStore_RuStoreError_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  bVar1 = (_RuStore_PayClient_RuStorePaymentException_RuStorePaymentNetworkException_TypeInfo->_2).
          naturalAligment;
  if (((error->klass->_2).naturalAligment < bVar1) ||
     ((error->klass->_2).typeHierarchy[(ulong)bVar1 - 1] !=
      _RuStore_PayClient_RuStorePaymentException_RuStorePaymentNetworkException_TypeInfo)) {
    pSVar3 = (error->fields).description;
    if (pSVar3 == (System_String_o *)0x0) {
      pSVar3 = (System_String_o *)0x0;
    }
    else {
      if (*(int *)(_EuphoriaGames_DeathPark_Utils_StringExtension_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
        method = extraout_x1_00;
      }
      pSVar3 = EuphoriaGames_DeathPark_Utils_StringExtension__ToPascalCase(pSVar3,method);
    }
    pSVar2 = _StringLiteral_10122;
    if (pSVar3 != (System_String_o *)0x0) {
      pSVar2 = pSVar3;
    }
  }
  else {
    iStack_28 = EuphoriaGames_DeathPark_RuStore_RuStoreException__GetPaymentErrorCode
                          ((RuStore_PayClient_RuStorePaymentException_RuStorePaymentNetworkException_o
                            *)error,method);
    if (iStack_28 == 0) {
      pSVar2 = _StringLiteral_10122;
      if ((System_String_o *)error[1].monitor != (System_String_o *)0x0) {
        pSVar2 = (System_String_o *)error[1].monitor;
      }
    }
    else {
      SStack_38.klass = _EuphoriaGames_DeathPark_RuStore_RuStorePayErrorCode_TypeInfo;
      SStack_38.monitor = (void *)0xffffffffffffffff;
      pSVar2 = System_Enum__ToString(&SStack_38,(MethodInfo *)0x0);
    }
  }
  return pSVar2;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStoreException$$.ctor  @ VA 0xEB3468 (file offset 0xEAF468)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStoreException___ctor (EuphoriaGames_DeathPark_RuStore_RuStoreException_o* __this, System_String_o* name, int32_t code, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStoreException___ctor
               (EuphoriaGames_DeathPark_RuStore_RuStoreException_o *__this,System_String_o *name,
               int32_t code,MethodInfo *method)

{
  Il2CppObject *arg1;
  System_String_o *pSVar1;
  RuStore_RuStoreError_o *__this_00;
  System_Enum_o SStack_60;
  int32_t iStack_50;
  int32_t iStack_44;
  
  if ((bRam000000000205a70e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5e0);
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_RuStoreError_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePayErrorCode_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15646);
    bRam000000000205a70e = 1;
  }
  iStack_44 = code;
  arg1 = (Il2CppObject *)
         func_0x00d216f0(_EuphoriaGames_DeathPark_RuStore_RuStorePayErrorCode_TypeInfo,&iStack_44);
  pSVar1 = System_String__Format(_StringLiteral_15646,(Il2CppObject *)name,arg1,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edd5e0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5e0);
  }
  System_Exception___ctor((System_Exception_o *)__this,pSVar1,(MethodInfo *)0x0);
  __this_00 = (RuStore_RuStoreError_o *)il2cpp_codegen_object_new(_RuStore_RuStoreError_TypeInfo);
  RuStore_RuStoreError___ctor(__this_00,(MethodInfo *)0x0);
  if (__this_00 != (RuStore_RuStoreError_o *)0x0) {
    SStack_60.klass = _EuphoriaGames_DeathPark_RuStore_RuStorePayErrorCode_TypeInfo;
    (__this_00->fields).name = name;
    SStack_60.monitor = (void *)0xffffffffffffffff;
    iStack_50 = code;
    pSVar1 = System_Enum__ToString(&SStack_60,(MethodInfo *)0x0);
    (__this->fields)._Error_k__BackingField = __this_00;
    (__this_00->fields).description = pSVar1;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStoreException$$IsAlreadyPaidFailure  @ VA 0xEB3598 (file offset 0xEAF598)
// il2cpp signature: bool EuphoriaGames_DeathPark_RuStore_RuStoreException__IsAlreadyPaidFailure (EuphoriaGames_DeathPark_RuStore_RuStoreException_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_RuStore_RuStoreException__IsAlreadyPaidFailure
               (EuphoriaGames_DeathPark_RuStore_RuStoreException_o *__this,MethodInfo *method)

{
  int32_t iVar1;
  
  iVar1 = EuphoriaGames_DeathPark_RuStore_RuStoreException__GetPaymentErrorCode
                    ((__this->fields)._Error_k__BackingField,method);
  return iVar1 == 0x3d0914 || (iVar1 == 0x3d0915 || iVar1 == 0x3d0929);
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStoreException$$GetPaymentErrorCode  @ VA 0xEB35D8 (file offset 0xEAF5D8)
// il2cpp signature: int32_t EuphoriaGames_DeathPark_RuStore_RuStoreException__GetPaymentErrorCode (RuStore_RuStoreError_o* error, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t EuphoriaGames_DeathPark_RuStore_RuStoreException__GetPaymentErrorCode
                  (RuStore_RuStoreError_o *error,MethodInfo *method)

{
  byte bVar1;
  int32_t iVar2;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a712 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&RuStore_PayClient_RuStorePaymentException_RuStorePaymentNetworkException_TypeInfo);
    bRam000000000205a712 = 1;
    method = extraout_x1;
  }
  if (error != (RuStore_RuStoreError_o *)0x0) {
    bVar1 = (_RuStore_PayClient_RuStorePaymentException_RuStorePaymentNetworkException_TypeInfo->_2)
            .naturalAligment;
    if ((bVar1 <= (error->klass->_2).naturalAligment) &&
       ((error->klass->_2).typeHierarchy[(ulong)bVar1 - 1] ==
        _RuStore_PayClient_RuStorePaymentException_RuStorePaymentNetworkException_TypeInfo)) {
      iVar2 = EuphoriaGames_DeathPark_RuStore_RuStoreException__GetPaymentErrorCode
                        ((RuStore_PayClient_RuStorePaymentException_RuStorePaymentNetworkException_o
                          *)error,method);
      return iVar2;
    }
  }
  return 0;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStoreException$$IsNotAuthorized  @ VA 0xEB365C (file offset 0xEAF65C)
// il2cpp signature: bool EuphoriaGames_DeathPark_RuStore_RuStoreException__IsNotAuthorized (EuphoriaGames_DeathPark_RuStore_RuStoreException_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_RuStore_RuStoreException__IsNotAuthorized
               (EuphoriaGames_DeathPark_RuStore_RuStoreException_o *__this,MethodInfo *method)

{
  uint uVar1;
  
  uVar1 = EuphoriaGames_DeathPark_RuStore_RuStoreException__GetPaymentErrorCode
                    ((__this->fields)._Error_k__BackingField,method);
  return uVar1 == 0x3d3011 || (uVar1 & 0xfffffffe) == 0x3d3012;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStoreException$$IsCancelled  @ VA 0xEB368C (file offset 0xEAF68C)
// il2cpp signature: bool EuphoriaGames_DeathPark_RuStore_RuStoreException__IsCancelled (EuphoriaGames_DeathPark_RuStore_RuStoreException_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_RuStore_RuStoreException__IsCancelled
               (EuphoriaGames_DeathPark_RuStore_RuStoreException_o *__this,MethodInfo *method)

{
  bool bVar1;
  RuStore_RuStoreError_o *pRVar2;
  
  if ((bRam000000000205a70f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&RuStore_PayClient_RuStorePaymentException_ProductPurchaseCancelled_TypeInfo);
    bRam000000000205a70f = 1;
  }
  pRVar2 = (__this->fields)._Error_k__BackingField;
  if (pRVar2 == (RuStore_RuStoreError_o *)0x0) {
    bVar1 = false;
  }
  else {
    bVar1 = pRVar2->klass ==
            _RuStore_PayClient_RuStorePaymentException_ProductPurchaseCancelled_TypeInfo;
  }
  return bVar1;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStoreException$$GetCancelledPurchaseId  @ VA 0xEB36EC (file offset 0xEAF6EC)
// il2cpp signature: System_String_o* EuphoriaGames_DeathPark_RuStore_RuStoreException__GetCancelledPurchaseId (EuphoriaGames_DeathPark_RuStore_RuStoreException_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
EuphoriaGames_DeathPark_RuStore_RuStoreException__GetCancelledPurchaseId
          (EuphoriaGames_DeathPark_RuStore_RuStoreException_o *__this,MethodInfo *method)

{
  undefined4 uVar1;
  System_String_o *pSVar2;
  undefined8 uVar3;
  RuStore_RuStoreError_o *pRVar4;
  long *plVar5;
  System_String_o *pSStack_18;
  
  if ((bRam000000000205a710 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_RuStore_PayClient_BaseValue<string>_get_value__);
    il2cpp_codegen_initialize_runtime_metadata
              (&RuStore_PayClient_RuStorePaymentException_ProductPurchaseCancelled_TypeInfo);
    bRam000000000205a710 = 1;
  }
  pRVar4 = (__this->fields)._Error_k__BackingField;
  if ((pRVar4 == (RuStore_RuStoreError_o *)0x0) ||
     (pRVar4->klass != _RuStore_PayClient_RuStorePaymentException_ProductPurchaseCancelled_TypeInfo)
     ) {
    pSVar2 = (System_String_o *)0x0;
  }
  else {
    pSVar2 = pRVar4[1].fields.name;
    if (pSVar2 != (System_String_o *)0x0) {
      plVar5 = *(long **)(*(long *)(_Method_RuStore_PayClient_BaseValue<string>_get_value__ + 0x20)
                         + 0xc0);
      uVar1 = *(undefined4 *)(plVar5[1] + 0xfc);
      uVar3 = il2cpp_codegen_get_instance_field_address(pSVar2,*(undefined8 *)(*plVar5 + 0x80));
      func_0x01d1c5e0(&pSStack_18,uVar3,uVar1);
      pSVar2 = pSStack_18;
    }
  }
  return pSVar2;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStoreException$$GetPaymentErrorCode  @ VA 0xEB3798 (file offset 0xEAF798)
// il2cpp signature: int32_t EuphoriaGames_DeathPark_RuStore_RuStoreException__GetPaymentErrorCode (RuStore_PayClient_RuStorePaymentException_RuStorePaymentNetworkException_o* exception, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t EuphoriaGames_DeathPark_RuStore_RuStoreException__GetPaymentErrorCode
                  (RuStore_PayClient_RuStorePaymentException_RuStorePaymentNetworkException_o
                   *exception,MethodInfo *method)

{
  System_RuntimeTypeHandle_o handle;
  bool bVar1;
  System_Type_o *enumType;
  Il2CppObject *value;
  undefined1 auVar2 [16];
  int32_t iStack_18;
  int32_t iStack_14;
  
  auVar2._8_8_ = method;
  auVar2._0_8_ = exception;
  if ((bRam000000000205a713 & 1) == 0) {
    auVar2 = il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5120);
    bRam000000000205a713 = 1;
  }
  iStack_14 = 0;
  if (exception == (RuStore_PayClient_RuStorePaymentException_RuStorePaymentNetworkException_o *)0x0
     ) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception(auVar2._0_8_,auVar2._8_8_);
  }
  bVar1 = System_Int32__TryParse
                    ((exception->fields)._code_k__BackingField,&iStack_14,(MethodInfo *)0x0);
  handle.fields.value = _DAT_01ed5120;
  if (bVar1) {
    if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    enumType = System_Type__GetTypeFromHandle(handle,(MethodInfo *)0x0);
    iStack_18 = iStack_14;
    value = (Il2CppObject *)func_0x00d216f0(uRam0000000002067380,&iStack_18);
    if (*(int *)(lRam00000000020673d0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(lRam00000000020673d0);
    }
    bVar1 = System_Enum__IsDefined(enumType,value,(MethodInfo *)0x0);
    if (!bVar1) {
      iStack_14 = 0;
    }
  }
  else {
    iStack_14 = 0;
  }
  return iStack_14;
}


