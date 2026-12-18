// Ghidra 11.4.2 decompilation of IL2CPP class ExtremePlayerSettings from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ExtremePlayerSettings$$.ctor  @ VA 0xE87ED0 (file offset 0xE83ED0)
// il2cpp signature: void ExtremePlayerSettings___ctor (ExtremePlayerSettings_o* __this, PlayerSettings_o* settings, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ExtremePlayerSettings___ctor
               (ExtremePlayerSettings_o *__this,PlayerSettings_o *settings,MethodInfo *method)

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



// ===== ExtremePlayerSettings$$get_LookDistance  @ VA 0xE88590 (file offset 0xE84590)
// il2cpp signature: float ExtremePlayerSettings__get_LookDistance (ExtremePlayerSettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float ExtremePlayerSettings__get_LookDistance(ExtremePlayerSettings_o *__this,MethodInfo *method)

{
  PlayerSettings_o *pPVar1;
  float fVar2;
  
  pPVar1 = (__this->fields)._settings;
  if (pPVar1 != (PlayerSettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e885a0. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pPVar1->klass[1]._1.image)(pPVar1,pPVar1->klass[1]._1.gc_desc);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ExtremePlayerSettings$$get_StepsDistance  @ VA 0xE885AC (file offset 0xE845AC)
// il2cpp signature: float ExtremePlayerSettings__get_StepsDistance (ExtremePlayerSettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float ExtremePlayerSettings__get_StepsDistance(ExtremePlayerSettings_o *__this,MethodInfo *method)

{
  PlayerSettings_o *pPVar1;
  float fVar2;
  
  pPVar1 = (__this->fields)._settings;
  if (pPVar1 != (PlayerSettings_o *)0x0) {
    fVar2 = (float)(*(code *)pPVar1->klass[1]._1.name)(pPVar1,pPVar1->klass[1]._1.namespaze);
    return fVar2 * 1.3;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ExtremePlayerSettings$$get_HearbeatDistance  @ VA 0xE885DC (file offset 0xE845DC)
// il2cpp signature: float ExtremePlayerSettings__get_HearbeatDistance (ExtremePlayerSettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float ExtremePlayerSettings__get_HearbeatDistance
                (ExtremePlayerSettings_o *__this,MethodInfo *method)

{
  PlayerSettings_o *pPVar1;
  float fVar2;
  
  pPVar1 = (__this->fields)._settings;
  if (pPVar1 != (PlayerSettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e885ec. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pPVar1->klass[1]._1.byval_arg.data)
                             (pPVar1,*(undefined8 *)&pPVar1->klass[1]._1.byval_arg.bits);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


