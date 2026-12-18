// Ghidra 11.4.2 decompilation of IL2CPP class Systems.RoomSystem.Room from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Systems.RoomSystem.Room$$Start  @ VA 0xE9E850 (file offset 0xE9A850)
// il2cpp signature: void Systems_RoomSystem_Room__Start (Systems_RoomSystem_Room_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Systems_RoomSystem_Room__Start(Systems_RoomSystem_Room_o *__this,MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *pUVar1;
  System_Action_o *pSVar2;
  MethodInfo *method_00;
  uint uVar3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  long lVar4;
  
  if ((bRam000000000205a5fe & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentsInChildren<RoomTrigger>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Systems_RoomSystem_Room_UpdateRoomState__);
    bRam000000000205a5fe = 1;
  }
  pUVar1 = UnityEngine_Component__GetComponentsInChildren<__Il2CppFullySharedGenericType>
                     ((UnityEngine_Component_o *)__this,
                      _Method_UnityEngine_Component_GetComponentsInChildren<RoomTrigger>__);
  (__this->fields).triggers = (Systems_RoomSystem_RoomTrigger_array *)pUVar1;
  if (pUVar1 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *)0x0) {
    uVar3 = (uint)pUVar1->max_length;
    if (0 < (int)uVar3) {
      lVar4 = 0;
      do {
        if (uVar3 <= (uint)lVar4) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
        __this_00 = (&pUVar1->m_Items[0].klass)[lVar4];
        pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
        method_00 = _Method_Systems_RoomSystem_Room_UpdateRoomState__;
        System_Action___ctor();
        if (__this_00 == (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)
        goto LAB_00e9e970;
        Systems_RoomSystem_RoomTrigger__add_onStateChanged
                  ((Systems_RoomSystem_RoomTrigger_o *)__this_00,pSVar2,method_00);
        uVar3 = (uint)pUVar1->max_length;
        lVar4 = lVar4 + 1;
      } while ((int)lVar4 < (int)uVar3);
    }
    pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    System_Action___ctor();
    MonoBehaviourExtention__Invoke
              ((UnityEngine_MonoBehaviour_o *)__this,pSVar2,5.0,(MethodInfo *)0x0);
    return;
  }
LAB_00e9e970:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Systems.RoomSystem.Room$$UpdateRoomState  @ VA 0xE9EA14 (file offset 0xE9AA14)
// il2cpp signature: void Systems_RoomSystem_Room__UpdateRoomState (Systems_RoomSystem_Room_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Systems_RoomSystem_Room__UpdateRoomState(Systems_RoomSystem_Room_o *__this,MethodInfo *method)

{
  uint uVar1;
  System_Collections_Generic_List_T__o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_01;
  System_Collections_Generic_List_T__o *__this_02;
  System_Collections_Generic_List_T__o *__this_03;
  System_Collections_Generic_IEnumerable_TSource__o *pSVar2;
  System_Collections_Generic_List_TSource__o *second;
  System_Collections_Generic_List_TSource__o *__this_04;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *extraout_x0;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_00;
  Systems_RoomSystem_RoomTrigger_o *pSVar3;
  Systems_RoomSystem_RoomTrigger_array *pSVar4;
  System_Func_TSource__bool__o *predicate;
  uint uVar5;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar6;
  Il2CppMethodPointer pIStack_38;
  
  if ((bRam000000000205a5ff & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Distinct<GameObject>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Except<GameObject>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Single<RoomTrigger>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_ToList<GameObject>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7c38);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<GameObject>_AddRange__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<GameObject>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8e78);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_Systems_RoomSystem_Room_<>c_<UpdateRoomState>b__2_0__);
    il2cpp_codegen_initialize_runtime_metadata(&Systems_RoomSystem_Room_<>c_TypeInfo);
    bRam000000000205a5ff = 1;
    method = extraout_x1;
  }
  pSVar4 = (__this->fields).triggers;
  if (*(int *)(_Systems_RoomSystem_Room_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_Systems_RoomSystem_Room_<>c_TypeInfo,method);
    method = extraout_x1_00;
  }
  predicate = *(System_Func_TSource__bool__o **)
               (*(long *)(_Systems_RoomSystem_Room_<>c_TypeInfo + 0xb8) + 8);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(_Systems_RoomSystem_Room_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_Systems_RoomSystem_Room_<>c_TypeInfo,method);
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7c38);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_Systems_RoomSystem_Room_<>c_TypeInfo + 0xb8) + 8)
         = predicate;
  }
  method_00 = _Method_System_Linq_Enumerable_Single<RoomTrigger>__;
  UVar6 = System_Linq_Enumerable__Single<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)pSVar4,predicate,
                     (MethodInfo_F1E490 *)&stack0xffffffffffffffc8);
  __this_01 = UVar6.klass;
  if (pIStack_38 == (Il2CppMethodPointer)0x0) {
LAB_00e9ec90:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if (*(int *)(pIStack_38 + 0x34) < 1) {
    __this_04 = *(System_Collections_Generic_List_TSource__o **)(pIStack_38 + 0x28);
  }
  else {
    __this_02 = (System_Collections_Generic_List_T__o *)
                il2cpp_codegen_object_new(_DAT_01ed8e78,UVar6.monitor);
    System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
              (__this_02,_Method_System_Collections_Generic_List<GameObject>__ctor__);
    __this_03 = (System_Collections_Generic_List_T__o *)il2cpp_codegen_object_new(_DAT_01ed8e78);
    System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
              (__this_03,_Method_System_Collections_Generic_List<GameObject>__ctor__);
    pSVar4 = (__this->fields).triggers;
    if (pSVar4 == (Systems_RoomSystem_RoomTrigger_array *)0x0) goto LAB_00e9ec90;
    uVar1 = (uint)pSVar4->max_length;
    if (0 < (int)uVar1) {
      uVar5 = 0;
      do {
        if (uVar1 <= uVar5) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
        pSVar3 = pSVar4->m_Items[(int)uVar5];
        if (pSVar3 == (Systems_RoomSystem_RoomTrigger_o *)0x0) goto LAB_00e9ec90;
        __this_00 = __this_03;
        if (0 < (pSVar3->fields).playerEnterCount) {
          __this_00 = __this_02;
        }
        if (__this_00 == (System_Collections_Generic_List_T__o *)0x0) goto LAB_00e9ec90;
        System_Collections_Generic_List<__Il2CppFullySharedGenericType>__AddRange
                  (__this_00,
                   (System_Collections_Generic_IEnumerable_T__o *)(pSVar3->fields).hiddenObjects,
                   _Method_System_Collections_Generic_List<GameObject>_AddRange__);
        uVar1 = (uint)pSVar4->max_length;
        uVar5 = uVar5 + 1;
      } while ((int)uVar5 < (int)uVar1);
    }
    pSVar2 = System_Linq_Enumerable__Distinct<__Il2CppFullySharedGenericType>
                       ((System_Collections_Generic_IEnumerable_TSource__o *)__this_02,
                        _Method_System_Linq_Enumerable_Distinct<GameObject>__);
    second = System_Linq_Enumerable__ToList<__Il2CppFullySharedGenericType>
                       (pSVar2,_Method_System_Linq_Enumerable_ToList<GameObject>__);
    pSVar2 = System_Linq_Enumerable__Distinct<__Il2CppFullySharedGenericType>
                       ((System_Collections_Generic_IEnumerable_TSource__o *)__this_03,
                        _Method_System_Linq_Enumerable_Distinct<GameObject>__);
    pSVar2 = System_Linq_Enumerable__Except<__Il2CppFullySharedGenericType>
                       (pSVar2,(System_Collections_Generic_IEnumerable_TSource__o *)second,
                        _Method_System_Linq_Enumerable_Except<GameObject>__);
    __this_04 = System_Linq_Enumerable__ToList<__Il2CppFullySharedGenericType>
                          (pSVar2,_Method_System_Linq_Enumerable_ToList<GameObject>__);
    Systems_RoomSystem_Room__SetActiveList
              ((Systems_RoomSystem_Room_o *)__this_04,
               (System_Collections_Generic_IEnumerable_GameObject__o *)second,true,method_00);
    __this_01 = extraout_x0;
  }
  Systems_RoomSystem_Room__SetActiveList
            ((Systems_RoomSystem_Room_o *)__this_01,
             (System_Collections_Generic_IEnumerable_GameObject__o *)__this_04,false,method_00);
  return;
}



