// Ghidra 11.4.2 decompilation of IL2CPP class SearchEnemyState from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== SearchEnemyState$$get_Instanse  @ VA 0xE21E90 (file offset 0xE1DE90)
// il2cpp signature: SearchEnemyState_o* SearchEnemyState__get_Instanse (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

SearchEnemyState_o * SearchEnemyState__get_Instanse(MethodInfo *method)

{
  SearchEnemyState_o *pSVar1;
  undefined1 auVar2 [16];
  
  if ((bRam000000000205a088 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SearchEnemyState_TypeInfo);
    bRam000000000205a088 = 1;
  }
  pSVar1 = (SearchEnemyState_o *)**(undefined8 **)(_SearchEnemyState_TypeInfo + 0xb8);
  if (pSVar1 == (SearchEnemyState_o *)0x0) {
    auVar2 = il2cpp_codegen_object_new();
    SearchEnemyState___ctor(auVar2._0_8_,auVar2._8_8_);
    pSVar1 = (SearchEnemyState_o *)**(undefined8 **)(_SearchEnemyState_TypeInfo + 0xb8);
  }
  return pSVar1;
}



// ===== SearchEnemyState$$.ctor  @ VA 0xE22D08 (file offset 0xE1ED08)
// il2cpp signature: void SearchEnemyState___ctor (SearchEnemyState_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SearchEnemyState___ctor(SearchEnemyState_o *__this,MethodInfo *method)

{
  if ((bRam000000000205a087 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SearchEnemyState_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_State<Enemy>__ctor__);
    bRam000000000205a087 = 1;
  }
  State<__Il2CppFullySharedGenericType>___ctor((State_T__o *)__this,_Method_State<Enemy>__ctor__);
  if (**(long **)(_SearchEnemyState_TypeInfo + 0xb8) == 0) {
    **(long **)(_SearchEnemyState_TypeInfo + 0xb8) = (long)__this;
  }
  return;
}



// ===== SearchEnemyState$$EnterState  @ VA 0xE22D84 (file offset 0xE1ED84)
// il2cpp signature: void SearchEnemyState__EnterState (SearchEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SearchEnemyState__EnterState(SearchEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  UnityEngine_Animator_o *__this_00;
  MethodInfo *method_00;
  float fVar1;
  
  if ((bRam000000000205a089 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15742);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6242);
    bRam000000000205a089 = 1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Debug__Log(_StringLiteral_15742,(MethodInfo *)0x0);
  if (enemy != (Enemy_o *)0x0) {
    Enemy__SetSpeed(enemy,(enemy->fields).speedSearch,method_00);
    __this_00 = (enemy->fields).animator;
    if (__this_00 != (UnityEngine_Animator_o *)0x0) {
      UnityEngine_Animator__SetBool(__this_00,_StringLiteral_6242,true,(MethodInfo *)0x0);
      fVar1 = UnityEngine_Time__get_time((MethodInfo *)0x0);
      (__this->fields)._startSearch = fVar1;
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SearchEnemyState$$UpdateState  @ VA 0xE22E4C (file offset 0xE1EE4C)
// il2cpp signature: void SearchEnemyState__UpdateState (SearchEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SearchEnemyState__UpdateState(SearchEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  bool bVar1;
  EnemyLook_o *__this_00;
  HuntingEnemyState_o *newState;
  MethodInfo *method_00;
  Enemy_o *extraout_x1;
  Enemy_o *method_01;
  EnemyEars_o *pEVar2;
  StateMachine_Enemy__o *__this_01;
  float fVar3;
  
  method_01 = enemy;
  if ((bRam000000000205a08a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Enemy>_ChangeState__);
    bRam000000000205a08a = 1;
    method_01 = extraout_x1;
  }
  if ((enemy == (Enemy_o *)0x0) ||
     (__this_00 = (enemy->fields).enemyLook, __this_00 == (EnemyLook_o *)0x0)) goto LAB_00e22f68;
  bVar1 = EnemyLook__LookingAtPlayer(__this_00,(MethodInfo *)method_01);
  if (bVar1) {
LAB_00e22eb8:
    if (*(int *)((long)&_SettingsManager_TypeInfo[2].parameters + 4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a0c9 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
      cRam000000000205a0c9 = '\x01';
    }
    if (*(int *)((long)&_SettingsManager_TypeInfo[2].parameters + 4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (*(long *)_SettingsManager_TypeInfo[2].virtualMethodPointer == 0) goto LAB_00e22f68;
    if (*(int *)(*(long *)_SettingsManager_TypeInfo[2].virtualMethodPointer + 0x18) != 0) {
      __this_01 = (enemy->fields)._StateMachine_k__BackingField;
      newState = HuntingEnemyState__get_Instanse(_SettingsManager_TypeInfo);
      if (__this_01 == (StateMachine_Enemy__o *)0x0) goto LAB_00e22f68;
      goto LAB_00e22f24;
    }
  }
  else {
    pEVar2 = (enemy->fields)._enemyEars;
    if (pEVar2 == (EnemyEars_o *)0x0) goto LAB_00e22f68;
    if ((pEVar2->fields)._isHearing != false) goto LAB_00e22eb8;
  }
  fVar3 = UnityEngine_Time__get_time((MethodInfo *)0x0);
  if (fVar3 - (__this->fields)._startSearch <= (enemy->fields).searchTime) {
    return;
  }
  __this_01 = (enemy->fields)._StateMachine_k__BackingField;
  newState = (HuntingEnemyState_o *)PatrolEnemyState__get_Instanse(method_00);
  if (__this_01 != (StateMachine_Enemy__o *)0x0) {
LAB_00e22f24:
    StateMachine<__Il2CppFullySharedGenericType>__ChangeState
              ((StateMachine_T__o *)__this_01,(State_T__o *)newState,
               _Method_StateMachine<Enemy>_ChangeState__);
    return;
  }
LAB_00e22f68:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SearchEnemyState$$ExitState  @ VA 0xE22F7C (file offset 0xE1EF7C)
// il2cpp signature: void SearchEnemyState__ExitState (SearchEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SearchEnemyState__ExitState(SearchEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  UnityEngine_Animator_o *__this_00;
  
  if ((bRam000000000205a08b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15754);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6242);
    bRam000000000205a08b = 1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Debug__Log(_StringLiteral_15754,(MethodInfo *)0x0);
  if ((enemy != (Enemy_o *)0x0) &&
     (__this_00 = (enemy->fields).animator, __this_00 != (UnityEngine_Animator_o *)0x0)) {
    UnityEngine_Animator__SetBool(__this_00,_StringLiteral_6242,false,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


