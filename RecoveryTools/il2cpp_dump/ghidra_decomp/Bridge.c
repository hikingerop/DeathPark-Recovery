// Ghidra 11.4.2 decompilation of IL2CPP class Bridge from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Bridge$$Start  @ VA 0xE27F94 (file offset 0xE23F94)
// il2cpp signature: void Bridge__Start (Bridge_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bridge__Start(Bridge_o *__this,MethodInfo *method)

{
  bool bVar1;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  System_Boolean_array *source;
  System_Func_TSource__bool__o *predicate;
  
  if ((bRam000000000205a0db & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Bridge_<>c_<Start>b__0_0__);
    il2cpp_codegen_initialize_runtime_metadata(&Bridge_<>c_TypeInfo);
    bRam000000000205a0db = 1;
    method = extraout_x1;
  }
  InteractWithInventoryItem__Start((InteractWithInventoryItem_o *)__this,method);
  source = (__this->fields).super.usedList;
  if (*(int *)(_Bridge_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  predicate = *(System_Func_TSource__bool__o **)(*(long *)(_Bridge_<>c_TypeInfo + 0xb8) + 8);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(_Bridge_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_Bridge_<>c_TypeInfo + 0xb8) + 8) = predicate;
  }
  bVar1 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                     _Method_System_Linq_Enumerable_All<bool>__);
  if (bVar1) {
    Bridge__ActivateBoards(__this,method_00);
    return;
  }
  return;
}



// ===== Bridge$$ActivateBoards  @ VA 0xE280B8 (file offset 0xE240B8)
// il2cpp signature: void Bridge__ActivateBoards (Bridge_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bridge__ActivateBoards(Bridge_o *__this,MethodInfo *method)

{
  UnityEngine_Transform_o *pUVar1;
  UnityEngine_GameObject_o *pUVar2;
  UnityEngine_Collider_o *pUStack_18;
  
  if ((bRam000000000205a0dd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<BoxCollider>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<BoxCollider>__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2491);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_9678);
    bRam000000000205a0dd = 1;
  }
  pUVar1 = UnityEngine_Component__get_transform((UnityEngine_Component_o *)__this,(MethodInfo *)0x0)
  ;
  if (((pUVar1 != (UnityEngine_Transform_o *)0x0) &&
      (pUVar1 = UnityEngine_Transform__Find(pUVar1,_StringLiteral_2491,(MethodInfo *)0x0),
      pUVar1 != (UnityEngine_Transform_o *)0x0)) &&
     (pUVar2 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)pUVar1,(MethodInfo *)0x0),
     pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
    UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
    pUVar2 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                (pUVar2,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8);
      if (pUStack_18 != (UnityEngine_Collider_o *)0x0) {
        UnityEngine_Collider__set_enabled(pUStack_18,false,(MethodInfo *)0x0);
        pUVar1 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        if ((pUVar1 != (UnityEngine_Transform_o *)0x0) &&
           (pUVar1 = UnityEngine_Transform__Find(pUVar1,_StringLiteral_9678,(MethodInfo *)0x0),
           pUVar1 != (UnityEngine_Transform_o *)0x0)) {
          UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)pUVar1,(MethodInfo_F0B840 *)&stack0xffffffffffffffe8
                    );
          if (pUStack_18 != (UnityEngine_Collider_o *)0x0) {
            UnityEngine_Collider__set_enabled(pUStack_18,false,(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Bridge$$Operate  @ VA 0xE281E0 (file offset 0xE241E0)
// il2cpp signature: bool Bridge__Operate (Bridge_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Bridge__Operate(Bridge_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *extraout_x1;
  System_Boolean_array *pSVar2;
  Il2CppClass *__this_00;
  
  if ((bRam000000000205a0dc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2490);
    bRam000000000205a0dc = 1;
    item = (InventoryCell_o *)extraout_x1;
  }
  Bridge__ActivateBoards(__this,(MethodInfo *)item);
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    __this_00 = pIVar1[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_2490,sourceObject,false,
                         (MethodInfo *)0x0);
      pSVar2 = (__this->fields).super.usedList;
      if (pSVar2 != (System_Boolean_array *)0x0) {
        if ((int)pSVar2->max_length != 0) {
          pSVar2->m_Items[0] = true;
          return true;
        }
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Bridge$$.ctor  @ VA 0xE28298 (file offset 0xE24298)
// il2cpp signature: void Bridge___ctor (Bridge_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bridge___ctor(Bridge_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a0de & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eded50);
    bRam000000000205a0de = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01eded50 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eded50,method);
  }
  (__this->fields).super.flashingIn = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Bridge.<>c$$.cctor  @ VA 0xE282F8 (file offset 0xE242F8)
// il2cpp signature: void Bridge___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bridge_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a0df & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Bridge_<>c_TypeInfo);
    bRam000000000205a0df = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_Bridge_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_Bridge_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== Bridge.<>c$$.ctor  @ VA 0xE28354 (file offset 0xE24354)
// il2cpp signature: void Bridge___c___ctor (Bridge___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Bridge_<>c___ctor(Bridge___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Bridge.<>c$$<Start>b__0_0  @ VA 0xE2835C (file offset 0xE2435C)
// il2cpp signature: bool Bridge___c___Start_b__0_0 (Bridge___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Bridge_<>c__<Start>b__0_0(Bridge___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}


