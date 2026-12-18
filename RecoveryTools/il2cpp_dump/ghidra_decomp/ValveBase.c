// Ghidra 11.4.2 decompilation of IL2CPP class ValveBase from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ValveBase$$Start  @ VA 0xE2D6F4 (file offset 0xE296F4)
// il2cpp signature: void ValveBase__Start (ValveBase_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ValveBase__Start(ValveBase_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  System_Boolean_array *source;
  System_Func_TSource__bool__o *predicate;
  
  if ((bRam000000000205a12a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata(&Method_ValveBase_<>c_<Start>b__1_0__);
    il2cpp_codegen_initialize_runtime_metadata(&ValveBase_<>c_TypeInfo);
    bRam000000000205a12a = 1;
    method = extraout_x1;
  }
  InteractWithInventoryItem__Start((InteractWithInventoryItem_o *)__this,method);
  source = (__this->fields).super.usedList;
  if (*(int *)(_ValveBase_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  predicate = *(System_Func_TSource__bool__o **)(*(long *)(_ValveBase_<>c_TypeInfo + 0xb8) + 8);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(_ValveBase_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_ValveBase_<>c_TypeInfo + 0xb8) + 8) = predicate;
  }
  bVar1 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                     _Method_System_Linq_Enumerable_All<bool>__);
  if (bVar1) {
    __this_00 = (__this->fields).valve;
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
      return;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== ValveBase$$Operate  @ VA 0xE2D828 (file offset 0xE29828)
// il2cpp signature: bool ValveBase__Operate (ValveBase_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool ValveBase__Operate(ValveBase_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  Il2CppObject *pIVar2;
  System_Boolean_array *pSVar3;
  Il2CppClass *__this_00;
  
  if ((bRam000000000205a12b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10349);
    bRam000000000205a12b = 1;
  }
  pUVar1 = (__this->fields).valve;
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar2 != (Il2CppObject *)0x0) {
      __this_00 = pIVar2[5].klass;
      pUVar1 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (__this_00 != (Il2CppClass *)0x0) {
        AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_10349,pUVar1,false,
                           (MethodInfo *)0x0);
        pSVar3 = (__this->fields).super.usedList;
        if (pSVar3 != (System_Boolean_array *)0x0) {
          if ((int)pSVar3->max_length != 0) {
            pSVar3->m_Items[0] = true;
            return true;
          }
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ValveBase$$.ctor  @ VA 0xE2D8EC (file offset 0xE298EC)
// il2cpp signature: void ValveBase___ctor (ValveBase_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ValveBase___ctor(ValveBase_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a12c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eded50);
    bRam000000000205a12c = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01eded50 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eded50,method);
  }
  (__this->fields).super.flashingIn = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== ValveBase.<>c$$.cctor  @ VA 0xE2D94C (file offset 0xE2994C)
// il2cpp signature: void ValveBase___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ValveBase_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a12d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&ValveBase_<>c_TypeInfo);
    bRam000000000205a12d = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_ValveBase_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_ValveBase_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== ValveBase.<>c$$.ctor  @ VA 0xE2D9A8 (file offset 0xE299A8)
// il2cpp signature: void ValveBase___c___ctor (ValveBase___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ValveBase_<>c___ctor(ValveBase___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== ValveBase.<>c$$<Start>b__1_0  @ VA 0xE2D9B0 (file offset 0xE299B0)
// il2cpp signature: bool ValveBase___c___Start_b__1_0 (ValveBase___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool ValveBase_<>c__<Start>b__1_0(ValveBase___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}


