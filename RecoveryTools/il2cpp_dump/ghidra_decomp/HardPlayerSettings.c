// Ghidra 11.4.2 decompilation of IL2CPP class HardPlayerSettings from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== HardPlayerSettings$$.ctor  @ VA 0xE87E98 (file offset 0xE83E98)
// il2cpp signature: void HardPlayerSettings___ctor (HardPlayerSettings_o* __this, PlayerSettings_o* settings, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HardPlayerSettings___ctor
               (HardPlayerSettings_o *__this,PlayerSettings_o *settings,MethodInfo *method)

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



// ===== HardPlayerSettings$$get_LookDistance  @ VA 0xE885F8 (file offset 0xE845F8)
// il2cpp signature: float HardPlayerSettings__get_LookDistance (HardPlayerSettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float HardPlayerSettings__get_LookDistance(HardPlayerSettings_o *__this,MethodInfo *method)

{
  PlayerSettings_o *pPVar1;
  float fVar2;
  
  pPVar1 = (__this->fields)._settings;
  if (pPVar1 != (PlayerSettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e88608. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pPVar1->klass[1]._1.image)(pPVar1,pPVar1->klass[1]._1.gc_desc);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HardPlayerSettings$$get_StepsDistance  @ VA 0xE88614 (file offset 0xE84614)
// il2cpp signature: float HardPlayerSettings__get_StepsDistance (HardPlayerSettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float HardPlayerSettings__get_StepsDistance(HardPlayerSettings_o *__this,MethodInfo *method)

{
  PlayerSettings_o *pPVar1;
  float fVar2;
  
  pPVar1 = (__this->fields)._settings;
  if (pPVar1 != (PlayerSettings_o *)0x0) {
    fVar2 = (float)(*(code *)pPVar1->klass[1]._1.name)(pPVar1,pPVar1->klass[1]._1.namespaze);
    return fVar2 * 1.1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HardPlayerSettings$$get_HearbeatDistance  @ VA 0xE88644 (file offset 0xE84644)
// il2cpp signature: float HardPlayerSettings__get_HearbeatDistance (HardPlayerSettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float HardPlayerSettings__get_HearbeatDistance(HardPlayerSettings_o *__this,MethodInfo *method)

{
  PlayerSettings_o *pPVar1;
  float fVar2;
  
  pPVar1 = (__this->fields)._settings;
  if (pPVar1 != (PlayerSettings_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e88654. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    fVar2 = (float)(*(code *)pPVar1->klass[1]._1.byval_arg.data)
                             (pPVar1,*(undefined8 *)&pPVar1->klass[1]._1.byval_arg.bits);
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


