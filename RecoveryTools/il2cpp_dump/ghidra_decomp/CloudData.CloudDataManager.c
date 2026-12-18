// Ghidra 11.4.2 decompilation of IL2CPP class CloudData.CloudDataManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== CloudData.CloudDataManager$$get_Default  @ VA 0xEAC610 (file offset 0xEA8610)
// il2cpp signature: CloudData_CloudDataManager_o* CloudData_CloudDataManager__get_Default (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

CloudData_CloudDataManager_o * CloudData_CloudDataManager__get_Default(MethodInfo *method)

{
  if ((bRam000000000205a6b2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc500);
    bRam000000000205a6b2 = 1;
  }
  if (*(int *)(_DAT_01edc500 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  return (CloudData_CloudDataManager_o *)**(undefined8 **)(_DAT_01edc500 + 0xb8);
}



// ===== CloudData.CloudDataManager$$get_SaveLoadManager  @ VA 0xEAC668 (file offset 0xEA8668)
// il2cpp signature: SaveLoadManager_o* CloudData_CloudDataManager__get_SaveLoadManager (CloudData_CloudDataManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

SaveLoadManager_o *
CloudData_CloudDataManager__get_SaveLoadManager
          (CloudData_CloudDataManager_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  
  if ((bRam000000000205a6b3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    bRam000000000205a6b3 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SaveLoadManager_TypeInfo,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a2d4 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    cRam000000000205a2d4 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SaveLoadManager_TypeInfo,method);
  }
  return (SaveLoadManager_o *)**(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8);
}



// ===== CloudData.CloudDataManager$$get_PlayGamesManager  @ VA 0xEAC6F0 (file offset 0xEA86F0)
// il2cpp signature: CloudData_PlayGamesManager_o* CloudData_CloudDataManager__get_PlayGamesManager (CloudData_CloudDataManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

CloudData_PlayGamesManager_o *
CloudData_CloudDataManager__get_PlayGamesManager
          (CloudData_CloudDataManager_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  
  if ((bRam000000000205a6b4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0160);
    bRam000000000205a6b4 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01ee0160 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0160,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a73f == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0160);
    cRam000000000205a73f = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01ee0160 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0160,method);
  }
  return (CloudData_PlayGamesManager_o *)**(undefined8 **)(_DAT_01ee0160 + 0xb8);
}



// ===== CloudData.CloudDataManager$$TryEnable  @ VA 0xEAC778 (file offset 0xEA8778)
// il2cpp signature: System_Threading_Tasks_Task_bool__o* CloudData_CloudDataManager__TryEnable (CloudData_CloudDataManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_bool__o *
CloudData_CloudDataManager__TryEnable(CloudData_CloudDataManager_o *__this,MethodInfo *method)

{
  System_Threading_Tasks_Task_bool__o *pSVar1;
  MethodInfo *extraout_x1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_78;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_60;
  System_Action_o *pSStack_50;
  System_Threading_Tasks_Task_TResult__o *pSStack_48;
  CloudData_CloudDataManager_o *pCStack_40;
  undefined8 uStack_38;
  
  if ((bRam000000000205a6b5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Create__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<CloudDataManager_<TryEnable>d__7>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    bRam000000000205a6b5 = 1;
    method = extraout_x1;
  }
  uStack_38 = 0;
  pCStack_40 = (CloudData_CloudDataManager_o *)0x0;
  UStack_60.monitor = (void *)0x0;
  UStack_60.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_48 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_50 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01ed60c8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ed60c8,method);
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Create
            (&SStack_78,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Create__);
  pSStack_48 = SStack_78.fields.m_task;
  pSStack_50 = SStack_78.fields.m_coreState.fields.m_defaultContextAction;
  UStack_60.monitor = SStack_78.fields.m_coreState.fields.m_stateMachine;
  UStack_60.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_60.klass._4_4_,0xffffffff);
  pCStack_40 = __this;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             ((ulong)&UStack_60 | 8),&UStack_60,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<CloudDataManager_<TryEnable>d__7>__
            );
  pSVar1 = (System_Threading_Tasks_Task_bool__o *)
           System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                      ((ulong)&UStack_60 | 8),
                      _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__
                     );
  return pSVar1;
}



// ===== CloudData.CloudDataManager$$OnFileSaved  @ VA 0xEAC864 (file offset 0xEA8864)
// il2cpp signature: void CloudData_CloudDataManager__OnFileSaved (CloudData_CloudDataManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_CloudDataManager__OnFileSaved
               (CloudData_CloudDataManager_o *__this,MethodInfo *method)

