// Ghidra 11.4.2 decompilation of IL2CPP class Settings.FirebaseHelper from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Settings.FirebaseHelper$$Initialize  @ VA 0xEA5D44 (file offset 0xEA1D44)
// il2cpp signature: System_Threading_Tasks_Task_bool__o* Settings_FirebaseHelper__Initialize (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_bool__o * Settings_FirebaseHelper__Initialize(MethodInfo *method)

{
  System_Threading_Tasks_Task_bool__o *pSVar1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_68;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  System_Action_o *pSStack_40;
  System_Threading_Tasks_Task_TResult__o *pSStack_38;
  undefined8 uStack_30;
  
  if ((bRam000000000205a65f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Create__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<FirebaseHelper_<Initialize>d__1>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    bRam000000000205a65f = 1;
  }
  uStack_30 = 0;
  UStack_50.monitor = (void *)0x0;
  UStack_50.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_38 = (System_Threading_Tasks_Task_TResult__o *)0x0;
  pSStack_40 = (System_Action_o *)0x0;
  if (*(int *)(_DAT_01ed60c8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Create
            (&SStack_68,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Create__);
  pSStack_40 = SStack_68.fields.m_coreState.fields.m_defaultContextAction;
  UStack_50.monitor = SStack_68.fields.m_coreState.fields.m_stateMachine;
  pSStack_38 = SStack_68.fields.m_task;
  UStack_50.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_50.klass._4_4_,0xffffffff);
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             ((ulong)&UStack_50 | 8),&UStack_50,
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<FirebaseHelper_<Initialize>d__1>__
            );
  pSVar1 = (System_Threading_Tasks_Task_bool__o *)
           System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                      ((ulong)&UStack_50 | 8),
                      _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__
                     );
  return pSVar1;
}



// ===== Settings.FirebaseHelper.<Initialize>d__1$$MoveNext  @ VA 0xEA5E24 (file offset 0xEA1E24)
// il2cpp signature: void Settings_FirebaseHelper__Initialize_d__1__MoveNext (Settings_FirebaseHelper__Initialize_d__1_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Settings_FirebaseHelper_<Initialize>d__1__MoveNext
               (Settings_FirebaseHelper__Initialize_d__1_o *__this,MethodInfo *method)

