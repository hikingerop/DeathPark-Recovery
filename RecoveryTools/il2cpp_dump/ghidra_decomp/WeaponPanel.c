// Ghidra 11.4.2 decompilation of IL2CPP class WeaponPanel from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== WeaponPanel$$OnApplicationQuit  @ VA 0xE5B778 (file offset 0xE57778)
// il2cpp signature: void WeaponPanel__OnApplicationQuit (WeaponPanel_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponPanel__OnApplicationQuit(WeaponPanel_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== WeaponPanel$$OnEnable  @ VA 0xE5B784 (file offset 0xE57784)
// il2cpp signature: void WeaponPanel__OnEnable (WeaponPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponPanel__OnEnable(WeaponPanel_o *__this,MethodInfo *method)

{
  System_Action_T__o *pSVar1;
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *method_00;
  long lVar2;
  EventManager_o *pEVar3;
  System_String_o *pSVar4;
  
  if ((bRam000000000205a312 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c40);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_WeaponPanel_OnActivePanel__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_WeaponPanel_OnVisibleAttackButton__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_WeaponPanel_OnVisiblePanel__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_WeaponPanel_UpdatePanel__);
    bRam000000000205a312 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,method);
    method = extraout_x1_02;
  }
  pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    pSVar4 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x10);
    pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar3 != (EventManager_o *)0x0) {
      EventManager__StartListening<__Il2CppFullySharedGenericType>
                (pEVar3,pSVar4,pSVar1,_Method_EventManager_StartListening<bool>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
      if (lVar2 != 0) {
        pSVar4 = *(System_String_o **)(lVar2 + 0x40);
        pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pEVar3 != (EventManager_o *)0x0) {
          EventManager__StartListening<__Il2CppFullySharedGenericType>
                    (pEVar3,pSVar4,pSVar1,_Method_EventManager_StartListening<bool>__);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
          if (lVar2 != 0) {
            pSVar4 = *(System_String_o **)(lVar2 + 0x48);
            pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
            pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
            System_Action<__Il2CppFullySharedGenericType>___ctor();
            if (pEVar3 != (EventManager_o *)0x0) {
              EventManager__StartListening<__Il2CppFullySharedGenericType>
                        (pEVar3,pSVar4,pSVar1,_Method_EventManager_StartListening<bool>__);
              if (cRam000000000205a0cb == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                cRam000000000205a0cb = '\x01';
              }
              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                pSVar4 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x88);
                pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                listener = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                method_00 = (MethodInfo *)0x0;
                System_Action___ctor();
                if (pEVar3 != (EventManager_o *)0x0) {
                  EventManager__StartListening(pEVar3,pSVar4,listener,method_00);
                  return;
                }
              }
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== WeaponPanel$$OnDisable  @ VA 0xE5BAA0 (file offset 0xE57AA0)
// il2cpp signature: void WeaponPanel__OnDisable (WeaponPanel_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponPanel__OnDisable(WeaponPanel_o *__this,MethodInfo *method)

{
  System_Action_T__o *pSVar1;
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *method_00;
  long lVar2;
  EventManager_o *pEVar3;
  System_String_o *pSVar4;
  
  if ((bRam000000000205a313 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c40);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_WeaponPanel_OnActivePanel__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_WeaponPanel_OnVisibleAttackButton__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_WeaponPanel_OnVisiblePanel__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_WeaponPanel_UpdatePanel__);
    bRam000000000205a313 = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,method);
    method = extraout_x1_02;
  }
  pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    pSVar4 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x10);
    pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar3 != (EventManager_o *)0x0) {
      EventManager__StopListening<__Il2CppFullySharedGenericType>
                (pEVar3,pSVar4,pSVar1,_Method_EventManager_StopListening<bool>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
      if (lVar2 != 0) {
        pSVar4 = *(System_String_o **)(lVar2 + 0x40);
        pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pEVar3 != (EventManager_o *)0x0) {
          EventManager__StopListening<__Il2CppFullySharedGenericType>
                    (pEVar3,pSVar4,pSVar1,_Method_EventManager_StopListening<bool>__);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
          if (lVar2 != 0) {
            pSVar4 = *(System_String_o **)(lVar2 + 0x48);
            pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
            pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
            System_Action<__Il2CppFullySharedGenericType>___ctor();
            if (pEVar3 != (EventManager_o *)0x0) {
              EventManager__StopListening<__Il2CppFullySharedGenericType>
                        (pEVar3,pSVar4,pSVar1,_Method_EventManager_StopListening<bool>__);
              if (cRam000000000205a0cb == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                cRam000000000205a0cb = '\x01';
              }
              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                pSVar4 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x88);
                pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                listener = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                method_00 = (MethodInfo *)0x0;
                System_Action___ctor();
                if (pEVar3 != (EventManager_o *)0x0) {
                  EventManager__StopListening(pEVar3,pSVar4,listener,method_00);
                  return;
                }
              }
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== WeaponPanel$$OnActivePanel  @ VA 0xE5BDDC (file offset 0xE57DDC)
// il2cpp signature: void WeaponPanel__OnActivePanel (WeaponPanel_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponPanel__OnActivePanel(WeaponPanel_o *__this,bool isActive,MethodInfo *method)

{
  if (isActive) {
    WeaponPanel__UpdatePanel(__this,(MethodInfo *)(ulong)isActive);
    return;
  }
  return;
}



// ===== WeaponPanel$$UpdatePanel  @ VA 0xE5BDE8 (file offset 0xE57DE8)
// il2cpp signature: void WeaponPanel__UpdatePanel (WeaponPanel_o* __this, const MethodInfo* method);

/* WARNING: Removing unreachable block (ram,0x00e5c3c8) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponPanel__UpdatePanel(WeaponPanel_o *__this,MethodInfo *method)

{
  ushort uVar1;
  undefined8 uVar2;
  WeaponButton_o *__this_00;
  bool bVar3;
  undefined4 uVar4;
  int32_t count;
  Il2CppObject *pIVar5;
  System_Collections_Generic_IEnumerable_TResult__o *pSVar6;
  VirtualInvokeData *pVVar7;
  long *plVar8;
  undefined8 *puVar9;
  System_Func_TSource__bool__o *predicate;
  UnityEngine_GameObject_o *__this_01;
  MethodInfo *in_x2;
  MethodInfo *method_00;
  long lVar10;
  System_Collections_Generic_IEnumerable_TResult__c *pSVar11;
  ulong uVar12;
  int32_t *piVar13;
  int *piVar14;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  System_Func_TSource__TResult__o *selector;
  WeaponButton_array *source_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar15;
  WeaponButton_o *pWStack_68;
  
  if ((bRam000000000205a314 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_FirstOrDefault<WeaponButton>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Select<WeaponInfo,_WeaponType>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7de0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7dc8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed84e0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed8740);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede2e0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_WeaponPanel_<>c_<UpdatePanel>b__8_0__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_WeaponPanel_<>c__DisplayClass8_0_<UpdatePanel>b__1__);
    il2cpp_codegen_initialize_runtime_metadata(&WeaponPanel_<>c__DisplayClass8_0_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&WeaponPanel_<>c_TypeInfo);
    bRam000000000205a314 = 1;
  }
  WeaponPanel__SetActiveButtons(__this,false,in_x2);
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0ca == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a0ca = '\x01';
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
     (lVar10 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar10 != 0)) {
    if (*(char *)(lVar10 + 0x25) != '\0') {
      return;
    }
    pIVar5 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar5 != (Il2CppObject *)0x0) && (pIVar5[5].monitor != (void *)0x0)) {
      lVar10 = *(long *)((long)pIVar5[5].monitor + 0x58);
      if ((lVar10 != 0) && (*(int *)(lVar10 + 0x10) == 2)) {
        return;
      }
      pIVar5 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (((pIVar5 != (Il2CppObject *)0x0) && (pIVar5[3].monitor != (void *)0x0)) &&
         (lVar10 = *(long *)((long)pIVar5[3].monitor + 0x18), lVar10 != 0)) {
        if (*(long *)(lVar10 + 200) != 0) {
          return;
        }
        if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        if (cRam000000000205a0d0 == '\0') {
          il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
          cRam000000000205a0d0 = '\x01';
        }
        if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        if (**(long **)(_DAT_01eddb00 + 0xb8) != 0) {
          source = *(System_Collections_Generic_IEnumerable_TSource__o **)
                    (**(long **)(_DAT_01eddb00 + 0xb8) + 0x38);
          if (*(int *)(_WeaponPanel_<>c_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          selector = *(System_Func_TSource__TResult__o **)
                      (*(long *)(_WeaponPanel_<>c_TypeInfo + 0xb8) + 8);
          if (selector == (System_Func_TSource__TResult__o *)0x0) {
            if (*(int *)(_WeaponPanel_<>c_TypeInfo + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            selector = (System_Func_TSource__TResult__o *)il2cpp_codegen_object_new(_DAT_01ed7de0);
            System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
            *(System_Func_TSource__TResult__o **)(*(long *)(_WeaponPanel_<>c_TypeInfo + 0xb8) + 8) =
                 selector;
          }
          pSVar6 = System_Linq_Enumerable__Select<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                             (source,selector,
                              _Method_System_Linq_Enumerable_Select<WeaponInfo,_WeaponType>__);
          if (pSVar6 != (System_Collections_Generic_IEnumerable_TResult__o *)0x0) {
            pSVar11 = pSVar6->klass;
            uVar1._0_1_ = (pSVar11->_2).rank;
            uVar1._1_1_ = (pSVar11->_2).minimumAlignment;
            uVar12 = (ulong)uVar1;
            if (uVar12 != 0) {
              piVar13 = &((pSVar11->_1).interfaceOffsets)->offset;
              do {
                if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2))->interfaceType ==
                    _DAT_01ed84e0) {
                  pVVar7 = pSVar11->vtable + *piVar13;
                  goto LAB_00e5c0f4;
                }
                uVar12 = uVar12 - 1;
                piVar13 = piVar13 + 4;
              } while (uVar12 != 0);
            }
            pVVar7 = (VirtualInvokeData *)
                     il2cpp_codegen_get_interface_invoke_data(pSVar6,_DAT_01ed84e0,0);
LAB_00e5c0f4:
            plVar8 = (long *)(*pVVar7->methodPtr)(pSVar6,pVVar7->method);
            do {
              if (plVar8 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
                il2cpp_codegen_raise_null_reference_exception();
              }
              lVar10 = *plVar8;
              uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
              if (uVar12 != 0) {
                piVar14 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
                do {
                  if (*(long *)(piVar14 + -2) == _DAT_01ede2e0) {
                    puVar9 = (undefined8 *)(lVar10 + (long)*piVar14 * 0x10 + 0x138);
                    goto LAB_00e5c198;
                  }
                  uVar12 = uVar12 - 1;
                  piVar14 = piVar14 + 4;
                } while (uVar12 != 0);
              }
              puVar9 = (undefined8 *)
                       il2cpp_codegen_get_interface_invoke_data(plVar8,_DAT_01ede2e0,0);
LAB_00e5c198:
              uVar12 = (*(code *)*puVar9)(plVar8,puVar9[1]);
              if ((uVar12 & 1) == 0) {
                if (plVar8 == (long *)0x0) {
                  return;
                }
                lVar10 = *plVar8;
                uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
                if (uVar12 == 0) goto LAB_00e5c364;
                piVar14 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
                goto LAB_00e5c34c;
              }
              pIVar5 = (Il2CppObject *)
                       il2cpp_codegen_object_new(_WeaponPanel_<>c__DisplayClass8_0_TypeInfo);
              System_Object___ctor(pIVar5,(MethodInfo *)0x0);
              if (plVar8 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
                il2cpp_codegen_raise_null_reference_exception();
              }
              lVar10 = *plVar8;
              uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
              if (uVar12 != 0) {
                piVar14 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
                do {
                  if (*(long *)(piVar14 + -2) == _DAT_01ed8740) {
                    puVar9 = (undefined8 *)(lVar10 + (long)*piVar14 * 0x10 + 0x138);
                    goto LAB_00e5c210;
                  }
                  uVar12 = uVar12 - 1;
                  piVar14 = piVar14 + 4;
                } while (uVar12 != 0);
              }
              puVar9 = (undefined8 *)
                       il2cpp_codegen_get_interface_invoke_data(plVar8,_DAT_01ed8740,0);
LAB_00e5c210:
              uVar4 = (*(code *)*puVar9)(plVar8,puVar9[1]);
              uVar2 = _DAT_01ed7dc8;
              if (pIVar5 == (Il2CppObject *)0x0) {
                    /* WARNING: Subroutine does not return */
                il2cpp_codegen_raise_null_reference_exception();
              }
              source_00 = (__this->fields).weaponButtons;
              *(undefined4 *)&pIVar5[1].klass = uVar4;
              predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(uVar2);
              System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
              UVar15 = System_Linq_Enumerable__FirstOrDefault<__Il2CppFullySharedGenericType>
                                 ((System_Collections_Generic_IEnumerable_TSource__o *)source_00,
                                  predicate,(MethodInfo_F1B3C8 *)&pWStack_68);
              __this_00 = pWStack_68;
              if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,UVar15.monitor);
              }
              bVar3 = UnityEngine_Object__op_Inequality
                                ((UnityEngine_Object_o *)__this_00,(UnityEngine_Object_o *)0x0,
                                 (MethodInfo *)0x0);
              if (bVar3) {
                if (__this_00 == (WeaponButton_o *)0x0) {
                    /* WARNING: Subroutine does not return */
                  il2cpp_codegen_raise_null_reference_exception();
                }
                __this_01 = UnityEngine_Component__get_gameObject
                                      ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
                if (__this_01 == (UnityEngine_GameObject_o *)0x0) {
                    /* WARNING: Subroutine does not return */
                  il2cpp_codegen_raise_null_reference_exception();
                }
                method_00 = (MethodInfo *)0x0;
                UnityEngine_GameObject__SetActive(__this_01,true,(MethodInfo *)0x0);
                if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
                  il2cpp_codegen_runtime_class_init();
                }
                if (cRam000000000205a0d0 == '\0') {
                  il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
                  cRam000000000205a0d0 = '\x01';
                }
                if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
                  il2cpp_codegen_runtime_class_init();
                }
                if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) ==
                    (GeneralProgressManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
                  il2cpp_codegen_raise_null_reference_exception();
                }
                count = GeneralProgressManager__GetShellsCount
                                  ((GeneralProgressManager_o *)
                                   **(undefined8 **)(_DAT_01eddb00 + 0xb8),
                                   *(int32_t *)&pIVar5[1].klass,method_00);
                WeaponButton__SetShellsCount(__this_00,count,method_00);
              }
            } while( true );
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
  while( true ) {
    uVar12 = uVar12 - 1;
    piVar14 = piVar14 + 4;
    if (uVar12 == 0) break;
LAB_00e5c34c:
    if (*(long *)(piVar14 + -2) == _DAT_01ede240) {
      puVar9 = (undefined8 *)(lVar10 + (long)*piVar14 * 0x10 + 0x138);
      goto LAB_00e5c380;
    }
  }
