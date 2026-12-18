// Ghidra 11.4.2 decompilation of IL2CPP class DoorWithKey from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== DoorWithKey$$Start  @ VA 0xE287E4 (file offset 0xE247E4)
// il2cpp signature: void DoorWithKey__Start (DoorWithKey_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorWithKey__Start(DoorWithKey_o *__this,MethodInfo *method)

{
  bool bVar1;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  System_Boolean_array *source;
  System_Func_TSource__bool__o *predicate;
  
  if ((bRam000000000205a0e6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata(&Method_DoorWithKey_<>c_<Start>b__0_0__);
    il2cpp_codegen_initialize_runtime_metadata(&DoorWithKey_<>c_TypeInfo);
    bRam000000000205a0e6 = 1;
    method = extraout_x1;
  }
  InteractWithInventoryItem__Start((InteractWithInventoryItem_o *)__this,method);
  source = (__this->fields).super.usedList;
  if (*(int *)(_DoorWithKey_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  predicate = *(System_Func_TSource__bool__o **)(*(long *)(_DoorWithKey_<>c_TypeInfo + 0xb8) + 8);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(_DoorWithKey_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_DoorWithKey_<>c_TypeInfo + 0xb8) + 8) = predicate;
  }
  bVar1 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                     _Method_System_Linq_Enumerable_All<bool>__);
  if (bVar1) {
    DoorWithKey__Unlock(__this,method_00);
    return;
  }
  return;
}



// ===== DoorWithKey$$Unlock  @ VA 0xE28908 (file offset 0xE24908)
// il2cpp signature: void DoorWithKey__Unlock (DoorWithKey_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorWithKey__Unlock(DoorWithKey_o *__this,MethodInfo *method)

{
  undefined8 *puVar1;
  long lVar2;
  ulong uVar3;
  int *piVar4;
  Il2CppMethodPointer pIStack_28;
  
  if ((bRam000000000205a0e8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<IDoorActions>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede248);
    bRam000000000205a0e8 = 1;
  }
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
  if (pIStack_28 != (Il2CppMethodPointer)0x0) {
    lVar2 = *(long *)pIStack_28;
    uVar3 = (ulong)*(ushort *)(lVar2 + 0x12e);
    if (uVar3 != 0) {
      piVar4 = (int *)(*(long *)(lVar2 + 0xb0) + 8);
      do {
        if (*(long *)(piVar4 + -2) == _DAT_01ede248) {
          puVar1 = (undefined8 *)(lVar2 + (long)*piVar4 * 0x10 + 0x138);
          goto LAB_00e289b8;
        }
        uVar3 = uVar3 - 1;
        piVar4 = piVar4 + 4;
      } while (uVar3 != 0);
    }
    puVar1 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(pIStack_28,_DAT_01ede248,0);
LAB_00e289b8:
    (*(code *)*puVar1)(pIStack_28,puVar1[1]);
  }
  return;
}



// ===== DoorWithKey$$Operate  @ VA 0xE289D4 (file offset 0xE249D4)
// il2cpp signature: bool DoorWithKey__Operate (DoorWithKey_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool DoorWithKey__Operate(DoorWithKey_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *method_00;
  System_Boolean_array *pSVar2;
  Il2CppClass *__this_00;
  
  if ((bRam000000000205a0e7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10244);
    bRam000000000205a0e7 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar1 != (Il2CppObject *)0x0) {
    __this_00 = pIVar1[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_00,_StringLiteral_10244,sourceObject,false,
                         (MethodInfo *)0x0);
      DoorWithKey__Unlock(__this,method_00);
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



// ===== DoorWithKey$$.ctor  @ VA 0xE28A8C (file offset 0xE24A8C)
// il2cpp signature: void DoorWithKey___ctor (DoorWithKey_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorWithKey___ctor(DoorWithKey_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a0e9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eded50);
    bRam000000000205a0e9 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01eded50 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eded50,method);
  }
  (__this->fields).super.flashingIn = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== DoorWithKey.<>c$$.cctor  @ VA 0xE28AEC (file offset 0xE24AEC)
// il2cpp signature: void DoorWithKey___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorWithKey_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a0ea & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DoorWithKey_<>c_TypeInfo);
    bRam000000000205a0ea = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_DoorWithKey_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_DoorWithKey_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== DoorWithKey.<>c$$.ctor  @ VA 0xE28B48 (file offset 0xE24B48)
// il2cpp signature: void DoorWithKey___c___ctor (DoorWithKey___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorWithKey_<>c___ctor(DoorWithKey___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== DoorWithKey.<>c$$<Start>b__0_0  @ VA 0xE28B50 (file offset 0xE24B50)
// il2cpp signature: bool DoorWithKey___c___Start_b__0_0 (DoorWithKey___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool DoorWithKey_<>c__<Start>b__0_0(DoorWithKey___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}


