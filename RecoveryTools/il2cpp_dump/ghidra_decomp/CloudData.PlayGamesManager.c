// Ghidra 11.4.2 decompilation of IL2CPP class CloudData.PlayGamesManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== CloudData.PlayGamesManager$$SaveGameAsync  @ VA 0xEAC8F0 (file offset 0xEA88F0)
// il2cpp signature: void CloudData_PlayGamesManager__SaveGameAsync (CloudData_PlayGamesManager_o* __this, System_String_o* filename, System_Byte_array* data, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager__SaveGameAsync
               (CloudData_PlayGamesManager_o *__this,System_String_o *filename,
               System_Byte_array *data,MethodInfo *method)

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o SStack_a0;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_80;
  System_Runtime_CompilerServices_IAsyncStateMachine_o *pSStack_70;
  System_Action_o *pSStack_68;
  System_Threading_Tasks_Task_o *pSStack_60;
  CloudData_PlayGamesManager_o *pCStack_58;
  System_String_o *pSStack_50;
  System_Byte_array *pSStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  
  if ((bRam000000000205a6cf & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<PlayGamesManager_<SaveGameAsync>d__14>__
              );
    bRam000000000205a6cf = 1;
  }
  pSStack_68 = (System_Action_o *)0x0;
  pSStack_70 = (System_Runtime_CompilerServices_IAsyncStateMachine_o *)0x0;
  pCStack_58 = (CloudData_PlayGamesManager_o *)0x0;
  pSStack_60 = (System_Threading_Tasks_Task_o *)0x0;
  pSStack_48 = (System_Byte_array *)0x0;
  pSStack_50 = (System_String_o *)0x0;
  uStack_38 = 0;
  uStack_40 = 0;
  UStack_80.monitor = (void *)0x0;
  UStack_80.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Create(&SStack_a0,(MethodInfo *)0x0);
  pSStack_70 = SStack_a0.fields.m_coreState.fields.m_stateMachine;
  UStack_80.monitor = SStack_a0.fields.m_synchronizationContext;
  pSStack_60 = SStack_a0.fields.m_task;
  pSStack_68 = SStack_a0.fields.m_coreState.fields.m_defaultContextAction;
  UStack_80.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_80.klass._4_4_,0xffffffff);
  pCStack_58 = __this;
  pSStack_50 = filename;
  pSStack_48 = data;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o *)((ulong)&UStack_80 | 8),
             &UStack_80,
             _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<PlayGamesManager_<SaveGameAsync>d__14>__
            );
  return;
}



// ===== CloudData.PlayGamesManager$$DeleteGame  @ VA 0xEACAF0 (file offset 0xEA8AF0)
// il2cpp signature: void CloudData_PlayGamesManager__DeleteGame (CloudData_PlayGamesManager_o* __this, System_String_o* filename, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager__DeleteGame
               (CloudData_PlayGamesManager_o *__this,System_String_o *filename,MethodInfo *method)

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o SStack_90;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_70;
  System_Runtime_CompilerServices_IAsyncStateMachine_o *pSStack_60;
  System_Action_o *pSStack_58;
  System_Threading_Tasks_Task_o *pSStack_50;
  CloudData_PlayGamesManager_o *pCStack_48;
  System_String_o *pSStack_40;
  undefined8 uStack_38;
  
  if ((bRam000000000205a6d1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<PlayGamesManager_<DeleteGame>d__16>__
              );
    bRam000000000205a6d1 = 1;
  }
  UStack_70.monitor = (void *)0x0;
  UStack_70.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_58 = (System_Action_o *)0x0;
  pSStack_60 = (System_Runtime_CompilerServices_IAsyncStateMachine_o *)0x0;
  pCStack_48 = (CloudData_PlayGamesManager_o *)0x0;
  pSStack_50 = (System_Threading_Tasks_Task_o *)0x0;
  uStack_38 = 0;
  pSStack_40 = (System_String_o *)0x0;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Create(&SStack_90,(MethodInfo *)0x0);
  pSStack_60 = SStack_90.fields.m_coreState.fields.m_stateMachine;
  UStack_70.monitor = SStack_90.fields.m_synchronizationContext;
  pSStack_50 = SStack_90.fields.m_task;
  pSStack_58 = SStack_90.fields.m_coreState.fields.m_defaultContextAction;
  UStack_70.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_70.klass._4_4_,0xffffffff);
  pCStack_48 = __this;
  pSStack_40 = filename;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o *)((ulong)&UStack_70 | 8),
             &UStack_70,
             _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<PlayGamesManager_<DeleteGame>d__16>__
            );
  return;
}



// ===== CloudData.PlayGamesManager$$LoadGameAsync  @ VA 0xEAD690 (file offset 0xEA9690)
// il2cpp signature: System_Threading_Tasks_Task_byte____o* CloudData_PlayGamesManager__LoadGameAsync (CloudData_PlayGamesManager_o* __this, System_String_o* filename, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_byte____o *
CloudData_PlayGamesManager__LoadGameAsync
          (CloudData_PlayGamesManager_o *__this,System_String_o *filename,MethodInfo *method)

{
  System_Threading_Tasks_Task_byte____o *pSVar1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_88;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_70;
  System_Action_o *pSStack_60;
  System_Threading_Tasks_Task_TResult__o *pSStack_58;
  CloudData_PlayGamesManager_o *pCStack_50;
  System_String_o *pSStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  
  if ((bRam000000000205a6cc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_Create__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_Start<PlayGamesManager_<LoadGameAsync>d__11>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60b8);
    bRam000000000205a6cc = 1;
  }
  pSStack_48 = (System_String_o *)0x0;
  pCStack_50 = (CloudData_PlayGamesManager_o *)0x0;
  uStack_38 = 0;
  uStack_40 = 0;
  UStack_70.monitor = (void *)0x0;
  UStack_70.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_58 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_60 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01ed60b8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Create
            (&SStack_88,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_Create__);
  pSStack_58 = SStack_88.fields.m_task;
  pSStack_60 = SStack_88.fields.m_coreState.fields.m_defaultContextAction;
  UStack_70.monitor = SStack_88.fields.m_coreState.fields.m_stateMachine;
  UStack_70.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_70.klass._4_4_,0xffffffff);
  pCStack_50 = __this;
  pSStack_48 = filename;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             ((ulong)&UStack_70 | 8),&UStack_70,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_Start<PlayGamesManager_<LoadGameAsync>d__11>__
            );
  pSVar1 = (System_Threading_Tasks_Task_byte____o *)
           System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                      ((ulong)&UStack_70 | 8),
                      _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_get_Task__
                     );
  return pSVar1;
}



// ===== CloudData.PlayGamesManager$$Init  @ VA 0xEAE680 (file offset 0xEAA680)
// il2cpp signature: void CloudData_PlayGamesManager__Init (CloudData_PlayGamesManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager__Init(CloudData_PlayGamesManager_o *__this,MethodInfo *method)

{
  bool value;
  GooglePlayGames_PlayGamesPlatform_o *pGVar1;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a6ca & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    bRam000000000205a6ca = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  value = UnityEngine_Debug__get_isDebugBuild((MethodInfo *)0x0);
  GooglePlayGames_PlayGamesPlatform__set_DebugLogEnabled(value,(MethodInfo *)0x0);
  pGVar1 = GooglePlayGames_PlayGamesPlatform__Activate((MethodInfo *)0x0);
  (__this->fields)._PlayGamesPlatform_k__BackingField = pGVar1;
  return;
}



// ===== CloudData.PlayGamesManager$$AuthenticateAsync  @ VA 0xEAE6F0 (file offset 0xEAA6F0)
// il2cpp signature: System_Threading_Tasks_Task_o* CloudData_PlayGamesManager__AuthenticateAsync (CloudData_PlayGamesManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
CloudData_PlayGamesManager__AuthenticateAsync
          (CloudData_PlayGamesManager_o *__this,MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  MethodInfo *extraout_x1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_68;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  System_Action_o *pSStack_40;
  System_Threading_Tasks_Task_TResult__o *pSStack_38;
  CloudData_PlayGamesManager_o *pCStack_30;
  undefined8 uStack_28;
  
  if ((bRam000000000205a6cb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<PlayGamesManager_<AuthenticateAsync>d__10>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a6cb = 1;
    method = extraout_x1;
  }
  uStack_28 = 0;
  pCStack_30 = (CloudData_PlayGamesManager_o *)0x0;
  UStack_50.monitor = (void *)0x0;
  UStack_50.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_38 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_40 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edbbc8,method);
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Create(&SStack_68,(MethodInfo *)0x0);
  pSStack_38 = SStack_68.fields.m_builder.fields.m_task;
  pSStack_40 = SStack_68.fields.m_builder.fields.m_coreState.fields.m_defaultContextAction;
  UStack_50.monitor = SStack_68.fields.m_builder.fields.m_coreState.fields.m_stateMachine;
  UStack_50.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_50.klass._4_4_,0xffffffff);
  pCStack_30 = __this;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)((ulong)&UStack_50 | 8),
             &UStack_50,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<PlayGamesManager_<AuthenticateAsync>d__10>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_50 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== CloudData.PlayGamesManager$$get_Default  @ VA 0xEAE828 (file offset 0xEAA828)
// il2cpp signature: CloudData_PlayGamesManager_o* CloudData_PlayGamesManager__get_Default (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

CloudData_PlayGamesManager_o * CloudData_PlayGamesManager__get_Default(MethodInfo *method)

