// Ghidra 11.4.2 decompilation of IL2CPP class LoadingMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== LoadingMenu$$Start  @ VA 0xE7DFD0 (file offset 0xE79FD0)
// il2cpp signature: void LoadingMenu__Start (LoadingMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LoadingMenu__Start(LoadingMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  System_Action_o *action;
  MethodInfo *in_x2;
  
  if ((bRam000000000205a485 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LoadingMenu_AllowSceneActivation__);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3145);
    bRam000000000205a485 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     ((MusicManager_o *)pIVar1[6].monitor != (MusicManager_o *)0x0)) {
    MusicManager__StopPlaying((MusicManager_o *)pIVar1[6].monitor,(MethodInfo *)0x0);
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[7].klass != (Il2CppClass *)0x0)) {
      SoundManager__Play((SoundManager_o *)pIVar1[7].klass,_StringLiteral_3145,in_x2);
      action = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
      System_Action___ctor();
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
        MonoBehaviourExtention__Invoke
                  ((UnityEngine_MonoBehaviour_o *)__this,action,
                   *(float *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x24),
                   (MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LoadingMenu$$Update  @ VA 0xE7E120 (file offset 0xE7A120)
// il2cpp signature: void LoadingMenu__Update (LoadingMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LoadingMenu__Update(LoadingMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *__this_00;
  long lVar3;
  UnityEngine_Transform_o *__this_01;
  UnityEngine_Vector3_o UVar4;
  
  if ((bRam000000000205a486 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a486 = 1;
  }
  __this_01 = (__this->fields).LoadingIcon;
  if (__this_01 != (UnityEngine_Transform_o *)0x0) {
    UVar4 = UnityEngine_Transform__get_eulerAngles(__this_01,(MethodInfo *)0x0);
    TransformExtention__SetEulerAngles
              (__this_01,0.0,0.0,UVar4.fields.z - (__this->fields).iconRotationSpeed,
               (MethodInfo *)0x0);
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) &&
       ((LevelManager_o *)pIVar2[5].monitor != (LevelManager_o *)0x0)) {
      bVar1 = LevelManager__LevelAsyncIsDone((LevelManager_o *)pIVar2[5].monitor,(MethodInfo *)0x0);
      if (!bVar1) {
        return;
      }
      __this_00 = UnityEngine_Component__get_gameObject
                            ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
        pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar2 != (Il2CppObject *)0x0) &&
           ((LevelManager_o *)pIVar2[5].monitor != (LevelManager_o *)0x0)) {
          LevelManager__StartLevelAsync((LevelManager_o *)pIVar2[5].monitor,(MethodInfo *)0x0);
          pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if ((pIVar2 != (Il2CppObject *)0x0) &&
             ((LevelManager_o *)pIVar2[5].monitor != (LevelManager_o *)0x0)) {
            LevelManager__LoadLevelAsync((LevelManager_o *)pIVar2[5].monitor,0,(MethodInfo *)0x0);
            pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if ((pIVar2 != (Il2CppObject *)0x0) &&
               ((LevelManager_o *)pIVar2[5].monitor != (LevelManager_o *)0x0)) {
              LevelManager__AllowLevelAsyncActivation
                        ((LevelManager_o *)pIVar2[5].monitor,(MethodInfo *)0x0);
              if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              if (cRam000000000205a0ca == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
                cRam000000000205a0ca = '\x01';
              }
              if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
                 (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 != 0)) {
                if (*(int *)(lVar3 + 0x10) != 1) {
                  return;
                }
                pIVar2 = Singleton<object>__get_Instance
                                   (_Method_Singleton<GameManager>_get_Instance__);
                if ((pIVar2 != (Il2CppObject *)0x0) &&
                   ((LevelManager_o *)pIVar2[5].monitor != (LevelManager_o *)0x0)) {
                  LevelManager__LoadFinalSceneAsync
                            ((LevelManager_o *)pIVar2[5].monitor,7,(MethodInfo *)0x0);
                  return;
                }
              }
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LoadingMenu$$AllowSceneActivation  @ VA 0xE7E2C8 (file offset 0xE7A2C8)
// il2cpp signature: void LoadingMenu__AllowSceneActivation (LoadingMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LoadingMenu__AllowSceneActivation(LoadingMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  
  if ((bRam000000000205a487 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a487 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     ((LevelManager_o *)pIVar1[5].monitor != (LevelManager_o *)0x0)) {
    LevelManager__AllowLevelAsyncActivation((LevelManager_o *)pIVar1[5].monitor,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LoadingMenu$$.ctor  @ VA 0xE7E320 (file offset 0xE7A320)
// il2cpp signature: void LoadingMenu___ctor (LoadingMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LoadingMenu___ctor(LoadingMenu_o *__this,MethodInfo *method)

{
  (__this->fields).iconRotationSpeed = 1.5;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


