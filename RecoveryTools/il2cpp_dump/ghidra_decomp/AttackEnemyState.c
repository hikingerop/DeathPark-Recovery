// Ghidra 11.4.2 decompilation of IL2CPP class AttackEnemyState from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== AttackEnemyState$$.ctor  @ VA 0xE2057C (file offset 0xE1C57C)
// il2cpp signature: void AttackEnemyState___ctor (AttackEnemyState_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AttackEnemyState___ctor(AttackEnemyState_o *__this,MethodInfo *method)

{
  if ((bRam000000000205a061 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbf8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_State<Enemy>__ctor__);
    bRam000000000205a061 = 1;
  }
  State<__Il2CppFullySharedGenericType>___ctor((State_T__o *)__this,_Method_State<Enemy>__ctor__);
  if (**(long **)(_DAT_01edbbf8 + 0xb8) == 0) {
    **(long **)(_DAT_01edbbf8 + 0xb8) = (long)__this;
  }
  return;
}



// ===== AttackEnemyState$$get_Instanse  @ VA 0xE205F8 (file offset 0xE1C5F8)
// il2cpp signature: AttackEnemyState_o* AttackEnemyState__get_Instanse (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

AttackEnemyState_o * AttackEnemyState__get_Instanse(MethodInfo *method)

{
  AttackEnemyState_o *pAVar1;
  undefined1 auVar2 [16];
  
  if ((bRam000000000205a062 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbf8);
    bRam000000000205a062 = 1;
  }
  pAVar1 = (AttackEnemyState_o *)**(undefined8 **)(_DAT_01edbbf8 + 0xb8);
  if (pAVar1 == (AttackEnemyState_o *)0x0) {
    auVar2 = il2cpp_codegen_object_new();
    AttackEnemyState___ctor(auVar2._0_8_,auVar2._8_8_);
    pAVar1 = (AttackEnemyState_o *)**(undefined8 **)(_DAT_01edbbf8 + 0xb8);
  }
  return pAVar1;
}



// ===== AttackEnemyState$$EnterState  @ VA 0xE2065C (file offset 0xE1C65C)
// il2cpp signature: void AttackEnemyState__EnterState (AttackEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AttackEnemyState__EnterState(AttackEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  Enemy_o *extraout_x1;
  
  if ((bRam000000000205a063 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15732);
    bRam000000000205a063 = 1;
    enemy = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,enemy);
  }
  UnityEngine_Debug__Log(_StringLiteral_15732,(MethodInfo *)0x0);
  (__this->fields)._isUsed = false;
  return;
}



