// Ghidra 11.4.2 decompilation of IL2CPP class EuphoriaGames.DeathPark.RuStore.RuStoreReviewManagerAsync from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EuphoriaGames.DeathPark.RuStore.RuStoreReviewManagerAsync$$Initialize  @ VA 0xEBB8A4 (file offset 0xEB78A4)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__Initialize (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__Initialize(MethodInfo *method)

{
  bool bVar1;
  RuStore_Review_RuStoreReviewManager_o *__this;
  
  if ((bRam000000000205a75c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_Review_RuStoreReviewManager_TypeInfo);
    bRam000000000205a75c = 1;
  }
  if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (*(char *)(*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo + 0xb8
                         ) + 8) == '\0') {
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (*(int *)(_RuStore_Review_RuStoreReviewManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this = RuStore_Review_RuStoreReviewManager__get_Instance((MethodInfo *)0x0);
    if (__this == (RuStore_Review_RuStoreReviewManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    bVar1 = RuStore_Review_RuStoreReviewManager__Init(__this,(MethodInfo *)0x0);
    if (*(int *)(_EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init
                (_EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo);
    }
    *(bool *)(*(long *)(_EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo + 0xb8)
             + 8) = bVar1;
  }
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStoreReviewManagerAsync$$IsPlatformSupported  @ VA 0xEBB970 (file offset 0xEB7970)
// il2cpp signature: bool EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__IsPlatformSupported (const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__IsPlatformSupported
               (MethodInfo *method)

{
  return true;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStoreReviewManagerAsync$$TryReview  @ VA 0xEBB978 (file offset 0xEB7978)
// il2cpp signature: System_Threading_Tasks_Task_bool__o* EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__TryReview (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_bool__o *
EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__TryReview(MethodInfo *method)

{
  System_Threading_Tasks_Task_bool__o *pSVar1;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_68;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_50;
  System_Action_o *pSStack_40;
  System_Threading_Tasks_Task_TResult__o *pSStack_38;
  undefined8 uStack_30;
  
  if ((bRam000000000205a75d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Create__);
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<RuStoreReviewManagerAsync_<TryReview>d__3>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    bRam000000000205a75d = 1;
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
             _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_Start<RuStoreReviewManagerAsync_<TryReview>d__3>__
            );
  pSVar1 = (System_Threading_Tasks_Task_bool__o *)
           System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__get_Task
                     ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                      ((ulong)&UStack_50 | 8),
                      _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__
                     );
  return pSVar1;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStoreReviewManagerAsync$$RequestReviewFlow  @ VA 0xEBBA58 (file offset 0xEB7A58)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__RequestReviewFlow (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__RequestReviewFlow(MethodInfo *method)

{
  EuphoriaGames_DeathPark_Utils_Promise_o *__this;
  RuStore_Review_RuStoreReviewManager_o *__this_00;
  System_Action_RuStoreError__o *onFailure;
  System_Action_o *onSuccess;
  System_Threading_Tasks_Task_o *pSVar1;
  
  if ((bRam000000000205a75e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e18);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise_Resolve__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise_Reject__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePromise_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_Review_RuStoreReviewManager_TypeInfo);
    bRam000000000205a75e = 1;
  }
  __this = (EuphoriaGames_DeathPark_Utils_Promise_o *)
           il2cpp_codegen_object_new(_EuphoriaGames_DeathPark_RuStore_RuStorePromise_TypeInfo);
  EuphoriaGames_DeathPark_Utils_Promise___ctor(__this,(MethodInfo *)0x0);
  if (*(int *)(_RuStore_Review_RuStoreReviewManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = RuStore_Review_RuStoreReviewManager__get_Instance((MethodInfo *)0x0);
  onFailure = (System_Action_RuStoreError__o *)il2cpp_codegen_object_new(_DAT_01ed5e18);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  onSuccess = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
  System_Action___ctor();
  if ((__this_00 != (RuStore_Review_RuStoreReviewManager_o *)0x0) &&
     (RuStore_Review_RuStoreReviewManager__RequestReviewFlow
                (__this_00,onFailure,onSuccess,(MethodInfo *)0x0),
     __this != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0)) {
    pSVar1 = EuphoriaGames_DeathPark_Utils_Promise__get_Task(__this,(MethodInfo *)0x0);
    return pSVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStoreReviewManagerAsync$$LaunchReviewFlow  @ VA 0xEBBB9C (file offset 0xEB7B9C)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__LaunchReviewFlow (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__LaunchReviewFlow(MethodInfo *method)

{
  EuphoriaGames_DeathPark_Utils_Promise_o *__this;
  RuStore_Review_RuStoreReviewManager_o *__this_00;
  System_Action_RuStoreError__o *onFailure;
  System_Action_o *onSuccess;
  System_Threading_Tasks_Task_o *pSVar1;
  
  if ((bRam000000000205a75f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e18);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_Utils_Promise_Resolve__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EuphoriaGames_DeathPark_RuStore_RuStorePromise_Reject__);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStorePromise_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&RuStore_Review_RuStoreReviewManager_TypeInfo);
    bRam000000000205a75f = 1;
  }
  __this = (EuphoriaGames_DeathPark_Utils_Promise_o *)
           il2cpp_codegen_object_new(_EuphoriaGames_DeathPark_RuStore_RuStorePromise_TypeInfo);
  EuphoriaGames_DeathPark_Utils_Promise___ctor(__this,(MethodInfo *)0x0);
  if (*(int *)(_RuStore_Review_RuStoreReviewManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = RuStore_Review_RuStoreReviewManager__get_Instance((MethodInfo *)0x0);
  onFailure = (System_Action_RuStoreError__o *)il2cpp_codegen_object_new(_DAT_01ed5e18);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  onSuccess = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
  System_Action___ctor();
  if ((__this_00 != (RuStore_Review_RuStoreReviewManager_o *)0x0) &&
     (RuStore_Review_RuStoreReviewManager__LaunchReviewFlow
                (__this_00,onFailure,onSuccess,(MethodInfo *)0x0),
     __this != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0)) {
    pSVar1 = EuphoriaGames_DeathPark_Utils_Promise__get_Task(__this,(MethodInfo *)0x0);
    return pSVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStoreReviewManagerAsync$$.cctor  @ VA 0xEBBCE0 (file offset 0xEB7CE0)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync___cctor(MethodInfo *method)

{
  System_RuntimeTypeHandle_o handle;
  System_Type_o *type;
  EuphoriaGames_DeathPark_Utils_Logger_o *pEVar1;
  
  if ((bRam000000000205a760 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf530);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5130);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo);
    bRam000000000205a760 = 1;
  }
  handle.fields.value = _DAT_01ed5130;
  if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  type = System_Type__GetTypeFromHandle(handle,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edf530 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edf530);
  }
  pEVar1 = EuphoriaGames_DeathPark_Utils_Logger__Create(type,0,(MethodInfo *)0x0);
  **(undefined8 **)(_EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo + 0xb8) =
       pEVar1;
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStoreReviewManagerAsync.<TryReview>d__3$$MoveNext  @ VA 0xEBBDA0 (file offset 0xEB7DA0)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__TryReview_d__3__MoveNext (EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__TryReview_d__3_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_<TryReview>d__3__MoveNext
               (EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__TryReview_d__3_o *__this,
               MethodInfo *method)

{
  uint uVar1;
  int iVar2;
  long lVar3;
  bool bVar4;
  MethodInfo *pMVar5;
  System_Threading_Tasks_Task_o *pSVar6;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo_F905DC *in_x3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o result;
  System_Runtime_CompilerServices_TaskAwaiter_Fields SStack_38;
  undefined1 uStack_24;
  
  if ((bRam000000000205a761 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_RuStoreReviewManagerAsync_<TryReview>d__3>__
              );
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    il2cpp_codegen_initialize_runtime_metadata
              (&EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo);
    bRam000000000205a761 = 1;
    method = extraout_x1;
  }
  uVar1 = (__this->fields).__1__state;
  SStack_38.m_task = (System_Threading_Tasks_Task_o *)0x0;
  if (1 < uVar1) {
    if (*(int *)((long)&_EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo[2].
                        parameters + 4) == 0) {
      il2cpp_codegen_runtime_class_init
                (_EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo,method);
      method = extraout_x1_00;
    }
    if (_EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo[2].virtualMethodPointer
        [8] == (Il2CppMethodPointer)0x0) {
      uStack_24 = 0;
      goto LAB_00ebbf44;
    }
  }
  if (uVar1 == 0) {
    SStack_38.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
LAB_00ebbeac:
    System_Runtime_CompilerServices_TaskAwaiter__GetResult
              ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0);
    pMVar5 = _EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo;
    if (*(int *)((long)&_EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo[2].
                        parameters + 4) == 0) {
      pMVar5 = (MethodInfo *)il2cpp_codegen_runtime_class_init();
    }
    pSVar6 = EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__LaunchReviewFlow(pMVar5);
    if (pSVar6 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_38.m_task =
         (System_Threading_Tasks_Task_o *)
         System_Threading_Tasks_Task__GetAwaiter(pSVar6,(MethodInfo *)0x0);
    bVar4 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0);
    lVar3 = _DAT_01ed60c8;
    if (!bVar4) {
      (__this->fields).__1__state = 1;
      (__this->fields).__u__1.fields.m_task = SStack_38.m_task;
      if (*(int *)(lVar3 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                 &(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_38,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_RuStoreReviewManagerAsync_<TryReview>d__3>__
                );
      return;
    }
  }
  else {
    if (uVar1 != 1) {
      pMVar5 = _EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo;
      if (*(int *)((long)&_EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo[2].
                          parameters + 4) == 0) {
        pMVar5 = (MethodInfo *)
                 il2cpp_codegen_runtime_class_init
                           (_EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_TypeInfo,
                            method);
      }
      pSVar6 = EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__RequestReviewFlow(pMVar5);
      if (pSVar6 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      SStack_38.m_task =
           (System_Threading_Tasks_Task_o *)
           System_Threading_Tasks_Task__GetAwaiter(pSVar6,(MethodInfo *)0x0);
      bVar4 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                        ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0
                        );
      lVar3 = _DAT_01ed60c8;
      if (!bVar4) {
        (__this->fields).__1__state = 0;
        (__this->fields).__u__1.fields.m_task = SStack_38.m_task;
        if (*(int *)(lVar3 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                  ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
                   &(__this->fields).__t__builder,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_38,
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                   _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_RuStoreReviewManagerAsync_<TryReview>d__3>__
                  );
        return;
      }
      goto LAB_00ebbeac;
    }
    SStack_38.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
  }
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0);
  uStack_24 = 1;
LAB_00ebbf44:
  iVar2 = *(int *)(_DAT_01ed60c8 + 0xe4);
  (__this->fields).__1__state = -2;
  if (iVar2 == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  result.monitor = _Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__;
  result.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffdc;
  System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>__SetResult
            ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o *)
             &(__this->fields).__t__builder,result,in_x3);
  return;
}



// ===== EuphoriaGames.DeathPark.RuStore.RuStoreReviewManagerAsync.<TryReview>d__3$$SetStateMachine  @ VA 0xEBC1A0 (file offset 0xEB81A0)
// il2cpp signature: void EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__TryReview_d__3__SetStateMachine (EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__TryReview_d__3_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync_<TryReview>d__3__SetStateMachine
               (EuphoriaGames_DeathPark_RuStore_RuStoreReviewManagerAsync__TryReview_d__3_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  if ((bRam000000000205a762 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetStateMachine__
              );
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed60c8);
    bRam000000000205a762 = 1;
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


