// Ghidra 11.4.2 decompilation of IL2CPP class MenuAudio from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== MenuAudio$$MenuSmallButtonSound  @ VA 0xE777DC (file offset 0xE737DC)
// il2cpp signature: void MenuAudio__MenuSmallButtonSound (MenuAudio_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MenuAudio__MenuSmallButtonSound(MenuAudio_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  Il2CppClass *__this_00;
  
  if ((bRam000000000205a4d0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15805);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6463);
    bRam000000000205a4d0 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    __this_00 = pIVar1[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_6463,sourceObject,true,
                         (MethodInfo *)0x0);
      if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      UnityEngine_Debug__Log(_StringLiteral_15805,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MenuAudio$$MenuButtonSound  @ VA 0xE84D04 (file offset 0xE80D04)
// il2cpp signature: void MenuAudio__MenuButtonSound (MenuAudio_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MenuAudio__MenuButtonSound(MenuAudio_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  Il2CppClass *__this_00;
  
  if ((bRam000000000205a4cf & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15804);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6461);
    bRam000000000205a4cf = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    __this_00 = pIVar1[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_6461,sourceObject,true,
                         (MethodInfo *)0x0);
      if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      UnityEngine_Debug__Log(_StringLiteral_15804,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MenuAudio$$.ctor  @ VA 0xE84DD4 (file offset 0xE80DD4)
// il2cpp signature: void MenuAudio___ctor (MenuAudio_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MenuAudio___ctor(MenuAudio_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