{
  if ((bRam000000000205a6c9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0160);
    bRam000000000205a6c9 = 1;
  }
  if (*(int *)(_DAT_01ee0160 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  return (CloudData_PlayGamesManager_o *)**(undefined8 **)(_DAT_01ee0160 + 0xb8);
}



// ===== CloudData.PlayGamesManager$$get_PlayGamesPlatform  @ VA 0xEAE880 (file offset 0xEAA880)
// il2cpp signature: GooglePlayGames_PlayGamesPlatform_o* CloudData_PlayGamesManager__get_PlayGamesPlatform (CloudData_PlayGamesManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

GooglePlayGames_PlayGamesPlatform_o *
CloudData_PlayGamesManager__get_PlayGamesPlatform
          (CloudData_PlayGamesManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._PlayGamesPlatform_k__BackingField;
}



// ===== CloudData.PlayGamesManager$$set_PlayGamesPlatform  @ VA 0xEAE888 (file offset 0xEAA888)
// il2cpp signature: void CloudData_PlayGamesManager__set_PlayGamesPlatform (CloudData_PlayGamesManager_o* __this, GooglePlayGames_PlayGamesPlatform_o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager__set_PlayGamesPlatform
               (CloudData_PlayGamesManager_o *__this,GooglePlayGames_PlayGamesPlatform_o *value,
               MethodInfo *method)

{
  (__this->fields)._PlayGamesPlatform_k__BackingField = value;
  return;
}



// ===== CloudData.PlayGamesManager$$get_SavedGameClient  @ VA 0xEAE890 (file offset 0xEAA890)
// il2cpp signature: GooglePlayGames_BasicApi_SavedGame_ISavedGameClient_o* CloudData_PlayGamesManager__get_SavedGameClient (CloudData_PlayGamesManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

GooglePlayGames_BasicApi_SavedGame_ISavedGameClient_o *
CloudData_PlayGamesManager__get_SavedGameClient
          (CloudData_PlayGamesManager_o *__this,MethodInfo *method)

{
  GooglePlayGames_PlayGamesPlatform_o *__this_00;
  GooglePlayGames_BasicApi_SavedGame_ISavedGameClient_o *pGVar1;
  
  __this_00 = (__this->fields)._PlayGamesPlatform_k__BackingField;
  if (__this_00 != (GooglePlayGames_PlayGamesPlatform_o *)0x0) {
    pGVar1 = GooglePlayGames_PlayGamesPlatform__get_SavedGame(__this_00,(MethodInfo *)0x0);
    return pGVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CloudData.PlayGamesManager$$OpenGameAsync  @ VA 0xEAE8A8 (file offset 0xEAA8A8)
// il2cpp signature: System_Threading_Tasks_Task_ISavedGameMetadata__o* CloudData_PlayGamesManager__OpenGameAsync (CloudData_PlayGamesManager_o* __this, System_String_o* filename, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_ISavedGameMetadata__o *
CloudData_PlayGamesManager__OpenGameAsync
          (CloudData_PlayGamesManager_o *__this,System_String_o *filename,MethodInfo *method)

{
  System_Threading_Tasks_Task_ISavedGameMetadata__o *pSVar1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_88;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_70;
  System_Action_o *pSStack_60;
  System_Threading_Tasks_Task_TResult__o *pSStack_58;
  CloudData_PlayGamesManager_o *pCStack_50;
  System_String_o *pSStack_48;
  undefined8 uStack_40;
  
  if ((bRam000000000205a6cd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<ISavedGameMetadata>_Create__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<ISavedGameMetadata>_Start<PlayGamesManager_<OpenGameAsync>d__12>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<ISavedGameMetadata>_get_Task__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60f0);
    bRam000000000205a6cd = 1;
  }
  uStack_40 = 0;
  pSStack_48 = (System_String_o *)0x0;
  pCStack_50 = (CloudData_PlayGamesManager_o *)0x0;
  UStack_70.monitor = (void *)0x0;
  UStack_70.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_58 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_60 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01ed60f0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Create
            (&SStack_88,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<ISavedGameMetadata>_Create__
            );
  pSStack_58 = SStack_88.fields.m_task;
  pSStack_60 = SStack_88.fields.m_coreState.fields.m_defaultContextAction;
  UStack_70.monitor = SStack_88.fields.m_coreState.fields.m_stateMachine;
  UStack_70.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_70.klass._4_4_,0xffffffff);
  pCStack_50 = __this;
  pSStack_48 = filename;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             ((ulong)&UStack_70 | 8),&UStack_70,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<ISavedGameMetadata>_Start<PlayGamesManager_<OpenGameAsync>d__12>__
            );
  pSVar1 = (System_Threading_Tasks_Task_ISavedGameMetadata__o *)
           System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                      ((ulong)&UStack_70 | 8),
                      _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<ISavedGameMetadata>_get_Task__
                     );
  return pSVar1;
}



// ===== CloudData.PlayGamesManager$$LoadGameDataAsync  @ VA 0xEAE9A0 (file offset 0xEAA9A0)
// il2cpp signature: System_Threading_Tasks_Task_byte____o* CloudData_PlayGamesManager__LoadGameDataAsync (CloudData_PlayGamesManager_o* __this, GooglePlayGames_BasicApi_SavedGame_ISavedGameMetadata_o* game, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_byte____o *
CloudData_PlayGamesManager__LoadGameDataAsync
          (CloudData_PlayGamesManager_o *__this,
          GooglePlayGames_BasicApi_SavedGame_ISavedGameMetadata_o *game,MethodInfo *method)

{
  System_Threading_Tasks_Task_byte____o *pSVar1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_88;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_70;
  System_Action_o *pSStack_60;
  System_Threading_Tasks_Task_TResult__o *pSStack_58;
  CloudData_PlayGamesManager_o *pCStack_50;
  GooglePlayGames_BasicApi_SavedGame_ISavedGameMetadata_o *pGStack_48;
  undefined8 uStack_40;
  
  if ((bRam000000000205a6ce & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_Create__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_Start<PlayGamesManager_<LoadGameDataAsync>d__13>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60b8);
    bRam000000000205a6ce = 1;
  }
  uStack_40 = 0;
  pGStack_48 = (GooglePlayGames_BasicApi_SavedGame_ISavedGameMetadata_o *)0x0;
  pCStack_50 = (CloudData_PlayGamesManager_o *)0x0;
  UStack_70.monitor = (void *)0x0;
  UStack_70.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_58 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_60 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01ed60b8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Create
            (&SStack_88,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_Create__);
  pSStack_58 = SStack_88.fields.m_task;
  pSStack_60 = SStack_88.fields.m_coreState.fields.m_defaultContextAction;
  UStack_70.monitor = SStack_88.fields.m_coreState.fields.m_stateMachine;
  UStack_70.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_70.klass._4_4_,0xffffffff);
  pCStack_50 = __this;
  pGStack_48 = game;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             ((ulong)&UStack_70 | 8),&UStack_70,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_Start<PlayGamesManager_<LoadGameDataAsync>d__13>__
            );
  pSVar1 = (System_Threading_Tasks_Task_byte____o *)
           System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                      ((ulong)&UStack_70 | 8),
                      _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_get_Task__
                     );
  return pSVar1;
}



// ===== CloudData.PlayGamesManager$$SaveGameDataAsync  @ VA 0xEAEA98 (file offset 0xEAAA98)
// il2cpp signature: System_Threading_Tasks_Task_o* CloudData_PlayGamesManager__SaveGameDataAsync (CloudData_PlayGamesManager_o* __this, GooglePlayGames_BasicApi_SavedGame_ISavedGameMetadata_o* game, System_Byte_array* data, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
CloudData_PlayGamesManager__SaveGameDataAsync
          (CloudData_PlayGamesManager_o *__this,
          GooglePlayGames_BasicApi_SavedGame_ISavedGameMetadata_o *game,System_Byte_array *data,
          MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_88;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_70;
  System_Action_o *pSStack_60;
  System_Threading_Tasks_Task_TResult__o *pSStack_58;
  CloudData_PlayGamesManager_o *pCStack_50;
  GooglePlayGames_BasicApi_SavedGame_ISavedGameMetadata_o *pGStack_48;
  System_Byte_array *pSStack_40;
  undefined8 uStack_38;
  
  if ((bRam000000000205a6d0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<PlayGamesManager_<SaveGameDataAsync>d__15>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a6d0 = 1;
  }
  pGStack_48 = (GooglePlayGames_BasicApi_SavedGame_ISavedGameMetadata_o *)0x0;
  pCStack_50 = (CloudData_PlayGamesManager_o *)0x0;
  uStack_38 = 0;
  pSStack_40 = (System_Byte_array *)0x0;
  UStack_70.monitor = (void *)0x0;
  UStack_70.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_58 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_60 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Create(&SStack_88,(MethodInfo *)0x0);
  pSStack_58 = SStack_88.fields.m_builder.fields.m_task;
  pSStack_60 = SStack_88.fields.m_builder.fields.m_coreState.fields.m_defaultContextAction;
  UStack_70.monitor = SStack_88.fields.m_builder.fields.m_coreState.fields.m_stateMachine;
  UStack_70.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_70.klass._4_4_,0xffffffff);
  pCStack_50 = __this;
  pGStack_48 = game;
  pSStack_40 = data;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)((ulong)&UStack_70 | 8),
             &UStack_70,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<PlayGamesManager_<SaveGameDataAsync>d__15>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_70 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== CloudData.PlayGamesManager$$OnAuthRequestComplete  @ VA 0xEAEB68 (file offset 0xEAAB68)
// il2cpp signature: void CloudData_PlayGamesManager__OnAuthRequestComplete (int32_t status, System_Threading_Tasks_TaskCompletionSource_bool__o* promise, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager__OnAuthRequestComplete
               (int32_t status,System_Threading_Tasks_TaskCompletionSource_bool__o *promise,
               MethodInfo *method)

