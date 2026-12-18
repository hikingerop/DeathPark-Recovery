// Ghidra 11.4.2 decompilation of IL2CPP class EnemySettings from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EnemySettings$$.ctor  @ VA 0xE881B8 (file offset 0xE841B8)
// il2cpp signature: void EnemySettings___ctor (EnemySettings_o* __this, int32_t settingsType, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemySettings___ctor(EnemySettings_o *__this,int32_t settingsType,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields)._SettingsType_k__BackingField = settingsType;
  return;
}



// ===== EnemySettings$$get_SettingsType  @ VA 0xE88780 (file offset 0xE84780)
// il2cpp signature: int32_t EnemySettings__get_SettingsType (EnemySettings_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t EnemySettings__get_SettingsType(EnemySettings_o *__this,MethodInfo *method)

{
  return (__this->fields)._SettingsType_k__BackingField;
}



// ===== EnemySettings$$GetSettings  @ VA 0xE88788 (file offset 0xE84788)
// il2cpp signature: EnemySettings_o* EnemySettings__GetSettings (int32_t settingsType, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

EnemySettings_o * EnemySettings__GetSettings(int32_t settingsType,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  undefined8 *puVar2;
  
  if ((bRam000000000205a503 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbdb8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc168);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edcf50);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf150);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0028);
    il2cpp_codegen_initialize_runtime_metadata(&TentEnemySettings_TypeInfo);
    bRam000000000205a503 = 1;
    method = extraout_x1;
  }
  if ((uint)settingsType < 6) {
    puVar2 = *(undefined8 **)(&UNK_01d22a90 + (ulong)(uint)settingsType * 8);
  }
  else {
    puVar2 = (undefined8 *)&DAT_01edcf50;
  }
  pEVar1 = (EnemySettings_o *)il2cpp_codegen_object_new(*puVar2,method);
  System_Object___ctor((Il2CppObject *)pEVar1,(MethodInfo *)0x0);
  (pEVar1->fields)._SettingsType_k__BackingField = settingsType;
  pEVar1 = DifficultySettings__GetSettings(pEVar1,method_00);
  return pEVar1;
}


