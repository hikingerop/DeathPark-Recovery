// Ghidra 11.4.2 decompilation of IL2CPP class Vibration.VibrationManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Vibration.VibrationManager$$get_Default  @ VA 0xE9E3C8 (file offset 0xE9A3C8)
// il2cpp signature: Vibration_VibrationManager_o* Vibration_VibrationManager__get_Default (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Vibration_VibrationManager_o * Vibration_VibrationManager__get_Default(MethodInfo *method)

{
  if ((bRam000000000205a5f8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Vibration_VibrationManager_TypeInfo);
    bRam000000000205a5f8 = 1;
  }
  if (*(int *)(_Vibration_VibrationManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  return (Vibration_VibrationManager_o *)
         **(undefined8 **)(_Vibration_VibrationManager_TypeInfo + 0xb8);
}



// ===== Vibration.VibrationManager$$Initialize  @ VA 0xE9E420 (file offset 0xE9A420)
// il2cpp signature: void Vibration_VibrationManager__Initialize (Vibration_VibrationManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Vibration_VibrationManager__Initialize(Vibration_VibrationManager_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a5f9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5cd8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EventManager_StartListening<HapticVibration>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Vibration_VibrationManager_HapticVibration__)
    ;
    bRam000000000205a5f9 = 1;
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
    eventName = *(System_String_o **)(lVar1 + 0xf8);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5cd8);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StartListening<__Il2CppFullySharedGenericType>
                (__this_00,eventName,listener,_Method_EventManager_StartListening<HapticVibration>__
                );
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Vibration.VibrationManager$$HapticVibration  @ VA 0xE9E560 (file offset 0xE9A560)
// il2cpp signature: void Vibration_VibrationManager__HapticVibration (Vibration_VibrationManager_o* __this, Events_EventsParams_Game_HapticVibration_o* args, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Vibration_VibrationManager__HapticVibration
               (Vibration_VibrationManager_o *__this,
               Events_EventsParams_Game_HapticVibration_o *args,MethodInfo *method)

{
  int32_t type;
  UnityEngine_MonoBehaviour_o *__this_00;
  
  if ((bRam000000000205a5fa & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf5d0);
    __this = (Vibration_VibrationManager_o *)
             il2cpp_codegen_initialize_runtime_metadata
                       (&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a5fa = 1;
  }
  if (args != (Events_EventsParams_Game_HapticVibration_o *)0x0) {
    if ((args->fields).delay <= 0.0) {
      type = (args->fields).hapticType;
      if (*(int *)(_DAT_01edf5d0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      MoreMountains_NiceVibrations_MMVibrationManager__Haptic
                (type,false,false,(UnityEngine_MonoBehaviour_o *)0x0,-1,(MethodInfo *)0x0);
      return;
    }
    __this_00 = (UnityEngine_MonoBehaviour_o *)
                Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    __this = (Vibration_VibrationManager_o *)
             Vibration_VibrationManager__HapticVibrationDelayed
                       ((Vibration_VibrationManager_o *)__this_00,args,method);
    if (__this_00 != (UnityEngine_MonoBehaviour_o *)0x0) {
      UnityEngine_MonoBehaviour__StartCoroutine
                (__this_00,(System_Collections_IEnumerator_o *)__this,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== Vibration.VibrationManager$$HapticVibrationDelayed  @ VA 0xE9E624 (file offset 0xE9A624)
// il2cpp signature: System_Collections_IEnumerator_o* Vibration_VibrationManager__HapticVibrationDelayed (Vibration_VibrationManager_o* __this, Events_EventsParams_Game_HapticVibration_o* args, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
Vibration_VibrationManager__HapticVibrationDelayed
          (Vibration_VibrationManager_o *__this,Events_EventsParams_Game_HapticVibration_o *args,
          MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a5fb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Vibration_VibrationManager_<HapticVibrationDelayed>d__5_TypeInfo);
    bRam000000000205a5fb = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new
                        (_Vibration_VibrationManager_<HapticVibrationDelayed>d__5_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)args;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Vibration.VibrationManager.<HapticVibrationDelayed>d__5$$.ctor  @ VA 0xE9E684 (file offset 0xE9A684)
// il2cpp signature: void Vibration_VibrationManager__HapticVibrationDelayed_d__5___ctor (Vibration_VibrationManager__HapticVibrationDelayed_d__5_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Vibration_VibrationManager_<HapticVibrationDelayed>d__5___ctor
               (Vibration_VibrationManager__HapticVibrationDelayed_d__5_o *__this,int32_t __1__state
               ,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Vibration.VibrationManager$$.ctor  @ VA 0xE9E6AC (file offset 0xE9A6AC)
// il2cpp signature: void Vibration_VibrationManager___ctor (Vibration_VibrationManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Vibration_VibrationManager___ctor(Vibration_VibrationManager_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Vibration.VibrationManager$$.cctor  @ VA 0xE9E6B4 (file offset 0xE9A6B4)
// il2cpp signature: void Vibration_VibrationManager___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Vibration_VibrationManager___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a5fc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Vibration_VibrationManager_TypeInfo);
    bRam000000000205a5fc = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_Vibration_VibrationManager_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_Vibration_VibrationManager_TypeInfo + 0xb8) = __this;
  return;
}



// ===== Vibration.VibrationManager.<HapticVibrationDelayed>d__5$$System.IDisposable.Dispose  @ VA 0xE9E710 (file offset 0xE9A710)
// il2cpp signature: void Vibration_VibrationManager__HapticVibrationDelayed_d__5__System_IDisposable_Dispose (Vibration_VibrationManager__HapticVibrationDelayed_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Vibration_VibrationManager_<HapticVibrationDelayed>d__5__System_IDisposable_Dispose
               (Vibration_VibrationManager__HapticVibrationDelayed_d__5_o *__this,MethodInfo *method
               )

{
  return;
}



// ===== Vibration.VibrationManager.<HapticVibrationDelayed>d__5$$MoveNext  @ VA 0xE9E714 (file offset 0xE9A714)
// il2cpp signature: bool Vibration_VibrationManager__HapticVibrationDelayed_d__5__MoveNext (Vibration_VibrationManager__HapticVibrationDelayed_d__5_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Vibration_VibrationManager_<HapticVibrationDelayed>d__5__MoveNext
               (Vibration_VibrationManager__HapticVibrationDelayed_d__5_o *__this,MethodInfo *method
               )

{
  int iVar1;
  int32_t type;
  UnityEngine_WaitForSeconds_o *__this_00;
  MethodInfo *extraout_x1;
  Events_EventsParams_Game_HapticVibration_o *pEVar2;
  float seconds;
  
  if ((bRam000000000205a5fd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf5d0);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a5fd = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    pEVar2 = (__this->fields).args;
    (__this->fields).__1__state = -1;
    if (pEVar2 == (Events_EventsParams_Game_HapticVibration_o *)0x0) {
LAB_00e9e804:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    seconds = (pEVar2->fields).delay;
    __this_00 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,method);
    UnityEngine_WaitForSeconds___ctor(__this_00,seconds,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_00;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    pEVar2 = (__this->fields).args;
    (__this->fields).__1__state = -1;
    if (pEVar2 == (Events_EventsParams_Game_HapticVibration_o *)0x0) goto LAB_00e9e804;
    type = (pEVar2->fields).hapticType;
    if (*(int *)(_DAT_01edf5d0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    MoreMountains_NiceVibrations_MMVibrationManager__Haptic
              (type,false,false,(UnityEngine_MonoBehaviour_o *)0x0,-1,(MethodInfo *)0x0);
  }
  return iVar1 == 0;
}



// ===== Vibration.VibrationManager.<HapticVibrationDelayed>d__5$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE9E808 (file offset 0xE9A808)
// il2cpp signature: Il2CppObject* Vibration_VibrationManager__HapticVibrationDelayed_d__5__System_Collections_Generic_IEnumerator_System_Object__get_Current (Vibration_VibrationManager__HapticVibrationDelayed_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Vibration_VibrationManager_<HapticVibrationDelayed>d__5__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Vibration_VibrationManager__HapticVibrationDelayed_d__5_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Vibration.VibrationManager.<HapticVibrationDelayed>d__5$$System.Collections.IEnumerator.Reset  @ VA 0xE9E810 (file offset 0xE9A810)
// il2cpp signature: void Vibration_VibrationManager__HapticVibrationDelayed_d__5__System_Collections_IEnumerator_Reset (Vibration_VibrationManager__HapticVibrationDelayed_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Vibration_VibrationManager_<HapticVibrationDelayed>d__5__System_Collections_IEnumerator_Reset
               (Vibration_VibrationManager__HapticVibrationDelayed_d__5_o *__this,MethodInfo *method
               )

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_Vibration_VibrationManager_<HapticVibrationDelayed>d__5_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Vibration.VibrationManager.<HapticVibrationDelayed>d__5$$System.Collections.IEnumerator.get_Current  @ VA 0xE9E848 (file offset 0xE9A848)
// il2cpp signature: Il2CppObject* Vibration_VibrationManager__HapticVibrationDelayed_d__5__System_Collections_IEnumerator_get_Current (Vibration_VibrationManager__HapticVibrationDelayed_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Vibration_VibrationManager_<HapticVibrationDelayed>d__5__System_Collections_IEnumerator_get_Current
          (Vibration_VibrationManager__HapticVibrationDelayed_d__5_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


