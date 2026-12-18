// Ghidra 11.4.2 decompilation of IL2CPP class CameraShelter from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== CameraShelter$$OnApplicationQuit  @ VA 0xE3491C (file offset 0xE3091C)
// il2cpp signature: void CameraShelter__OnApplicationQuit (CameraShelter_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraShelter__OnApplicationQuit(CameraShelter_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== CameraShelter$$OnEnable  @ VA 0xE34928 (file offset 0xE30928)
// il2cpp signature: void CameraShelter__OnEnable (CameraShelter_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraShelter__OnEnable(CameraShelter_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a186 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5db8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_CameraShelter_OnCameraRotation__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EventManager_StartListening<PlayerRotationEventParam>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a186 = 1;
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
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    eventName = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x20);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5db8);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StartListening<__Il2CppFullySharedGenericType>
                (__this_00,eventName,listener,
                 _Method_EventManager_StartListening<PlayerRotationEventParam>__);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CameraShelter$$OnDisable  @ VA 0xE34A68 (file offset 0xE30A68)
// il2cpp signature: void CameraShelter__OnDisable (CameraShelter_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraShelter__OnDisable(CameraShelter_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  EventManager_o *__this_00;
  System_String_o *eventName;
  
  if ((bRam000000000205a187 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5db8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_CameraShelter_OnCameraRotation__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EventManager_StopListening<PlayerRotationEventParam>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a187 = 1;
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
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    eventName = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x20);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5db8);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (__this_00 != (EventManager_o *)0x0) {
      EventManager__StopListening<__Il2CppFullySharedGenericType>
                (__this_00,eventName,listener,
                 _Method_EventManager_StopListening<PlayerRotationEventParam>__);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CameraShelter$$OnCameraRotation  @ VA 0xE34BC0 (file offset 0xE30BC0)
// il2cpp signature: void CameraShelter__OnCameraRotation (CameraShelter_o* __this, PlayerRotationEventParam_o* eventParam, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraShelter__OnCameraRotation
               (CameraShelter_o *__this,PlayerRotationEventParam_o *eventParam,MethodInfo *method)

{
  UnityEngine_Transform_o *pUVar1;
  UnityEngine_Transform_o *__this_00;
  float fVar2;
  float fVar3;
  float fVar4;
  float fVar5;
  UnityEngine_Vector3_o UVar6;
  
  if (eventParam != (PlayerRotationEventParam_o *)0x0) {
    fVar5 = (eventParam->fields).rotation.fields.x;
    fVar4 = (eventParam->fields).rotation.fields.y;
    pUVar1 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (pUVar1 != (UnityEngine_Transform_o *)0x0) {
      UVar6 = UnityEngine_Transform__get_localEulerAngles(pUVar1,(MethodInfo *)0x0);
      fVar2 = UVar6.fields.y + fVar4 * (__this->fields).sensitivityHor;
      fVar4 = fVar2 + -360.0;
      if (fVar2 <= 180.0) {
        fVar4 = fVar2;
      }
      fVar2 = fVar4;
      if ((__this->fields).useHorizontalLimit != false) {
        fVar2 = (__this->fields).minimumHor;
        fVar3 = (__this->fields).maximumHor;
        if (fVar4 <= fVar3) {
          fVar3 = fVar4;
        }
        if (fVar2 <= fVar4) {
          fVar2 = fVar3;
        }
      }
      if ((__this->fields).useVerticalRotation == false) {
        fVar5 = 0.0;
      }
      else {
        pUVar1 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        if (pUVar1 == (UnityEngine_Transform_o *)0x0) goto LAB_00e34cd8;
        UVar6 = UnityEngine_Transform__get_eulerAngles(pUVar1,(MethodInfo *)0x0);
        fVar5 = UVar6.fields.x - fVar5;
        fVar4 = fVar5 + -360.0;
        if (fVar5 <= 180.0) {
          fVar4 = fVar5;
        }
        fVar5 = (__this->fields).minimumVer;
        fVar3 = (__this->fields).maximumVer;
        if (fVar4 <= fVar3) {
          fVar3 = fVar4;
        }
        if (fVar5 <= fVar4) {
          fVar5 = fVar3;
        }
      }
      pUVar1 = UnityEngine_Component__get_transform
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      __this_00 = UnityEngine_Component__get_transform
                            ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (__this_00 != (UnityEngine_Transform_o *)0x0) {
        UVar6 = UnityEngine_Transform__get_localEulerAngles(__this_00,(MethodInfo *)0x0);
        if (pUVar1 != (UnityEngine_Transform_o *)0x0) {
          UVar6.fields.y = fVar2;
          UVar6.fields.x = fVar5;
          UnityEngine_Transform__set_localEulerAngles(pUVar1,UVar6,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
LAB_00e34cd8:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CameraShelter$$.ctor  @ VA 0xE34CDC (file offset 0xE30CDC)
// il2cpp signature: void CameraShelter___ctor (CameraShelter_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CameraShelter___ctor(CameraShelter_o *__this,MethodInfo *method)

{
  (__this->fields).minimumVer = -20.0;
  (__this->fields).maximumVer = 45.0;
  (__this->fields).minimumHor = -65.0;
  (__this->fields).maximumHor = 65.0;
  (__this->fields).sensitivityHor = 0.3;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


