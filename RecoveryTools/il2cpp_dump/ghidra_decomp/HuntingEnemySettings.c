// Ghidra 11.4.2 decompilation of IL2CPP class HuntingEnemySettings from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== HuntingEnemySettings$$.ctor  @ VA 0xE888B0 (file offset 0xE848B0)
// il2cpp signature: void HuntingEnemySettings___ctor (HuntingEnemySettings_o* __this, EnemySettings_o* settings, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HuntingEnemySettings___ctor
               (HuntingEnemySettings_o *__this,EnemySettings_o *settings,MethodInfo *method)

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



// ===== HuntingEnemySettings$$get_LookDistance  @ VA 0xE888E8 (file offset 0xE848E8)
// il2cpp signature: float HuntingEnemySettings__get_LookDistance (HuntingEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float HuntingEnemySettings__get_LookDistance(HuntingEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.image)(pEVar1,pEVar1->klass[1]._1.gc_desc);
    return fVar2 * 1.12;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HuntingEnemySettings$$get_LookAngle  @ VA 0xE88918 (file offset 0xE84918)
// il2cpp signature: float HuntingEnemySettings__get_LookAngle (HuntingEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float HuntingEnemySettings__get_LookAngle(HuntingEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e88928. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.name)(pEVar1,pEVar1->klass[1]._1.namespaze);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HuntingEnemySettings$$get_StepsDistance  @ VA 0xE88934 (file offset 0xE84934)
// il2cpp signature: float HuntingEnemySettings__get_StepsDistance (HuntingEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float HuntingEnemySettings__get_StepsDistance(HuntingEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e88944. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.byval_arg.data)
                             (pEVar1,*(undefined8 *)&pEVar1->klass[1]._1.byval_arg.bits);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HuntingEnemySettings$$get_SpeedPatrol  @ VA 0xE88950 (file offset 0xE84950)
// il2cpp signature: float HuntingEnemySettings__get_SpeedPatrol (HuntingEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float HuntingEnemySettings__get_SpeedPatrol(HuntingEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e88960. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.this_arg.data)
                             (pEVar1,*(undefined8 *)&pEVar1->klass[1]._1.this_arg.bits);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HuntingEnemySettings$$get_SpeedHunting  @ VA 0xE8896C (file offset 0xE8496C)
// il2cpp signature: float HuntingEnemySettings__get_SpeedHunting (HuntingEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float HuntingEnemySettings__get_SpeedHunting(HuntingEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e8897c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.element_class)
                             (pEVar1,pEVar1->klass[1]._1.castClass);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


