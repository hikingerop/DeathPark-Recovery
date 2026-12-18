// Ghidra 11.4.2 decompilation of IL2CPP class EnemyManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EnemyManager$$Off  @ VA 0xE5F004 (file offset 0xE5B004)
// il2cpp signature: bool EnemyManager__Off (EnemyManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EnemyManager__Off(EnemyManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar2;
  
  if ((bRam000000000205a333 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a333 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
    method = extraout_x1_02;
  }
  if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) &&
     (lVar2 = *(long *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x38), lVar2 != 0)) {
    if (*(char *)(lVar2 + 0x19) == '\0') {
      bVar1 = false;
    }
    else {
      if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
      }
      if (cRam000000000205a0c9 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
        cRam000000000205a0c9 = '\x01';
      }
      if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) goto LAB_00e5f0fc;
      bVar1 = *(char *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x1f) == '\0';
    }
    return bVar1;
  }
LAB_00e5f0fc:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyManager$$Create  @ VA 0xE5F100 (file offset 0xE5B100)
// il2cpp signature: Enemy_o* EnemyManager__Create (EnemyManager_o* __this, int32_t startPoint, int32_t settingsType, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Enemy_o * EnemyManager__Create
                    (EnemyManager_o *__this,int32_t startPoint,int32_t settingsType,
                    MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Object_o *obj;
  UnityEngine_GameObject_o *pUVar2;
  EnemySettings_o *settings;
  PatrolEnemyState_o *newState;
  EnemyManager_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_00;
  MethodInfo *method_01;
  StateMachine_Enemy__o *__this_01;
  Enemy_o *pEVar3;
  Enemy_o *pEStack_38;
  
  if ((bRam000000000205a334 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Enemy>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Object_Instantiate<GameObject>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    bRam000000000205a334 = 1;
  }
  pEVar3 = (__this->fields)._enemy;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pEVar3,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  method_00 = extraout_x1;
  if (bVar1) {
    pEVar3 = (__this->fields)._enemy;
    if (pEVar3 == (Enemy_o *)0x0) goto LAB_00e5f2bc;
    obj = (UnityEngine_Object_o *)
          UnityEngine_Component__get_gameObject((UnityEngine_Component_o *)pEVar3,(MethodInfo *)0x0)
    ;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
    }
    UnityEngine_Object__Destroy(obj,(MethodInfo *)0x0);
    method_00 = extraout_x1_00;
  }
  pUVar2 = EnemyManager__GetCurrentSkin(__this,method_00);
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
  }
  pUVar2 = (UnityEngine_GameObject_o *)
           UnityEngine_Object__Instantiate<object>
                     ((Il2CppObject *)pUVar2,_Method_UnityEngine_Object_Instantiate<GameObject>__);
  if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              (pUVar2,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffc8);
    (__this->fields)._enemy = pEStack_38;
    settings = EnemySettings__GetSettings(settingsType,(MethodInfo *)0x0);
    if (pEStack_38 != (Enemy_o *)0x0) {
      Enemy__SetSettings(pEStack_38,settings,(MethodInfo *)0x0);
      pEVar3 = (__this->fields)._enemy;
      if (pEVar3 != (Enemy_o *)0x0) {
        Enemy__MoveToStartPoint(pEVar3,startPoint,(MethodInfo *)0x0);
        pEVar3 = (__this->fields)._enemy;
        if (pEVar3 != (Enemy_o *)0x0) {
          __this_01 = (pEVar3->fields)._StateMachine_k__BackingField;
          newState = PatrolEnemyState__get_Instanse((MethodInfo *)0x0);
          if (__this_01 != (StateMachine_Enemy__o *)0x0) {
            StateMachine<__Il2CppFullySharedGenericType>__ChangeState
                      ((StateMachine_T__o *)__this_01,(State_T__o *)newState,
                       _Method_StateMachine<Enemy>_ChangeState__);
            bVar1 = EnemyManager__Off(__this_00,method_01);
            if (bVar1) {
              pEVar3 = (__this->fields)._enemy;
              if ((pEVar3 == (Enemy_o *)0x0) ||
                 (pUVar2 = UnityEngine_Component__get_gameObject
                                     ((UnityEngine_Component_o *)pEVar3,(MethodInfo *)0x0),
                 pUVar2 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e5f2bc;
              UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
            }
            return (__this->fields)._enemy;
          }
        }
      }
    }
  }
LAB_00e5f2bc:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyManager$$GetCurrentSkin  @ VA 0xE5F2C0 (file offset 0xE5B2C0)
// il2cpp signature: UnityEngine_GameObject_o* EnemyManager__GetCurrentSkin (EnemyManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_GameObject_o * EnemyManager__GetCurrentSkin(EnemyManager_o *__this,MethodInfo *method)

{
  long lVar1;
  int32_t iVar2;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  
  if ((bRam000000000205a335 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a335 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
  }
  if ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8) !=
      (SettingsManager_o *)0x0) {
    iVar2 = SettingsManager__get_CurrentEnemySkin
                      ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8),
                       (MethodInfo *)0x0);
    lVar1 = 0x30;
    if (iVar2 != 2) {
      lVar1 = 0x28;
    }
    return *(UnityEngine_GameObject_o **)((long)&__this->klass + lVar1);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyManager$$CreateForCutscene  @ VA 0xE5F370 (file offset 0xE5B370)
