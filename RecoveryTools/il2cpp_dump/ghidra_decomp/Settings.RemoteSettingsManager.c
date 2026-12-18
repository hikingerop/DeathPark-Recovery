// Ghidra 11.4.2 decompilation of IL2CPP class Settings.RemoteSettingsManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Settings.RemoteSettingsManager$$get_IsClownSkinAvailable  @ VA 0xE9FD48 (file offset 0xE9BD48)
// il2cpp signature: bool Settings_RemoteSettingsManager__get_IsClownSkinAvailable (Settings_RemoteSettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Settings_RemoteSettingsManager__get_IsClownSkinAvailable
               (Settings_RemoteSettingsManager_o *__this,MethodInfo *method)

{
  return true;
}



// ===== Settings.RemoteSettingsManager$$get_FirebaseRemoteConfig  @ VA 0xEA62E0 (file offset 0xEA22E0)
// il2cpp signature: Firebase_RemoteConfig_FirebaseRemoteConfig_o* Settings_RemoteSettingsManager__get_FirebaseRemoteConfig (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Firebase_RemoteConfig_FirebaseRemoteConfig_o *
Settings_RemoteSettingsManager__get_FirebaseRemoteConfig(MethodInfo *method)

{
  Firebase_RemoteConfig_FirebaseRemoteConfig_o *pFVar1;
  
  if ((bRam000000000205a662 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd848);
    bRam000000000205a662 = 1;
  }
  if (*(int *)(_DAT_01edd848 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pFVar1 = Firebase_RemoteConfig_FirebaseRemoteConfig__get_DefaultInstance((MethodInfo *)0x0);
  return pFVar1;
}



// ===== Settings.RemoteSettingsManager$$Start  @ VA 0xEA6330 (file offset 0xEA2330)
// il2cpp signature: System_Collections_IEnumerator_o* Settings_RemoteSettingsManager__Start (Settings_RemoteSettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
Settings_RemoteSettingsManager__Start(Settings_RemoteSettingsManager_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a663 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Settings_RemoteSettingsManager_<Start>d__8_TypeInfo)
    ;
    bRam000000000205a663 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_Settings_RemoteSettingsManager_<Start>d__8_TypeInfo,method)
  ;
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Settings.RemoteSettingsManager.<Start>d__8$$.ctor  @ VA 0xEA6390 (file offset 0xEA2390)
// il2cpp signature: void Settings_RemoteSettingsManager__Start_d__8___ctor (Settings_RemoteSettingsManager__Start_d__8_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Settings_RemoteSettingsManager_<Start>d__8___ctor
               (Settings_RemoteSettingsManager__Start_d__8_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Settings.RemoteSettingsManager$$Init  @ VA 0xEA63B8 (file offset 0xEA23B8)
// il2cpp signature: void Settings_RemoteSettingsManager__Init (Settings_RemoteSettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Settings_RemoteSettingsManager__Init
               (Settings_RemoteSettingsManager_o *__this,MethodInfo *method)

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o SStack_80;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_60;
  System_Runtime_CompilerServices_IAsyncStateMachine_o *pSStack_50;
  System_Action_o *pSStack_48;
  System_Threading_Tasks_Task_o *pSStack_40;
  Settings_RemoteSettingsManager_o *pSStack_38;
  undefined8 uStack_30;
  
  if ((bRam000000000205a664 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<RemoteSettingsManager_<Init>d__9>__
              );
    bRam000000000205a664 = 1;
  }
  uStack_30 = 0;
  pSStack_48 = (System_Action_o *)0x0;
  pSStack_50 = (System_Runtime_CompilerServices_IAsyncStateMachine_o *)0x0;
  pSStack_38 = (Settings_RemoteSettingsManager_o *)0x0;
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
  pSStack_38 = __this;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o *)((ulong)&UStack_60 | 8),
             &UStack_60,
             _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<RemoteSettingsManager_<Init>d__9>__
            );
  return;
}



// ===== Settings.RemoteSettingsManager$$InitUnsafe  @ VA 0xEA6448 (file offset 0xEA2448)
// il2cpp signature: System_Threading_Tasks_Task_bool__o* Settings_RemoteSettingsManager__InitUnsafe (Settings_RemoteSettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_bool__o *
Settings_RemoteSettingsManager__InitUnsafe
          (Settings_RemoteSettingsManager_o *__this,MethodInfo *method)

