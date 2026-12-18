// Ghidra 11.4.2 decompilation of IL2CPP class PlayerSettings from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== PlayerSettings$$.ctor  @ VA 0xE88500 (file offset 0xE84500)
// il2cpp signature: void PlayerSettings___ctor (PlayerSettings_o* __this, int32_t settingsType, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerSettings___ctor(PlayerSettings_o *__this,int32_t settingsType,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields)._SettingsType_k__BackingField = settingsType;
  return;
}



// ===== PlayerSettings$$get_SettingsType  @ VA 0xE88B88 (file offset 0xE84B88)
// il2cpp signature: int32_t PlayerSettings__get_SettingsType (PlayerSettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t PlayerSettings__get_SettingsType(PlayerSettings_o *__this,MethodInfo *method)

{
  return (__this->fields)._SettingsType_k__BackingField;
}



// ===== PlayerSettings$$GetSettings  @ VA 0xE88B90 (file offset 0xE84B90)
// il2cpp signature: PlayerSettings_o* PlayerSettings__GetSettings (int32_t settingsType, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

PlayerSettings_o * PlayerSettings__GetSettings(int32_t settingsType,MethodInfo *method)

{
  PlayerSettings_o *pPVar1;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  undefined8 *puVar2;
  
  if ((bRam000000000205a504 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbdc0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc178);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edcf98);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf168);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0038);
    il2cpp_codegen_initialize_runtime_metadata(&TentPlayerSettings_TypeInfo);
    bRam000000000205a504 = 1;
    method = extraout_x1;
  }
  if ((uint)settingsType < 6) {
    puVar2 = *(undefined8 **)(&UNK_01d22ac0 + (ulong)(uint)settingsType * 8);
  }
  else {
    puVar2 = (undefined8 *)&DAT_01edcf98;
  }
  pPVar1 = (PlayerSettings_o *)il2cpp_codegen_object_new(*puVar2,method);
  System_Object___ctor((Il2CppObject *)pPVar1,(MethodInfo *)0x0);
  (pPVar1->fields)._SettingsType_k__BackingField = settingsType;
  pPVar1 = DifficultySettings__GetSettings(pPVar1,method_00);
  return pPVar1;
}