// il2cpp signature: Enemy_o* EnemyManager__CreateForCutscene (EnemyManager_o* __this, UnityEngine_Transform_o* pointRespawn, int32_t settingsType, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Enemy_o * EnemyManager__CreateForCutscene
                    (EnemyManager_o *__this,UnityEngine_Transform_o *pointRespawn,
                    int32_t settingsType,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Object_o *obj;
  UnityEngine_GameObject_o *pUVar2;
  EnemySettings_o *settings;
  ManualControlEnemyState_o *newState;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_00;
  StateMachine_Enemy__o *__this_00;
  Enemy_o *pEVar3;
  UnityEngine_Vector3_o position;
  UnityEngine_Quaternion_o rotation;
  Enemy_o *pEStack_78;
  
  if ((bRam000000000205a336 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Enemy>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Object_Instantiate<GameObject>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    bRam000000000205a336 = 1;
  }
  pEVar3 = (__this->fields)._enemy;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pEVar3,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  method_00 = extraout_x1;
  if (bVar1) {
    pEVar3 = (__this->fields)._enemy;
    if (pEVar3 == (Enemy_o *)0x0) goto LAB_00e5f568;
    obj = (UnityEngine_Object_o *)
          UnityEngine_Component__get_gameObject((UnityEngine_Component_o *)pEVar3,(MethodInfo *)0x0)
    ;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
    }
    UnityEngine_Object__Destroy(obj,(MethodInfo *)0x0);
    method_00 = extraout_x1_00;
  }
  pUVar2 = EnemyManager__GetCurrentSkin(__this,method_00);
  if (pointRespawn != (UnityEngine_Transform_o *)0x0) {
    position = UnityEngine_Transform__get_position(pointRespawn,(MethodInfo *)0x0);
    rotation = UnityEngine_Transform__get_rotation(pointRespawn,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pUVar2 = (UnityEngine_GameObject_o *)
             UnityEngine_Object__Instantiate<object>
                       ((Il2CppObject *)pUVar2,position,rotation,
                        _Method_UnityEngine_Object_Instantiate<GameObject>__);
    if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                (pUVar2,(MethodInfo_F2A0E4 *)&pEStack_78);
      (__this->fields)._enemy = pEStack_78;
      settings = EnemySettings__GetSettings(settingsType,(MethodInfo *)0x0);
      if (pEStack_78 != (Enemy_o *)0x0) {
        Enemy__SetSettings(pEStack_78,settings,(MethodInfo *)0x0);
        pEVar3 = (__this->fields)._enemy;
        if (pEVar3 != (Enemy_o *)0x0) {
          __this_00 = (pEVar3->fields)._StateMachine_k__BackingField;
          newState = ManualControlEnemyState__get_Instanse((MethodInfo *)0x0);
          if (__this_00 != (StateMachine_Enemy__o *)0x0) {
            StateMachine<__Il2CppFullySharedGenericType>__ChangeState
                      ((StateMachine_T__o *)__this_00,(State_T__o *)newState,
                       _Method_StateMachine<Enemy>_ChangeState__);
            return (__this->fields)._enemy;
          }
        }
      }
    }
  }
LAB_00e5f568:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyManager$$CreateForCutscene  @ VA 0xE5F56C (file offset 0xE5B56C)
// il2cpp signature: Enemy_o* EnemyManager__CreateForCutscene (EnemyManager_o* __this, int32_t startPoint, int32_t settingsType, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Enemy_o * EnemyManager__CreateForCutscene
                    (EnemyManager_o *__this,int32_t startPoint,int32_t settingsType,
                    MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Object_o *obj;
  UnityEngine_GameObject_o *pUVar2;
  EnemySettings_o *settings;
  ManualControlEnemyState_o *newState;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_00;
  StateMachine_Enemy__o *__this_00;
  Enemy_o *pEVar3;
  Enemy_o *pEStack_38;
  
  if ((bRam000000000205a337 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Enemy>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Object_Instantiate<GameObject>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    bRam000000000205a337 = 1;
  }
  pEVar3 = (__this->fields)._enemy;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pEVar3,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  method_00 = extraout_x1;
  if (bVar1) {
    pEVar3 = (__this->fields)._enemy;
    if (pEVar3 == (Enemy_o *)0x0) goto LAB_00e5f700;
    obj = (UnityEngine_Object_o *)
          UnityEngine_Component__get_gameObject((UnityEngine_Component_o *)pEVar3,(MethodInfo *)0x0)
    ;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
    }
    UnityEngine_Object__Destroy(obj,(MethodInfo *)0x0);
    method_00 = extraout_x1_00;
  }
  pUVar2 = EnemyManager__GetCurrentSkin(__this,method_00);
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
  }
  pUVar2 = (UnityEngine_GameObject_o *)
           UnityEngine_Object__Instantiate<object>
                     ((Il2CppObject *)pUVar2,_Method_UnityEngine_Object_Instantiate<GameObject>__);
  if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              (pUVar2,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffc8);
    (__this->fields)._enemy = pEStack_38;
    settings = EnemySettings__GetSettings(settingsType,(MethodInfo *)0x0);
    if (pEStack_38 != (Enemy_o *)0x0) {
      Enemy__SetSettings(pEStack_38,settings,(MethodInfo *)0x0);
      pEVar3 = (__this->fields)._enemy;
      if (pEVar3 != (Enemy_o *)0x0) {
        Enemy__MoveToStartPoint(pEVar3,startPoint,(MethodInfo *)0x0);
        pEVar3 = (__this->fields)._enemy;
        if (pEVar3 != (Enemy_o *)0x0) {
          __this_00 = (pEVar3->fields)._StateMachine_k__BackingField;
          newState = ManualControlEnemyState__get_Instanse((MethodInfo *)0x0);
          if (__this_00 != (StateMachine_Enemy__o *)0x0) {
            StateMachine<__Il2CppFullySharedGenericType>__ChangeState
                      ((StateMachine_T__o *)__this_00,(State_T__o *)newState,
                       _Method_StateMachine<Enemy>_ChangeState__);
            return (__this->fields)._enemy;
          }
        }
      }
    }
  }
