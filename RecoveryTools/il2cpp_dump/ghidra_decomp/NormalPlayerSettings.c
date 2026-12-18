// Ghidra 11.4.2 decompilation of IL2CPP class NormalPlayerSettings from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== NormalPlayerSettings$$.ctor  @ VA 0xE87E60 (file offset 0xE83E60)
// il2cpp signature: void NormalPlayerSettings___ctor (NormalPlayerSettings_o* __this, PlayerSettings_o* settings, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void NormalPlayerSettings___ctor
               (NormalPlayerSettings_o *__this,PlayerSettings_o *settings,MethodInfo *method)

{
  int32_t iVar1;
  
  if (settings != (PlayerSettings_o *)0x0) {
    iVar1 = (settings->fields)._SettingsType_k__BackingField;
    System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
    (__this->fields).super._SettingsType_k__BackingField = iVar1;
    (__this->fields)._settings = settings;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== NormalPlayerSettings$$get_LookDistance  @ VA 0xE88660 (file offset 0xE84660)
// il2cpp signature: float NormalPlayerSettings__get_LookDistance (NormalPlayerSettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float NormalPlayerSettings__get_LookDistance(NormalPlayerSettings_o *__this,MethodInfo *method)

{
  PlayerSettings_o *pPVar1;
  float fVar2;
  
  pPVar1 = (__this->fields)._settings;
  if (pPVar1 != (PlayerSettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e88670. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pPVar1->klass[1]._1.image)(pPVar1,pPVar1->klass[1]._1.gc_desc);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== NormalPlayerSettings$$get_StepsDistance  @ VA 0xE8867C (file offset 0xE8467C)
// il2cpp signature: float NormalPlayerSettings__get_StepsDistance (NormalPlayerSettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float NormalPlayerSettings__get_StepsDistance(NormalPlayerSettings_o *__this,MethodInfo *method)

{
  PlayerSettings_o *pPVar1;
  float fVar2;
  
  pPVar1 = (__this->fields)._settings;
  if (pPVar1 != (PlayerSettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e8868c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pPVar1->klass[1]._1.name)(pPVar1,pPVar1->klass[1]._1.namespaze);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== NormalPlayerSettings$$get_HearbeatDistance  @ VA 0xE88698 (file offset 0xE84698)
// il2cpp signature: float NormalPlayerSettings__get_HearbeatDistance (NormalPlayerSettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float NormalPlayerSettings__get_HearbeatDistance(NormalPlayerSettings_o *__this,MethodInfo *method)

{
  PlayerSettings_o *pPVar1;
  float fVar2;
  
  pPVar1 = (__this->fields)._settings;
  if (pPVar1 != (PlayerSettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e886a8. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pPVar1->klass[1]._1.byval_arg.data)
                             (pPVar1,*(undefined8 *)&pPVar1->klass[1]._1.byval_arg.bits);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


