// Ghidra 11.4.2 decompilation of IL2CPP class NormalEnemySettings from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== NormalEnemySettings$$.ctor  @ VA 0xE87C10 (file offset 0xE83C10)
// il2cpp signature: void NormalEnemySettings___ctor (NormalEnemySettings_o* __this, EnemySettings_o* settings, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void NormalEnemySettings___ctor
               (NormalEnemySettings_o *__this,EnemySettings_o *settings,MethodInfo *method)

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



// ===== NormalEnemySettings$$get_LookDistance  @ VA 0xE88474 (file offset 0xE84474)
// il2cpp signature: float NormalEnemySettings__get_LookDistance (NormalEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float NormalEnemySettings__get_LookDistance(NormalEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e88484. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.image)(pEVar1,pEVar1->klass[1]._1.gc_desc);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== NormalEnemySettings$$get_LookAngle  @ VA 0xE88490 (file offset 0xE84490)
// il2cpp signature: float NormalEnemySettings__get_LookAngle (NormalEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float NormalEnemySettings__get_LookAngle(NormalEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e884a0. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.name)(pEVar1,pEVar1->klass[1]._1.namespaze);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== NormalEnemySettings$$get_StepsDistance  @ VA 0xE884AC (file offset 0xE844AC)
// il2cpp signature: float NormalEnemySettings__get_StepsDistance (NormalEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float NormalEnemySettings__get_StepsDistance(NormalEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e884bc. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.byval_arg.data)
                             (pEVar1,*(undefined8 *)&pEVar1->klass[1]._1.byval_arg.bits);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== NormalEnemySettings$$get_SpeedPatrol  @ VA 0xE884C8 (file offset 0xE844C8)
// il2cpp signature: float NormalEnemySettings__get_SpeedPatrol (NormalEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float NormalEnemySettings__get_SpeedPatrol(NormalEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e884d8. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.this_arg.data)
                             (pEVar1,*(undefined8 *)&pEVar1->klass[1]._1.this_arg.bits);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== NormalEnemySettings$$get_SpeedHunting  @ VA 0xE884E4 (file offset 0xE844E4)
// il2cpp signature: float NormalEnemySettings__get_SpeedHunting (NormalEnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float NormalEnemySettings__get_SpeedHunting(NormalEnemySettings_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  float fVar2;
  
  pEVar1 = (__this->fields)._settings;
  if (pEVar1 != (EnemySettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e884f4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pEVar1->klass[1]._1.element_class)
                             (pEVar1,pEVar1->klass[1]._1.castClass);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


