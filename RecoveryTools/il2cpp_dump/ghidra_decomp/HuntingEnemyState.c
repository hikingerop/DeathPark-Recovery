// Ghidra 11.4.2 decompilation of IL2CPP class HuntingEnemyState from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== HuntingEnemyState$$.ctor  @ VA 0xE21A40 (file offset 0xE1DA40)
// il2cpp signature: void HuntingEnemyState___ctor (HuntingEnemyState_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HuntingEnemyState___ctor(HuntingEnemyState_o *__this,MethodInfo *method)

{
  if ((bRam000000000205a071 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edded8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_State<Enemy>__ctor__);
    bRam000000000205a071 = 1;
  }
  State<__Il2CppFullySharedGenericType>___ctor((State_T__o *)__this,_Method_State<Enemy>__ctor__);
  if (**(long **)(_DAT_01edded8 + 0xb8) == 0) {
    **(long **)(_DAT_01edded8 + 0xb8) = (long)__this;
  }
  return;
}



// ===== HuntingEnemyState$$get_Instanse  @ VA 0xE21ABC (file offset 0xE1DABC)
// il2cpp signature: HuntingEnemyState_o* HuntingEnemyState__get_Instanse (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

HuntingEnemyState_o * HuntingEnemyState__get_Instanse(MethodInfo *method)

{
  HuntingEnemyState_o *pHVar1;
  undefined1 auVar2 [16];
  
  if ((bRam000000000205a072 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edded8);
    bRam000000000205a072 = 1;
  }
  pHVar1 = (HuntingEnemyState_o *)**(undefined8 **)(_DAT_01edded8 + 0xb8);
  if (pHVar1 == (HuntingEnemyState_o *)0x0) {
    auVar2 = il2cpp_codegen_object_new();
    HuntingEnemyState___ctor(auVar2._0_8_,auVar2._8_8_);
    pHVar1 = (HuntingEnemyState_o *)**(undefined8 **)(_DAT_01edded8 + 0xb8);
  }
  return pHVar1;
}



