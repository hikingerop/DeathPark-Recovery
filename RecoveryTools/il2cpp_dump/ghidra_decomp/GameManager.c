// Ghidra 11.4.2 decompilation of IL2CPP class GameManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== GameManager$$RestartGame  @ VA 0xE5FF8C (file offset 0xE5BF8C)
// il2cpp signature: void GameManager__RestartGame (GameManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager__RestartGame(GameManager_o *__this,MethodInfo *method)

{
  PlayerManager_o *__this_00;
  EnemyManager_o *__this_01;
  InventoryManager_o *__this_02;
  MusicManager_o *__this_03;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *method_02;
  MethodInfo *in_x3;
  LevelManager_o *pLVar1;
  
  if ((bRam000000000205a342 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6457);
    bRam000000000205a342 = 1;
  }
  __this_00 = (__this->fields).Player;
  if (__this_00 != (PlayerManager_o *)0x0) {
    PlayerManager__Remove(__this_00,(MethodInfo *)0x0);
    __this_01 = (__this->fields).Enemy;
    if (__this_01 != (EnemyManager_o *)0x0) {
      EnemyManager__Remove(__this_01,method_00);
      pLVar1 = (__this->fields).Level;
      if (pLVar1 != (LevelManager_o *)0x0) {
        (pLVar1->fields)._PlayerLevel_k__BackingField = (PlayerLevel_o *)0x0;
        (pLVar1->fields)._mainScene = (SceneInfo_o *)0x0;
        (pLVar1->fields)._playerNextLevel = (PlayerLevel_o *)0x0;
        (pLVar1->fields)._sceneLoadingOperations =
             (System_Collections_Generic_List_AsyncOperation__o *)0x0;
        (pLVar1->fields)._sceneCount = 0;
        (pLVar1->fields)._loadedSceneCount = 0;
        (pLVar1->fields)._finalScene = (LevelBase_o *)0x0;
        (pLVar1->fields)._currentLevelAsync = (LevelBase_o *)0x0;
        (pLVar1->fields)._CurrentLevel_k__BackingField = (LevelBase_o *)0x0;
        (pLVar1->fields)._playerLevelAsync = (PlayerLevel_o *)0x0;
        __this_02 = (__this->fields).Inventory;
        if (__this_02 != (InventoryManager_o *)0x0) {
          InventoryManager__Clear(__this_02,method_01);
          __this_03 = (__this->fields).Music;
          if (__this_03 != (MusicManager_o *)0x0) {
            MusicManager__Play(__this_03,_StringLiteral_6457,false,in_x3);
            pLVar1 = (__this->fields).Level;
            if (pLVar1 != (LevelManager_o *)0x0) {
              LevelManager__LoadMenu(pLVar1,method_02);
              return;
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameManager$$get_WasAdsConfirm  @ VA 0xE606B0 (file offset 0xE5C6B0)
// il2cpp signature: bool GameManager__get_WasAdsConfirm (GameManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GameManager__get_WasAdsConfirm(GameManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._WasAdsConfirm_k__BackingField;
}



// ===== GameManager$$set_WasAdsConfirm  @ VA 0xE606B8 (file offset 0xE5C6B8)
// il2cpp signature: void GameManager__set_WasAdsConfirm (GameManager_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager__set_WasAdsConfirm(GameManager_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._WasAdsConfirm_k__BackingField = value;
  return;
}



// ===== GameManager$$get_WasRewardedMenu  @ VA 0xE606C0 (file offset 0xE5C6C0)
// il2cpp signature: bool GameManager__get_WasRewardedMenu (GameManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GameManager__get_WasRewardedMenu(GameManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._WasRewardedMenu_k__BackingField;
}



// ===== GameManager$$set_WasRewardedMenu  @ VA 0xE606C8 (file offset 0xE5C6C8)
// il2cpp signature: void GameManager__set_WasRewardedMenu (GameManager_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager__set_WasRewardedMenu(GameManager_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._WasRewardedMenu_k__BackingField = value;
  return;
}



// ===== GameManager$$ShowMenuRewarded  @ VA 0xE606D0 (file offset 0xE5C6D0)
// il2cpp signature: void GameManager__ShowMenuRewarded (GameManager_o* __this, System_String_o* placement, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager__ShowMenuRewarded
               (GameManager_o *__this,System_String_o *placement,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  routine = GameManager__WaitMenuRewarded(__this,placement,method);
  (__this->fields).rewMenuCoroutine = routine;
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== GameManager$$WaitMenuRewarded  @ VA 0xE606F4 (file offset 0xE5C6F4)
// il2cpp signature: System_Collections_IEnumerator_o* GameManager__WaitMenuRewarded (GameManager_o* __this, System_String_o* placement, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
GameManager__WaitMenuRewarded(GameManager_o *__this,System_String_o *placement,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a343 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&GameManager_<WaitMenuRewarded>d__34_TypeInfo);
    bRam000000000205a343 = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_GameManager_<WaitMenuRewarded>d__34_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  __this_00[2].monitor = placement;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== GameManager$$StopMenuRewarded  @ VA 0xE60760 (file offset 0xE5C760)
// il2cpp signature: void GameManager__StopMenuRewarded (GameManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager__StopMenuRewarded(GameManager_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  routine = (__this->fields).rewMenuCoroutine;
  if (routine != (System_Collections_IEnumerator_o *)0x0) {
    UnityEngine_MonoBehaviour__StopCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== GameManager.<WaitMenuRewarded>d__34$$.ctor  @ VA 0xE60774 (file offset 0xE5C774)
// il2cpp signature: void GameManager__WaitMenuRewarded_d__34___ctor (GameManager__WaitMenuRewarded_d__34_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager_<WaitMenuRewarded>d__34___ctor
               (GameManager__WaitMenuRewarded_d__34_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== GameManager$$Start  @ VA 0xE6079C (file offset 0xE5C79C)
// il2cpp signature: void GameManager__Start (GameManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager__Start(GameManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  System_Threading_Tasks_Task_bool__o *__this_00;
  PaidSettings_o *__this_01;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  System_Func_Task_TResult___TNewResult__o *continuationFunction;
  
  if ((bRam000000000205a344 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc500);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed77c8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<bool>_ContinueWith<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameManager_<>c_<Start>b__35_0__);
    il2cpp_codegen_initialize_runtime_metadata(&GameManager_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Vibration_VibrationManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15766);
    bRam000000000205a344 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_15766,(MethodInfo *)0x0);
  UnityEngine_Screen__set_sleepTimeout(-1,(MethodInfo *)0x0);
  if (*(int *)(_Vibration_VibrationManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a3d9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&Vibration_VibrationManager_TypeInfo);
    cRam000000000205a3d9 = '\x01';
  }
  if (*(int *)(_Vibration_VibrationManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if ((Vibration_VibrationManager_o *)**(undefined8 **)(_Vibration_VibrationManager_TypeInfo + 0xb8)
      != (Vibration_VibrationManager_o *)0x0) {
    Vibration_VibrationManager__Initialize
              ((Vibration_VibrationManager_o *)
               **(undefined8 **)(_Vibration_VibrationManager_TypeInfo + 0xb8),(MethodInfo *)0x0);
    if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a2d4 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
      cRam000000000205a2d4 = '\x01';
    }
    if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if ((SaveLoadManager_o *)**(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8) !=
        (SaveLoadManager_o *)0x0) {
      SaveLoadManager__LoadSkin
                ((SaveLoadManager_o *)**(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8),
                 (MethodInfo *)0x0);
      if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo + 0xe4) == 0)
      {
        il2cpp_codegen_runtime_class_init();
      }
      EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__Initialize((MethodInfo *)0x0);
      if (cRam000000000205a2d4 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
        cRam000000000205a2d4 = '\x01';
      }
      if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if ((SaveLoadManager_o *)**(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8) !=
          (SaveLoadManager_o *)0x0) {
        SaveLoadManager__LoadGeneral
                  ((SaveLoadManager_o *)**(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8),
                   (MethodInfo *)0x0);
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
        if ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8) !=
            (SettingsManager_o *)0x0) {
          bVar1 = SettingsManager__get_UseGooglePlayGames
                            ((SettingsManager_o *)
                             **(undefined8 **)(_SettingsManager_TypeInfo + 0xb8),(MethodInfo *)0x0);
          if (bVar1) {
            if (*(int *)(_DAT_01edc500 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            if (cRam000000000205a3da == '\0') {
              il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc500);
              cRam000000000205a3da = '\x01';
            }
            if (*(int *)(_DAT_01edc500 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            if ((CloudData_CloudDataManager_o *)**(undefined8 **)(_DAT_01edc500 + 0xb8) ==
                (CloudData_CloudDataManager_o *)0x0) goto LAB_00e60b7c;
            __this_00 = CloudData_CloudDataManager__TryEnable
                                  ((CloudData_CloudDataManager_o *)
                                   **(undefined8 **)(_DAT_01edc500 + 0xb8),(MethodInfo *)0x0);
            if (*(int *)(_GameManager_<>c_TypeInfo + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init(_GameManager_<>c_TypeInfo);
            }
            continuationFunction =
                 *(System_Func_Task_TResult___TNewResult__o **)
                  (*(long *)(_GameManager_<>c_TypeInfo + 0xb8) + 8);
            if (continuationFunction == (System_Func_Task_TResult___TNewResult__o *)0x0) {
              if (*(int *)(_GameManager_<>c_TypeInfo + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init(_GameManager_<>c_TypeInfo);
              }
              continuationFunction =
                   (System_Func_Task_TResult___TNewResult__o *)
                   il2cpp_codegen_object_new(_DAT_01ed77c8);
              System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
              *(System_Func_Task_TResult___TNewResult__o **)
               (*(long *)(_GameManager_<>c_TypeInfo + 0xb8) + 8) = continuationFunction;
            }
            if (__this_00 == (System_Threading_Tasks_Task_bool__o *)0x0) goto LAB_00e60b7c;
            System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__ContinueWith<__Il2CppFullySharedGenericType>
                      ((System_Threading_Tasks_Task_TResult__o *)__this_00,continuationFunction,
                       _Method_System_Threading_Tasks_Task<bool>_ContinueWith<bool>__);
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
          if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) &&
             (__this_01 = *(PaidSettings_o **)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x38)
             , __this_01 != (PaidSettings_o *)0x0)) {
            PaidSettings__Init(__this_01,(MethodInfo *)0x0);
            GameManager__StartGame(__this,method_00);
            return;
          }
        }
      }
    }
  }
LAB_00e60b7c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameManager$$StartGame  @ VA 0xE60B80 (file offset 0xE5CB80)
// il2cpp signature: void GameManager__StartGame (GameManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager__StartGame(GameManager_o *__this,MethodInfo *method)

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o SStack_80;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_60;
  System_Runtime_CompilerServices_IAsyncStateMachine_o *pSStack_50;
  System_Action_o *pSStack_48;
  System_Threading_Tasks_Task_o *pSStack_40;
  GameManager_o *pGStack_38;
  undefined8 uStack_30;
  
  if ((bRam000000000205a346 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<GameManager_<StartGame>d__37>__
              );
    bRam000000000205a346 = 1;
  }
  uStack_30 = 0;
  pSStack_48 = (System_Action_o *)0x0;
  pSStack_50 = (System_Runtime_CompilerServices_IAsyncStateMachine_o *)0x0;
  pGStack_38 = (GameManager_o *)0x0;
  pSStack_40 = (System_Threading_Tasks_Task_o *)0x0;
  UStack_60.monitor = (void *)0x0;
  UStack_60.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Create(&SStack_80,(MethodInfo *)0x0);
  pSStack_50 = SStack_80.fields.m_coreState.fields.m_stateMachine;
  UStack_60.monitor = SStack_80.fields.m_synchronizationContext;
  pSStack_40 = SStack_80.fields.m_task;
  pSStack_48 = SStack_80.fields.m_coreState.fields.m_defaultContextAction;
  UStack_60.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_60.klass._4_4_,0xffffffff);
  pGStack_38 = __this;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o *)((ulong)&UStack_60 | 8),
             &UStack_60,
             _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<GameManager_<StartGame>d__37>__
            );
  return;
}



// ===== GameManager$$GetPlayerInfoCallback  @ VA 0xE60C10 (file offset 0xE5CC10)
// il2cpp signature: void GameManager__GetPlayerInfoCallback (GameManager_o* __this, bool result, System_String_o* message, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager__GetPlayerInfoCallback
               (GameManager_o *__this,bool result,System_String_o *message,MethodInfo *method)

{
  bool bVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  Il2CppObject *message_00;
  long lVar2;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  Il2CppMethodPointer pIStack_28;
  
  if ((bRam000000000205a345 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_JsonHelper_GetResponse<PlayerResponseModel>__);
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    bRam000000000205a345 = 1;
  }
  if (!result) {
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log((Il2CppObject *)message,(MethodInfo *)0x0);
    return;
  }
  UVar3 = JsonHelper__GetResponse<__Il2CppFullySharedGenericType>
                    (message,(MethodInfo_F2FE54 *)&stack0xffffffffffffffd8);
  __this_00 = UVar3.klass;
  if (pIStack_28 == (Il2CppMethodPointer)0x0) goto LAB_00e60ed0;
  if (*(int *)(pIStack_28 + 0x10) == 0) {
    lVar2 = *(long *)(pIStack_28 + 0x20);
    if ((lVar2 != 0) &&
       (bVar1 = System_String__IsNullOrEmpty(*(System_String_o **)(lVar2 + 0x38),(MethodInfo *)0x0),
       !bVar1)) {
      if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (cRam000000000205a2d4 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
        cRam000000000205a2d4 = '\x01';
      }
      if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                  **(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8);
      if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
        SaveLoadManager__SaveGeneral
                  ((SaveLoadManager_o *)__this_00,*(System_String_o **)(lVar2 + 0x38),
                   (MethodInfo *)0x0);
        if (cRam000000000205a2d4 == '\0') {
          il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
          cRam000000000205a2d4 = '\x01';
        }
        if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                    **(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8);
        if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
          SaveLoadManager__LoadGeneral((SaveLoadManager_o *)__this_00,(MethodInfo *)0x0);
          if (cRam000000000205a2d4 == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
            cRam000000000205a2d4 = '\x01';
          }
          if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                      **(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8);
          if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
            bVar1 = SaveLoadManager__ExistsSaveFile
                              ((SaveLoadManager_o *)__this_00,(MethodInfo *)0x0);
            if ((!bVar1) &&
               (bVar1 = System_String__IsNullOrEmpty
                                  (*(System_String_o **)(lVar2 + 0x40),(MethodInfo *)0x0), !bVar1))
            {
              if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                          func_0x00e6d6fc(0);
              if (__this_00 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)
              goto LAB_00e60ed0;
              SaveLoadManager__Save
                        ((SaveLoadManager_o *)__this_00,*(System_String_o **)(lVar2 + 0x40),
                         (MethodInfo *)0x0);
            }
            if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            if (cRam000000000205a2d4 == '\0') {
              il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
              cRam000000000205a2d4 = '\x01';
            }
            if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                        **(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8);
            if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
              bVar1 = SaveLoadManager__ExistsSkinFile
                                ((SaveLoadManager_o *)__this_00,(MethodInfo *)0x0);
              if (bVar1) {
                return;
              }
              bVar1 = System_String__IsNullOrEmpty
                                (*(System_String_o **)(lVar2 + 0x48),(MethodInfo *)0x0);
              if (bVar1) {
                return;
              }
              if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                          func_0x00e6d6fc(0);
              if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
                SaveLoadManager__SaveSkin
                          ((SaveLoadManager_o *)__this_00,*(System_String_o **)(lVar2 + 0x48),
                           (MethodInfo *)0x0);
                __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                            func_0x00e6d6fc(0);
                if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
                  SaveLoadManager__LoadSkin((SaveLoadManager_o *)__this_00,(MethodInfo *)0x0);
                  return;
                }
              }
            }
          }
        }
      }
