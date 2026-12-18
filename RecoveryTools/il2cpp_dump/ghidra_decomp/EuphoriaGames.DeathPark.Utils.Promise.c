// Ghidra 11.4.2 decompilation of IL2CPP class EuphoriaGames.DeathPark.Utils.Promise from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EuphoriaGames.DeathPark.Utils.Promise$$TryResolve  @ VA 0xEB1880 (file offset 0xEAD880)
// il2cpp signature: bool EuphoriaGames_DeathPark_Utils_Promise__TryResolve (EuphoriaGames_DeathPark_Utils_Promise_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Utils_Promise__TryResolve
               (EuphoriaGames_DeathPark_Utils_Promise_o *__this,MethodInfo *method)

{
  undefined1 auVar1 [16];
  bool bVar2;
  System_Threading_Tasks_TaskCompletionSource_object__o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo_10649F0 *in_x3;
  
  if ((bRam000000000205a6f0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_TaskCompletionSource<object>_TrySetResult__);
    bRam000000000205a6f0 = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields)._taskCompletionSource;
  if (__this_00 != (System_Threading_Tasks_TaskCompletionSource_object__o *)0x0) {
    auVar1._8_8_ = 0;
    auVar1._0_8_ = _Method_System_Threading_Tasks_TaskCompletionSource<object>_TrySetResult__;
    bVar2 = System_Threading_Tasks_TaskCompletionSource<__Il2CppFullySharedGenericType>__TrySetResult
                      ((System_Threading_Tasks_TaskCompletionSource_TResult__o *)__this_00,
                       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o)(auVar1 << 0x40),
                       in_x3);
    return bVar2;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,method);
}



