// Ghidra 11.4.2 decompilation of IL2CPP class TentHole from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== TentHole$$Start  @ VA 0xE2BD90 (file offset 0xE27D90)
// il2cpp signature: void TentHole__Start (TentHole_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TentHole__Start(TentHole_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  long lVar3;
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  void *pvVar4;
  void *extraout_x1_00;
  System_Boolean_array *source;
  System_Func_TSource__bool__o *predicate;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar5;
  UnityEngine_Renderer_o *pUStack_38;
  
  if ((bRam000000000205a114 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<Renderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata(&Method_TentHole_<>c_<Start>b__1_0__);
    il2cpp_codegen_initialize_runtime_metadata(&TentHole_<>c_TypeInfo);
    bRam000000000205a114 = 1;
    method = extraout_x1;
  }
  InteractWithInventoryItem__Start((InteractWithInventoryItem_o *)__this,method);
  UVar5 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffc8
                    );
  lVar3 = _TentHole_<>c_TypeInfo;
  pvVar4 = UVar5.monitor;
  source = (__this->fields).super.usedList;
  iVar1 = *(int *)(_TentHole_<>c_TypeInfo + 0xe4);
  (__this->fields).m_Renderer = pUStack_38;
  if (iVar1 == 0) {
    il2cpp_codegen_runtime_class_init(lVar3,pvVar4);
    lVar3 = _TentHole_<>c_TypeInfo;
    pvVar4 = extraout_x1_00;
  }
  predicate = *(System_Func_TSource__bool__o **)(*(long *)(lVar3 + 0xb8) + 8);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(lVar3 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(lVar3,pvVar4);
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_TentHole_<>c_TypeInfo + 0xb8) + 8) = predicate;
  }
  bVar2 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                     _Method_System_Linq_Enumerable_All<bool>__);
  if (bVar2) {
    __this_00 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 == (UnityEngine_GameObject_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
  }
  return;
}



