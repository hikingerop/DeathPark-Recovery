// Ghidra 11.4.2 decompilation of IL2CPP class ExtremeEnemySettings from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ExtremeEnemySettings$$.ctor  @ VA 0xE87C80 (file offset 0xE83C80)
// il2cpp signature: void ExtremeEnemySettings___ctor (ExtremeEnemySettings_o* __this, EnemySettings_o* settings, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtremeEnemySettings___ctor
               (ExtremeEnemySettings_o *__this,EnemySettings_o *settings,MethodInfo *method)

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



// ===== ExtremeEnemySettings$$get_LookDistance  @ VA 0xE882BC (file offset 0xE842BC)
// il2cpp signature: float ExtremeEnemySettings__get_LookDistance (ExtremeEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float ExtremeEnemySettings__get_LookDistance(ExtremeEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.image)(pEVar1,pEVar1->klass[1]._1.gc_desc);
    return fVar2 * 1.3;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ExtremeEnemySettings$$get_LookAngle  @ VA 0xE882EC (file offset 0xE842EC)
// il2cpp signature: float ExtremeEnemySettings__get_LookAngle (ExtremeEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float ExtremeEnemySettings__get_LookAngle(ExtremeEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e882fc. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.name)(pEVar1,pEVar1->klass[1]._1.namespaze);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ExtremeEnemySettings$$get_StepsDistance  @ VA 0xE88308 (file offset 0xE84308)
// il2cpp signature: float ExtremeEnemySettings__get_StepsDistance (ExtremeEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float ExtremeEnemySettings__get_StepsDistance(ExtremeEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.byval_arg.data)
                             (pEVar1,*(undefined8 *)&pEVar1->klass[1]._1.byval_arg.bits);
    return fVar2 * 0.8;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ExtremeEnemySettings$$get_SpeedPatrol  @ VA 0xE88338 (file offset 0xE84338)
// il2cpp signature: float ExtremeEnemySettings__get_SpeedPatrol (ExtremeEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float ExtremeEnemySettings__get_SpeedPatrol(ExtremeEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.this_arg.data)
                             (pEVar1,*(undefined8 *)&pEVar1->klass[1]._1.this_arg.bits);
    return fVar2 * 1.3;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ExtremeEnemySettings$$get_SpeedHunting  @ VA 0xE88368 (file offset 0xE84368)
// il2cpp signature: float ExtremeEnemySettings__get_SpeedHunting (ExtremeEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float ExtremeEnemySettings__get_SpeedHunting(ExtremeEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.element_class)
                             (pEVar1,pEVar1->klass[1]._1.castClass);
    return fVar2 * 1.3;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


