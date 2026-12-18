// Ghidra 11.4.2 decompilation of IL2CPP class EventManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EventManager$$SendEvent  @ VA 0xE53D18 (file offset 0xE4FD18)
// il2cpp signature: void EventManager__SendEvent (EventManager_o* __this, System_String_o* eventName, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EventManager__SendEvent(EventManager_o *__this,System_String_o *eventName,MethodInfo *method)

{
  bool bVar1;
  System_Collections_Generic_Dictionary_string__Action__o *__this_00;
  MethodInfo_FCC60C *in_x4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  long lStack_28;
  
  if ((bRam000000000205a340 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_Action>_TryGetValue__);
    bRam000000000205a340 = 1;
  }
  __this_00 = (__this->fields).eventDictionary;
  lStack_28 = 0;
  if (__this_00 != (System_Collections_Generic_Dictionary_string__Action__o *)0x0) {
    key.monitor = &lStack_28;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)eventName;
    bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__TryGetValue
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key,
                       _Method_System_Collections_Generic_Dictionary<string,_Action>_TryGetValue__,
                       in_x4);
    if ((bVar1) && (lStack_28 != 0)) {
      (**(code **)(lStack_28 + 0x18))
                (*(undefined8 *)(lStack_28 + 0x40),*(undefined8 *)(lStack_28 + 0x28));
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EventManager$$StartListening  @ VA 0xE54544 (file offset 0xE50544)
// il2cpp signature: void EventManager__StartListening (EventManager_o* __this, System_String_o* eventName, System_Action_o* listener, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EventManager__StartListening
               (EventManager_o *__this,System_String_o *eventName,System_Action_o *listener,
               MethodInfo *method)

{
  bool bVar1;
  System_Collections_Generic_Dictionary_string__Action__o *pSVar2;
  System_Delegate_o *pSVar3;
  MethodInfo_FCC60C *in_x4;
  MethodInfo_FC8078 *in_x5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value_00;
  System_Delegate_o *pSStack_38;
  
  if ((bRam000000000205a33e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_Action>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_Action>_TryGetValue__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_Action>_set_Item__);
    bRam000000000205a33e = 1;
  }
  pSVar2 = (__this->fields).eventDictionary;
  pSStack_38 = (System_Delegate_o *)0x0;
  if (pSVar2 != (System_Collections_Generic_Dictionary_string__Action__o *)0x0) {
    key.monitor = &pSStack_38;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)eventName;
    bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__TryGetValue
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key,
                       _Method_System_Collections_Generic_Dictionary<string,_Action>_TryGetValue__,
                       in_x4);
    pSVar3 = System_Delegate__Combine(pSStack_38,(System_Delegate_o *)listener,(MethodInfo *)0x0);
    if (bVar1) {
      if ((pSVar3 != (System_Delegate_o *)0x0) && (pSVar3->klass != _DAT_01edb680)) {
LAB_00e54670:
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_invalid_cast_exception(pSVar3);
      }
      pSVar2 = (__this->fields).eventDictionary;
      pSStack_38 = pSVar3;
      if (pSVar2 != (System_Collections_Generic_Dictionary_string__Action__o *)0x0) {
        key_00.monitor = pSVar3;
        key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)eventName;
        value.monitor = in_x4;
        value.klass = _Method_System_Collections_Generic_Dictionary<string,_Action>_set_Item__;
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__set_Item
                  ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key_00,value,
                   (MethodInfo_FC7F20 *)in_x5);
        return;
      }
    }
    else {
      if ((pSVar3 != (System_Delegate_o *)0x0) && (pSVar3->klass != _DAT_01edb680))
      goto LAB_00e54670;
      pSVar2 = (__this->fields).eventDictionary;
      pSStack_38 = pSVar3;
      if (pSVar2 != (System_Collections_Generic_Dictionary_string__Action__o *)0x0) {
        key_01.monitor = pSVar3;
        key_01.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)eventName;
        value_00.monitor = in_x4;
        value_00.klass = _Method_System_Collections_Generic_Dictionary<string,_Action>_Add__;
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                  ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key_01,value_00,
                   in_x5);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EventManager$$StopListening  @ VA 0xE56074 (file offset 0xE52074)
// il2cpp signature: void EventManager__StopListening (EventManager_o* __this, System_String_o* eventName, System_Action_o* listener, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EventManager__StopListening
               (EventManager_o *__this,System_String_o *eventName,System_Action_o *listener,
               MethodInfo *method)