{
  System_Threading_Tasks_Task_bool__o *pSVar1;
  MethodInfo *extraout_x1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_88;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_70;
  System_Action_o *pSStack_60;
  System_Threading_Tasks_Task_TResult__o *pSStack_58;
  Settings_RemoteSettingsManager_o *pSStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  
  if ((bRam000000000205a665 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Create__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<RemoteSettingsManager_<InitUnsafe>d__10>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    bRam000000000205a665 = 1;
    method = extraout_x1;
  }
  uStack_40 = 0;
  uStack_48 = 0;
  pSStack_50 = (Settings_RemoteSettingsManager_o *)0x0;
  UStack_70.monitor = (void *)0x0;
  UStack_70.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_58 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_60 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01ed60c8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ed60c8,method);
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Create
            (&SStack_88,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Create__);
  pSStack_58 = SStack_88.fields.m_task;
  pSStack_60 = SStack_88.fields.m_coreState.fields.m_defaultContextAction;
  UStack_70.monitor = SStack_88.fields.m_coreState.fields.m_stateMachine;
  UStack_70.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_70.klass._4_4_,0xffffffff);
  pSStack_50 = __this;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             ((ulong)&UStack_70 | 8),&UStack_70,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<RemoteSettingsManager_<InitUnsafe>d__10>__
            );
  pSVar1 = (System_Threading_Tasks_Task_bool__o *)
           System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                      ((ulong)&UStack_70 | 8),
                      _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__
                     );
  return pSVar1;
}



// ===== Settings.RemoteSettingsManager$$get_IsActiveStartAds  @ VA 0xEA6538 (file offset 0xEA2538)
// il2cpp signature: bool Settings_RemoteSettingsManager__get_IsActiveStartAds (Settings_RemoteSettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Settings_RemoteSettingsManager__get_IsActiveStartAds
               (Settings_RemoteSettingsManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  Firebase_RemoteConfig_FirebaseRemoteConfig_o *__this_00;
  MethodInfo *method_00;
  Firebase_RemoteConfig_ConfigValue_o __this_01;
  Firebase_RemoteConfig_ConfigValue_Fields FStack_20;
  
  if ((bRam000000000205a666 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc708);
    __this = (Settings_RemoteSettingsManager_o *)
             il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13230);
    bRam000000000205a666 = 1;
  }
  FStack_20 = (Firebase_RemoteConfig_ConfigValue_Fields)ZEXT816(0);
  __this_00 = Settings_RemoteSettingsManager__get_FirebaseRemoteConfig((MethodInfo *)__this);
  if (__this_00 != (Firebase_RemoteConfig_FirebaseRemoteConfig_o *)0x0) {
    method_00 = (MethodInfo *)0x0;
    FStack_20 = (Firebase_RemoteConfig_ConfigValue_Fields)
                Firebase_RemoteConfig_FirebaseRemoteConfig__GetValue
                          (__this_00,_StringLiteral_13230,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edc708 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_01.fields._8_8_ = 0;
    __this_01.fields._Data_k__BackingField = (System_Byte_array *)&FStack_20;
    bVar1 = Firebase_RemoteConfig_ConfigValue__get_BooleanValue(__this_01,method_00);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Settings.RemoteSettingsManager$$.ctor  @ VA 0xEA65CC (file offset 0xEA25CC)
// il2cpp signature: void Settings_RemoteSettingsManager___ctor (Settings_RemoteSettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Settings_RemoteSettingsManager___ctor
               (Settings_RemoteSettingsManager_o *__this,MethodInfo *method)

{
  System_TimeSpan_o SVar1;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a667 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&System_TimeSpan_TypeInfo);
    bRam000000000205a667 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_System_TimeSpan_TypeInfo,method);
  }
  (__this->fields)._cacheExpirationInterval.fields._ticks =
       **(int64_t **)(_System_TimeSpan_TypeInfo + 0xb8);
  SVar1 = System_TimeSpan__FromSeconds(5.0,(MethodInfo *)0x0);
  (__this->fields)._fetchTimeout.fields._ticks = (int64_t)SVar1.fields._ticks;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Settings.RemoteSettingsManager.<Init>d__9$$MoveNext  @ VA 0xEA6648 (file offset 0xEA2648)
// il2cpp signature: void Settings_RemoteSettingsManager__Init_d__9__MoveNext (Settings_RemoteSettingsManager__Init_d__9_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Settings_RemoteSettingsManager_<Init>d__9__MoveNext
               (Settings_RemoteSettingsManager__Init_d__9_o *__this,MethodInfo *method)

