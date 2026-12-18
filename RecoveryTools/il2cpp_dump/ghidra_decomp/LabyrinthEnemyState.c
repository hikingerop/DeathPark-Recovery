// Ghidra 11.4.2 decompilation of IL2CPP class LabyrinthEnemyState from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== LabyrinthEnemyState$$get_Instanse  @ VA 0xE1E990 (file offset 0xE1A990)
// il2cpp signature: LabyrinthEnemyState_o* LabyrinthEnemyState__get_Instanse (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

LabyrinthEnemyState_o * LabyrinthEnemyState__get_Instanse(MethodInfo *method)

{
  LabyrinthEnemyState_o *pLVar1;
  undefined1 auVar2 [16];
  
  if ((bRam000000000205a077 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf158);
    bRam000000000205a077 = 1;
  }
  pLVar1 = (LabyrinthEnemyState_o *)**(undefined8 **)(_DAT_01edf158 + 0xb8);
  if (pLVar1 == (LabyrinthEnemyState_o *)0x0) {
    auVar2 = il2cpp_codegen_object_new();
    LabyrinthEnemyState___ctor(auVar2._0_8_,auVar2._8_8_);
    pLVar1 = (LabyrinthEnemyState_o *)**(undefined8 **)(_DAT_01edf158 + 0xb8);
  }
  return pLVar1;
}



// ===== LabyrinthEnemyState$$.ctor  @ VA 0xE21F90 (file offset 0xE1DF90)
// il2cpp signature: void LabyrinthEnemyState___ctor (LabyrinthEnemyState_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LabyrinthEnemyState___ctor(LabyrinthEnemyState_o *__this,MethodInfo *method)

{
  if ((bRam000000000205a076 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf158);
    il2cpp_codegen_initialize_runtime_metadata(&Method_State<Enemy>__ctor__);
    bRam000000000205a076 = 1;
  }
  State<__Il2CppFullySharedGenericType>___ctor((State_T__o *)__this,_Method_State<Enemy>__ctor__);
  if (**(long **)(_DAT_01edf158 + 0xb8) == 0) {
    **(long **)(_DAT_01edf158 + 0xb8) = (long)__this;
  }
  return;
}



// ===== LabyrinthEnemyState$$EnterState  @ VA 0xE2200C (file offset 0xE1E00C)
// il2cpp signature: void LabyrinthEnemyState__EnterState (LabyrinthEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LabyrinthEnemyState__EnterState
               (LabyrinthEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  Enemy_o *extraout_x1;
  
  if ((bRam000000000205a078 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15740);
    bRam000000000205a078 = 1;
    enemy = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,enemy);
  }
  UnityEngine_Debug__Log(_StringLiteral_15740,(MethodInfo *)0x0);
  return;
}



// ===== LabyrinthEnemyState$$UpdateState  @ VA 0xE22074 (file offset 0xE1E074)
// il2cpp signature: void LabyrinthEnemyState__UpdateState (LabyrinthEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LabyrinthEnemyState__UpdateState
               (LabyrinthEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  bool bVar1;
  EnemyLook_o *__this_00;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *method_02;
  MethodInfo *method_03;
  StateMachine_Enemy__o *__this_01;
  float fVar2;
  undefined1 auVar3 [16];
  UnityEngine_Vector3_o target;
  
  auVar3._8_8_ = enemy;
  auVar3._0_8_ = __this;
  if ((bRam000000000205a079 & 1) == 0) {
    auVar3 = il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    bRam000000000205a079 = 1;
  }
  __this_00 = auVar3._0_8_;
  if (enemy != (Enemy_o *)0x0) {
    target = Enemy__get_PlayerPosition(enemy,auVar3._8_8_);
    Enemy__SetDestination(enemy,target,method_01);
    __this_00 = (enemy->fields).enemyLook;
    if (__this_00 != (EnemyLook_o *)0x0) {
      bVar1 = EnemyLook__LookingAtPlayer(__this_00,method_02);
      if ((!bVar1) || (fVar2 = Enemy__get_DistanceToPlayer(enemy,method_03), 1.5 < fVar2)) {
        return;
      }
      __this_01 = (enemy->fields)._StateMachine_k__BackingField;
      __this_00 = (EnemyLook_o *)AttackEnemyState__get_Instanse(method_00);
      if (__this_01 != (StateMachine_Enemy__o *)0x0) {
        StateMachine<__Il2CppFullySharedGenericType>__ChangeState
                  ((StateMachine_T__o *)__this_01,(State_T__o *)__this_00,
                   _Method_StateMachine<Enemy>_ChangeState__);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this_00);
}



// ===== LabyrinthEnemyState$$ExitState  @ VA 0xE22114 (file offset 0xE1E114)
// il2cpp signature: void LabyrinthEnemyState__ExitState (LabyrinthEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LabyrinthEnemyState__ExitState(LabyrinthEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  Enemy_o *extraout_x1;
  
  if ((bRam000000000205a07a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15752);
    bRam000000000205a07a = 1;
    enemy = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,enemy);
  }
  UnityEngine_Debug__Log(_StringLiteral_15752,(MethodInfo *)0x0);
  return;
}


