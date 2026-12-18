// Ghidra 11.4.2 decompilation of IL2CPP class TrainHintLight from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== TrainHintLight$$OnApplicationQuit  @ VA 0xE2C770 (file offset 0xE28770)
// il2cpp signature: void TrainHintLight__OnApplicationQuit (TrainHintLight_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainHintLight__OnApplicationQuit(TrainHintLight_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== TrainHintLight$$OnEnable  @ VA 0xE2C77C (file offset 0xE2877C)
// il2cpp signature: void TrainHintLight__OnEnable (TrainHintLight_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainHintLight__OnEnable(TrainHintLight_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a11e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c40);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TrainHintLight_OnTrainHint__);
    bRam000000000205a11e = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,method);
    method = extraout_x1_02;
  }
  __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar1 != 0) {
    eventName = *(System_String_o **)(lVar1 + 200);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StartListening<__Il2CppFullySharedGenericType>
                (__this_00,eventName,listener,_Method_EventManager_StartListening<bool>__);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TrainHintLight$$OnDisable  @ VA 0xE2C8BC (file offset 0xE288BC)
// il2cpp signature: void TrainHintLight__OnDisable (TrainHintLight_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainHintLight__OnDisable(TrainHintLight_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a11f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c40);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TrainHintLight_OnTrainHint__);
    bRam000000000205a11f = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,method);
    method = extraout_x1_02;
  }
  __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar1 != 0) {
    eventName = *(System_String_o **)(lVar1 + 200);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StopListening<__Il2CppFullySharedGenericType>
                (__this_00,eventName,listener,_Method_EventManager_StopListening<bool>__);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TrainHintLight$$OnTrainHint  @ VA 0xE2CA14 (file offset 0xE28A14)
// il2cpp signature: void TrainHintLight__OnTrainHint (TrainHintLight_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainHintLight__OnTrainHint(TrainHintLight_o *__this,bool isActive,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Coroutine_o *pUVar1;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_Material_o *__this_01;
  MethodInfo *method_00;
  MethodInfo *extraout_x1;
  
  method_00 = (MethodInfo *)(ulong)isActive;
  if ((bRam000000000205a120 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10966);
    bRam000000000205a120 = 1;
    method_00 = extraout_x1;
  }
  if (isActive) {
    routine = TrainHintLight__LightBlink(__this,method_00);
    pUVar1 = UnityEngine_MonoBehaviour__StartCoroutine
                       ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    (__this->fields)._lightBlink = pUVar1;
    return;
  }
  pUVar1 = (__this->fields)._lightBlink;
  if (pUVar1 != (UnityEngine_Coroutine_o *)0x0) {
    UnityEngine_MonoBehaviour__StopCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,pUVar1,(MethodInfo *)0x0);
  }
  __this_00 = (__this->fields).trainLight;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
    __this_01 = (__this->fields).material;
    if (__this_01 != (UnityEngine_Material_o *)0x0) {
      UnityEngine_Material__SetColor
                (__this_01,_StringLiteral_10966,
                 (UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40),(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TrainHintLight$$LightBlink  @ VA 0xE2CAD0 (file offset 0xE28AD0)
// il2cpp signature: System_Collections_IEnumerator_o* TrainHintLight__LightBlink (TrainHintLight_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
TrainHintLight__LightBlink(TrainHintLight_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a121 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TrainHintLight_<LightBlink>d__8_TypeInfo);
    bRam000000000205a121 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_TrainHintLight_<LightBlink>d__8_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TrainHintLight.<LightBlink>d__8$$.ctor  @ VA 0xE2CB30 (file offset 0xE28B30)
// il2cpp signature: void TrainHintLight__LightBlink_d__8___ctor (TrainHintLight__LightBlink_d__8_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainHintLight_<LightBlink>d__8___ctor
               (TrainHintLight__LightBlink_d__8_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TrainHintLight$$.ctor  @ VA 0xE2CB58 (file offset 0xE28B58)
// il2cpp signature: void TrainHintLight___ctor (TrainHintLight_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainHintLight___ctor(TrainHintLight_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== TrainHintLight.<LightBlink>d__8$$System.IDisposable.Dispose  @ VA 0xE2CB60 (file offset 0xE28B60)
// il2cpp signature: void TrainHintLight__LightBlink_d__8__System_IDisposable_Dispose (TrainHintLight__LightBlink_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainHintLight_<LightBlink>d__8__System_IDisposable_Dispose
               (TrainHintLight__LightBlink_d__8_o *__this,MethodInfo *method)

{
  return;
}



// ===== TrainHintLight.<LightBlink>d__8$$MoveNext  @ VA 0xE2CB64 (file offset 0xE28B64)
// il2cpp signature: bool TrainHintLight__LightBlink_d__8__MoveNext (TrainHintLight__LightBlink_d__8_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TrainHintLight_<LightBlink>d__8__MoveNext
               (TrainHintLight__LightBlink_d__8_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *pUVar2;
  UnityEngine_Material_o *pUVar3;
  UnityEngine_WaitForSecondsRealtime_o *__this_00;
  TrainHintLight_o *pTVar4;
  int32_t iVar5;
  UnityEngine_Color_o value;
  
  if ((bRam000000000205a122 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10966);
    bRam000000000205a122 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pTVar4 = (__this->fields).__4__this;
  if (iVar1 != 2) {
    if (iVar1 == 1) {
      (__this->fields).__1__state = -1;
      if ((pTVar4 == (TrainHintLight_o *)0x0) ||
         (pUVar2 = (pTVar4->fields).trainLight, pUVar2 == (UnityEngine_GameObject_o *)0x0))
      goto LAB_00e2cca0;
      UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
      pUVar3 = (pTVar4->fields).material;
      if (pUVar3 == (UnityEngine_Material_o *)0x0) goto LAB_00e2cca0;
      UnityEngine_Material__SetColor
                (pUVar3,_StringLiteral_10966,
                 (UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40),(MethodInfo *)0x0);
      iVar5 = 2;
      goto LAB_00e2cc60;
    }
    if (iVar1 != 0) {
      return false;
    }
  }
  (__this->fields).__1__state = -1;
  if ((pTVar4 != (TrainHintLight_o *)0x0) &&
     (pUVar2 = (pTVar4->fields).trainLight, pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
    UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
    pUVar3 = (pTVar4->fields).material;
    if (pUVar3 != (UnityEngine_Material_o *)0x0) {
      value.fields.b = 0.0;
      value.fields.a = 9.0;
      value.fields.r = 255.0;
      value.fields.g = 0.0;
      UnityEngine_Material__SetColor(pUVar3,_StringLiteral_10966,value,(MethodInfo *)0x0);
      iVar5 = 1;
LAB_00e2cc60:
      __this_00 = (UnityEngine_WaitForSecondsRealtime_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
      UnityEngine_WaitForSecondsRealtime___ctor(__this_00,0.5,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_00;
      (__this->fields).__1__state = iVar5;
      return true;
    }
  }
LAB_00e2cca0:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TrainHintLight.<LightBlink>d__8$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE2CCA4 (file offset 0xE28CA4)
// il2cpp signature: Il2CppObject* TrainHintLight__LightBlink_d__8__System_Collections_Generic_IEnumerator_System_Object__get_Current (TrainHintLight__LightBlink_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TrainHintLight_<LightBlink>d__8__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TrainHintLight__LightBlink_d__8_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TrainHintLight.<LightBlink>d__8$$System.Collections.IEnumerator.Reset  @ VA 0xE2CCAC (file offset 0xE28CAC)
// il2cpp signature: void TrainHintLight__LightBlink_d__8__System_Collections_IEnumerator_Reset (TrainHintLight__LightBlink_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainHintLight_<LightBlink>d__8__System_Collections_IEnumerator_Reset
               (TrainHintLight__LightBlink_d__8_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_TrainHintLight_<LightBlink>d__8_System_Collections_IEnumerator_Reset__)
  ;
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TrainHintLight.<LightBlink>d__8$$System.Collections.IEnumerator.get_Current  @ VA 0xE2CCE4 (file offset 0xE28CE4)
// il2cpp signature: Il2CppObject* TrainHintLight__LightBlink_d__8__System_Collections_IEnumerator_get_Current (TrainHintLight__LightBlink_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TrainHintLight_<LightBlink>d__8__System_Collections_IEnumerator_get_Current
          (TrainHintLight__LightBlink_d__8_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


