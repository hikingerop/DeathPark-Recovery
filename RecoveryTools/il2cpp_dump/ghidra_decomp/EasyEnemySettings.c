// Ghidra 11.4.2 decompilation of IL2CPP class EasyEnemySettings from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EasyEnemySettings$$.ctor  @ VA 0xE87BD8 (file offset 0xE83BD8)
// il2cpp signature: void EasyEnemySettings___ctor (EasyEnemySettings_o* __this, EnemySettings_o* settings, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EasyEnemySettings___ctor
               (EasyEnemySettings_o *__this,EnemySettings_o *settings,MethodInfo *method)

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



// ===== EasyEnemySettings$$get_LookDistance  @ VA 0xE881E0 (file offset 0xE841E0)
// il2cpp signature: float EasyEnemySettings__get_LookDistance (EasyEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float EasyEnemySettings__get_LookDistance(EasyEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.image)(pEVar1,pEVar1->klass[1]._1.gc_desc);
    return fVar2 * 0.85;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EasyEnemySettings$$get_LookAngle  @ VA 0xE88210 (file offset 0xE84210)
// il2cpp signature: float EasyEnemySettings__get_LookAngle (EasyEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float EasyEnemySettings__get_LookAngle(EasyEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e88220. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.name)(pEVar1,pEVar1->klass[1]._1.namespaze);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EasyEnemySettings$$get_StepsDistance  @ VA 0xE8822C (file offset 0xE8422C)
// il2cpp signature: float EasyEnemySettings__get_StepsDistance (EasyEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float EasyEnemySettings__get_StepsDistance(EasyEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.byval_arg.data)
                             (pEVar1,*(undefined8 *)&pEVar1->klass[1]._1.byval_arg.bits);
    return fVar2 * 1.15;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EasyEnemySettings$$get_SpeedPatrol  @ VA 0xE8825C (file offset 0xE8425C)
// il2cpp signature: float EasyEnemySettings__get_SpeedPatrol (EasyEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float EasyEnemySettings__get_SpeedPatrol(EasyEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.this_arg.data)
                             (pEVar1,*(undefined8 *)&pEVar1->klass[1]._1.this_arg.bits);
    return fVar2 * 0.85;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EasyEnemySettings$$get_SpeedHunting  @ VA 0xE8828C (file offset 0xE8428C)
// il2cpp signature: float EasyEnemySettings__get_SpeedHunting (EasyEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float EasyEnemySettings__get_SpeedHunting(EasyEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.element_class)
                             (pEVar1,pEVar1->klass[1]._1.castClass);
    return fVar2 * 0.85;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