LAB_00e60ed0:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(__this_00);
    }
  }
  else {
    message_00 = *(Il2CppObject **)(pIStack_28 + 0x18);
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edce48,UVar3.monitor);
    }
    UnityEngine_Debug__Log(message_00,(MethodInfo *)0x0);
  }
  return;
}



// ===== GameManager$$OnLevelLoaded  @ VA 0xE60ED4 (file offset 0xE5CED4)
// il2cpp signature: void GameManager__OnLevelLoaded (GameManager_o* __this, Il2CppObject* sender, LevelEventArgs_o* args, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager__OnLevelLoaded
               (GameManager_o *__this,Il2CppObject *sender,LevelEventArgs_o *args,MethodInfo *method
               )

{
  uint level;
  HintManager_o *__this_00;
  TargetManager_o *__this_01;
  PlayerManager_o *pPVar1;
  EnemyManager_o *__this_02;
  MusicManager_o *pMVar2;
  int32_t iVar3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *method_00;
  MethodInfo *method_01;
  MethodInfo *pMVar4;
  MethodInfo_F25B98 *method_02;
  PlayerLevel_o *pPVar5;
  undefined8 *puVar6;
  long lVar7;
  EventManager_o *pEVar8;
  ulong uVar9;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_24;
  
  pMVar4 = (MethodInfo *)args;
  if ((bRam000000000205a347 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2552);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8753);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4605);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7286);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8791);
    bRam000000000205a347 = 1;
  }
  if ((args == (LevelEventArgs_o *)0x0) ||
     (pPVar5 = (args->fields).playerLevel, pPVar5 == (PlayerLevel_o *)0x0)) goto LAB_00e6128c;
  level = (pPVar5->fields).level;
  uVar9 = (ulong)level;
  if ((__this->fields).editorMode != false) {
    __this_00 = (__this->fields).Hint;
    if (__this_00 != (HintManager_o *)0x0) {
      HintManager__Test(__this_00,_StringLiteral_4605,pMVar4);
      __this_01 = (__this->fields).Target;
      if (__this_01 != (TargetManager_o *)0x0) {
        TargetManager__Test(__this_01,_StringLiteral_8753,(MethodInfo *)0x0);
        pPVar1 = (__this->fields).Player;
        if (level < 5) {
          iVar3 = *(int32_t *)(&UNK_006630e4 + uVar9 * 4);
        }
        else {
          iVar3 = 0;
        }
        if (pPVar1 != (PlayerManager_o *)0x0) {
          pMVar4 = (MethodInfo *)Elf64_Ehdr_00000000.e_ident_magic_str;
          PlayerManager__Create(pPVar1,8,iVar3,true,(MethodInfo *)0x0);
          __this_02 = (__this->fields).Enemy;
          if (level < 5) {
            iVar3 = *(int32_t *)(&UNK_006630e4 + uVar9 * 4);
          }
          else {
            iVar3 = 0;
          }
          if (__this_02 != (EnemyManager_o *)0x0) {
            EnemyManager__Create(__this_02,0,iVar3,pMVar4);
            return;
          }
        }
      }
    }
    goto LAB_00e6128c;
  }
  pPVar1 = (__this->fields).Player;
  if (level < 5) {
    iVar3 = *(int32_t *)(&UNK_006630e4 + uVar9 * 4);
  }
  else {
    iVar3 = 0;
  }
  if (pPVar1 == (PlayerManager_o *)0x0) goto LAB_00e6128c;
  method_02 = (MethodInfo_F25B98 *)0x0;
  pMVar4 = (MethodInfo *)(ulong)(level != 4);
  PlayerManager__Create(pPVar1,(pPVar5->fields).startPoint,iVar3,level != 4,(MethodInfo *)0x0);
  pPVar1 = (__this->fields).Player;
  if (pPVar1 == (PlayerManager_o *)0x0) goto LAB_00e6128c;
  method_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  PlayerManager__SetActiveOnlyCamera(pPVar1,false,(MethodInfo *)0x0);
  GameManager__CreateEnemy(__this,level,(MethodInfo *)method_00);
  if ((int)level < 3) {
    if (level == 0) {
      pMVar2 = (__this->fields).Music;
      if (pMVar2 == (MusicManager_o *)0x0) goto LAB_00e6128c;
      method_01 = (MethodInfo *)0x0;
      MusicManager__Play(pMVar2,_StringLiteral_7286,false,pMVar4);
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pEVar8 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
      }
      lVar7 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if ((lVar7 == 0) || (pEVar8 == (EventManager_o *)0x0)) goto LAB_00e6128c;
      EventManager__SendEvent(pEVar8,*(System_String_o **)(lVar7 + 0xb8),method_01);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar7 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if ((lVar7 == 0) ||
         ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8) == (EventManager_o *)0x0))
      goto LAB_00e6128c;
      method_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffdc
      ;
      uStack_24 = 1;
      eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
      eventParam.klass = method_00;
      EventManager__SendEvent<__Il2CppFullySharedGenericType>
                ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8),
                 *(System_String_o **)(lVar7 + 0x90),eventParam,method_02);
    }
    else if (level == 1) {
      pMVar2 = (__this->fields).Music;
      if (pMVar2 == (MusicManager_o *)0x0) goto LAB_00e6128c;
      puVar6 = (undefined8 *)&StringLiteral_2552;
      goto LAB_00e611e4;
    }
  }
  else {
    if (level == 3) {
      pMVar2 = (__this->fields).Music;
      if (pMVar2 == (MusicManager_o *)0x0) goto LAB_00e6128c;
      puVar6 = (undefined8 *)&StringLiteral_8791;
    }
    else {
      if (level != 4) goto LAB_00e611f0;
      pMVar2 = (__this->fields).Music;
      if (pMVar2 == (MusicManager_o *)0x0) goto LAB_00e6128c;
      puVar6 = (undefined8 *)&StringLiteral_7286;
    }
LAB_00e611e4:
    method_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
    MusicManager__Play(pMVar2,(System_String_o *)*puVar6,false,pMVar4);
  }