LAB_00e5f700:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyManager$$Remove  @ VA 0xE5F704 (file offset 0xE5B704)
// il2cpp signature: void EnemyManager__Remove (EnemyManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyManager__Remove(EnemyManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Object_o *obj;
  MethodInfo *extraout_x1;
  Enemy_o *pEVar2;
  
  if ((bRam000000000205a338 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a338 = 1;
    method = extraout_x1;
  }
  pEVar2 = (__this->fields)._enemy;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pEVar2,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    pEVar2 = (__this->fields)._enemy;
    if (pEVar2 != (Enemy_o *)0x0) {
      obj = (UnityEngine_Object_o *)
            UnityEngine_Component__get_gameObject
                      ((UnityEngine_Component_o *)pEVar2,(MethodInfo *)0x0);
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
      }
      UnityEngine_Object__Destroy(obj,(MethodInfo *)0x0);
      return;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== EnemyManager$$GetEnemy  @ VA 0xE5F7AC (file offset 0xE5B7AC)
// il2cpp signature: Enemy_o* EnemyManager__GetEnemy (EnemyManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Enemy_o * EnemyManager__GetEnemy(EnemyManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._enemy;
}



// ===== EnemyManager$$SetDestination  @ VA 0xE5F7B4 (file offset 0xE5B7B4)
// il2cpp signature: void EnemyManager__SetDestination (EnemyManager_o* __this, UnityEngine_Vector3_o target, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyManager__SetDestination
               (EnemyManager_o *__this,UnityEngine_Vector3_o target,MethodInfo *method)

