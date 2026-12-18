// Ghidra 11.4.2 decompilation of IL2CPP class Chain from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Chain$$add_ChainOn  @ VA 0xE28364 (file offset 0xE24364)
// il2cpp signature: void Chain__add_ChainOn (Chain_o* __this, System_EventHandler_o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Chain__add_ChainOn(Chain_o *__this,System_EventHandler_o *value,MethodInfo *method)

{
  bool bVar1;
  System_Delegate_o *pSVar2;
  System_EventHandler_o *pSVar3;
  System_EventHandler_o **ppSVar4;
  System_EventHandler_o *a;
  
  if ((bRam000000000205a0e0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd580);
    bRam000000000205a0e0 = 1;
  }
  ppSVar4 = &(__this->fields).ChainOn;
  a = *ppSVar4;
  while ((pSVar2 = System_Delegate__Combine
                             ((System_Delegate_o *)a,(System_Delegate_o *)value,(MethodInfo *)0x0),
         pSVar2 == (System_Delegate_o *)0x0 || (pSVar2->klass == _DAT_01edd580))) {
    pSVar3 = (System_EventHandler_o *)il2cpp_Interlocked_CompareExchange(ppSVar4,pSVar2,a);
    bVar1 = pSVar3 == a;
    a = pSVar3;
    if (bVar1) {
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_invalid_cast_exception(pSVar2);
}



// ===== Chain$$remove_ChainOn  @ VA 0xE28400 (file offset 0xE24400)
// il2cpp signature: void Chain__remove_ChainOn (Chain_o* __this, System_EventHandler_o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Chain__remove_ChainOn(Chain_o *__this,System_EventHandler_o *value,MethodInfo *method)

{
  bool bVar1;
  System_Delegate_o *pSVar2;
  System_EventHandler_o *pSVar3;
  System_EventHandler_o **ppSVar4;
  System_EventHandler_o *source;
  
  if ((bRam000000000205a0e1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd580);
    bRam000000000205a0e1 = 1;
  }
  ppSVar4 = &(__this->fields).ChainOn;
  source = *ppSVar4;
  while ((pSVar2 = System_Delegate__Remove
                             ((System_Delegate_o *)source,(System_Delegate_o *)value,
                              (MethodInfo *)0x0), pSVar2 == (System_Delegate_o *)0x0 ||
         (pSVar2->klass == _DAT_01edd580))) {
    pSVar3 = (System_EventHandler_o *)il2cpp_Interlocked_CompareExchange(ppSVar4,pSVar2,source);
    bVar1 = pSVar3 == source;
    source = pSVar3;
    if (bVar1) {
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_invalid_cast_exception(pSVar2);
}



// ===== Chain$$Start  @ VA 0xE2849C (file offset 0xE2449C)
// il2cpp signature: void Chain__Start (Chain_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Chain__Start(Chain_o *__this,MethodInfo *method)

{
  bool bVar1;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  System_Boolean_array *source;
  System_Func_TSource__bool__o *predicate;
  
  if ((bRam000000000205a0e2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Chain_<>c_<Start>b__5_0__);
    il2cpp_codegen_initialize_runtime_metadata(&Chain_<>c_TypeInfo);
    bRam000000000205a0e2 = 1;
    method = extraout_x1;
  }
  InteractWithInventoryItem__Start((InteractWithInventoryItem_o *)__this,method);
  source = (__this->fields).super.usedList;
  if (*(int *)(_Chain_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  predicate = *(System_Func_TSource__bool__o **)(*(long *)(_Chain_<>c_TypeInfo + 0xb8) + 8);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(_Chain_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_Chain_<>c_TypeInfo + 0xb8) + 8) = predicate;
  }
  bVar1 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                     _Method_System_Linq_Enumerable_All<bool>__);
  if (bVar1) {
    Chain__ActivateChain(__this,method_00);
    return;
  }
  return;
}



// ===== Chain$$ActivateChain  @ VA 0xE285C0 (file offset 0xE245C0)
// il2cpp signature: void Chain__ActivateChain (Chain_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Chain__ActivateChain(Chain_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  System_EventHandler_o *pSVar2;
  
  pUVar1 = (__this->fields).chain;
  if ((pUVar1 != (UnityEngine_GameObject_o *)0x0) &&
     (pUVar1 = UnityEngine_GameObject__get_gameObject(pUVar1,(MethodInfo *)0x0),
     pUVar1 != (UnityEngine_GameObject_o *)0x0)) {
    UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
    pSVar2 = (__this->fields).ChainOn;
    if (pSVar2 != (System_EventHandler_o *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00e28608. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (*(code *)(pSVar2->fields).super.super.invoke_impl)
                ((pSVar2->fields).super.super.method_code,__this,0,
                 (pSVar2->fields).super.super.method);
      return;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Chain$$Operate  @ VA 0xE28618 (file offset 0xE24618)
// il2cpp signature: bool Chain__Operate (Chain_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Chain__Operate(Chain_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  MethodInfo_1053344 *method_00;
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  System_String_o *hintId;
  MethodInfo *method_01;
  System_Boolean_array *pSVar2;
  Il2CppClass *__this_00;
  HintManager_o *__this_01;
  
  if ((bRam000000000205a0e3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10236);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3139);
    bRam000000000205a0e3 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    __this_00 = pIVar1[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_3139,sourceObject,false,
                         (MethodInfo *)0x0);
      Chain__ActivateChain(__this,method_01);
      method_00 = _Method_Singleton<GameManager>_get_Instance__;
      pSVar2 = (__this->fields).super.usedList;
      if (pSVar2 != (System_Boolean_array *)0x0) {
        if ((int)pSVar2->max_length == 0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
        pSVar2->m_Items[0] = true;
        pIVar1 = Singleton<object>__get_Instance(method_00);
        if (pIVar1 != (Il2CppObject *)0x0) {
          __this_01 = (HintManager_o *)pIVar1[7].monitor;
          hintId = System_String__Concat
                             (_StringLiteral_10236,(__this->fields).targetName,(MethodInfo *)0x0);
          if (__this_01 != (HintManager_o *)0x0) {
            HintManager__Done(__this_01,hintId,(MethodInfo *)0x0);
            return true;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Chain$$.ctor  @ VA 0xE28718 (file offset 0xE24718)
// il2cpp signature: void Chain___ctor (Chain_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Chain___ctor(Chain_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a0e4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eded50);
    bRam000000000205a0e4 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01eded50 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eded50,method);
  }
  (__this->fields).super.flashingIn = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Chain.<>c$$.cctor  @ VA 0xE28778 (file offset 0xE24778)
// il2cpp signature: void Chain___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Chain_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a0e5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Chain_<>c_TypeInfo);
    bRam000000000205a0e5 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_Chain_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_Chain_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== Chain.<>c$$.ctor  @ VA 0xE287D4 (file offset 0xE247D4)
// il2cpp signature: void Chain___c___ctor (Chain___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Chain_<>c___ctor(Chain___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Chain.<>c$$<Start>b__5_0  @ VA 0xE287DC (file offset 0xE247DC)
// il2cpp signature: bool Chain___c___Start_b__5_0 (Chain___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Chain_<>c__<Start>b__5_0(Chain___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}


