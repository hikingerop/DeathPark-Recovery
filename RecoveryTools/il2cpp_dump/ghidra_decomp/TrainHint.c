// Ghidra 11.4.2 decompilation of IL2CPP class TrainHint from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== TrainHint$$OnApplicationQuit  @ VA 0xE2C2BC (file offset 0xE282BC)
// il2cpp signature: void TrainHint__OnApplicationQuit (TrainHint_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainHint__OnApplicationQuit(TrainHint_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== TrainHint$$OnEnable  @ VA 0xE2C2C8 (file offset 0xE282C8)
// il2cpp signature: void TrainHint__OnEnable (TrainHint_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainHint__OnEnable(TrainHint_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a11a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c40);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TrainHint_OnTrainHint__);
    bRam000000000205a11a = 1;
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



// ===== TrainHint$$OnDisable  @ VA 0xE2C408 (file offset 0xE28408)
// il2cpp signature: void TrainHint__OnDisable (TrainHint_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainHint__OnDisable(TrainHint_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a11b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c40);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TrainHint_OnTrainHint__);
    bRam000000000205a11b = 1;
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



// ===== TrainHint$$OnTrainHint  @ VA 0xE2C560 (file offset 0xE28560)
// il2cpp signature: void TrainHint__OnTrainHint (TrainHint_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainHint__OnTrainHint(TrainHint_o *__this,bool isActive,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Coroutine_o *pUVar1;
  
  if (isActive) {
    routine = TrainHint__TrainHornFog(__this,(MethodInfo *)(ulong)isActive);
    pUVar1 = UnityEngine_MonoBehaviour__StartCoroutine
                       ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    (__this->fields)._trainFog = pUVar1;
  }
  else {
    pUVar1 = (__this->fields)._trainFog;
    if (pUVar1 != (UnityEngine_Coroutine_o *)0x0) {
      UnityEngine_MonoBehaviour__StopCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,pUVar1,(MethodInfo *)0x0);
      return;
    }
  }
  return;
}



// ===== TrainHint$$TrainHornFog  @ VA 0xE2C5AC (file offset 0xE285AC)
// il2cpp signature: System_Collections_IEnumerator_o* TrainHint__TrainHornFog (TrainHint_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * TrainHint__TrainHornFog(TrainHint_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a11c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TrainHint_<TrainHornFog>d__8_TypeInfo);
    bRam000000000205a11c = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_TrainHint_<TrainHornFog>d__8_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TrainHint.<TrainHornFog>d__8$$.ctor  @ VA 0xE2C60C (file offset 0xE2860C)
// il2cpp signature: void TrainHint__TrainHornFog_d__8___ctor (TrainHint__TrainHornFog_d__8_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainHint_<TrainHornFog>d__8___ctor
               (TrainHint__TrainHornFog_d__8_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TrainHint$$.ctor  @ VA 0xE2C634 (file offset 0xE28634)
// il2cpp signature: void TrainHint___ctor (TrainHint_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainHint___ctor(TrainHint_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== TrainHint.<TrainHornFog>d__8$$System.IDisposable.Dispose  @ VA 0xE2C63C (file offset 0xE2863C)
// il2cpp signature: void TrainHint__TrainHornFog_d__8__System_IDisposable_Dispose (TrainHint__TrainHornFog_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainHint_<TrainHornFog>d__8__System_IDisposable_Dispose
               (TrainHint__TrainHornFog_d__8_o *__this,MethodInfo *method)

{
  return;
}



// ===== TrainHint.<TrainHornFog>d__8$$MoveNext  @ VA 0xE2C640 (file offset 0xE28640)
// il2cpp signature: bool TrainHint__TrainHornFog_d__8__MoveNext (TrainHint__TrainHornFog_d__8_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TrainHint_<TrainHornFog>d__8__MoveNext
               (TrainHint__TrainHornFog_d__8_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_AudioSource_o *__this_00;
  UnityEngine_ParticleSystem_o *__this_01;
  UnityEngine_WaitForSecondsRealtime_o *__this_02;
  MethodInfo *extraout_x1;
  int32_t iVar2;
  TrainHint_o *pTVar3;
  
  if ((bRam000000000205a11d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a11d = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 - 1U < 2) {
    pTVar3 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if ((pTVar3 != (TrainHint_o *)0x0) &&
       (__this_00 = (pTVar3->fields).horn, __this_00 != (UnityEngine_AudioSource_o *)0x0)) {
      UnityEngine_AudioSource__Play(__this_00,(MethodInfo *)0x0);
      __this_01 = (pTVar3->fields).trainFog;
      if (__this_01 != (UnityEngine_ParticleSystem_o *)0x0) {
        UnityEngine_ParticleSystem__Play(__this_01,(MethodInfo *)0x0);
        __this_02 = (UnityEngine_WaitForSecondsRealtime_o *)
                    il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
        UnityEngine_WaitForSecondsRealtime___ctor(__this_02,15.0,(MethodInfo *)0x0);
        iVar2 = 2;
        goto LAB_00e2c704;
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if (iVar1 != 0) {
    return false;
  }
  (__this->fields).__1__state = -1;
  __this_02 = (UnityEngine_WaitForSecondsRealtime_o *)
              il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo,method);
  UnityEngine_WaitForSecondsRealtime___ctor(__this_02,3.0,(MethodInfo *)0x0);
  iVar2 = 1;
LAB_00e2c704:
  (__this->fields).__2__current = (Il2CppObject *)__this_02;
  (__this->fields).__1__state = iVar2;
  return true;
}



// ===== TrainHint.<TrainHornFog>d__8$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE2C728 (file offset 0xE28728)
// il2cpp signature: Il2CppObject* TrainHint__TrainHornFog_d__8__System_Collections_Generic_IEnumerator_System_Object__get_Current (TrainHint__TrainHornFog_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TrainHint_<TrainHornFog>d__8__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TrainHint__TrainHornFog_d__8_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TrainHint.<TrainHornFog>d__8$$System.Collections.IEnumerator.Reset  @ VA 0xE2C730 (file offset 0xE28730)
// il2cpp signature: void TrainHint__TrainHornFog_d__8__System_Collections_IEnumerator_Reset (TrainHint__TrainHornFog_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TrainHint_<TrainHornFog>d__8__System_Collections_IEnumerator_Reset
               (TrainHint__TrainHornFog_d__8_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_TrainHint_<TrainHornFog>d__8_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TrainHint.<TrainHornFog>d__8$$System.Collections.IEnumerator.get_Current  @ VA 0xE2C768 (file offset 0xE28768)
// il2cpp signature: Il2CppObject* TrainHint__TrainHornFog_d__8__System_Collections_IEnumerator_get_Current (TrainHint__TrainHornFog_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TrainHint_<TrainHornFog>d__8__System_Collections_IEnumerator_get_Current
          (TrainHint__TrainHornFog_d__8_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