{
  bool bVar1;
  System_Collections_Generic_Dictionary_string__Action__o *pSVar2;
  System_Delegate_o *pSVar3;
  MethodInfo_FCC60C *in_x4;
  MethodInfo_FC7F20 *in_x5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  System_Delegate_o *pSStack_28;
  
  if ((bRam000000000205a33f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_Action>_TryGetValue__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_Action>_set_Item__);
    bRam000000000205a33f = 1;
  }
  pSVar2 = (__this->fields).eventDictionary;
  pSStack_28 = (System_Delegate_o *)0x0;
  if (pSVar2 != (System_Collections_Generic_Dictionary_string__Action__o *)0x0) {
    key.monitor = &pSStack_28;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)eventName;
    bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__TryGetValue
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key,
                       _Method_System_Collections_Generic_Dictionary<string,_Action>_TryGetValue__,
                       in_x4);
    if (bVar1) {
      pSVar3 = System_Delegate__Remove(pSStack_28,(System_Delegate_o *)listener,(MethodInfo *)0x0);
      if (pSVar3 != (System_Delegate_o *)0x0) {
        if (pSVar3->klass != _DAT_01edb680) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_invalid_cast_exception(pSVar3);
        }
      }
      pSVar2 = (__this->fields).eventDictionary;
      pSStack_28 = pSVar3;
      if (pSVar2 == (System_Collections_Generic_Dictionary_string__Action__o *)0x0)
      goto LAB_00e5614c;
      key_00.monitor = pSVar3;
      key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)eventName;
      value.monitor = in_x4;
      value.klass = _Method_System_Collections_Generic_Dictionary<string,_Action>_set_Item__;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__set_Item
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key_00,value,in_x5)
      ;
    }
    return;
  }
LAB_00e5614c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EventManager$$get_Instance  @ VA 0xE5FDAC (file offset 0xE5BDAC)
// il2cpp signature: EventManager_o* EventManager__get_Instance (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

EventManager_o * EventManager__get_Instance(MethodInfo *method)

{
  if ((bRam000000000205a33c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    bRam000000000205a33c = 1;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  return (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
}



// ===== EventManager$$.ctor  @ VA 0xE5FE04 (file offset 0xE5BE04)
// il2cpp signature: void EventManager___ctor (EventManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EventManager___ctor(EventManager_o *__this,MethodInfo *method)

{
  MethodInfo *method_00;
  
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  EventManager__Init(__this,method_00);
  return;
}



// ===== EventManager$$Init  @ VA 0xE5FE20 (file offset 0xE5BE20)
// il2cpp signature: void EventManager__Init (EventManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EventManager__Init(EventManager_o *__this,MethodInfo *method)

{
  System_Collections_Generic_Dictionary_string__Action__o *__this_00;
  System_Collections_Generic_Dictionary_string__List_Delegate___o *__this_01;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a33d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_Action>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_List<Delegate>>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6a50);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6a80);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15777);
    bRam000000000205a33d = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_15777,(MethodInfo *)0x0);
  if ((__this->fields).eventDictionary ==
      (System_Collections_Generic_Dictionary_string__Action__o *)0x0) {
    __this_00 = (System_Collections_Generic_Dictionary_string__Action__o *)
                il2cpp_codegen_object_new(_DAT_01ed6a80);
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,
               _Method_System_Collections_Generic_Dictionary<string,_Action>__ctor__);
    (__this->fields).eventDictionary = __this_00;
  }
  if ((__this->fields).eventDictionaryWithParam ==
      (System_Collections_Generic_Dictionary_string__List_Delegate___o *)0x0) {
    __this_01 = (System_Collections_Generic_Dictionary_string__List_Delegate___o *)
                il2cpp_codegen_object_new(_DAT_01ed6a50);
    System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
              ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_01,
               _Method_System_Collections_Generic_Dictionary<string,_List<Delegate>>__ctor__);
    (__this->fields).eventDictionaryWithParam = __this_01;
  }
  return;
}



// ===== EventManager$$.cctor  @ VA 0xE5FF20 (file offset 0xE5BF20)
// il2cpp signature: void EventManager___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EventManager___cctor(MethodInfo *method)