// ===== TentHole$$Operate  @ VA 0xE2BEE8 (file offset 0xE27EE8)
// il2cpp signature: bool TentHole__Operate (TentHole_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TentHole__Operate(TentHole_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  System_Collections_IEnumerator_o *routine;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
  MethodInfo *method_00;
  void *pvVar2;
  MethodInfo_FC8078 *in_x5;
  System_Boolean_array *pSVar3;
  Il2CppClass *__this_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  
  if ((bRam000000000205a115 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b68);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8079);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13754);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3170);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8791);
    bRam000000000205a115 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    __this_01 = pIVar1[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_01 != (Il2CppClass *)0x0) {
      pvVar2 = (void *)0x0;
      AudioManager__Play((AudioManager_o *)__this_01,_StringLiteral_8079,sourceObject,false,
                         (MethodInfo *)0x0);
      routine = TentHole__CutTentHole(__this,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      pSVar3 = (__this->fields).super.usedList;
      if (pSVar3 != (System_Boolean_array *)0x0) {
        if ((int)pSVar3->max_length == 0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
        pSVar3->m_Items[0] = true;
        __this_00 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
                    il2cpp_codegen_object_new(_DAT_01ed6b68);
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                  (__this_00,_Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
        if (__this_00 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0) {
          key.monitor = _StringLiteral_8791;
          key.klass = _StringLiteral_13754;
          value.monitor = pvVar2;
          value.klass = _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
          System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                    (__this_00,key,value,in_x5);
          UnityEngine_Analytics_Analytics__CustomEvent
                    (_StringLiteral_3170,
                     (System_Collections_Generic_IDictionary_string__object__o *)__this_00,
                     (MethodInfo *)0x0);
          return true;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TentHole$$CutTentHole  @ VA 0xE2C064 (file offset 0xE28064)
// il2cpp signature: System_Collections_IEnumerator_o* TentHole__CutTentHole (TentHole_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * TentHole__CutTentHole(TentHole_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a116 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TentHole_<CutTentHole>d__3_TypeInfo);
    bRam000000000205a116 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_TentHole_<CutTentHole>d__3_TypeInfo,method)
  ;
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TentHole.<CutTentHole>d__3$$.ctor  @ VA 0xE2C0C4 (file offset 0xE280C4)
// il2cpp signature: void TentHole__CutTentHole_d__3___ctor (TentHole__CutTentHole_d__3_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TentHole_<CutTentHole>d__3___ctor
               (TentHole__CutTentHole_d__3_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TentHole$$.ctor  @ VA 0xE2C0EC (file offset 0xE280EC)
// il2cpp signature: void TentHole___ctor (TentHole_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TentHole___ctor(TentHole_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a117 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eded50);
    bRam000000000205a117 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01eded50 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eded50,method);
  }
  (__this->fields).super.flashingIn = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== TentHole.<>c$$.cctor  @ VA 0xE2C14C (file offset 0xE2814C)
// il2cpp signature: void TentHole___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TentHole_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a118 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TentHole_<>c_TypeInfo);
    bRam000000000205a118 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_TentHole_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_TentHole_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== TentHole.<>c$$.ctor  @ VA 0xE2C1A8 (file offset 0xE281A8)
// il2cpp signature: void TentHole___c___ctor (TentHole___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TentHole_<>c___ctor(TentHole___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== TentHole.<>c$$<Start>b__1_0  @ VA 0xE2C1B0 (file offset 0xE281B0)
// il2cpp signature: bool TentHole___c___Start_b__1_0 (TentHole___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TentHole_<>c__<Start>b__1_0(TentHole___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}



// ===== TentHole.<CutTentHole>d__3$$System.IDisposable.Dispose  @ VA 0xE2C1B8 (file offset 0xE281B8)
// il2cpp signature: void TentHole__CutTentHole_d__3__System_IDisposable_Dispose (TentHole__CutTentHole_d__3_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TentHole_<CutTentHole>d__3__System_IDisposable_Dispose
               (TentHole__CutTentHole_d__3_o *__this,MethodInfo *method)

{
  return;
}



// ===== TentHole.<CutTentHole>d__3$$MoveNext  @ VA 0xE2C1BC (file offset 0xE281BC)
// il2cpp signature: bool TentHole__CutTentHole_d__3__MoveNext (TentHole__CutTentHole_d__3_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TentHole_<CutTentHole>d__3__MoveNext(TentHole__CutTentHole_d__3_o *__this,MethodInfo *method)

{
  int iVar1;
  TentHole_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  UnityEngine_WaitForSeconds_o *__this_02;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a119 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a119 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    __this_02 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,method);
    UnityEngine_WaitForSeconds___ctor(__this_02,3.4,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_02;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    __this_00 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if ((__this_00 == (TentHole_o *)0x0) ||
       (__this_01 = UnityEngine_Component__get_gameObject
                              ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
       __this_01 == (UnityEngine_GameObject_o *)0x0)) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_GameObject__SetActive(__this_01,false,(MethodInfo *)0x0);
  }
  return iVar1 == 0;
}



// ===== TentHole.<CutTentHole>d__3$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE2C274 (file offset 0xE28274)
// il2cpp signature: Il2CppObject* TentHole__CutTentHole_d__3__System_Collections_Generic_IEnumerator_System_Object__get_Current (TentHole__CutTentHole_d__3_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TentHole_<CutTentHole>d__3__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TentHole__CutTentHole_d__3_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TentHole.<CutTentHole>d__3$$System.Collections.IEnumerator.Reset  @ VA 0xE2C27C (file offset 0xE2827C)
// il2cpp signature: void TentHole__CutTentHole_d__3__System_Collections_IEnumerator_Reset (TentHole__CutTentHole_d__3_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TentHole_<CutTentHole>d__3__System_Collections_IEnumerator_Reset
               (TentHole__CutTentHole_d__3_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_TentHole_<CutTentHole>d__3_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TentHole.<CutTentHole>d__3$$System.Collections.IEnumerator.get_Current  @ VA 0xE2C2B4 (file offset 0xE282B4)
// il2cpp signature: Il2CppObject* TentHole__CutTentHole_d__3__System_Collections_IEnumerator_get_Current (TentHole__CutTentHole_d__3_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TentHole_<CutTentHole>d__3__System_Collections_IEnumerator_get_Current
          (TentHole__CutTentHole_d__3_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


