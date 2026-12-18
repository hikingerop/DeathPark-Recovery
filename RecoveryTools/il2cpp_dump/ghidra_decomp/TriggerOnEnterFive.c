// Ghidra 11.4.2 decompilation of IL2CPP class TriggerOnEnterFive from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== TriggerOnEnterFive$$OnApplicationQuit  @ VA 0xE401A4 (file offset 0xE3C1A4)
// il2cpp signature: void TriggerOnEnterFive__OnApplicationQuit (TriggerOnEnterFive_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive__OnApplicationQuit(TriggerOnEnterFive_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== TriggerOnEnterFive$$OnEnable  @ VA 0xE401B0 (file offset 0xE3C1B0)
// il2cpp signature: void TriggerOnEnterFive__OnEnable (TriggerOnEnterFive_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive__OnEnable(TriggerOnEnterFive_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a213 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d38);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<InventoryCell>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TriggerOnEnterFive_OnAfterTakeItem__);
    bRam000000000205a213 = 1;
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
    eventName = *(System_String_o **)(lVar1 + 0x48);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d38);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StartListening<__Il2CppFullySharedGenericType>
                (__this_00,eventName,listener,_Method_EventManager_StartListening<InventoryCell>__);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TriggerOnEnterFive$$OnDisable  @ VA 0xE402F0 (file offset 0xE3C2F0)
// il2cpp signature: void TriggerOnEnterFive__OnDisable (TriggerOnEnterFive_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive__OnDisable(TriggerOnEnterFive_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a214 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d38);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TriggerOnEnterFive_OnAfterTakeItem__);
    bRam000000000205a214 = 1;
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
    eventName = *(System_String_o **)(lVar1 + 0x48);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d38);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StopListening<__Il2CppFullySharedGenericType>
                (__this_00,eventName,listener,_Method_EventManager_StopListening<InventoryCell>__);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TriggerOnEnterFive$$OnAfterTakeItem  @ VA 0xE40448 (file offset 0xE3C448)