// ===== AttackEnemyState$$UpdateState  @ VA 0xE206D0 (file offset 0xE1C6D0)
// il2cpp signature: void AttackEnemyState__UpdateState (AttackEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AttackEnemyState__UpdateState(AttackEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  bool_conflict bVar1;
  Il2CppObject *__this_00;
  UnityEngine_Transform_o *__this_01;
  AttackEnemyState_o *__this_02;
  System_Collections_IEnumerator_o *routine;
  Il2CppObject *pIVar2;
  System_Action_o *action;
  MethodInfo *method_00;
  MethodInfo *method_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *method_02;
  MethodInfo_F25B98 *in_x4;
  EventManager_o *__this_03;
  UnityEngine_MonoBehaviour_o *pUVar3;
  UnityEngine_Vector3_o worldPosition;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam_00;
  undefined1 auStack_38 [8];
  
  if ((bRam000000000205a064 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_AttackEnemyState_<>c__DisplayClass6_0_<UpdateState>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&AttackEnemyState_<>c__DisplayClass6_0_TypeInfo);
    bRam000000000205a064 = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_AttackEnemyState_<>c__DisplayClass6_0_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  if (__this_00 != (Il2CppObject *)0x0) {
    bVar1 = (__this->fields)._isUsed;
    __this_00[1].klass = (Il2CppClass *)__this;
    __this_00[1].monitor = enemy;
    if (bVar1 != false) {
      return;
    }
    (__this->fields)._isUsed = true;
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
    __this_03 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_03 != (EventManager_o *)0x0)) {
      auStack_38[0] = 0;
      eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
      eventParam.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_38;
      EventManager__SendEvent<__Il2CppFullySharedGenericType>
                (__this_03,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x10),
                 eventParam,in_x4);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) &&
         ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8) != (EventManager_o *)0x0)) {
        method_02 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(auStack_38 + 4);
        auStack_38[4] = 1;
        eventParam_00.monitor = _Method_EventManager_SendEvent<bool>__;
        eventParam_00.klass = method_02;
        EventManager__SendEvent<__Il2CppFullySharedGenericType>
                  ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8),
                   *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x90),eventParam_00,
                   in_x4);
        if ((Enemy_o *)__this_00[1].monitor != (Enemy_o *)0x0) {
          Enemy__SetAgentActive((Enemy_o *)__this_00[1].monitor,false,(MethodInfo *)method_02);
          if ((UnityEngine_Component_o *)__this_00[1].monitor != (UnityEngine_Component_o *)0x0) {
            __this_01 = UnityEngine_Component__get_transform
                                  ((UnityEngine_Component_o *)__this_00[1].monitor,(MethodInfo *)0x0
                                  );
            if (((Enemy_o *)__this_00[1].monitor != (Enemy_o *)0x0) &&
               (worldPosition = Enemy__get_PlayerPosition((Enemy_o *)__this_00[1].monitor,method_00)
               , __this_01 != (UnityEngine_Transform_o *)0x0)) {
              UnityEngine_Transform__LookAt(__this_01,worldPosition,(MethodInfo *)0x0);
              pUVar3 = (UnityEngine_MonoBehaviour_o *)__this_00[1].monitor;
              routine = AttackEnemyState__StartVibration(__this_02,method_01);
              if (pUVar3 != (UnityEngine_MonoBehaviour_o *)0x0) {
                UnityEngine_MonoBehaviour__StartCoroutine(pUVar3,routine,(MethodInfo *)0x0);
                pIVar2 = Singleton<object>__get_Instance
                                   (_Method_Singleton<GameManager>_get_Instance__);
                if ((pIVar2 != (Il2CppObject *)0x0) &&
                   ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
                  PlayerManager__RotateOnClown
                            ((PlayerManager_o *)pIVar2[3].monitor,(Enemy_o *)__this_00[1].monitor,
                             0.3,(MethodInfo *)0x0);
                  pUVar3 = (UnityEngine_MonoBehaviour_o *)__this_00[1].monitor;
                  action = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                  System_Action___ctor();
                  MonoBehaviourExtention__Invoke(pUVar3,action,0.2,(MethodInfo *)0x0);
                  return;
                }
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



// ===== AttackEnemyState.<>c__DisplayClass6_0$$.ctor  @ VA 0xE2097C (file offset 0xE1C97C)
// il2cpp signature: void AttackEnemyState___c__DisplayClass6_0___ctor (AttackEnemyState___c__DisplayClass6_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AttackEnemyState_<>c__DisplayClass6_0___ctor
               (AttackEnemyState___c__DisplayClass6_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== AttackEnemyState$$StartVibration  @ VA 0xE20984 (file offset 0xE1C984)
// il2cpp signature: System_Collections_IEnumerator_o* AttackEnemyState__StartVibration (AttackEnemyState_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
AttackEnemyState__StartVibration(AttackEnemyState_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a068 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&AttackEnemyState_<StartVibration>d__10_TypeInfo);
    bRam000000000205a068 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_AttackEnemyState_<StartVibration>d__10_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== AttackEnemyState$$ExitState  @ VA 0xE209DC (file offset 0xE1C9DC)
// il2cpp signature: void AttackEnemyState__ExitState (AttackEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AttackEnemyState__ExitState(AttackEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  Enemy_o *extraout_x1;
  
  if ((bRam000000000205a065 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15744);
    bRam000000000205a065 = 1;
    enemy = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,enemy);
  }
  UnityEngine_Debug__Log(_StringLiteral_15744,(MethodInfo *)0x0);
  return;
}



// ===== AttackEnemyState$$Attack  @ VA 0xE20A44 (file offset 0xE1CA44)
// il2cpp signature: void AttackEnemyState__Attack (AttackEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AttackEnemyState__Attack(AttackEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  Il2CppObject *__this_00;
  Il2CppObject *pIVar1;
  UnityEngine_Animator_o *__this_01;
  UnityEngine_GameObject_o *sourceObject;
  System_Action_o *action;
  long lVar2;
  void *pvVar3;
  undefined8 *puVar4;
  Il2CppClass *__this_02;
  UnityEngine_MonoBehaviour_o *monoBehaviour;
  
  if ((bRam000000000205a066 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_AttackEnemyState_<>c__DisplayClass8_0_<Attack>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&AttackEnemyState_<>c__DisplayClass8_0_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6314);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3235);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8081);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5100);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5015);
    bRam000000000205a066 = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_AttackEnemyState_<>c__DisplayClass8_0_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  if (__this_00 != (Il2CppObject *)0x0) {
    __this_00[1].klass = (Il2CppClass *)__this;
    __this_00[1].monitor = enemy;
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[3].monitor != (void *)0x0)) &&
       (lVar2 = *(long *)((long)pIVar1[3].monitor + 0x18), lVar2 != 0)) {
      pvVar3 = __this_00[1].monitor;
      if (*(char *)(lVar2 + 0xb0) == '\0') {
        if ((pvVar3 == (void *)0x0) ||
           (__this_01 = *(UnityEngine_Animator_o **)((long)pvVar3 + 0x60),
           __this_01 == (UnityEngine_Animator_o *)0x0)) goto LAB_00e20c2c;
        puVar4 = (undefined8 *)&StringLiteral_6314;
      }
      else {
        if ((pvVar3 == (void *)0x0) ||
           (__this_01 = *(UnityEngine_Animator_o **)((long)pvVar3 + 0x60),
           __this_01 == (UnityEngine_Animator_o *)0x0)) goto LAB_00e20c2c;
        puVar4 = (undefined8 *)&StringLiteral_5015;
      }
      UnityEngine_Animator__SetBool(__this_01,(System_String_o *)*puVar4,true,(MethodInfo *)0x0);
      pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[7].klass != (Il2CppClass *)0x0)) {
        SoundManager__Play((SoundManager_o *)pIVar1[7].klass,_StringLiteral_5100,(MethodInfo *)0x0);
        pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if (pIVar1 != (Il2CppObject *)0x0) {
          __this_02 = pIVar1[5].klass;
          sourceObject = UnityEngine_GameObject__FindWithTag(_StringLiteral_3235,(MethodInfo *)0x0);
          if (__this_02 != (Il2CppClass *)0x0) {
            AudioManager__Play((AudioManager_o *)__this_02,_StringLiteral_8081,sourceObject,false,
                               (MethodInfo *)0x0);
            monoBehaviour = (UnityEngine_MonoBehaviour_o *)__this_00[1].monitor;
            action = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
            System_Action___ctor();
            MonoBehaviourExtention__Invoke(monoBehaviour,action,0.9,(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
LAB_00e20c2c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== AttackEnemyState.<>c__DisplayClass8_0$$.ctor  @ VA 0xE20C30 (file offset 0xE1CC30)
// il2cpp signature: void AttackEnemyState___c__DisplayClass8_0___ctor (AttackEnemyState___c__DisplayClass8_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AttackEnemyState_<>c__DisplayClass8_0___ctor
               (AttackEnemyState___c__DisplayClass8_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== AttackEnemyState$$AfterAttack  @ VA 0xE20C38 (file offset 0xE1CC38)
// il2cpp signature: void AttackEnemyState__AfterAttack (AttackEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AttackEnemyState__AfterAttack(AttackEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_Animator_o *pUVar2;
  MethodInfo *method_00;
  PatrolEnemyState_o *newState;
  MethodInfo *method_01;
  StateMachine_Enemy__o *__this_00;
  EventManager_o *__this_01;
  
  if ((bRam000000000205a067 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6314);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5015);
    bRam000000000205a067 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    if (*(char *)&pIVar1[2].klass == '\0') {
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
      __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
      }
      if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_01 != (EventManager_o *)0x0)) {
        EventManager__SendEvent
                  (__this_01,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x58),
                   (MethodInfo *)0x0);
        return;
      }
    }
    else {
      pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar1 != (Il2CppObject *)0x0) &&
         ((PlayerManager_o *)pIVar1[3].monitor != (PlayerManager_o *)0x0)) {
        method_01 = (MethodInfo *)0x0;
        PlayerManager__Create((PlayerManager_o *)pIVar1[3].monitor,8,0,true,(MethodInfo *)0x0);
        if (enemy != (Enemy_o *)0x0) {
          Enemy__SetAgentActive(enemy,true,method_01);
          pUVar2 = (enemy->fields).animator;
          (enemy->fields)._ShelterWithPlayer_k__BackingField = (Shelter_o *)0x0;
          if (pUVar2 != (UnityEngine_Animator_o *)0x0) {
            UnityEngine_Animator__SetBool(pUVar2,_StringLiteral_6314,false,(MethodInfo *)0x0);
            pUVar2 = (enemy->fields).animator;
            if (pUVar2 != (UnityEngine_Animator_o *)0x0) {
              UnityEngine_Animator__SetBool(pUVar2,_StringLiteral_5015,false,(MethodInfo *)0x0);
              __this_00 = (enemy->fields)._StateMachine_k__BackingField;
              newState = PatrolEnemyState__get_Instanse(method_00);
              if (__this_00 != (StateMachine_Enemy__o *)0x0) {
                StateMachine<__Il2CppFullySharedGenericType>__ChangeState
                          ((StateMachine_T__o *)__this_00,(State_T__o *)newState,
                           _Method_StateMachine<Enemy>_ChangeState__);
                return;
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



// ===== AttackEnemyState.<StartVibration>d__10$$.ctor  @ VA 0xE20E04 (file offset 0xE1CE04)
// il2cpp signature: void AttackEnemyState__StartVibration_d__10___ctor (AttackEnemyState__StartVibration_d__10_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AttackEnemyState_<StartVibration>d__10___ctor
               (AttackEnemyState__StartVibration_d__10_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== AttackEnemyState.<>c__DisplayClass6_0$$<UpdateState>b__0  @ VA 0xE20E2C (file offset 0xE1CE2C)
// il2cpp signature: void AttackEnemyState___c__DisplayClass6_0___UpdateState_b__0 (AttackEnemyState___c__DisplayClass6_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AttackEnemyState_<>c__DisplayClass6_0__<UpdateState>b__0
               (AttackEnemyState___c__DisplayClass6_0_o *__this,MethodInfo *method)

{
  MethodInfo *in_x2;
  AttackEnemyState_o *__this_00;
  
  __this_00 = (__this->fields).__4__this;
  if (__this_00 != (AttackEnemyState_o *)0x0) {
    AttackEnemyState__Attack(__this_00,(__this->fields).enemy,in_x2);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== AttackEnemyState.<>c__DisplayClass8_0$$<Attack>b__0  @ VA 0xE20E48 (file offset 0xE1CE48)
// il2cpp signature: void AttackEnemyState___c__DisplayClass8_0___Attack_b__0 (AttackEnemyState___c__DisplayClass8_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AttackEnemyState_<>c__DisplayClass8_0__<Attack>b__0
               (AttackEnemyState___c__DisplayClass8_0_o *__this,MethodInfo *method)

{
  MethodInfo *in_x2;
  
  if ((__this->fields).__4__this != (AttackEnemyState_o *)0x0) {
    AttackEnemyState__AfterAttack((AttackEnemyState_o *)__this,(__this->fields).enemy,in_x2);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== AttackEnemyState.<StartVibration>d__10$$System.IDisposable.Dispose  @ VA 0xE20E60 (file offset 0xE1CE60)
// il2cpp signature: void AttackEnemyState__StartVibration_d__10__System_IDisposable_Dispose (AttackEnemyState__StartVibration_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AttackEnemyState_<StartVibration>d__10__System_IDisposable_Dispose
               (AttackEnemyState__StartVibration_d__10_o *__this,MethodInfo *method)

{
  return;
}



// ===== AttackEnemyState.<StartVibration>d__10$$MoveNext  @ VA 0xE20E64 (file offset 0xE1CE64)
// il2cpp signature: bool AttackEnemyState__StartVibration_d__10__MoveNext (AttackEnemyState__StartVibration_d__10_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool AttackEnemyState_<StartVibration>d__10__MoveNext
               (AttackEnemyState__StartVibration_d__10_o *__this,MethodInfo *method)

{
  int iVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  UnityEngine_WaitForSeconds_o *__this_01;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo_F25B98 *in_x4;
  long lVar2;
  EventManager_o *__this_02;
  System_String_o *eventName;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  
  if ((bRam000000000205a069 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<HapticVibration>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddd38);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a069 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    iVar1 = (__this->fields)._index_5__2 + -1;
    (__this->fields)._index_5__2 = iVar1;
    if (iVar1 < 1) {
      return false;
    }
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    (__this->fields)._index_5__2 = 5;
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
  __this_02 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar2 != 0) {
    eventName = *(System_String_o **)(lVar2 + 0xf8);
    __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                il2cpp_codegen_object_new(_DAT_01eddd38);
    Events_EventsParams_Game_HapticVibration___ctor
              ((Events_EventsParams_Game_HapticVibration_o *)__this_00,3,0.0,(MethodInfo *)0x0);
    if (__this_02 != (EventManager_o *)0x0) {
      eventParam.monitor = _Method_EventManager_SendEvent<HapticVibration>__;
      eventParam.klass = __this_00;
      EventManager__SendEvent<__Il2CppFullySharedGenericType>(__this_02,eventName,eventParam,in_x4);
      __this_01 = (UnityEngine_WaitForSeconds_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(__this_01,0.24,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_01;
      (__this->fields).__1__state = 1;
      return true;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== AttackEnemyState.<StartVibration>d__10$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE21018 (file offset 0xE1D018)
// il2cpp signature: Il2CppObject* AttackEnemyState__StartVibration_d__10__System_Collections_Generic_IEnumerator_System_Object__get_Current (AttackEnemyState__StartVibration_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
AttackEnemyState_<StartVibration>d__10__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (AttackEnemyState__StartVibration_d__10_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== AttackEnemyState.<StartVibration>d__10$$System.Collections.IEnumerator.Reset  @ VA 0xE21020 (file offset 0xE1D020)
// il2cpp signature: void AttackEnemyState__StartVibration_d__10__System_Collections_IEnumerator_Reset (AttackEnemyState__StartVibration_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AttackEnemyState_<StartVibration>d__10__System_Collections_IEnumerator_Reset
               (AttackEnemyState__StartVibration_d__10_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_AttackEnemyState_<StartVibration>d__10_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== AttackEnemyState.<StartVibration>d__10$$System.Collections.IEnumerator.get_Current  @ VA 0xE21058 (file offset 0xE1D058)
// il2cpp signature: Il2CppObject* AttackEnemyState__StartVibration_d__10__System_Collections_IEnumerator_get_Current (AttackEnemyState__StartVibration_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
AttackEnemyState_<StartVibration>d__10__System_Collections_IEnumerator_get_Current
          (AttackEnemyState__StartVibration_d__10_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