{
  int iVar1;
  long lVar2;
  bool bVar3;
  System_String_o *pSVar4;
  System_Threading_Tasks_Task_DependencyStatus__o *pSVar5;
  MethodInfo *extraout_x1;
  MethodInfo_F905DC *in_x3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o result;
  int iStack_58;
  Il2CppMethodPointer pIStack_50;
  int iStack_48;
  undefined4 uStack_38;
  System_Runtime_CompilerServices_TaskAwaiter_TResult__o SStack_28;
  
  if ((bRam000000000205a660 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<DependencyStatus>,_FirebaseHelper_<Initialize>d__1>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd048);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd810);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd838);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_TaskAwaiter<DependencyStatus>_GetResult__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_TaskAwaiter<DependencyStatus>_get_IsCompleted__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_Task<DependencyStatus>_GetAwaiter__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4581);
    bRam000000000205a660 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  SStack_28.fields.m_task =
       (System_Runtime_CompilerServices_TaskAwaiter_TResult__Fields)
       (System_Threading_Tasks_Task_TResult__o *)0x0;
  uStack_38 = 0;
  if (iVar1 == 0) {
    SStack_28.fields.m_task =
         (System_Runtime_CompilerServices_TaskAwaiter_TResult__Fields)
         (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
    (__this->fields).__1__state = -1;
LAB_00ea5f1c:
    System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
              ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&stack0xffffffffffffffd8,
               (MethodInfo_10646A8 *)&stack0xffffffffffffffa8);
    iVar1 = iStack_58;
    iStack_48 = iStack_58;
    pIStack_50 = (Il2CppMethodPointer)0xffffffffffffffff;
    _iStack_58 = _DAT_01edd048;
    pSVar4 = System_Enum__ToString((System_Enum_o *)&stack0xffffffffffffffa8,(MethodInfo *)0x0);
    pSVar4 = System_String__Concat(_StringLiteral_4581,pSVar4,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log((Il2CppObject *)pSVar4,(MethodInfo *)0x0);
    if (iVar1 == 0) {
      if (*(int *)(_DAT_01edd810 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      Firebase_FirebaseApp__get_DefaultInstance((MethodInfo *)0x0);
      bVar3 = true;
    }
    else {
      bVar3 = false;
    }
  }
  else {
    if (iVar1 == 1) {
      SStack_28.fields.m_task =
           (System_Runtime_CompilerServices_TaskAwaiter_TResult__Fields)
           (__this->fields).__u__1.fields.m_task;
      (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_TResult__o *)0x0;
      (__this->fields).__1__state = -1;
    }
    else {
      if ((System_Threading_Tasks_Task_TResult__o *)**(undefined8 **)(_DAT_01edd838 + 0xb8) ==
          (System_Threading_Tasks_Task_TResult__o *)0x0) {
        if (*(int *)(_DAT_01edd810 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(_DAT_01edd810,method);
        }
        pSVar5 = Firebase_FirebaseApp__CheckAndFixDependenciesAsync((MethodInfo *)0x0);
        **(undefined8 **)(_DAT_01edd838 + 0xb8) = pSVar5;
        if ((System_Threading_Tasks_Task_TResult__o *)**(undefined8 **)(_DAT_01edd838 + 0xb8) ==
            (System_Threading_Tasks_Task_TResult__o *)0x0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_null_reference_exception();
        }
        SStack_28 = System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                              ((System_Threading_Tasks_Task_TResult__o *)
                               **(undefined8 **)(_DAT_01edd838 + 0xb8),
                               _Method_System_Threading_Tasks_Task<DependencyStatus>_GetAwaiter__);
        bVar3 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                          ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)
                           &stack0xffffffffffffffd8,
                           _Method_System_Runtime_CompilerServices_TaskAwaiter<DependencyStatus>_get_IsCompleted__
                          );
        if (!bVar3) {
          (__this->fields).__1__state = 0;
          lVar2 = _DAT_01ed60c8;
          (__this->fields).__u__1.fields.m_task =
               (System_Threading_Tasks_Task_TResult__o *)SStack_28.fields.m_task;
          if (*(int *)(lVar2 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                    ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                     &(__this->fields).__t__builder,
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)
                     &stack0xffffffffffffffd8,
                     (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                     _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<DependencyStatus>,_FirebaseHelper_<Initialize>d__1>__
                    );
          return;
        }
        goto LAB_00ea5f1c;
      }
      SStack_28 = System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>__GetAwaiter
                            ((System_Threading_Tasks_Task_TResult__o *)
                             **(undefined8 **)(_DAT_01edd838 + 0xb8),
                             _Method_System_Threading_Tasks_Task<DependencyStatus>_GetAwaiter__);
      bVar3 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__get_IsCompleted
                        ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)
                         &stack0xffffffffffffffd8,
                         _Method_System_Runtime_CompilerServices_TaskAwaiter<DependencyStatus>_get_IsCompleted__
                        );
      if (!bVar3) {
        (__this->fields).__1__state = 1;
        lVar2 = _DAT_01ed60c8;
        (__this->fields).__u__1.fields.m_task =
             (System_Threading_Tasks_Task_TResult__o *)SStack_28.fields.m_task;
        if (*(int *)(lVar2 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                  ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                   &(__this->fields).__t__builder,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)
                   &stack0xffffffffffffffd8,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                   _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter<DependencyStatus>,_FirebaseHelper_<Initialize>d__1>__
                  );
        return;
      }
    }
    System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>__GetResult
              ((System_Runtime_CompilerServices_TaskAwaiter_TResult__o)&stack0xffffffffffffffd8,
               (MethodInfo_10646A8 *)&stack0xffffffffffffffa8);
    bVar3 = iStack_58 == 0;
  }
  (__this->fields).__1__state = -2;
  if (*(int *)(_DAT_01ed60c8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  _iStack_58 = (System_Enum_c *)CONCAT71(stack0xffffffffffffffa9,bVar3);
  result.monitor = _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__;
  result.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffa8;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetResult
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,result,in_x3);
  return;
}



// ===== Settings.FirebaseHelper.<Initialize>d__1$$SetStateMachine  @ VA 0xEA6264 (file offset 0xEA2264)
// il2cpp signature: void Settings_FirebaseHelper__Initialize_d__1__SetStateMachine (Settings_FirebaseHelper__Initialize_d__1_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Settings_FirebaseHelper_<Initialize>d__1__SetStateMachine
               (Settings_FirebaseHelper__Initialize_d__1_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a661 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetStateMachine__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    bRam000000000205a661 = 1;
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