{
  Enemy_o *__this_00;
  
  __this_00 = (__this->fields)._enemy;
  if (__this_00 != (Enemy_o *)0x0) {
    Enemy__SetDestination(__this_00,target,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== EnemyManager$$Scream  @ VA 0xE5F7C8 (file offset 0xE5B7C8)
// il2cpp signature: void EnemyManager__Scream (EnemyManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyManager__Scream(EnemyManager_o *__this,MethodInfo *method)

{
  Enemy_o *__this_00;
  
  __this_00 = (__this->fields)._enemy;
  if (__this_00 != (Enemy_o *)0x0) {
    Enemy__Scream(__this_00,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== EnemyManager$$OnApplicationQuit  @ VA 0xE5F7DC (file offset 0xE5B7DC)
// il2cpp signature: void EnemyManager__OnApplicationQuit (EnemyManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyManager__OnApplicationQuit(EnemyManager_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== EnemyManager$$OnEnable  @ VA 0xE5F7E8 (file offset 0xE5B7E8)
// il2cpp signature: void EnemyManager__OnEnable (EnemyManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyManager__OnEnable(EnemyManager_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  System_Action_T__o *listener_00;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  long lVar1;
  EventManager_o *pEVar2;
  System_String_o *pSVar3;
  
  if ((bRam000000000205a339 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c40);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EnemyManager_OnChangeActive__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EnemyManager_OnPlayerDies__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4198);
    bRam000000000205a339 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_4198,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    pSVar3 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x58);
    listener = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    method_00 = (MethodInfo *)0x0;
    System_Action___ctor();
    if (pEVar2 != (EventManager_o *)0x0) {
      EventManager__StartListening(pEVar2,pSVar3,listener,method_00);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if (lVar1 != 0) {
        pSVar3 = *(System_String_o **)(lVar1 + 0xa0);
        pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        listener_00 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pEVar2 != (EventManager_o *)0x0) {
          EventManager__StartListening<__Il2CppFullySharedGenericType>
                    (pEVar2,pSVar3,listener_00,_Method_EventManager_StartListening<bool>__);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyManager$$OnDisable  @ VA 0xE5FA18 (file offset 0xE5BA18)
// il2cpp signature: void EnemyManager__OnDisable (EnemyManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyManager__OnDisable(EnemyManager_o *__this,MethodInfo *method)

{
  System_Action_o *listener;
  System_Action_T__o *listener_00;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  long lVar1;
  EventManager_o *pEVar2;
  System_String_o *pSVar3;
  
  if ((bRam000000000205a33a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c40);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EnemyManager_OnChangeActive__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EnemyManager_OnPlayerDies__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4197);
    bRam000000000205a33a = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_4197,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    pSVar3 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x58);
    listener = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    method_00 = (MethodInfo *)0x0;
    System_Action___ctor();
    if (pEVar2 != (EventManager_o *)0x0) {
      EventManager__StopListening(pEVar2,pSVar3,listener,method_00);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if (lVar1 != 0) {
        pSVar3 = *(System_String_o **)(lVar1 + 0xa0);
        pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        listener_00 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pEVar2 != (EventManager_o *)0x0) {
          EventManager__StopListening<__Il2CppFullySharedGenericType>
                    (pEVar2,pSVar3,listener_00,_Method_EventManager_StopListening<bool>__);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyManager$$OnChangeActive  @ VA 0xE5FC64 (file offset 0xE5BC64)
// il2cpp signature: void EnemyManager__OnChangeActive (EnemyManager_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyManager__OnChangeActive(EnemyManager_o *__this,bool isActive,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *__this_00;
  SearchEnemyState_o *newState;
  UnityEngine_Material_o *__this_01;
  UnityEngine_Animator_o *__this_02;
  StateMachine_Enemy__o *__this_03;
  Enemy_o *pEVar2;
  UnityEngine_Color_o value;
  
  if ((bRam000000000205a33b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    bRam000000000205a33b = 1;
  }
  pEVar2 = (__this->fields)._enemy;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pEVar2,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (!bVar1) {
    return;
  }
  pEVar2 = (__this->fields)._enemy;
  if ((pEVar2 != (Enemy_o *)0x0) &&
     (__this_00 = UnityEngine_Component__get_gameObject
                            ((UnityEngine_Component_o *)pEVar2,(MethodInfo *)0x0),
     __this_00 != (UnityEngine_GameObject_o *)0x0)) {
    UnityEngine_GameObject__SetActive(__this_00,isActive,(MethodInfo *)0x0);
    if (!isActive) {
      return;
    }
    pEVar2 = (__this->fields)._enemy;
    if (pEVar2 != (Enemy_o *)0x0) {
      __this_03 = (pEVar2->fields)._StateMachine_k__BackingField;
      newState = SearchEnemyState__get_Instanse((MethodInfo *)0x0);
      if (__this_03 != (StateMachine_Enemy__o *)0x0) {
        StateMachine<__Il2CppFullySharedGenericType>__ChangeState
                  ((StateMachine_T__o *)__this_03,(State_T__o *)newState,
                   _Method_StateMachine<Enemy>_ChangeState__);
        pEVar2 = (__this->fields)._enemy;
        if ((pEVar2 != (Enemy_o *)0x0) &&
           (__this_01 = (pEVar2->fields).clownIced, __this_01 != (UnityEngine_Material_o *)0x0)) {
          value.fields.b = 1.0;
          value.fields.a = 1.0;
          value.fields.r = 1.0;
          value.fields.g = 1.0;
          UnityEngine_Material__set_color(__this_01,value,(MethodInfo *)0x0);
          pEVar2 = (__this->fields)._enemy;
          if ((pEVar2 != (Enemy_o *)0x0) &&
             (__this_02 = (pEVar2->fields).animator, __this_02 != (UnityEngine_Animator_o *)0x0)) {
            UnityEngine_Animator__set_speed(__this_02,1.0,(MethodInfo *)0x0);
            pEVar2 = (__this->fields)._enemy;
            if (pEVar2 != (Enemy_o *)0x0) {
              Enemy__SetAgentActive(pEVar2,true,(MethodInfo *)0x0);
              return;
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyManager$$OnPlayerDies  @ VA 0xE5FDA0 (file offset 0xE5BDA0)
// il2cpp signature: void EnemyManager__OnPlayerDies (EnemyManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyManager__OnPlayerDies(EnemyManager_o *__this,MethodInfo *method)

{
  EnemyManager__Remove(__this,method);
  return;
}



// ===== EnemyManager$$.ctor  @ VA 0xE5FDA4 (file offset 0xE5BDA4)
// il2cpp signature: void EnemyManager___ctor (EnemyManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyManager___ctor(EnemyManager_o *__this,MethodInfo *method)

{
  UnityEngine_ScriptableObject___ctor((UnityEngine_ScriptableObject_o *)__this,(MethodInfo *)0x0);
  return;
}


