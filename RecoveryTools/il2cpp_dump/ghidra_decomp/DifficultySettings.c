// Ghidra 11.4.2 decompilation of IL2CPP class DifficultySettings from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== DifficultySettings$$GetSettings  @ VA 0xE87A68 (file offset 0xE83A68)
// il2cpp signature: EnemySettings_o* DifficultySettings__GetSettings (EnemySettings_o* settings, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

EnemySettings_o * DifficultySettings__GetSettings(EnemySettings_o *settings,MethodInfo *method)

{
  uint uVar1;
  EasyEnemySettings_o *pEVar2;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *in_x2;
  
  if ((bRam000000000205a4fd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd2d0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd6e8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddd40);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfcb0);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a4fd = 1;
    method = extraout_x1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
  }
  if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
    uVar1 = *(uint *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18);
    pEVar2 = (EasyEnemySettings_o *)settings;
    if ((int)uVar1 < 3) {
      if (uVar1 < 2) {
        pEVar2 = (EasyEnemySettings_o *)il2cpp_codegen_object_new(_DAT_01edd2d0);
        EasyEnemySettings___ctor(pEVar2,settings,in_x2);
      }
      else if (uVar1 == 2) {
        pEVar2 = (EasyEnemySettings_o *)il2cpp_codegen_object_new(_DAT_01edfcb0);
        NormalEnemySettings___ctor((NormalEnemySettings_o *)pEVar2,settings,in_x2);
      }
    }
    else if (uVar1 == 3) {
      pEVar2 = (EasyEnemySettings_o *)il2cpp_codegen_object_new(_DAT_01eddd40);
      HardEnemySettings___ctor((HardEnemySettings_o *)pEVar2,settings,in_x2);
    }
    else if (uVar1 == 4) {
      pEVar2 = (EasyEnemySettings_o *)il2cpp_codegen_object_new(_DAT_01edd6e8);
      ExtremeEnemySettings___ctor((ExtremeEnemySettings_o *)pEVar2,settings,in_x2);
    }
    return (EnemySettings_o *)pEVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== DifficultySettings$$GetSettings  @ VA 0xE87CB8 (file offset 0xE83CB8)
// il2cpp signature: PlayerSettings_o* DifficultySettings__GetSettings (PlayerSettings_o* settings, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

PlayerSettings_o * DifficultySettings__GetSettings(PlayerSettings_o *settings,MethodInfo *method)

{
  uint uVar1;
  EasyPlayerSettings_o *pEVar2;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *in_x2;
  
  if ((bRam000000000205a4fe & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd2d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd6f0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddd48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfcb8);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a4fe = 1;
    method = extraout_x1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
  }
  if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
    uVar1 = *(uint *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18);
    pEVar2 = (EasyPlayerSettings_o *)settings;
    if ((int)uVar1 < 3) {
      if (uVar1 < 2) {
        pEVar2 = (EasyPlayerSettings_o *)il2cpp_codegen_object_new(_DAT_01edd2d8);
        EasyPlayerSettings___ctor(pEVar2,settings,in_x2);
      }
      else if (uVar1 == 2) {
        pEVar2 = (EasyPlayerSettings_o *)il2cpp_codegen_object_new(_DAT_01edfcb8);
        NormalPlayerSettings___ctor((NormalPlayerSettings_o *)pEVar2,settings,in_x2);
      }
    }
    else if (uVar1 == 3) {
      pEVar2 = (EasyPlayerSettings_o *)il2cpp_codegen_object_new(_DAT_01eddd48);
      HardPlayerSettings___ctor((HardPlayerSettings_o *)pEVar2,settings,in_x2);
    }
    else if (uVar1 == 4) {
      pEVar2 = (EasyPlayerSettings_o *)il2cpp_codegen_object_new(_DAT_01edd6f0);
      ExtremePlayerSettings___ctor((ExtremePlayerSettings_o *)pEVar2,settings,in_x2);
    }
    return (PlayerSettings_o *)pEVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== DifficultySettings$$GetPlayerLives  @ VA 0xE87F08 (file offset 0xE83F08)
// il2cpp signature: int32_t DifficultySettings__GetPlayerLives (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t DifficultySettings__GetPlayerLives(MethodInfo *method)

{
  uint uVar1;
  int32_t iVar2;
  
  if ((bRam000000000205a4ff & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a4ff = 1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
    uVar1 = *(uint *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18);
    if (uVar1 < 5) {
      iVar2 = *(int32_t *)(&UNK_006630f8 + (ulong)uVar1 * 4);
    }
    else {
      iVar2 = 5;
    }
    return iVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== DifficultySettings$$GetPlayerSaves  @ VA 0xE87FB8 (file offset 0xE83FB8)
// il2cpp signature: int32_t DifficultySettings__GetPlayerSaves (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t DifficultySettings__GetPlayerSaves(MethodInfo *method)

{
  uint uVar1;
  int32_t iVar2;
  
  if ((bRam000000000205a500 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a500 = 1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
    uVar1 = *(uint *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18);
    if (uVar1 < 5) {
      iVar2 = *(int32_t *)(&UNK_0066310c + (ulong)uVar1 * 4);
    }
    else {
      iVar2 = 2;
    }
    return iVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== DifficultySettings$$UseHints  @ VA 0xE88068 (file offset 0xE84068)
// il2cpp signature: bool DifficultySettings__UseHints (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool DifficultySettings__UseHints(MethodInfo *method)

{
  if ((bRam000000000205a501 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a501 = 1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
    return *(int *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18) - 5U < 0xfffffffe;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== DifficultySettings$$GetCoinsCoeff  @ VA 0xE88108 (file offset 0xE84108)
// il2cpp signature: float DifficultySettings__GetCoinsCoeff (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float DifficultySettings__GetCoinsCoeff(MethodInfo *method)

{
  uint uVar1;
  float fVar2;
  
  if ((bRam000000000205a502 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a502 = 1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
    fVar2 = 1.0;
    uVar1 = *(int *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18) - 1;
    if (uVar1 < 4) {
      fVar2 = *(float *)(&UNK_0062c5e0 + (ulong)uVar1 * 4);
    }
    return fVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


