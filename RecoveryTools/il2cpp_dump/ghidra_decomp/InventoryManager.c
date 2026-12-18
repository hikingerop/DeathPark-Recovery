// Ghidra 11.4.2 decompilation of IL2CPP class InventoryManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== InventoryManager$$RemoveItem  @ VA 0xE54BF8 (file offset 0xE50BF8)
// il2cpp signature: void InventoryManager__RemoveItem (InventoryManager_o* __this, InventoryCell_o* inventoryItem, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryManager__RemoveItem
               (InventoryManager_o *__this,InventoryCell_o *inventoryItem,MethodInfo *method)

{
  System_Collections_Generic_List_InventoryCell__o *__this_00;
  InventoryEventArgs_o *__this_01;
  MethodInfo_10188A8 *in_x3;
  System_EventHandler_InventoryEventArgs__o *pSVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o item;
  
  if ((bRam000000000205a39d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edee78);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<InventoryCell>_Remove__);
    bRam000000000205a39d = 1;
  }
  __this_00 = (__this->fields)._Items_k__BackingField;
  if (__this_00 != (System_Collections_Generic_List_InventoryCell__o *)0x0) {
    item.monitor = _Method_System_Collections_Generic_List<InventoryCell>_Remove__;
    item.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)inventoryItem;
    System_Collections_Generic_List<__Il2CppFullySharedGenericType>__Remove
              ((System_Collections_Generic_List_T__o *)__this_00,item,in_x3);
    pSVar1 = (__this->fields).ItemRemoved;
    if (pSVar1 != (System_EventHandler_InventoryEventArgs__o *)0x0) {
      __this_01 = (InventoryEventArgs_o *)il2cpp_codegen_object_new(_DAT_01edee78);
      InventoryEventArgs___ctor(__this_01,inventoryItem,(MethodInfo *)0x0);
                    /* WARNING: Could not recover jumptable at 0x00e54c94. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (*(code *)(pSVar1->fields).super.super.invoke_impl)
                ((pSVar1->fields).super.super.method_code,inventoryItem,__this_01,
                 (pSVar1->fields).super.super.method);
      return;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== InventoryManager$$AddItem  @ VA 0xE56588 (file offset 0xE52588)
// il2cpp signature: void InventoryManager__AddItem (InventoryManager_o* __this, InventoryCell_o* inventoryItem, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryManager__AddItem
               (InventoryManager_o *__this,InventoryCell_o *inventoryItem,MethodInfo *method)

{
  System_Collections_Generic_List_InventoryCell__o *pSVar1;
  InventoryEventArgs_o *__this_00;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_01;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  System_EventHandler_InventoryEventArgs__o *pSVar2;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  
  if ((bRam000000000205a39c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b68);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edee78);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<InventoryCell>_Add__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8717);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13754);
    bRam000000000205a39c = 1;
  }
  pSVar1 = (__this->fields)._Items_k__BackingField;
  if (pSVar1 != (System_Collections_Generic_List_InventoryCell__o *)0x0) {
    func_0x00e271f8(pSVar1,inventoryItem,
                    _Method_System_Collections_Generic_List<InventoryCell>_Add__);
    pSVar2 = (__this->fields).ItemAdded;
    if (pSVar2 != (System_EventHandler_InventoryEventArgs__o *)0x0) {
      __this_00 = (InventoryEventArgs_o *)il2cpp_codegen_object_new(_DAT_01edee78);
      InventoryEventArgs___ctor(__this_00,inventoryItem,(MethodInfo *)0x0);
      (*(code *)(pSVar2->fields).super.super.invoke_impl)
                ((pSVar2->fields).super.super.method_code,inventoryItem,__this_00,
                 (pSVar2->fields).super.super.method);
    }
    __this_01 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
                il2cpp_codegen_object_new(_DAT_01ed6b68);
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
              (__this_01,_Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    if ((inventoryItem != (InventoryCell_o *)0x0) &&
       (__this_01 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0)) {
      key.monitor = (inventoryItem->fields).name;
      key.klass = _StringLiteral_13754;
      value.monitor = in_x4;
      value.klass = _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                (__this_01,key,value,in_x5);
      UnityEngine_Analytics_Analytics__CustomEvent
                (_StringLiteral_8717,
                 (System_Collections_Generic_IDictionary_string__object__o *)__this_01,
                 (MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== InventoryManager$$Clear  @ VA 0xE60040 (file offset 0xE5C040)
// il2cpp signature: void InventoryManager__Clear (InventoryManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryManager__Clear(InventoryManager_o *__this,MethodInfo *method)

{
  System_Collections_Generic_List_InventoryCell__o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *in_x2;
  long lVar1;
  EventManager_o *__this_01;
  
  if ((bRam000000000205a39e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<InventoryCell>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8fc0);
    bRam000000000205a39e = 1;
    method = extraout_x1;
  }
  __this_00 = (System_Collections_Generic_List_InventoryCell__o *)
              il2cpp_codegen_object_new(_DAT_01ed8fc0,method);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_List_T__o *)__this_00,
             _Method_System_Collections_Generic_List<InventoryCell>__ctor__);
  lVar1 = _DAT_01edd5a0;
  (__this->fields)._Items_k__BackingField = __this_00;
  if (*(int *)(lVar1 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if ((lVar1 != 0) && (__this_01 != (EventManager_o *)0x0)) {
    EventManager__SendEvent(__this_01,*(System_String_o **)(lVar1 + 0xc0),in_x2);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== InventoryManager$$get_Items  @ VA 0xE68B08 (file offset 0xE64B08)
// il2cpp signature: System_Collections_Generic_List_InventoryCell__o* InventoryManager__get_Items (InventoryManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_List_InventoryCell__o *
InventoryManager__get_Items(InventoryManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._Items_k__BackingField;
}



// ===== InventoryManager$$set_Items  @ VA 0xE68B10 (file offset 0xE64B10)
// il2cpp signature: void InventoryManager__set_Items (InventoryManager_o* __this, System_Collections_Generic_List_InventoryCell__o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryManager__set_Items
               (InventoryManager_o *__this,System_Collections_Generic_List_InventoryCell__o *value,
               MethodInfo *method)

{
  (__this->fields)._Items_k__BackingField = value;
  return;
}



// ===== InventoryManager$$add_ItemAdded  @ VA 0xE68B18 (file offset 0xE64B18)
// il2cpp signature: void InventoryManager__add_ItemAdded (InventoryManager_o* __this, System_EventHandler_InventoryEventArgs__o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryManager__add_ItemAdded
               (InventoryManager_o *__this,System_EventHandler_InventoryEventArgs__o *value,
               MethodInfo *method)

{
  undefined8 uVar1;
  bool bVar2;
  System_Delegate_o *pSVar3;
  long lVar4;
  System_EventHandler_InventoryEventArgs__o *pSVar5;
  System_EventHandler_InventoryEventArgs__o **ppSVar6;
  System_EventHandler_InventoryEventArgs__o *a;
  
  if ((bRam000000000205a398 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed72a8);
    bRam000000000205a398 = 1;
  }
  ppSVar6 = &(__this->fields).ItemAdded;
  a = *ppSVar6;
  do {
    pSVar3 = System_Delegate__Combine
                       ((System_Delegate_o *)a,(System_Delegate_o *)value,(MethodInfo *)0x0);
    uVar1 = _DAT_01ed72a8;
    if (pSVar3 == (System_Delegate_o *)0x0) {
      lVar4 = 0;
    }
    else {
      lVar4 = il2cpp_codegen_isinst(pSVar3,_DAT_01ed72a8);
      if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_invalid_cast_exception(pSVar3,uVar1);
      }
    }
    pSVar5 = (System_EventHandler_InventoryEventArgs__o *)
             il2cpp_Interlocked_CompareExchange(ppSVar6,lVar4,a);
    bVar2 = pSVar5 != a;
    a = pSVar5;
  } while (bVar2);
  return;
}



// ===== InventoryManager$$remove_ItemAdded  @ VA 0xE68BC8 (file offset 0xE64BC8)
// il2cpp signature: void InventoryManager__remove_ItemAdded (InventoryManager_o* __this, System_EventHandler_InventoryEventArgs__o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryManager__remove_ItemAdded
               (InventoryManager_o *__this,System_EventHandler_InventoryEventArgs__o *value,
               MethodInfo *method)

{
  undefined8 uVar1;
  bool bVar2;
  System_Delegate_o *pSVar3;
  long lVar4;
  System_EventHandler_InventoryEventArgs__o *pSVar5;
  System_EventHandler_InventoryEventArgs__o **ppSVar6;
  System_EventHandler_InventoryEventArgs__o *source;
  
  if ((bRam000000000205a399 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed72a8);
    bRam000000000205a399 = 1;
  }
  ppSVar6 = &(__this->fields).ItemAdded;
  source = *ppSVar6;
  do {
    pSVar3 = System_Delegate__Remove
                       ((System_Delegate_o *)source,(System_Delegate_o *)value,(MethodInfo *)0x0);
    uVar1 = _DAT_01ed72a8;
    if (pSVar3 == (System_Delegate_o *)0x0) {
      lVar4 = 0;
    }
    else {
      lVar4 = il2cpp_codegen_isinst(pSVar3,_DAT_01ed72a8);
      if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_invalid_cast_exception(pSVar3,uVar1);
      }
    }
    pSVar5 = (System_EventHandler_InventoryEventArgs__o *)
             il2cpp_Interlocked_CompareExchange(ppSVar6,lVar4,source);
    bVar2 = pSVar5 != source;
    source = pSVar5;
  } while (bVar2);
  return;
}



// ===== InventoryManager$$add_ItemRemoved  @ VA 0xE68C78 (file offset 0xE64C78)
// il2cpp signature: void InventoryManager__add_ItemRemoved (InventoryManager_o* __this, System_EventHandler_InventoryEventArgs__o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryManager__add_ItemRemoved
               (InventoryManager_o *__this,System_EventHandler_InventoryEventArgs__o *value,
               MethodInfo *method)

{
  undefined8 uVar1;
  bool bVar2;
  System_Delegate_o *pSVar3;
  long lVar4;
  System_EventHandler_InventoryEventArgs__o *pSVar5;
  System_EventHandler_InventoryEventArgs__o **ppSVar6;
  System_EventHandler_InventoryEventArgs__o *a;
  
  if ((bRam000000000205a39a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed72a8);
    bRam000000000205a39a = 1;
  }
  ppSVar6 = &(__this->fields).ItemRemoved;
  a = *ppSVar6;
  do {
    pSVar3 = System_Delegate__Combine
                       ((System_Delegate_o *)a,(System_Delegate_o *)value,(MethodInfo *)0x0);
    uVar1 = _DAT_01ed72a8;
    if (pSVar3 == (System_Delegate_o *)0x0) {
      lVar4 = 0;
    }
    else {
      lVar4 = il2cpp_codegen_isinst(pSVar3,_DAT_01ed72a8);
      if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_invalid_cast_exception(pSVar3,uVar1);
      }
    }
    pSVar5 = (System_EventHandler_InventoryEventArgs__o *)
             il2cpp_Interlocked_CompareExchange(ppSVar6,lVar4,a);
    bVar2 = pSVar5 != a;
    a = pSVar5;
  } while (bVar2);
  return;
}



// ===== InventoryManager$$remove_ItemRemoved  @ VA 0xE68D28 (file offset 0xE64D28)
// il2cpp signature: void InventoryManager__remove_ItemRemoved (InventoryManager_o* __this, System_EventHandler_InventoryEventArgs__o* value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryManager__remove_ItemRemoved
               (InventoryManager_o *__this,System_EventHandler_InventoryEventArgs__o *value,
               MethodInfo *method)

{
  undefined8 uVar1;
  bool bVar2;
  System_Delegate_o *pSVar3;
  long lVar4;
  System_EventHandler_InventoryEventArgs__o *pSVar5;
  System_EventHandler_InventoryEventArgs__o **ppSVar6;
  System_EventHandler_InventoryEventArgs__o *source;
  
  if ((bRam000000000205a39b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed72a8);
    bRam000000000205a39b = 1;
  }
  ppSVar6 = &(__this->fields).ItemRemoved;
  source = *ppSVar6;
  do {
    pSVar3 = System_Delegate__Remove
                       ((System_Delegate_o *)source,(System_Delegate_o *)value,(MethodInfo *)0x0);
    uVar1 = _DAT_01ed72a8;
    if (pSVar3 == (System_Delegate_o *)0x0) {
      lVar4 = 0;
    }
    else {
      lVar4 = il2cpp_codegen_isinst(pSVar3,_DAT_01ed72a8);
      if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_invalid_cast_exception(pSVar3,uVar1);
      }
    }
    pSVar5 = (System_EventHandler_InventoryEventArgs__o *)
             il2cpp_Interlocked_CompareExchange(ppSVar6,lVar4,source);
    bVar2 = pSVar5 != source;
    source = pSVar5;
  } while (bVar2);
  return;
}



// ===== InventoryManager$$LoadProgress  @ VA 0xE68DD8 (file offset 0xE64DD8)
// il2cpp signature: void InventoryManager__LoadProgress (InventoryManager_o* __this, System_Collections_Generic_List_string__o* items, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryManager__LoadProgress
               (InventoryManager_o *__this,System_Collections_Generic_List_string__o *items,
               MethodInfo *method)

{
  undefined4 uVar1;
  ushort uVar2;
  Il2CppClass *item;
  bool bVar3;
  System_Collections_Generic_List_InventoryCell__o *pSVar4;
  Il2CppObject *__this_00;
  long lVar5;
  long lVar6;
  undefined8 uVar7;
  System_Func_TSource__bool__o *predicate;
  InventoryCell_o *__this_01;
  MethodInfo *pMVar8;
  long lVar9;
  EventManager_o *__this_02;
  ItemData_array *source;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar10;
  System_Collections_Generic_List_T__o *pSStack_98;
  System_Collections_Generic_List_T__c *pSStack_90;
  Il2CppType *pIStack_88;
  System_Collections_Generic_List_T__o *pSStack_80;
  System_Collections_Generic_List_T__c *pSStack_78;
  Il2CppType *pIStack_70;
  Il2CppClass *pIStack_68;
  
  if ((bRam000000000205a39f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Single<ItemData>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<string>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ad0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edee70);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<InventoryCell>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_GetEnumerator__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<InventoryCell>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8fc0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_InventoryManager_<>c__DisplayClass14_0_<LoadProgress>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&InventoryManager_<>c__DisplayClass14_0_TypeInfo);
    bRam000000000205a39f = 1;
  }
  pSStack_80 = (System_Collections_Generic_List_T__o *)0x0;
  pSStack_78 = (System_Collections_Generic_List_T__c *)0x0;
  pIStack_70 = (Il2CppType *)0x0;
  pSVar4 = (System_Collections_Generic_List_InventoryCell__o *)
           il2cpp_codegen_object_new(_DAT_01ed8fc0);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_List_T__o *)pSVar4,
             _Method_System_Collections_Generic_List<InventoryCell>__ctor__);
  (__this->fields)._Items_k__BackingField = pSVar4;
  if (items != (System_Collections_Generic_List_string__o *)0x0) {
    pMVar8 = _Method_System_Collections_Generic_List<string>_GetEnumerator__;
    System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
              ((System_Collections_Generic_List_Enumerator_T__o *)
               &Method_System_Collections_Generic_List<string>_GetEnumerator__,
               (System_Collections_Generic_List_T__o *)items,(MethodInfo_1017A40 *)&pSStack_98);
    pIStack_70 = pIStack_88;
    pSStack_78 = pSStack_90;
    pSStack_80 = pSStack_98;
    pSStack_98 = (System_Collections_Generic_List_T__o *)0x0;
    pSStack_90 = (System_Collections_Generic_List_T__c *)&stack0xffffffffffffff80;
    while (bVar3 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                             ((System_Collections_Generic_List_Enumerator_T__o *)
                              &stack0xffffffffffffff80,
                              _Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__)
          , bVar3) {
      __this_00 = (Il2CppObject *)
                  il2cpp_codegen_object_new(_InventoryManager_<>c__DisplayClass14_0_TypeInfo);
      System_Object___ctor(__this_00,(MethodInfo *)0x0);
      lVar9 = _Method_System_Collections_Generic_List_Enumerator<string>_get_Current__;
      lVar5 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<string>_get_Current__ +
                       0x20);
      uVar2 = *(ushort *)(lVar5 + 0x135);
      lVar6 = lVar5;
      if ((uVar2 & 1) == 0) {
        lVar6 = func_0x00d58bd8();
        lVar5 = *(long *)(lVar9 + 0x20);
        uVar2 = *(ushort *)(lVar5 + 0x135);
      }
      uVar1 = *(undefined4 *)(*(long *)(*(long *)(lVar6 + 0xc0) + 0x10) + 0xfc);
      if ((uVar2 & 1) == 0) {
        lVar5 = func_0x00d58bd8();
      }
      uVar7 = il2cpp_codegen_get_instance_field_address
                        (&stack0xffffffffffffff80,
                         *(long *)(*(long *)(*(long *)(lVar5 + 0xc0) + 8) + 0x80) + 0x60);
      func_0x01d1c5e0(&stack0xffffffffffffff98,uVar7,uVar1);
      uVar7 = _DAT_01ed7ad0;
      if (__this_00 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      __this_00[1].klass = pIStack_68;
      source = (__this->fields).allInventory;
      predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(uVar7);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      pMVar8 = (MethodInfo *)&stack0xffffffffffffff98;
      UVar10 = System_Linq_Enumerable__Single<__Il2CppFullySharedGenericType>
                         ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                          (MethodInfo_F1E490 *)pMVar8);
      item = pIStack_68;
      pSVar4 = (__this->fields)._Items_k__BackingField;
      __this_01 = (InventoryCell_o *)il2cpp_codegen_object_new(_DAT_01edee70,UVar10.monitor);
      InventoryCell___ctor(__this_01,(ItemData_o *)item,pMVar8);
      if (pSVar4 == (System_Collections_Generic_List_InventoryCell__o *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      pMVar8 = _Method_System_Collections_Generic_List<InventoryCell>_Add__;
      func_0x00e271f8(pSVar4,__this_01);
    }
    System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
              ((System_Collections_Generic_List_Enumerator_T__o *)&stack0xffffffffffffff80,
               _Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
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
    __this_02 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    lVar9 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
    if ((lVar9 != 0) && (__this_02 != (EventManager_o *)0x0)) {
      EventManager__SendEvent(__this_02,*(System_String_o **)(lVar9 + 0xc0),pMVar8);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== InventoryManager.<>c__DisplayClass14_0$$.ctor  @ VA 0xE691B4 (file offset 0xE651B4)
// il2cpp signature: void InventoryManager___c__DisplayClass14_0___ctor (InventoryManager___c__DisplayClass14_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryManager_<>c__DisplayClass14_0___ctor
               (InventoryManager___c__DisplayClass14_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== InventoryManager$$.ctor  @ VA 0xE691BC (file offset 0xE651BC)
// il2cpp signature: void InventoryManager___ctor (InventoryManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryManager___ctor(InventoryManager_o *__this,MethodInfo *method)

{
  System_Collections_Generic_List_InventoryCell__o *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a3a0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<InventoryCell>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8fc0);
    bRam000000000205a3a0 = 1;
    method = extraout_x1;
  }
  __this_00 = (System_Collections_Generic_List_InventoryCell__o *)
              il2cpp_codegen_object_new(_DAT_01ed8fc0,method);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_List_T__o *)__this_00,
             _Method_System_Collections_Generic_List<InventoryCell>__ctor__);
  (__this->fields)._Items_k__BackingField = __this_00;
  UnityEngine_ScriptableObject___ctor((UnityEngine_ScriptableObject_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== InventoryManager.<>c__DisplayClass14_0$$<LoadProgress>b__0  @ VA 0xE69238 (file offset 0xE65238)
// il2cpp signature: bool InventoryManager___c__DisplayClass14_0___LoadProgress_b__0 (InventoryManager___c__DisplayClass14_0_o* __this, ItemData_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool InventoryManager_<>c__DisplayClass14_0__<LoadProgress>b__0
               (InventoryManager___c__DisplayClass14_0_o *__this,ItemData_o *x,MethodInfo *method)

{
  bool bVar1;
  
  if (x != (ItemData_o *)0x0) {
    bVar1 = System_String__op_Equality((x->fields).name,(__this->fields).item,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