{
  System_String_o *message;
  System_Exception_o *__this;
  MethodInfo_1064ACC *in_x3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o result;
  System_Enum_c *pSStack_38;
  void *pvStack_30;
  int32_t iStack_28;
  
  if ((bRam000000000205a6d2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5e0);
    il2cpp_codegen_initialize_runtime_metadata(&GooglePlayGames_BasicApi_SignInStatus_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_TaskCompletionSource<bool>_SetException__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_TaskCompletionSource<bool>_SetResult__);
    bRam000000000205a6d2 = 1;
  }
  if (status == 0) {
    if (promise == (System_Threading_Tasks_TaskCompletionSource_bool__o *)0x0) goto LAB_00eaec68;
    pSStack_38 = (System_Enum_c *)CONCAT71(pSStack_38._1_7_,1);
    result.monitor = _Method_System_Threading_Tasks_TaskCompletionSource<bool>_SetResult__;
    result.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                   &stack0xffffffffffffffc8;
    System_Threading_Tasks_TaskCompletionSource<__Il2CppFullySharedGenericType>__SetResult
              ((System_Threading_Tasks_TaskCompletionSource_TResult__o *)promise,result,in_x3);
  }
  else {
    pSStack_38 = _GooglePlayGames_BasicApi_SignInStatus_TypeInfo;
    pvStack_30 = (void *)0xffffffffffffffff;
    iStack_28 = status;
    message = System_Enum__ToString((System_Enum_o *)&stack0xffffffffffffffc8,(MethodInfo *)0x0);
    __this = (System_Exception_o *)il2cpp_codegen_object_new(_DAT_01edd5e0);
    System_Exception___ctor(__this,message,(MethodInfo *)0x0);
    if (promise == (System_Threading_Tasks_TaskCompletionSource_bool__o *)0x0) {
LAB_00eaec68:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    System_Threading_Tasks_TaskCompletionSource<__Il2CppFullySharedGenericType>__SetException
              ((System_Threading_Tasks_TaskCompletionSource_TResult__o *)promise,__this,
               _Method_System_Threading_Tasks_TaskCompletionSource<bool>_SetException__);
  }
  return;
}



// ===== CloudData.PlayGamesManager$$.ctor  @ VA 0xEAEC6C (file offset 0xEAAC6C)
// il2cpp signature: void CloudData_PlayGamesManager___ctor (CloudData_PlayGamesManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager___ctor(CloudData_PlayGamesManager_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.PlayGamesManager$$.cctor  @ VA 0xEAEC74 (file offset 0xEAAC74)
// il2cpp signature: void CloudData_PlayGamesManager___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a6d3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0160);
    bRam000000000205a6d3 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_DAT_01ee0160);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_DAT_01ee0160 + 0xb8) = __this;
  return;
}