LAB_00e5c364:
  puVar9 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar8,_DAT_01ede240,0);
LAB_00e5c380:
  (*(code *)*puVar9)(plVar8,puVar9[1]);
  return;
}



// ===== WeaponPanel$$OnVisibleAttackButton  @ VA 0xE5C450 (file offset 0xE58450)
// il2cpp signature: void WeaponPanel__OnVisibleAttackButton (WeaponPanel_o* __this, bool isVisible, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponPanel__OnVisibleAttackButton(WeaponPanel_o *__this,bool isVisible,MethodInfo *method)

{
  if (isVisible) {
    WeaponPanel__SetActiveButtons(__this,false,method);
    return;
  }
  WeaponPanel__UpdatePanel(__this,(MethodInfo *)(ulong)isVisible);
  return;
}



// ===== WeaponPanel$$SetActiveButtons  @ VA 0xE5C460 (file offset 0xE58460)
// il2cpp signature: void WeaponPanel__SetActiveButtons (WeaponPanel_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponPanel__SetActiveButtons(WeaponPanel_o *__this,bool isActive,MethodInfo *method)

{
  uint uVar1;
  UnityEngine_GameObject_o *__this_00;
  WeaponButton_array *pWVar2;
  long lVar3;
  
  pWVar2 = (__this->fields).weaponButtons;
  if (pWVar2 != (WeaponButton_array *)0x0) {
    uVar1 = (uint)pWVar2->max_length;
    if (0 < (int)uVar1) {
      lVar3 = 0;
      do {
        if (uVar1 <= (uint)lVar3) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
        if ((pWVar2->m_Items[lVar3] == (WeaponButton_o *)0x0) ||
           (__this_00 = UnityEngine_Component__get_gameObject
                                  ((UnityEngine_Component_o *)pWVar2->m_Items[lVar3],
                                   (MethodInfo *)0x0), __this_00 == (UnityEngine_GameObject_o *)0x0)
           ) goto LAB_00e5c4d4;
        UnityEngine_GameObject__SetActive(__this_00,isActive,(MethodInfo *)0x0);
        uVar1 = (uint)pWVar2->max_length;
        lVar3 = lVar3 + 1;
      } while ((int)lVar3 < (int)uVar1);
    }
    return;
  }
LAB_00e5c4d4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== WeaponPanel$$OnVisiblePanel  @ VA 0xE5C4DC (file offset 0xE584DC)
// il2cpp signature: void WeaponPanel__OnVisiblePanel (WeaponPanel_o* __this, bool isVisible, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponPanel__OnVisiblePanel(WeaponPanel_o *__this,bool isVisible,MethodInfo *method)

{
  if (isVisible) {
    WeaponPanel__UpdatePanel(__this,(MethodInfo *)(ulong)isVisible);
    return;
  }
  WeaponPanel__SetActiveButtons(__this,false,method);
  return;
}



// ===== WeaponPanel.<>c__DisplayClass8_0$$.ctor  @ VA 0xE5C4EC (file offset 0xE584EC)
// il2cpp signature: void WeaponPanel___c__DisplayClass8_0___ctor (WeaponPanel___c__DisplayClass8_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponPanel_<>c__DisplayClass8_0___ctor
               (WeaponPanel___c__DisplayClass8_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== WeaponPanel$$.ctor  @ VA 0xE5C69C (file offset 0xE5869C)
// il2cpp signature: void WeaponPanel___ctor (WeaponPanel_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponPanel___ctor(WeaponPanel_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== WeaponPanel.<>c$$.cctor  @ VA 0xE5C6A4 (file offset 0xE586A4)
// il2cpp signature: void WeaponPanel___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponPanel_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a315 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&WeaponPanel_<>c_TypeInfo);
    bRam000000000205a315 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_WeaponPanel_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_WeaponPanel_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== WeaponPanel.<>c$$.ctor  @ VA 0xE5C700 (file offset 0xE58700)
// il2cpp signature: void WeaponPanel___c___ctor (WeaponPanel___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WeaponPanel_<>c___ctor(WeaponPanel___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== WeaponPanel.<>c$$<UpdatePanel>b__8_0  @ VA 0xE5C708 (file offset 0xE58708)
// il2cpp signature: int32_t WeaponPanel___c___UpdatePanel_b__8_0 (WeaponPanel___c_o* __this, WeaponInfo_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t WeaponPanel_<>c__<UpdatePanel>b__8_0
                  (WeaponPanel___c_o *__this,WeaponInfo_o *x,MethodInfo *method)

{
  if (x != (WeaponInfo_o *)0x0) {
    return (x->fields)._WeaponType_k__BackingField;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== WeaponPanel.<>c__DisplayClass8_0$$<UpdatePanel>b__1  @ VA 0xE5C71C (file offset 0xE5871C)
// il2cpp signature: bool WeaponPanel___c__DisplayClass8_0___UpdatePanel_b__1 (WeaponPanel___c__DisplayClass8_0_o* __this, WeaponButton_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool WeaponPanel_<>c__DisplayClass8_0__<UpdatePanel>b__1
               (WeaponPanel___c__DisplayClass8_0_o *__this,WeaponButton_o *x,MethodInfo *method)

{
  if (x != (WeaponButton_o *)0x0) {
    return (x->fields).weaponType == (__this->fields).weaponType;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