{
  EventManager_o *__this;
  MethodInfo *method_00;
  
  if ((bRam000000000205a341 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    bRam000000000205a341 = 1;
  }
  __this = (EventManager_o *)il2cpp_codegen_object_new(_DAT_01edd5a0);
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  EventManager__Init(__this,method_00);
  **(undefined8 **)(_DAT_01edd5a0 + 0xb8) = __this;
  return;
}



// ===== EventManager$$SendEvent<__Il2CppFullySharedGenericType>  @ VA 0xF25B98 (file offset 0xF21B98)
// il2cpp signature: void EventManager__SendEvent___Il2CppFullySharedGenericType_ (EventManager_o* __this, System_String_o* eventName, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam, const MethodInfo_F25B98* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EventManager__SendEvent<__Il2CppFullySharedGenericType>
               (EventManager_o *__this,System_String_o *eventName,
               Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam,
               MethodInfo_F25B98 *method)

{
  _union_90116 _Var1;
  undefined4 uVar2;
  ushort uVar3;
  long lVar4;
  void *pvVar5;
  bool bVar6;
  System_Collections_Generic_Dictionary_string__List_Delegate___o *__this_00;
  long lVar7;
  long lVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  _union_90116 _Var11;
  void *pvVar12;
  long lVar13;
  ulong uVar14;
  undefined8 *puVar15;
  long *plVar16;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  System_Collections_Generic_List_T__o *pSStack_c0;
  undefined1 auStack_b8 [24];
  undefined1 auStack_a0 [48];
  void *pvStack_70;
  long lStack_68;
  
  pvVar12 = eventParam.monitor;
  _Var11 = (_union_90116)eventParam.klass;
  lVar4 = tpidr_el0;
  lStack_68 = *(long *)(lVar4 + 0x28);
  lVar13 = *(long *)((long)pvVar12 + 0x38);
  auStack_a0._40_8_ = _Var11;
  if (lVar13 == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_List<Delegate>>_TryGetValue__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Delegate>_Dispose__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Delegate>_MoveNext__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List_Enumerator<Delegate>_get_Current__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Delegate>_GetEnumerator__);
    lVar13 = *(long *)((long)pvVar12 + 0x38);
    if (lVar13 == 0) {
      func_0x00d58c34(pvVar12);
      lVar13 = *(long *)((long)pvVar12 + 0x38);
    }
  }
  uVar14 = (ulong)*(uint *)(*(long *)(lVar13 + 8) + 0xfc);
  puVar15 = (undefined8 *)((long)&pSStack_c0 - (uVar14 + 0xf & 0x1fffffff0));
  __this_00 = (__this->fields).eventDictionaryWithParam;
  auStack_a0._32_8_ = (Il2CppRGCTXData *)0x0;
  auStack_a0._0_8_ = (System_Collections_Generic_List_T__o *)0x0;
  auStack_a0._8_8_ = (System_Collections_Generic_List_T__c *)0x0;
  auStack_a0._16_8_ = (Il2CppType *)0x0;
  if (__this_00 == (System_Collections_Generic_Dictionary_string__List_Delegate___o *)0x0) {
LAB_00f25e3c:
    if (*(long *)(lVar4 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
  else {
    key.monitor = auStack_a0 + 0x20;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)eventName;
    bVar6 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__TryGetValue
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key,
                       _Method_System_Collections_Generic_Dictionary<string,_List<Delegate>>_TryGetValue__
                       ,(MethodInfo_FCC60C *)method);
    if (bVar6) {
      if ((Il2CppRGCTXData *)auStack_a0._32_8_ == (Il2CppRGCTXData *)0x0) goto LAB_00f25e3c;
      System_Collections_Generic_List<__Il2CppFullySharedGenericType>__GetEnumerator
                ((System_Collections_Generic_List_Enumerator_T__o *)
                 &Method_System_Collections_Generic_List<Delegate>_GetEnumerator__,
                 (System_Collections_Generic_List_T__o *)auStack_a0._32_8_,
                 (MethodInfo_1017A40 *)auStack_b8);
      auStack_a0._8_8_ = auStack_b8._8_8_;
      auStack_a0._0_8_ = auStack_b8._0_8_;
      auStack_a0._16_8_ = auStack_b8._16_8_;
      auStack_b8._0_8_ = (System_Collections_Generic_List_T__o *)0x0;
      auStack_b8._8_8_ = (System_Collections_Generic_List_T__c *)auStack_a0;
      while (bVar6 = System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__MoveNext
                               ((System_Collections_Generic_List_Enumerator_T__o *)auStack_a0,
                                _Method_System_Collections_Generic_List_Enumerator<Delegate>_MoveNext__
                               ),
            lVar13 = _Method_System_Collections_Generic_List_Enumerator<Delegate>_get_Current__,
            bVar6) {
        lVar7 = *(long *)(_Method_System_Collections_Generic_List_Enumerator<Delegate>_get_Current__
                         + 0x20);
        uVar3 = *(ushort *)(lVar7 + 0x135);
        lVar8 = lVar7;
        if ((uVar3 & 1) == 0) {
          lVar8 = func_0x00d58bd8();
          lVar7 = *(long *)(lVar13 + 0x20);
          uVar3 = *(ushort *)(lVar7 + 0x135);
        }
        uVar2 = *(undefined4 *)(*(long *)(*(long *)(lVar8 + 0xc0) + 0x10) + 0xfc);
        if ((uVar3 & 1) == 0) {
          lVar7 = func_0x00d58bd8();
        }
        uVar9 = il2cpp_codegen_get_instance_field_address
                          (auStack_a0,
                           *(long *)(*(long *)(*(long *)(lVar7 + 0xc0) + 8) + 0x80) + 0x60);
        func_0x01d1c5e0(&pvStack_70,uVar9,uVar2);
        pvVar5 = pvStack_70;
        plVar16 = *(long **)((long)pvVar12 + 0x38);
        _Var1 = _Var11;
        if (-1 < *(int *)(plVar16[1] + 0x28)) {
          _Var1.genericMethod = auStack_a0 + 0x28;
        }
        func_0x01d1c5e0(puVar15,_Var1.genericMethod,uVar14);
        lVar13 = *plVar16;
        if ((*(ushort *)(lVar13 + 0x135) & 1) == 0) {
          lVar13 = func_0x00d58bd8(lVar13);
        }
        lVar13 = il2cpp_codegen_isinst(pvVar5,lVar13);
        if (lVar13 == 0) {
          if (*(long *)(lVar4 + 0x28) == lStack_68) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_null_reference_exception();
          }
          goto LAB_00f25ecc;
        }
        lVar13 = **(long **)((long)pvVar12 + 0x38);
        if ((*(ushort *)(lVar13 + 0x135) & 1) == 0) {
          lVar13 = func_0x00d58bd8(lVar13);
        }
        lVar13 = il2cpp_codegen_isinst(pvVar5,lVar13);
        puVar10 = puVar15;
        if (-1 < *(int *)(*(long *)(*(long *)((long)pvVar12 + 0x38) + 8) + 0x28)) {
          puVar10 = (undefined8 *)*puVar15;
        }
        (**(code **)(lVar13 + 0x18))
                  (*(undefined8 *)(lVar13 + 0x40),puVar10,*(undefined8 *)(lVar13 + 0x28));
      }
      System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>__Dispose
                ((System_Collections_Generic_List_Enumerator_T__o *)auStack_a0,
                 _Method_System_Collections_Generic_List_Enumerator<Delegate>_Dispose__);
    }
    if (*(long *)(lVar4 + 0x28) == lStack_68) {
      return;
    }
  }
LAB_00f25ecc:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== EventManager$$StartListening<__Il2CppFullySharedGenericType>  @ VA 0xF25ED4 (file offset 0xF21ED4)
// il2cpp signature: void EventManager__StartListening___Il2CppFullySharedGenericType_ (EventManager_o* __this, System_String_o* eventName, System_Action_T__o* listener, const MethodInfo_F25ED4* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EventManager__StartListening<__Il2CppFullySharedGenericType>
               (EventManager_o *__this,System_String_o *eventName,System_Action_T__o *listener,
               MethodInfo_F25ED4 *method)

{
  bool bVar1;
  System_Collections_Generic_Dictionary_string__List_Delegate___o *pSVar2;
  System_Collections_Generic_List_T__o *__this_00;
  MethodInfo_FCC60C *in_x4;
  MethodInfo_FC8078 *in_x5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  System_Collections_Generic_List_T__o *pSStack_28;
  
  if ((bRam000000000205ace9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_List<Delegate>>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_List<Delegate>>_TryGetValue__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Delegate>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Delegate>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8db8);
    bRam000000000205ace9 = 1;
  }
  pSVar2 = (__this->fields).eventDictionaryWithParam;
  pSStack_28 = (System_Collections_Generic_List_T__o *)0x0;
  if (pSVar2 != (System_Collections_Generic_Dictionary_string__List_Delegate___o *)0x0) {
    key.monitor = &pSStack_28;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)eventName;
    bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__TryGetValue
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key,
                       _Method_System_Collections_Generic_Dictionary<string,_List<Delegate>>_TryGetValue__
                       ,in_x4);
    if (!bVar1) {
      __this_00 = (System_Collections_Generic_List_T__o *)il2cpp_codegen_object_new(_DAT_01ed8db8);
      System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
                (__this_00,_Method_System_Collections_Generic_List<Delegate>__ctor__);
      pSVar2 = (__this->fields).eventDictionaryWithParam;
      pSStack_28 = __this_00;
      if (pSVar2 == (System_Collections_Generic_Dictionary_string__List_Delegate___o *)0x0)
      goto LAB_00f25fd8;
      key_00.monitor = __this_00;
      key_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)eventName;
      value.monitor = in_x4;
      value.klass = _Method_System_Collections_Generic_Dictionary<string,_List<Delegate>>_Add__;
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                ((System_Collections_Generic_Dictionary_TKey__TValue__o *)pSVar2,key_00,value,in_x5)
      ;
    }
    if (pSStack_28 != (System_Collections_Generic_List_T__o *)0x0) {
      func_0x00e271f8(pSStack_28,listener,_Method_System_Collections_Generic_List<Delegate>_Add__);
      return;
    }
  }
