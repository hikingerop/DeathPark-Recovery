// Ghidra 11.4.2 decompilation of IL2CPP class HardEnemySettings from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== HardEnemySettings$$.ctor  @ VA 0xE87C48 (file offset 0xE83C48)
// il2cpp signature: void HardEnemySettings___ctor (HardEnemySettings_o* __this, EnemySettings_o* settings, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HardEnemySettings___ctor
               (HardEnemySettings_o *__this,EnemySettings_o *settings,MethodInfo *method)

{
  int32_t iVar1;
  
  if (settings != (EnemySettings_o *)0x0) {
    iVar1 = (settings->fields)._SettingsType_k__BackingField;
    System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
    (__this->fields).super._SettingsType_k__BackingField = iVar1;
    (__this->fields)._settings = settings;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HardEnemySettings$$get_LookDistance  @ VA 0xE88398 (file offset 0xE84398)
// il2cpp signature: float HardEnemySettings__get_LookDistance (HardEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float HardEnemySettings__get_LookDistance(HardEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.image)(pEVar1,pEVar1->klass[1]._1.gc_desc);
    return fVar2 * 1.1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HardEnemySettings$$get_LookAngle  @ VA 0xE883C8 (file offset 0xE843C8)
// il2cpp signature: float HardEnemySettings__get_LookAngle (HardEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float HardEnemySettings__get_LookAngle(HardEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e883d8. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.name)(pEVar1,pEVar1->klass[1]._1.namespaze);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HardEnemySettings$$get_StepsDistance  @ VA 0xE883E4 (file offset 0xE843E4)
// il2cpp signature: float HardEnemySettings__get_StepsDistance (HardEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float HardEnemySettings__get_StepsDistance(HardEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.byval_arg.data)
                             (pEVar1,*(undefined8 *)&pEVar1->klass[1]._1.byval_arg.bits);
    return fVar2 * 0.9;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HardEnemySettings$$get_SpeedPatrol  @ VA 0xE88414 (file offset 0xE84414)
// il2cpp signature: float HardEnemySettings__get_SpeedPatrol (HardEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float HardEnemySettings__get_SpeedPatrol(HardEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.this_arg.data)
                             (pEVar1,*(undefined8 *)&pEVar1->klass[1]._1.this_arg.bits);
    return fVar2 * 1.1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HardEnemySettings$$get_SpeedHunting  @ VA 0xE88444 (file offset 0xE84444)
// il2cpp signature: float HardEnemySettings__get_SpeedHunting (HardEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float HardEnemySettings__get_SpeedHunting(HardEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.element_class)
                             (pEVar1,pEVar1->klass[1]._1.castClass);
    return fVar2 * 1.1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