// ===== CloudData.PlayGamesManager.<>c__DisplayClass10_0$$.ctor  @ VA 0xEAECD0 (file offset 0xEAACD0)
// il2cpp signature: void CloudData_PlayGamesManager___c__DisplayClass10_0___ctor (CloudData_PlayGamesManager___c__DisplayClass10_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<>c__DisplayClass10_0___ctor
               (CloudData_PlayGamesManager___c__DisplayClass10_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.PlayGamesManager.<>c__DisplayClass10_0$$<AuthenticateAsync>b__0  @ VA 0xEAECD8 (file offset 0xEAACD8)
// il2cpp signature: void CloudData_PlayGamesManager___c__DisplayClass10_0___AuthenticateAsync_b__0 (CloudData_PlayGamesManager___c__DisplayClass10_0_o* __this, int32_t result, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<>c__DisplayClass10_0__<AuthenticateAsync>b__0
               (CloudData_PlayGamesManager___c__DisplayClass10_0_o *__this,int32_t result,
               MethodInfo *method)

{
  System_Threading_Tasks_TaskCompletionSource_bool__o *promise;
  
  if ((bRam000000000205a6d4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0160);
    bRam000000000205a6d4 = 1;
  }
  promise = (__this->fields).promise;
  if (*(int *)(_DAT_01ee0160 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  CloudData_PlayGamesManager__OnAuthRequestComplete(result,promise,method);
  return;
}



// ===== CloudData.PlayGamesManager.<>c__DisplayClass12_0$$.ctor  @ VA 0xEAED40 (file offset 0xEAAD40)
// il2cpp signature: void CloudData_PlayGamesManager___c__DisplayClass12_0___ctor (CloudData_PlayGamesManager___c__DisplayClass12_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<>c__DisplayClass12_0___ctor
               (CloudData_PlayGamesManager___c__DisplayClass12_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.PlayGamesManager.<>c__DisplayClass12_0$$<OpenGameAsync>b__0  @ VA 0xEAED48 (file offset 0xEAAD48)
// il2cpp signature: void CloudData_PlayGamesManager___c__DisplayClass12_0___OpenGameAsync_b__0 (CloudData_PlayGamesManager___c__DisplayClass12_0_o* __this, int32_t status, GooglePlayGames_BasicApi_SavedGame_ISavedGameMetadata_o* game, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<>c__DisplayClass12_0__<OpenGameAsync>b__0
               (CloudData_PlayGamesManager___c__DisplayClass12_0_o *__this,int32_t status,
               GooglePlayGames_BasicApi_SavedGame_ISavedGameMetadata_o *game,MethodInfo *method)

{
  MethodInfo_F48298 *in_x4;
  System_Threading_Tasks_TaskCompletionSource_ISavedGameMetadata__o *pSVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o result;
  
  if ((bRam000000000205a6d5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_CloudData_PlayGamesManager_OnSavedGameRequestComplete<ISavedGameMetadata>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0160);
    bRam000000000205a6d5 = 1;
  }
  pSVar1 = (__this->fields).promise;
  if (*(int *)(_DAT_01ee0160 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  result.monitor = pSVar1;
  result.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)game;
  CloudData_PlayGamesManager__OnSavedGameRequestComplete<__Il2CppFullySharedGenericType>
            (status,result,
             _Method_CloudData_PlayGamesManager_OnSavedGameRequestComplete<ISavedGameMetadata>__,
             in_x4);
  return;
}



// ===== CloudData.PlayGamesManager.<>c__DisplayClass13_0$$.ctor  @ VA 0xEAEDD0 (file offset 0xEAADD0)
// il2cpp signature: void CloudData_PlayGamesManager___c__DisplayClass13_0___ctor (CloudData_PlayGamesManager___c__DisplayClass13_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<>c__DisplayClass13_0___ctor
               (CloudData_PlayGamesManager___c__DisplayClass13_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.PlayGamesManager.<>c__DisplayClass13_0$$<LoadGameDataAsync>b__0  @ VA 0xEAEDD8 (file offset 0xEAADD8)
// il2cpp signature: void CloudData_PlayGamesManager___c__DisplayClass13_0___LoadGameDataAsync_b__0 (CloudData_PlayGamesManager___c__DisplayClass13_0_o* __this, int32_t status, System_Byte_array* bytes, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<>c__DisplayClass13_0__<LoadGameDataAsync>b__0
               (CloudData_PlayGamesManager___c__DisplayClass13_0_o *__this,int32_t status,
               System_Byte_array *bytes,MethodInfo *method)

{
  MethodInfo_F48298 *in_x4;
  System_Threading_Tasks_TaskCompletionSource_byte____o *pSVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o result;
  
  if ((bRam000000000205a6d6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_CloudData_PlayGamesManager_OnSavedGameRequestComplete<byte[]>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0160);
    bRam000000000205a6d6 = 1;
  }
  pSVar1 = (__this->fields).promise;
  if (*(int *)(_DAT_01ee0160 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  result.monitor = pSVar1;
  result.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)bytes;
  CloudData_PlayGamesManager__OnSavedGameRequestComplete<__Il2CppFullySharedGenericType>
            (status,result,_Method_CloudData_PlayGamesManager_OnSavedGameRequestComplete<byte[]>__,
             in_x4);
  return;
}



// ===== CloudData.PlayGamesManager.<>c__DisplayClass15_0$$.ctor  @ VA 0xEAEE60 (file offset 0xEAAE60)
// il2cpp signature: void CloudData_PlayGamesManager___c__DisplayClass15_0___ctor (CloudData_PlayGamesManager___c__DisplayClass15_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<>c__DisplayClass15_0___ctor
               (CloudData_PlayGamesManager___c__DisplayClass15_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.PlayGamesManager.<>c__DisplayClass15_0$$<SaveGameDataAsync>b__0  @ VA 0xEAEE68 (file offset 0xEAAE68)
// il2cpp signature: void CloudData_PlayGamesManager___c__DisplayClass15_0___SaveGameDataAsync_b__0 (CloudData_PlayGamesManager___c__DisplayClass15_0_o* __this, int32_t status, GooglePlayGames_BasicApi_SavedGame_ISavedGameMetadata_o* m, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<>c__DisplayClass15_0__<SaveGameDataAsync>b__0
               (CloudData_PlayGamesManager___c__DisplayClass15_0_o *__this,int32_t status,
               GooglePlayGames_BasicApi_SavedGame_ISavedGameMetadata_o *m,MethodInfo *method)

{
  MethodInfo_F48298 *in_x4;
  System_Threading_Tasks_TaskCompletionSource_ISavedGameMetadata__o *pSVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o result;
  
  if ((bRam000000000205a6d7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_CloudData_PlayGamesManager_OnSavedGameRequestComplete<ISavedGameMetadata>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0160);
    bRam000000000205a6d7 = 1;
  }
  pSVar1 = (__this->fields).promise;
  if (*(int *)(_DAT_01ee0160 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  result.monitor = pSVar1;
  result.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)m;
  CloudData_PlayGamesManager__OnSavedGameRequestComplete<__Il2CppFullySharedGenericType>
            (status,result,
             _Method_CloudData_PlayGamesManager_OnSavedGameRequestComplete<ISavedGameMetadata>__,
             in_x4);
  return;
}



// ===== CloudData.PlayGamesManager.<AuthenticateAsync>d__10$$MoveNext  @ VA 0xEAEEF0 (file offset 0xEAAEF0)
// il2cpp signature: void CloudData_PlayGamesManager__AuthenticateAsync_d__10__MoveNext (CloudData_PlayGamesManager__AuthenticateAsync_d__10_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<AuthenticateAsync>d__10__MoveNext
               (CloudData_PlayGamesManager__AuthenticateAsync_d__10_o *__this,MethodInfo *method)

{
  long lVar1;
  bool bVar2;
  Il2CppObject *__this_00;
  Il2CppClass *__this_01;
  System_Action_SignInStatus__o *callback;
  System_Threading_Tasks_Task_TResult__o *__this_02;
  MethodInfo *extraout_x1;
  GooglePlayGames_PlayGamesPlatform_o *__this_03;
  CloudData_PlayGamesManager_o *pCVar3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  undefined1 auStack_40 [16];
  
  if ((bRam000000000205a6d8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e28);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_PlayGamesManager_<AuthenticateAsync>d__10>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_TaskCompletionSource<bool>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_TaskCompletionSource<bool>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda058);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_CloudData_PlayGamesManager_<>c__DisplayClass10_0_<AuthenticateAsync>b__0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&CloudData_PlayGamesManager_<>c__DisplayClass10_0_TypeInfo);
    bRam000000000205a6d8 = 1;
    method = extraout_x1;
  }
  auStack_40._0_8_ = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  if ((__this->fields).__1__state == 0) {
    auStack_40._0_8_ = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    pCVar3 = (__this->fields).__4__this;
    __this_00 = (Il2CppObject *)
                il2cpp_codegen_object_new
                          (_CloudData_PlayGamesManager_<>c__DisplayClass10_0_TypeInfo,method);
    System_Object___ctor(__this_00,(MethodInfo *)0x0);
    __this_01 = (Il2CppClass *)il2cpp_codegen_object_new(_DAT_01eda058);
    System_Threading_Tasks_TaskCompletionSource<__Il2CppFullySharedGenericType>___ctor
              ((System_Threading_Tasks_TaskCompletionSource_TResult__o *)__this_01,
               _Method_System_Threading_Tasks_TaskCompletionSource<bool>__ctor__);
    if (__this_00 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_00[1].klass = __this_01;
    if (pCVar3 == (CloudData_PlayGamesManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_03 = (pCVar3->fields)._PlayGamesPlatform_k__BackingField;
    callback = (System_Action_SignInStatus__o *)il2cpp_codegen_object_new(_DAT_01ed5e28);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (__this_03 == (GooglePlayGames_PlayGamesPlatform_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    GooglePlayGames_PlayGamesPlatform__Authenticate(__this_03,callback,(MethodInfo *)0x0);
    if (__this_00[1].klass == (Il2CppClass *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_02 = (System_Threading_Tasks_Task_TResult__o *)((__this_00[1].klass)->_1).name;
    if (__this_02 == (System_Threading_Tasks_Task_TResult__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    auStack_40._0_8_ =
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   (__this_02,_Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
    bVar2 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_40,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
    lVar1 = _DAT_01edbbc8;
    if (!bVar2) {
      (__this->fields).__1__state = 0;
      (__this->fields).__u__1.fields.m_task =
           (System_Threading_Tasks_Task_TResult__o *)auStack_40._0_8_;
      if (*(int *)(lVar1 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_40,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_PlayGamesManager_<AuthenticateAsync>d__10>__
                );
      return;
    }
  }
  UVar4 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                    ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_40,
                     (MethodInfo_10646A8 *)(auStack_40 + 0xf));
  lVar1 = _DAT_01edbbc8;
  (__this->fields).__1__state = -2;
  if (*(int *)(lVar1 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(lVar1,UVar4.monitor);
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.PlayGamesManager.<AuthenticateAsync>d__10$$SetStateMachine  @ VA 0xEAF218 (file offset 0xEAB218)
// il2cpp signature: void CloudData_PlayGamesManager__AuthenticateAsync_d__10__SetStateMachine (CloudData_PlayGamesManager__AuthenticateAsync_d__10_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<AuthenticateAsync>d__10__SetStateMachine
               (CloudData_PlayGamesManager__AuthenticateAsync_d__10_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a6d9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a6d9 = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.PlayGamesManager.<DeleteGame>d__16$$MoveNext  @ VA 0xEAF280 (file offset 0xEAB280)
// il2cpp signature: void CloudData_PlayGamesManager__DeleteGame_d__16__MoveNext (CloudData_PlayGamesManager__DeleteGame_d__16_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<DeleteGame>d__16__MoveNext
               (CloudData_PlayGamesManager__DeleteGame_d__16_o *__this,MethodInfo *method)

{
  ushort uVar1;
  MethodInfo_F05764 *method_00;
  bool bVar2;
  System_Threading_Tasks_Task_ISavedGameMetadata__o *__this_00;
  GooglePlayGames_PlayGamesPlatform_o *__this_01;
  GooglePlayGames_BasicApi_SavedGame_ISavedGameClient_o *pGVar3;
  VirtualInvokeData *pVVar4;
  MethodInfo *in_x2;
  GooglePlayGames_BasicApi_SavedGame_ISavedGameClient_c *pGVar5;
  ulong uVar6;
  int32_t *piVar7;
  CloudData_PlayGamesManager_o *__this_02;
  undefined1 auVar8 [16];
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar9;
  undefined1 auStack_30 [16];
  
  auVar8._8_8_ = method;
  auVar8._0_8_ = __this;
  if ((bRam000000000205a6da & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<ISavedGameMetadata>,_PlayGamesManager_<DeleteGame>d__16>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede870);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<ISavedGameMetadata>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_TaskAwaiter<ISavedGameMetadata>_get_IsCompleted__
              );
    auVar8 = il2cpp_codegen_initialize_runtime_metadata
                       (&Method_System_Threading_Tasks_Task<ISavedGameMetadata>_GetAwaiter__);
    bRam000000000205a6da = 1;
  }
  __this_02 = (__this->fields).__4__this;
  auStack_30._0_8_ = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  if ((__this->fields).__1__state == 0) {
    auStack_30._0_8_ = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    if (__this_02 == (CloudData_PlayGamesManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(auVar8._0_8_,auVar8._8_8_);
    }
    __this_00 = CloudData_PlayGamesManager__OpenGameAsync(__this_02,(__this->fields).filename,in_x2)
    ;
    if (__this_00 == (System_Threading_Tasks_Task_ISavedGameMetadata__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    auStack_30._0_8_ =
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   ((System_Threading_Tasks_Task_TResult__o *)__this_00,
                    _Method_System_Threading_Tasks_Task<ISavedGameMetadata>_GetAwaiter__);
    bVar2 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_30,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<ISavedGameMetadata>_get_IsCompleted__
                      );
    if (!bVar2) {
      (__this->fields).__1__state = 0;
      method_00 = 
      _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<ISavedGameMetadata>,_PlayGamesManager_<DeleteGame>d__16>__
      ;
      (__this->fields).__u__1.fields.m_task =
           (System_Threading_Tasks_Task_TResult__o *)auStack_30._0_8_;
      System_Runtime_CompilerServices_AsyncVoidMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_30,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,method_00);
      return;
    }
  }
  UVar9 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                    ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_30,
                     (MethodInfo_10646A8 *)(auStack_30 + 8));
  if (__this_02 == (CloudData_PlayGamesManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception(UVar9.klass,UVar9.monitor);
  }
  __this_01 = (__this_02->fields)._PlayGamesPlatform_k__BackingField;
  if (__this_01 == (GooglePlayGames_PlayGamesPlatform_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception(0,UVar9.monitor);
  }
  pGVar3 = GooglePlayGames_PlayGamesPlatform__get_SavedGame(__this_01,(MethodInfo *)0x0);
  if (pGVar3 == (GooglePlayGames_BasicApi_SavedGame_ISavedGameClient_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  pGVar5 = pGVar3->klass;
  uVar1._0_1_ = (pGVar5->_2).rank;
  uVar1._1_1_ = (pGVar5->_2).minimumAlignment;
  uVar6 = (ulong)uVar1;
  if (uVar6 != 0) {
    piVar7 = &((pGVar5->_1).interfaceOffsets)->offset;
    do {
      if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2))->interfaceType == _DAT_01ede870) {
        pVVar4 = pGVar5->vtable + (*piVar7 + 6);
        goto LAB_00eaf404;
      }
      uVar6 = uVar6 - 1;
      piVar7 = piVar7 + 4;
    } while (uVar6 != 0);
  }
  pVVar4 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(pGVar3,_DAT_01ede870,6);
LAB_00eaf404:
  (*pVVar4->methodPtr)(pGVar3,auStack_30._8_8_,pVVar4->method);
  (__this->fields).__1__state = -2;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.PlayGamesManager.<DeleteGame>d__16$$SetStateMachine  @ VA 0xEAF510 (file offset 0xEAB510)
// il2cpp signature: void CloudData_PlayGamesManager__DeleteGame_d__16__SetStateMachine (CloudData_PlayGamesManager__DeleteGame_d__16_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<DeleteGame>d__16__SetStateMachine
               (CloudData_PlayGamesManager__DeleteGame_d__16_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.PlayGamesManager.<LoadGameAsync>d__11$$MoveNext  @ VA 0xEAF51C (file offset 0xEAB51C)
// il2cpp signature: void CloudData_PlayGamesManager__LoadGameAsync_d__11__MoveNext (CloudData_PlayGamesManager__LoadGameAsync_d__11_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<LoadGameAsync>d__11__MoveNext
               (CloudData_PlayGamesManager__LoadGameAsync_d__11_o *__this,MethodInfo *method)

{
  int iVar1;
  long lVar2;
  bool bVar3;
  System_Threading_Tasks_Task_ISavedGameMetadata__o *__this_00;
  System_Threading_Tasks_Task_byte____o *__this_01;
  MethodInfo *in_x2;
  MethodInfo *method_00;
  MethodInfo_F905DC *in_x3;
  CloudData_PlayGamesManager_o *__this_02;
  undefined1 auVar4 [16];
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar5;
  undefined1 auStack_38 [16];
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_28;
  
  auVar4._8_8_ = method;
  auVar4._0_8_ = __this;
  if ((bRam000000000205a6db & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_AwaitUnsafeOnCompleted<TaskAwaiter<byte[]>,_PlayGamesManager_<LoadGameAsync>d__11>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_AwaitUnsafeOnCompleted<TaskAwaiter<ISavedGameMetadata>,_PlayGamesManager_<LoadGameAsync>d__11>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_SetResult__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60b8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<byte[]>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<ISavedGameMetadata>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<byte[]>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_TaskAwaiter<ISavedGameMetadata>_get_IsCompleted__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<byte[]>_GetAwaiter__);
    auVar4 = il2cpp_codegen_initialize_runtime_metadata
                       (&Method_System_Threading_Tasks_Task<ISavedGameMetadata>_GetAwaiter__);
    bRam000000000205a6db = 1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_02 = (__this->fields).__4__this;
  auStack_38._0_8_ = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  auStack_38._8_8_ = (System_Threading_Tasks_Task_TResult__o *)0x0;
  if (iVar1 == 0) {
    auStack_38._8_8_ = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 == 1) {
      auStack_38._0_8_ = (__this->fields).__u__2.fields.m_task;
      (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
      (__this->fields).__1__state = -1;
      goto LAB_00eaf6a4;
    }
    if (__this_02 == (CloudData_PlayGamesManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(auVar4._0_8_,auVar4._8_8_);
    }
    __this_00 = CloudData_PlayGamesManager__OpenGameAsync(__this_02,(__this->fields).filename,in_x2)
    ;
    if (__this_00 == (System_Threading_Tasks_Task_ISavedGameMetadata__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    auStack_38._8_8_ =
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   ((System_Threading_Tasks_Task_TResult__o *)__this_00,
                    _Method_System_Threading_Tasks_Task<ISavedGameMetadata>_GetAwaiter__);
    bVar3 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)
                       ((long)auStack_38 + 8),
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<ISavedGameMetadata>_get_IsCompleted__
                      );
    if (!bVar3) {
      (__this->fields).__1__state = 0;
      lVar2 = _DAT_01ed60b8;
      (__this->fields).__u__1.fields.m_task =
           (System_Threading_Tasks_Task_TResult__o *)auStack_38._8_8_;
      if (*(int *)(lVar2 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                 &(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)(auStack_38 + 8),
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_AwaitUnsafeOnCompleted<TaskAwaiter<ISavedGameMetadata>,_PlayGamesManager_<LoadGameAsync>d__11>__
                );
      return;
    }
  }
  method_00 = _Method_System_Runtime_CompilerServices_TaskAwaiter<ISavedGameMetadata>_GetResult__;
  UVar5 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                    ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)((long)auStack_38 + 8),
                     (MethodInfo_10646A8 *)&stack0xffffffffffffffd8);
  if (__this_02 == (CloudData_PlayGamesManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception(UVar5.klass,UVar5.monitor);
  }
  __this_01 = CloudData_PlayGamesManager__LoadGameDataAsync
                        (__this_02,
                         (GooglePlayGames_BasicApi_SavedGame_ISavedGameMetadata_o *)pUStack_28,
                         method_00);
  if (__this_01 == (System_Threading_Tasks_Task_byte____o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  auStack_38._0_8_ =
       System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                 ((System_Threading_Tasks_Task_TResult__o *)__this_01,
                  _Method_System_Threading_Tasks_Task<byte[]>_GetAwaiter__);
  bVar3 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                    ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_38,
                     _Method_System_Runtime_CompilerServices_TaskAwaiter<byte[]>_get_IsCompleted__);
  if (!bVar3) {
    (__this->fields).__1__state = 1;
    lVar2 = _DAT_01ed60b8;
    (__this->fields).__u__2.fields.m_task =
         (System_Threading_Tasks_Task_TResult__o *)auStack_38._0_8_;
    if (*(int *)(lVar2 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
              ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
               &(__this->fields).__t__builder,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_38,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
               _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_AwaitUnsafeOnCompleted<TaskAwaiter<byte[]>,_PlayGamesManager_<LoadGameAsync>d__11>__
              );
    return;
  }
LAB_00eaf6a4:
  UVar5 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                    ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_38,
                     (MethodInfo_10646A8 *)&stack0xffffffffffffffd8);
  (__this->fields).__1__state = -2;
  if (*(int *)(_DAT_01ed60b8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ed60b8,UVar5.monitor);
  }
  UVar5.monitor = _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_SetResult__
  ;
  UVar5.klass = pUStack_28;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetResult
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,UVar5,in_x3);
  return;
}



// ===== CloudData.PlayGamesManager.<LoadGameAsync>d__11$$SetStateMachine  @ VA 0xEAF880 (file offset 0xEAB880)
// il2cpp signature: void CloudData_PlayGamesManager__LoadGameAsync_d__11__SetStateMachine (CloudData_PlayGamesManager__LoadGameAsync_d__11_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<LoadGameAsync>d__11__SetStateMachine
               (CloudData_PlayGamesManager__LoadGameAsync_d__11_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a6dc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_SetStateMachine__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60b8);
    bRam000000000205a6dc = 1;
  }
  if (*(int *)(_DAT_01ed60b8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetStateMachine
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,stateMachine,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_SetStateMachine__
            );
  return;
}



// ===== CloudData.PlayGamesManager.<LoadGameDataAsync>d__13$$MoveNext  @ VA 0xEAF8FC (file offset 0xEAB8FC)
// il2cpp signature: void CloudData_PlayGamesManager__LoadGameDataAsync_d__13__MoveNext (CloudData_PlayGamesManager__LoadGameDataAsync_d__13_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<LoadGameDataAsync>d__13__MoveNext
               (CloudData_PlayGamesManager__LoadGameDataAsync_d__13_o *__this,MethodInfo *method)

{
  int iVar1;
  ushort uVar2;
  long lVar3;
  bool bVar4;
  Il2CppObject *__this_00;
  Il2CppClass *__this_01;
  GooglePlayGames_PlayGamesPlatform_o *__this_02;
  GooglePlayGames_BasicApi_SavedGame_ISavedGameClient_o *pGVar5;
  undefined8 uVar6;
  VirtualInvokeData *pVVar7;
  System_Threading_Tasks_Task_TResult__o *__this_03;
  MethodInfo *extraout_x1;
  MethodInfo *in_x3;
  GooglePlayGames_BasicApi_SavedGame_ISavedGameClient_c *pGVar8;
  ulong uVar9;
  int32_t *piVar10;
  CloudData_PlayGamesManager_o *pCVar11;
  GooglePlayGames_BasicApi_SavedGame_ISavedGameMetadata_o *pGVar12;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar13;
  System_Runtime_CompilerServices_TaskAwaiter_TResult__Fields SStack_48;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_38;
  
  if ((bRam000000000205a6dd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5fd8);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_AwaitUnsafeOnCompleted<TaskAwaiter<byte[]>,_PlayGamesManager_<LoadGameDataAsync>d__13>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_SetResult__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60b8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede870);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<byte[]>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<byte[]>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_TaskCompletionSource<byte[]>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_TaskCompletionSource<byte[]>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda050);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<byte[]>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_CloudData_PlayGamesManager_<>c__DisplayClass13_0_<LoadGameDataAsync>b__0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&CloudData_PlayGamesManager_<>c__DisplayClass13_0_TypeInfo);
    bRam000000000205a6dd = 1;
    method = extraout_x1;
  }
  SStack_48.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
  if ((__this->fields).__1__state == 0) {
    SStack_48.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    pCVar11 = (__this->fields).__4__this;
    __this_00 = (Il2CppObject *)
                il2cpp_codegen_object_new
                          (_CloudData_PlayGamesManager_<>c__DisplayClass13_0_TypeInfo,method);
    System_Object___ctor(__this_00,(MethodInfo *)0x0);
    __this_01 = (Il2CppClass *)il2cpp_codegen_object_new(_DAT_01eda050);
    System_Threading_Tasks_TaskCompletionSource<__Il2CppFullySharedGenericType>___ctor
              ((System_Threading_Tasks_TaskCompletionSource_TResult__o *)__this_01,
               _Method_System_Threading_Tasks_TaskCompletionSource<byte[]>__ctor__);
    if (__this_00 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_00[1].klass = __this_01;
    if (pCVar11 == (CloudData_PlayGamesManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_02 = (pCVar11->fields)._PlayGamesPlatform_k__BackingField;
    if (__this_02 == (GooglePlayGames_PlayGamesPlatform_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pGVar5 = GooglePlayGames_PlayGamesPlatform__get_SavedGame(__this_02,(MethodInfo *)0x0);
    pGVar12 = (__this->fields).game;
    uVar6 = il2cpp_codegen_object_new(_DAT_01ed5fd8);
    System_Action<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    if (pGVar5 == (GooglePlayGames_BasicApi_SavedGame_ISavedGameClient_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pGVar8 = pGVar5->klass;
    uVar2._0_1_ = (pGVar8->_2).rank;
    uVar2._1_1_ = (pGVar8->_2).minimumAlignment;
    uVar9 = (ulong)uVar2;
    if (uVar9 != 0) {
      piVar10 = &((pGVar8->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2))->interfaceType == _DAT_01ede870) {
          pVVar7 = pGVar8->vtable + (*piVar10 + 2);
          goto LAB_00eafae4;
        }
        uVar9 = uVar9 - 1;
        piVar10 = piVar10 + 4;
      } while (uVar9 != 0);
    }
    pVVar7 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(pGVar5,_DAT_01ede870,2);
LAB_00eafae4:
    in_x3 = pVVar7->method;
    (*pVVar7->methodPtr)(pGVar5,pGVar12,uVar6);
    if (__this_00[1].klass == (Il2CppClass *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_03 = (System_Threading_Tasks_Task_TResult__o *)((__this_00[1].klass)->_1).name;
    if (__this_03 == (System_Threading_Tasks_Task_TResult__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_48.m_task =
         (System_Threading_Tasks_Task_TResult__o *)
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   (__this_03,_Method_System_Threading_Tasks_Task<byte[]>_GetAwaiter__);
    bVar4 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&SStack_48,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<byte[]>_get_IsCompleted__
                      );
    lVar3 = _DAT_01ed60b8;
    if (!bVar4) {
      (__this->fields).__1__state = 0;
      (__this->fields).__u__1.fields.m_task = SStack_48.m_task;
      if (*(int *)(lVar3 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                 &(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_48,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_AwaitUnsafeOnCompleted<TaskAwaiter<byte[]>,_PlayGamesManager_<LoadGameDataAsync>d__13>__
                );
      return;
    }
  }
  UVar13 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                     ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&SStack_48,
                      (MethodInfo_10646A8 *)&stack0xffffffffffffffc8);
  lVar3 = _DAT_01ed60b8;
  iVar1 = *(int *)(_DAT_01ed60b8 + 0xe4);
  (__this->fields).__1__state = -2;
  if (iVar1 == 0) {
    il2cpp_codegen_runtime_class_init(lVar3,UVar13.monitor);
  }
  UVar13.monitor =
       _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_SetResult__;
  UVar13.klass = pUStack_38;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetResult
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,UVar13,(MethodInfo_F905DC *)in_x3);
  return;
}



// ===== CloudData.PlayGamesManager.<LoadGameDataAsync>d__13$$SetStateMachine  @ VA 0xEAFCDC (file offset 0xEABCDC)
// il2cpp signature: void CloudData_PlayGamesManager__LoadGameDataAsync_d__13__SetStateMachine (CloudData_PlayGamesManager__LoadGameDataAsync_d__13_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<LoadGameDataAsync>d__13__SetStateMachine
               (CloudData_PlayGamesManager__LoadGameDataAsync_d__13_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a6de & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_SetStateMachine__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60b8);
    bRam000000000205a6de = 1;
  }
  if (*(int *)(_DAT_01ed60b8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetStateMachine
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,stateMachine,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<byte[]>_SetStateMachine__
            );
  return;
}



// ===== CloudData.PlayGamesManager.<OpenGameAsync>d__12$$MoveNext  @ VA 0xEAFD58 (file offset 0xEABD58)
// il2cpp signature: void CloudData_PlayGamesManager__OpenGameAsync_d__12__MoveNext (CloudData_PlayGamesManager__OpenGameAsync_d__12_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<OpenGameAsync>d__12__MoveNext
               (CloudData_PlayGamesManager__OpenGameAsync_d__12_o *__this,MethodInfo *method)

{
  int iVar1;
  ushort uVar2;
  long lVar3;
  bool bVar4;
  Il2CppObject *__this_00;
  Il2CppClass *__this_01;
  GooglePlayGames_PlayGamesPlatform_o *__this_02;
  GooglePlayGames_BasicApi_SavedGame_ISavedGameClient_o *pGVar5;
  undefined8 uVar6;
  VirtualInvokeData *pVVar7;
  System_Threading_Tasks_Task_TResult__o *__this_03;
  MethodInfo *extraout_x1;
  MethodInfo_F905DC *in_x3;
  GooglePlayGames_BasicApi_SavedGame_ISavedGameClient_c *pGVar8;
  ulong uVar9;
  int32_t *piVar10;
  CloudData_PlayGamesManager_o *pCVar11;
  System_String_o *pSVar12;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar13;
  System_Runtime_CompilerServices_TaskAwaiter_TResult__Fields SStack_48;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_38;
  
  if ((bRam000000000205a6df & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5fe0);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<ISavedGameMetadata>_AwaitUnsafeOnCompleted<TaskAwaiter<ISavedGameMetadata>,_PlayGamesManager_<OpenGameAsync>d__12>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<ISavedGameMetadata>_SetResult__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60f0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede870);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<ISavedGameMetadata>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_TaskAwaiter<ISavedGameMetadata>_get_IsCompleted__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_TaskCompletionSource<ISavedGameMetadata>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_TaskCompletionSource<ISavedGameMetadata>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda060);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<ISavedGameMetadata>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_CloudData_PlayGamesManager_<>c__DisplayClass12_0_<OpenGameAsync>b__0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&CloudData_PlayGamesManager_<>c__DisplayClass12_0_TypeInfo);
    bRam000000000205a6df = 1;
    method = extraout_x1;
  }
  SStack_48.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
  if ((__this->fields).__1__state == 0) {
    SStack_48.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    pCVar11 = (__this->fields).__4__this;
    __this_00 = (Il2CppObject *)
                il2cpp_codegen_object_new
                          (_CloudData_PlayGamesManager_<>c__DisplayClass12_0_TypeInfo,method);
    System_Object___ctor(__this_00,(MethodInfo *)0x0);
    __this_01 = (Il2CppClass *)il2cpp_codegen_object_new(_DAT_01eda060);
    System_Threading_Tasks_TaskCompletionSource<__Il2CppFullySharedGenericType>___ctor
              ((System_Threading_Tasks_TaskCompletionSource_TResult__o *)__this_01,
               _Method_System_Threading_Tasks_TaskCompletionSource<ISavedGameMetadata>__ctor__);
    if (__this_00 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_00[1].klass = __this_01;
    if (pCVar11 == (CloudData_PlayGamesManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_02 = (pCVar11->fields)._PlayGamesPlatform_k__BackingField;
    if (__this_02 == (GooglePlayGames_PlayGamesPlatform_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pGVar5 = GooglePlayGames_PlayGamesPlatform__get_SavedGame(__this_02,(MethodInfo *)0x0);
    pSVar12 = (__this->fields).filename;
    uVar6 = il2cpp_codegen_object_new(_DAT_01ed5fe0);
    System_Action<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    if (pGVar5 == (GooglePlayGames_BasicApi_SavedGame_ISavedGameClient_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pGVar8 = pGVar5->klass;
    uVar2._0_1_ = (pGVar8->_2).rank;
    uVar2._1_1_ = (pGVar8->_2).minimumAlignment;
    uVar9 = (ulong)uVar2;
    if (uVar9 != 0) {
      piVar10 = &((pGVar8->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2))->interfaceType == _DAT_01ede870) {
          pVVar7 = pGVar8->vtable + *piVar10;
          goto LAB_00eaff3c;
        }
        uVar9 = uVar9 - 1;
        piVar10 = piVar10 + 4;
      } while (uVar9 != 0);
    }
    pVVar7 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(pGVar5,_DAT_01ede870,0);
LAB_00eaff3c:
    in_x3 = (MethodInfo_F905DC *)&Elf64_Ehdr_00000000.e_ident_data;
    (*pVVar7->methodPtr)(pGVar5,pSVar12,0,5,uVar6,pVVar7->method);
    if (__this_00[1].klass == (Il2CppClass *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_03 = (System_Threading_Tasks_Task_TResult__o *)((__this_00[1].klass)->_1).name;
    if (__this_03 == (System_Threading_Tasks_Task_TResult__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_48.m_task =
         (System_Threading_Tasks_Task_TResult__o *)
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   (__this_03,_Method_System_Threading_Tasks_Task<ISavedGameMetadata>_GetAwaiter__);
    bVar4 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&SStack_48,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<ISavedGameMetadata>_get_IsCompleted__
                      );
    lVar3 = _DAT_01ed60f0;
    if (!bVar4) {
      (__this->fields).__1__state = 0;
      (__this->fields).__u__1.fields.m_task = SStack_48.m_task;
      if (*(int *)(lVar3 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                 &(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_48,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<ISavedGameMetadata>_AwaitUnsafeOnCompleted<TaskAwaiter<ISavedGameMetadata>,_PlayGamesManager_<OpenGameAsync>d__12>__
                );
      return;
    }
  }
  UVar13 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                     ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&SStack_48,
                      (MethodInfo_10646A8 *)&stack0xffffffffffffffc8);
  lVar3 = _DAT_01ed60f0;
  iVar1 = *(int *)(_DAT_01ed60f0 + 0xe4);
  (__this->fields).__1__state = -2;
  if (iVar1 == 0) {
    il2cpp_codegen_runtime_class_init(lVar3,UVar13.monitor);
  }
  UVar13.monitor =
       _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<ISavedGameMetadata>_SetResult__
  ;
  UVar13.klass = pUStack_38;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetResult
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,UVar13,in_x3);
  return;
}



// ===== CloudData.PlayGamesManager.<OpenGameAsync>d__12$$SetStateMachine  @ VA 0xEB013C (file offset 0xEAC13C)
// il2cpp signature: void CloudData_PlayGamesManager__OpenGameAsync_d__12__SetStateMachine (CloudData_PlayGamesManager__OpenGameAsync_d__12_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<OpenGameAsync>d__12__SetStateMachine
               (CloudData_PlayGamesManager__OpenGameAsync_d__12_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a6e0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<ISavedGameMetadata>_SetStateMachine__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60f0);
    bRam000000000205a6e0 = 1;
  }
  if (*(int *)(_DAT_01ed60f0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetStateMachine
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,stateMachine,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<ISavedGameMetadata>_SetStateMachine__
            );
  return;
}



// ===== CloudData.PlayGamesManager.<SaveGameAsync>d__14$$MoveNext  @ VA 0xEB01B8 (file offset 0xEAC1B8)
// il2cpp signature: void CloudData_PlayGamesManager__SaveGameAsync_d__14__MoveNext (CloudData_PlayGamesManager__SaveGameAsync_d__14_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<SaveGameAsync>d__14__MoveNext
               (CloudData_PlayGamesManager__SaveGameAsync_d__14_o *__this,MethodInfo *method)

{
  int iVar1;
  MethodInfo_F05764 *pMVar2;
  bool bVar3;
  System_Threading_Tasks_Task_ISavedGameMetadata__o *__this_00;
  System_Threading_Tasks_Task_o *__this_01;
  MethodInfo *in_x2;
  MethodInfo *in_x3;
  CloudData_PlayGamesManager_o *__this_02;
  undefined1 auVar4 [16];
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar5;
  undefined1 auStack_38 [16];
  GooglePlayGames_BasicApi_SavedGame_ISavedGameMetadata_o *pGStack_28;
  
  auVar4._8_8_ = method;
  auVar4._0_8_ = __this;
  if ((bRam000000000205a6e1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<ISavedGameMetadata>,_PlayGamesManager_<SaveGameAsync>d__14>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_PlayGamesManager_<SaveGameAsync>d__14>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<ISavedGameMetadata>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_TaskAwaiter<ISavedGameMetadata>_get_IsCompleted__
              );
    auVar4 = il2cpp_codegen_initialize_runtime_metadata
                       (&Method_System_Threading_Tasks_Task<ISavedGameMetadata>_GetAwaiter__);
    bRam000000000205a6e1 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_02 = (__this->fields).__4__this;
  auStack_38._0_8_ = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  auStack_38._8_8_ = (System_Threading_Tasks_Task_TResult__o *)0x0;
  if (iVar1 == 0) {
    auStack_38._8_8_ = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 == 1) {
      auStack_38._0_8_ = (__this->fields).__u__2.fields.m_task;
      (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
      (__this->fields).__1__state = -1;
      goto LAB_00eb02f0;
    }
    if (__this_02 == (CloudData_PlayGamesManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(auVar4._0_8_,auVar4._8_8_);
    }
    __this_00 = CloudData_PlayGamesManager__OpenGameAsync(__this_02,(__this->fields).filename,in_x2)
    ;
    if (__this_00 == (System_Threading_Tasks_Task_ISavedGameMetadata__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    auStack_38._8_8_ =
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   ((System_Threading_Tasks_Task_TResult__o *)__this_00,
                    _Method_System_Threading_Tasks_Task<ISavedGameMetadata>_GetAwaiter__);
    bVar3 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)
                       ((long)auStack_38 + 8),
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<ISavedGameMetadata>_get_IsCompleted__
                      );
    if (!bVar3) {
      (__this->fields).__1__state = 0;
      pMVar2 = 
      _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<ISavedGameMetadata>,_PlayGamesManager_<SaveGameAsync>d__14>__
      ;
      (__this->fields).__u__1.fields.m_task =
           (System_Threading_Tasks_Task_TResult__o *)auStack_38._8_8_;
      System_Runtime_CompilerServices_AsyncVoidMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)(auStack_38 + 8),
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,pMVar2);
      return;
    }
  }
  UVar5 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                    ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)((long)auStack_38 + 8),
                     (MethodInfo_10646A8 *)&stack0xffffffffffffffd8);
  if (__this_02 == (CloudData_PlayGamesManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception(UVar5.klass,UVar5.monitor);
  }
  __this_01 = CloudData_PlayGamesManager__SaveGameDataAsync
                        (__this_02,pGStack_28,(__this->fields).data,in_x3);
  if (__this_01 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  auStack_38._0_8_ = System_Threading_Tasks_Task__GetAwaiter(__this_01,(MethodInfo *)0x0);
  bVar3 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                    ((System_Runtime_CompilerServices_TaskAwaiter_o)auStack_38,(MethodInfo *)0x0);
  if (!bVar3) {
    (__this->fields).__1__state = 1;
    pMVar2 = 
    _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_PlayGamesManager_<SaveGameAsync>d__14>__
    ;
    (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)auStack_38._0_8_;
    System_Runtime_CompilerServices_AsyncVoidMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
              (&(__this->fields).__t__builder,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)auStack_38,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,pMVar2);
    return;
  }
LAB_00eb02f0:
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)auStack_38,(MethodInfo *)0x0);
  (__this->fields).__1__state = -2;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.PlayGamesManager.<SaveGameAsync>d__14$$SetStateMachine  @ VA 0xEB045C (file offset 0xEAC45C)
// il2cpp signature: void CloudData_PlayGamesManager__SaveGameAsync_d__14__SetStateMachine (CloudData_PlayGamesManager__SaveGameAsync_d__14_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<SaveGameAsync>d__14__SetStateMachine
               (CloudData_PlayGamesManager__SaveGameAsync_d__14_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.PlayGamesManager.<SaveGameDataAsync>d__15$$MoveNext  @ VA 0xEB0468 (file offset 0xEAC468)
// il2cpp signature: void CloudData_PlayGamesManager__SaveGameDataAsync_d__15__MoveNext (CloudData_PlayGamesManager__SaveGameDataAsync_d__15_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<SaveGameDataAsync>d__15__MoveNext
               (CloudData_PlayGamesManager__SaveGameDataAsync_d__15_o *__this,MethodInfo *method)

{
  GooglePlayGames_BasicApi_SavedGame_ISavedGameMetadata_o *pGVar1;
  System_Byte_array *pSVar2;
  ushort uVar3;
  long lVar4;
  bool bVar5;
  Il2CppObject *__this_00;
  Il2CppClass *__this_01;
  System_String_o *pSVar6;
  GooglePlayGames_PlayGamesPlatform_o *__this_02;
  GooglePlayGames_BasicApi_SavedGame_ISavedGameClient_o *pGVar7;
  undefined8 uVar8;
  VirtualInvokeData *pVVar9;
  System_Threading_Tasks_Task_TResult__o *__this_03;
  MethodInfo *extraout_x1;
  GooglePlayGames_BasicApi_SavedGame_ISavedGameClient_c *pGVar10;
  ulong uVar11;
  int32_t *piVar12;
  CloudData_PlayGamesManager_o *pCVar13;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar14;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_e0;
  Il2CppMethodPointer pIStack_d0;
  System_String_o *pSStack_c8;
  InvokerMethod pIStack_c0;
  System_Byte_array *pSStack_b8;
  System_Runtime_CompilerServices_TaskAwaiter_TResult__c *pSStack_b0;
  System_TimeSpan_o SStack_a8;
  Il2CppMethodPointer pIStack_a0;
  System_String_o *pSStack_98;
  InvokerMethod pIStack_90;
  System_Byte_array *pSStack_88;
  System_Runtime_CompilerServices_TaskAwaiter_TResult__c *pSStack_80;
  System_TimeSpan_Fields SStack_78;
  undefined1 auStack_70 [24];
  System_Byte_array *pSStack_58;
  System_Runtime_CompilerServices_TaskAwaiter_TResult__c *pSStack_50;
  System_TimeSpan_Fields SStack_48;
  
  if ((bRam000000000205a6e2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5fe0);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<ISavedGameMetadata>,_PlayGamesManager_<SaveGameDataAsync>d__15>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edcde0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede870);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<ISavedGameMetadata>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_TaskAwaiter<ISavedGameMetadata>_get_IsCompleted__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_TaskCompletionSource<ISavedGameMetadata>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_TaskCompletionSource<ISavedGameMetadata>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda060);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<ISavedGameMetadata>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_CloudData_PlayGamesManager_<>c__DisplayClass15_0_<SaveGameDataAsync>b__0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&CloudData_PlayGamesManager_<>c__DisplayClass15_0_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8061);
    bRam000000000205a6e2 = 1;
    method = extraout_x1;
  }
  UStack_e0.monitor = (void *)0x0;
  pSStack_c8 = (System_String_o *)0x0;
  pIStack_d0 = (Il2CppMethodPointer)0x0;
  pSStack_b8 = (System_Byte_array *)0x0;
  pIStack_c0 = (InvokerMethod)0x0;
  SStack_a8.fields._ticks = (System_TimeSpan_Fields)0;
  pSStack_b0 = (System_Runtime_CompilerServices_TaskAwaiter_TResult__c *)0x0;
  pSStack_98 = (System_String_o *)0x0;
  pIStack_a0 = (Il2CppMethodPointer)0x0;
  pSStack_88 = (System_Byte_array *)0x0;
  pIStack_90 = (InvokerMethod)0x0;
  SStack_78._ticks = 0;
  pSStack_80 = (System_Runtime_CompilerServices_TaskAwaiter_TResult__c *)0x0;
  UStack_e0.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  if ((__this->fields).__1__state == 0) {
    UStack_e0.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
         (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    pCVar13 = (__this->fields).__4__this;
    __this_00 = (Il2CppObject *)
                il2cpp_codegen_object_new
                          (_CloudData_PlayGamesManager_<>c__DisplayClass15_0_TypeInfo,method);
    System_Object___ctor(__this_00,(MethodInfo *)0x0);
    __this_01 = (Il2CppClass *)il2cpp_codegen_object_new(_DAT_01eda060);
    System_Threading_Tasks_TaskCompletionSource<__Il2CppFullySharedGenericType>___ctor
              ((System_Threading_Tasks_TaskCompletionSource_TResult__o *)__this_01,
               _Method_System_Threading_Tasks_TaskCompletionSource<ISavedGameMetadata>__ctor__);
    if (__this_00 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_00[1].klass = __this_01;
    pSStack_b8 = (System_Byte_array *)0x0;
    pIStack_c0 = (InvokerMethod)0x0;
    SStack_a8.fields._ticks = (System_TimeSpan_Fields)0;
    pSStack_b0 = (System_Runtime_CompilerServices_TaskAwaiter_TResult__c *)0x0;
    pSStack_c8 = (System_String_o *)0x0;
    pIStack_d0 = (Il2CppMethodPointer)0x0;
    if (*(int *)(_DAT_01edcde0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UStack_e0.monitor = (void *)System_DateTime__get_Now((MethodInfo *)0x0);
    pSVar6 = System_DateTime__ToString((System_DateTime_o)&UStack_e0.monitor,(MethodInfo *)0x0);
    pSVar6 = System_String__Concat(_StringLiteral_8061,pSVar6,(MethodInfo *)0x0);
    GooglePlayGames_BasicApi_SavedGame_SavedGameMetadataUpdate_Builder__WithUpdatedDescription
              ((GooglePlayGames_BasicApi_SavedGame_SavedGameMetadataUpdate_Builder_o *)auStack_70,
               (GooglePlayGames_BasicApi_SavedGame_SavedGameMetadataUpdate_Builder_o *)&pIStack_d0,
               pSVar6,(MethodInfo *)0x0);
    SStack_a8.fields._ticks = (System_TimeSpan_Fields)(System_TimeSpan_Fields)SStack_48._ticks;
    pSStack_b0 = pSStack_50;
    pSStack_c8 = (System_String_o *)auStack_70._8_8_;
    pIStack_d0 = (Il2CppMethodPointer)auStack_70._0_8_;
    pSStack_b8 = pSStack_58;
    pIStack_c0 = (InvokerMethod)auStack_70._16_8_;
    GooglePlayGames_BasicApi_SavedGame_SavedGameMetadataUpdate_Builder__Build
              ((GooglePlayGames_BasicApi_SavedGame_SavedGameMetadataUpdate_o *)auStack_70,
               (GooglePlayGames_BasicApi_SavedGame_SavedGameMetadataUpdate_Builder_o *)&pIStack_d0,
               (MethodInfo *)0x0);
    SStack_78._ticks = SStack_48._ticks;
    pSStack_80 = pSStack_50;
    pSStack_98 = (System_String_o *)auStack_70._8_8_;
    pIStack_a0 = (Il2CppMethodPointer)auStack_70._0_8_;
    pSStack_88 = pSStack_58;
    pIStack_90 = (InvokerMethod)auStack_70._16_8_;
    if (pCVar13 == (CloudData_PlayGamesManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_02 = (pCVar13->fields)._PlayGamesPlatform_k__BackingField;
    if (__this_02 == (GooglePlayGames_PlayGamesPlatform_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pGVar7 = GooglePlayGames_PlayGamesPlatform__get_SavedGame(__this_02,(MethodInfo *)0x0);
    pGVar1 = (__this->fields).game;
    pSVar2 = (__this->fields).data;
    uVar8 = il2cpp_codegen_object_new(_DAT_01ed5fe0);
    System_Action<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    if (pGVar7 == (GooglePlayGames_BasicApi_SavedGame_ISavedGameClient_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pGVar10 = pGVar7->klass;
    uVar3._0_1_ = (pGVar10->_2).rank;
    uVar3._1_1_ = (pGVar10->_2).minimumAlignment;
    uVar11 = (ulong)uVar3;
    if (uVar11 != 0) {
      piVar12 = &((pGVar10->_1).interfaceOffsets)->offset;
      do {
        if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2))->interfaceType == _DAT_01ede870) {
          pVVar9 = pGVar10->vtable + (*piVar12 + 4);
          goto LAB_00eb0708;
        }
        uVar11 = uVar11 - 1;
        piVar12 = piVar12 + 4;
      } while (uVar11 != 0);
    }
    pVVar9 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(pGVar7,_DAT_01ede870,4);
LAB_00eb0708:
    SStack_48._ticks = SStack_78._ticks;
    pSStack_50 = pSStack_80;
    auStack_70._8_8_ = pSStack_98;
    auStack_70._0_8_ = pIStack_a0;
    pSStack_58 = pSStack_88;
    auStack_70._16_8_ = pIStack_90;
    (*pVVar9->methodPtr)(pGVar7,pGVar1,auStack_70,pSVar2,uVar8,pVVar9->method);
    if (__this_00[1].klass == (Il2CppClass *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_03 = (System_Threading_Tasks_Task_TResult__o *)((__this_00[1].klass)->_1).name;
    if (__this_03 == (System_Threading_Tasks_Task_TResult__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UStack_e0.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   (__this_03,_Method_System_Threading_Tasks_Task<ISavedGameMetadata>_GetAwaiter__);
    bVar5 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&UStack_e0,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<ISavedGameMetadata>_get_IsCompleted__
                      );
    if (!bVar5) {
      (__this->fields).__1__state = 0;
      lVar4 = _DAT_01edbbc8;
      (__this->fields).__u__1.fields.m_task =
           (System_Threading_Tasks_Task_TResult__o *)UStack_e0.klass;
      if (*(int *)(lVar4 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,&UStack_e0,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<ISavedGameMetadata>,_PlayGamesManager_<SaveGameDataAsync>d__15>__
                );
      return;
    }
  }
  UVar14 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                     ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&UStack_e0,
                      (MethodInfo_10646A8 *)auStack_70);
  (__this->fields).__1__state = -2;
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edbbc8,UVar14.monitor);
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.PlayGamesManager.<SaveGameDataAsync>d__15$$SetStateMachine  @ VA 0xEB0918 (file offset 0xEAC918)
// il2cpp signature: void CloudData_PlayGamesManager__SaveGameDataAsync_d__15__SetStateMachine (CloudData_PlayGamesManager__SaveGameDataAsync_d__15_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager_<SaveGameDataAsync>d__15__SetStateMachine
               (CloudData_PlayGamesManager__SaveGameDataAsync_d__15_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a6e3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a6e3 = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.PlayGamesManager$$OnSavedGameRequestComplete<__Il2CppFullySharedGenericType>  @ VA 0xF48298 (file offset 0xF44298)
// il2cpp signature: void CloudData_PlayGamesManager__OnSavedGameRequestComplete___Il2CppFullySharedGenericType_ (int32_t status, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o result, System_Threading_Tasks_TaskCompletionSource_TResult__o* promise, const MethodInfo_F48298* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_PlayGamesManager__OnSavedGameRequestComplete<__Il2CppFullySharedGenericType>
               (int32_t status,Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o result,
               System_Threading_Tasks_TaskCompletionSource_TResult__o *promise,
               MethodInfo_F48298 *method)

{
  int iVar1;
  long lVar2;
  System_String_o *message;
  System_Exception_o *__this;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar3;
  System_Threading_Tasks_TaskCompletionSource_TResult__o *__this_00;
  MethodInfo_1064ACC *method_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar4;
  void *pvVar5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o result_00;
  undefined1 auStack_80 [16];
  undefined8 uStack_70;
  int32_t iStack_68;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_60;
  void *pvStack_58;
  
  __this_00 = (System_Threading_Tasks_TaskCompletionSource_TResult__o *)result.monitor;
  pUVar3 = result.klass;
  lVar2 = tpidr_el0;
  pvStack_58 = *(void **)(lVar2 + 0x28);
  pvVar5 = promise[2].monitor;
  method_00 = (MethodInfo_1064ACC *)promise;
  pUStack_60 = pUVar3;
  if (pvVar5 == (void *)0x0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5e0);
    il2cpp_codegen_initialize_runtime_metadata
              (&GooglePlayGames_BasicApi_SavedGame_SavedGameRequestStatus_TypeInfo);
    pvVar5 = promise[2].monitor;
    if (pvVar5 == (void *)0x0) {
      func_0x00d58c34(promise);
      pvVar5 = promise[2].monitor;
    }
  }
  pUVar4 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
           (auStack_80 + -((ulong)*(uint *)(*(long *)((long)pvVar5 + 8) + 0xfc) + 0xf & 0x1fffffff0)
           );
  if (status == 1) {
    iVar1 = *(int *)(*(long *)((long)pvVar5 + 8) + 0x28);
    if (-1 < iVar1) {
      pUVar3 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffa0;
    }
    func_0x01d1c5e0(pUVar4,pUVar3);
    if (__this_00 == (System_Threading_Tasks_TaskCompletionSource_TResult__o *)0x0) {
LAB_00f483f4:
      if (*(void **)(lVar2 + 0x28) == pvStack_58) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      goto LAB_00f48408;
    }
    if (-1 < iVar1) {
      pUVar4 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(pUVar4->_1).image;
    }
    result_00.monitor = *(void **)((long)pvVar5 + 0x10);
    result_00.klass = pUVar4;
    System_Threading_Tasks_TaskCompletionSource<__Il2CppFullySharedGenericType>__SetResult
              (__this_00,result_00,method_00);
  }
  else {
    auStack_80._8_8_ = _GooglePlayGames_BasicApi_SavedGame_SavedGameRequestStatus_TypeInfo;
    uStack_70 = 0xffffffffffffffff;
    iStack_68 = status;
    message = System_Enum__ToString((System_Enum_o *)(auStack_80 + 8),(MethodInfo *)0x0);
    __this = (System_Exception_o *)il2cpp_codegen_object_new(_DAT_01edd5e0);
    System_Exception___ctor(__this,message,(MethodInfo *)0x0);
    if (__this_00 == (System_Threading_Tasks_TaskCompletionSource_TResult__o *)0x0)
    goto LAB_00f483f4;
    System_Threading_Tasks_TaskCompletionSource<__Il2CppFullySharedGenericType>__SetException
              (__this_00,__this,*(MethodInfo_1064994 **)((long)promise[2].monitor + 0x18));
  }
  if (*(void **)(lVar2 + 0x28) == pvStack_58) {
    return;
  }
LAB_00f48408:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}