{
  MethodInfo_F05764 *method_00;
  bool bVar1;
  System_Threading_Tasks_Task_bool__o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *method_01;
  Settings_RemoteSettingsManager_o *__this_01;
  undefined1 auStack_30 [16];
  
  if ((bRam000000000205a668 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_RemoteSettingsManager_<Init>d__9>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5352);
    bRam000000000205a668 = 1;
    method = extraout_x1;
  }
  auStack_30._0_8_ = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  if ((__this->fields).__1__state == 0) {
    auStack_30._0_8_ = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    __this_01 = (__this->fields).__4__this;
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
    }
    UnityEngine_Debug__Log(_StringLiteral_5352,(MethodInfo *)0x0);
    if (__this_01 == (Settings_RemoteSettingsManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_00 = Settings_RemoteSettingsManager__InitUnsafe(__this_01,method_01);
    if (__this_00 == (System_Threading_Tasks_Task_bool__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    auStack_30._0_8_ =
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   ((System_Threading_Tasks_Task_TResult__o *)__this_00,
                    _Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
    bVar1 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_30,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
    if (!bVar1) {
      (__this->fields).__1__state = 0;
      method_00 = 
      _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_RemoteSettingsManager_<Init>d__9>__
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
  System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)auStack_30,
             (MethodInfo_10646A8 *)(auStack_30 + 0xf));
  (__this->fields).__1__state = -2;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== Settings.RemoteSettingsManager.<Init>d__9$$SetStateMachine  @ VA 0xEA692C (file offset 0xEA292C)
// il2cpp signature: void Settings_RemoteSettingsManager__Init_d__9__SetStateMachine (Settings_RemoteSettingsManager__Init_d__9_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Settings_RemoteSettingsManager_<Init>d__9__SetStateMachine
               (Settings_RemoteSettingsManager__Init_d__9_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== Settings.RemoteSettingsManager.<InitUnsafe>d__10$$MoveNext  @ VA 0xEA6938 (file offset 0xEA2938)
// il2cpp signature: void Settings_RemoteSettingsManager__InitUnsafe_d__10__MoveNext (Settings_RemoteSettingsManager__InitUnsafe_d__10_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Settings_RemoteSettingsManager_<InitUnsafe>d__10__MoveNext
               (Settings_RemoteSettingsManager__InitUnsafe_d__10_o *__this,MethodInfo *method)

{
  int iVar1;
  long lVar2;
  bool bVar3;
  MethodInfo *method_00;
  System_Threading_Tasks_Task_bool__o *pSVar4;
  Firebase_RemoteConfig_FirebaseRemoteConfig_o *pFVar5;
  System_Threading_Tasks_Task_o *pSVar6;
  MethodInfo *method_01;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
  void *pvVar7;
  MethodInfo *method_02;
  MethodInfo *method_03;
  System_String_o *pSVar8;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *in_x3;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  undefined1 uVar9;
  Settings_RemoteSettingsManager_o *pSVar10;
  double dVar11;
  double dVar12;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar13;
  Firebase_RemoteConfig_ConfigSettings_o settings;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o result;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_00;
  undefined1 auStack_64 [12];
  undefined4 uStack_58;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  char acStack_38 [4];
  char cStack_34;
  
  method_00 = (MethodInfo *)__this;
  if ((bRam000000000205a669 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_RemoteSettingsManager_<InitUnsafe>d__10>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_RemoteSettingsManager_<InitUnsafe>d__10>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b68);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata(&System_TimeSpan_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13230);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5355);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5354);
    method_00 = (MethodInfo *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14078);
    bRam000000000205a669 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pSVar10 = (__this->fields).__4__this;
  UStack_50.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  UStack_50.monitor = (System_Threading_Tasks_Task_TResult__o *)0x0;
  acStack_38[0] = '\0';
  uStack_58 = 0;
  if (iVar1 < 2) {
    if (iVar1 == 0) {
      UStack_50.monitor = (__this->fields).__u__1.fields.m_task;
      (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
      (__this->fields).__1__state = -1;
LAB_00ea6b10:
      UVar13 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                         ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&UStack_50.monitor
                          ,(MethodInfo_10646A8 *)&stack0xffffffffffffffcc);
      if (cStack_34 == '\0') {
        if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(_DAT_01edce48,UVar13.monitor);
        }
        UnityEngine_Debug__LogError(_StringLiteral_5355,(MethodInfo *)0x0);
        uVar9 = 0;
        goto LAB_00ea6ec4;
      }
      pFVar5 = Settings_RemoteSettingsManager__get_FirebaseRemoteConfig((MethodInfo *)UVar13.klass);
      if (pSVar10 == (Settings_RemoteSettingsManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      dVar11 = System_TimeSpan__get_TotalMilliseconds
                         ((System_TimeSpan_o)&(pSVar10->fields)._fetchTimeout,(MethodInfo *)0x0);
      dVar12 = System_TimeSpan__get_TotalMilliseconds
                         ((System_TimeSpan_o)&(pSVar10->fields)._cacheExpirationInterval,
                          (MethodInfo *)0x0);
      if (pFVar5 == (Firebase_RemoteConfig_FirebaseRemoteConfig_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      settings.fields._MinimumFetchIntervalInMilliseconds_k__BackingField = (long)dVar12;
      settings.fields._FetchTimeoutInMilliseconds_k__BackingField = (long)dVar11;
      pSVar6 = Firebase_RemoteConfig_FirebaseRemoteConfig__SetConfigSettingsAsync
                         (pFVar5,settings,(MethodInfo *)0x0);
      if (pSVar6 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      UStack_50.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
           System_Threading_Tasks_Task__GetAwaiter(pSVar6,(MethodInfo *)0x0);
      bVar3 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                        ((System_Runtime_CompilerServices_TaskAwaiter_o)&UStack_50,(MethodInfo *)0x0
                        );
      if (!bVar3) {
        (__this->fields).__1__state = 1;
        lVar2 = _DAT_01ed60c8;
        (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)UStack_50.klass;
        if (*(int *)(lVar2 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                  ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                   &(__this->fields).__t__builder,&UStack_50,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                   _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_RemoteSettingsManager_<InitUnsafe>d__10>__
                  );
        return;
      }
    }
    else {
      if (iVar1 != 1) {
LAB_00ea6adc:
        pSVar4 = Settings_FirebaseHelper__Initialize(method_00);
        if (pSVar4 == (System_Threading_Tasks_Task_bool__o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        UStack_50.monitor =
             (void *)System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                               ((System_Threading_Tasks_Task_TResult__o *)pSVar4,
                                _Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
        bVar3 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                          ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)
                           &UStack_50.monitor,
                           _Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__
                          );
        if (!bVar3) {
          (__this->fields).__1__state = 0;
          lVar2 = _DAT_01ed60c8;
          (__this->fields).__u__1.fields.m_task =
               (System_Threading_Tasks_Task_TResult__o *)UStack_50.monitor;
          if (*(int *)(lVar2 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                    ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                     &(__this->fields).__t__builder,
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&UStack_50.monitor,
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                     _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_RemoteSettingsManager_<InitUnsafe>d__10>__
                    );
          return;
        }
        goto LAB_00ea6b10;
      }
      UStack_50.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
           (__this->fields).__u__2.fields.m_task;
      (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
      (__this->fields).__1__state = -1;
    }
    System_Runtime_CompilerServices_TaskAwaiter__GetResult
              ((System_Runtime_CompilerServices_TaskAwaiter_o)&UStack_50,(MethodInfo *)0x0);
    pFVar5 = Settings_RemoteSettingsManager__get_FirebaseRemoteConfig(method_01);
    __this_00 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
                il2cpp_codegen_object_new(_DAT_01ed6b68);
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
              (__this_00,_Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    cStack_34 = '\x01';
    pvVar7 = (void *)func_0x00d216f0(lRam0000000002067360,&stack0xffffffffffffffcc);
    if (__this_00 == (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UVar13.monitor = pvVar7;
    UVar13.klass = _StringLiteral_14078;
    value.monitor = in_x4;
    value.klass = _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              (__this_00,UVar13,value,in_x5);
    auStack_64[0] = 1;
    pvVar7 = (void *)func_0x00d216f0(lRam0000000002067360,auStack_64);
    key.monitor = pvVar7;
    key.klass = _StringLiteral_13230;
    value_00.monitor = in_x4;
    value_00.klass = _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
    in_x3 = _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
              (__this_00,key,value_00,in_x5);
    if (pFVar5 == (Firebase_RemoteConfig_FirebaseRemoteConfig_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar6 = Firebase_RemoteConfig_FirebaseRemoteConfig__SetDefaultsAsync
                       (pFVar5,(System_Collections_Generic_IDictionary_string__object__o *)__this_00
                        ,(MethodInfo *)0x0);
    if (pSVar6 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UStack_50.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
         System_Threading_Tasks_Task__GetAwaiter(pSVar6,(MethodInfo *)0x0);
    bVar3 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_o)&UStack_50,(MethodInfo *)0x0);
    if (!bVar3) {
      (__this->fields).__1__state = 2;
      lVar2 = _DAT_01ed60c8;
      (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)UStack_50.klass;
      if (*(int *)(lVar2 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                 &(__this->fields).__t__builder,&UStack_50,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_RemoteSettingsManager_<InitUnsafe>d__10>__
                );
      return;
    }
LAB_00ea6ca0:
    System_Runtime_CompilerServices_TaskAwaiter__GetResult
              ((System_Runtime_CompilerServices_TaskAwaiter_o)&UStack_50,(MethodInfo *)0x0);
    pFVar5 = Settings_RemoteSettingsManager__get_FirebaseRemoteConfig(method_02);
    if (pSVar10 == (Settings_RemoteSettingsManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if (pFVar5 == (Firebase_RemoteConfig_FirebaseRemoteConfig_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar6 = Firebase_RemoteConfig_FirebaseRemoteConfig__FetchAsync
                       (pFVar5,(System_TimeSpan_o)
                               (pSVar10->fields)._cacheExpirationInterval.fields._ticks,
                        (MethodInfo *)0x0);
    if (pSVar6 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UStack_50.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
         System_Threading_Tasks_Task__GetAwaiter(pSVar6,(MethodInfo *)0x0);
    bVar3 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_o)&UStack_50,(MethodInfo *)0x0);
    if (!bVar3) {
      (__this->fields).__1__state = 3;
      lVar2 = _DAT_01ed60c8;
      (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)UStack_50.klass;
      if (*(int *)(lVar2 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                 &(__this->fields).__t__builder,&UStack_50,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_RemoteSettingsManager_<InitUnsafe>d__10>__
                );
      return;
    }
LAB_00ea6ce4:
    System_Runtime_CompilerServices_TaskAwaiter__GetResult
              ((System_Runtime_CompilerServices_TaskAwaiter_o)&UStack_50,(MethodInfo *)0x0);
    pFVar5 = Settings_RemoteSettingsManager__get_FirebaseRemoteConfig(method_03);
    if (pFVar5 == (Firebase_RemoteConfig_FirebaseRemoteConfig_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar4 = Firebase_RemoteConfig_FirebaseRemoteConfig__ActivateAsync(pFVar5,(MethodInfo *)0x0);
    if (pSVar4 == (System_Threading_Tasks_Task_bool__o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UStack_50.monitor =
         (void *)System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                           ((System_Threading_Tasks_Task_TResult__o *)pSVar4,
                            _Method_System_Threading_Tasks_Task<bool>_GetAwaiter__);
    bVar3 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&UStack_50.monitor,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<bool>_get_IsCompleted__);
    if (!bVar3) {
      (__this->fields).__1__state = 4;
      lVar2 = _DAT_01ed60c8;
      (__this->fields).__u__1.fields.m_task =
           (System_Threading_Tasks_Task_TResult__o *)UStack_50.monitor;
      if (*(int *)(lVar2 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                 &(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&UStack_50.monitor,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_RemoteSettingsManager_<InitUnsafe>d__10>__
                );
      return;
    }
  }
  else {
    if (iVar1 == 2) {
      UStack_50.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
           (__this->fields).__u__2.fields.m_task;
      (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
      (__this->fields).__1__state = -1;
      goto LAB_00ea6ca0;
    }
    if (iVar1 == 3) {
      UStack_50.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
           (__this->fields).__u__2.fields.m_task;
      (__this->fields).__u__2.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
      (__this->fields).__1__state = -1;
      goto LAB_00ea6ce4;
    }
    if (iVar1 != 4) goto LAB_00ea6adc;
    UStack_50.monitor = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  UVar13 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                     ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&UStack_50.monitor,
                      (MethodInfo_10646A8 *)&stack0xffffffffffffffcc);
  acStack_38[0] = cStack_34;
  if (*(int *)(lRam0000000002067360 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(lRam0000000002067360,UVar13.monitor);
  }
  pSVar8 = System_Boolean__ToString(SUB81(acStack_38,0),(MethodInfo *)0x0);
  pSVar8 = System_String__Concat(_StringLiteral_5354,pSVar8,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Debug__Log((Il2CppObject *)pSVar8,(MethodInfo *)0x0);
  uVar9 = 1;
LAB_00ea6ec4:
  (__this->fields).__1__state = -2;
  if (*(int *)(_DAT_01ed60c8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  result.monitor = _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__;
  result.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffcc;
  cStack_34 = uVar9;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetResult
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,result,(MethodInfo_F905DC *)in_x3);
  return;
}



// ===== Settings.RemoteSettingsManager.<InitUnsafe>d__10$$SetStateMachine  @ VA 0xEA7134 (file offset 0xEA3134)
// il2cpp signature: void Settings_RemoteSettingsManager__InitUnsafe_d__10__SetStateMachine (Settings_RemoteSettingsManager__InitUnsafe_d__10_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Settings_RemoteSettingsManager_<InitUnsafe>d__10__SetStateMachine
               (Settings_RemoteSettingsManager__InitUnsafe_d__10_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a66a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetStateMachine__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    bRam000000000205a66a = 1;
  }
  if (*(int *)(_DAT_01ed60c8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetStateMachine
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,stateMachine,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetStateMachine__)
  ;
  return;
}



// ===== Settings.RemoteSettingsManager.<Start>d__8$$System.IDisposable.Dispose  @ VA 0xEA71B0 (file offset 0xEA31B0)
// il2cpp signature: void Settings_RemoteSettingsManager__Start_d__8__System_IDisposable_Dispose (Settings_RemoteSettingsManager__Start_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Settings_RemoteSettingsManager_<Start>d__8__System_IDisposable_Dispose
               (Settings_RemoteSettingsManager__Start_d__8_o *__this,MethodInfo *method)

{
  return;
}



// ===== Settings.RemoteSettingsManager.<Start>d__8$$MoveNext  @ VA 0xEA71B4 (file offset 0xEA31B4)
// il2cpp signature: bool Settings_RemoteSettingsManager__Start_d__8__MoveNext (Settings_RemoteSettingsManager__Start_d__8_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Settings_RemoteSettingsManager_<Start>d__8__MoveNext
               (Settings_RemoteSettingsManager__Start_d__8_o *__this,MethodInfo *method)

{
  int iVar1;
  Settings_RemoteSettingsManager_o *__this_00;
  UnityEngine_WaitForSeconds_o *__this_01;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a66b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a66b = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    __this_01 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
    UnityEngine_WaitForSeconds___ctor(__this_01,3.0,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_01;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    __this_00 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if (__this_00 == (Settings_RemoteSettingsManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    Settings_RemoteSettingsManager__Init(__this_00,method);
  }
  return iVar1 == 0;
}



// ===== Settings.RemoteSettingsManager.<Start>d__8$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xEA7254 (file offset 0xEA3254)
// il2cpp signature: Il2CppObject* Settings_RemoteSettingsManager__Start_d__8__System_Collections_Generic_IEnumerator_System_Object__get_Current (Settings_RemoteSettingsManager__Start_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Settings_RemoteSettingsManager_<Start>d__8__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Settings_RemoteSettingsManager__Start_d__8_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Settings.RemoteSettingsManager.<Start>d__8$$System.Collections.IEnumerator.Reset  @ VA 0xEA725C (file offset 0xEA325C)
// il2cpp signature: void Settings_RemoteSettingsManager__Start_d__8__System_Collections_IEnumerator_Reset (Settings_RemoteSettingsManager__Start_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Settings_RemoteSettingsManager_<Start>d__8__System_Collections_IEnumerator_Reset
               (Settings_RemoteSettingsManager__Start_d__8_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_Settings_RemoteSettingsManager_<Start>d__8_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Settings.RemoteSettingsManager.<Start>d__8$$System.Collections.IEnumerator.get_Current  @ VA 0xEA7294 (file offset 0xEA3294)
// il2cpp signature: Il2CppObject* Settings_RemoteSettingsManager__Start_d__8__System_Collections_IEnumerator_get_Current (Settings_RemoteSettingsManager__Start_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Settings_RemoteSettingsManager_<Start>d__8__System_Collections_IEnumerator_get_Current
          (Settings_RemoteSettingsManager__Start_d__8_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