// ===== HuntingEnemyState$$EnterState  @ VA 0xE21B20 (file offset 0xE1DB20)
// il2cpp signature: void HuntingEnemyState__EnterState (HuntingEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HuntingEnemyState__EnterState(HuntingEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  undefined8 uVar1;
  HuntingEnemySettings_o *__this_00;
  Il2CppObject *pIVar2;
  HuntingPlayerSettings_o *__this_01;
  MethodInfo *method_00;
  Player_o *__this_02;
  PlayerSettings_o *settings;
  EnemySettings_o *settings_00;
  float speed;
  
  if ((bRam000000000205a073 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edded0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddee0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15739);
    bRam000000000205a073 = 1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Debug__Log(_StringLiteral_15739,(MethodInfo *)0x0);
  uVar1 = _DAT_01edded0;
  if (enemy != (Enemy_o *)0x0) {
    settings_00 = (enemy->fields)._Settings_k__BackingField;
    (__this->fields)._standartEnemySettings = settings_00;
    __this_00 = (HuntingEnemySettings_o *)il2cpp_codegen_object_new(uVar1);
    HuntingEnemySettings___ctor(__this_00,settings_00,(MethodInfo *)0x0);
    (enemy->fields)._Settings_k__BackingField = (EnemySettings_o *)__this_00;
    if (__this_00 != (HuntingEnemySettings_o *)0x0) {
      speed = (float)(*(__this_00->klass->vtable)._8_get_SpeedHunting.methodPtr)
                               (__this_00,(__this_00->klass->vtable)._8_get_SpeedHunting.method);
      Enemy__SetSpeed(enemy,speed,method_00);
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[3].monitor != (void *)0x0)) {
        __this_02 = *(Player_o **)((long)pIVar2[3].monitor + 0x18);
        (__this->fields)._player = __this_02;
        uVar1 = _DAT_01eddee0;
        if (__this_02 != (Player_o *)0x0) {
          settings = (__this_02->fields)._Settings_k__BackingField;
          (__this->fields)._standartPlayerSettings = settings;
          __this_01 = (HuntingPlayerSettings_o *)il2cpp_codegen_object_new(uVar1);
          HuntingPlayerSettings___ctor(__this_01,settings,(MethodInfo *)0x0);
          Player__SetSettings(__this_02,(PlayerSettings_o *)__this_01,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HuntingEnemyState$$UpdateState  @ VA 0xE21C6C (file offset 0xE1DC6C)
// il2cpp signature: void HuntingEnemyState__UpdateState (HuntingEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HuntingEnemyState__UpdateState(HuntingEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  float fVar1;
  bool bVar2;
  AttackEnemyState_o *newState;
  EnemyLook_o *pEVar3;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *method_02;
  MethodInfo *method_03;
  MethodInfo *method_04;
  MethodInfo *method_05;
  MethodInfo *method_06;
  MethodInfo *method_07;
  MethodInfo *method_08;
  EnemyEars_o *pEVar4;
  StateMachine_Enemy__o *__this_00;
  Shelter_o *pSVar5;
  float fVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  undefined4 uVar9;
  undefined4 uVar10;
  UnityEngine_Vector3_o UVar11;
  UnityEngine_Vector3_o target;
  
  if ((bRam000000000205a074 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    bRam000000000205a074 = 1;
  }
  if (enemy == (Enemy_o *)0x0) goto LAB_00e21e18;
  pSVar5 = (enemy->fields)._ShelterWithPlayer_k__BackingField;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar2 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pSVar5,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar2) {
    pSVar5 = (enemy->fields)._ShelterWithPlayer_k__BackingField;
    if (pSVar5 != (Shelter_o *)0x0) {
      UVar11 = Shelter__GetKillPoint(pSVar5,enemy,(MethodInfo *)0x0);
      Enemy__SetDestination(enemy,UVar11,method_02);
      bVar2 = Enemy__get_IsDestination(enemy,method_03);
      if (!bVar2) {
        return;
      }
      __this_00 = (enemy->fields)._StateMachine_k__BackingField;
      newState = (AttackEnemyState_o *)
                 ShelterAttackEnemyState__get_Instanse((MethodInfo *)(ulong)bVar2);
      if (__this_00 == (StateMachine_Enemy__o *)0x0) goto LAB_00e21e18;
      goto LAB_00e21d9c;
    }
    goto LAB_00e21e18;
  }
  pEVar3 = (enemy->fields).enemyLook;
  if (pEVar3 == (EnemyLook_o *)0x0) goto LAB_00e21e18;
  bVar2 = EnemyLook__LookingAtPlayer(pEVar3,method_01);
  if (bVar2) {
LAB_00e21d38:
    fVar6 = Enemy__get_DistanceToPlayer(enemy,method_04);
    if (1.5 < fVar6) {
      fVar1 = (__this->fields)._lastPlayerPosition.fields.y;
      fVar6 = (__this->fields)._lastPlayerPosition.fields.z;
      (__this->fields)._previousPlayerPosition.fields.x =
           (__this->fields)._lastPlayerPosition.fields.x;
      (__this->fields)._previousPlayerPosition.fields.y = fVar1;
      (__this->fields)._previousPlayerPosition.fields.z = fVar6;
      UVar11 = Enemy__get_PlayerPosition(enemy,method_05);
      (__this->fields)._lastPlayerPosition.fields.x = UVar11.fields.x;
      (__this->fields)._lastPlayerPosition.fields.y = UVar11.fields.y;
      (__this->fields)._lastPlayerPosition.fields.z = UVar11.fields.z;
      Enemy__SetDestination(enemy,UVar11,method_06);
      return;
    }
    pEVar3 = (enemy->fields).enemyLook;
    if (pEVar3 == (EnemyLook_o *)0x0) goto LAB_00e21e18;
    bVar2 = EnemyLook__LookingAtPlayer(pEVar3,method_05);
    if (!bVar2) {
      return;
    }
    __this_00 = (enemy->fields)._StateMachine_k__BackingField;
    newState = AttackEnemyState__get_Instanse((MethodInfo *)(ulong)bVar2);
  }
  else {
    pEVar4 = (enemy->fields)._enemyEars;
    if (pEVar4 == (EnemyEars_o *)0x0) goto LAB_00e21e18;
    if ((pEVar4->fields)._isHearing != false) goto LAB_00e21d38;
    bVar2 = Enemy__get_IsDestination(enemy,method_04);
    if (!bVar2) {
      return;
    }
    uVar9 = (__this->fields)._previousPlayerPosition.fields.x;
    uVar10 = (__this->fields)._previousPlayerPosition.fields.y;
    fVar6 = (__this->fields)._lastPlayerPosition.fields.z -
            (__this->fields)._previousPlayerPosition.fields.z;
    uVar7 = (__this->fields)._lastPlayerPosition.fields.x;
    uVar8 = (__this->fields)._lastPlayerPosition.fields.y;
    UVar11 = Enemy__get_Position(enemy,method_07);
    target.fields.z = UVar11.fields.z + fVar6 + fVar6;
    target.fields.x =
         ((float)uVar7 - (float)uVar9) + ((float)uVar7 - (float)uVar9) + UVar11.fields.x;
    target.fields.y =
         ((float)uVar8 - (float)uVar10) + ((float)uVar8 - (float)uVar10) + UVar11.fields.y;
    Enemy__SetDestination(enemy,target,method_08);
    __this_00 = (enemy->fields)._StateMachine_k__BackingField;
    newState = (AttackEnemyState_o *)SearchEnemyState__get_Instanse(method_00);
  }
  if (__this_00 != (StateMachine_Enemy__o *)0x0) {
LAB_00e21d9c:
    StateMachine<__Il2CppFullySharedGenericType>__ChangeState
              ((StateMachine_T__o *)__this_00,(State_T__o *)newState,
               _Method_StateMachine<Enemy>_ChangeState__);
    return;
  }
LAB_00e21e18:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HuntingEnemyState$$ExitState  @ VA 0xE21EF4 (file offset 0xE1DEF4)
// il2cpp signature: void HuntingEnemyState__ExitState (HuntingEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HuntingEnemyState__ExitState(HuntingEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  Player_o *__this_00;
  
  if ((bRam000000000205a075 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15751);
    bRam000000000205a075 = 1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Debug__Log(_StringLiteral_15751,(MethodInfo *)0x0);
  if (enemy != (Enemy_o *)0x0) {
    __this_00 = (__this->fields)._player;
    (enemy->fields)._Settings_k__BackingField = (__this->fields)._standartEnemySettings;
    if (__this_00 != (Player_o *)0x0) {
      Player__SetSettings(__this_00,(__this->fields)._standartPlayerSettings,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


