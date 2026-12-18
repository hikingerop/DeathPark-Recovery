// Ghidra 11.4.2 decompilation of IL2CPP class ManualControlEnemyState from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ManualControlEnemyState$$.ctor  @ VA 0xE2217C (file offset 0xE1E17C)
// il2cpp signature: void ManualControlEnemyState___ctor (ManualControlEnemyState_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ManualControlEnemyState___ctor(ManualControlEnemyState_o *__this,MethodInfo *method)

{
  if ((bRam000000000205a07b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf618);
    il2cpp_codegen_initialize_runtime_metadata(&Method_State<Enemy>__ctor__);
    bRam000000000205a07b = 1;
  }
  State<__Il2CppFullySharedGenericType>___ctor((State_T__o *)__this,_Method_State<Enemy>__ctor__);
  if (**(long **)(_DAT_01edf618 + 0xb8) == 0) {
    **(long **)(_DAT_01edf618 + 0xb8) = (long)__this;
  }
  return;
}



// ===== ManualControlEnemyState$$get_Instanse  @ VA 0xE221F8 (file offset 0xE1E1F8)
// il2cpp signature: ManualControlEnemyState_o* ManualControlEnemyState__get_Instanse (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

ManualControlEnemyState_o * ManualControlEnemyState__get_Instanse(MethodInfo *method)

{
  ManualControlEnemyState_o *pMVar1;
  undefined1 auVar2 [16];
  
  if ((bRam000000000205a07c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf618);
    bRam000000000205a07c = 1;
  }
  pMVar1 = (ManualControlEnemyState_o *)**(undefined8 **)(_DAT_01edf618 + 0xb8);
  if (pMVar1 == (ManualControlEnemyState_o *)0x0) {
    auVar2 = il2cpp_codegen_object_new();
    ManualControlEnemyState___ctor(auVar2._0_8_,auVar2._8_8_);
    pMVar1 = (ManualControlEnemyState_o *)**(undefined8 **)(_DAT_01edf618 + 0xb8);
  }
  return pMVar1;
}



// ===== ManualControlEnemyState$$EnterState  @ VA 0xE2225C (file offset 0xE1E25C)
// il2cpp signature: void ManualControlEnemyState__EnterState (ManualControlEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ManualControlEnemyState__EnterState
               (ManualControlEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  Enemy_o *extraout_x1;
  
  if ((bRam000000000205a07d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15743);
    bRam000000000205a07d = 1;
    enemy = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,enemy);
  }
  UnityEngine_Debug__Log(_StringLiteral_15743,(MethodInfo *)0x0);
  return;
}



// ===== ManualControlEnemyState$$UpdateState  @ VA 0xE222C4 (file offset 0xE1E2C4)
// il2cpp signature: void ManualControlEnemyState__UpdateState (ManualControlEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ManualControlEnemyState__UpdateState
               (ManualControlEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  return;
}



// ===== ManualControlEnemyState$$ExitState  @ VA 0xE222C8 (file offset 0xE1E2C8)
// il2cpp signature: void ManualControlEnemyState__ExitState (ManualControlEnemyState_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ManualControlEnemyState__ExitState
               (ManualControlEnemyState_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  Enemy_o *extraout_x1;
  
  if ((bRam000000000205a07e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15755);
    bRam000000000205a07e = 1;
    enemy = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,enemy);
  }
  UnityEngine_Debug__Log(_StringLiteral_15755,(MethodInfo *)0x0);
  return;
}


