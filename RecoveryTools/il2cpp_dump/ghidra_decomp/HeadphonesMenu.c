// Ghidra 11.4.2 decompilation of IL2CPP class HeadphonesMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== HeadphonesMenu$$Start  @ VA 0xE7C6E0 (file offset 0xE786E0)
// il2cpp signature: void HeadphonesMenu__Start (HeadphonesMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HeadphonesMenu__Start(HeadphonesMenu_o *__this,MethodInfo *method)

{
  uint uVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *extraout_x1_03;
  MethodInfo *extraout_x1_04;
  MethodInfo *extraout_x1_05;
  MethodInfo *extraout_x1_06;
  MethodInfo *extraout_x1_07;
  MethodInfo *extraout_x1_08;
  MethodInfo *in_x2;
  PaidSettings_c *pPVar2;
  
  if ((bRam000000000205a477 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a477 = 1;
    method = extraout_x1;
  }
  if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_02;
  }
  pPVar2 = (_SettingsManager_TypeInfo[2].fields._PaidSettings_k__BackingField)->klass;
  if (pPVar2 != (PaidSettings_c *)0x0) {
    if (*(char *)((long)&(pPVar2->_1).namespaze + 4) == '\0') {
LAB_00e7c800:
      HeadphonesMenu__ShowMainMenu(__this,method);
      return;
    }
    if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
      il2cpp_codegen_runtime_class_init();
      method = extraout_x1_03;
    }
    if (cRam000000000205a0c9 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
      cRam000000000205a0c9 = '\x01';
      method = extraout_x1_04;
    }
    if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
      il2cpp_codegen_runtime_class_init();
      method = extraout_x1_05;
    }
    if ((_SettingsManager_TypeInfo[2].fields._PaidSettings_k__BackingField)->klass !=
        (PaidSettings_c *)0x0) {
      uVar1 = SettingsManager__get_LaunchCount(_SettingsManager_TypeInfo,method);
      SettingsManager__set_LaunchCount((SettingsManager_o *)(ulong)uVar1,uVar1 + 1,in_x2);
      method = extraout_x1_06;
      if (cRam000000000205a0c9 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
        cRam000000000205a0c9 = '\x01';
        method = extraout_x1_07;
      }
      if (_SettingsManager_TypeInfo[3].fields._TimeShowLoading_k__BackingField == 0.0) {
        il2cpp_codegen_runtime_class_init();
        method = extraout_x1_08;
      }
      pPVar2 = (_SettingsManager_TypeInfo[2].fields._PaidSettings_k__BackingField)->klass;
      if (pPVar2 != (PaidSettings_c *)0x0) {
        *(undefined1 *)((long)&(pPVar2->_1).namespaze + 4) = 0;
        goto LAB_00e7c800;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HeadphonesMenu$$ShowMainMenu  @ VA 0xE7C814 (file offset 0xE78814)
// il2cpp signature: void HeadphonesMenu__ShowMainMenu (HeadphonesMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HeadphonesMenu__ShowMainMenu(HeadphonesMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  
  pUVar1 = UnityEngine_Component__get_gameObject
                     ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
    pUVar1 = (__this->fields).MainMenu;
    if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HeadphonesMenu$$ShowNextMenu  @ VA 0xE7C850 (file offset 0xE78850)
// il2cpp signature: void HeadphonesMenu__ShowNextMenu (HeadphonesMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HeadphonesMenu__ShowNextMenu(HeadphonesMenu_o *__this,MethodInfo *method)

{
  HeadphonesMenu__ShowMainMenu(__this,method);
  return;
}



// ===== HeadphonesMenu$$.ctor  @ VA 0xE7C854 (file offset 0xE78854)
// il2cpp signature: void HeadphonesMenu___ctor (HeadphonesMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HeadphonesMenu___ctor(HeadphonesMenu_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


