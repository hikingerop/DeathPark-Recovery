// Ghidra 11.4.2 decompilation of IL2CPP class ShelterAttackEnemyState from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ShelterAttackEnemyState$$get_Instanse  @ VA 0xE21E2C (file offset 0xE1DE2C)
// il2cpp signature: ShelterAttackEnemyState_o* ShelterAttackEnemyState__get_Instanse (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

ShelterAttackEnemyState_o * ShelterAttackEnemyState__get_Instanse(MethodInfo *method)

{
  ShelterAttackEnemyState_o *pSVar1;
  undefined1 auVar2 [16];
  
  if ((bRam000000000205a08d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&ShelterAttackEnemyState_TypeInfo);
    bRam000000000205a08d = 1;
  }
  pSVar1 = (ShelterAttackEnemyState_o *)**(undefined8 **)(_ShelterAttackEnemyState_TypeInfo + 0xb8);
  if (pSVar1 == (ShelterAttackEnemyState_o *)0x0) {
    auVar2 = il2cpp_codegen_object_new();
    ShelterAttackEnemyState___ctor(auVar2._0_8_,auVar2._8_8_);
    pSVar1 = (ShelterAttackEnemyState_o *)
             **(undefined8 **)(_ShelterAttackEnemyState_TypeInfo + 0xb8);
  }
  return pSVar1;
}



// ===== ShelterAttackEnemyState$$.ctor  @ VA 0xE2301C (file offset 0xE1F01C)
// il2cpp signature: void ShelterAttackEnemyState___ctor (ShelterAttackEnemyState_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ShelterAttackEnemyState___ctor(ShelterAttackEnemyState_o *__this,MethodInfo *method)

{
  if ((bRam000000000205a08c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&ShelterAttackEnemyState_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_State<Enemy>__ctor__);
    bRam000000000205a08c = 1;
  }
  State<__Il2CppFullySharedGenericType>___ctor((State_T__o *)__this,_Method_State<Enemy>__ctor__);
  if (**(long **)(_ShelterAttackEnemyState_TypeInfo + 0xb8) == 0) {
    **(long **)(_ShelterAttackEnemyState_TypeInfo + 0xb8) = (long)__this;
  }
  return;
}



// ===== ShelterAttackEnemyState$$EnterState  @ VA 0xE23098 (file offset 0xE1F098)
// il2cpp signature: void ShelterAttackEnemyState__EnterState (ShelterAttackEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ShelterAttackEnemyState__EnterState
               (ShelterAttackEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  Enemy_o *extraout_x1;
  
  if ((bRam000000000205a08e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15734);
    bRam000000000205a08e = 1;
    enemy = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,enemy);
  }
  UnityEngine_Debug__Log(_StringLiteral_15734,(MethodInfo *)0x0);
  (__this->fields)._isUsed = false;
  return;
}