LAB_00f25fd8:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EventManager$$StopListening<__Il2CppFullySharedGenericType>  @ VA 0xF25FDC (file offset 0xF21FDC)
// il2cpp signature: void EventManager__StopListening___Il2CppFullySharedGenericType_ (EventManager_o* __this, System_String_o* eventName, System_Action_T__o* listener, const MethodInfo_F25FDC* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EventManager__StopListening<__Il2CppFullySharedGenericType>
               (EventManager_o *__this,System_String_o *eventName,System_Action_T__o *listener,
               MethodInfo_F25FDC *method)

{
  bool bVar1;
  System_Collections_Generic_Dictionary_string__List_Delegate___o *__this_00;
  MethodInfo_1016FA8 *method_00;
  MethodInfo_FCC60C *in_x4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o item;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o item_00;
  System_Collections_Generic_List_T__o *pSStack_28;
  
  if ((bRam000000000205acea & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_List<Delegate>>_TryGetValue__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Delegate>_Contains__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<Delegate>_Remove__);
    bRam000000000205acea = 1;
  }
  __this_00 = (__this->fields).eventDictionaryWithParam;
  pSStack_28 = (System_Collections_Generic_List_T__o *)0x0;
  if (__this_00 != (System_Collections_Generic_Dictionary_string__List_Delegate___o *)0x0) {
    key.monitor = &pSStack_28;
    key.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)eventName;
    method_00 = _Method_System_Collections_Generic_Dictionary<string,_List<Delegate>>_TryGetValue__;
    bVar1 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__TryGetValue
                      ((System_Collections_Generic_Dictionary_TKey__TValue__o *)__this_00,key,
                       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o *)
                       _Method_System_Collections_Generic_Dictionary<string,_List<Delegate>>_TryGetValue__
                       ,in_x4);
    if (bVar1) {
      if (pSStack_28 == (System_Collections_Generic_List_T__o *)0x0) goto LAB_00f260a0;
      item.monitor = _Method_System_Collections_Generic_List<Delegate>_Contains__;
      item.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)listener;
      bVar1 = System_Collections_Generic_List<__Il2CppFullySharedGenericType>__Contains
                        (pSStack_28,item,method_00);
      if (bVar1) {
        if (pSStack_28 == (System_Collections_Generic_List_T__o *)0x0) goto LAB_00f260a0;
        item_00.monitor = _Method_System_Collections_Generic_List<Delegate>_Remove__;
        item_00.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)listener;
        System_Collections_Generic_List<__Il2CppFullySharedGenericType>__Remove
                  (pSStack_28,item_00,(MethodInfo_10188A8 *)method_00);
      }
    }
    return;
  }
LAB_00f260a0:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


