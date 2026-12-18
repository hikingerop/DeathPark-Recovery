// Ghidra 11.4.2 decompilation of IL2CPP class GeneralMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== GeneralMenu$$OnApplicationQuit  @ VA 0xE7C230 (file offset 0xE78230)
// il2cpp signature: void GeneralMenu__OnApplicationQuit (GeneralMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralMenu__OnApplicationQuit(GeneralMenu_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== GeneralMenu$$OnEnable  @ VA 0xE7C23C (file offset 0xE7823C)
// il2cpp signature: void GeneralMenu__OnEnable (GeneralMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralMenu__OnEnable(GeneralMenu_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a473 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GeneralMenu_OnConnectionError__);
    bRam000000000205a473 = 1;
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
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if (lVar1 != 0) {
    eventName = *(System_String_o **)(lVar1 + 0xd0);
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



// ===== GeneralMenu$$OnDisable  @ VA 0xE7C368 (file offset 0xE78368)
// il2cpp signature: void GeneralMenu__OnDisable (GeneralMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralMenu__OnDisable(GeneralMenu_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a474 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GeneralMenu_OnConnectionError__);
    bRam000000000205a474 = 1;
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
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if (lVar1 != 0) {
    eventName = *(System_String_o **)(lVar1 + 0xd0);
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



// ===== GeneralMenu$$OnConnectionError  @ VA 0xE7C4AC (file offset 0xE784AC)
// il2cpp signature: void GeneralMenu__OnConnectionError (GeneralMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralMenu__OnConnectionError(GeneralMenu_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  MethodInfo *in_x2;
  
  routine = GeneralMenu__ShowWindow(__this,(__this->fields).connectionError,in_x2);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== GeneralMenu$$ShowWindow  @ VA 0xE7C4D0 (file offset 0xE784D0)
// il2cpp signature: System_Collections_IEnumerator_o* GeneralMenu__ShowWindow (GeneralMenu_o* __this, UnityEngine_GameObject_o* window, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
GeneralMenu__ShowWindow(GeneralMenu_o *__this,UnityEngine_GameObject_o *window,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a475 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&GeneralMenu_<ShowWindow>d__6_TypeInfo);
    bRam000000000205a475 = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_GeneralMenu_<ShowWindow>d__6_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)window;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== GeneralMenu.<ShowWindow>d__6$$.ctor  @ VA 0xE7C530 (file offset 0xE78530)
// il2cpp signature: void GeneralMenu__ShowWindow_d__6___ctor (GeneralMenu__ShowWindow_d__6_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralMenu_<ShowWindow>d__6___ctor
               (GeneralMenu__ShowWindow_d__6_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== GeneralMenu$$.ctor  @ VA 0xE7C558 (file offset 0xE78558)
// il2cpp signature: void GeneralMenu___ctor (GeneralMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralMenu___ctor(GeneralMenu_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== GeneralMenu.<ShowWindow>d__6$$System.IDisposable.Dispose  @ VA 0xE7C560 (file offset 0xE78560)
// il2cpp signature: void GeneralMenu__ShowWindow_d__6__System_IDisposable_Dispose (GeneralMenu__ShowWindow_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralMenu_<ShowWindow>d__6__System_IDisposable_Dispose
               (GeneralMenu__ShowWindow_d__6_o *__this,MethodInfo *method)

{
  return;
}



// ===== GeneralMenu.<ShowWindow>d__6$$MoveNext  @ VA 0xE7C564 (file offset 0xE78564)
// il2cpp signature: bool GeneralMenu__ShowWindow_d__6__MoveNext (GeneralMenu__ShowWindow_d__6_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GeneralMenu_<ShowWindow>d__6__MoveNext
               (GeneralMenu__ShowWindow_d__6_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *pUVar2;
  UnityEngine_WaitForSecondsRealtime_o *__this_00;
  float time;
  
  if ((bRam000000000205a476 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a476 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 != 0) {
    if (iVar1 == 1) {
      pUVar2 = (__this->fields).window;
      (__this->fields).__1__state = -1;
      if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e7c694;
      UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
    }
LAB_00e7c678:
    return iVar1 == 0;
  }
  pUVar2 = (__this->fields).window;
  (__this->fields).__1__state = -1;
  if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
    if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a0c9 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
      cRam000000000205a0c9 = '\x01';
    }
    if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
      time = *(float *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x20);
      __this_00 = (UnityEngine_WaitForSecondsRealtime_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
      UnityEngine_WaitForSecondsRealtime___ctor(__this_00,time,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_00;
      (__this->fields).__1__state = 1;
      goto LAB_00e7c678;
    }
  }
LAB_00e7c694:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GeneralMenu.<ShowWindow>d__6$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE7C698 (file offset 0xE78698)
// il2cpp signature: Il2CppObject* GeneralMenu__ShowWindow_d__6__System_Collections_Generic_IEnumerator_System_Object__get_Current (GeneralMenu__ShowWindow_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
GeneralMenu_<ShowWindow>d__6__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (GeneralMenu__ShowWindow_d__6_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== GeneralMenu.<ShowWindow>d__6$$System.Collections.IEnumerator.Reset  @ VA 0xE7C6A0 (file offset 0xE786A0)
// il2cpp signature: void GeneralMenu__ShowWindow_d__6__System_Collections_IEnumerator_Reset (GeneralMenu__ShowWindow_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GeneralMenu_<ShowWindow>d__6__System_Collections_IEnumerator_Reset
               (GeneralMenu__ShowWindow_d__6_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_GeneralMenu_<ShowWindow>d__6_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== GeneralMenu.<ShowWindow>d__6$$System.Collections.IEnumerator.get_Current  @ VA 0xE7C6D8 (file offset 0xE786D8)
// il2cpp signature: Il2CppObject* GeneralMenu__ShowWindow_d__6__System_Collections_IEnumerator_get_Current (GeneralMenu__ShowWindow_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
GeneralMenu_<ShowWindow>d__6__System_Collections_IEnumerator_get_Current
          (GeneralMenu__ShowWindow_d__6_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


