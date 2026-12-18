// Ghidra 11.4.2 decompilation of IL2CPP class MonoBehaviourExtention from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== MonoBehaviourExtention$$Invoke  @ VA 0xE47B30 (file offset 0xE43B30)
// il2cpp signature: UnityEngine_Coroutine_o* MonoBehaviourExtention__Invoke (UnityEngine_MonoBehaviour_o* monoBehaviour, System_Action_o* action, float time, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Coroutine_o *
MonoBehaviourExtention__Invoke
          (UnityEngine_MonoBehaviour_o *monoBehaviour,System_Action_o *action,float time,
          MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Coroutine_o *pUVar1;
  
  routine = MonoBehaviourExtention__InvokeImpl(action,time,(MethodInfo *)action);
  if (monoBehaviour != (UnityEngine_MonoBehaviour_o *)0x0) {
    pUVar1 = UnityEngine_MonoBehaviour__StartCoroutine(monoBehaviour,routine,(MethodInfo *)0x0);
    return pUVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MonoBehaviourExtention$$InvokeImpl  @ VA 0xE47B5C (file offset 0xE43B5C)
// il2cpp signature: System_Collections_IEnumerator_o* MonoBehaviourExtention__InvokeImpl (System_Action_o* action, float time, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MonoBehaviourExtention__InvokeImpl(System_Action_o *action,float time,MethodInfo *method)

{
  Il2CppObject *__this;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a270 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MonoBehaviourExtention_<InvokeImpl>d__1_TypeInfo);
    bRam000000000205a270 = 1;
    method = extraout_x1;
  }
  __this = (Il2CppObject *)
           il2cpp_codegen_object_new(_MonoBehaviourExtention_<InvokeImpl>d__1_TypeInfo,method);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  *(undefined4 *)&__this[1].klass = 0;
  __this[2].monitor = action;
  *(float *)&__this[2].klass = time;
  return (System_Collections_IEnumerator_o *)__this;
}



// ===== MonoBehaviourExtention.<InvokeImpl>d__1$$.ctor  @ VA 0xE47BCC (file offset 0xE43BCC)
// il2cpp signature: void MonoBehaviourExtention__InvokeImpl_d__1___ctor (MonoBehaviourExtention__InvokeImpl_d__1_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MonoBehaviourExtention_<InvokeImpl>d__1___ctor
               (MonoBehaviourExtention__InvokeImpl_d__1_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MonoBehaviourExtention.<InvokeImpl>d__1$$System.IDisposable.Dispose  @ VA 0xE47BF4 (file offset 0xE43BF4)
// il2cpp signature: void MonoBehaviourExtention__InvokeImpl_d__1__System_IDisposable_Dispose (MonoBehaviourExtention__InvokeImpl_d__1_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MonoBehaviourExtention_<InvokeImpl>d__1__System_IDisposable_Dispose
               (MonoBehaviourExtention__InvokeImpl_d__1_o *__this,MethodInfo *method)

{
  return;
}



// ===== MonoBehaviourExtention.<InvokeImpl>d__1$$MoveNext  @ VA 0xE47BF8 (file offset 0xE43BF8)
// il2cpp signature: bool MonoBehaviourExtention__InvokeImpl_d__1__MoveNext (MonoBehaviourExtention__InvokeImpl_d__1_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MonoBehaviourExtention_<InvokeImpl>d__1__MoveNext
               (MonoBehaviourExtention__InvokeImpl_d__1_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_WaitForSeconds_o *__this_00;
  MethodInfo *extraout_x1;
  System_Action_o *pSVar2;
  float seconds;
  
  if ((bRam000000000205a271 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a271 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    seconds = (__this->fields).time;
    (__this->fields).__1__state = -1;
    __this_00 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,method);
    UnityEngine_WaitForSeconds___ctor(__this_00,seconds,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_00;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    pSVar2 = (__this->fields).action;
    (__this->fields).__1__state = -1;
    if (pSVar2 == (System_Action_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    (*(code *)(pSVar2->fields).super.super.invoke_impl)
              ((pSVar2->fields).super.super.method_code,(pSVar2->fields).super.super.method);
  }
  return iVar1 == 0;
}



// ===== MonoBehaviourExtention.<InvokeImpl>d__1$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE47CB0 (file offset 0xE43CB0)
// il2cpp signature: Il2CppObject* MonoBehaviourExtention__InvokeImpl_d__1__System_Collections_Generic_IEnumerator_System_Object__get_Current (MonoBehaviourExtention__InvokeImpl_d__1_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MonoBehaviourExtention_<InvokeImpl>d__1__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MonoBehaviourExtention__InvokeImpl_d__1_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MonoBehaviourExtention.<InvokeImpl>d__1$$System.Collections.IEnumerator.Reset  @ VA 0xE47CB8 (file offset 0xE43CB8)
// il2cpp signature: void MonoBehaviourExtention__InvokeImpl_d__1__System_Collections_IEnumerator_Reset (MonoBehaviourExtention__InvokeImpl_d__1_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MonoBehaviourExtention_<InvokeImpl>d__1__System_Collections_IEnumerator_Reset
               (MonoBehaviourExtention__InvokeImpl_d__1_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MonoBehaviourExtention_<InvokeImpl>d__1_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MonoBehaviourExtention.<InvokeImpl>d__1$$System.Collections.IEnumerator.get_Current  @ VA 0xE47CF0 (file offset 0xE43CF0)
// il2cpp signature: Il2CppObject* MonoBehaviourExtention__InvokeImpl_d__1__System_Collections_IEnumerator_get_Current (MonoBehaviourExtention__InvokeImpl_d__1_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MonoBehaviourExtention_<InvokeImpl>d__1__System_Collections_IEnumerator_get_Current
          (MonoBehaviourExtention__InvokeImpl_d__1_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