// ===== ShelterAttackEnemyState$$UpdateState  @ VA 0xE2310C (file offset 0xE1F10C)
// il2cpp signature: void ShelterAttackEnemyState__UpdateState (ShelterAttackEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ShelterAttackEnemyState__UpdateState
               (ShelterAttackEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  AnimatorClownSpeedController_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  
  if ((__this->fields)._isUsed != false) {
    return;
  }
  (__this->fields)._isUsed = true;
  if (enemy != (Enemy_o *)0x0) {
    Enemy__SetAgentActive(enemy,false,method);
    __this_00 = (enemy->fields)._animatorSpeedController;
    if (__this_00 != (AnimatorClownSpeedController_o *)0x0) {
      method_00 = (MethodInfo *)0x0;
      UnityEngine_Behaviour__set_enabled
                ((UnityEngine_Behaviour_o *)__this_00,false,(MethodInfo *)0x0);
      routine = ShelterAttackEnemyState__StartDeathCoroutine(__this,enemy,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)enemy,routine,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ShelterAttackEnemyState$$StartDeathCoroutine  @ VA 0xE23184 (file offset 0xE1F184)
// il2cpp signature: System_Collections_IEnumerator_o* ShelterAttackEnemyState__StartDeathCoroutine (ShelterAttackEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
ShelterAttackEnemyState__StartDeathCoroutine
          (ShelterAttackEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a090 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&ShelterAttackEnemyState_<StartDeathCoroutine>d__8_TypeInfo);
    bRam000000000205a090 = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_ShelterAttackEnemyState_<StartDeathCoroutine>d__8_TypeInfo)
  ;
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  __this_00[2].monitor = enemy;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== ShelterAttackEnemyState$$ExitState  @ VA 0xE231F0 (file offset 0xE1F1F0)
// il2cpp signature: void ShelterAttackEnemyState__ExitState (ShelterAttackEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ShelterAttackEnemyState__ExitState
               (ShelterAttackEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  AnimatorClownSpeedController_o *__this_00;
  
  if ((bRam000000000205a08f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15746);
    bRam000000000205a08f = 1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Debug__Log(_StringLiteral_15746,(MethodInfo *)0x0);
  if (enemy != (Enemy_o *)0x0) {
    (enemy->fields)._ShelterWithPlayer_k__BackingField = (Shelter_o *)0x0;
    Enemy__SetAgentActive(enemy,true,method);
    __this_00 = (enemy->fields)._animatorSpeedController;
    if (__this_00 != (AnimatorClownSpeedController_o *)0x0) {
      UnityEngine_Behaviour__set_enabled
                ((UnityEngine_Behaviour_o *)__this_00,true,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ShelterAttackEnemyState.<StartDeathCoroutine>d__8$$.ctor  @ VA 0xE23288 (file offset 0xE1F288)
// il2cpp signature: void ShelterAttackEnemyState__StartDeathCoroutine_d__8___ctor (ShelterAttackEnemyState__StartDeathCoroutine_d__8_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ShelterAttackEnemyState_<StartDeathCoroutine>d__8___ctor
               (ShelterAttackEnemyState__StartDeathCoroutine_d__8_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== ShelterAttackEnemyState$$KillPlayer  @ VA 0xE232B0 (file offset 0xE1F2B0)
// il2cpp signature: bool ShelterAttackEnemyState__KillPlayer (ShelterAttackEnemyState_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool ShelterAttackEnemyState__KillPlayer(ShelterAttackEnemyState_o *__this,MethodInfo *method)

{
  int32_t iVar1;
  
  iVar1 = UnityEngine_Random__Range(1,0xb,(MethodInfo *)0x0);
  return iVar1 < 8;
}



// ===== ShelterAttackEnemyState$$Attack  @ VA 0xE232D4 (file offset 0xE1F2D4)
// il2cpp signature: void ShelterAttackEnemyState__Attack (ShelterAttackEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ShelterAttackEnemyState__Attack
               (ShelterAttackEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  int iVar1;
  Il2CppObject *__this_00;
  UnityEngine_Animator_o *pUVar2;
  Il2CppObject *pIVar3;
  UnityEngine_GameObject_o *pUVar4;
  System_Action_o *action;
  Shelter_o *pSVar5;
  Il2CppClass *pIVar6;
  UnityEngine_MonoBehaviour_o *monoBehaviour;
  float time;
  
  if ((bRam000000000205a091 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_ShelterAttackEnemyState_<>c__DisplayClass10_0_<Attack>b__0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_ShelterAttackEnemyState_<>c__DisplayClass10_0_<Attack>b__1__);
    il2cpp_codegen_initialize_runtime_metadata
              (&ShelterAttackEnemyState_<>c__DisplayClass10_0_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6245);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6314);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3235);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8081);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5100);
    bRam000000000205a091 = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_ShelterAttackEnemyState_<>c__DisplayClass10_0_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  if (__this_00 != (Il2CppObject *)0x0) {
    __this_00[1].klass = (Il2CppClass *)__this;
    __this_00[1].monitor = enemy;
    if ((enemy != (Enemy_o *)0x0) &&
       (pSVar5 = (enemy->fields)._ShelterWithPlayer_k__BackingField, pSVar5 != (Shelter_o *)0x0)) {
      iVar1 = (pSVar5->fields).type;
      if (iVar1 == 1) {
        pUVar2 = (enemy->fields).animator;
        if (pUVar2 != (UnityEngine_Animator_o *)0x0) {
          UnityEngine_Animator__set_speed(pUVar2,2.0,(MethodInfo *)0x0);
          if ((__this_00[1].monitor != (void *)0x0) &&
             (pUVar2 = *(UnityEngine_Animator_o **)((long)__this_00[1].monitor + 0x60),
             pUVar2 != (UnityEngine_Animator_o *)0x0)) {
            UnityEngine_Animator__SetBool(pUVar2,_StringLiteral_6245,true,(MethodInfo *)0x0);
            pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if ((pIVar3 != (Il2CppObject *)0x0) && (pIVar3[7].klass != (Il2CppClass *)0x0)) {
              SoundManager__Play((SoundManager_o *)pIVar3[7].klass,_StringLiteral_5100,
                                 (MethodInfo *)0x0);
              pIVar3 = Singleton<object>__get_Instance
                                 (_Method_Singleton<GameManager>_get_Instance__);
              if (pIVar3 != (Il2CppObject *)0x0) {
                pIVar6 = pIVar3[5].klass;
                pUVar4 = UnityEngine_GameObject__FindWithTag(_StringLiteral_3235,(MethodInfo *)0x0);
                if (pIVar6 != (Il2CppClass *)0x0) {
                  AudioManager__Play((AudioManager_o *)pIVar6,_StringLiteral_8081,pUVar4,false,
                                     (MethodInfo *)0x0);
                  monoBehaviour = (UnityEngine_MonoBehaviour_o *)__this_00[1].monitor;
                  action = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                  System_Action___ctor();
                  time = 0.75;
                  goto LAB_00e2358c;
                }
              }
            }
          }
        }
      }
      else {
        if (iVar1 != 0) {
          return;
        }
        pUVar2 = (enemy->fields).animator;
        if (pUVar2 != (UnityEngine_Animator_o *)0x0) {
          UnityEngine_Animator__set_speed(pUVar2,1.5,(MethodInfo *)0x0);
          if ((__this_00[1].monitor != (void *)0x0) &&
             (pUVar2 = *(UnityEngine_Animator_o **)((long)__this_00[1].monitor + 0x60),
             pUVar2 != (UnityEngine_Animator_o *)0x0)) {
            UnityEngine_Animator__SetBool(pUVar2,_StringLiteral_6314,true,(MethodInfo *)0x0);
            pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if ((pIVar3 != (Il2CppObject *)0x0) && (pIVar3[7].klass != (Il2CppClass *)0x0)) {
              SoundManager__Play((SoundManager_o *)pIVar3[7].klass,_StringLiteral_5100,
                                 (MethodInfo *)0x0);
              pIVar3 = Singleton<object>__get_Instance
                                 (_Method_Singleton<GameManager>_get_Instance__);
              if (pIVar3 != (Il2CppObject *)0x0) {
                pIVar6 = pIVar3[5].klass;
                pUVar4 = UnityEngine_GameObject__FindWithTag(_StringLiteral_3235,(MethodInfo *)0x0);
                if (pIVar6 != (Il2CppClass *)0x0) {
                  AudioManager__Play((AudioManager_o *)pIVar6,_StringLiteral_8081,pUVar4,false,
                                     (MethodInfo *)0x0);
                  monoBehaviour = (UnityEngine_MonoBehaviour_o *)__this_00[1].monitor;
                  action = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                  System_Action___ctor();
                  time = 0.9;
LAB_00e2358c:
                  MonoBehaviourExtention__Invoke(monoBehaviour,action,time,(MethodInfo *)0x0);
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



// ===== ShelterAttackEnemyState.<>c__DisplayClass10_0$$.ctor  @ VA 0xE235BC (file offset 0xE1F5BC)
// il2cpp signature: void ShelterAttackEnemyState___c__DisplayClass10_0___ctor (ShelterAttackEnemyState___c__DisplayClass10_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ShelterAttackEnemyState_<>c__DisplayClass10_0___ctor
               (ShelterAttackEnemyState___c__DisplayClass10_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== ShelterAttackEnemyState$$AfterAttack  @ VA 0xE235C4 (file offset 0xE1F5C4)
// il2cpp signature: void ShelterAttackEnemyState__AfterAttack (ShelterAttackEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ShelterAttackEnemyState__AfterAttack
               (ShelterAttackEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  Player_o *__this_00;
  UnityEngine_Animator_o *pUVar2;
  MethodInfo *method_00;
  PatrolEnemyState_o *newState;
  StateMachine_Enemy__o *__this_01;
  EventManager_o *__this_02;
  
  if ((bRam000000000205a092 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6245);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6314);
    bRam000000000205a092 = 1;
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
      __this_02 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
      }
      if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_02 != (EventManager_o *)0x0)) {
        EventManager__SendEvent
                  (__this_02,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x58),
                   (MethodInfo *)0x0);
        return;
      }
    }
    else {
      pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[3].monitor != (void *)0x0)) &&
         (__this_00 = *(Player_o **)((long)pIVar1[3].monitor + 0x18), __this_00 != (Player_o *)0x0))
      {
        Player__Unhide(__this_00,(MethodInfo *)0x0);
        pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if (((pIVar1 != (Il2CppObject *)0x0) &&
            ((PlayerManager_o *)pIVar1[3].monitor != (PlayerManager_o *)0x0)) &&
           ((PlayerManager__Create((PlayerManager_o *)pIVar1[3].monitor,8,0,true,(MethodInfo *)0x0),
            enemy != (Enemy_o *)0x0 &&
            (pUVar2 = (enemy->fields).animator, pUVar2 != (UnityEngine_Animator_o *)0x0)))) {
          UnityEngine_Animator__SetBool(pUVar2,_StringLiteral_6314,false,(MethodInfo *)0x0);
          pUVar2 = (enemy->fields).animator;
          if (pUVar2 != (UnityEngine_Animator_o *)0x0) {
            UnityEngine_Animator__SetBool(pUVar2,_StringLiteral_6245,false,(MethodInfo *)0x0);
            __this_01 = (enemy->fields)._StateMachine_k__BackingField;
            newState = PatrolEnemyState__get_Instanse(method_00);
            if (__this_01 != (StateMachine_Enemy__o *)0x0) {
              StateMachine<__Il2CppFullySharedGenericType>__ChangeState
                        ((StateMachine_T__o *)__this_01,(State_T__o *)newState,
                         _Method_StateMachine<Enemy>_ChangeState__);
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



// ===== ShelterAttackEnemyState.<>c__DisplayClass10_0$$<Attack>b__0  @ VA 0xE237A4 (file offset 0xE1F7A4)
// il2cpp signature: void ShelterAttackEnemyState___c__DisplayClass10_0___Attack_b__0 (ShelterAttackEnemyState___c__DisplayClass10_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ShelterAttackEnemyState_<>c__DisplayClass10_0__<Attack>b__0
               (ShelterAttackEnemyState___c__DisplayClass10_0_o *__this,MethodInfo *method)

{
  MethodInfo *in_x2;
  
  if ((__this->fields).__4__this != (ShelterAttackEnemyState_o *)0x0) {
    ShelterAttackEnemyState__AfterAttack
              ((ShelterAttackEnemyState_o *)__this,(__this->fields).enemy,in_x2);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ShelterAttackEnemyState.<>c__DisplayClass10_0$$<Attack>b__1  @ VA 0xE237BC (file offset 0xE1F7BC)
// il2cpp signature: void ShelterAttackEnemyState___c__DisplayClass10_0___Attack_b__1 (ShelterAttackEnemyState___c__DisplayClass10_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ShelterAttackEnemyState_<>c__DisplayClass10_0__<Attack>b__1
               (ShelterAttackEnemyState___c__DisplayClass10_0_o *__this,MethodInfo *method)

{
  MethodInfo *in_x2;
  
  if ((__this->fields).__4__this != (ShelterAttackEnemyState_o *)0x0) {
    ShelterAttackEnemyState__AfterAttack
              ((ShelterAttackEnemyState_o *)__this,(__this->fields).enemy,in_x2);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ShelterAttackEnemyState.<>c__DisplayClass8_0$$.ctor  @ VA 0xE237D4 (file offset 0xE1F7D4)
// il2cpp signature: void ShelterAttackEnemyState___c__DisplayClass8_0___ctor (ShelterAttackEnemyState___c__DisplayClass8_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ShelterAttackEnemyState_<>c__DisplayClass8_0___ctor
               (ShelterAttackEnemyState___c__DisplayClass8_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== ShelterAttackEnemyState.<>c__DisplayClass8_0$$<StartDeathCoroutine>b__0  @ VA 0xE237DC (file offset 0xE1F7DC)
// il2cpp signature: void ShelterAttackEnemyState___c__DisplayClass8_0___StartDeathCoroutine_b__0 (ShelterAttackEnemyState___c__DisplayClass8_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ShelterAttackEnemyState_<>c__DisplayClass8_0__<StartDeathCoroutine>b__0
               (ShelterAttackEnemyState___c__DisplayClass8_0_o *__this,MethodInfo *method)

{
  MethodInfo *in_x2;
  ShelterAttackEnemyState_o *__this_00;
  
  __this_00 = (__this->fields).__4__this;
  if (__this_00 != (ShelterAttackEnemyState_o *)0x0) {
    ShelterAttackEnemyState__Attack(__this_00,(__this->fields).enemy,in_x2);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ShelterAttackEnemyState.<StartDeathCoroutine>d__8$$System.IDisposable.Dispose  @ VA 0xE237F8 (file offset 0xE1F7F8)
// il2cpp signature: void ShelterAttackEnemyState__StartDeathCoroutine_d__8__System_IDisposable_Dispose (ShelterAttackEnemyState__StartDeathCoroutine_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ShelterAttackEnemyState_<StartDeathCoroutine>d__8__System_IDisposable_Dispose
               (ShelterAttackEnemyState__StartDeathCoroutine_d__8_o *__this,MethodInfo *method)

{
  return;
}



// ===== ShelterAttackEnemyState.<StartDeathCoroutine>d__8$$MoveNext  @ VA 0xE237FC (file offset 0xE1F7FC)
// il2cpp signature: bool ShelterAttackEnemyState__StartDeathCoroutine_d__8__MoveNext (ShelterAttackEnemyState__StartDeathCoroutine_d__8_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool ShelterAttackEnemyState_<StartDeathCoroutine>d__8__MoveNext
               (ShelterAttackEnemyState__StartDeathCoroutine_d__8_o *__this,MethodInfo *method)

{
  int iVar1;
  uint uVar2;
  UnityEngine_Animator_o *pUVar3;
  UnityEngine_WaitForSeconds_o *pUVar4;
  System_Action_o *action;
  Shelter_o *pSVar5;
  UnityEngine_Camera_o *__this_00;
  UnityEngine_Transform_o *pUVar6;
  UnityEngine_GameObject_o *__this_01;
  PatrolEnemyState_o *newState;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  int32_t iVar7;
  ShelterAttackEnemyState___c__DisplayClass8_0_o *pSVar8;
  Enemy_o *pEVar9;
  bool bVar10;
  StateMachine_Enemy__o *__this_02;
  UnityEngine_Vector3_o UVar11;
  UnityEngine_Vector3_o UVar12;
  
  if ((bRam000000000205a093 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_ShelterAttackEnemyState_<>c__DisplayClass8_0_<StartDeathCoroutine>b__0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&ShelterAttackEnemyState_<>c__DisplayClass8_0_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6242);
    bRam000000000205a093 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 < 2) {
    if (iVar1 == 0) {
      (__this->fields).__1__state = -1;
      pSVar8 = (ShelterAttackEnemyState___c__DisplayClass8_0_o *)
               il2cpp_codegen_object_new
                         (_ShelterAttackEnemyState_<>c__DisplayClass8_0_TypeInfo,method);
      System_Object___ctor((Il2CppObject *)pSVar8,(MethodInfo *)0x0);
      (__this->fields).__8__1 = pSVar8;
      if (pSVar8 != (ShelterAttackEnemyState___c__DisplayClass8_0_o *)0x0) {
        pEVar9 = (__this->fields).enemy;
        (pSVar8->fields).__4__this = (__this->fields).__4__this;
        (pSVar8->fields).enemy = pEVar9;
        if (pEVar9 != (Enemy_o *)0x0) {
          pSVar5 = (pEVar9->fields)._ShelterWithPlayer_k__BackingField;
          (__this->fields)._shelter_5__2 = pSVar5;
          if (pSVar5 != (Shelter_o *)0x0) {
            Shelter__SetActiveHideButton(pSVar5,false,(MethodInfo *)0x0);
            pSVar8 = (__this->fields).__8__1;
            if (((pSVar8 != (ShelterAttackEnemyState___c__DisplayClass8_0_o *)0x0) &&
                (pEVar9 = (pSVar8->fields).enemy, pEVar9 != (Enemy_o *)0x0)) &&
               (pUVar3 = (pEVar9->fields).animator, pUVar3 != (UnityEngine_Animator_o *)0x0)) {
              UnityEngine_Animator__SetBool(pUVar3,_StringLiteral_6242,true,(MethodInfo *)0x0);
              pUVar4 = (UnityEngine_WaitForSeconds_o *)
                       il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
              UnityEngine_WaitForSeconds___ctor(pUVar4,2.0,(MethodInfo *)0x0);
              (__this->fields).__2__current = (Il2CppObject *)pUVar4;
              (__this->fields).__1__state = 1;
              return true;
            }
          }
        }
      }
      goto LAB_00e23ba0;
    }
    if (iVar1 != 1) {
      return false;
    }
    pSVar8 = (__this->fields).__8__1;
    (__this->fields).__1__state = -1;
    if (((pSVar8 == (ShelterAttackEnemyState___c__DisplayClass8_0_o *)0x0) ||
        (pEVar9 = (pSVar8->fields).enemy, pEVar9 == (Enemy_o *)0x0)) ||
       (pUVar3 = (pEVar9->fields).animator, pUVar3 == (UnityEngine_Animator_o *)0x0))
    goto LAB_00e23ba0;
    UnityEngine_Animator__SetBool(pUVar3,_StringLiteral_6242,false,(MethodInfo *)0x0);
    pUVar4 = (UnityEngine_WaitForSeconds_o *)
             il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
    UnityEngine_WaitForSeconds___ctor(pUVar4,2.0,(MethodInfo *)0x0);
    iVar7 = 2;
    (__this->fields).__2__current = (Il2CppObject *)pUVar4;
LAB_00e23b2c:
    (__this->fields).__1__state = iVar7;
    bVar10 = true;
  }
  else {
    if (iVar1 == 2) {
      (__this->fields).__1__state = -1;
      if ((__this->fields).__4__this == (ShelterAttackEnemyState_o *)0x0) goto LAB_00e23ba0;
      uVar2 = UnityEngine_Random__Range(1,0xb,(MethodInfo *)0x0);
      if ((int)uVar2 < 8) {
        pSVar5 = (__this->fields)._shelter_5__2;
        if (((pSVar5 == (Shelter_o *)0x0) ||
            (__this_00 = (pSVar5->fields).camShelter, __this_00 == (UnityEngine_Camera_o *)0x0)) ||
           (pUVar6 = UnityEngine_Component__get_transform
                               ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
           pUVar6 == (UnityEngine_Transform_o *)0x0)) goto LAB_00e23ba0;
        UVar11 = UnityEngine_Transform__get_position(pUVar6,(MethodInfo *)0x0);
        pSVar8 = (__this->fields).__8__1;
        if ((pSVar8 == (ShelterAttackEnemyState___c__DisplayClass8_0_o *)0x0) ||
           (pEVar9 = (pSVar8->fields).enemy, pEVar9 == (Enemy_o *)0x0)) goto LAB_00e23ba0;
        UVar12 = Enemy__get_Position(pEVar9,method_00);
        UVar11.fields.y = UVar12.fields.y;
        pSVar8 = (__this->fields).__8__1;
        if ((pSVar8 == (ShelterAttackEnemyState___c__DisplayClass8_0_o *)0x0) ||
           ((pEVar9 = (pSVar8->fields).enemy, pEVar9 == (Enemy_o *)0x0 ||
            (pUVar6 = UnityEngine_Component__get_transform
                                ((UnityEngine_Component_o *)pEVar9,(MethodInfo *)0x0),
            pUVar6 == (UnityEngine_Transform_o *)0x0)))) goto LAB_00e23ba0;
        UnityEngine_Transform__LookAt(pUVar6,UVar11,(MethodInfo *)0x0);
        pSVar5 = (__this->fields)._shelter_5__2;
        if ((pSVar5 == (Shelter_o *)0x0) ||
           (__this_01 = (pSVar5->fields).hud, __this_01 == (UnityEngine_GameObject_o *)0x0))
        goto LAB_00e23ba0;
        UnityEngine_GameObject__SetActive(__this_01,false,(MethodInfo *)0x0);
        pSVar8 = (__this->fields).__8__1;
        if ((pSVar8 == (ShelterAttackEnemyState___c__DisplayClass8_0_o *)0x0) ||
           (pSVar5 = (__this->fields)._shelter_5__2, pSVar5 == (Shelter_o *)0x0)) goto LAB_00e23ba0;
        Shelter__RotateOnClown(pSVar5,(pSVar8->fields).enemy,0.1,(MethodInfo *)0x0);
        pUVar4 = (UnityEngine_WaitForSeconds_o *)
                 il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
        UnityEngine_WaitForSeconds___ctor(pUVar4,0.1,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)pUVar4;
        iVar7 = 3;
        goto LAB_00e23b2c;
      }
      pSVar8 = (__this->fields).__8__1;
      if ((pSVar8 == (ShelterAttackEnemyState___c__DisplayClass8_0_o *)0x0) ||
         (pEVar9 = (pSVar8->fields).enemy, pEVar9 == (Enemy_o *)0x0)) goto LAB_00e23ba0;
      __this_02 = (pEVar9->fields)._StateMachine_k__BackingField;
      newState = PatrolEnemyState__get_Instanse((MethodInfo *)(ulong)uVar2);
      if (__this_02 == (StateMachine_Enemy__o *)0x0) goto LAB_00e23ba0;
      StateMachine<__Il2CppFullySharedGenericType>__ChangeState
                ((StateMachine_T__o *)__this_02,(State_T__o *)newState,
                 _Method_StateMachine<Enemy>_ChangeState__);
    }
    else {
      if (iVar1 != 3) {
        return false;
      }
      pSVar5 = (__this->fields)._shelter_5__2;
      (__this->fields).__1__state = -1;
      if (pSVar5 == (Shelter_o *)0x0) goto LAB_00e23ba0;
      Shelter__OpenDoor(pSVar5,0.1,(MethodInfo *)0x0);
      pSVar8 = (__this->fields).__8__1;
      if (pSVar8 == (ShelterAttackEnemyState___c__DisplayClass8_0_o *)0x0) goto LAB_00e23ba0;
      pEVar9 = (pSVar8->fields).enemy;
      action = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
      System_Action___ctor();
      MonoBehaviourExtention__Invoke
                ((UnityEngine_MonoBehaviour_o *)pEVar9,action,0.1,(MethodInfo *)0x0);
    }
    pSVar5 = (__this->fields)._shelter_5__2;
    if (pSVar5 == (Shelter_o *)0x0) {
LAB_00e23ba0:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    Shelter__SetActiveHideButton(pSVar5,true,(MethodInfo *)0x0);
    bVar10 = false;
  }
  return bVar10;
}



// ===== ShelterAttackEnemyState.<StartDeathCoroutine>d__8$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE23BA4 (file offset 0xE1FBA4)
// il2cpp signature: Il2CppObject* ShelterAttackEnemyState__StartDeathCoroutine_d__8__System_Collections_Generic_IEnumerator_System_Object__get_Current (ShelterAttackEnemyState__StartDeathCoroutine_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
ShelterAttackEnemyState_<StartDeathCoroutine>d__8__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (ShelterAttackEnemyState__StartDeathCoroutine_d__8_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== ShelterAttackEnemyState.<StartDeathCoroutine>d__8$$System.Collections.IEnumerator.Reset  @ VA 0xE23BAC (file offset 0xE1FBAC)
// il2cpp signature: void ShelterAttackEnemyState__StartDeathCoroutine_d__8__System_Collections_IEnumerator_Reset (ShelterAttackEnemyState__StartDeathCoroutine_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ShelterAttackEnemyState_<StartDeathCoroutine>d__8__System_Collections_IEnumerator_Reset
               (ShelterAttackEnemyState__StartDeathCoroutine_d__8_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_ShelterAttackEnemyState_<StartDeathCoroutine>d__8_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== ShelterAttackEnemyState.<StartDeathCoroutine>d__8$$System.Collections.IEnumerator.get_Current  @ VA 0xE23BE4 (file offset 0xE1FBE4)
// il2cpp signature: Il2CppObject* ShelterAttackEnemyState__StartDeathCoroutine_d__8__System_Collections_IEnumerator_get_Current (ShelterAttackEnemyState__StartDeathCoroutine_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
ShelterAttackEnemyState_<StartDeathCoroutine>d__8__System_Collections_IEnumerator_get_Current
          (ShelterAttackEnemyState__StartDeathCoroutine_d__8_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