// ===== EuphoriaGames.DeathPark.Utils.Promise$$TryRejectAfterTimeout  @ VA 0xEB18D4 (file offset 0xEAD8D4)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout (EuphoriaGames_DeathPark_Utils_Promise_o* __this, int32_t msTimeout, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout
               (EuphoriaGames_DeathPark_Utils_Promise_o *__this,int32_t msTimeout,MethodInfo *method
               )

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o SStack_90;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UStack_70;
  System_Runtime_CompilerServices_IAsyncStateMachine_o *pSStack_60;
  System_Action_o *pSStack_58;
  System_Threading_Tasks_Task_o *pSStack_50;
  undefined8 uStack_48;
  EuphoriaGames_DeathPark_Utils_Promise_o *pEStack_40;
  undefined8 uStack_38;
  
  if ((bRam000000000205a6f1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<Promise_<TryRejectAfterTimeout>d__2>__
              );
    bRam000000000205a6f1 = 1;
  }
  UStack_70.monitor = (void *)0x0;
  UStack_70.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0;
  pSStack_58 = (System_Action_o *)0x0;
  pSStack_60 = (System_Runtime_CompilerServices_IAsyncStateMachine_o *)0x0;
  uStack_48 = 0;
  pSStack_50 = (System_Threading_Tasks_Task_o *)0x0;
  uStack_38 = 0;
  pEStack_40 = (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Create(&SStack_90,(MethodInfo *)0x0);
  pSStack_60 = SStack_90.fields.m_coreState.fields.m_stateMachine;
  UStack_70.monitor = SStack_90.fields.m_synchronizationContext;
  pSStack_50 = SStack_90.fields.m_task;
  pSStack_58 = SStack_90.fields.m_coreState.fields.m_defaultContextAction;
  uStack_48 = CONCAT44(uStack_48._4_4_,msTimeout);
  UStack_70.klass =
       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
       CONCAT44(UStack_70.klass._4_4_,0xffffffff);
  pEStack_40 = __this;
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__Start<__Il2CppFullySharedGenericType>
            ((System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o *)((ulong)&UStack_70 | 8),
             &UStack_70,
             _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<Promise_<TryRejectAfterTimeout>d__2>__
            );
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Promise$$Resolve  @ VA 0xEB1970 (file offset 0xEAD970)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Promise__Resolve (EuphoriaGames_DeathPark_Utils_Promise_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Promise__Resolve
               (EuphoriaGames_DeathPark_Utils_Promise_o *__this,MethodInfo *method)

{
  undefined1 auVar1 [16];
  System_Threading_Tasks_TaskCompletionSource_object__o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo_1064ACC *in_x3;
  
  if ((bRam000000000205a6f2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_TaskCompletionSource<object>_SetResult__);
    bRam000000000205a6f2 = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields)._taskCompletionSource;
  if (__this_00 != (System_Threading_Tasks_TaskCompletionSource_object__o *)0x0) {
    auVar1._8_8_ = 0;
    auVar1._0_8_ = _Method_System_Threading_Tasks_TaskCompletionSource<object>_SetResult__;
    System_Threading_Tasks_TaskCompletionSource<__Il2CppFullySharedGenericType>__SetResult
              ((System_Threading_Tasks_TaskCompletionSource_TResult__o *)__this_00,
               (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o)(auVar1 << 0x40),in_x3);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,method);
}



// ===== EuphoriaGames.DeathPark.Utils.Promise$$Reject  @ VA 0xEB19C4 (file offset 0xEAD9C4)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Promise__Reject (EuphoriaGames_DeathPark_Utils_Promise_o* __this, System_Exception_o* exception, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Promise__Reject
               (EuphoriaGames_DeathPark_Utils_Promise_o *__this,System_Exception_o *exception,
               MethodInfo *method)

{
  System_Threading_Tasks_TaskCompletionSource_object__o *__this_00;
  
  if ((bRam000000000205a6f3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_TaskCompletionSource<object>_SetException__);
    bRam000000000205a6f3 = 1;
  }
  __this_00 = (__this->fields)._taskCompletionSource;
  if (__this_00 != (System_Threading_Tasks_TaskCompletionSource_object__o *)0x0) {
    System_Threading_Tasks_TaskCompletionSource<__Il2CppFullySharedGenericType>__SetException
              ((System_Threading_Tasks_TaskCompletionSource_TResult__o *)__this_00,exception,
               _Method_System_Threading_Tasks_TaskCompletionSource<object>_SetException__);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.Promise$$TryReject  @ VA 0xEB1A1C (file offset 0xEADA1C)
// il2cpp signature: bool EuphoriaGames_DeathPark_Utils_Promise__TryReject (EuphoriaGames_DeathPark_Utils_Promise_o* __this, System_Exception_o* exception, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EuphoriaGames_DeathPark_Utils_Promise__TryReject
               (EuphoriaGames_DeathPark_Utils_Promise_o *__this,System_Exception_o *exception,
               MethodInfo *method)

{
  bool bVar1;
  System_Threading_Tasks_TaskCompletionSource_object__o *__this_00;
  
  if ((bRam000000000205a6f4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_TaskCompletionSource<object>_TrySetException__);
    bRam000000000205a6f4 = 1;
  }
  __this_00 = (__this->fields)._taskCompletionSource;
  if (__this_00 != (System_Threading_Tasks_TaskCompletionSource_object__o *)0x0) {
    bVar1 = System_Threading_Tasks_TaskCompletionSource<__Il2CppFullySharedGenericType>__TrySetException
                      ((System_Threading_Tasks_TaskCompletionSource_TResult__o *)__this_00,exception
                       ,
                       _Method_System_Threading_Tasks_TaskCompletionSource<object>_TrySetException__
                      );
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.Promise$$Cancel  @ VA 0xEB1A74 (file offset 0xEADA74)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Promise__Cancel (EuphoriaGames_DeathPark_Utils_Promise_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Promise__Cancel
               (EuphoriaGames_DeathPark_Utils_Promise_o *__this,MethodInfo *method)

{
  System_Threading_Tasks_TaskCompletionSource_object__o *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a6f5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_TaskCompletionSource<object>_SetCanceled__);
    bRam000000000205a6f5 = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields)._taskCompletionSource;
  if (__this_00 != (System_Threading_Tasks_TaskCompletionSource_object__o *)0x0) {
    System_Threading_Tasks_TaskCompletionSource<__Il2CppFullySharedGenericType>__SetCanceled
              ((System_Threading_Tasks_TaskCompletionSource_TResult__o *)__this_00,
               _Method_System_Threading_Tasks_TaskCompletionSource<object>_SetCanceled__);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,method);
}



// ===== EuphoriaGames.DeathPark.Utils.Promise$$get_Task  @ VA 0xEB1AC4 (file offset 0xEADAC4)
// il2cpp signature: System_Threading_Tasks_Task_o* EuphoriaGames_DeathPark_Utils_Promise__get_Task (EuphoriaGames_DeathPark_Utils_Promise_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Threading_Tasks_Task_o *
EuphoriaGames_DeathPark_Utils_Promise__get_Task
          (EuphoriaGames_DeathPark_Utils_Promise_o *__this,MethodInfo *method)

{
  System_Threading_Tasks_TaskCompletionSource_object__o *pSVar1;
  undefined1 auVar2 [16];
  
  auVar2._8_8_ = method;
  auVar2._0_8_ = __this;
  if ((bRam000000000205a6f6 & 1) == 0) {
    auVar2 = il2cpp_codegen_initialize_runtime_metadata
                       (&Method_System_Threading_Tasks_TaskCompletionSource<object>_get_Task__);
    bRam000000000205a6f6 = 1;
  }
  pSVar1 = (__this->fields)._taskCompletionSource;
  if (pSVar1 != (System_Threading_Tasks_TaskCompletionSource_object__o *)0x0) {
    return (System_Threading_Tasks_Task_o *)(pSVar1->fields)._task;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(auVar2._0_8_,auVar2._8_8_);
}



// ===== EuphoriaGames.DeathPark.Utils.Promise$$.ctor  @ VA 0xEB1B0C (file offset 0xEADB0C)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Promise___ctor (EuphoriaGames_DeathPark_Utils_Promise_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Promise___ctor
               (EuphoriaGames_DeathPark_Utils_Promise_o *__this,MethodInfo *method)

{
  System_Threading_Tasks_TaskCompletionSource_object__o *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a6f7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Threading_Tasks_TaskCompletionSource<object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eda070);
    bRam000000000205a6f7 = 1;
    method = extraout_x1;
  }
  __this_00 = (System_Threading_Tasks_TaskCompletionSource_object__o *)
              il2cpp_codegen_object_new(_DAT_01eda070,method);
  System_Threading_Tasks_TaskCompletionSource<__Il2CppFullySharedGenericType>___ctor
            ((System_Threading_Tasks_TaskCompletionSource_TResult__o *)__this_00,
             _Method_System_Threading_Tasks_TaskCompletionSource<object>__ctor__);
  (__this->fields)._taskCompletionSource = __this_00;
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Promise.<TryRejectAfterTimeout>d__2$$MoveNext  @ VA 0xEB1B88 (file offset 0xEADB88)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout_d__2__MoveNext (EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout_d__2_o __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Promise_<TryRejectAfterTimeout>d__2__MoveNext
               (EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout_d__2_o *__this,
               MethodInfo *method)

{
  int32_t millisecondsDelay;
  MethodInfo_F05764 *method_00;
  bool bVar1;
  System_Threading_Tasks_Task_o *__this_00;
  System_Type_o *type;
  System_String_o *pSVar2;
  System_Exception_o *exception;
  MethodInfo *extraout_x1;
  MethodInfo *method_01;
  MethodInfo *method_02;
  EuphoriaGames_DeathPark_Utils_Promise_o *__this_01;
  System_Runtime_CompilerServices_TaskAwaiter_Fields SStack_28;
  
  if ((bRam000000000205a6f8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&
               Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_Promise_<TryRejectAfterTimeout>d__2>__
              );
    il2cpp_codegen_initialize_runtime_metadata(&System_Threading_Tasks_Task_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&System_TimeoutException_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_256);
    bRam000000000205a6f8 = 1;
    method = extraout_x1;
  }
  __this_01 = (__this->fields).__4__this;
  SStack_28.m_task = (System_Threading_Tasks_Task_o *)0x0;
  if ((__this->fields).__1__state == 0) {
    SStack_28.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    millisecondsDelay = (__this->fields).msTimeout;
    if (*(int *)(_System_Threading_Tasks_Task_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_System_Threading_Tasks_Task_TypeInfo,method);
    }
    __this_00 = System_Threading_Tasks_Task__Delay(millisecondsDelay,(MethodInfo *)0x0);
    if (__this_00 == (System_Threading_Tasks_Task_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    SStack_28.m_task =
         (System_Threading_Tasks_Task_o *)
         System_Threading_Tasks_Task__GetAwaiter(__this_00,(MethodInfo *)0x0);
    bVar1 = System_Runtime_CompilerServices_TaskAwaiter__get_IsCompleted
                      ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_28,(MethodInfo *)0x0);
    if (!bVar1) {
      (__this->fields).__1__state = 0;
      method_00 = 
      _Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_Promise_<TryRejectAfterTimeout>d__2>__
      ;
      (__this->fields).__u__1.fields.m_task = SStack_28.m_task;
      System_Runtime_CompilerServices_AsyncVoidMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_28,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,method_00);
      return;
    }
  }
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_28,(MethodInfo *)0x0);
  if (__this_01 != (EuphoriaGames_DeathPark_Utils_Promise_o *)0x0) {
    type = System_Object__GetType((Il2CppObject *)__this_01,(MethodInfo *)0x0);
    pSVar2 = EuphoriaGames_DeathPark_Utils_TypeExtension__GetDisplayName(type,method_01);
    pSVar2 = System_String__Concat(pSVar2,_StringLiteral_256,(MethodInfo *)0x0);
    exception = (System_Exception_o *)il2cpp_codegen_object_new(_System_TimeoutException_TypeInfo);
    method_02 = (MethodInfo *)0x0;
    System_TimeoutException___ctor((System_TimeoutException_o *)exception,pSVar2,(MethodInfo *)0x0);
    EuphoriaGames_DeathPark_Utils_Promise__TryReject(__this_01,exception,method_02);
    (__this->fields).__1__state = -2;
    System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetResult
              (&(__this->fields).__t__builder,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.Promise.<TryRejectAfterTimeout>d__2$$SetStateMachine  @ VA 0xEB1DE0 (file offset 0xEADDE0)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout_d__2__SetStateMachine (EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout_d__2_o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Promise_<TryRejectAfterTimeout>d__2__SetStateMachine
               (EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout_d__2_o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,MethodInfo *method
               )

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}



// ===== EuphoriaGames.DeathPark.Utils.Promise.<TryRejectAfterTimeout>d__3<__Il2CppFullySharedGenericType>$$MoveNext  @ VA 0xF846E4 (file offset 0xF806E4)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout_d__3___Il2CppFullySharedGenericType___MoveNext (EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout_d__3_T__o __this, const MethodInfo_F846E4* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Promise_<TryRejectAfterTimeout>d__3<__Il2CppFullySharedGenericType>__MoveNext
               (EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout_d__3_T__o *__this,
               MethodInfo_F846E4 *method)

{
  int32_t millisecondsDelay;
  bool bVar1;
  System_Threading_Tasks_Task_o *__this_00;
  EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout_d__3_T__c *pEVar2;
  System_Type_o *type;
  System_String_o *pSVar3;
  System_Exception_o *exception;
  EuphoriaGames_DeathPark_Utils_Promise_T__o *__this_01;
  System_Runtime_CompilerServices_TaskAwaiter_Fields SStack_38;
  
  if ((bRam000000000205ad41 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&System_Threading_Tasks_Task_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&System_TimeoutException_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_256);
    bRam000000000205ad41 = 1;
  }
  __this_01 = (__this->fields).__4__this;
  SStack_38.m_task = (System_Threading_Tasks_Task_o *)0x0;
  if ((__this->fields).__1__state == 0) {
    SStack_38.m_task = (__this->fields).__u__1.fields.m_task;
    (__this->fields).__u__1.fields.m_task = (System_Threading_Tasks_Task_o *)0x0;
    (__this->fields).__1__state = -1;
  }
  else {
    millisecondsDelay = (__this->fields).msTimeout;
    if (*(int *)(_System_Threading_Tasks_Task_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_00 = System_Threading_Tasks_Task__Delay(millisecondsDelay,(MethodInfo *)0x0);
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
      (__this->fields).__u__1.fields.m_task = SStack_38.m_task;
      pEVar2 = method->klass;
      if (((pEVar2->_2).field_0x6d & 1) == 0) {
        pEVar2 = (EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout_d__3_T__c *)
                 func_0x00d58bd8();
      }
      System_Runtime_CompilerServices_AsyncVoidMethodBuilder__AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                (&(__this->fields).__t__builder,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)&SStack_38,
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)__this,
                 (MethodInfo_F05764 *)
                 pEVar2->rgctx_data->
                 _2_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted_TaskAwaiter__Promise__TryRejectAfterTimeout_d__3_T__
                );
      return;
    }
  }
  System_Runtime_CompilerServices_TaskAwaiter__GetResult
            ((System_Runtime_CompilerServices_TaskAwaiter_o)&SStack_38,(MethodInfo *)0x0);
  if (__this_01 != (EuphoriaGames_DeathPark_Utils_Promise_T__o *)0x0) {
    type = System_Object__GetType((Il2CppObject *)__this_01,(MethodInfo *)0x0);
    pSVar3 = EuphoriaGames_DeathPark_Utils_TypeExtension__GetDisplayName(type,(MethodInfo *)0x0);
    pSVar3 = System_String__Concat(pSVar3,_StringLiteral_256,(MethodInfo *)0x0);
    exception = (System_Exception_o *)il2cpp_codegen_object_new(_System_TimeoutException_TypeInfo);
    System_TimeoutException___ctor((System_TimeoutException_o *)exception,pSVar3,(MethodInfo *)0x0);
    pEVar2 = method->klass;
    if ((*(ushort *)&(pEVar2->_2).field_0x6d & 1) == 0) {
      pEVar2 = (EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout_d__3_T__c *)
               func_0x00d58bd8();
    }
    EuphoriaGames_DeathPark_Utils_Promise<__Il2CppFullySharedGenericType>__TryReject
              (__this_01,exception,
               (MethodInfo_103805C *)
               pEVar2->rgctx_data->_4_EuphoriaGames_DeathPark_Utils_Promise_T__TryReject);
    (__this->fields).__1__state = -2;
    System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetResult
              (&(__this->fields).__t__builder,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EuphoriaGames.DeathPark.Utils.Promise.<TryRejectAfterTimeout>d__3<__Il2CppFullySharedGenericType>$$SetStateMachine  @ VA 0xF84960 (file offset 0xF80960)
// il2cpp signature: void EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout_d__3___Il2CppFullySharedGenericType___SetStateMachine (EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout_d__3_T__o __this, System_Runtime_CompilerServices_IAsyncStateMachine_o* stateMachine, const MethodInfo_F84960* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EuphoriaGames_DeathPark_Utils_Promise_<TryRejectAfterTimeout>d__3<__Il2CppFullySharedGenericType>__SetStateMachine
               (EuphoriaGames_DeathPark_Utils_Promise__TryRejectAfterTimeout_d__3_T__o *__this,
               System_Runtime_CompilerServices_IAsyncStateMachine_o *stateMachine,
               MethodInfo_F84960 *method)

{
  System_Runtime_CompilerServices_AsyncVoidMethodBuilder__SetStateMachine
            (&(__this->fields).__t__builder,stateMachine,(MethodInfo *)0x0);
  return;
}