// ===== Systems.RoomSystem.Room$$SetActiveList  @ VA 0xE9ECA8 (file offset 0xE9ACA8)
// il2cpp signature: void Systems_RoomSystem_Room__SetActiveList (Systems_RoomSystem_Room_o* __this, System_Collections_Generic_IEnumerable_GameObject__o* list, bool isActive, const MethodInfo* method);

/* WARNING: Removing unreachable block (ram,0x00e9eef8) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Systems_RoomSystem_Room__SetActiveList
               (Systems_RoomSystem_Room_o *__this,
               System_Collections_Generic_IEnumerable_GameObject__o *list,bool isActive,
               MethodInfo *method)

{
  ushort uVar1;
  VirtualInvokeData *pVVar2;
  long *plVar3;
  undefined8 *puVar4;
  UnityEngine_GameObject_o *__this_00;
  System_Collections_Generic_IEnumerable_GameObject__c *pSVar5;
  long lVar6;
  ulong uVar7;
  int32_t *piVar8;
  int *piVar9;
  
  if ((bRam000000000205a600 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed83f0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8618);
    __this = (Systems_RoomSystem_Room_o *)il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede2e0);
    bRam000000000205a600 = 1;
  }
  if (list == (System_Collections_Generic_IEnumerable_GameObject__o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception(__this);
  }
  pSVar5 = list->klass;
  uVar1._0_1_ = (pSVar5->_2).rank;
  uVar1._1_1_ = (pSVar5->_2).minimumAlignment;
  uVar7 = (ulong)uVar1;
  if (uVar7 != 0) {
    piVar8 = &((pSVar5->_1).interfaceOffsets)->offset;
    do {
      if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2))->interfaceType == _DAT_01ed83f0) {
        pVVar2 = pSVar5->vtable + *piVar8;
        goto LAB_00e9ed60;
      }
      uVar7 = uVar7 - 1;
      piVar8 = piVar8 + 4;
    } while (uVar7 != 0);
  }
  pVVar2 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(list,_DAT_01ed83f0,0);
LAB_00e9ed60:
  plVar3 = (long *)(*pVVar2->methodPtr)(list,pVVar2->method);
  do {
    if (plVar3 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    lVar6 = *plVar3;
    uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
    if (uVar7 != 0) {
      piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
      do {
        if (*(long *)(piVar9 + -2) == _DAT_01ede2e0) {
          puVar4 = (undefined8 *)(lVar6 + (long)*piVar9 * 0x10 + 0x138);
          goto LAB_00e9ede4;
        }
        uVar7 = uVar7 - 1;
        piVar9 = piVar9 + 4;
      } while (uVar7 != 0);
    }
    puVar4 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar3,_DAT_01ede2e0,0);
LAB_00e9ede4:
    uVar7 = (*(code *)*puVar4)(plVar3,puVar4[1]);
    if ((uVar7 & 1) == 0) {
      if (plVar3 == (long *)0x0) {
        return;
      }
      lVar6 = *plVar3;
      uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
      if (uVar7 == 0) goto LAB_00e9eea8;
      piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
      break;
    }
    if (plVar3 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    lVar6 = *plVar3;
    uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
    if (uVar7 != 0) {
      piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
      do {
        if (*(long *)(piVar9 + -2) == _DAT_01ed8618) {
          puVar4 = (undefined8 *)(lVar6 + (long)*piVar9 * 0x10 + 0x138);
          goto LAB_00e9ee48;
        }
        uVar7 = uVar7 - 1;
        piVar9 = piVar9 + 4;
      } while (uVar7 != 0);
    }
    puVar4 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar3,_DAT_01ed8618,0);
LAB_00e9ee48:
    __this_00 = (UnityEngine_GameObject_o *)(*(code *)*puVar4)(plVar3,puVar4[1]);
    if (__this_00 == (UnityEngine_GameObject_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UnityEngine_GameObject__SetActive(__this_00,isActive,(MethodInfo *)0x0);
  } while( true );
  while( true ) {
    uVar7 = uVar7 - 1;
    piVar9 = piVar9 + 4;
    if (uVar7 == 0) break;
    if (*(long *)(piVar9 + -2) == _DAT_01ede240) {
      puVar4 = (undefined8 *)(lVar6 + (long)*piVar9 * 0x10 + 0x138);
      goto LAB_00e9eec4;
    }
  }
LAB_00e9eea8:
  puVar4 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar3,_DAT_01ede240,0);
LAB_00e9eec4:
  (*(code *)*puVar4)(plVar3,puVar4[1]);
  return;
}



// ===== Systems.RoomSystem.Room$$.ctor  @ VA 0xE9EF54 (file offset 0xE9AF54)
// il2cpp signature: void Systems_RoomSystem_Room___ctor (Systems_RoomSystem_Room_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Systems_RoomSystem_Room___ctor(Systems_RoomSystem_Room_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Systems.RoomSystem.Room.<>c$$.cctor  @ VA 0xE9EF5C (file offset 0xE9AF5C)
// il2cpp signature: void Systems_RoomSystem_Room___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Systems_RoomSystem_Room_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a601 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Systems_RoomSystem_Room_<>c_TypeInfo);
    bRam000000000205a601 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_Systems_RoomSystem_Room_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_Systems_RoomSystem_Room_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== Systems.RoomSystem.Room.<>c$$.ctor  @ VA 0xE9EFB8 (file offset 0xE9AFB8)
// il2cpp signature: void Systems_RoomSystem_Room___c___ctor (Systems_RoomSystem_Room___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Systems_RoomSystem_Room_<>c___ctor(Systems_RoomSystem_Room___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Systems.RoomSystem.Room.<>c$$<UpdateRoomState>b__2_0  @ VA 0xE9EFC0 (file offset 0xE9AFC0)
// il2cpp signature: bool Systems_RoomSystem_Room___c___UpdateRoomState_b__2_0 (Systems_RoomSystem_Room___c_o* __this, Systems_RoomSystem_RoomTrigger_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Systems_RoomSystem_Room_<>c__<UpdateRoomState>b__2_0
               (Systems_RoomSystem_Room___c_o *__this,Systems_RoomSystem_RoomTrigger_o *x,
               MethodInfo *method)

{
  if (x != (Systems_RoomSystem_RoomTrigger_o *)0x0) {
    return (x->fields).isGeneral;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