// il2cpp signature: void TriggerOnEnterFive__OnAfterTakeItem (TriggerOnEnterFive_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive__OnAfterTakeItem
               (TriggerOnEnterFive_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  
  if ((bRam000000000205a215 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b68);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8289);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8088);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4606);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13754);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3170);
    bRam000000000205a215 = 1;
  }
  if (item != (InventoryCell_o *)0x0) {
    bVar2 = System_String__op_Equality((item->fields).name,_StringLiteral_8088,(MethodInfo *)0x0);
    if (((!bVar2) &&
        (bVar2 = System_String__op_Equality
                           ((item->fields).name,_StringLiteral_8289,(MethodInfo *)0x0), !bVar2)) ||
       (iVar1 = (__this->fields)._countItem, (__this->fields)._countItem = iVar1 + 1, iVar1 != 0)) {
      return;
    }
    __this_00 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
                il2cpp_codegen_object_new(_DAT_01ed6b68);
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
              (__this_00,_Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    if (__this_00 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0) {
      key.monitor = _StringLiteral_4606;
      key.klass = _StringLiteral_13754;
      value.monitor = in_x4;
      value.klass = _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                (__this_00,key,value,in_x5);
      UnityEngine_Analytics_Analytics__CustomEvent
                (_StringLiteral_3170,
                 (System_Collections_Generic_IDictionary_string__object__o *)__this_00,
                 (MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TriggerOnEnterFive$$OnTriggerEnter  @ VA 0xE4059C (file offset 0xE3C59C)
// il2cpp signature: void TriggerOnEnterFive__OnTriggerEnter (TriggerOnEnterFive_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive__OnTriggerEnter
               (TriggerOnEnterFive_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  
  if ((bRam000000000205a216 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a216 = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    bVar1 = UnityEngine_Component__CompareTag
                      ((UnityEngine_Component_o *)collider,_StringLiteral_7405,(MethodInfo *)0x0);
    if ((bVar1) && ((__this->fields).roomEnabled != false)) {
      (__this->fields).PlayerInTheRoom = true;
      routine = TriggerOnEnterFive__roomStartWorks(__this,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      return;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TriggerOnEnterFive$$roomStartWorks  @ VA 0xE4062C (file offset 0xE3C62C)
// il2cpp signature: System_Collections_IEnumerator_o* TriggerOnEnterFive__roomStartWorks (TriggerOnEnterFive_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
TriggerOnEnterFive__roomStartWorks(TriggerOnEnterFive_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a218 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TriggerOnEnterFive_<roomStartWorks>d__37_TypeInfo);
    bRam000000000205a218 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_TriggerOnEnterFive_<roomStartWorks>d__37_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TriggerOnEnterFive$$OnTriggerExit  @ VA 0xE4068C (file offset 0xE3C68C)
// il2cpp signature: void TriggerOnEnterFive__OnTriggerExit (TriggerOnEnterFive_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive__OnTriggerExit
               (TriggerOnEnterFive_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a217 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a217 = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    bVar1 = UnityEngine_Component__CompareTag
                      ((UnityEngine_Component_o *)collider,_StringLiteral_7405,(MethodInfo *)0x0);
    if (bVar1) {
      (__this->fields).PlayerInTheRoom = false;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TriggerOnEnterFive.<roomStartWorks>d__37$$.ctor  @ VA 0xE406F0 (file offset 0xE3C6F0)
// il2cpp signature: void TriggerOnEnterFive__roomStartWorks_d__37___ctor (TriggerOnEnterFive__roomStartWorks_d__37_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<roomStartWorks>d__37___ctor
               (TriggerOnEnterFive__roomStartWorks_d__37_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TriggerOnEnterFive$$StartShowCurrentGraffity  @ VA 0xE40718 (file offset 0xE3C718)
// il2cpp signature: System_Collections_IEnumerator_o* TriggerOnEnterFive__StartShowCurrentGraffity (TriggerOnEnterFive_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
TriggerOnEnterFive__StartShowCurrentGraffity(TriggerOnEnterFive_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a219 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&TriggerOnEnterFive_<StartShowCurrentGraffity>d__38_TypeInfo);
    bRam000000000205a219 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new
                        (_TriggerOnEnterFive_<StartShowCurrentGraffity>d__38_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TriggerOnEnterFive.<StartShowCurrentGraffity>d__38$$.ctor  @ VA 0xE40778 (file offset 0xE3C778)
// il2cpp signature: void TriggerOnEnterFive__StartShowCurrentGraffity_d__38___ctor (TriggerOnEnterFive__StartShowCurrentGraffity_d__38_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<StartShowCurrentGraffity>d__38___ctor
               (TriggerOnEnterFive__StartShowCurrentGraffity_d__38_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TriggerOnEnterFive$$CheckGraffityVisible  @ VA 0xE407A0 (file offset 0xE3C7A0)
// il2cpp signature: System_Collections_IEnumerator_o* TriggerOnEnterFive__CheckGraffityVisible (TriggerOnEnterFive_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
TriggerOnEnterFive__CheckGraffityVisible(TriggerOnEnterFive_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a21a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&TriggerOnEnterFive_<CheckGraffityVisible>d__39_TypeInfo);
    bRam000000000205a21a = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new
                        (_TriggerOnEnterFive_<CheckGraffityVisible>d__39_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TriggerOnEnterFive.<CheckGraffityVisible>d__39$$.ctor  @ VA 0xE40800 (file offset 0xE3C800)
// il2cpp signature: void TriggerOnEnterFive__CheckGraffityVisible_d__39___ctor (TriggerOnEnterFive__CheckGraffityVisible_d__39_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<CheckGraffityVisible>d__39___ctor
               (TriggerOnEnterFive__CheckGraffityVisible_d__39_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TriggerOnEnterFive$$ShowGraffityOne  @ VA 0xE40828 (file offset 0xE3C828)
// il2cpp signature: System_Collections_IEnumerator_o* TriggerOnEnterFive__ShowGraffityOne (TriggerOnEnterFive_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
TriggerOnEnterFive__ShowGraffityOne(TriggerOnEnterFive_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a21b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TriggerOnEnterFive_<ShowGraffityOne>d__40_TypeInfo);
    bRam000000000205a21b = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_TriggerOnEnterFive_<ShowGraffityOne>d__40_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TriggerOnEnterFive.<ShowGraffityOne>d__40$$.ctor  @ VA 0xE40888 (file offset 0xE3C888)
// il2cpp signature: void TriggerOnEnterFive__ShowGraffityOne_d__40___ctor (TriggerOnEnterFive__ShowGraffityOne_d__40_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<ShowGraffityOne>d__40___ctor
               (TriggerOnEnterFive__ShowGraffityOne_d__40_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TriggerOnEnterFive$$DisableTriggers  @ VA 0xE408B0 (file offset 0xE3C8B0)
// il2cpp signature: System_Collections_IEnumerator_o* TriggerOnEnterFive__DisableTriggers (TriggerOnEnterFive_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
TriggerOnEnterFive__DisableTriggers(TriggerOnEnterFive_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a21c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TriggerOnEnterFive_<DisableTriggers>d__41_TypeInfo);
    bRam000000000205a21c = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_TriggerOnEnterFive_<DisableTriggers>d__41_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TriggerOnEnterFive.<DisableTriggers>d__41$$.ctor  @ VA 0xE40910 (file offset 0xE3C910)
// il2cpp signature: void TriggerOnEnterFive__DisableTriggers_d__41___ctor (TriggerOnEnterFive__DisableTriggers_d__41_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<DisableTriggers>d__41___ctor
               (TriggerOnEnterFive__DisableTriggers_d__41_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TriggerOnEnterFive$$EnableTriggers  @ VA 0xE40938 (file offset 0xE3C938)
// il2cpp signature: System_Collections_IEnumerator_o* TriggerOnEnterFive__EnableTriggers (TriggerOnEnterFive_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
TriggerOnEnterFive__EnableTriggers(TriggerOnEnterFive_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a21d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TriggerOnEnterFive_<EnableTriggers>d__42_TypeInfo);
    bRam000000000205a21d = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_TriggerOnEnterFive_<EnableTriggers>d__42_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TriggerOnEnterFive.<EnableTriggers>d__42$$.ctor  @ VA 0xE40998 (file offset 0xE3C998)
// il2cpp signature: void TriggerOnEnterFive__EnableTriggers_d__42___ctor (TriggerOnEnterFive__EnableTriggers_d__42_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<EnableTriggers>d__42___ctor
               (TriggerOnEnterFive__EnableTriggers_d__42_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TriggerOnEnterFive$$SnowNextGraffity  @ VA 0xE409C0 (file offset 0xE3C9C0)
// il2cpp signature: System_Collections_IEnumerator_o* TriggerOnEnterFive__SnowNextGraffity (TriggerOnEnterFive_o* __this, UnityEngine_GameObject_o* nextGraffity, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
TriggerOnEnterFive__SnowNextGraffity
          (TriggerOnEnterFive_o *__this,UnityEngine_GameObject_o *nextGraffity,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a21e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TriggerOnEnterFive_<SnowNextGraffity>d__43_TypeInfo)
    ;
    bRam000000000205a21e = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_TriggerOnEnterFive_<SnowNextGraffity>d__43_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  __this_00[2].monitor = nextGraffity;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TriggerOnEnterFive.<SnowNextGraffity>d__43$$.ctor  @ VA 0xE40A2C (file offset 0xE3CA2C)
// il2cpp signature: void TriggerOnEnterFive__SnowNextGraffity_d__43___ctor (TriggerOnEnterFive__SnowNextGraffity_d__43_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<SnowNextGraffity>d__43___ctor
               (TriggerOnEnterFive__SnowNextGraffity_d__43_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TriggerOnEnterFive$$ResetRoomFive  @ VA 0xE40A54 (file offset 0xE3CA54)
// il2cpp signature: System_Collections_IEnumerator_o* TriggerOnEnterFive__ResetRoomFive (TriggerOnEnterFive_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
TriggerOnEnterFive__ResetRoomFive(TriggerOnEnterFive_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a21f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TriggerOnEnterFive_<ResetRoomFive>d__44_TypeInfo);
    bRam000000000205a21f = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_TriggerOnEnterFive_<ResetRoomFive>d__44_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TriggerOnEnterFive.<ResetRoomFive>d__44$$.ctor  @ VA 0xE40AB4 (file offset 0xE3CAB4)
// il2cpp signature: void TriggerOnEnterFive__ResetRoomFive_d__44___ctor (TriggerOnEnterFive__ResetRoomFive_d__44_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<ResetRoomFive>d__44___ctor
               (TriggerOnEnterFive__ResetRoomFive_d__44_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TriggerOnEnterFive$$ResetDoors  @ VA 0xE40ADC (file offset 0xE3CADC)
// il2cpp signature: System_Collections_IEnumerator_o* TriggerOnEnterFive__ResetDoors (TriggerOnEnterFive_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
TriggerOnEnterFive__ResetDoors(TriggerOnEnterFive_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a220 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TriggerOnEnterFive_<ResetDoors>d__45_TypeInfo);
    bRam000000000205a220 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_TriggerOnEnterFive_<ResetDoors>d__45_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TriggerOnEnterFive.<ResetDoors>d__45$$.ctor  @ VA 0xE40B3C (file offset 0xE3CB3C)
// il2cpp signature: void TriggerOnEnterFive__ResetDoors_d__45___ctor (TriggerOnEnterFive__ResetDoors_d__45_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<ResetDoors>d__45___ctor
               (TriggerOnEnterFive__ResetDoors_d__45_o *__this,int32_t __1__state,MethodInfo *method
               )

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TriggerOnEnterFive$$СheckVisible  @ VA 0xE40B64 (file offset 0xE3CB64)
// il2cpp signature: bool TriggerOnEnterFive___heckVisible (TriggerOnEnterFive_o* __this, UnityEngine_GameObject_o* target, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TriggerOnEnterFive__СheckVisible
               (TriggerOnEnterFive_o *__this,UnityEngine_GameObject_o *target,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  
  if ((bRam000000000205a221 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a221 = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) &&
     ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
    bVar1 = PlayerManager__СheckVisible
                      ((PlayerManager_o *)pIVar2[3].monitor,target,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TriggerOnEnterFive$$.ctor  @ VA 0xE40BC4 (file offset 0xE3CBC4)
// il2cpp signature: void TriggerOnEnterFive___ctor (TriggerOnEnterFive_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive___ctor(TriggerOnEnterFive_o *__this,MethodInfo *method)

{
  System_String_o *pSVar1;
  
  if ((bRam000000000205a222 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3796);
    bRam000000000205a222 = 1;
  }
  pSVar1 = _StringLiteral_3796;
  (__this->fields).roomEnabled = true;
  (__this->fields).currentCoridor = pSVar1;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== TriggerOnEnterFive.<CheckGraffityVisible>d__39$$System.IDisposable.Dispose  @ VA 0xE40C1C (file offset 0xE3CC1C)
// il2cpp signature: void TriggerOnEnterFive__CheckGraffityVisible_d__39__System_IDisposable_Dispose (TriggerOnEnterFive__CheckGraffityVisible_d__39_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<CheckGraffityVisible>d__39__System_IDisposable_Dispose
               (TriggerOnEnterFive__CheckGraffityVisible_d__39_o *__this,MethodInfo *method)

{
  return;
}



// ===== TriggerOnEnterFive.<CheckGraffityVisible>d__39$$MoveNext  @ VA 0xE40C20 (file offset 0xE3CC20)
// il2cpp signature: bool TriggerOnEnterFive__CheckGraffityVisible_d__39__MoveNext (TriggerOnEnterFive__CheckGraffityVisible_d__39_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TriggerOnEnterFive_<CheckGraffityVisible>d__39__MoveNext
               (TriggerOnEnterFive__CheckGraffityVisible_d__39_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *__this_00;
  Door_o *pDVar2;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  MethodInfo *in_x2;
  TriggerOnEnterFive_o *__this_01;
  
  if (1 < (uint)(__this->fields).__1__state) {
    return false;
  }
  __this_01 = (__this->fields).__4__this;
  (__this->fields).__1__state = -1;
  if ((__this_01 != (TriggerOnEnterFive_o *)0x0) &&
     (__this_00 = (__this_01->fields).currentGraffity, __this_00 != (UnityEngine_GameObject_o *)0x0)
     ) {
    bVar1 = UnityEngine_GameObject__get_activeSelf(__this_00,(MethodInfo *)0x0);
    if (!bVar1) {
      return false;
    }
    bVar1 = TriggerOnEnterFive__СheckVisible
                      ((TriggerOnEnterFive_o *)(ulong)bVar1,(__this_01->fields).currentGraffity,
                       in_x2);
    if ((!bVar1) || ((__this_01->fields).PlayerInTheRoom == false)) {
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 1;
      return true;
    }
    pDVar2 = (__this_01->fields).coridorDoor1;
    if (pDVar2 != (Door_o *)0x0) {
      Door__Unlock(pDVar2,(MethodInfo *)0x0);
      pDVar2 = (__this_01->fields).coridorDoor2;
      if (pDVar2 != (Door_o *)0x0) {
        Door__Unlock(pDVar2,(MethodInfo *)0x0);
        pDVar2 = (__this_01->fields).coridorDoor3;
        if (pDVar2 != (Door_o *)0x0) {
          Door__Unlock(pDVar2,(MethodInfo *)0x0);
          pDVar2 = (__this_01->fields).coridorDoor4;
          if (pDVar2 != (Door_o *)0x0) {
            Door__Unlock(pDVar2,(MethodInfo *)0x0);
            pDVar2 = (__this_01->fields).coridorDoor5;
            if (pDVar2 != (Door_o *)0x0) {
              Door__Unlock(pDVar2,(MethodInfo *)0x0);
              pDVar2 = (__this_01->fields).coridorDoor6;
              if (pDVar2 != (Door_o *)0x0) {
                Door__Unlock(pDVar2,(MethodInfo *)0x0);
                routine = TriggerOnEnterFive__EnableTriggers(__this_01,method_00);
                UnityEngine_MonoBehaviour__StartCoroutine
                          ((UnityEngine_MonoBehaviour_o *)__this_01,routine,(MethodInfo *)0x0);
                return false;
              }
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TriggerOnEnterFive.<CheckGraffityVisible>d__39$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE40D0C (file offset 0xE3CD0C)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__CheckGraffityVisible_d__39__System_Collections_Generic_IEnumerator_System_Object__get_Current (TriggerOnEnterFive__CheckGraffityVisible_d__39_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<CheckGraffityVisible>d__39__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TriggerOnEnterFive__CheckGraffityVisible_d__39_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<CheckGraffityVisible>d__39$$System.Collections.IEnumerator.Reset  @ VA 0xE40D14 (file offset 0xE3CD14)
// il2cpp signature: void TriggerOnEnterFive__CheckGraffityVisible_d__39__System_Collections_IEnumerator_Reset (TriggerOnEnterFive__CheckGraffityVisible_d__39_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<CheckGraffityVisible>d__39__System_Collections_IEnumerator_Reset
               (TriggerOnEnterFive__CheckGraffityVisible_d__39_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_TriggerOnEnterFive_<CheckGraffityVisible>d__39_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TriggerOnEnterFive.<CheckGraffityVisible>d__39$$System.Collections.IEnumerator.get_Current  @ VA 0xE40D4C (file offset 0xE3CD4C)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__CheckGraffityVisible_d__39__System_Collections_IEnumerator_get_Current (TriggerOnEnterFive__CheckGraffityVisible_d__39_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<CheckGraffityVisible>d__39__System_Collections_IEnumerator_get_Current
          (TriggerOnEnterFive__CheckGraffityVisible_d__39_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<DisableTriggers>d__41$$System.IDisposable.Dispose  @ VA 0xE40D54 (file offset 0xE3CD54)
// il2cpp signature: void TriggerOnEnterFive__DisableTriggers_d__41__System_IDisposable_Dispose (TriggerOnEnterFive__DisableTriggers_d__41_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<DisableTriggers>d__41__System_IDisposable_Dispose
               (TriggerOnEnterFive__DisableTriggers_d__41_o *__this,MethodInfo *method)

{
  return;
}



// ===== TriggerOnEnterFive.<DisableTriggers>d__41$$MoveNext  @ VA 0xE40D58 (file offset 0xE3CD58)
// il2cpp signature: bool TriggerOnEnterFive__DisableTriggers_d__41__MoveNext (TriggerOnEnterFive__DisableTriggers_d__41_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TriggerOnEnterFive_<DisableTriggers>d__41__MoveNext
               (TriggerOnEnterFive__DisableTriggers_d__41_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *pUVar2;
  int32_t iVar3;
  TriggerOnEnterFive_o *pTVar4;
  
  if ((bRam000000000205a223 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15757);
    bRam000000000205a223 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    pTVar4 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if ((pTVar4 == (TriggerOnEnterFive_o *)0x0) ||
       (pUVar2 = (pTVar4->fields).DeathCoridorTrigger, pUVar2 == (UnityEngine_GameObject_o *)0x0)) {
LAB_00e40e7c:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
    pUVar2 = (pTVar4->fields).DefeatCoridorTrigger;
    if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e40e7c;
    UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
    pUVar2 = (pTVar4->fields).RebirthCoridorTrigger;
    if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e40e7c;
    UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
    pUVar2 = (pTVar4->fields).MurderCoridorTrigger;
    if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e40e7c;
    UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
    pUVar2 = (pTVar4->fields).AttemptCoridorTrigger;
    if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e40e7c;
    UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
    pUVar2 = (pTVar4->fields).SalvationCoridorTrigger;
    if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e40e7c;
    UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log(_StringLiteral_15757,(MethodInfo *)0x0);
    iVar3 = 1;
    (__this->fields).__2__current = (Il2CppObject *)0x0;
  }
  else {
    if (iVar1 != 1) goto LAB_00e40e68;
    iVar3 = -1;
  }
  (__this->fields).__1__state = iVar3;
LAB_00e40e68:
  return iVar1 == 0;
}



// ===== TriggerOnEnterFive.<DisableTriggers>d__41$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE40E80 (file offset 0xE3CE80)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__DisableTriggers_d__41__System_Collections_Generic_IEnumerator_System_Object__get_Current (TriggerOnEnterFive__DisableTriggers_d__41_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<DisableTriggers>d__41__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TriggerOnEnterFive__DisableTriggers_d__41_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<DisableTriggers>d__41$$System.Collections.IEnumerator.Reset  @ VA 0xE40E88 (file offset 0xE3CE88)
// il2cpp signature: void TriggerOnEnterFive__DisableTriggers_d__41__System_Collections_IEnumerator_Reset (TriggerOnEnterFive__DisableTriggers_d__41_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<DisableTriggers>d__41__System_Collections_IEnumerator_Reset
               (TriggerOnEnterFive__DisableTriggers_d__41_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_TriggerOnEnterFive_<DisableTriggers>d__41_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TriggerOnEnterFive.<DisableTriggers>d__41$$System.Collections.IEnumerator.get_Current  @ VA 0xE40EC0 (file offset 0xE3CEC0)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__DisableTriggers_d__41__System_Collections_IEnumerator_get_Current (TriggerOnEnterFive__DisableTriggers_d__41_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<DisableTriggers>d__41__System_Collections_IEnumerator_get_Current
          (TriggerOnEnterFive__DisableTriggers_d__41_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<EnableTriggers>d__42$$System.IDisposable.Dispose  @ VA 0xE40EC8 (file offset 0xE3CEC8)
// il2cpp signature: void TriggerOnEnterFive__EnableTriggers_d__42__System_IDisposable_Dispose (TriggerOnEnterFive__EnableTriggers_d__42_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<EnableTriggers>d__42__System_IDisposable_Dispose
               (TriggerOnEnterFive__EnableTriggers_d__42_o *__this,MethodInfo *method)

{
  return;
}



// ===== TriggerOnEnterFive.<EnableTriggers>d__42$$MoveNext  @ VA 0xE40ECC (file offset 0xE3CECC)
// il2cpp signature: bool TriggerOnEnterFive__EnableTriggers_d__42__MoveNext (TriggerOnEnterFive__EnableTriggers_d__42_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TriggerOnEnterFive_<EnableTriggers>d__42__MoveNext
               (TriggerOnEnterFive__EnableTriggers_d__42_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *pUVar2;
  int32_t iVar3;
  TriggerOnEnterFive_o *pTVar4;
  
  if ((bRam000000000205a224 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15731);
    bRam000000000205a224 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    pTVar4 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if ((pTVar4 == (TriggerOnEnterFive_o *)0x0) ||
       (pUVar2 = (pTVar4->fields).DeathCoridorTrigger, pUVar2 == (UnityEngine_GameObject_o *)0x0)) {
LAB_00e40ff0:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
    pUVar2 = (pTVar4->fields).DefeatCoridorTrigger;
    if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e40ff0;
    UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
    pUVar2 = (pTVar4->fields).RebirthCoridorTrigger;
    if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e40ff0;
    UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
    pUVar2 = (pTVar4->fields).MurderCoridorTrigger;
    if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e40ff0;
    UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
    pUVar2 = (pTVar4->fields).AttemptCoridorTrigger;
    if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e40ff0;
    UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
    pUVar2 = (pTVar4->fields).SalvationCoridorTrigger;
    if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e40ff0;
    UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log(_StringLiteral_15731,(MethodInfo *)0x0);
    iVar3 = 1;
    (__this->fields).__2__current = (Il2CppObject *)0x0;
  }
  else {
    if (iVar1 != 1) goto LAB_00e40fdc;
    iVar3 = -1;
  }
  (__this->fields).__1__state = iVar3;
LAB_00e40fdc:
  return iVar1 == 0;
}



// ===== TriggerOnEnterFive.<EnableTriggers>d__42$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE40FF4 (file offset 0xE3CFF4)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__EnableTriggers_d__42__System_Collections_Generic_IEnumerator_System_Object__get_Current (TriggerOnEnterFive__EnableTriggers_d__42_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<EnableTriggers>d__42__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TriggerOnEnterFive__EnableTriggers_d__42_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<EnableTriggers>d__42$$System.Collections.IEnumerator.Reset  @ VA 0xE40FFC (file offset 0xE3CFFC)
// il2cpp signature: void TriggerOnEnterFive__EnableTriggers_d__42__System_Collections_IEnumerator_Reset (TriggerOnEnterFive__EnableTriggers_d__42_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<EnableTriggers>d__42__System_Collections_IEnumerator_Reset
               (TriggerOnEnterFive__EnableTriggers_d__42_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_TriggerOnEnterFive_<EnableTriggers>d__42_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TriggerOnEnterFive.<EnableTriggers>d__42$$System.Collections.IEnumerator.get_Current  @ VA 0xE41034 (file offset 0xE3D034)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__EnableTriggers_d__42__System_Collections_IEnumerator_get_Current (TriggerOnEnterFive__EnableTriggers_d__42_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<EnableTriggers>d__42__System_Collections_IEnumerator_get_Current
          (TriggerOnEnterFive__EnableTriggers_d__42_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<ResetDoors>d__45$$System.IDisposable.Dispose  @ VA 0xE4103C (file offset 0xE3D03C)
// il2cpp signature: void TriggerOnEnterFive__ResetDoors_d__45__System_IDisposable_Dispose (TriggerOnEnterFive__ResetDoors_d__45_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<ResetDoors>d__45__System_IDisposable_Dispose
               (TriggerOnEnterFive__ResetDoors_d__45_o *__this,MethodInfo *method)

{
  return;
}



// ===== TriggerOnEnterFive.<ResetDoors>d__45$$MoveNext  @ VA 0xE41040 (file offset 0xE3D040)
// il2cpp signature: bool TriggerOnEnterFive__ResetDoors_d__45__MoveNext (TriggerOnEnterFive__ResetDoors_d__45_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TriggerOnEnterFive_<ResetDoors>d__45__MoveNext
               (TriggerOnEnterFive__ResetDoors_d__45_o *__this,MethodInfo *method)

{
  int iVar1;
  Door_o *pDVar2;
  int32_t iVar3;
  TriggerOnEnterFive_o *pTVar4;
  
  if ((bRam000000000205a225 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15808);
    bRam000000000205a225 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    pTVar4 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if ((pTVar4 == (TriggerOnEnterFive_o *)0x0) ||
       (pDVar2 = (pTVar4->fields).coridorDoor1, pDVar2 == (Door_o *)0x0)) {
LAB_00e4114c:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    Door__ResetState(pDVar2,(MethodInfo *)0x0);
    pDVar2 = (pTVar4->fields).coridorDoor2;
    if (pDVar2 == (Door_o *)0x0) goto LAB_00e4114c;
    Door__ResetState(pDVar2,(MethodInfo *)0x0);
    pDVar2 = (pTVar4->fields).coridorDoor3;
    if (pDVar2 == (Door_o *)0x0) goto LAB_00e4114c;
    Door__ResetState(pDVar2,(MethodInfo *)0x0);
    pDVar2 = (pTVar4->fields).coridorDoor4;
    if (pDVar2 == (Door_o *)0x0) goto LAB_00e4114c;
    Door__ResetState(pDVar2,(MethodInfo *)0x0);
    pDVar2 = (pTVar4->fields).coridorDoor5;
    if (pDVar2 == (Door_o *)0x0) goto LAB_00e4114c;
    Door__ResetState(pDVar2,(MethodInfo *)0x0);
    pDVar2 = (pTVar4->fields).coridorDoor6;
    if (pDVar2 == (Door_o *)0x0) goto LAB_00e4114c;
    Door__ResetState(pDVar2,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log(_StringLiteral_15808,(MethodInfo *)0x0);
    iVar3 = 1;
    (__this->fields).__2__current = (Il2CppObject *)0x0;
  }
  else {
    if (iVar1 != 1) goto LAB_00e41138;
    iVar3 = -1;
  }
  (__this->fields).__1__state = iVar3;
LAB_00e41138:
  return iVar1 == 0;
}



// ===== TriggerOnEnterFive.<ResetDoors>d__45$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE41150 (file offset 0xE3D150)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__ResetDoors_d__45__System_Collections_Generic_IEnumerator_System_Object__get_Current (TriggerOnEnterFive__ResetDoors_d__45_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<ResetDoors>d__45__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TriggerOnEnterFive__ResetDoors_d__45_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<ResetDoors>d__45$$System.Collections.IEnumerator.Reset  @ VA 0xE41158 (file offset 0xE3D158)
// il2cpp signature: void TriggerOnEnterFive__ResetDoors_d__45__System_Collections_IEnumerator_Reset (TriggerOnEnterFive__ResetDoors_d__45_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<ResetDoors>d__45__System_Collections_IEnumerator_Reset
               (TriggerOnEnterFive__ResetDoors_d__45_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_TriggerOnEnterFive_<ResetDoors>d__45_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TriggerOnEnterFive.<ResetDoors>d__45$$System.Collections.IEnumerator.get_Current  @ VA 0xE41190 (file offset 0xE3D190)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__ResetDoors_d__45__System_Collections_IEnumerator_get_Current (TriggerOnEnterFive__ResetDoors_d__45_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<ResetDoors>d__45__System_Collections_IEnumerator_get_Current
          (TriggerOnEnterFive__ResetDoors_d__45_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<ResetRoomFive>d__44$$System.IDisposable.Dispose  @ VA 0xE41198 (file offset 0xE3D198)
// il2cpp signature: void TriggerOnEnterFive__ResetRoomFive_d__44__System_IDisposable_Dispose (TriggerOnEnterFive__ResetRoomFive_d__44_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<ResetRoomFive>d__44__System_IDisposable_Dispose
               (TriggerOnEnterFive__ResetRoomFive_d__44_o *__this,MethodInfo *method)

{
  return;
}



// ===== TriggerOnEnterFive.<ResetRoomFive>d__44$$MoveNext  @ VA 0xE4119C (file offset 0xE3D19C)
// il2cpp signature: bool TriggerOnEnterFive__ResetRoomFive_d__44__MoveNext (TriggerOnEnterFive__ResetRoomFive_d__44_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TriggerOnEnterFive_<ResetRoomFive>d__44__MoveNext
               (TriggerOnEnterFive__ResetRoomFive_d__44_o *__this,MethodInfo *method)

{
  int iVar1;
  System_String_o *pSVar2;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  System_Collections_IEnumerator_o *routine;
  int32_t iVar3;
  UnityEngine_GameObject_o *__this_01;
  TriggerOnEnterFive_o *__this_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_28;
  
  __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)__this;
  if ((bRam000000000205a226 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Coridor>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Door>__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3796);
    __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15806);
    bRam000000000205a226 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    __this_02 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if (((__this_02 == (TriggerOnEnterFive_o *)0x0) ||
        (__this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                     (__this_02->fields).currentGraffity,
        __this_00 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)) ||
       (__this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                    UnityEngine_GameObject__get_gameObject
                              ((UnityEngine_GameObject_o *)__this_00,(MethodInfo *)0x0),
       __this_00 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)) {
LAB_00e41360:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(__this_00);
    }
    UnityEngine_GameObject__SetActive((UnityEngine_GameObject_o *)__this_00,false,(MethodInfo *)0x0)
    ;
    __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                (__this_02->fields).doorOnEnter;
    (__this_02->fields).currentGraffity = (__this_02->fields).graffity1;
    if (__this_00 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)
    goto LAB_00e41360;
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              ((UnityEngine_GameObject_o *)__this_00,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
    __this_00 = pUStack_28;
    if (pUStack_28 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)
    goto LAB_00e41360;
    Door__ResetState((Door_o *)pUStack_28,(MethodInfo *)0x0);
    __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                (__this_02->fields).doorOnEnter;
    if (__this_00 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)
    goto LAB_00e41360;
    UnityEngine_GameObject__SetActive((UnityEngine_GameObject_o *)__this_00,true,(MethodInfo *)0x0);
    __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                (__this_02->fields).wallOnEnter;
    if (__this_00 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)
    goto LAB_00e41360;
    UnityEngine_GameObject__SetActive((UnityEngine_GameObject_o *)__this_00,false,(MethodInfo *)0x0)
    ;
    __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                (__this_02->fields).coridorDoor3;
    (__this_02->fields).roomIsActive = false;
    if (__this_00 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)
    goto LAB_00e41360;
    __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    __this_01 = (__this_02->fields).RebirthCoridorTrigger;
    (__this_02->fields).doorOnRightExit = (UnityEngine_GameObject_o *)__this_00;
    if (__this_01 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e41360;
    UVar4 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                      (__this_01,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
    pSVar2 = _StringLiteral_3796;
    __this_00 = UVar4.klass;
    if (pUStack_28 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)
    goto LAB_00e41360;
    (__this_02->fields).doorHoleOnRightExit =
         *(UnityEngine_GameObject_o **)&(pUStack_28->_1).byval_arg.bits;
    (__this_02->fields).currentCoridor = pSVar2;
    routine = TriggerOnEnterFive__ResetDoors(__this_02,(MethodInfo *)UVar4.monitor);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this_02,routine,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log(_StringLiteral_15806,(MethodInfo *)0x0);
    iVar3 = 1;
    (__this->fields).__2__current = (Il2CppObject *)0x0;
  }
  else {
    if (iVar1 != 1) goto LAB_00e41348;
    iVar3 = -1;
  }
  (__this->fields).__1__state = iVar3;
LAB_00e41348:
  return iVar1 == 0;
}



// ===== TriggerOnEnterFive.<ResetRoomFive>d__44$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE41364 (file offset 0xE3D364)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__ResetRoomFive_d__44__System_Collections_Generic_IEnumerator_System_Object__get_Current (TriggerOnEnterFive__ResetRoomFive_d__44_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<ResetRoomFive>d__44__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TriggerOnEnterFive__ResetRoomFive_d__44_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<ResetRoomFive>d__44$$System.Collections.IEnumerator.Reset  @ VA 0xE4136C (file offset 0xE3D36C)
// il2cpp signature: void TriggerOnEnterFive__ResetRoomFive_d__44__System_Collections_IEnumerator_Reset (TriggerOnEnterFive__ResetRoomFive_d__44_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<ResetRoomFive>d__44__System_Collections_IEnumerator_Reset
               (TriggerOnEnterFive__ResetRoomFive_d__44_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_TriggerOnEnterFive_<ResetRoomFive>d__44_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TriggerOnEnterFive.<ResetRoomFive>d__44$$System.Collections.IEnumerator.get_Current  @ VA 0xE413A4 (file offset 0xE3D3A4)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__ResetRoomFive_d__44__System_Collections_IEnumerator_get_Current (TriggerOnEnterFive__ResetRoomFive_d__44_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<ResetRoomFive>d__44__System_Collections_IEnumerator_get_Current
          (TriggerOnEnterFive__ResetRoomFive_d__44_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<ShowGraffityOne>d__40$$System.IDisposable.Dispose  @ VA 0xE413AC (file offset 0xE3D3AC)
// il2cpp signature: void TriggerOnEnterFive__ShowGraffityOne_d__40__System_IDisposable_Dispose (TriggerOnEnterFive__ShowGraffityOne_d__40_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<ShowGraffityOne>d__40__System_IDisposable_Dispose
               (TriggerOnEnterFive__ShowGraffityOne_d__40_o *__this,MethodInfo *method)

{
  return;
}



// ===== TriggerOnEnterFive.<ShowGraffityOne>d__40$$MoveNext  @ VA 0xE413B0 (file offset 0xE3D3B0)
// il2cpp signature: bool TriggerOnEnterFive__ShowGraffityOne_d__40__MoveNext (TriggerOnEnterFive__ShowGraffityOne_d__40_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TriggerOnEnterFive_<ShowGraffityOne>d__40__MoveNext
               (TriggerOnEnterFive__ShowGraffityOne_d__40_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  TriggerOnEnterFive_o *__this_00;
  
  if ((uint)(__this->fields).__1__state < 2) {
    __this_00 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if (__this_00 == (TriggerOnEnterFive_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if ((__this_00->fields)._countItem < 2) {
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 1;
      return true;
    }
    (__this_00->fields).currentGraffity = (__this_00->fields).graffity1;
    routine = TriggerOnEnterFive__StartShowCurrentGraffity(__this_00,method);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this_00,routine,(MethodInfo *)0x0);
  }
  return false;
}



// ===== TriggerOnEnterFive.<ShowGraffityOne>d__40$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE41420 (file offset 0xE3D420)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__ShowGraffityOne_d__40__System_Collections_Generic_IEnumerator_System_Object__get_Current (TriggerOnEnterFive__ShowGraffityOne_d__40_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<ShowGraffityOne>d__40__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TriggerOnEnterFive__ShowGraffityOne_d__40_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<ShowGraffityOne>d__40$$System.Collections.IEnumerator.Reset  @ VA 0xE41428 (file offset 0xE3D428)
// il2cpp signature: void TriggerOnEnterFive__ShowGraffityOne_d__40__System_Collections_IEnumerator_Reset (TriggerOnEnterFive__ShowGraffityOne_d__40_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<ShowGraffityOne>d__40__System_Collections_IEnumerator_Reset
               (TriggerOnEnterFive__ShowGraffityOne_d__40_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_TriggerOnEnterFive_<ShowGraffityOne>d__40_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TriggerOnEnterFive.<ShowGraffityOne>d__40$$System.Collections.IEnumerator.get_Current  @ VA 0xE41460 (file offset 0xE3D460)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__ShowGraffityOne_d__40__System_Collections_IEnumerator_get_Current (TriggerOnEnterFive__ShowGraffityOne_d__40_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<ShowGraffityOne>d__40__System_Collections_IEnumerator_get_Current
          (TriggerOnEnterFive__ShowGraffityOne_d__40_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<SnowNextGraffity>d__43$$System.IDisposable.Dispose  @ VA 0xE41468 (file offset 0xE3D468)
// il2cpp signature: void TriggerOnEnterFive__SnowNextGraffity_d__43__System_IDisposable_Dispose (TriggerOnEnterFive__SnowNextGraffity_d__43_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<SnowNextGraffity>d__43__System_IDisposable_Dispose
               (TriggerOnEnterFive__SnowNextGraffity_d__43_o *__this,MethodInfo *method)

{
  return;
}



// ===== TriggerOnEnterFive.<SnowNextGraffity>d__43$$MoveNext  @ VA 0xE4146C (file offset 0xE3D46C)
// il2cpp signature: bool TriggerOnEnterFive__SnowNextGraffity_d__43__MoveNext (TriggerOnEnterFive__SnowNextGraffity_d__43_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TriggerOnEnterFive_<SnowNextGraffity>d__43__MoveNext
               (TriggerOnEnterFive__SnowNextGraffity_d__43_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  UnityEngine_GameObject_o *pUVar3;
  TriggerOnEnterFive_o *extraout_x0;
  TriggerOnEnterFive_o *__this_00;
  System_Collections_IEnumerator_o *pSVar4;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *in_x2;
  TriggerOnEnterFive_o *__this_01;
  undefined1 auVar5 [16];
  
  auVar5._8_8_ = method;
  auVar5._0_8_ = __this;
  if ((bRam000000000205a227 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15772);
    auVar5 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15770);
    bRam000000000205a227 = 1;
  }
  __this_00 = auVar5._0_8_;
  iVar1 = (__this->fields).__1__state;
  __this_01 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if (__this_01 == (TriggerOnEnterFive_o *)0x0) goto LAB_00e415d0;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edce48,auVar5._8_8_);
    }
    UnityEngine_Debug__Log(_StringLiteral_15770,(MethodInfo *)0x0);
    if (((__this_01 == (TriggerOnEnterFive_o *)0x0) ||
        (pUVar3 = (__this_01->fields).currentGraffity, pUVar3 == (UnityEngine_GameObject_o *)0x0))
       || (pUVar3 = UnityEngine_GameObject__get_gameObject(pUVar3,(MethodInfo *)0x0),
          pUVar3 == (UnityEngine_GameObject_o *)0x0)) {
LAB_00e415d0:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    in_x2 = (MethodInfo *)0x0;
    UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
    __this_00 = extraout_x0;
  }
  bVar2 = TriggerOnEnterFive__СheckVisible(__this_00,(__this_01->fields).doorOnRightExit,in_x2);
  if (((!bVar2) &&
      (bVar2 = TriggerOnEnterFive__СheckVisible
                         ((TriggerOnEnterFive_o *)(ulong)bVar2,
                          (__this_01->fields).doorHoleOnRightExit,in_x2), !bVar2)) &&
     ((__this_01->fields).PlayerInTheRoom != false)) {
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log(_StringLiteral_15772,(MethodInfo *)0x0);
    (__this_01->fields).currentGraffity = (__this->fields).nextGraffity;
    pSVar4 = TriggerOnEnterFive__ResetDoors(__this_01,method_00);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this_01,pSVar4,(MethodInfo *)0x0);
    pSVar4 = TriggerOnEnterFive__StartShowCurrentGraffity(__this_01,method_01);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this_01,pSVar4,(MethodInfo *)0x0);
    return false;
  }
  (__this->fields).__2__current = (Il2CppObject *)0x0;
  (__this->fields).__1__state = 1;
  return true;
}



// ===== TriggerOnEnterFive.<SnowNextGraffity>d__43$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE415D4 (file offset 0xE3D5D4)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__SnowNextGraffity_d__43__System_Collections_Generic_IEnumerator_System_Object__get_Current (TriggerOnEnterFive__SnowNextGraffity_d__43_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<SnowNextGraffity>d__43__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TriggerOnEnterFive__SnowNextGraffity_d__43_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<SnowNextGraffity>d__43$$System.Collections.IEnumerator.Reset  @ VA 0xE415DC (file offset 0xE3D5DC)
// il2cpp signature: void TriggerOnEnterFive__SnowNextGraffity_d__43__System_Collections_IEnumerator_Reset (TriggerOnEnterFive__SnowNextGraffity_d__43_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<SnowNextGraffity>d__43__System_Collections_IEnumerator_Reset
               (TriggerOnEnterFive__SnowNextGraffity_d__43_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_TriggerOnEnterFive_<SnowNextGraffity>d__43_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TriggerOnEnterFive.<SnowNextGraffity>d__43$$System.Collections.IEnumerator.get_Current  @ VA 0xE41614 (file offset 0xE3D614)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__SnowNextGraffity_d__43__System_Collections_IEnumerator_get_Current (TriggerOnEnterFive__SnowNextGraffity_d__43_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<SnowNextGraffity>d__43__System_Collections_IEnumerator_get_Current
          (TriggerOnEnterFive__SnowNextGraffity_d__43_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<StartShowCurrentGraffity>d__38$$System.IDisposable.Dispose  @ VA 0xE4161C (file offset 0xE3D61C)
// il2cpp signature: void TriggerOnEnterFive__StartShowCurrentGraffity_d__38__System_IDisposable_Dispose (TriggerOnEnterFive__StartShowCurrentGraffity_d__38_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<StartShowCurrentGraffity>d__38__System_IDisposable_Dispose
               (TriggerOnEnterFive__StartShowCurrentGraffity_d__38_o *__this,MethodInfo *method)

{
  return;
}



// ===== TriggerOnEnterFive.<StartShowCurrentGraffity>d__38$$MoveNext  @ VA 0xE41620 (file offset 0xE3D620)
// il2cpp signature: bool TriggerOnEnterFive__StartShowCurrentGraffity_d__38__MoveNext (TriggerOnEnterFive__StartShowCurrentGraffity_d__38_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TriggerOnEnterFive_<StartShowCurrentGraffity>d__38__MoveNext
               (TriggerOnEnterFive__StartShowCurrentGraffity_d__38_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  UnityEngine_GameObject_o *pUVar3;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  MethodInfo *in_x2;
  TriggerOnEnterFive_o *__this_00;
  
  if ((bRam000000000205a228 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15785);
    bRam000000000205a228 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_00 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
    }
    UnityEngine_Debug__Log(_StringLiteral_15785,(MethodInfo *)0x0);
  }
  if ((__this_00 != (TriggerOnEnterFive_o *)0x0) &&
     (pUVar3 = (__this_00->fields).currentGraffity, pUVar3 != (UnityEngine_GameObject_o *)0x0)) {
    bVar2 = UnityEngine_GameObject__get_activeSelf(pUVar3,(MethodInfo *)0x0);
    if (!bVar2) {
      bVar2 = TriggerOnEnterFive__СheckVisible
                        ((TriggerOnEnterFive_o *)(ulong)bVar2,(__this_00->fields).graffityPlace,
                         in_x2);
      if (bVar2) {
        (__this->fields).__2__current = (Il2CppObject *)0x0;
        (__this->fields).__1__state = 1;
        return true;
      }
      pUVar3 = (__this_00->fields).currentGraffity;
      if ((pUVar3 == (UnityEngine_GameObject_o *)0x0) ||
         (pUVar3 = UnityEngine_GameObject__get_gameObject(pUVar3,(MethodInfo *)0x0),
         pUVar3 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e41728;
      UnityEngine_GameObject__SetActive(pUVar3,true,(MethodInfo *)0x0);
      routine = TriggerOnEnterFive__CheckGraffityVisible(__this_00,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this_00,routine,(MethodInfo *)0x0);
    }
    return false;
  }
LAB_00e41728:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TriggerOnEnterFive.<StartShowCurrentGraffity>d__38$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE4172C (file offset 0xE3D72C)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__StartShowCurrentGraffity_d__38__System_Collections_Generic_IEnumerator_System_Object__get_Current (TriggerOnEnterFive__StartShowCurrentGraffity_d__38_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<StartShowCurrentGraffity>d__38__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TriggerOnEnterFive__StartShowCurrentGraffity_d__38_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<StartShowCurrentGraffity>d__38$$System.Collections.IEnumerator.Reset  @ VA 0xE41734 (file offset 0xE3D734)
// il2cpp signature: void TriggerOnEnterFive__StartShowCurrentGraffity_d__38__System_Collections_IEnumerator_Reset (TriggerOnEnterFive__StartShowCurrentGraffity_d__38_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<StartShowCurrentGraffity>d__38__System_Collections_IEnumerator_Reset
               (TriggerOnEnterFive__StartShowCurrentGraffity_d__38_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_TriggerOnEnterFive_<StartShowCurrentGraffity>d__38_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TriggerOnEnterFive.<StartShowCurrentGraffity>d__38$$System.Collections.IEnumerator.get_Current  @ VA 0xE4176C (file offset 0xE3D76C)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__StartShowCurrentGraffity_d__38__System_Collections_IEnumerator_get_Current (TriggerOnEnterFive__StartShowCurrentGraffity_d__38_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<StartShowCurrentGraffity>d__38__System_Collections_IEnumerator_get_Current
          (TriggerOnEnterFive__StartShowCurrentGraffity_d__38_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<roomStartWorks>d__37$$System.IDisposable.Dispose  @ VA 0xE41774 (file offset 0xE3D774)
// il2cpp signature: void TriggerOnEnterFive__roomStartWorks_d__37__System_IDisposable_Dispose (TriggerOnEnterFive__roomStartWorks_d__37_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<roomStartWorks>d__37__System_IDisposable_Dispose
               (TriggerOnEnterFive__roomStartWorks_d__37_o *__this,MethodInfo *method)

{
  return;
}



// ===== TriggerOnEnterFive.<roomStartWorks>d__37$$MoveNext  @ VA 0xE41778 (file offset 0xE3D778)
// il2cpp signature: bool TriggerOnEnterFive__roomStartWorks_d__37__MoveNext (TriggerOnEnterFive__roomStartWorks_d__37_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TriggerOnEnterFive_<roomStartWorks>d__37__MoveNext
               (TriggerOnEnterFive__roomStartWorks_d__37_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  MethodInfo *in_x2;
  TriggerOnEnterFive_o *__this_00;
  
  if ((bRam000000000205a229 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15765);
    bRam000000000205a229 = 1;
  }
  if (1 < (uint)(__this->fields).__1__state) {
    return false;
  }
  __this_00 = (__this->fields).__4__this;
  (__this->fields).__1__state = -1;
  if ((__this_00 != (TriggerOnEnterFive_o *)0x0) &&
     (pUVar2 = (__this_00->fields).doorOnEnter, pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
    bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
    if (!bVar1) {
      return false;
    }
    if ((__this_00->fields).PlayerInTheRoom == false) {
      return false;
    }
    bVar1 = TriggerOnEnterFive__СheckVisible
                      ((TriggerOnEnterFive_o *)(ulong)bVar1,(__this_00->fields).doorOnEnter,in_x2);
    if ((bVar1) ||
       (bVar1 = TriggerOnEnterFive__СheckVisible
                          ((TriggerOnEnterFive_o *)(ulong)bVar1,(__this_00->fields).enterPlace,in_x2
                          ), bVar1)) {
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 1;
      return true;
    }
    pUVar2 = (__this_00->fields).wallOnEnter;
    if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
      pUVar2 = (__this_00->fields).doorOnEnter;
      if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
        pUVar2 = (__this_00->fields).roomOne;
        (__this_00->fields).roomIsActive = true;
        if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
          pUVar2 = (__this_00->fields).coridorToSecondRoom;
          if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
            UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
            routine = TriggerOnEnterFive__ShowGraffityOne(__this_00,method_00);
            UnityEngine_MonoBehaviour__StartCoroutine
                      ((UnityEngine_MonoBehaviour_o *)__this_00,routine,(MethodInfo *)0x0);
            if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            UnityEngine_Debug__Log(_StringLiteral_15765,(MethodInfo *)0x0);
            return false;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TriggerOnEnterFive.<roomStartWorks>d__37$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE418C0 (file offset 0xE3D8C0)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__roomStartWorks_d__37__System_Collections_Generic_IEnumerator_System_Object__get_Current (TriggerOnEnterFive__roomStartWorks_d__37_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<roomStartWorks>d__37__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TriggerOnEnterFive__roomStartWorks_d__37_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnterFive.<roomStartWorks>d__37$$System.Collections.IEnumerator.Reset  @ VA 0xE418C8 (file offset 0xE3D8C8)
// il2cpp signature: void TriggerOnEnterFive__roomStartWorks_d__37__System_Collections_IEnumerator_Reset (TriggerOnEnterFive__roomStartWorks_d__37_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnterFive_<roomStartWorks>d__37__System_Collections_IEnumerator_Reset
               (TriggerOnEnterFive__roomStartWorks_d__37_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_TriggerOnEnterFive_<roomStartWorks>d__37_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TriggerOnEnterFive.<roomStartWorks>d__37$$System.Collections.IEnumerator.get_Current  @ VA 0xE41900 (file offset 0xE3D900)
// il2cpp signature: Il2CppObject* TriggerOnEnterFive__roomStartWorks_d__37__System_Collections_IEnumerator_get_Current (TriggerOnEnterFive__roomStartWorks_d__37_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnterFive_<roomStartWorks>d__37__System_Collections_IEnumerator_get_Current
          (TriggerOnEnterFive__roomStartWorks_d__37_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