LAB_00e611f0:
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pEVar8 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar7 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if ((lVar7 != 0) && (pEVar8 != (EventManager_o *)0x0)) {
    EventManager__SendEvent(pEVar8,*(System_String_o **)(lVar7 + 0xc0),(MethodInfo *)method_00);
    return;
  }
LAB_00e6128c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameManager$$GetSettingsType  @ VA 0xE61464 (file offset 0xE5D464)
// il2cpp signature: int32_t GameManager__GetSettingsType (GameManager_o* __this, int32_t level, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t GameManager__GetSettingsType(GameManager_o *__this,int32_t level,MethodInfo *method)

{
  if ((uint)level < 5) {
    return *(int32_t *)(&UNK_006630e4 + (ulong)(uint)level * 4);
  }
  return 0;
}



// ===== GameManager$$CreateEnemy  @ VA 0xE61484 (file offset 0xE5D484)
// il2cpp signature: void GameManager__CreateEnemy (GameManager_o* __this, int32_t level, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager__CreateEnemy(GameManager_o *__this,int32_t level,MethodInfo *method)

{
  EnemyManager_o *pEVar1;
  int32_t startPoint;
  MethodInfo *method_00;
  MethodInfo *extraout_x1;
  int32_t settingsType;
  MethodInfo *in_x3;
  long lVar2;
  
  method_00 = (MethodInfo *)(ulong)(uint)level;
  if ((bRam000000000205a349 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a349 = 1;
    method_00 = extraout_x1;
  }
  pEVar1 = (__this->fields).Enemy;
  if (pEVar1 != (EnemyManager_o *)0x0) {
    EnemyManager__Remove(pEVar1,method_00);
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
       (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 != 0)) {
      if (*(char *)(lVar2 + 0x1d) == '\0') {
        return;
      }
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
         (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 != 0)) {
        if (*(char *)(lVar2 + 0x24) != '\0') {
          return;
        }
        if (level == 1) {
          pEVar1 = (__this->fields).Enemy;
          if (pEVar1 != (EnemyManager_o *)0x0) {
            startPoint = 3;
            settingsType = 2;
            goto LAB_00e615c4;
          }
        }
        else {
          if (level != 0) {
            return;
          }
          pEVar1 = (__this->fields).Enemy;
          if (pEVar1 != (EnemyManager_o *)0x0) {
            startPoint = 2;
            settingsType = 1;
LAB_00e615c4:
            EnemyManager__Create(pEVar1,startPoint,settingsType,in_x3);
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameManager$$OnLoaderFinish  @ VA 0xE615D8 (file offset 0xE5D5D8)
// il2cpp signature: void GameManager__OnLoaderFinish (GameManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager__OnLoaderFinish(GameManager_o *__this,MethodInfo *method)

{
  PlayerManager_o *__this_00;
  MethodInfo *method_00;
  LevelManager_o *pLVar1;
  LevelBase_o *pLVar2;
  
  pLVar1 = (__this->fields).Level;
  if (((pLVar1 != (LevelManager_o *)0x0) &&
      (pLVar2 = (pLVar1->fields)._CurrentLevel_k__BackingField, pLVar2 != (LevelBase_o *)0x0)) &&
     (__this_00 = (__this->fields).Player, __this_00 != (PlayerManager_o *)0x0)) {
    PlayerManager__SetActiveOnlyCamera
              (__this_00,(pLVar2->fields)._Level_k__BackingField != 4,(MethodInfo *)0x0);
    GameManager__SetTarget(__this,method_00);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameManager$$SetTarget  @ VA 0xE6161C (file offset 0xE5D61C)
// il2cpp signature: void GameManager__SetTarget (GameManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager__SetTarget(GameManager_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  TargetManager_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  LevelManager_o *pLVar3;
  PlayerLevel_o *pPVar4;
  undefined8 *puVar5;
  long lVar6;
  InventoryManager_o *pIVar7;
  System_Collections_Generic_List_InventoryCell__o *source;
  System_Func_TSource__bool__o *predicate;
  
  if ((bRam000000000205a348 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Any<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ac8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameManager_<>c_<SetTarget>b__40_0__);
    il2cpp_codegen_initialize_runtime_metadata(&GameManager_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8737);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8758);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8748);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8743);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8754);
    bRam000000000205a348 = 1;
    method = extraout_x1;
  }
  pLVar3 = (__this->fields).Level;
  if ((pLVar3 != (LevelManager_o *)0x0) &&
     (pPVar4 = (pLVar3->fields)._PlayerLevel_k__BackingField, pPVar4 != (PlayerLevel_o *)0x0)) {
    iVar1 = (pPVar4->fields).startPoint;
    if (iVar1 < 5) {
      if (iVar1 == 2) {
        if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
          method = extraout_x1_00;
        }
        if (cRam000000000205a0ca == '\0') {
          il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
          cRam000000000205a0ca = '\x01';
          method = extraout_x1_01;
        }
        if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
          method = extraout_x1_02;
        }
        if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
           (lVar6 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar6 != 0)) {
          if (*(char *)(lVar6 + 0x1a) == '\0') {
            return;
          }
          pIVar7 = (__this->fields).Inventory;
          if (pIVar7 != (InventoryManager_o *)0x0) {
            source = (pIVar7->fields)._Items_k__BackingField;
            if (*(int *)(_GameManager_<>c_TypeInfo + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init(_GameManager_<>c_TypeInfo,method);
            }
            predicate = *(System_Func_TSource__bool__o **)
                         (*(long *)(_GameManager_<>c_TypeInfo + 0xb8) + 0x10);
            if (predicate == (System_Func_TSource__bool__o *)0x0) {
              if (*(int *)(_GameManager_<>c_TypeInfo + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7ac8);
              System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
              *(System_Func_TSource__bool__o **)(*(long *)(_GameManager_<>c_TypeInfo + 0xb8) + 0x10)
                   = predicate;
            }
            bVar2 = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                              ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate
                               ,_Method_System_Linq_Enumerable_Any<InventoryCell>__);
            if (!bVar2) {
              return;
            }
            __this_00 = (__this->fields).Target;
            if (__this_00 != (TargetManager_o *)0x0) {
              puVar5 = (undefined8 *)&StringLiteral_8743;
              goto LAB_00e61864;
            }
          }
        }
      }
      else {
        if (iVar1 != 3) {
          return;
        }
        __this_00 = (__this->fields).Target;
        if (__this_00 != (TargetManager_o *)0x0) {
          puVar5 = (undefined8 *)&StringLiteral_8737;
          goto LAB_00e61864;
        }
      }
    }
    else if (iVar1 == 5) {
      __this_00 = (__this->fields).Target;
      if (__this_00 != (TargetManager_o *)0x0) {
        puVar5 = (undefined8 *)&StringLiteral_8748;
        goto LAB_00e61864;
      }
    }
    else if (iVar1 == 6) {
      __this_00 = (__this->fields).Target;
      if (__this_00 != (TargetManager_o *)0x0) {
        puVar5 = (undefined8 *)&StringLiteral_8754;
        goto LAB_00e61864;
      }
    }
    else {
      if (iVar1 != 7) {
        return;
      }
      __this_00 = (__this->fields).Target;
      if (__this_00 != (TargetManager_o *)0x0) {
        puVar5 = (undefined8 *)&StringLiteral_8758;
LAB_00e61864:
        TargetManager__Done(__this_00,(System_String_o *)*puVar5,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameManager$$StartCheckInternet  @ VA 0xE61890 (file offset 0xE5D890)
// il2cpp signature: void GameManager__StartCheckInternet (GameManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager__StartCheckInternet(GameManager_o *__this,MethodInfo *method)

{
  GameManager_o *extraout_x0;
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Coroutine_o *pUVar1;
  MethodInfo *method_00;
  MethodInfo *extraout_x1;
  GameManager_o *__this_00;
  
  method_00 = (MethodInfo *)(__this->fields).checkInternetCoroutine;
  __this_00 = __this;
  if (method_00 != (MethodInfo *)0x0) {
    UnityEngine_MonoBehaviour__StopCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,(UnityEngine_Coroutine_o *)method_00,
               (MethodInfo *)0x0);
    __this_00 = extraout_x0;
    method_00 = extraout_x1;
  }
  routine = GameManager__CheckInternetRoutine(__this_00,method_00);
  pUVar1 = UnityEngine_MonoBehaviour__StartCoroutine
                     ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  (__this->fields).checkInternetCoroutine = pUVar1;
  return;
}



// ===== GameManager$$CheckInternetRoutine  @ VA 0xE618CC (file offset 0xE5D8CC)
// il2cpp signature: System_Collections_IEnumerator_o* GameManager__CheckInternetRoutine (GameManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
GameManager__CheckInternetRoutine(GameManager_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a34a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&GameManager_<CheckInternetRoutine>d__44_TypeInfo);
    bRam000000000205a34a = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_GameManager_<CheckInternetRoutine>d__44_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== GameManager.<CheckInternetRoutine>d__44$$.ctor  @ VA 0xE61924 (file offset 0xE5D924)
// il2cpp signature: void GameManager__CheckInternetRoutine_d__44___ctor (GameManager__CheckInternetRoutine_d__44_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager_<CheckInternetRoutine>d__44___ctor
               (GameManager__CheckInternetRoutine_d__44_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== GameManager$$.ctor  @ VA 0xE6194C (file offset 0xE5D94C)
// il2cpp signature: void GameManager___ctor (GameManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager___ctor(GameManager_o *__this,MethodInfo *method)

{
  MethodInfo_10537C8 *method_00;
  
  if ((bRam000000000205a34b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>__ctor__);
    bRam000000000205a34b = 1;
  }
  method_00 = _Method_Singleton<GameManager>__ctor__;
  (__this->fields).defaultTimeScale = 1.0;
  Singleton<object>___ctor((Singleton_T__o *)__this,method_00);
  return;
}



// ===== GameManager$$<WaitMenuRewarded>b__34_0  @ VA 0xE6199C (file offset 0xE5D99C)
// il2cpp signature: bool GameManager___WaitMenuRewarded_b__34_0 (GameManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GameManager__<WaitMenuRewarded>b__34_0(GameManager_o *__this,MethodInfo *method)

{
  byte bVar1;
  AdsManager_o *pAVar2;
  
  pAVar2 = (__this->fields).Ads;
  if (pAVar2 != (AdsManager_o *)0x0) {
    bVar1 = (*(code *)pAVar2->klass[1]._1.fields)(pAVar2,pAVar2->klass[1]._1.events);
    return (bool)((bVar1 ^ 0xff) & 1);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameManager.<>c$$.cctor  @ VA 0xE619C8 (file offset 0xE5D9C8)
// il2cpp signature: void GameManager___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a34c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&GameManager_<>c_TypeInfo);
    bRam000000000205a34c = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_GameManager_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_GameManager_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== GameManager.<>c$$.ctor  @ VA 0xE61A24 (file offset 0xE5DA24)
// il2cpp signature: void GameManager___c___ctor (GameManager___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager_<>c___ctor(GameManager___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== GameManager.<>c$$<Start>b__35_0  @ VA 0xE61A2C (file offset 0xE5DA2C)
// il2cpp signature: bool GameManager___c___Start_b__35_0 (GameManager___c_o* __this, System_Threading_Tasks_Task_bool__o* task, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GameManager_<>c__<Start>b__35_0
               (GameManager___c_o *__this,System_Threading_Tasks_Task_bool__o *task,
               MethodInfo *method)

{
  System_Threading_Tasks_Task_bool__o *extraout_x1;
  System_Threading_Tasks_Task_bool__o *extraout_x1_00;
  System_Threading_Tasks_Task_bool__o *extraout_x1_01;
  System_Threading_Tasks_Task_bool__o *extraout_x1_02;
  System_Threading_Tasks_Task_bool__o *pSVar1;
  SettingsManager_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar2;
  char cStack_24;
  
  pSVar1 = task;
  if ((bRam000000000205a34d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<bool>_get_Result__);
    bRam000000000205a34d = 1;
    pSVar1 = extraout_x1;
  }
  if (*(int *)&(_SettingsManager_TypeInfo->_2).field_0x1c == 0) {
    il2cpp_codegen_runtime_class_init();
    pSVar1 = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    pSVar1 = extraout_x1_01;
  }
  if (*(int *)&(_SettingsManager_TypeInfo->_2).field_0x1c == 0) {
    il2cpp_codegen_runtime_class_init();
    pSVar1 = extraout_x1_02;
  }
  UVar2.monitor = pSVar1;
  UVar2.klass = _SettingsManager_TypeInfo;
  if (task != (System_Threading_Tasks_Task_bool__o *)0x0) {
                    /* WARNING: Load size is inaccurate */
    __this_00 = *_SettingsManager_TypeInfo->static_fields;
    UVar2 = System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__get_Result
                      ((System_Threading_Tasks_Task_TResult__o *)task,
                       (MethodInfo_10668BC *)&stack0xffffffffffffffdc);
    if (__this_00 != (SettingsManager_o *)0x0) {
      SettingsManager__set_UseGooglePlayGames(__this_00,cStack_24 != '\0',(MethodInfo *)0x0);
      return cStack_24 != '\0';
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(UVar2.klass,UVar2.monitor);
}



// ===== GameManager.<>c$$<SetTarget>b__40_0  @ VA 0xE61B10 (file offset 0xE5DB10)
// il2cpp signature: bool GameManager___c___SetTarget_b__40_0 (GameManager___c_o* __this, InventoryCell_o* x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GameManager_<>c__<SetTarget>b__40_0
               (GameManager___c_o *__this,InventoryCell_o *x,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a34e & 1) == 0) {
    __this = (GameManager___c_o *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3141);
    bRam000000000205a34e = 1;
  }
  if (x != (InventoryCell_o *)0x0) {
    bVar1 = System_String__op_Equality((x->fields).name,_StringLiteral_3141,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== GameManager.<>c$$<CheckInternetRoutine>b__44_0  @ VA 0xE61B64 (file offset 0xE5DB64)
// il2cpp signature: bool GameManager___c___CheckInternetRoutine_b__44_0 (GameManager___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GameManager_<>c__<CheckInternetRoutine>b__44_0(GameManager___c_o *__this,MethodInfo *method)

{
  bool bVar1;
  
  bVar1 = InternetChecker__IsConnection((MethodInfo *)0x0);
  return (bool)((bVar1 ^ 0xffU) & 1);
}



// ===== GameManager.<CheckInternetRoutine>d__44$$System.IDisposable.Dispose  @ VA 0xE61B80 (file offset 0xE5DB80)
// il2cpp signature: void GameManager__CheckInternetRoutine_d__44__System_IDisposable_Dispose (GameManager__CheckInternetRoutine_d__44_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager_<CheckInternetRoutine>d__44__System_IDisposable_Dispose
               (GameManager__CheckInternetRoutine_d__44_o *__this,MethodInfo *method)

{
  return;
}



// ===== GameManager.<CheckInternetRoutine>d__44$$MoveNext  @ VA 0xE61B84 (file offset 0xE5DB84)
// il2cpp signature: bool GameManager__CheckInternetRoutine_d__44__MoveNext (GameManager__CheckInternetRoutine_d__44_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GameManager_<CheckInternetRoutine>d__44__MoveNext
               (GameManager__CheckInternetRoutine_d__44_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  UnityEngine_WaitWhile_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *in_x2;
  int32_t iVar3;
  long lVar4;
  EventManager_o *__this_01;
  System_Func_bool__o *predicate;
  
  if ((bRam000000000205a34f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed73d8);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_GameManager_<>c_<CheckInternetRoutine>b__44_0__);
    il2cpp_codegen_initialize_runtime_metadata(&GameManager_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitWhile_TypeInfo);
    bRam000000000205a34f = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 2) {
LAB_00e61c20:
    (__this->fields).__1__state = -1;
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
    if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) ||
       (lVar4 = *(long *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x38), lVar4 == 0)) {
LAB_00e61e20:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if (*(char *)(lVar4 + 0x18) != '\0') {
      return false;
    }
    bVar2 = InternetChecker__IsConnection((MethodInfo *)0x0);
    if (!bVar2) {
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
      }
      lVar4 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
      if ((lVar4 == 0) || (__this_01 == (EventManager_o *)0x0)) goto LAB_00e61e20;
      EventManager__SendEvent(__this_01,*(System_String_o **)(lVar4 + 0x120),in_x2);
      if (*(int *)(_GameManager_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      predicate = *(System_Func_bool__o **)(*(long *)(_GameManager_<>c_TypeInfo + 0xb8) + 0x18);
      if (predicate == (System_Func_bool__o *)0x0) {
        if (*(int *)(_GameManager_<>c_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        predicate = (System_Func_bool__o *)il2cpp_codegen_object_new(_DAT_01ed73d8);
        System_Func<__Il2CppFullySharedGenericType>___ctor();
        *(System_Func_bool__o **)(*(long *)(_GameManager_<>c_TypeInfo + 0xb8) + 0x18) = predicate;
      }
      __this_00 = (UnityEngine_WaitWhile_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitWhile_TypeInfo);
      UnityEngine_WaitWhile___ctor(__this_00,predicate,(MethodInfo *)0x0);
      iVar3 = 1;
      goto LAB_00e61e04;
    }
  }
  else {
    if (iVar1 != 1) {
      if (iVar1 != 0) {
        return false;
      }
      goto LAB_00e61c20;
    }
    (__this->fields).__1__state = -1;
  }
  __this_00 = (UnityEngine_WaitWhile_o *)
              il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
  UnityEngine_WaitForSecondsRealtime___ctor
            ((UnityEngine_WaitForSecondsRealtime_o *)__this_00,10.0,(MethodInfo *)0x0);
  iVar3 = 2;
LAB_00e61e04:
  (__this->fields).__2__current = (Il2CppObject *)__this_00;
  (__this->fields).__1__state = iVar3;
  return true;
}



// ===== GameManager.<CheckInternetRoutine>d__44$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE61E24 (file offset 0xE5DE24)
// il2cpp signature: Il2CppObject* GameManager__CheckInternetRoutine_d__44__System_Collections_Generic_IEnumerator_System_Object__get_Current (GameManager__CheckInternetRoutine_d__44_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
GameManager_<CheckInternetRoutine>d__44__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (GameManager__CheckInternetRoutine_d__44_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== GameManager.<CheckInternetRoutine>d__44$$System.Collections.IEnumerator.Reset  @ VA 0xE61E2C (file offset 0xE5DE2C)
// il2cpp signature: void GameManager__CheckInternetRoutine_d__44__System_Collections_IEnumerator_Reset (GameManager__CheckInternetRoutine_d__44_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager_<CheckInternetRoutine>d__44__System_Collections_IEnumerator_Reset
               (GameManager__CheckInternetRoutine_d__44_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_GameManager_<CheckInternetRoutine>d__44_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== GameManager.<CheckInternetRoutine>d__44$$System.Collections.IEnumerator.get_Current  @ VA 0xE61E64 (file offset 0xE5DE64)
// il2cpp signature: Il2CppObject* GameManager__CheckInternetRoutine_d__44__System_Collections_IEnumerator_get_Current (GameManager__CheckInternetRoutine_d__44_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
GameManager_<CheckInternetRoutine>d__44__System_Collections_IEnumerator_get_Current
          (GameManager__CheckInternetRoutine_d__44_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== GameManager.<StartGame>d__37$$MoveNext  @ VA 0xE61E6C (file offset 0xE5DE6C)
// il2cpp signature: void GameManager__StartGame_d__37__MoveNext (GameManager__StartGame_d__37_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager_<StartGame>d__37__MoveNext
               (GameManager__StartGame_d__37_o *__this,MethodInfo *method)

{
  MethodInfo_F05764 *method_00;
  bool bVar1;
  System_Threading_Tasks_Task_o *__this_00;
  MusicManager_o *__this_01;
  System_EventHandler_LevelEventArgs__o *value;
  System_Delegate_o *b;
  MethodInfo *extraout_x1;
  System_Action_c *extraout_x1_00;
  System_Action_c *method_01;
  MethodInfo *method_02;
  MethodInfo *in_x3;
  GameManager_o *pGVar2;
  LevelManager_o *pLVar3;
  System_Action_o *pSVar4;
  System_Runtime_CompilerServices_TaskAwaiter_Fields SStack_38;
  
  if ((bRam000000000205a350 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_GameManager_<StartGame>d__37>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed72b0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameManager_OnLevelLoaded__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameManager_OnLoaderFinish__);
    il2cpp_codegen_initialize_runtime_metadata(&System_Threading_Tasks_Task_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6457);
    bRam000000000205a350 = 1;
    method = extraout_x1;
  }
  pGVar2 = (__this->fields).__4__this;
  SStack_38.m_task = (System_Threading_Tasks_Task_o *)0x0;
  if ((__this->fields).__1__state == 0) {
    SStack_38.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    if (*(int *)(_System_Threading_Tasks_Task_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_System_Threading_Tasks_Task_TypeInfo,method);
    }
    __this_00 = System_Threading_Tasks_Task__Delay(0xfa,(MethodInfo *)0x0);
    if (__this_00 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_38.m_task =
         (System_Threading_Tasks_Task_o *)
         System_Threading_Tasks_Task__GetAwaiter(__this_00,(MethodInfo *)0x0);
    bVar1 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0);
    if (!bVar1) {
      (__this->fields).__1__state = 0;
      method_00 = 
      _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_GameManager_<StartGame>d__37>__
      ;
      (__this->fields).__u__1.fields.m_task = SStack_38.m_task;
      System_Runtime_CompilerServices_AsyncVoidMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_38,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,method_00);
      return;
    }
  }
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0);
  if (pGVar2 == (GameManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  __this_01 = (pGVar2->fields).Music;
  if (__this_01 != (MusicManager_o *)0x0) {
    MusicManager__Play(__this_01,_StringLiteral_6457,false,in_x3);
    pLVar3 = (pGVar2->fields).Level;
    value = (System_EventHandler_LevelEventArgs__o *)il2cpp_codegen_object_new(_DAT_01ed72b0);
    method_02 = _Method_GameManager_OnLevelLoaded__;
    System_EventHandler<__Il2CppFullySharedGenericType>___ctor();
    if (pLVar3 == (LevelManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    LevelManager__add_levelLoaded(pLVar3,value,method_02);
    pLVar3 = (pGVar2->fields).Level;
    if (pLVar3 != (LevelManager_o *)0x0) {
      pSVar4 = (pLVar3->fields).loaderFinish;
      b = (System_Delegate_o *)il2cpp_codegen_object_new(_DAT_01edb680);
      System_Action___ctor();
      pSVar4 = (System_Action_o *)
               System_Delegate__Combine((System_Delegate_o *)pSVar4,b,(MethodInfo *)0x0);
      method_01 = _DAT_01edb680;
      if (pSVar4 == (System_Action_o *)0x0) {
        (pLVar3->fields).loaderFinish = (System_Action_o *)0x0;
        method_01 = extraout_x1_00;
      }
      else if ((pSVar4->klass != _DAT_01edb680) ||
              ((pLVar3->fields).loaderFinish = pSVar4, pSVar4->klass != method_01)) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_invalid_cast_exception();
      }
      pLVar3 = (pGVar2->fields).Level;
      if (pLVar3 != (LevelManager_o *)0x0) {
        LevelManager__LoadMenu(pLVar3,(MethodInfo *)method_01);
        (__this->fields).__1__state = -2;
        System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetResult
                  (&(__this->fields).__t__builder,(MethodInfo *)0x0);
        return;
      }
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== GameManager.<StartGame>d__37$$SetStateMachine  @ VA 0xE62234 (file offset 0xE5E234)
// il2cpp signature: void GameManager__StartGame_d__37__SetStateMachine (GameManager__StartGame_d__37_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager_<StartGame>d__37__SetStateMachine
               (GameManager__StartGame_d__37_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== GameManager.<WaitMenuRewarded>d__34$$System.IDisposable.Dispose  @ VA 0xE62240 (file offset 0xE5E240)
// il2cpp signature: void GameManager__WaitMenuRewarded_d__34__System_IDisposable_Dispose (GameManager__WaitMenuRewarded_d__34_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager_<WaitMenuRewarded>d__34__System_IDisposable_Dispose
               (GameManager__WaitMenuRewarded_d__34_o *__this,MethodInfo *method)

{
  return;
}



// ===== GameManager.<WaitMenuRewarded>d__34$$MoveNext  @ VA 0xE62244 (file offset 0xE5E244)
// il2cpp signature: bool GameManager__WaitMenuRewarded_d__34__MoveNext (GameManager__WaitMenuRewarded_d__34_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool GameManager_<WaitMenuRewarded>d__34__MoveNext
               (GameManager__WaitMenuRewarded_d__34_o *__this,MethodInfo *method)

{
  int iVar1;
  AdsManager_o *pAVar2;
  System_Func_bool__o *predicate;
  UnityEngine_WaitWhile_o *__this_00;
  MethodInfo *extraout_x1;
  long lVar3;
  GameManager_o *pGVar4;
  
  if ((bRam000000000205a351 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed73d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_GameManager_<WaitMenuRewarded>b__34_0__);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitWhile_TypeInfo);
    bRam000000000205a351 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  pGVar4 = (__this->fields).__4__this;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    predicate = (System_Func_bool__o *)il2cpp_codegen_object_new(_DAT_01ed73d8,method);
    System_Func<__Il2CppFullySharedGenericType>___ctor();
    __this_00 = (UnityEngine_WaitWhile_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitWhile_TypeInfo);
    UnityEngine_WaitWhile___ctor(__this_00,predicate,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_00;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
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
    if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) ||
       (lVar3 = *(long *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x38), lVar3 == 0)) {
LAB_00e623c0:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if (*(char *)(lVar3 + 0x18) == '\0') {
      if ((pGVar4 == (GameManager_o *)0x0) ||
         (pAVar2 = (pGVar4->fields).Ads, pAVar2 == (AdsManager_o *)0x0)) goto LAB_00e623c0;
      (*(code *)pAVar2->klass[1]._1.element_class)
                (pAVar2,0,(__this->fields).placement,pAVar2->klass[1]._1.castClass);
      (pGVar4->fields)._WasRewardedMenu_k__BackingField = true;
    }
  }
  return iVar1 == 0;
}



// ===== GameManager.<WaitMenuRewarded>d__34$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE623C4 (file offset 0xE5E3C4)
// il2cpp signature: Il2CppObject* GameManager__WaitMenuRewarded_d__34__System_Collections_Generic_IEnumerator_System_Object__get_Current (GameManager__WaitMenuRewarded_d__34_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
GameManager_<WaitMenuRewarded>d__34__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (GameManager__WaitMenuRewarded_d__34_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== GameManager.<WaitMenuRewarded>d__34$$System.Collections.IEnumerator.Reset  @ VA 0xE623CC (file offset 0xE5E3CC)
// il2cpp signature: void GameManager__WaitMenuRewarded_d__34__System_Collections_IEnumerator_Reset (GameManager__WaitMenuRewarded_d__34_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void GameManager_<WaitMenuRewarded>d__34__System_Collections_IEnumerator_Reset
               (GameManager__WaitMenuRewarded_d__34_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_GameManager_<WaitMenuRewarded>d__34_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== GameManager.<WaitMenuRewarded>d__34$$System.Collections.IEnumerator.get_Current  @ VA 0xE62404 (file offset 0xE5E404)
// il2cpp signature: Il2CppObject* GameManager__WaitMenuRewarded_d__34__System_Collections_IEnumerator_get_Current (GameManager__WaitMenuRewarded_d__34_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
GameManager_<WaitMenuRewarded>d__34__System_Collections_IEnumerator_get_Current
          (GameManager__WaitMenuRewarded_d__34_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