{
  SaveLoadManager_o *__this_00;
  System_String_o *__this_01;
  CloudData_PlayGamesManager_o *__this_02;
  System_Text_Encoding_o *pSVar1;
  System_Byte_array *data;
  MethodInfo *method_00;
  MethodInfo *in_x3;
  undefined1 auVar2 [16];
  
  auVar2._8_8_ = method;
  auVar2._0_8_ = __this;
  if ((bRam000000000205a6b6 & 1) == 0) {
    auVar2 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14383);
    bRam000000000205a6b6 = 1;
  }
  __this_00 = CloudData_CloudDataManager__get_SaveLoadManager(auVar2._0_8_,auVar2._8_8_);
  if (__this_00 != (SaveLoadManager_o *)0x0) {
    __this_01 = SaveLoadManager__GetBase64SaveFile(__this_00,(MethodInfo *)0x0);
    __this_02 = CloudData_CloudDataManager__get_PlayGamesManager
                          ((CloudData_CloudDataManager_o *)__this_01,method_00);
    pSVar1 = System_Text_Encoding__get_UTF8((MethodInfo *)0x0);
    if (pSVar1 != (System_Text_Encoding_o *)0x0) {
      data = (System_Byte_array *)
             (*(pSVar1->klass->vtable)._18_GetBytes.methodPtr)
                       (pSVar1,__this_01,(pSVar1->klass->vtable)._18_GetBytes.method);
      if (__this_02 != (CloudData_PlayGamesManager_o *)0x0) {
        CloudData_PlayGamesManager__SaveGameAsync(__this_02,_StringLiteral_14383,data,in_x3);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CloudData.CloudDataManager$$OnGeneralFileSaved  @ VA 0xEAC994 (file offset 0xEA8994)
// il2cpp signature: void CloudData_CloudDataManager__OnGeneralFileSaved (CloudData_CloudDataManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_CloudDataManager__OnGeneralFileSaved
               (CloudData_CloudDataManager_o *__this,MethodInfo *method)

{
  SaveLoadManager_o *__this_00;
  System_String_o *__this_01;
  CloudData_PlayGamesManager_o *__this_02;
  System_Text_Encoding_o *pSVar1;
  System_Byte_array *data;
  MethodInfo *method_00;
  MethodInfo *in_x3;
  undefined1 auVar2 [16];
  
  auVar2._8_8_ = method;
  auVar2._0_8_ = __this;
  if ((bRam000000000205a6b7 & 1) == 0) {
    auVar2 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_12714);
    bRam000000000205a6b7 = 1;
  }
  __this_00 = CloudData_CloudDataManager__get_SaveLoadManager(auVar2._0_8_,auVar2._8_8_);
  if (__this_00 != (SaveLoadManager_o *)0x0) {
    __this_01 = SaveLoadManager__GetBase64GeneralProgressFile(__this_00,(MethodInfo *)0x0);
    __this_02 = CloudData_CloudDataManager__get_PlayGamesManager
                          ((CloudData_CloudDataManager_o *)__this_01,method_00);
    pSVar1 = System_Text_Encoding__get_UTF8((MethodInfo *)0x0);
    if (pSVar1 != (System_Text_Encoding_o *)0x0) {
      data = (System_Byte_array *)
             (*(pSVar1->klass->vtable)._18_GetBytes.methodPtr)
                       (pSVar1,__this_01,(pSVar1->klass->vtable)._18_GetBytes.method);
      if (__this_02 != (CloudData_PlayGamesManager_o *)0x0) {
        CloudData_PlayGamesManager__SaveGameAsync(__this_02,_StringLiteral_12714,data,in_x3);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CloudData.CloudDataManager$$OnSkinFileSaved  @ VA 0xEACA20 (file offset 0xEA8A20)
// il2cpp signature: void CloudData_CloudDataManager__OnSkinFileSaved (CloudData_CloudDataManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_CloudDataManager__OnSkinFileSaved
               (CloudData_CloudDataManager_o *__this,MethodInfo *method)

{
  SaveLoadManager_o *__this_00;
  System_String_o *__this_01;
  CloudData_PlayGamesManager_o *__this_02;
  System_Text_Encoding_o *pSVar1;
  System_Byte_array *data;
  MethodInfo *method_00;
  MethodInfo *in_x3;
  undefined1 auVar2 [16];
  
  auVar2._8_8_ = method;
  auVar2._0_8_ = __this;
  if ((bRam000000000205a6b8 & 1) == 0) {
    auVar2 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14599);
    bRam000000000205a6b8 = 1;
  }
  __this_00 = CloudData_CloudDataManager__get_SaveLoadManager(auVar2._0_8_,auVar2._8_8_);
  if (__this_00 != (SaveLoadManager_o *)0x0) {
    __this_01 = SaveLoadManager__GetBase64SkinFile(__this_00,(MethodInfo *)0x0);
    __this_02 = CloudData_CloudDataManager__get_PlayGamesManager
                          ((CloudData_CloudDataManager_o *)__this_01,method_00);
    pSVar1 = System_Text_Encoding__get_UTF8((MethodInfo *)0x0);
    if (pSVar1 != (System_Text_Encoding_o *)0x0) {
      data = (System_Byte_array *)
             (*(pSVar1->klass->vtable)._18_GetBytes.methodPtr)
                       (pSVar1,__this_01,(pSVar1->klass->vtable)._18_GetBytes.method);
      if (__this_02 != (CloudData_PlayGamesManager_o *)0x0) {
        CloudData_PlayGamesManager__SaveGameAsync(__this_02,_StringLiteral_14599,data,in_x3);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CloudData.CloudDataManager$$OnFileDeleted  @ VA 0xEACAAC (file offset 0xEA8AAC)
// il2cpp signature: void CloudData_CloudDataManager__OnFileDeleted (CloudData_CloudDataManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_CloudDataManager__OnFileDeleted
               (CloudData_CloudDataManager_o *__this,MethodInfo *method)

{
  CloudData_PlayGamesManager_o *__this_00;
  MethodInfo *in_x2;
  undefined1 auVar1 [16];
  
  auVar1._8_8_ = method;
  auVar1._0_8_ = __this;
  if ((bRam000000000205a6b9 & 1) == 0) {
    auVar1 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14383);
    bRam000000000205a6b9 = 1;
  }
  __this_00 = CloudData_CloudDataManager__get_PlayGamesManager(auVar1._0_8_,auVar1._8_8_);
  if (__this_00 != (CloudData_PlayGamesManager_o *)0x0) {
    CloudData_PlayGamesManager__DeleteGame(__this_00,_StringLiteral_14383,in_x2);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CloudData.CloudDataManager$$RestoreAll  @ VA 0xEACB88 (file offset 0xEA8B88)
// il2cpp signature: System_Threading_Tasks_Task_o* CloudData_CloudDataManager__RestoreAll (CloudData_CloudDataManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
CloudData_CloudDataManager__RestoreAll(CloudData_CloudDataManager_o *__this,MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  MethodInfo *extraout_x1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_68;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  System_Action_o *pSStack_40;
  System_Threading_Tasks_Task_TResult__o *pSStack_38;
  CloudData_CloudDataManager_o *pCStack_30;
  undefined8 uStack_28;
  
  if ((bRam000000000205a6ba & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<CloudDataManager_<RestoreAll>d__12>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a6ba = 1;
    method = extraout_x1;
  }
  uStack_28 = 0;
  pCStack_30 = (CloudData_CloudDataManager_o *)0x0;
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
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<CloudDataManager_<RestoreAll>d__12>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_50 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== CloudData.CloudDataManager$$RestoreSave  @ VA 0xEACC44 (file offset 0xEA8C44)
// il2cpp signature: System_Threading_Tasks_Task_o* CloudData_CloudDataManager__RestoreSave (CloudData_CloudDataManager_o* __this, System_String_o* key, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
CloudData_CloudDataManager__RestoreSave
          (CloudData_CloudDataManager_o *__this,System_String_o *key,MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_88;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_70;
  System_Action_o *pSStack_60;
  System_Threading_Tasks_Task_TResult__o *pSStack_58;
  CloudData_CloudDataManager_o *pCStack_50;
  System_String_o *pSStack_48;
  undefined8 uStack_40;
  
  if ((bRam000000000205a6bb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<CloudDataManager_<RestoreSave>d__13>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a6bb = 1;
  }
  uStack_40 = 0;
  pSStack_48 = (System_String_o *)0x0;
  pCStack_50 = (CloudData_CloudDataManager_o *)0x0;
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
  pSStack_48 = key;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)((ulong)&UStack_70 | 8),
             &UStack_70,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<CloudDataManager_<RestoreSave>d__13>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_70 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== CloudData.CloudDataManager$$RestoreGeneralSave  @ VA 0xEACD14 (file offset 0xEA8D14)
// il2cpp signature: System_Threading_Tasks_Task_o* CloudData_CloudDataManager__RestoreGeneralSave (CloudData_CloudDataManager_o* __this, System_String_o* key, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
CloudData_CloudDataManager__RestoreGeneralSave
          (CloudData_CloudDataManager_o *__this,System_String_o *key,MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_88;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_70;
  System_Action_o *pSStack_60;
  System_Threading_Tasks_Task_TResult__o *pSStack_58;
  CloudData_CloudDataManager_o *pCStack_50;
  System_String_o *pSStack_48;
  undefined8 uStack_40;
  
  if ((bRam000000000205a6bc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<CloudDataManager_<RestoreGeneralSave>d__14>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a6bc = 1;
  }
  uStack_40 = 0;
  pSStack_48 = (System_String_o *)0x0;
  pCStack_50 = (CloudData_CloudDataManager_o *)0x0;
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
  pSStack_48 = key;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)((ulong)&UStack_70 | 8),
             &UStack_70,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<CloudDataManager_<RestoreGeneralSave>d__14>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_70 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== CloudData.CloudDataManager$$RestoreSkinSave  @ VA 0xEACDE4 (file offset 0xEA8DE4)
// il2cpp signature: System_Threading_Tasks_Task_o* CloudData_CloudDataManager__RestoreSkinSave (CloudData_CloudDataManager_o* __this, System_String_o* key, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
CloudData_CloudDataManager__RestoreSkinSave
          (CloudData_CloudDataManager_o *__this,System_String_o *key,MethodInfo *method)

{
  System_Threading_Tasks_Task_o *pSVar1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_88;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_70;
  System_Action_o *pSStack_60;
  System_Threading_Tasks_Task_TResult__o *pSStack_58;
  CloudData_CloudDataManager_o *pCStack_50;
  System_String_o *pSStack_48;
  undefined8 uStack_40;
  
  if ((bRam000000000205a6bd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<CloudDataManager_<RestoreSkinSave>d__15>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a6bd = 1;
  }
  uStack_40 = 0;
  pSStack_48 = (System_String_o *)0x0;
  pCStack_50 = (CloudData_CloudDataManager_o *)0x0;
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
  pSStack_48 = key;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)((ulong)&UStack_70 | 8),
             &UStack_70,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<CloudDataManager_<RestoreSkinSave>d__15>__
            );
  pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *)
                      ((ulong)&UStack_70 | 8),(MethodInfo *)0x0);
  return pSVar1;
}



// ===== CloudData.CloudDataManager$$.ctor  @ VA 0xEACEB4 (file offset 0xEA8EB4)
// il2cpp signature: void CloudData_CloudDataManager___ctor (CloudData_CloudDataManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_CloudDataManager___ctor(CloudData_CloudDataManager_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.CloudDataManager$$.cctor  @ VA 0xEACEBC (file offset 0xEA8EBC)
// il2cpp signature: void CloudData_CloudDataManager___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_CloudDataManager___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a6be & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc500);
    bRam000000000205a6be = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_DAT_01edc500);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_DAT_01edc500 + 0xb8) = __this;
  return;
}



// ===== CloudData.CloudDataManager.<RestoreAll>d__12$$MoveNext  @ VA 0xEACF18 (file offset 0xEA8F18)
// il2cpp signature: void CloudData_CloudDataManager__RestoreAll_d__12__MoveNext (CloudData_CloudDataManager__RestoreAll_d__12_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_CloudDataManager_<RestoreAll>d__12__MoveNext
               (CloudData_CloudDataManager__RestoreAll_d__12_o *__this,MethodInfo *method)

{
  int iVar1;
  long lVar2;
  bool bVar3;
  System_Threading_Tasks_Task_o *pSVar4;
  MethodInfo *in_x2;
  CloudData_CloudDataManager_o *__this_00;
  undefined1 auVar5 [16];
  System_Runtime_CompilerServices_TaskAwaiter_Fields SStack_28;
  
  auVar5._8_8_ = method;
  auVar5._0_8_ = __this;
  if ((bRam000000000205a6bf & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_CloudDataManager_<RestoreAll>d__12>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14383);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_12714);
    auVar5 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14599);
    bRam000000000205a6bf = 1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_00 = (__this->fields).__4__this;
  SStack_28.m_task = (System_Threading_Tasks_Task_o *)0x0;
  if (iVar1 == 0) {
    SStack_28.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
LAB_00ead01c:
    System_Runtime_CompilerServices_TaskAwaiter__GetResult
              ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_28,(MethodInfo *)0x0);
    if (__this_00 == (CloudData_CloudDataManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar4 = CloudData_CloudDataManager__RestoreGeneralSave(__this_00,_StringLiteral_12714,in_x2);
    if (pSVar4 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_28.m_task =
         (System_Threading_Tasks_Task_o *)
         System_Threading_Tasks_Task__GetAwaiter(pSVar4,(MethodInfo *)0x0);
    bVar3 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_28,(MethodInfo *)0x0);
    lVar2 = _DAT_01edbbc8;
    if (!bVar3) {
      (__this->fields).__u__1.fields.m_task = SStack_28.m_task;
      (__this->fields).__1__state = 1;
      if (*(int *)(lVar2 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_28,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_CloudDataManager_<RestoreAll>d__12>__
                );
      return;
    }
  }
  else {
    if (iVar1 != 1) {
      if (iVar1 == 2) {
        SStack_28.m_task = (__this->fields).__u__1.fields.m_task;
        (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
        (__this->fields).__1__state = -1;
        goto LAB_00ead0a4;
      }
      if (__this_00 == (CloudData_CloudDataManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception(auVar5._0_8_,auVar5._8_8_);
      }
      pSVar4 = CloudData_CloudDataManager__RestoreSave(__this_00,_StringLiteral_14383,in_x2);
      if (pSVar4 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      SStack_28.m_task =
           (System_Threading_Tasks_Task_o *)
           System_Threading_Tasks_Task__GetAwaiter(pSVar4,(MethodInfo *)0x0);
      bVar3 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                        ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_28,(MethodInfo *)0x0
                        );
      if (!bVar3) {
        (__this->fields).__1__state = 0;
        lVar2 = _DAT_01edbbc8;
        (__this->fields).__u__1.fields.m_task = SStack_28.m_task;
        if (*(int *)(lVar2 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                  (&(__this->fields).__t__builder,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_28,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                   _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_CloudDataManager_<RestoreAll>d__12>__
                  );
        return;
      }
      goto LAB_00ead01c;
    }
    SStack_28.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
  }
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_28,(MethodInfo *)0x0);
  if (__this_00 == (CloudData_CloudDataManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  pSVar4 = CloudData_CloudDataManager__RestoreSkinSave(__this_00,_StringLiteral_14599,in_x2);
  if (pSVar4 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  SStack_28.m_task =
       (System_Threading_Tasks_Task_o *)
       System_Threading_Tasks_Task__GetAwaiter(pSVar4,(MethodInfo *)0x0);
  bVar3 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                    ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_28,(MethodInfo *)0x0);
  lVar2 = _DAT_01edbbc8;
  if (!bVar3) {
    (__this->fields).__u__1.fields.m_task = SStack_28.m_task;
    (__this->fields).__1__state = 2;
    if (*(int *)(lVar2 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
              (&(__this->fields).__t__builder,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_28,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
               _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_CloudDataManager_<RestoreAll>d__12>__
              );
    return;
  }
LAB_00ead0a4:
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_28,(MethodInfo *)0x0);
  (__this->fields).__1__state = -2;
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.CloudDataManager.<RestoreAll>d__12$$SetStateMachine  @ VA 0xEAD2D0 (file offset 0xEA92D0)
// il2cpp signature: void CloudData_CloudDataManager__RestoreAll_d__12__SetStateMachine (CloudData_CloudDataManager__RestoreAll_d__12_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_CloudDataManager_<RestoreAll>d__12__SetStateMachine
               (CloudData_CloudDataManager__RestoreAll_d__12_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a6c0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a6c0 = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.CloudDataManager.<RestoreGeneralSave>d__14$$MoveNext  @ VA 0xEAD338 (file offset 0xEA9338)
// il2cpp signature: void CloudData_CloudDataManager__RestoreGeneralSave_d__14__MoveNext (CloudData_CloudDataManager__RestoreGeneralSave_d__14_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_CloudDataManager_<RestoreGeneralSave>d__14__MoveNext
               (CloudData_CloudDataManager__RestoreGeneralSave_d__14_o *__this,MethodInfo *method)

{
  long lVar1;
  bool bVar2;
  SaveLoadManager_o *pSVar3;
  CloudData_PlayGamesManager_o *__this_00;
  System_Threading_Tasks_Task_byte____o *__this_01;
  System_Text_Encoding_o *pSVar4;
  System_String_o *pSVar5;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *in_x2;
  CloudData_CloudDataManager_o *pCVar6;
  undefined1 auVar7 [16];
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar8;
  System_Runtime_CompilerServices_TaskAwaiter_TResult__Fields SStack_38;
  Il2CppMethodPointer pIStack_28;
  
  auVar7._8_8_ = method;
  auVar7._0_8_ = __this;
  if ((bRam000000000205a6c1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<byte[]>,_CloudDataManager_<RestoreGeneralSave>d__14>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<byte[]>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<byte[]>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<byte[]>_GetAwaiter__);
    auVar7 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13829);
    bRam000000000205a6c1 = 1;
  }
  pCVar6 = (__this->fields).__4__this;
  SStack_38.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
  if ((__this->fields).__1__state == 0) {
    SStack_38.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    if (pCVar6 == (CloudData_CloudDataManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar3 = CloudData_CloudDataManager__get_SaveLoadManager(auVar7._0_8_,auVar7._8_8_);
    if (pSVar3 == (SaveLoadManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    bVar2 = SaveLoadManager__ExistsGeneralProgressFile(pSVar3,(MethodInfo *)0x0);
    if (bVar2) goto LAB_00ead534;
    __this_00 = CloudData_CloudDataManager__get_PlayGamesManager
                          ((CloudData_CloudDataManager_o *)(ulong)bVar2,method_00);
    if (__this_00 == (CloudData_PlayGamesManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_01 = CloudData_PlayGamesManager__LoadGameAsync(__this_00,(__this->fields).key,in_x2);
    if (__this_01 == (System_Threading_Tasks_Task_byte____o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_38.m_task =
         (System_Threading_Tasks_Task_TResult__o *)
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   ((System_Threading_Tasks_Task_TResult__o *)__this_01,
                    _Method_System_Threading_Tasks_Task<byte[]>_GetAwaiter__);
    bVar2 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&SStack_38,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<byte[]>_get_IsCompleted__
                      );
    lVar1 = _DAT_01edbbc8;
    if (!bVar2) {
      (__this->fields).__1__state = 0;
      (__this->fields).__u__1.fields.m_task = SStack_38.m_task;
      if (*(int *)(lVar1 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_38,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<byte[]>,_CloudDataManager_<RestoreGeneralSave>d__14>__
                );
      return;
    }
  }
  UVar8 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                    ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&SStack_38,
                     (MethodInfo_10646A8 *)&stack0xffffffffffffffd8);
  if ((pIStack_28 == (Il2CppMethodPointer)0x0) || (*(long *)(pIStack_28 + 0x18) == 0)) {
    pSVar5 = System_String__Concat(_StringLiteral_13829,(__this->fields).key,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log((Il2CppObject *)pSVar5,(MethodInfo *)0x0);
  }
  else {
    if (pCVar6 == (CloudData_CloudDataManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar3 = CloudData_CloudDataManager__get_SaveLoadManager
                       ((CloudData_CloudDataManager_o *)UVar8.klass,(MethodInfo *)UVar8.monitor);
    pSVar4 = System_Text_Encoding__get_UTF8((MethodInfo *)0x0);
    if (pSVar4 == (System_Text_Encoding_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar5 = (System_String_o *)
             (*(pSVar4->klass->vtable)._35_GetString.methodPtr)
                       (pSVar4,pIStack_28,(pSVar4->klass->vtable)._35_GetString.method);
    if (pSVar3 == (SaveLoadManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    bVar2 = SaveLoadManager__SaveGeneral(pSVar3,pSVar5,(MethodInfo *)0x0);
    pSVar3 = CloudData_CloudDataManager__get_SaveLoadManager
                       ((CloudData_CloudDataManager_o *)(ulong)bVar2,method_01);
    if (pSVar3 == (SaveLoadManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SaveLoadManager__LoadGeneral(pSVar3,(MethodInfo *)0x0);
  }
LAB_00ead534:
  lVar1 = _DAT_01edbbc8;
  (__this->fields).__1__state = -2;
  if (*(int *)(lVar1 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.CloudDataManager.<RestoreGeneralSave>d__14$$SetStateMachine  @ VA 0xEAD784 (file offset 0xEA9784)
// il2cpp signature: void CloudData_CloudDataManager__RestoreGeneralSave_d__14__SetStateMachine (CloudData_CloudDataManager__RestoreGeneralSave_d__14_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_CloudDataManager_<RestoreGeneralSave>d__14__SetStateMachine
               (CloudData_CloudDataManager__RestoreGeneralSave_d__14_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a6c2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a6c2 = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.CloudDataManager.<RestoreSave>d__13$$MoveNext  @ VA 0xEAD7EC (file offset 0xEA97EC)
// il2cpp signature: void CloudData_CloudDataManager__RestoreSave_d__13__MoveNext (CloudData_CloudDataManager__RestoreSave_d__13_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_CloudDataManager_<RestoreSave>d__13__MoveNext
               (CloudData_CloudDataManager__RestoreSave_d__13_o *__this,MethodInfo *method)

{
  long lVar1;
  bool bVar2;
  SaveLoadManager_o *pSVar3;
  CloudData_PlayGamesManager_o *__this_00;
  System_Threading_Tasks_Task_byte____o *__this_01;
  System_Text_Encoding_o *pSVar4;
  System_String_o *pSVar5;
  MethodInfo *method_00;
  MethodInfo *in_x2;
  CloudData_CloudDataManager_o *pCVar6;
  undefined1 auVar7 [16];
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar8;
  System_Runtime_CompilerServices_TaskAwaiter_TResult__Fields SStack_38;
  Il2CppMethodPointer pIStack_28;
  
  auVar7._8_8_ = method;
  auVar7._0_8_ = __this;
  if ((bRam000000000205a6c3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<byte[]>,_CloudDataManager_<RestoreSave>d__13>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<byte[]>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<byte[]>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<byte[]>_GetAwaiter__);
    auVar7 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13829);
    bRam000000000205a6c3 = 1;
  }
  pCVar6 = (__this->fields).__4__this;
  SStack_38.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
  if ((__this->fields).__1__state == 0) {
    SStack_38.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    if (pCVar6 == (CloudData_CloudDataManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar3 = CloudData_CloudDataManager__get_SaveLoadManager(auVar7._0_8_,auVar7._8_8_);
    if (pSVar3 == (SaveLoadManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    bVar2 = SaveLoadManager__ExistsSaveFile(pSVar3,(MethodInfo *)0x0);
    if (bVar2) goto LAB_00ead9d8;
    __this_00 = CloudData_CloudDataManager__get_PlayGamesManager
                          ((CloudData_CloudDataManager_o *)(ulong)bVar2,method_00);
    if (__this_00 == (CloudData_PlayGamesManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_01 = CloudData_PlayGamesManager__LoadGameAsync(__this_00,(__this->fields).key,in_x2);
    if (__this_01 == (System_Threading_Tasks_Task_byte____o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_38.m_task =
         (System_Threading_Tasks_Task_TResult__o *)
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   ((System_Threading_Tasks_Task_TResult__o *)__this_01,
                    _Method_System_Threading_Tasks_Task<byte[]>_GetAwaiter__);
    bVar2 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&SStack_38,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<byte[]>_get_IsCompleted__
                      );
    lVar1 = _DAT_01edbbc8;
    if (!bVar2) {
      (__this->fields).__1__state = 0;
      (__this->fields).__u__1.fields.m_task = SStack_38.m_task;
      if (*(int *)(lVar1 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_38,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<byte[]>,_CloudDataManager_<RestoreSave>d__13>__
                );
      return;
    }
  }
  UVar8 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                    ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&SStack_38,
                     (MethodInfo_10646A8 *)&stack0xffffffffffffffd8);
  if ((pIStack_28 == (Il2CppMethodPointer)0x0) || (*(long *)(pIStack_28 + 0x18) == 0)) {
    pSVar5 = System_String__Concat(_StringLiteral_13829,(__this->fields).key,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log((Il2CppObject *)pSVar5,(MethodInfo *)0x0);
  }
  else {
    if (pCVar6 == (CloudData_CloudDataManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar3 = CloudData_CloudDataManager__get_SaveLoadManager
                       ((CloudData_CloudDataManager_o *)UVar8.klass,(MethodInfo *)UVar8.monitor);
    pSVar4 = System_Text_Encoding__get_UTF8((MethodInfo *)0x0);
    if (pSVar4 == (System_Text_Encoding_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar5 = (System_String_o *)
             (*(pSVar4->klass->vtable)._35_GetString.methodPtr)
                       (pSVar4,pIStack_28,(pSVar4->klass->vtable)._35_GetString.method);
    if (pSVar3 == (SaveLoadManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SaveLoadManager__Save(pSVar3,pSVar5,(MethodInfo *)0x0);
  }
LAB_00ead9d8:
  lVar1 = _DAT_01edbbc8;
  (__this->fields).__1__state = -2;
  if (*(int *)(lVar1 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.CloudDataManager.<RestoreSave>d__13$$SetStateMachine  @ VA 0xEADB28 (file offset 0xEA9B28)
// il2cpp signature: void CloudData_CloudDataManager__RestoreSave_d__13__SetStateMachine (CloudData_CloudDataManager__RestoreSave_d__13_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_CloudDataManager_<RestoreSave>d__13__SetStateMachine
               (CloudData_CloudDataManager__RestoreSave_d__13_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a6c4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a6c4 = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.CloudDataManager.<RestoreSkinSave>d__15$$MoveNext  @ VA 0xEADB90 (file offset 0xEA9B90)
// il2cpp signature: void CloudData_CloudDataManager__RestoreSkinSave_d__15__MoveNext (CloudData_CloudDataManager__RestoreSkinSave_d__15_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_CloudDataManager_<RestoreSkinSave>d__15__MoveNext
               (CloudData_CloudDataManager__RestoreSkinSave_d__15_o *__this,MethodInfo *method)

{
  long lVar1;
  bool bVar2;
  SaveLoadManager_o *pSVar3;
  CloudData_PlayGamesManager_o *__this_00;
  System_Threading_Tasks_Task_byte____o *__this_01;
  System_Text_Encoding_o *pSVar4;
  System_String_o *pSVar5;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *in_x2;
  CloudData_CloudDataManager_o *pCVar6;
  undefined1 auVar7 [16];
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar8;
  System_Runtime_CompilerServices_TaskAwaiter_TResult__Fields SStack_38;
  Il2CppMethodPointer pIStack_28;
  
  auVar7._8_8_ = method;
  auVar7._0_8_ = __this;
  if ((bRam000000000205a6c5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<byte[]>,_CloudDataManager_<RestoreSkinSave>d__15>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<byte[]>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<byte[]>_get_IsCompleted__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<byte[]>_GetAwaiter__);
    auVar7 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13829);
    bRam000000000205a6c5 = 1;
  }
  pCVar6 = (__this->fields).__4__this;
  SStack_38.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
  if ((__this->fields).__1__state == 0) {
    SStack_38.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    if (pCVar6 == (CloudData_CloudDataManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar3 = CloudData_CloudDataManager__get_SaveLoadManager(auVar7._0_8_,auVar7._8_8_);
    if (pSVar3 == (SaveLoadManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    bVar2 = SaveLoadManager__ExistsSkinFile(pSVar3,(MethodInfo *)0x0);
    if (bVar2) goto LAB_00eadd8c;
    __this_00 = CloudData_CloudDataManager__get_PlayGamesManager
                          ((CloudData_CloudDataManager_o *)(ulong)bVar2,method_00);
    if (__this_00 == (CloudData_PlayGamesManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    __this_01 = CloudData_PlayGamesManager__LoadGameAsync(__this_00,(__this->fields).key,in_x2);
    if (__this_01 == (System_Threading_Tasks_Task_byte____o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_38.m_task =
         (System_Threading_Tasks_Task_TResult__o *)
         System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                   ((System_Threading_Tasks_Task_TResult__o *)__this_01,
                    _Method_System_Threading_Tasks_Task<byte[]>_GetAwaiter__);
    bVar2 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&SStack_38,
                       _Method_System_Runtime_CompilerServices_TaskAwaiter<byte[]>_get_IsCompleted__
                      );
    lVar1 = _DAT_01edbbc8;
    if (!bVar2) {
      (__this->fields).__1__state = 0;
      (__this->fields).__u__1.fields.m_task = SStack_38.m_task;
      if (*(int *)(lVar1 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_38,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<byte[]>,_CloudDataManager_<RestoreSkinSave>d__15>__
                );
      return;
    }
  }
  UVar8 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
                    ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&SStack_38,
                     (MethodInfo_10646A8 *)&stack0xffffffffffffffd8);
  if ((pIStack_28 == (Il2CppMethodPointer)0x0) || (*(long *)(pIStack_28 + 0x18) == 0)) {
    pSVar5 = System_String__Concat(_StringLiteral_13829,(__this->fields).key,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log((Il2CppObject *)pSVar5,(MethodInfo *)0x0);
  }
  else {
    if (pCVar6 == (CloudData_CloudDataManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar3 = CloudData_CloudDataManager__get_SaveLoadManager
                       ((CloudData_CloudDataManager_o *)UVar8.klass,(MethodInfo *)UVar8.monitor);
    pSVar4 = System_Text_Encoding__get_UTF8((MethodInfo *)0x0);
    if (pSVar4 == (System_Text_Encoding_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar5 = (System_String_o *)
             (*(pSVar4->klass->vtable)._35_GetString.methodPtr)
                       (pSVar4,pIStack_28,(pSVar4->klass->vtable)._35_GetString.method);
    if (pSVar3 == (SaveLoadManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    bVar2 = SaveLoadManager__SaveSkin(pSVar3,pSVar5,(MethodInfo *)0x0);
    pSVar3 = CloudData_CloudDataManager__get_SaveLoadManager
                       ((CloudData_CloudDataManager_o *)(ulong)bVar2,method_01);
    if (pSVar3 == (SaveLoadManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SaveLoadManager__LoadSkin(pSVar3,(MethodInfo *)0x0);
  }
LAB_00eadd8c:
  lVar1 = _DAT_01edbbc8;
  (__this->fields).__1__state = -2;
  if (*(int *)(lVar1 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetResult
            (&(__this->fields).__t__builder,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.CloudDataManager.<RestoreSkinSave>d__15$$SetStateMachine  @ VA 0xEADEE8 (file offset 0xEA9EE8)
// il2cpp signature: void CloudData_CloudDataManager__RestoreSkinSave_d__15__SetStateMachine (CloudData_CloudDataManager__RestoreSkinSave_d__15_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_CloudDataManager_<RestoreSkinSave>d__15__SetStateMachine
               (CloudData_CloudDataManager__RestoreSkinSave_d__15_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a6c6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edbbc8);
    bRam000000000205a6c6 = 1;
  }
  if (*(int *)(_DAT_01edbbc8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== CloudData.CloudDataManager.<TryEnable>d__7$$MoveNext  @ VA 0xEADF50 (file offset 0xEA9F50)
// il2cpp signature: void CloudData_CloudDataManager__TryEnable_d__7__MoveNext (CloudData_CloudDataManager__TryEnable_d__7_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_CloudDataManager_<TryEnable>d__7__MoveNext
               (CloudData_CloudDataManager__TryEnable_d__7_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  CloudData_PlayGamesManager_o *pCVar3;
  CloudData_CloudDataManager_o *__this_00;
  System_Threading_Tasks_Task_o *pSVar4;
  System_Action_o *pSVar5;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *method_02;
  MethodInfo *method_03;
  MethodInfo_F905DC *method_04;
  long lVar6;
  CloudData_CloudDataManager_o *__this_01;
  EventManager_o *pEVar7;
  System_String_o *pSVar8;
  undefined1 auVar9 [16];
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o result;
  System_Runtime_CompilerServices_TaskAwaiter_Fields SStack_68;
  undefined1 uStack_54;
  
  auVar9._8_8_ = method;
  auVar9._0_8_ = __this;
  if ((bRam000000000205a6c7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_CloudDataManager_<TryEnable>d__7>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_CloudData_CloudDataManager_OnFileDeleted__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_CloudData_CloudDataManager_OnFileSaved__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_CloudData_CloudDataManager_OnGeneralFileSaved__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_CloudData_CloudDataManager_OnSkinFileSaved__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    auVar9 = il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a6c7 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_01 = (__this->fields).__4__this;
  SStack_68.m_task = (System_Threading_Tasks_Task_o *)0x0;
  if (iVar1 == 0) {
    SStack_68.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 == 1) {
      SStack_68.m_task = (__this->fields).__u__1.fields.m_task;
      (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
      (__this->fields).__1__state = -1;
      goto LAB_00eae0c4;
    }
    if (__this_01 == (CloudData_CloudDataManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pCVar3 = CloudData_CloudDataManager__get_PlayGamesManager(auVar9._0_8_,auVar9._8_8_);
    if (pCVar3 == (CloudData_PlayGamesManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    CloudData_PlayGamesManager__Init(pCVar3,method_00);
    pCVar3 = CloudData_CloudDataManager__get_PlayGamesManager(__this_00,method_01);
    if (pCVar3 == (CloudData_PlayGamesManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pSVar4 = CloudData_PlayGamesManager__AuthenticateAsync(pCVar3,method_02);
    if (pSVar4 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_68.m_task =
         (System_Threading_Tasks_Task_o *)
         System_Threading_Tasks_Task__GetAwaiter(pSVar4,(MethodInfo *)0x0);
    bVar2 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_68,(MethodInfo *)0x0);
    lVar6 = _DAT_01ed60c8;
    if (!bVar2) {
      (__this->fields).__1__state = 0;
      (__this->fields).__u__1.fields.m_task = SStack_68.m_task;
      if (*(int *)(lVar6 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                 &(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_68,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_CloudDataManager_<TryEnable>d__7>__
                );
      return;
    }
  }
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_68,(MethodInfo *)0x0);
  if (__this_01 == (CloudData_CloudDataManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  pSVar4 = CloudData_CloudDataManager__RestoreAll(__this_01,method_03);
  if (pSVar4 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  SStack_68.m_task =
       (System_Threading_Tasks_Task_o *)
       System_Threading_Tasks_Task__GetAwaiter(pSVar4,(MethodInfo *)0x0);
  bVar2 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                    ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_68,(MethodInfo *)0x0);
  lVar6 = _DAT_01ed60c8;
  if (!bVar2) {
    (__this->fields).__1__state = 1;
    (__this->fields).__u__1.fields.m_task = SStack_68.m_task;
    if (*(int *)(lVar6 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
              ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
               &(__this->fields).__t__builder,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_68,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
               _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_CloudDataManager_<TryEnable>d__7>__
              );
    return;
  }
LAB_00eae0c4:
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_68,(MethodInfo *)0x0);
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
  pEVar7 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar6 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar6 == 0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  pSVar8 = *(System_String_o **)(lVar6 + 0x100);
  pSVar5 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
  System_Action___ctor();
  if (pEVar7 == (EventManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  EventManager__StartListening(pEVar7,pSVar8,pSVar5,(MethodInfo *)0x0);
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  lVar6 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar6 == 0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  pSVar8 = *(System_String_o **)(lVar6 + 0x108);
  pEVar7 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  pSVar5 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
  System_Action___ctor();
  if (pEVar7 == (EventManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  EventManager__StartListening(pEVar7,pSVar8,pSVar5,(MethodInfo *)0x0);
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  lVar6 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar6 == 0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  pSVar8 = *(System_String_o **)(lVar6 + 0x110);
  pEVar7 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  pSVar5 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
  System_Action___ctor();
  if (pEVar7 == (EventManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  EventManager__StartListening(pEVar7,pSVar8,pSVar5,(MethodInfo *)0x0);
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  lVar6 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar6 != 0) {
    pSVar8 = *(System_String_o **)(lVar6 + 0x118);
    pEVar7 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    pSVar5 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    System_Action___ctor();
    if (pEVar7 != (EventManager_o *)0x0) {
      method_04 = (MethodInfo_F905DC *)0x0;
      EventManager__StartListening(pEVar7,pSVar8,pSVar5,(MethodInfo *)0x0);
      iVar1 = *(int *)(_DAT_01ed60c8 + 0xe4);
      (__this->fields).__1__state = -2;
      if (iVar1 == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      uStack_54 = 1;
      result.monitor =
           _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__;
      result.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                     &stack0xffffffffffffffac;
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetResult
                ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                 &(__this->fields).__t__builder,result,method_04);
      return;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CloudData.CloudDataManager.<TryEnable>d__7$$SetStateMachine  @ VA 0xEAE7AC (file offset 0xEAA7AC)
// il2cpp signature: void CloudData_CloudDataManager__TryEnable_d__7__SetStateMachine (CloudData_CloudDataManager__TryEnable_d__7_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CloudData_CloudDataManager_<TryEnable>d__7__SetStateMachine
               (CloudData_CloudDataManager__TryEnable_d__7_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a6c8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetStateMachine__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    bRam000000000205a6c8 = 1;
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


