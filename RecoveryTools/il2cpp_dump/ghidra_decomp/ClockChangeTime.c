// Ghidra 11.4.2 decompilation of IL2CPP class ClockChangeTime from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ClockChangeTime$$Start  @ VA 0xE19E18 (file offset 0xE15E18)
// il2cpp signature: void ClockChangeTime__Start (ClockChangeTime_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ClockChangeTime__Start(ClockChangeTime_o *__this,MethodInfo *method)

{
  ClockChangeTime__OnChangeTime(__this,method);
  return;
}



// ===== ClockChangeTime$$OnChangeTime  @ VA 0xE19E1C (file offset 0xE15E1C)
// il2cpp signature: void ClockChangeTime__OnChangeTime (ClockChangeTime_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ClockChangeTime__OnChangeTime(ClockChangeTime_o *__this,MethodInfo *method)

{
  int32_t iVar1;
  int32_t minutes;
  MethodInfo *method_00;
  long lVar2;
  float fVar3;
  System_TimeSpan_o SStack_38;
  System_TimeSpan_Fields SStack_28;
  
  if ((bRam000000000205a01f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&System_TimeSpan_TypeInfo);
    bRam000000000205a01f = 1;
  }
  SStack_28._ticks = 0;
  iVar1 = DifficultySettings__GetPlayerLives((MethodInfo *)0x0);
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538);
  }
  if (cRam000000000205a0ca == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a0ca = '\x01';
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
     (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 != 0)) {
    method_00 = (MethodInfo *)0x0;
    SStack_38.fields._ticks = (System_TimeSpan_Fields)0;
    fVar3 = ((float)(__this->fields)._countHours / (float)iVar1) *
            (float)(iVar1 - *(int *)(lVar2 + 0x10)) * 60.0;
    iVar1 = -0x80000000;
    if (fVar3 != INFINITY) {
      iVar1 = (int)fVar3;
    }
    System_TimeSpan___ctor((System_TimeSpan_o)&SStack_38,0,iVar1,0,(MethodInfo *)0x0);
    if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    SStack_28._ticks =
         (int64_t)System_TimeSpan__Add
                            ((System_TimeSpan_o)&(__this->fields)._startTime,SStack_38,
                             (MethodInfo *)0x0);
    iVar1 = System_TimeSpan__get_Hours((System_TimeSpan_o)&SStack_28,(MethodInfo *)0x0);
    minutes = System_TimeSpan__get_Minutes((System_TimeSpan_o)&SStack_28,(MethodInfo *)0x0);
    ClockChangeTime__SetTime(__this,iVar1,minutes,method_00);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ClockChangeTime$$OnApplicationQuit  @ VA 0xE19F9C (file offset 0xE15F9C)
// il2cpp signature: void ClockChangeTime__OnApplicationQuit (ClockChangeTime_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ClockChangeTime__OnApplicationQuit(ClockChangeTime_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== ClockChangeTime$$OnEnable  @ VA 0xE19FA8 (file offset 0xE15FA8)
// il2cpp signature: void ClockChangeTime__OnEnable (ClockChangeTime_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ClockChangeTime__OnEnable(ClockChangeTime_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a01d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ClockChangeTime_OnChangeTime__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a01d = 1;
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
    eventName = *(System_String_o **)(lVar1 + 0x98);
    listener = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    System_Action___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StartListening(__this_00,eventName,listener,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ClockChangeTime$$OnDisable  @ VA 0xE1A0D4 (file offset 0xE160D4)
// il2cpp signature: void ClockChangeTime__OnDisable (ClockChangeTime_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ClockChangeTime__OnDisable(ClockChangeTime_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a01e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ClockChangeTime_OnChangeTime__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a01e = 1;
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
    eventName = *(System_String_o **)(lVar1 + 0x98);
    listener = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    System_Action___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StopListening(__this_00,eventName,listener,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ClockChangeTime$$SetTime  @ VA 0xE1A218 (file offset 0xE16218)
// il2cpp signature: void ClockChangeTime__SetTime (ClockChangeTime_o* __this, int32_t hours, int32_t minutes, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ClockChangeTime__SetTime
               (ClockChangeTime_o *__this,int32_t hours,int32_t minutes,MethodInfo *method)

{
  UnityEngine_Transform_o *pUVar1;
  int iVar2;
  UnityEngine_Vector3_o value;
  UnityEngine_Vector3_o value_00;
  
  if (minutes == 0) {
    iVar2 = 0;
  }
  else {
    iVar2 = ((__this->fields)._angleHour * minutes) / 0x3c;
  }
  pUVar1 = (__this->fields).hoursArrow;
  if (pUVar1 != (UnityEngine_Transform_o *)0x0) {
    value.fields.x = (float)(iVar2 + (__this->fields)._angleHour * hours);
    value.fields.y = 0.0;
    value.fields.z = 0.0;
    UnityEngine_Transform__set_localEulerAngles(pUVar1,value,(MethodInfo *)0x0);
    pUVar1 = (__this->fields).minutesArrow;
    if (pUVar1 != (UnityEngine_Transform_o *)0x0) {
      value_00.fields.x = (float)((__this->fields)._angleMinute * minutes);
      value_00.fields.y = 0.0;
      value_00.fields.z = 0.0;
      UnityEngine_Transform__set_localEulerAngles(pUVar1,value_00,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ClockChangeTime$$.ctor  @ VA 0xE1A2AC (file offset 0xE162AC)
// il2cpp signature: void ClockChangeTime___ctor (ClockChangeTime_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ClockChangeTime___ctor(ClockChangeTime_o *__this,MethodInfo *method)

{
  int64_t iStack_18;
  
  (__this->fields)._countHours = 5;
  (__this->fields)._angleHour = 0x1e;
  (__this->fields)._angleMinute = 6;
  iStack_18 = 0;
  System_TimeSpan___ctor((System_TimeSpan_o)&iStack_18,0,0,0,(MethodInfo *)0x0);
  (__this->fields)._startTime.fields._ticks = iStack_18;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


