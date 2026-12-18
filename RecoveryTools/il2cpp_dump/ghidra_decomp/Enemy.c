// Ghidra 11.4.2 decompilation of IL2CPP class Enemy from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Enemy$$get_IsDestination  @ VA 0xE14478 (file offset 0xE10478)
// il2cpp signature: bool Enemy__get_IsDestination (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Enemy__get_IsDestination(Enemy_o *__this,MethodInfo *method)

{
  UnityEngine_AI_NavMeshAgent_o *pUVar1;
  MethodInfo *method_00;
  float fVar2;
  float fVar3;
  float fVar4;
  UnityEngine_Vector3_o UVar5;
  UnityEngine_Vector3_o UVar6;
  UnityEngine_Vector3_o UVar7;
  
  UVar5 = Enemy__get_Position(__this,method);
  UVar6 = Enemy__get_Position(__this,method_00);
  fVar3 = UVar6.fields.y;
  fVar2 = UVar6.fields.x;
  pUVar1 = (__this->fields)._agent;
  fVar4 = UVar6.fields.z;
  if (pUVar1 != (UnityEngine_AI_NavMeshAgent_o *)0x0) {
    UVar7 = UnityEngine_AI_NavMeshAgent__get_destination(pUVar1,(MethodInfo *)0x0);
    fVar4 = UVar7.fields.z;
    fVar3 = UVar7.fields.y;
    fVar2 = UVar7.fields.x;
    pUVar1 = (__this->fields)._agent;
    if (pUVar1 != (UnityEngine_AI_NavMeshAgent_o *)0x0) {
      UVar7 = UnityEngine_AI_NavMeshAgent__get_destination(pUVar1,(MethodInfo *)0x0);
      fVar2 = UVar5.fields.x - fVar2;
      fVar4 = UVar6.fields.z - UVar7.fields.z;
      return fVar2 * fVar2 + fVar4 * fVar4 < 9.9999994e-11;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(fVar2,fVar3,fVar4);
}



// ===== Enemy$$SetSpeed  @ VA 0xE1D8B8 (file offset 0xE198B8)
// il2cpp signature: void Enemy__SetSpeed (Enemy_o* __this, float speed, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy__SetSpeed(Enemy_o *__this,float speed,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_AI_NavMeshAgent_o *__this_00;
  MethodInfo *extraout_x1;
  UnityEngine_Object_o *x;
  
  if ((bRam000000000205a052 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a052 = 1;
    method = extraout_x1;
  }
  x = (UnityEngine_Object_o *)(__this->fields)._agent;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar1 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    __this_00 = (__this->fields)._agent;
    if (__this_00 != (UnityEngine_AI_NavMeshAgent_o *)0x0) {
      UnityEngine_AI_NavMeshAgent__set_speed(__this_00,speed,(MethodInfo *)0x0);
      return;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== Enemy$$SetDestination  @ VA 0xE1D950 (file offset 0xE19950)
// il2cpp signature: void Enemy__SetDestination (Enemy_o* __this, UnityEngine_Vector3_o target, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy__SetDestination(Enemy_o *__this,UnityEngine_Vector3_o target,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Behaviour_o *__this_00;
  UnityEngine_AI_NavMeshAgent_o *__this_01;
  
  __this_00 = (UnityEngine_Behaviour_o *)(__this->fields)._agent;
  if (__this_00 != (UnityEngine_Behaviour_o *)0x0) {
    bVar1 = UnityEngine_Behaviour__get_enabled(__this_00,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    __this_01 = (__this->fields)._agent;
    if (__this_01 != (UnityEngine_AI_NavMeshAgent_o *)0x0) {
      UnityEngine_AI_NavMeshAgent__SetDestination(__this_01,target,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Enemy$$get_Position  @ VA 0xE1EA3C (file offset 0xE1AA3C)
// il2cpp signature: UnityEngine_Vector3_o Enemy__get_Position (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Vector3_o Enemy__get_Position(Enemy_o *__this,MethodInfo *method)

{
  UnityEngine_Transform_o *__this_00;
  UnityEngine_Vector3_Fields UVar1;
  
  __this_00 = UnityEngine_Component__get_transform
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 != (UnityEngine_Transform_o *)0x0) {
    UVar1 = (UnityEngine_Vector3_Fields)
            UnityEngine_Transform__get_position(__this_00,(MethodInfo *)0x0);
    return (UnityEngine_Vector3_o)UVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Enemy$$get_PlayerPosition  @ VA 0xE1EA5C (file offset 0xE1AA5C)
// il2cpp signature: UnityEngine_Vector3_o Enemy__get_PlayerPosition (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Vector3_o Enemy__get_PlayerPosition(Enemy_o *__this,MethodInfo *method)

{
  Player_o *__this_00;
  UnityEngine_Transform_o *__this_01;
  UnityEngine_Vector3_Fields UVar1;
  
  __this_00 = (__this->fields)._player;
  if ((__this_00 != (Player_o *)0x0) &&
     (__this_01 = UnityEngine_Component__get_transform
                            ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
     __this_01 != (UnityEngine_Transform_o *)0x0)) {
    UVar1 = (UnityEngine_Vector3_Fields)
            UnityEngine_Transform__get_position(__this_01,(MethodInfo *)0x0);
    return (UnityEngine_Vector3_o)UVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Enemy$$get_PlayerDirection  @ VA 0xE1EA84 (file offset 0xE1AA84)
// il2cpp signature: UnityEngine_Vector3_o Enemy__get_PlayerDirection (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Vector3_o Enemy__get_PlayerDirection(Enemy_o *__this,MethodInfo *method)

{
  MethodInfo *method_00;
  UnityEngine_Vector3_o UVar1;
  UnityEngine_Vector3_o UVar2;
  UnityEngine_Vector3_o UVar3;
  
  UVar1 = Enemy__get_PlayerPosition(__this,method);
  UVar2 = Enemy__get_Position(__this,method_00);
  UVar3.fields.x = UVar1.fields.x - UVar2.fields.x;
  UVar3.fields.y = UVar1.fields.y - UVar2.fields.y;
  UVar3.fields.z = UVar1.fields.z - UVar2.fields.z;
  return (UnityEngine_Vector3_o)UVar3.fields;
}



// ===== Enemy$$get_DistanceToPlayer  @ VA 0xE1EAC8 (file offset 0xE1AAC8)
// il2cpp signature: float Enemy__get_DistanceToPlayer (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float Enemy__get_DistanceToPlayer(Enemy_o *__this,MethodInfo *method)

{
  MethodInfo *method_00;
  float fVar1;
  float fVar2;
  float fVar3;
  UnityEngine_Vector3_o UVar4;
  UnityEngine_Vector3_o UVar5;
  
  UVar4 = Enemy__get_Position(__this,method);
  UVar5 = Enemy__get_PlayerPosition(__this,method_00);
  if (cRam000000000205a0cc == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8);
    cRam000000000205a0cc = '\x01';
  }
  if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  fVar1 = UVar4.fields.y - UVar5.fields.y;
  fVar2 = UVar4.fields.x - UVar5.fields.x;
  fVar3 = UVar4.fields.z - UVar5.fields.z;
  return SQRT(fVar3 * fVar3 + fVar2 * fVar2 + fVar1 * fVar1);
}



// ===== Enemy$$get_AttackDistance  @ VA 0xE1EB70 (file offset 0xE1AB70)
// il2cpp signature: float Enemy__get_AttackDistance (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float Enemy__get_AttackDistance(Enemy_o *__this,MethodInfo *method)

{
  return 1.5;
}



// ===== Enemy$$get_Destination  @ VA 0xE1EB78 (file offset 0xE1AB78)
// il2cpp signature: UnityEngine_Vector3_o Enemy__get_Destination (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Vector3_o Enemy__get_Destination(Enemy_o *__this,MethodInfo *method)

{
  UnityEngine_AI_NavMeshAgent_o *__this_00;
  UnityEngine_Vector3_Fields UVar1;
  
  __this_00 = (__this->fields)._agent;
  if (__this_00 != (UnityEngine_AI_NavMeshAgent_o *)0x0) {
    UVar1 = (UnityEngine_Vector3_Fields)
            UnityEngine_AI_NavMeshAgent__get_destination(__this_00,(MethodInfo *)0x0);
    return (UnityEngine_Vector3_o)UVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Enemy$$get_IsStopped  @ VA 0xE1EB90 (file offset 0xE1AB90)
// il2cpp signature: bool Enemy__get_IsStopped (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Enemy__get_IsStopped(Enemy_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_AI_NavMeshAgent_o *__this_00;
  
  __this_00 = (__this->fields)._agent;
  if (__this_00 != (UnityEngine_AI_NavMeshAgent_o *)0x0) {
    bVar1 = UnityEngine_AI_NavMeshAgent__get_isStopped(__this_00,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Enemy$$set_IsStopped  @ VA 0xE1EBA8 (file offset 0xE1ABA8)
// il2cpp signature: void Enemy__set_IsStopped (Enemy_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy__set_IsStopped(Enemy_o *__this,bool value,MethodInfo *method)

{
  UnityEngine_AI_NavMeshAgent_o *__this_00;
  
  __this_00 = (__this->fields)._agent;
  if (__this_00 != (UnityEngine_AI_NavMeshAgent_o *)0x0) {
    UnityEngine_AI_NavMeshAgent__set_isStopped(__this_00,value,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Enemy$$get_Settings  @ VA 0xE1EBC4 (file offset 0xE1ABC4)
// il2cpp signature: EnemySettings_o* Enemy__get_Settings (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

EnemySettings_o * Enemy__get_Settings(Enemy_o *__this,MethodInfo *method)

{
  return (__this->fields)._Settings_k__BackingField;
}



// ===== Enemy$$set_Settings  @ VA 0xE1EBCC (file offset 0xE1ABCC)
// il2cpp signature: void Enemy__set_Settings (Enemy_o* __this, EnemySettings_o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy__set_Settings(Enemy_o *__this,EnemySettings_o *value,MethodInfo *method)

{
  (__this->fields)._Settings_k__BackingField = value;
  return;
}



// ===== Enemy$$get_ShelterWithPlayer  @ VA 0xE1EBD4 (file offset 0xE1ABD4)
// il2cpp signature: Shelter_o* Enemy__get_ShelterWithPlayer (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Shelter_o * Enemy__get_ShelterWithPlayer(Enemy_o *__this,MethodInfo *method)

{
  return (__this->fields)._ShelterWithPlayer_k__BackingField;
}



// ===== Enemy$$set_ShelterWithPlayer  @ VA 0xE1EBDC (file offset 0xE1ABDC)
// il2cpp signature: void Enemy__set_ShelterWithPlayer (Enemy_o* __this, Shelter_o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy__set_ShelterWithPlayer(Enemy_o *__this,Shelter_o *value,MethodInfo *method)

{
  (__this->fields)._ShelterWithPlayer_k__BackingField = value;
  return;
}



// ===== Enemy$$get_StateMachine  @ VA 0xE1EBE4 (file offset 0xE1ABE4)
// il2cpp signature: StateMachine_Enemy__o* Enemy__get_StateMachine (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

StateMachine_Enemy__o * Enemy__get_StateMachine(Enemy_o *__this,MethodInfo *method)

{
  return (__this->fields)._StateMachine_k__BackingField;
}



// ===== Enemy$$set_StateMachine  @ VA 0xE1EBEC (file offset 0xE1ABEC)
// il2cpp signature: void Enemy__set_StateMachine (Enemy_o* __this, StateMachine_Enemy__o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy__set_StateMachine(Enemy_o *__this,StateMachine_Enemy__o *value,MethodInfo *method)

{
  (__this->fields)._StateMachine_k__BackingField = value;
  return;
}



// ===== Enemy$$Awake  @ VA 0xE1EBF4 (file offset 0xE1ABF4)
// il2cpp signature: void Enemy__Awake (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy__Awake(Enemy_o *__this,MethodInfo *method)

{
  undefined8 uVar1;
  Il2CppObject *pIVar2;
  StateMachine_Enemy__o *__this_00;
  MethodInfo_1060DE4 *in_x3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  AnimatorClownSpeedController_o *pAStack_38;
  
  if ((bRam000000000205a050 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<AnimatorClownSpeedController>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<Animator>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<EnemyEars>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<NavMeshAgent>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9ee0);
    bRam000000000205a050 = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[3].monitor != (void *)0x0)) {
    (__this->fields)._player = *(Player_o **)((long)pIVar2[3].monitor + 0x18);
    UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
              ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffc8);
    (__this->fields)._agent = (UnityEngine_AI_NavMeshAgent_o *)pAStack_38;
    UVar3 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                      ((UnityEngine_Component_o *)__this,
                       (MethodInfo_F0B840 *)&stack0xffffffffffffffc8);
    uVar1 = _DAT_01ed9ee0;
    (__this->fields)._enemyEars = (EnemyEars_o *)pAStack_38;
    __this_00 = (StateMachine_Enemy__o *)il2cpp_codegen_object_new(uVar1,UVar3.monitor);
    UVar3.monitor = _Method_StateMachine<Enemy>__ctor__;
    UVar3.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)__this;
    StateMachine<__Il2CppFullySharedGenericType>___ctor((StateMachine_T__o *)__this_00,UVar3,in_x3);
    (__this->fields)._StateMachine_k__BackingField = __this_00;
    UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
              ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffc8);
    (__this->fields).animator = (UnityEngine_Animator_o *)pAStack_38;
    UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
              ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffc8);
    (__this->fields)._animatorSpeedController = pAStack_38;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Enemy$$Update  @ VA 0xE1ED58 (file offset 0xE1AD58)
// il2cpp signature: void Enemy__Update (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy__Update(Enemy_o *__this,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *__this_00;
  System_String_o *pSVar3;
  StateMachine_Enemy__o *__this_01;
  UnityEngine_AI_NavMeshAgent_o *pUVar4;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_00;
  Player_o *x;
  UnityEngine_UI_Text_o *x_00;
  UnityEngine_Animator_o *__this_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar5;
  UnityEngine_Vector3_o UVar6;
  UnityEngine_Vector3_o UVar7;
  float fStack_4c;
  UnityEngine_UI_Text_o *pUStack_48;
  
  if ((bRam000000000205a051 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Text>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_Update__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8399);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15807);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4195);
    bRam000000000205a051 = 1;
    method = extraout_x1;
  }
  x = (__this->fields)._player;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar1 = UnityEngine_Object__op_Equality
                    ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 == (Il2CppObject *)0x0) || (pIVar2[3].monitor == (void *)0x0)) goto LAB_00e1f024;
    (__this->fields)._player = *(Player_o **)((long)pIVar2[3].monitor + 0x18);
  }
  x_00 = (__this->fields)._enemyDistanceMessage;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Equality
                    ((UnityEngine_Object_o *)x_00,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    __this_00 = UnityEngine_GameObject__FindGameObjectWithTag(_StringLiteral_4195,(MethodInfo *)0x0)
    ;
    if (__this_00 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e1f024;
    UVar5 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                      (__this_00,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffb8);
    method_00 = (MethodInfo *)UVar5.monitor;
    (__this->fields)._enemyDistanceMessage = pUStack_48;
  }
  else {
    pUStack_48 = (__this->fields)._enemyDistanceMessage;
    method_00 = extraout_x1_00;
  }
  fStack_4c = Enemy__get_DistanceToPlayer(__this,method_00);
  pIVar2 = (Il2CppObject *)func_0x00d216f0(uRam00000000020673b0,&fStack_4c);
  pSVar3 = System_String__Format(_StringLiteral_15807,pIVar2,(MethodInfo *)0x0);
  if (pUStack_48 != (UnityEngine_UI_Text_o *)0x0) {
    (*(pUStack_48->klass->vtable)._75_set_text.methodPtr)
              (pUStack_48,pSVar3,(pUStack_48->klass->vtable)._75_set_text.method);
    __this_01 = (__this->fields)._StateMachine_k__BackingField;
    if (__this_01 != (StateMachine_Enemy__o *)0x0) {
      StateMachine<__Il2CppFullySharedGenericType>__Update
                ((StateMachine_T__o *)__this_01,_Method_StateMachine<Enemy>_Update__);
      pUVar4 = (__this->fields)._agent;
      if (pUVar4 != (UnityEngine_AI_NavMeshAgent_o *)0x0) {
        __this_02 = (__this->fields).animator;
        UVar6 = UnityEngine_AI_NavMeshAgent__get_velocity(pUVar4,(MethodInfo *)0x0);
        if (cRam000000000205a0d2 == '\0') {
          il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8);
          cRam000000000205a0d2 = '\x01';
        }
        if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        if (__this_02 != (UnityEngine_Animator_o *)0x0) {
          UnityEngine_Animator__SetFloat
                    (__this_02,_StringLiteral_8399,
                     SQRT(UVar6.fields.z * UVar6.fields.z +
                          UVar6.fields.x * UVar6.fields.x + UVar6.fields.y * UVar6.fields.y),
                     (MethodInfo *)0x0);
          pUVar4 = (__this->fields)._agent;
          if (pUVar4 != (UnityEngine_AI_NavMeshAgent_o *)0x0) {
            UnityEngine_AI_NavMeshAgent__get_velocity(pUVar4,(MethodInfo *)0x0);
            pUVar4 = (__this->fields)._agent;
            if (pUVar4 != (UnityEngine_AI_NavMeshAgent_o *)0x0) {
              UVar6 = UnityEngine_AI_NavMeshAgent__get_velocity(pUVar4,(MethodInfo *)0x0);
              pUVar4 = (__this->fields)._agent;
              if (pUVar4 != (UnityEngine_AI_NavMeshAgent_o *)0x0) {
                UVar7 = UnityEngine_AI_NavMeshAgent__get_velocity(pUVar4,(MethodInfo *)0x0);
                if (cRam000000000205a0d2 == '\0') {
                  il2cpp_codegen_initialize_runtime_metadata
                            (UVar7.fields.x,UVar7.fields.y,&DAT_01edf6c8);
                  cRam000000000205a0d2 = '\x01';
                }
                if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
                  il2cpp_codegen_runtime_class_init();
                }
                (__this->fields).horizontalSpeed =
                     SQRT(UVar6.fields.x * UVar6.fields.x + UVar7.fields.z * UVar7.fields.z);
                return;
              }
            }
          }
        }
      }
    }
  }
LAB_00e1f024:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Enemy$$SetSettings  @ VA 0xE1F028 (file offset 0xE1B028)
// il2cpp signature: void Enemy__SetSettings (Enemy_o* __this, EnemySettings_o* settings, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy__SetSettings(Enemy_o *__this,EnemySettings_o *settings,MethodInfo *method)

{
  (__this->fields)._Settings_k__BackingField = settings;
  return;
}



// ===== Enemy$$GetSpeed  @ VA 0xE1F030 (file offset 0xE1B030)
// il2cpp signature: float Enemy__GetSpeed (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float Enemy__GetSpeed(Enemy_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_AI_NavMeshAgent_o *__this_00;
  MethodInfo *extraout_x1;
  UnityEngine_Object_o *x;
  float fVar2;
  
  if ((bRam000000000205a053 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a053 = 1;
    method = extraout_x1;
  }
  x = (UnityEngine_Object_o *)(__this->fields)._agent;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar1 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    __this_00 = (__this->fields)._agent;
    if (__this_00 != (UnityEngine_AI_NavMeshAgent_o *)0x0) {
      fVar2 = UnityEngine_AI_NavMeshAgent__get_speed(__this_00,(MethodInfo *)0x0);
      return fVar2;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return 0.0;
}



// ===== Enemy$$SetAgentActive  @ VA 0xE1F0B8 (file offset 0xE1B0B8)
// il2cpp signature: void Enemy__SetAgentActive (Enemy_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy__SetAgentActive(Enemy_o *__this,bool isActive,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Behaviour_o *__this_00;
  UnityEngine_Object_o *x;
  
  if ((bRam000000000205a054 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a054 = 1;
  }
  x = (UnityEngine_Object_o *)(__this->fields)._agent;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    __this_00 = (UnityEngine_Behaviour_o *)(__this->fields)._agent;
    if (__this_00 != (UnityEngine_Behaviour_o *)0x0) {
      UnityEngine_Behaviour__set_enabled(__this_00,isActive,(MethodInfo *)0x0);
      return;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== Enemy$$SetAnimatorSpeedControllerActive  @ VA 0xE1F150 (file offset 0xE1B150)
// il2cpp signature: void Enemy__SetAnimatorSpeedControllerActive (Enemy_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy__SetAnimatorSpeedControllerActive(Enemy_o *__this,bool isActive,MethodInfo *method)

{
  AnimatorClownSpeedController_o *__this_00;
  
  __this_00 = (__this->fields)._animatorSpeedController;
  if (__this_00 != (AnimatorClownSpeedController_o *)0x0) {
    UnityEngine_Behaviour__set_enabled
              ((UnityEngine_Behaviour_o *)__this_00,isActive,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Enemy$$LookingAtPlayer  @ VA 0xE1F16C (file offset 0xE1B16C)
// il2cpp signature: bool Enemy__LookingAtPlayer (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Enemy__LookingAtPlayer(Enemy_o *__this,MethodInfo *method)

{
  bool bVar1;
  EnemyLook_o *__this_00;
  
  __this_00 = (__this->fields).enemyLook;
  if (__this_00 != (EnemyLook_o *)0x0) {
    bVar1 = EnemyLook__LookingAtPlayer(__this_00,method);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Enemy$$HearsPlayer  @ VA 0xE1F1F8 (file offset 0xE1B1F8)
// il2cpp signature: bool Enemy__HearsPlayer (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Enemy__HearsPlayer(Enemy_o *__this,MethodInfo *method)

{
  EnemyEars_o *pEVar1;
  
  pEVar1 = (__this->fields)._enemyEars;
  if (pEVar1 != (EnemyEars_o *)0x0) {
    return (pEVar1->fields)._isHearing;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Enemy$$MoveToStartPoint  @ VA 0xE1F210 (file offset 0xE1B210)
// il2cpp signature: void Enemy__MoveToStartPoint (Enemy_o* __this, int32_t startPoint, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy__MoveToStartPoint(Enemy_o *__this,int32_t startPoint,MethodInfo *method)

{
  int iVar1;
  uint uVar2;
  Il2CppObject *__this_00;
  System_Object_array *source;
  System_Func_TSource__bool__o *predicate;
  System_Collections_Generic_IEnumerable_TSource__o *source_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar3;
  UnityEngine_Transform_o *pUVar4;
  UnityEngine_Transform_o *__this_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_02;
  UnityEngine_AI_NavMeshAgent_o *__this_03;
  UnityEngine_Vector3_o UVar5;
  
  if ((bRam000000000205a055 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_ToArray<EnemyLevelStart>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Where<EnemyLevelStart>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7958);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Object_FindObjectsOfType<EnemyLevelStart>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_Enemy_<>c__DisplayClass53_0_<MoveToStartPoint>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&Enemy_<>c__DisplayClass53_0_TypeInfo);
    bRam000000000205a055 = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_Enemy_<>c__DisplayClass53_0_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  if (__this_00 != (Il2CppObject *)0x0) {
    iVar1 = *(int *)(_DAT_01edfdb0 + 0xe4);
    *(int32_t *)&__this_00[1].klass = startPoint;
    if (iVar1 == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    source = UnityEngine_Object__FindObjectsOfType<object>
                       (_Method_UnityEngine_Object_FindObjectsOfType<EnemyLevelStart>__);
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7958);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    source_00 = System_Linq_Enumerable__Where<__Il2CppFullySharedGenericType>
                          ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                           _Method_System_Linq_Enumerable_Where<EnemyLevelStart>__);
    pUVar3 = System_Linq_Enumerable__ToArray<__Il2CppFullySharedGenericType>
                       (source_00,_Method_System_Linq_Enumerable_ToArray<EnemyLevelStart>__);
    if (pUVar3 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *)0x0) {
      uVar2 = UnityEngine_Random__Range(0,(int32_t)pUVar3->max_length,(MethodInfo *)0x0);
      if ((uint)pUVar3->max_length <= uVar2) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      __this_02 = (&pUVar3->m_Items[0].klass)[(int)uVar2];
      if (__this_02 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
        __this_03 = (__this->fields)._agent;
        pUVar4 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)__this_02,(MethodInfo *)0x0);
        if ((pUVar4 != (UnityEngine_Transform_o *)0x0) &&
           (UVar5 = UnityEngine_Transform__get_position(pUVar4,(MethodInfo *)0x0),
           __this_03 != (UnityEngine_AI_NavMeshAgent_o *)0x0)) {
          UnityEngine_AI_NavMeshAgent__Warp(__this_03,UVar5,(MethodInfo *)0x0);
          pUVar4 = UnityEngine_Component__get_transform
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
          __this_01 = UnityEngine_Component__get_transform
                                ((UnityEngine_Component_o *)__this_02,(MethodInfo *)0x0);
          if ((__this_01 != (UnityEngine_Transform_o *)0x0) &&
             (UVar5 = UnityEngine_Transform__get_eulerAngles(__this_01,(MethodInfo *)0x0),
             pUVar4 != (UnityEngine_Transform_o *)0x0)) {
            UnityEngine_Transform__set_eulerAngles(pUVar4,UVar5,(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Enemy.<>c__DisplayClass53_0$$.ctor  @ VA 0xE1F3EC (file offset 0xE1B3EC)
// il2cpp signature: void Enemy___c__DisplayClass53_0___ctor (Enemy___c__DisplayClass53_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy_<>c__DisplayClass53_0___ctor(Enemy___c__DisplayClass53_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Enemy$$Scream  @ VA 0xE1F3F4 (file offset 0xE1B3F4)
// il2cpp signature: void Enemy__Scream (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy__Scream(Enemy_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  routine = Enemy__PlayScream(__this,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== Enemy$$PlayScream  @ VA 0xE1F414 (file offset 0xE1B414)
// il2cpp signature: System_Collections_IEnumerator_o* Enemy__PlayScream (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * Enemy__PlayScream(Enemy_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a056 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Enemy_<PlayScream>d__55_TypeInfo);
    bRam000000000205a056 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_Enemy_<PlayScream>d__55_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Enemy.<PlayScream>d__55$$.ctor  @ VA 0xE1F474 (file offset 0xE1B474)
// il2cpp signature: void Enemy__PlayScream_d__55___ctor (Enemy__PlayScream_d__55_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy_<PlayScream>d__55___ctor
               (Enemy__PlayScream_d__55_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Enemy$$.ctor  @ VA 0xE1F49C (file offset 0xE1B49C)
// il2cpp signature: void Enemy___ctor (Enemy_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy___ctor(Enemy_o *__this,MethodInfo *method)

{
  undefined8 uVar1;
  
  uVar1 = NEON_fmov(0x40400000,4);
  (__this->fields).lookAroundPointTime = 1.0;
  (__this->fields).speedSearch = (float)(int)uVar1;
  (__this->fields).searchTime = (float)(int)((ulong)uVar1 >> 0x20);
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Enemy.<>c__DisplayClass53_0$$<MoveToStartPoint>b__0  @ VA 0xE1F4B4 (file offset 0xE1B4B4)
// il2cpp signature: bool Enemy___c__DisplayClass53_0___MoveToStartPoint_b__0 (Enemy___c__DisplayClass53_0_o* __this, EnemyLevelStart_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Enemy_<>c__DisplayClass53_0__<MoveToStartPoint>b__0
               (Enemy___c__DisplayClass53_0_o *__this,EnemyLevelStart_o *x,MethodInfo *method)

{
  if (x != (EnemyLevelStart_o *)0x0) {
    return (x->fields).startPoint == (__this->fields).startPoint;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Enemy.<PlayScream>d__55$$System.IDisposable.Dispose  @ VA 0xE1F4D4 (file offset 0xE1B4D4)
// il2cpp signature: void Enemy__PlayScream_d__55__System_IDisposable_Dispose (Enemy__PlayScream_d__55_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy_<PlayScream>d__55__System_IDisposable_Dispose
               (Enemy__PlayScream_d__55_o *__this,MethodInfo *method)

{
  return;
}



// ===== Enemy.<PlayScream>d__55$$MoveNext  @ VA 0xE1F4D8 (file offset 0xE1B4D8)
// il2cpp signature: bool Enemy__PlayScream_d__55__MoveNext (Enemy__PlayScream_d__55_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Enemy_<PlayScream>d__55__MoveNext(Enemy__PlayScream_d__55_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_Animator_o *pUVar2;
  UnityEngine_WaitForSeconds_o *pUVar3;
  Il2CppObject *pIVar4;
  UnityEngine_GameObject_o *sourceObject;
  Enemy_o *pEVar5;
  Il2CppClass *__this_00;
  
  if ((bRam000000000205a057 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3235);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8080);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8082);
    bRam000000000205a057 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pEVar5 = (__this->fields).__4__this;
  if (iVar1 == 2) {
    (__this->fields).__1__state = -1;
    if ((pEVar5 != (Enemy_o *)0x0) &&
       (pUVar2 = (pEVar5->fields).animator, pUVar2 != (UnityEngine_Animator_o *)0x0)) {
      UnityEngine_Animator__SetBool(pUVar2,_StringLiteral_8080,false,(MethodInfo *)0x0);
      return false;
    }
  }
  else if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar4 != (Il2CppObject *)0x0) {
      __this_00 = pIVar4[5].klass;
      sourceObject = UnityEngine_GameObject__FindWithTag(_StringLiteral_3235,(MethodInfo *)0x0);
      if (__this_00 != (Il2CppClass *)0x0) {
        AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_8082,sourceObject,false,
                           (MethodInfo *)0x0);
        pUVar3 = (UnityEngine_WaitForSeconds_o *)
                 il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
        UnityEngine_WaitForSeconds___ctor(pUVar3,2.6,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)pUVar3;
        (__this->fields).__1__state = 2;
        return true;
      }
    }
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if ((pEVar5 != (Enemy_o *)0x0) &&
       (pUVar2 = (pEVar5->fields).animator, pUVar2 != (UnityEngine_Animator_o *)0x0)) {
      UnityEngine_Animator__SetBool(pUVar2,_StringLiteral_8080,true,(MethodInfo *)0x0);
      pUVar3 = (UnityEngine_WaitForSeconds_o *)
               il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(pUVar3,0.6,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)pUVar3;
      (__this->fields).__1__state = 1;
      return true;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Enemy.<PlayScream>d__55$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE1F684 (file offset 0xE1B684)
// il2cpp signature: Il2CppObject* Enemy__PlayScream_d__55__System_Collections_Generic_IEnumerator_System_Object__get_Current (Enemy__PlayScream_d__55_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Enemy_<PlayScream>d__55__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Enemy__PlayScream_d__55_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Enemy.<PlayScream>d__55$$System.Collections.IEnumerator.Reset  @ VA 0xE1F68C (file offset 0xE1B68C)
// il2cpp signature: void Enemy__PlayScream_d__55__System_Collections_IEnumerator_Reset (Enemy__PlayScream_d__55_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Enemy_<PlayScream>d__55__System_Collections_IEnumerator_Reset
               (Enemy__PlayScream_d__55_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_Enemy_<PlayScream>d__55_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Enemy.<PlayScream>d__55$$System.Collections.IEnumerator.get_Current  @ VA 0xE1F6C4 (file offset 0xE1B6C4)
// il2cpp signature: Il2CppObject* Enemy__PlayScream_d__55__System_Collections_IEnumerator_get_Current (Enemy__PlayScream_d__55_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Enemy_<PlayScream>d__55__System_Collections_IEnumerator_get_Current
          (Enemy__PlayScream_d__55_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


