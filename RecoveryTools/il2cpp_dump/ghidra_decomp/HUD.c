// Ghidra 11.4.2 decompilation of IL2CPP class HUD from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== HUD$$Start  @ VA 0xE4EB4C (file offset 0xE4AB4C)
// il2cpp signature: void HUD__Start (HUD_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__Start(HUD_o *__this,MethodInfo *method)

{
  System_Delegate_c *pSVar1;
  MethodInfo_1053344 *method_00;
  Il2CppObject *pIVar2;
  System_EventHandler_InventoryEventArgs__o *pSVar3;
  UnityEngine_Transform_o *pUVar4;
  UnityEngine_GameObject_o *pUVar5;
  UnityEngine_Material_o *pUVar6;
  UnityEngine_Events_UnityAction_o *pUVar7;
  System_Delegate_o *pSVar8;
  Il2CppObject *sender;
  InventoryEventArgs_o *e;
  MethodInfo *method_01;
  UnityEngine_UI_Button_o *pUVar9;
  Il2CppClass *pIVar10;
  UnityEngine_Events_UnityEvent_o *pUVar11;
  System_Delegate_o *a;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar12;
  UnityEngine_UI_Button_o *pUStack_38;
  
  if ((bRam000000000205a2ba & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Button>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Canvas>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<InventoryButton>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed72a8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Image>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_InventoryItemAdded__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_InventoryItemRemoved__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_LeftArrowOnClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnResumeClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_RightArrowOnClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_TopArrowOnSwipe__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2468);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5688);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10946);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5687);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5233);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5686);
    bRam000000000205a2ba = 1;
  }
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffc8);
  method_00 = _Method_Singleton<GameManager>_get_Instance__;
  (__this->fields)._hudCanvas = (UnityEngine_Canvas_o *)pUStack_38;
  pIVar2 = Singleton<object>__get_Instance(method_00);
  if (pIVar2 != (Il2CppObject *)0x0) {
    pIVar10 = pIVar2[4].klass;
    pSVar3 = (System_EventHandler_InventoryEventArgs__o *)il2cpp_codegen_object_new(_DAT_01ed72a8);
    System_EventHandler<__Il2CppFullySharedGenericType>___ctor();
    if (pIVar10 != (Il2CppClass *)0x0) {
      InventoryManager__add_ItemAdded((InventoryManager_o *)pIVar10,pSVar3,(MethodInfo *)0x0);
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (pIVar2 != (Il2CppObject *)0x0) {
        pIVar10 = pIVar2[4].klass;
        pSVar3 = (System_EventHandler_InventoryEventArgs__o *)
                 il2cpp_codegen_object_new(_DAT_01ed72a8);
        System_EventHandler<__Il2CppFullySharedGenericType>___ctor();
        if (pIVar10 != (Il2CppClass *)0x0) {
          InventoryManager__add_ItemRemoved((InventoryManager_o *)pIVar10,pSVar3,(MethodInfo *)0x0);
          pUVar4 = (__this->fields).inventory;
          if ((pUVar4 != (UnityEngine_Transform_o *)0x0) &&
             (pUVar4 = UnityEngine_Transform__Find(pUVar4,_StringLiteral_5688,(MethodInfo *)0x0),
             pUVar4 != (UnityEngine_Transform_o *)0x0)) {
            UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                      ((UnityEngine_Component_o *)pUVar4,
                       (MethodInfo_F0B840 *)&stack0xffffffffffffffc8);
            pUVar4 = (__this->fields).inventory;
            (__this->fields)._topArrow = pUStack_38;
            if ((pUVar4 != (UnityEngine_Transform_o *)0x0) &&
               (pUVar4 = UnityEngine_Transform__Find(pUVar4,_StringLiteral_5686,(MethodInfo *)0x0),
               pUVar4 != (UnityEngine_Transform_o *)0x0)) {
              UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                        ((UnityEngine_Component_o *)pUVar4,
                         (MethodInfo_F0B840 *)&stack0xffffffffffffffc8);
              pUVar4 = (__this->fields).inventory;
              (__this->fields)._leftArrow = pUStack_38;
              if ((pUVar4 != (UnityEngine_Transform_o *)0x0) &&
                 (pUVar4 = UnityEngine_Transform__Find(pUVar4,_StringLiteral_5687,(MethodInfo *)0x0)
                 , pUVar4 != (UnityEngine_Transform_o *)0x0)) {
                UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                          ((UnityEngine_Component_o *)pUVar4,
                           (MethodInfo_F0B840 *)&stack0xffffffffffffffc8);
                (__this->fields)._rightArrow = pUStack_38;
                pUVar4 = UnityEngine_Component__get_transform
                                   ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
                if ((pUVar4 != (UnityEngine_Transform_o *)0x0) &&
                   (pUVar4 = UnityEngine_Transform__Find
                                       (pUVar4,_StringLiteral_2468,(MethodInfo *)0x0),
                   pUVar4 != (UnityEngine_Transform_o *)0x0)) {
                  pUVar5 = UnityEngine_Component__get_gameObject
                                     ((UnityEngine_Component_o *)pUVar4,(MethodInfo *)0x0);
                  (__this->fields)._blood = pUVar5;
                  pUVar4 = UnityEngine_Component__get_transform
                                     ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
                  if ((pUVar4 != (UnityEngine_Transform_o *)0x0) &&
                     (pUVar4 = UnityEngine_Transform__Find
                                         (pUVar4,_StringLiteral_5233,(MethodInfo *)0x0),
                     pUVar4 != (UnityEngine_Transform_o *)0x0)) {
                    pUVar5 = UnityEngine_Component__get_gameObject
                                       ((UnityEngine_Component_o *)pUVar4,(MethodInfo *)0x0);
                    (__this->fields)._ice = pUVar5;
                    if (pUVar5 != (UnityEngine_GameObject_o *)0x0) {
                      UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                                (pUVar5,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffc8);
                      if (pUStack_38 != (UnityEngine_UI_Button_o *)0x0) {
                        pUVar6 = (UnityEngine_Material_o *)
                                 (*(pUStack_38->klass->vtable)._32_OnPointerDown.methodPtr)
                                           (pUStack_38,
                                            (pUStack_38->klass->vtable)._32_OnPointerDown.method);
                        pUVar9 = (__this->fields)._leftArrow;
                        (__this->fields)._iceMaterial = pUVar6;
                        if (pUVar9 != (UnityEngine_UI_Button_o *)0x0) {
                          pUVar11 = (UnityEngine_Events_UnityEvent_o *)(pUVar9->fields).m_OnClick;
                          pUVar7 = (UnityEngine_Events_UnityAction_o *)
                                   il2cpp_codegen_object_new
                                             (_UnityEngine_Events_UnityAction_TypeInfo);
                          UnityEngine_Events_UnityAction___ctor();
                          if (pUVar11 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                            UnityEngine_Events_UnityEvent__AddListener
                                      (pUVar11,pUVar7,(MethodInfo *)0x0);
                            pUVar9 = (__this->fields)._rightArrow;
                            if (pUVar9 != (UnityEngine_UI_Button_o *)0x0) {
                              pUVar11 = (UnityEngine_Events_UnityEvent_o *)
                                        (pUVar9->fields).m_OnClick;
                              pUVar7 = (UnityEngine_Events_UnityAction_o *)
                                       il2cpp_codegen_object_new
                                                 (_UnityEngine_Events_UnityAction_TypeInfo);
                              UnityEngine_Events_UnityAction___ctor();
                              if (pUVar11 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                                UnityEngine_Events_UnityEvent__AddListener
                                          (pUVar11,pUVar7,(MethodInfo *)0x0);
                                pUVar9 = (__this->fields).itemResumeButton;
                                if (pUVar9 != (UnityEngine_UI_Button_o *)0x0) {
                                  pUVar11 = (UnityEngine_Events_UnityEvent_o *)
                                            (pUVar9->fields).m_OnClick;
                                  pUVar7 = (UnityEngine_Events_UnityAction_o *)
                                           il2cpp_codegen_object_new
                                                     (_UnityEngine_Events_UnityAction_TypeInfo);
                                  UnityEngine_Events_UnityAction___ctor();
                                  if (pUVar11 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                                    UnityEngine_Events_UnityEvent__AddListener
                                              (pUVar11,pUVar7,(MethodInfo *)0x0);
                                    pUVar9 = (__this->fields)._topArrow;
                                    if (pUVar9 != (UnityEngine_UI_Button_o *)0x0) {
                                      UVar12 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                                                         ((UnityEngine_Component_o *)pUVar9,
                                                          (MethodInfo_F0B840 *)
                                                          &stack0xffffffffffffffc8);
                                      (__this->fields)._inventoryButton =
                                           (InventoryButton_o *)pUStack_38;
                                      if (pUStack_38 != (UnityEngine_UI_Button_o *)0x0) {
                                        a = *(System_Delegate_o **)
                                             &(pUStack_38->fields).super.m_EnableCalled;
                                        pSVar8 = (System_Delegate_o *)
                                                 il2cpp_codegen_object_new
                                                           (_DAT_01edb680,UVar12.monitor);
                                        method_01 = (MethodInfo *)0x0;
                                        System_Action___ctor();
                                        pSVar8 = System_Delegate__Combine
                                                           (a,pSVar8,(MethodInfo *)0x0);
                                        pSVar1 = _DAT_01edb680;
                                        if (pSVar8 == (System_Delegate_o *)0x0) {
                                          *(undefined8 *)&(pUStack_38->fields).super.m_EnableCalled
                                               = 0;
                                        }
                                        else {
                                          if (pSVar8->klass != _DAT_01edb680) {
LAB_00e4efc4:
                    /* WARNING: Subroutine does not return */
                                            il2cpp_codegen_raise_invalid_cast_exception();
                                          }
                                          *(System_Delegate_o **)
                                           &(pUStack_38->fields).super.m_EnableCalled = pSVar8;
                                          if (pSVar8->klass != pSVar1) goto LAB_00e4efc4;
                                        }
                                        pUVar6 = (__this->fields)._iceMaterial;
                                        if (pUVar6 != (UnityEngine_Material_o *)0x0) {
                                          e = (InventoryEventArgs_o *)0x0;
                                          UnityEngine_Material__SetFloat
                                                    (pUVar6,_StringLiteral_10946,1.0,
                                                     (MethodInfo *)0x0);
                                          HUD__UpdateInventory(__this,sender,e,method_01);
                                          return;
                                        }
                                      }
                                    }
                                  }
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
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



// ===== HUD$$UpdateInventory  @ VA 0xE4F00C (file offset 0xE4B00C)
// il2cpp signature: void HUD__UpdateInventory (HUD_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__UpdateInventory
               (HUD_o *__this,Il2CppObject *sender,InventoryEventArgs_o *e,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  System_Collections_Generic_List_TSource__o *source;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_array *source_00;
  System_Linq_IOrderedEnumerable_TSource__o *source_01;
  System_Collections_Generic_List_TSource__o *__this_00;
  System_Collections_Generic_List_TSource__o *__this_01;
  UnityEngine_UI_Button_o *pUVar2;
  int iVar3;
  int iVar4;
  UnityEngine_Transform_o *__this_02;
  System_Collections_Generic_IEnumerable_TSource__o *pSVar5;
  System_Func_TSource__bool__o *predicate;
  System_Func_TSource__TKey__o *keySelector;
  InventoryCell_o *inventoryItem;
  InventoryCell_o *pIStack_58;
  
  if ((bRam000000000205a2bf & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentsInChildren<ItemDragAndDropHandler>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_OrderBy<ItemDragAndDropHandler,_string>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Skip<InventoryCell>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_ToList<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_ToList<ItemDragAndDropHandler>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Where<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ac8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ad8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<InventoryCell>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<ItemDragAndDropHandler>_get_Count__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<ItemDragAndDropHandler>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<InventoryCell>_get_Item__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_<>c_<UpdateInventory>b__40_0__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_<>c_<UpdateInventory>b__40_1__);
    il2cpp_codegen_initialize_runtime_metadata(&HUD_<>c_TypeInfo);
    bRam000000000205a2bf = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[4].klass != (Il2CppClass *)0x0)) {
    pSVar5 = (System_Collections_Generic_IEnumerable_TSource__o *)
             ((pIVar1[4].klass)->_1).byval_arg.data;
    if (*(int *)(_HUD_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    predicate = *(System_Func_TSource__bool__o **)(*(long *)(_HUD_<>c_TypeInfo + 0xb8) + 8);
    if (predicate == (System_Func_TSource__bool__o *)0x0) {
      if (*(int *)(_HUD_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7ac8);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      *(System_Func_TSource__bool__o **)(*(long *)(_HUD_<>c_TypeInfo + 0xb8) + 8) = predicate;
    }
    pSVar5 = System_Linq_Enumerable__Where<__Il2CppFullySharedGenericType>
                       (pSVar5,predicate,_Method_System_Linq_Enumerable_Where<InventoryCell>__);
    source = System_Linq_Enumerable__ToList<__Il2CppFullySharedGenericType>
                       (pSVar5,_Method_System_Linq_Enumerable_ToList<InventoryCell>__);
    __this_02 = (__this->fields).inventory;
    if (__this_02 != (UnityEngine_Transform_o *)0x0) {
      source_00 = UnityEngine_Component__GetComponentsInChildren<__Il2CppFullySharedGenericType>
                            ((UnityEngine_Component_o *)__this_02,
                             _Method_UnityEngine_Component_GetComponentsInChildren<ItemDragAndDropHandler>__
                            );
      if (*(int *)(_HUD_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_HUD_<>c_TypeInfo);
      }
      keySelector = *(System_Func_TSource__TKey__o **)(*(long *)(_HUD_<>c_TypeInfo + 0xb8) + 0x10);
      if (keySelector == (System_Func_TSource__TKey__o *)0x0) {
        if (*(int *)(_HUD_<>c_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(_HUD_<>c_TypeInfo);
        }
        keySelector = (System_Func_TSource__TKey__o *)il2cpp_codegen_object_new(_DAT_01ed7ad8);
        System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
        *(System_Func_TSource__TKey__o **)(*(long *)(_HUD_<>c_TypeInfo + 0xb8) + 0x10) = keySelector
        ;
      }
      source_01 = System_Linq_Enumerable__OrderBy<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>
                            ((System_Collections_Generic_IEnumerable_TSource__o *)source_00,
                             keySelector,
                             _Method_System_Linq_Enumerable_OrderBy<ItemDragAndDropHandler,_string>__
                            );
      __this_00 = System_Linq_Enumerable__ToList<__Il2CppFullySharedGenericType>
                            ((System_Collections_Generic_IEnumerable_TSource__o *)source_01,
                             _Method_System_Linq_Enumerable_ToList<ItemDragAndDropHandler>__);
      iVar3 = (__this->fields)._startItemIndex;
      if (iVar3 < 1) {
        if (source == (System_Collections_Generic_List_TSource__o *)0x0) goto LAB_00e4f3d4;
      }
      else {
        if (source == (System_Collections_Generic_List_TSource__o *)0x0) goto LAB_00e4f3d4;
        if (iVar3 == (source->fields)._size) {
          iVar3 = iVar3 - (__this->fields)._slotsCount;
          (__this->fields)._startItemIndex = iVar3;
        }
      }
      if (__this_00 != (System_Collections_Generic_List_TSource__o *)0x0) {
        iVar4 = (__this_00->fields)._size;
        __this_01 = source;
        if (iVar4 < (source->fields)._size) {
          pSVar5 = System_Linq_Enumerable__Skip<__Il2CppFullySharedGenericType>
                             ((System_Collections_Generic_IEnumerable_TSource__o *)source,iVar3,
                              _Method_System_Linq_Enumerable_Skip<InventoryCell>__);
          __this_01 = System_Linq_Enumerable__ToList<__Il2CppFullySharedGenericType>
                                (pSVar5,_Method_System_Linq_Enumerable_ToList<InventoryCell>__);
          iVar4 = (__this_00->fields)._size;
        }
        if (0 < iVar4) {
          if (__this_01 == (System_Collections_Generic_List_TSource__o *)0x0) goto LAB_00e4f3d4;
          iVar3 = 0;
          do {
            if (iVar3 < (__this_01->fields)._size) {
              System_Collections_Generic_List<__Il2CppFullySharedGenericType>__get_Item
                        ((System_Collections_Generic_List_T__o *)__this_01,iVar3,
                         (MethodInfo_10161CC *)&pIStack_58);
              inventoryItem = pIStack_58;
            }
            else {
              inventoryItem = (InventoryCell_o *)0x0;
            }
            System_Collections_Generic_List<__Il2CppFullySharedGenericType>__get_Item
                      ((System_Collections_Generic_List_T__o *)__this_00,iVar3,
                       (MethodInfo_10161CC *)&pIStack_58);
            if (pIStack_58 == (InventoryCell_o *)0x0) goto LAB_00e4f3d4;
            ItemDragAndDropHandler__SetInventoryItem
                      ((ItemDragAndDropHandler_o *)pIStack_58,inventoryItem,(MethodInfo *)0x0);
            iVar3 = iVar3 + 1;
          } while (iVar3 < (__this_00->fields)._size);
        }
        pUVar2 = (__this->fields)._leftArrow;
        if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
          UnityEngine_UI_Selectable__set_interactable
                    ((UnityEngine_UI_Selectable_o *)pUVar2,0 < (__this->fields)._startItemIndex,
                     (MethodInfo *)0x0);
          pUVar2 = (__this->fields)._rightArrow;
          if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
            UnityEngine_UI_Selectable__set_interactable
                      ((UnityEngine_UI_Selectable_o *)pUVar2,
                       (__this_00->fields)._size <
                       (source->fields)._size - (__this->fields)._startItemIndex,(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
LAB_00e4f3d4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD$$InventoryItemAdded  @ VA 0xE4F3D8 (file offset 0xE4B3D8)
// il2cpp signature: void HUD__InventoryItemAdded (HUD_o* __this, Il2CppObject* sender, InventoryEventArgs_o* e, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__InventoryItemAdded
               (HUD_o *__this,Il2CppObject *sender,InventoryEventArgs_o *e,MethodInfo *method)

{
  Il2CppObject *extraout_x1;
  Il2CppObject *extraout_x1_00;
  Il2CppObject *extraout_x1_01;
  Il2CppObject *extraout_x1_02;
  Il2CppObject *sender_00;
  MethodInfo_F25B98 *in_x4;
  EventManager_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  MethodInfo *method_00;
  
  if ((bRam000000000205a2bb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a2bb = 1;
    sender = extraout_x1;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,sender);
    sender = extraout_x1_00;
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
    sender = extraout_x1_01;
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5a0,sender);
    sender = extraout_x1_02;
  }
  __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,sender);
  }
  if (((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (e != (InventoryEventArgs_o *)0x0)) &&
     (__this_00 != (EventManager_o *)0x0)) {
    eventParam.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(e->fields).Item;
    eventParam.monitor = _Method_EventManager_SendEvent<InventoryCell>__;
    method_00 = _Method_EventManager_SendEvent<InventoryCell>__;
    EventManager__SendEvent<__Il2CppFullySharedGenericType>
              (__this_00,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x70),eventParam,
               in_x4);
    HUD__UpdateInventory(__this,sender_00,(InventoryEventArgs_o *)eventParam.klass,method_00);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD$$InventoryItemRemoved  @ VA 0xE4F4E0 (file offset 0xE4B4E0)
// il2cpp signature: void HUD__InventoryItemRemoved (HUD_o* __this, Il2CppObject* sender, InventoryEventArgs_o* e, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__InventoryItemRemoved
               (HUD_o *__this,Il2CppObject *sender,InventoryEventArgs_o *e,MethodInfo *method)

{
  HUD__UpdateInventory(__this,sender,e,method);
  return;
}



// ===== HUD$$TopArrowOnSwipe  @ VA 0xE4F4E4 (file offset 0xE4B4E4)
// il2cpp signature: void HUD__TopArrowOnSwipe (HUD_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__TopArrowOnSwipe(HUD_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  if ((__this->fields)._panelIsMoving != false) {
    return;
  }
  routine = HUD__MovePanel(__this,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== HUD$$MovePanel  @ VA 0xE4F510 (file offset 0xE4B510)
// il2cpp signature: System_Collections_IEnumerator_o* HUD__MovePanel (HUD_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * HUD__MovePanel(HUD_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a2bc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&HUD_<MovePanel>d__37_TypeInfo);
    bRam000000000205a2bc = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_HUD_<MovePanel>d__37_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== HUD.<MovePanel>d__37$$.ctor  @ VA 0xE4F570 (file offset 0xE4B570)
// il2cpp signature: void HUD__MovePanel_d__37___ctor (HUD__MovePanel_d__37_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<MovePanel>d__37___ctor
               (HUD__MovePanel_d__37_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== HUD$$LeftArrowOnClick  @ VA 0xE4F598 (file offset 0xE4B598)
// il2cpp signature: void HUD__LeftArrowOnClick (HUD_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__LeftArrowOnClick(HUD_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *extraout_x1;
  InventoryEventArgs_o *in_x2;
  MethodInfo *in_x3;
  UnityEngine_UI_Button_o *__this_00;
  Il2CppClass *__this_01;
  
  if ((bRam000000000205a2bd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8089);
    bRam000000000205a2bd = 1;
    method = extraout_x1;
  }
  (__this->fields)._startItemIndex = (__this->fields)._startItemIndex - (__this->fields)._slotsCount
  ;
  HUD__UpdateInventory(__this,(Il2CppObject *)method,in_x2,in_x3);
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     (__this_00 = (__this->fields)._leftArrow, __this_00 != (UnityEngine_UI_Button_o *)0x0)) {
    __this_01 = pIVar1[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    if (__this_01 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_01,_StringLiteral_8089,sourceObject,false,
                         (MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD$$RightArrowOnClick  @ VA 0xE4F644 (file offset 0xE4B644)
// il2cpp signature: void HUD__RightArrowOnClick (HUD_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__RightArrowOnClick(HUD_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *extraout_x1;
  InventoryEventArgs_o *in_x2;
  MethodInfo *in_x3;
  UnityEngine_UI_Button_o *__this_00;
  Il2CppClass *__this_01;
  
  if ((bRam000000000205a2be & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8089);
    bRam000000000205a2be = 1;
    method = extraout_x1;
  }
  (__this->fields)._startItemIndex = (__this->fields)._slotsCount + (__this->fields)._startItemIndex
  ;
  HUD__UpdateInventory(__this,(Il2CppObject *)method,in_x2,in_x3);
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     (__this_00 = (__this->fields)._rightArrow, __this_00 != (UnityEngine_UI_Button_o *)0x0)) {
    __this_01 = pIVar1[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    if (__this_01 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_01,_StringLiteral_8089,sourceObject,false,
                         (MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD$$OnApplicationQuit  @ VA 0xE4F6F0 (file offset 0xE4B6F0)
// il2cpp signature: void HUD__OnApplicationQuit (HUD_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnApplicationQuit(HUD_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== HUD$$OnEnable  @ VA 0xE4F6FC (file offset 0xE4B6FC)
// il2cpp signature: void HUD__OnEnable (HUD_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnEnable(HUD_o *__this,MethodInfo *method)

{
  System_Action_T__o *pSVar1;
  System_Action_o *pSVar2;
  MethodInfo *extraout_x1;
  long lVar3;
  EventManager_o *pEVar4;
  System_String_o *pSVar5;
  
  if ((bRam000000000205a2c0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c40);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5ce0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d38);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d28);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5ca8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<FinalType>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<HiddenObject>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<int>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<InventoryCell>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnAfterTakeItem__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnExtraLife__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnFreezing__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnPlayerDies__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnShowPerks__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnTakeGold__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnTakeHiddenItem__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnTakeItem__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnTentAttack__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnVictory__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnVisibleAttackButton__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnVisibleCircle__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnVisibleHUD__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnVisibleHintTraining__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_ShowGhostAds__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_TopArrowOnSwipe__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_UpdateInventory__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5007);
    bRam000000000205a2c0 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_5007,(MethodInfo *)0x0);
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
  pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x10);
    pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar4 != (EventManager_o *)0x0) {
      EventManager__StartListening<__Il2CppFullySharedGenericType>
                (pEVar4,pSVar5,pSVar1,_Method_EventManager_StartListening<bool>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
        pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x70);
        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d38);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pEVar4 != (EventManager_o *)0x0) {
          EventManager__StartListening<__Il2CppFullySharedGenericType>
                    (pEVar4,pSVar5,pSVar1,_Method_EventManager_StartListening<InventoryCell>__);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
            pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x78);
            pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
            pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5ce0);
            System_Action<__Il2CppFullySharedGenericType>___ctor();
            if (pEVar4 != (EventManager_o *)0x0) {
              EventManager__StartListening<__Il2CppFullySharedGenericType>
                        (pEVar4,pSVar5,pSVar1,_Method_EventManager_StartListening<HiddenObject>__);
              if (cRam000000000205a0cb == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                cRam000000000205a0cb = '\x01';
              }
              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x80);
                pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d28);
                System_Action<__Il2CppFullySharedGenericType>___ctor();
                if (pEVar4 != (EventManager_o *)0x0) {
                  EventManager__StartListening<__Il2CppFullySharedGenericType>
                            (pEVar4,pSVar5,pSVar1,_Method_EventManager_StartListening<int>__);
                  if (cRam000000000205a0cb == '\0') {
                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                    cRam000000000205a0cb = '\x01';
                  }
                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                    il2cpp_codegen_runtime_class_init();
                  }
                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
                  if (lVar3 != 0) {
                    pSVar5 = *(System_String_o **)(lVar3 + 0x48);
                    pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                    pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d38);
                    System_Action<__Il2CppFullySharedGenericType>___ctor();
                    if (pEVar4 != (EventManager_o *)0x0) {
                      EventManager__StartListening<__Il2CppFullySharedGenericType>
                                (pEVar4,pSVar5,pSVar1,
                                 _Method_EventManager_StartListening<InventoryCell>__);
                      if (cRam000000000205a0cb == '\0') {
                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                        cRam000000000205a0cb = '\x01';
                      }
                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                        pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0xa0);
                        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                        pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
                        System_Action<__Il2CppFullySharedGenericType>___ctor();
                        if (pEVar4 != (EventManager_o *)0x0) {
                          EventManager__StartListening<__Il2CppFullySharedGenericType>
                                    (pEVar4,pSVar5,pSVar1,
                                     _Method_EventManager_StartListening<bool>__);
                          if (cRam000000000205a0cb == '\0') {
                            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                            cRam000000000205a0cb = '\x01';
                          }
                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                            il2cpp_codegen_runtime_class_init();
                          }
                          if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                            pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x98)
                            ;
                            pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                            pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                            System_Action___ctor();
                            if (pEVar4 != (EventManager_o *)0x0) {
                              EventManager__StartListening(pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                              if (cRam000000000205a0cb == '\0') {
                                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                cRam000000000205a0cb = '\x01';
                              }
                              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                il2cpp_codegen_runtime_class_init();
                              }
                              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                pSVar5 = *(System_String_o **)
                                          (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x58);
                                pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680)
                                ;
                                System_Action___ctor();
                                if (pEVar4 != (EventManager_o *)0x0) {
                                  EventManager__StartListening
                                            (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                  if (cRam000000000205a0cb == '\0') {
                                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                    cRam000000000205a0cb = '\x01';
                                  }
                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                    il2cpp_codegen_runtime_class_init();
                                  }
                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                                  if (lVar3 != 0) {
                                    pSVar5 = *(System_String_o **)(lVar3 + 0x28);
                                    pEVar4 = (EventManager_o *)
                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                    pSVar2 = (System_Action_o *)
                                             il2cpp_codegen_object_new(_DAT_01edb680);
                                    System_Action___ctor();
                                    if (pEVar4 != (EventManager_o *)0x0) {
                                      EventManager__StartListening
                                                (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                      if (cRam000000000205a0cb == '\0') {
                                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                        cRam000000000205a0cb = '\x01';
                                      }
                                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                        il2cpp_codegen_runtime_class_init();
                                      }
                                      lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                                      if (lVar3 != 0) {
                                        pSVar5 = *(System_String_o **)(lVar3 + 0xb8);
                                        pEVar4 = (EventManager_o *)
                                                 **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                        pSVar2 = (System_Action_o *)
                                                 il2cpp_codegen_object_new(_DAT_01edb680);
                                        System_Action___ctor();
                                        if (pEVar4 != (EventManager_o *)0x0) {
                                          EventManager__StartListening
                                                    (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                          if (cRam000000000205a0cb == '\0') {
                                            il2cpp_codegen_initialize_runtime_metadata
                                                      (&DAT_01edd5a0);
                                            cRam000000000205a0cb = '\x01';
                                          }
                                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                            il2cpp_codegen_runtime_class_init();
                                          }
                                          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                                          if (lVar3 != 0) {
                                            pSVar5 = *(System_String_o **)(lVar3 + 0xc0);
                                            pEVar4 = (EventManager_o *)
                                                     **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                            pSVar2 = (System_Action_o *)
                                                     il2cpp_codegen_object_new(_DAT_01edb680);
                                            System_Action___ctor();
                                            if (pEVar4 != (EventManager_o *)0x0) {
                                              EventManager__StartListening
                                                        (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                              if (cRam000000000205a0cb == '\0') {
                                                il2cpp_codegen_initialize_runtime_metadata
                                                          (&DAT_01edd5a0);
                                                cRam000000000205a0cb = '\x01';
                                              }
                                              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                il2cpp_codegen_runtime_class_init();
                                              }
                                              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                                pSVar5 = *(System_String_o **)
                                                          (**(long **)(_DAT_01edd5d8 + 0xb8) + 0xb0)
                                                ;
                                                pEVar4 = (EventManager_o *)
                                                         **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                                pSVar2 = (System_Action_o *)
                                                         il2cpp_codegen_object_new(_DAT_01edb680);
                                                System_Action___ctor();
                                                if (pEVar4 != (EventManager_o *)0x0) {
                                                  EventManager__StartListening
                                                            (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0)
                                                  ;
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8)
                                                                   + 0x10);
                                                  if (lVar3 != 0) {
                                                    pSVar5 = *(System_String_o **)(lVar3 + 0x88);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar1 = (System_Action_T__o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01ed5ca8);
                                                                                                        
                                                  System_Action<__Il2CppFullySharedGenericType>___ctor
                                                            ();
                                                  if (pEVar4 != (EventManager_o *)0x0) {
                                                                                                        
                                                  EventManager__StartListening<__Il2CppFullySharedGenericType>
                                                            (pEVar4,pSVar5,pSVar1,
                                                                                                                          
                                                  _Method_EventManager_StartListening<FinalType>__);
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8)
                                                                   + 8);
                                                  if (lVar3 != 0) {
                                                    pSVar5 = *(System_String_o **)(lVar3 + 0x100);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar1 = (System_Action_T__o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01ed5c40);
                                                                                                        
                                                  System_Action<__Il2CppFullySharedGenericType>___ctor
                                                            ();
                                                  if (pEVar4 != (EventManager_o *)0x0) {
                                                                                                        
                                                  EventManager__StartListening<__Il2CppFullySharedGenericType>
                                                            (pEVar4,pSVar5,pSVar1,
                                                                                                                          
                                                  _Method_EventManager_StartListening<bool>__);
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8)
                                                                   + 8);
                                                  if (lVar3 != 0) {
                                                    pSVar5 = *(System_String_o **)(lVar3 + 0xe0);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar1 = (System_Action_T__o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01ed5c40);
                                                                                                        
                                                  System_Action<__Il2CppFullySharedGenericType>___ctor
                                                            ();
                                                  if (pEVar4 != (EventManager_o *)0x0) {
                                                                                                        
                                                  EventManager__StartListening<__Il2CppFullySharedGenericType>
                                                            (pEVar4,pSVar5,pSVar1,
                                                                                                                          
                                                  _Method_EventManager_StartListening<bool>__);
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8)
                                                                   + 8);
                                                  if (lVar3 != 0) {
                                                    pSVar5 = *(System_String_o **)(lVar3 + 0x40);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar1 = (System_Action_T__o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01ed5c40);
                                                                                                        
                                                  System_Action<__Il2CppFullySharedGenericType>___ctor
                                                            ();
                                                  if (pEVar4 != (EventManager_o *)0x0) {
                                                                                                        
                                                  EventManager__StartListening<__Il2CppFullySharedGenericType>
                                                            (pEVar4,pSVar5,pSVar1,
                                                                                                                          
                                                  _Method_EventManager_StartListening<bool>__);
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8)
                                                                   + 0x10);
                                                  if (lVar3 != 0) {
                                                    pSVar5 = *(System_String_o **)(lVar3 + 0xf0);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar2 = (System_Action_o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01edb680);
                                                    System_Action___ctor();
                                                    if (pEVar4 != (EventManager_o *)0x0) {
                                                      EventManager__StartListening
                                                                (pEVar4,pSVar5,pSVar2,
                                                                 (MethodInfo *)0x0);
                                                      return;
                                                    }
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                }
                                              }
                                            }
                                          }
                                        }
                                      }
                                    }
                                  }
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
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



// ===== HUD$$OnDisable  @ VA 0xE5028C (file offset 0xE4C28C)
// il2cpp signature: void HUD__OnDisable (HUD_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnDisable(HUD_o *__this,MethodInfo *method)

{
  System_Action_T__o *pSVar1;
  System_Action_o *pSVar2;
  MethodInfo *extraout_x1;
  long lVar3;
  EventManager_o *pEVar4;
  System_String_o *pSVar5;
  
  if ((bRam000000000205a2c1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c40);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5ce0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d38);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d28);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5ca8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<FinalType>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<HiddenObject>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<int>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnAfterTakeItem__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnExtraLife__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnFreezing__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnPlayerDies__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnShowPerks__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnTakeGold__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnTakeHiddenItem__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnTakeItem__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnTentAttack__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnVictory__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnVisibleAttackButton__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnVisibleCircle__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnVisibleHUD__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_OnVisibleHintTraining__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_ShowGhostAds__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_TopArrowOnSwipe__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_UpdateInventory__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5006);
    bRam000000000205a2c1 = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_5006,(MethodInfo *)0x0);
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
  pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x10);
    pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar4 != (EventManager_o *)0x0) {
      EventManager__StopListening<__Il2CppFullySharedGenericType>
                (pEVar4,pSVar5,pSVar1,_Method_EventManager_StopListening<bool>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
        pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x70);
        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d38);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pEVar4 != (EventManager_o *)0x0) {
          EventManager__StopListening<__Il2CppFullySharedGenericType>
                    (pEVar4,pSVar5,pSVar1,_Method_EventManager_StopListening<InventoryCell>__);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
            pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x78);
            pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
            pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5ce0);
            System_Action<__Il2CppFullySharedGenericType>___ctor();
            if (pEVar4 != (EventManager_o *)0x0) {
              EventManager__StopListening<__Il2CppFullySharedGenericType>
                        (pEVar4,pSVar5,pSVar1,_Method_EventManager_StopListening<HiddenObject>__);
              if (cRam000000000205a0cb == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                cRam000000000205a0cb = '\x01';
              }
              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x80);
                pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d28);
                System_Action<__Il2CppFullySharedGenericType>___ctor();
                if (pEVar4 != (EventManager_o *)0x0) {
                  EventManager__StopListening<__Il2CppFullySharedGenericType>
                            (pEVar4,pSVar5,pSVar1,_Method_EventManager_StopListening<int>__);
                  if (cRam000000000205a0cb == '\0') {
                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                    cRam000000000205a0cb = '\x01';
                  }
                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                    il2cpp_codegen_runtime_class_init();
                  }
                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
                  if (lVar3 != 0) {
                    pSVar5 = *(System_String_o **)(lVar3 + 0x48);
                    pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                    pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d38);
                    System_Action<__Il2CppFullySharedGenericType>___ctor();
                    if (pEVar4 != (EventManager_o *)0x0) {
                      EventManager__StopListening<__Il2CppFullySharedGenericType>
                                (pEVar4,pSVar5,pSVar1,
                                 _Method_EventManager_StopListening<InventoryCell>__);
                      if (cRam000000000205a0cb == '\0') {
                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                        cRam000000000205a0cb = '\x01';
                      }
                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                        pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0xa0);
                        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                        pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5c40);
                        System_Action<__Il2CppFullySharedGenericType>___ctor();
                        if (pEVar4 != (EventManager_o *)0x0) {
                          EventManager__StopListening<__Il2CppFullySharedGenericType>
                                    (pEVar4,pSVar5,pSVar1,_Method_EventManager_StopListening<bool>__
                                    );
                          if (cRam000000000205a0cb == '\0') {
                            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                            cRam000000000205a0cb = '\x01';
                          }
                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                            il2cpp_codegen_runtime_class_init();
                          }
                          if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                            pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x98)
                            ;
                            pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                            pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                            System_Action___ctor();
                            if (pEVar4 != (EventManager_o *)0x0) {
                              EventManager__StopListening(pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                              if (cRam000000000205a0cb == '\0') {
                                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                cRam000000000205a0cb = '\x01';
                              }
                              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                il2cpp_codegen_runtime_class_init();
                              }
                              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                pSVar5 = *(System_String_o **)
                                          (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x58);
                                pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680)
                                ;
                                System_Action___ctor();
                                if (pEVar4 != (EventManager_o *)0x0) {
                                  EventManager__StopListening
                                            (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                  if (cRam000000000205a0cb == '\0') {
                                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                    cRam000000000205a0cb = '\x01';
                                  }
                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                    il2cpp_codegen_runtime_class_init();
                                  }
                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                                  if (lVar3 != 0) {
                                    pSVar5 = *(System_String_o **)(lVar3 + 0x28);
                                    pEVar4 = (EventManager_o *)
                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                    pSVar2 = (System_Action_o *)
                                             il2cpp_codegen_object_new(_DAT_01edb680);
                                    System_Action___ctor();
                                    if (pEVar4 != (EventManager_o *)0x0) {
                                      EventManager__StopListening
                                                (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                      if (cRam000000000205a0cb == '\0') {
                                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                        cRam000000000205a0cb = '\x01';
                                      }
                                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                        il2cpp_codegen_runtime_class_init();
                                      }
                                      lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                                      if (lVar3 != 0) {
                                        pSVar5 = *(System_String_o **)(lVar3 + 0xb8);
                                        pEVar4 = (EventManager_o *)
                                                 **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                        pSVar2 = (System_Action_o *)
                                                 il2cpp_codegen_object_new(_DAT_01edb680);
                                        System_Action___ctor();
                                        if (pEVar4 != (EventManager_o *)0x0) {
                                          EventManager__StopListening
                                                    (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                          if (cRam000000000205a0cb == '\0') {
                                            il2cpp_codegen_initialize_runtime_metadata
                                                      (&DAT_01edd5a0);
                                            cRam000000000205a0cb = '\x01';
                                          }
                                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                            il2cpp_codegen_runtime_class_init();
                                          }
                                          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                                          if (lVar3 != 0) {
                                            pSVar5 = *(System_String_o **)(lVar3 + 0xc0);
                                            pEVar4 = (EventManager_o *)
                                                     **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                            pSVar2 = (System_Action_o *)
                                                     il2cpp_codegen_object_new(_DAT_01edb680);
                                            System_Action___ctor();
                                            if (pEVar4 != (EventManager_o *)0x0) {
                                              EventManager__StopListening
                                                        (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                              if (cRam000000000205a0cb == '\0') {
                                                il2cpp_codegen_initialize_runtime_metadata
                                                          (&DAT_01edd5a0);
                                                cRam000000000205a0cb = '\x01';
                                              }
                                              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                il2cpp_codegen_runtime_class_init();
                                              }
                                              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                                pSVar5 = *(System_String_o **)
                                                          (**(long **)(_DAT_01edd5d8 + 0xb8) + 0xb0)
                                                ;
                                                pEVar4 = (EventManager_o *)
                                                         **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                                pSVar2 = (System_Action_o *)
                                                         il2cpp_codegen_object_new(_DAT_01edb680);
                                                System_Action___ctor();
                                                if (pEVar4 != (EventManager_o *)0x0) {
                                                  EventManager__StopListening
                                                            (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0)
                                                  ;
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8)
                                                                   + 0x10);
                                                  if (lVar3 != 0) {
                                                    pSVar5 = *(System_String_o **)(lVar3 + 0x88);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar1 = (System_Action_T__o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01ed5ca8);
                                                                                                        
                                                  System_Action<__Il2CppFullySharedGenericType>___ctor
                                                            ();
                                                  if (pEVar4 != (EventManager_o *)0x0) {
                                                                                                        
                                                  EventManager__StopListening<__Il2CppFullySharedGenericType>
                                                            (pEVar4,pSVar5,pSVar1,
                                                                                                                          
                                                  _Method_EventManager_StopListening<FinalType>__);
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8)
                                                                   + 8);
                                                  if (lVar3 != 0) {
                                                    pSVar5 = *(System_String_o **)(lVar3 + 0x100);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar1 = (System_Action_T__o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01ed5c40);
                                                                                                        
                                                  System_Action<__Il2CppFullySharedGenericType>___ctor
                                                            ();
                                                  if (pEVar4 != (EventManager_o *)0x0) {
                                                                                                        
                                                  EventManager__StopListening<__Il2CppFullySharedGenericType>
                                                            (pEVar4,pSVar5,pSVar1,
                                                                                                                          
                                                  _Method_EventManager_StopListening<bool>__);
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8)
                                                                   + 8);
                                                  if (lVar3 != 0) {
                                                    pSVar5 = *(System_String_o **)(lVar3 + 0xe0);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar1 = (System_Action_T__o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01ed5c40);
                                                                                                        
                                                  System_Action<__Il2CppFullySharedGenericType>___ctor
                                                            ();
                                                  if (pEVar4 != (EventManager_o *)0x0) {
                                                                                                        
                                                  EventManager__StopListening<__Il2CppFullySharedGenericType>
                                                            (pEVar4,pSVar5,pSVar1,
                                                                                                                          
                                                  _Method_EventManager_StopListening<bool>__);
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8)
                                                                   + 8);
                                                  if (lVar3 != 0) {
                                                    pSVar5 = *(System_String_o **)(lVar3 + 0x40);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar1 = (System_Action_T__o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01ed5c40);
                                                                                                        
                                                  System_Action<__Il2CppFullySharedGenericType>___ctor
                                                            ();
                                                  if (pEVar4 != (EventManager_o *)0x0) {
                                                                                                        
                                                  EventManager__StopListening<__Il2CppFullySharedGenericType>
                                                            (pEVar4,pSVar5,pSVar1,
                                                                                                                          
                                                  _Method_EventManager_StopListening<bool>__);
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8)
                                                                   + 0x10);
                                                  if (lVar3 != 0) {
                                                    pSVar5 = *(System_String_o **)(lVar3 + 0xf0);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar2 = (System_Action_o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01edb680);
                                                    System_Action___ctor();
                                                    if (pEVar4 != (EventManager_o *)0x0) {
                                                      EventManager__StopListening
                                                                (pEVar4,pSVar5,pSVar2,
                                                                 (MethodInfo *)0x0);
                                                      return;
                                                    }
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                }
                                              }
                                            }
                                          }
                                        }
                                      }
                                    }
                                  }
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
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



// ===== HUD$$ShowGhostAds  @ VA 0xE50E40 (file offset 0xE4CE40)
// il2cpp signature: void HUD__ShowGhostAds (HUD_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__ShowGhostAds(HUD_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  routine = HUD__ShowGhostAdsAfterText(__this,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== HUD$$ShowGhostAdsAfterText  @ VA 0xE50E60 (file offset 0xE4CE60)
// il2cpp signature: System_Collections_IEnumerator_o* HUD__ShowGhostAdsAfterText (HUD_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * HUD__ShowGhostAdsAfterText(HUD_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a2c2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&HUD_<ShowGhostAdsAfterText>d__45_TypeInfo);
    bRam000000000205a2c2 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_HUD_<ShowGhostAdsAfterText>d__45_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== HUD.<ShowGhostAdsAfterText>d__45$$.ctor  @ VA 0xE50EC0 (file offset 0xE4CEC0)
// il2cpp signature: void HUD__ShowGhostAdsAfterText_d__45___ctor (HUD__ShowGhostAdsAfterText_d__45_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<ShowGhostAdsAfterText>d__45___ctor
               (HUD__ShowGhostAdsAfterText_d__45_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== HUD$$OnVisibleHUD  @ VA 0xE50EE8 (file offset 0xE4CEE8)
// il2cpp signature: void HUD__OnVisibleHUD (HUD_o* __this, bool isVisible, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnVisibleHUD(HUD_o *__this,bool isVisible,MethodInfo *method)

{
  UnityEngine_Canvas_o *pUVar1;
  UnityEngine_GameObject_o *__this_00;
  MethodInfo_F25B98 *in_x4;
  long lVar2;
  EventManager_o *__this_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  byte bStack_34;
  
  if ((bRam000000000205a2c3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a2c3 = 1;
  }
  pUVar1 = (__this->fields)._hudCanvas;
  if (pUVar1 != (UnityEngine_Canvas_o *)0x0) {
    UnityEngine_Behaviour__set_enabled
              ((UnityEngine_Behaviour_o *)pUVar1,isVisible,(MethodInfo *)0x0);
    pUVar1 = (__this->fields).buttonsCanvas;
    if (pUVar1 != (UnityEngine_Canvas_o *)0x0) {
      UnityEngine_Behaviour__set_enabled
                ((UnityEngine_Behaviour_o *)pUVar1,isVisible,(MethodInfo *)0x0);
      __this_00 = (__this->fields).coinPanel;
      if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(__this_00,isVisible,(MethodInfo *)0x0);
        if (!isVisible) {
          return;
        }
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
        __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
        }
        lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
        if ((lVar2 != 0) && (__this_01 != (EventManager_o *)0x0)) {
          EventManager__SendEvent(__this_01,*(System_String_o **)(lVar2 + 0xd8),(MethodInfo *)0x0);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
          if ((lVar2 != 0) &&
             ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8) != (EventManager_o *)0x0)) {
            bStack_34 = (__this->fields)._isVisiblePanel ^ 1;
            eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
            eventParam.klass =
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffcc;
            EventManager__SendEvent<__Il2CppFullySharedGenericType>
                      ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8),
                       *(System_String_o **)(lVar2 + 0x48),eventParam,in_x4);
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD$$OnTakeItem  @ VA 0xE51094 (file offset 0xE4D094)
// il2cpp signature: void HUD__OnTakeItem (HUD_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnTakeItem(HUD_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  routine = HUD__ShowItem(__this,item,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== HUD$$ShowItem  @ VA 0xE510B4 (file offset 0xE4D0B4)
// il2cpp signature: System_Collections_IEnumerator_o* HUD__ShowItem (HUD_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
HUD__ShowItem(HUD_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  HUD__ShowItem_d__49_o *__this_00;
  
  if ((bRam000000000205a2c4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&HUD_<ShowItem>d__49_TypeInfo);
    bRam000000000205a2c4 = 1;
  }
  __this_00 = (HUD__ShowItem_d__49_o *)il2cpp_codegen_object_new(_HUD_<ShowItem>d__49_TypeInfo);
  HUD_<ShowItem>d__49___ctor(__this_00,0,(MethodInfo *)0x0);
  if (__this_00 != (HUD__ShowItem_d__49_o *)0x0) {
    (__this_00->fields).__4__this = __this;
    (__this_00->fields).item = item;
    return (System_Collections_IEnumerator_o *)__this_00;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD$$OnVisibleCircle  @ VA 0xE51128 (file offset 0xE4D128)
// il2cpp signature: void HUD__OnVisibleCircle (HUD_o* __this, bool isVisible, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnVisibleCircle(HUD_o *__this,bool isVisible,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_UI_Image_o *pUVar2;
  UnityEngine_GameObject_o *pUVar3;
  UnityEngine_GameObject_o *pUVar4;
  
  pUVar2 = (__this->fields).takePoint;
  if (pUVar2 != (UnityEngine_UI_Image_o *)0x0) {
    pUVar3 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)pUVar2,(MethodInfo *)0x0);
    if (isVisible) {
      pUVar4 = (__this->fields).aim;
      if ((pUVar4 == (UnityEngine_GameObject_o *)0x0) ||
         (pUVar4 = UnityEngine_GameObject__get_gameObject(pUVar4,(MethodInfo *)0x0),
         pUVar4 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e511cc;
      bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar4,(MethodInfo *)0x0);
      bVar1 = !bVar1;
    }
    else {
      bVar1 = false;
    }
    if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar3,bVar1,(MethodInfo *)0x0);
      pUVar2 = (__this->fields).takePoint;
      if (pUVar2 != (UnityEngine_UI_Image_o *)0x0) {
        pUVar4 = (__this->fields).centerPoint;
        pUVar3 = UnityEngine_Component__get_gameObject
                           ((UnityEngine_Component_o *)pUVar2,(MethodInfo *)0x0);
        if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
          bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar3,(MethodInfo *)0x0);
          if (pUVar4 != (UnityEngine_GameObject_o *)0x0) {
            UnityEngine_GameObject__SetActive(pUVar4,(bool)((bVar1 ^ 0xffU) & 1),(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
LAB_00e511cc:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD$$OnTakeHiddenItem  @ VA 0xE511D0 (file offset 0xE4D1D0)
// il2cpp signature: void HUD__OnTakeHiddenItem (HUD_o* __this, HiddenObject_o* item, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnTakeHiddenItem(HUD_o *__this,HiddenObject_o *item,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  routine = HUD__ShowHiddenItem(__this,item,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== HUD$$ShowHiddenItem  @ VA 0xE511F0 (file offset 0xE4D1F0)
// il2cpp signature: System_Collections_IEnumerator_o* HUD__ShowHiddenItem (HUD_o* __this, HiddenObject_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
HUD__ShowHiddenItem(HUD_o *__this,HiddenObject_o *item,MethodInfo *method)

{
  HUD__ShowHiddenItem_d__51_o *__this_00;
  
  if ((bRam000000000205a2c5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&HUD_<ShowHiddenItem>d__51_TypeInfo);
    bRam000000000205a2c5 = 1;
  }
  __this_00 = (HUD__ShowHiddenItem_d__51_o *)
              il2cpp_codegen_object_new(_HUD_<ShowHiddenItem>d__51_TypeInfo);
  HUD_<ShowHiddenItem>d__51___ctor(__this_00,0,(MethodInfo *)0x0);
  if (__this_00 != (HUD__ShowHiddenItem_d__51_o *)0x0) {
    (__this_00->fields).__4__this = __this;
    (__this_00->fields).item = item;
    return (System_Collections_IEnumerator_o *)__this_00;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD$$OnTakeGold  @ VA 0xE51264 (file offset 0xE4D264)
// il2cpp signature: void HUD__OnTakeGold (HUD_o* __this, int32_t coins, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnTakeGold(HUD_o *__this,int32_t coins,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Coroutine_o *pUVar1;
  long lVar2;
  EventManager_o *__this_00;
  
  if ((bRam000000000205a2c6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a2c6 = 1;
  }
  pUVar1 = (__this->fields)._showGold;
  if (pUVar1 != (UnityEngine_Coroutine_o *)0x0) {
    method = (MethodInfo *)0x0;
    UnityEngine_MonoBehaviour__StopCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,pUVar1,(MethodInfo *)0x0);
  }
  routine = HUD__ShowGoldPanel(__this,coins,method);
  pUVar1 = UnityEngine_MonoBehaviour__StartCoroutine
                     ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  lVar2 = _DAT_01edd5a0;
  (__this->fields)._showGold = pUVar1;
  if (*(int *)(lVar2 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(lVar2);
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if ((lVar2 != 0) && (__this_00 != (EventManager_o *)0x0)) {
    EventManager__SendEvent(__this_00,*(System_String_o **)(lVar2 + 0xd8),(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD$$ShowGoldPanel  @ VA 0xE51378 (file offset 0xE4D378)
// il2cpp signature: System_Collections_IEnumerator_o* HUD__ShowGoldPanel (HUD_o* __this, int32_t coins, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
HUD__ShowGoldPanel(HUD_o *__this,int32_t coins,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a2c7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&HUD_<ShowGoldPanel>d__53_TypeInfo);
    bRam000000000205a2c7 = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_HUD_<ShowGoldPanel>d__53_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  *(int32_t *)&__this_00[2].monitor = coins;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== HUD.<ShowGoldPanel>d__53$$.ctor  @ VA 0xE513E8 (file offset 0xE4D3E8)
// il2cpp signature: void HUD__ShowGoldPanel_d__53___ctor (HUD__ShowGoldPanel_d__53_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<ShowGoldPanel>d__53___ctor
               (HUD__ShowGoldPanel_d__53_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== HUD$$OnResumeClick  @ VA 0xE51410 (file offset 0xE4D410)
// il2cpp signature: void HUD__OnResumeClick (HUD_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnResumeClick(HUD_o *__this,MethodInfo *method)

{
  (__this->fields)._resumeAfterItem = true;
  return;
}



// ===== HUD$$OnAfterTakeItem  @ VA 0xE5141C (file offset 0xE4D41C)
// il2cpp signature: void HUD__OnAfterTakeItem (HUD_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnAfterTakeItem(HUD_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  MethodInfo_1053344 *method_00;
  bool bVar1;
  Il2CppObject *pIVar2;
  System_Func_TSource__bool__o *pSVar3;
  InventoryCell_o *pIVar4;
  Il2CppClass *__this_00;
  System_Collections_Generic_IEnumerable_TSource__o *pSVar5;
  InventoryCell_o *pIStack_38;
  
  if ((bRam000000000205a2c8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_FirstOrDefault<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_First<ItemData>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ac8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ad0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edee70);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_<>c_<OnAfterTakeItem>b__55_1__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_HUD_<>c__DisplayClass55_0_<OnAfterTakeItem>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&HUD_<>c__DisplayClass55_0_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&HUD_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6400);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8753);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8282);
    bRam000000000205a2c8 = 1;
  }
  pIVar2 = (Il2CppObject *)il2cpp_codegen_object_new(_HUD_<>c__DisplayClass55_0_TypeInfo);
  System_Object___ctor(pIVar2,(MethodInfo *)0x0);
  if (item == (InventoryCell_o *)0x0) goto LAB_00e51748;
  bVar1 = System_String__op_Inequality
                    ((item->fields).name,(System_String_o *)_StringLiteral_6400,(MethodInfo *)0x0);
  if ((bVar1) &&
     (bVar1 = System_String__op_Inequality
                        ((item->fields).name,(System_String_o *)_StringLiteral_8282,
                         (MethodInfo *)0x0), bVar1)) {
    return;
  }
  bVar1 = System_String__op_Equality
                    ((item->fields).name,(System_String_o *)_StringLiteral_8282,(MethodInfo *)0x0);
  method_00 = _Method_Singleton<GameManager>_get_Instance__;
  if (bVar1) {
    if (pIVar2 == (Il2CppObject *)0x0) goto LAB_00e51748;
    pIVar2[1].klass = _StringLiteral_6400;
    pIVar2 = Singleton<object>__get_Instance(method_00);
    if ((pIVar2 == (Il2CppObject *)0x0) || (pIVar2[8].klass == (Il2CppClass *)0x0))
    goto LAB_00e51748;
    TargetManager__Done((TargetManager_o *)pIVar2[8].klass,_StringLiteral_8753,(MethodInfo *)0x0);
  }
  else {
    if (pIVar2 == (Il2CppObject *)0x0) goto LAB_00e51748;
    pIVar2[1].klass = _StringLiteral_8282;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[4].klass != (Il2CppClass *)0x0)) {
    pSVar5 = (System_Collections_Generic_IEnumerable_TSource__o *)
             ((pIVar2[4].klass)->_1).byval_arg.data;
    pSVar3 = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7ac8);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    System_Linq_Enumerable__FirstOrDefault<__Il2CppFullySharedGenericType>
              (pSVar5,pSVar3,(MethodInfo_F1B3C8 *)&stack0xffffffffffffffc8);
    pIVar4 = pIStack_38;
    if (pIStack_38 == (InventoryCell_o *)0x0) {
      return;
    }
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[4].klass != (Il2CppClass *)0x0)) {
      InventoryManager__RemoveItem((InventoryManager_o *)pIVar2[4].klass,item,(MethodInfo *)0x0);
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[4].klass != (Il2CppClass *)0x0)) {
        InventoryManager__RemoveItem((InventoryManager_o *)pIVar2[4].klass,pIVar4,(MethodInfo *)0x0)
        ;
        pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[4].klass != (Il2CppClass *)0x0)) {
          pSVar5 = (System_Collections_Generic_IEnumerable_TSource__o *)
                   ((pIVar2[4].klass)->_1).namespaze;
          if (*(int *)(_HUD_<>c_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          pSVar3 = *(System_Func_TSource__bool__o **)(*(long *)(_HUD_<>c_TypeInfo + 0xb8) + 0x20);
          if (pSVar3 == (System_Func_TSource__bool__o *)0x0) {
            if (*(int *)(_HUD_<>c_TypeInfo + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            pSVar3 = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7ad0);
            System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
            *(System_Func_TSource__bool__o **)(*(long *)(_HUD_<>c_TypeInfo + 0xb8) + 0x20) = pSVar3;
          }
          System_Linq_Enumerable__First<__Il2CppFullySharedGenericType>
                    (pSVar5,pSVar3,(MethodInfo_F1A9DC *)&stack0xffffffffffffffc8);
          pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if (pIVar2 != (Il2CppObject *)0x0) {
            __this_00 = pIVar2[4].klass;
            pIVar4 = (InventoryCell_o *)il2cpp_codegen_object_new(_DAT_01edee70);
            InventoryCell___ctor(pIVar4,(ItemData_o *)pIStack_38,(MethodInfo *)0x0);
            if (__this_00 != (Il2CppClass *)0x0) {
              InventoryManager__AddItem((InventoryManager_o *)__this_00,pIVar4,(MethodInfo *)0x0);
              return;
            }
          }
        }
      }
    }
  }
LAB_00e51748:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD.<>c__DisplayClass55_0$$.ctor  @ VA 0xE5174C (file offset 0xE4D74C)
// il2cpp signature: void HUD___c__DisplayClass55_0___ctor (HUD___c__DisplayClass55_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<>c__DisplayClass55_0___ctor(HUD___c__DisplayClass55_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== HUD$$OnFreezing  @ VA 0xE51754 (file offset 0xE4D754)
// il2cpp signature: void HUD__OnFreezing (HUD_o* __this, bool isFreezing, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnFreezing(HUD_o *__this,bool isFreezing,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  
  pUVar2 = (__this->fields)._ice;
  if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
    bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
    pUVar2 = (__this->fields)._ice;
    (__this->fields)._isFreezing = isFreezing;
    if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
      if (bVar1) {
        return;
      }
      routine = HUD__StartIceEffect(__this,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD$$StartIceEffect  @ VA 0xE517C4 (file offset 0xE4D7C4)
// il2cpp signature: System_Collections_IEnumerator_o* HUD__StartIceEffect (HUD_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * HUD__StartIceEffect(HUD_o *__this,MethodInfo *method)

{
  HUD__StartIceEffect_d__57_o *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a2c9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&HUD_<StartIceEffect>d__57_TypeInfo);
    bRam000000000205a2c9 = 1;
    method = extraout_x1;
  }
  __this_00 = (HUD__StartIceEffect_d__57_o *)
              il2cpp_codegen_object_new(_HUD_<StartIceEffect>d__57_TypeInfo,method);
  HUD_<StartIceEffect>d__57___ctor(__this_00,0,(MethodInfo *)0x0);
  if (__this_00 != (HUD__StartIceEffect_d__57_o *)0x0) {
    (__this_00->fields).__4__this = __this;
    return (System_Collections_IEnumerator_o *)__this_00;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD$$OnTentAttack  @ VA 0xE5182C (file offset 0xE4D82C)
// il2cpp signature: void HUD__OnTentAttack (HUD_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnTentAttack(HUD_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_UI_Image_o *pUVar2;
  UnityEngine_GameObject_o *pUVar3;
  void *pvVar4;
  void *extraout_x1;
  void *extraout_x1_00;
  UnityEngine_Sprite_o *value;
  long lVar5;
  UnityEngine_Color_o *pUVar6;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar7;
  UnityEngine_UI_Image_o *pUStack_28;
  
  if ((bRam000000000205a2ca & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<BloodScreen>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Image>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a2ca = 1;
  }
  pUVar3 = (__this->fields)._blood;
  if (pUVar3 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e519a8;
  UnityEngine_GameObject__SetActive(pUVar3,true,(MethodInfo *)0x0);
  pUVar3 = (__this->fields)._blood;
  if (pUVar3 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e519a8;
  UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
            (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
  pUVar2 = pUStack_28;
  pUVar3 = (__this->fields)._blood;
  if (pUVar3 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e519a8;
  UVar7 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
  pvVar4 = UVar7.monitor;
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,pvVar4);
    pvVar4 = extraout_x1;
  }
  if (cRam000000000205a0ca == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a0ca = '\x01';
    pvVar4 = extraout_x1_00;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,pvVar4);
  }
  if ((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
     (lVar5 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar5 == 0)) goto LAB_00e519a8;
  iVar1 = *(int *)(lVar5 + 0x20);
  value = (UnityEngine_Sprite_o *)0x0;
  if (iVar1 < 2) {
    if (iVar1 == 0) {
      if (pUVar2 == (UnityEngine_UI_Image_o *)0x0) goto LAB_00e519a8;
      pUVar6 = (UnityEngine_Color_o *)&(pUVar2->fields).super.super.m_SkipLayoutUpdate;
    }
    else {
      if (iVar1 != 1) goto LAB_00e51988;
      if (pUVar2 == (UnityEngine_UI_Image_o *)0x0) goto LAB_00e519a8;
      pUVar6 = (UnityEngine_Color_o *)&(pUVar2->fields).super.super.m_Color.fields.b;
    }
LAB_00e51984:
    value = *(UnityEngine_Sprite_o **)&pUVar6->fields;
  }
  else {
    if (iVar1 - 2U < 2) {
      if (pUVar2 == (UnityEngine_UI_Image_o *)0x0) goto LAB_00e519a8;
      pUVar6 = &(pUVar2->fields).super.super.m_Color;
      goto LAB_00e51984;
    }
    if (iVar1 == 4) {
      if (pUVar2 == (UnityEngine_UI_Image_o *)0x0) goto LAB_00e519a8;
      pUVar6 = (UnityEngine_Color_o *)&(pUVar2->fields).super.super.m_Material;
      goto LAB_00e51984;
    }
  }
LAB_00e51988:
  if (pUStack_28 != (UnityEngine_UI_Image_o *)0x0) {
    UnityEngine_UI_Image__set_sprite(pUStack_28,value,(MethodInfo *)0x0);
    return;
  }
LAB_00e519a8:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD$$OnExtraLife  @ VA 0xE519AC (file offset 0xE4D9AC)
// il2cpp signature: void HUD__OnExtraLife (HUD_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnExtraLife(HUD_o *__this,MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar2;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_28;
  
  if ((bRam000000000205a2cb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<BloodScreen>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Image>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a2cb = 1;
    method = extraout_x1;
  }
  if (*(int *)&(_SettingsManager_TypeInfo->_2).field_0x1c == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)&(_SettingsManager_TypeInfo->_2).field_0x1c == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
  }
                    /* WARNING: Load size is inaccurate */
  __this_00 = _SettingsManager_TypeInfo;
  if (*_SettingsManager_TypeInfo->static_fields != 0) {
    if (*(int *)(*_SettingsManager_TypeInfo->static_fields + 0x18) == 0) {
      return;
    }
    __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(__this->fields)._blood;
    if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
      UnityEngine_GameObject__SetActive
                ((UnityEngine_GameObject_o *)__this_00,true,(MethodInfo *)0x0);
      __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)(__this->fields)._blood;
      if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
        UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                  ((UnityEngine_GameObject_o *)__this_00,
                   (MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
        pUVar1 = pUStack_28;
        __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                    (__this->fields)._blood;
        if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
          UVar2 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                            ((UnityEngine_GameObject_o *)__this_00,
                             (MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
          __this_00 = UVar2.klass;
          if ((pUVar1 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) &&
             (__this_00 = pUStack_28,
             pUStack_28 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0)) {
            UnityEngine_UI_Image__set_sprite
                      ((UnityEngine_UI_Image_o *)pUStack_28,
                       (UnityEngine_Sprite_o *)(pUVar1->_1).byval_arg.data,(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this_00);
}



// ===== HUD$$OnPlayerDies  @ VA 0xE51AD0 (file offset 0xE4DAD0)
// il2cpp signature: void HUD__OnPlayerDies (HUD_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnPlayerDies(HUD_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  UnityEngine_Material_o *__this_00;
  
  if ((bRam000000000205a2cc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10946);
    bRam000000000205a2cc = 1;
  }
  pUVar1 = (__this->fields)._blood;
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
    pUVar1 = (__this->fields)._ice;
    if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
      __this_00 = (__this->fields)._iceMaterial;
      if (__this_00 != (UnityEngine_Material_o *)0x0) {
        UnityEngine_Material__SetFloat(__this_00,_StringLiteral_10946,1.0,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD$$OnVictory  @ VA 0xE51B50 (file offset 0xE4DB50)
// il2cpp signature: void HUD__OnVictory (HUD_o* __this, int32_t final, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnVictory(HUD_o *__this,int32_t final,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  
  __this_00 = (__this->fields)._blood;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,final);
}



// ===== HUD$$OnShowPerks  @ VA 0xE51B6C (file offset 0xE4DB6C)
// il2cpp signature: void HUD__OnShowPerks (HUD_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnShowPerks(HUD_o *__this,MethodInfo *method)

{
  PerkPanel_o *__this_00;
  
  __this_00 = (__this->fields).perkPanel;
  if (__this_00 != (PerkPanel_o *)0x0) {
    PerkPanel__ShowPerks(__this_00,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD$$OnVisibleHintTraining  @ VA 0xE51B84 (file offset 0xE4DB84)
// il2cpp signature: void HUD__OnVisibleHintTraining (HUD_o* __this, bool isVisible, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnVisibleHintTraining(HUD_o *__this,bool isVisible,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *__this_00;
  long lVar2;
  long lVar3;
  EventManager_o *pEVar4;
  float value;
  
  if ((bRam000000000205a2cd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a2cd = 1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8) ==
      (SettingsManager_o *)0x0) goto LAB_00e51f68;
  bVar1 = SettingsManager__get_HintTraining
                    ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8),
                     (MethodInfo *)0x0);
  if (bVar1) {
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
    lVar3 = _DAT_01ee0538;
    if ((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
       (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 == 0)) goto LAB_00e51f68;
    *(undefined1 *)(lVar2 + 0x27) = 0;
  }
  else {
    value = 0.0;
    if (!isVisible) {
      value = 1.0;
    }
    UnityEngine_Time__set_timeScale(value,(MethodInfo *)0x0);
    __this_00 = (__this->fields).hintTraining;
    if (__this_00 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e51f68;
    UnityEngine_GameObject__SetActive(__this_00,isVisible,(MethodInfo *)0x0);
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
    lVar3 = _DAT_01ee0538;
    if ((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
       (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 == 0)) goto LAB_00e51f68;
    *(bool *)(lVar2 + 0x27) = isVisible;
    if (!isVisible) {
      if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (cRam000000000205a0c9 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
        cRam000000000205a0c9 = '\x01';
      }
      if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8) ==
          (SettingsManager_o *)0x0) goto LAB_00e51f68;
      SettingsManager__set_HintTraining
                ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8),true,
                 (MethodInfo *)0x0);
      lVar3 = _DAT_01ee0538;
    }
  }
  if (*(int *)(lVar3 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0ca == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a0ca = '\x01';
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if ((**(long **)(_DAT_01ee0538 + 0xb8) == 0) ||
     (lVar3 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar3 == 0)) goto LAB_00e51f68;
  if (*(char *)(lVar3 + 0x27) == '\0') {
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
    pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
    if ((lVar3 == 0) || (pEVar4 == (EventManager_o *)0x0)) goto LAB_00e51f68;
    EventManager__SendEvent(pEVar4,*(System_String_o **)(lVar3 + 0xb8),(MethodInfo *)0x0);
    if (cRam000000000205a0cb == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
      cRam000000000205a0cb = '\x01';
    }
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
    if ((lVar3 == 0) ||
       ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8) == (EventManager_o *)0x0))
    goto LAB_00e51f68;
    EventManager__SendEvent
              ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8),
               *(System_String_o **)(lVar3 + 0xc0),(MethodInfo *)0x0);
  }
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
  pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if ((lVar3 != 0) && (pEVar4 != (EventManager_o *)0x0)) {
    EventManager__SendEvent(pEVar4,*(System_String_o **)(lVar3 + 0xd8),(MethodInfo *)0x0);
    return;
  }
LAB_00e51f68:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD$$OnVisibleAttackButton  @ VA 0xE51F6C (file offset 0xE4DF6C)
// il2cpp signature: void HUD__OnVisibleAttackButton (HUD_o* __this, bool isVisible, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD__OnVisibleAttackButton(HUD_o *__this,bool isVisible,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  UnityEngine_Transform_o *__this_00;
  UnityEngine_UI_Image_o *__this_01;
  
  pUVar1 = (__this->fields).aim;
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar1,isVisible,(MethodInfo *)0x0);
    __this_00 = (__this->fields).inventory;
    if ((__this_00 != (UnityEngine_Transform_o *)0x0) &&
       (pUVar1 = UnityEngine_Component__get_gameObject
                           ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
       pUVar1 != (UnityEngine_GameObject_o *)0x0)) {
      UnityEngine_GameObject__SetActive(pUVar1,(bool)((isVisible ^ 0xffU) & 1),(MethodInfo *)0x0);
      if ((~isVisible & 1U) != 0) {
        return;
      }
      __this_01 = (__this->fields).takePoint;
      if ((__this_01 != (UnityEngine_UI_Image_o *)0x0) &&
         (pUVar1 = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0),
         pUVar1 != (UnityEngine_GameObject_o *)0x0)) {
        UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD$$.ctor  @ VA 0xE51FF4 (file offset 0xE4DFF4)
// il2cpp signature: void HUD___ctor (HUD_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD___ctor(HUD_o *__this,MethodInfo *method)

{
  (__this->fields)._slotsCount = 5;
  (__this->fields).deathTime = 42.0;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== HUD$$<ShowGhostAdsAfterText>b__45_0  @ VA 0xE5200C (file offset 0xE4E00C)
// il2cpp signature: bool HUD___ShowGhostAdsAfterText_b__45_0 (HUD_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HUD__<ShowGhostAdsAfterText>b__45_0(HUD_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Canvas_o *__this_00;
  
  __this_00 = (__this->fields)._hudCanvas;
  if (__this_00 != (UnityEngine_Canvas_o *)0x0) {
    bVar1 = UnityEngine_Behaviour__get_enabled
                      ((UnityEngine_Behaviour_o *)__this_00,(MethodInfo *)0x0);
    return (bool)((bVar1 ^ 0xffU) & 1);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD.<>c$$.cctor  @ VA 0xE52034 (file offset 0xE4E034)
// il2cpp signature: void HUD___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a2ce & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&HUD_<>c_TypeInfo);
    bRam000000000205a2ce = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_HUD_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_HUD_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== HUD.<>c$$.ctor  @ VA 0xE52090 (file offset 0xE4E090)
// il2cpp signature: void HUD___c___ctor (HUD___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<>c___ctor(HUD___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== HUD.<>c$$<UpdateInventory>b__40_0  @ VA 0xE52098 (file offset 0xE4E098)
// il2cpp signature: bool HUD___c___UpdateInventory_b__40_0 (HUD___c_o* __this, InventoryCell_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HUD_<>c__<UpdateInventory>b__40_0(HUD___c_o *__this,InventoryCell_o *x,MethodInfo *method)

{
  if (x != (InventoryCell_o *)0x0) {
    return (x->fields).notShowInInventory == false;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD.<>c$$<UpdateInventory>b__40_1  @ VA 0xE520B4 (file offset 0xE4E0B4)
// il2cpp signature: System_String_o* HUD___c___UpdateInventory_b__40_1 (HUD___c_o* __this, ItemDragAndDropHandler_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
HUD_<>c__<UpdateInventory>b__40_1(HUD___c_o *__this,ItemDragAndDropHandler_o *x,MethodInfo *method)

{
  System_String_o *pSVar1;
  
  if (x != (ItemDragAndDropHandler_o *)0x0) {
    pSVar1 = UnityEngine_Object__get_name((UnityEngine_Object_o *)x,(MethodInfo *)0x0);
    return pSVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD.<>c$$<ShowHiddenItem>b__51_0  @ VA 0xE520CC (file offset 0xE4E0CC)
// il2cpp signature: bool HUD___c___ShowHiddenItem_b__51_0 (HUD___c_o* __this, ItemData_o* x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HUD_<>c__<ShowHiddenItem>b__51_0(HUD___c_o *__this,ItemData_o *x,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a2cf & 1) == 0) {
    __this = (HUD___c_o *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5076);
    bRam000000000205a2cf = 1;
  }
  if (x != (ItemData_o *)0x0) {
    bVar1 = System_String__op_Equality((x->fields).name,_StringLiteral_5076,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== HUD.<>c$$<OnAfterTakeItem>b__55_1  @ VA 0xE52120 (file offset 0xE4E120)
// il2cpp signature: bool HUD___c___OnAfterTakeItem_b__55_1 (HUD___c_o* __this, ItemData_o* x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HUD_<>c__<OnAfterTakeItem>b__55_1(HUD___c_o *__this,ItemData_o *x,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a2d0 & 1) == 0) {
    __this = (HUD___c_o *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6402);
    bRam000000000205a2d0 = 1;
  }
  if (x != (ItemData_o *)0x0) {
    bVar1 = System_String__op_Equality((x->fields).name,_StringLiteral_6402,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== HUD.<>c__DisplayClass55_0$$<OnAfterTakeItem>b__0  @ VA 0xE52174 (file offset 0xE4E174)
// il2cpp signature: bool HUD___c__DisplayClass55_0___OnAfterTakeItem_b__0 (HUD___c__DisplayClass55_0_o* __this, InventoryCell_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HUD_<>c__DisplayClass55_0__<OnAfterTakeItem>b__0
               (HUD___c__DisplayClass55_0_o *__this,InventoryCell_o *x,MethodInfo *method)

{
  bool bVar1;
  
  if (x != (InventoryCell_o *)0x0) {
    bVar1 = System_String__op_Equality
                      ((x->fields).name,(__this->fields).secondItemName,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD.<MovePanel>d__37$$System.IDisposable.Dispose  @ VA 0xE52194 (file offset 0xE4E194)
// il2cpp signature: void HUD__MovePanel_d__37__System_IDisposable_Dispose (HUD__MovePanel_d__37_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<MovePanel>d__37__System_IDisposable_Dispose
               (HUD__MovePanel_d__37_o *__this,MethodInfo *method)

{
  return;
}



// ===== HUD.<MovePanel>d__37$$MoveNext  @ VA 0xE52198 (file offset 0xE4E198)
// il2cpp signature: bool HUD__MovePanel_d__37__MoveNext (HUD__MovePanel_d__37_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HUD_<MovePanel>d__37__MoveNext(HUD__MovePanel_d__37_o *__this,MethodInfo *method)

{
  System_String_o *name;
  bool_conflict bVar1;
  undefined1 auVar2 [12];
  MethodInfo_1053344 *method_00;
  System_String_o *pSVar3;
  UnityEngine_Transform_o *pUVar4;
  UnityEngine_RectTransform_o *pUVar5;
  Il2CppObject *pIVar6;
  UnityEngine_GameObject_o *sourceObject;
  UnityEngine_UI_Button_o *__this_00;
  MethodInfo_F25B98 *method_01;
  long lVar7;
  int iVar8;
  uint uVar9;
  HUD_o *__this_01;
  Il2CppClass *__this_02;
  EventManager_o *__this_03;
  float fVar10;
  UnityEngine_Vector2_Fields UVar11;
  float fVar12;
  float fVar13;
  UnityEngine_Vector2_Fields UVar14;
  UnityEngine_Vector2_o UVar15;
  UnityEngine_Vector2_o UVar16;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_38;
  undefined7 uStack_37;
  
  if ((bRam000000000205a2d1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<RectTransform>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5684);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5685);
    bRam000000000205a2d1 = 1;
  }
  iVar8 = (__this->fields).__1__state;
  __this_01 = (__this->fields).__4__this;
  if (iVar8 == 1) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar8 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (__this_01 == (HUD_o *)0x0) goto LAB_00e52594;
    (__this_01->fields)._panelIsMoving = true;
    (__this->fields)._elapsed_5__2 = 0.0;
    (__this->fields)._duration_5__3 = 0.3;
    pUVar4 = (__this_01->fields).inventory;
    iVar8 = -1;
    if ((__this_01->fields)._isVisiblePanel == false) {
      iVar8 = 1;
    }
    if (pUVar4 == (UnityEngine_Transform_o *)0x0) goto LAB_00e52594;
    UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
              ((UnityEngine_Component_o *)pUVar4,(MethodInfo_F0B840 *)&stack0xffffffffffffffc8);
    (__this->fields)._inventoryRect_5__4 =
         (UnityEngine_RectTransform_o *)CONCAT71(uStack_37,uStack_38);
    pUVar4 = (__this_01->fields).eventMessage;
    if (pUVar4 == (UnityEngine_Transform_o *)0x0) goto LAB_00e52594;
    UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
              ((UnityEngine_Component_o *)pUVar4,(MethodInfo_F0B840 *)&stack0xffffffffffffffc8);
    pUVar5 = (__this->fields)._inventoryRect_5__4;
    (__this->fields)._eventMessageRect_5__5 =
         (UnityEngine_RectTransform_o *)CONCAT71(uStack_37,uStack_38);
    if (pUVar5 == (UnityEngine_RectTransform_o *)0x0) goto LAB_00e52594;
    UVar15 = UnityEngine_RectTransform__get_anchoredPosition(pUVar5,(MethodInfo *)0x0);
    pUVar5 = (__this->fields)._inventoryRect_5__4;
    (__this->fields)._startInventory_5__6.fields.x = UVar15.fields.x;
    (__this->fields)._startInventory_5__6.fields.y = UVar15.fields.y;
    if (pUVar5 == (UnityEngine_RectTransform_o *)0x0) goto LAB_00e52594;
    UVar15 = UnityEngine_RectTransform__get_anchoredPosition(pUVar5,(MethodInfo *)0x0);
    pUVar5 = (__this->fields)._inventoryRect_5__4;
    if (pUVar5 == (UnityEngine_RectTransform_o *)0x0) goto LAB_00e52594;
    UVar16 = UnityEngine_RectTransform__get_anchoredPosition(pUVar5,(MethodInfo *)0x0);
    pUVar5 = (__this->fields)._eventMessageRect_5__5;
    (__this->fields)._endInventory_5__7.fields.x = UVar15.fields.x;
    (__this->fields)._endInventory_5__7.fields.y = UVar16.fields.y + (float)(iVar8 * 0x10e);
    if (pUVar5 == (UnityEngine_RectTransform_o *)0x0) goto LAB_00e52594;
    UVar15 = UnityEngine_RectTransform__get_anchoredPosition(pUVar5,(MethodInfo *)0x0);
    pUVar5 = (__this->fields)._eventMessageRect_5__5;
    (__this->fields)._startEventMessage_5__8.fields.x = UVar15.fields.x;
    (__this->fields)._startEventMessage_5__8.fields.y = UVar15.fields.y;
    if (pUVar5 == (UnityEngine_RectTransform_o *)0x0) goto LAB_00e52594;
    UVar15 = UnityEngine_RectTransform__get_anchoredPosition(pUVar5,(MethodInfo *)0x0);
    pUVar5 = (__this->fields)._eventMessageRect_5__5;
    if (pUVar5 == (UnityEngine_RectTransform_o *)0x0) goto LAB_00e52594;
    UVar16 = UnityEngine_RectTransform__get_anchoredPosition(pUVar5,(MethodInfo *)0x0);
    method_00 = _Method_Singleton<GameManager>_get_Instance__;
    (__this->fields)._endEventMessage_5__9.fields.x = UVar15.fields.x;
    (__this->fields)._endEventMessage_5__9.fields.y = UVar16.fields.y + (float)(iVar8 * 0xb4);
    pIVar6 = Singleton<object>__get_Instance(method_00);
    name = _StringLiteral_5685;
    pSVar3 = _StringLiteral_5684;
    if (pIVar6 == (Il2CppObject *)0x0) goto LAB_00e52594;
    __this_02 = pIVar6[5].klass;
    bVar1 = (__this_01->fields)._isVisiblePanel;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0);
    if (__this_02 == (Il2CppClass *)0x0) goto LAB_00e52594;
    if (bVar1 != false) {
      name = pSVar3;
    }
    method_01 = (MethodInfo_F25B98 *)0x0;
    AudioManager__Play((AudioManager_o *)__this_02,name,sourceObject,false,(MethodInfo *)0x0);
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
    __this_03 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    lVar7 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
    if ((lVar7 == 0) || (__this_03 == (EventManager_o *)0x0)) goto LAB_00e52594;
    uStack_38 = (__this_01->fields)._isVisiblePanel;
    eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
    eventParam.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffc8;
    EventManager__SendEvent<__Il2CppFullySharedGenericType>
              (__this_03,*(System_String_o **)(lVar7 + 0x48),eventParam,method_01);
  }
  fVar10 = (__this->fields)._elapsed_5__2;
  fVar12 = (__this->fields)._duration_5__3;
  pUVar5 = (__this->fields)._inventoryRect_5__4;
  if (fVar12 <= fVar10) {
    if (pUVar5 != (UnityEngine_RectTransform_o *)0x0) {
      UnityEngine_RectTransform__set_anchoredPosition
                (pUVar5,(UnityEngine_Vector2_o)(__this->fields)._endInventory_5__7.fields,
                 (MethodInfo *)0x0);
      pUVar5 = (__this->fields)._eventMessageRect_5__5;
      if (((pUVar5 != (UnityEngine_RectTransform_o *)0x0) &&
          (UnityEngine_RectTransform__set_anchoredPosition
                     (pUVar5,(UnityEngine_Vector2_o)(__this->fields)._endEventMessage_5__9.fields,
                      (MethodInfo *)0x0), __this_01 != (HUD_o *)0x0)) &&
         (__this_00 = (__this_01->fields)._topArrow, __this_00 != (UnityEngine_UI_Button_o *)0x0)) {
        UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                  ((UnityEngine_Component_o *)__this_00,
                   (MethodInfo_F0B840 *)&stack0xffffffffffffffc8);
        if ((UnityEngine_Transform_o *)CONCAT71(uStack_37,uStack_38) !=
            (UnityEngine_Transform_o *)0x0) {
          uVar9 = 0x43340000;
          if ((__this_01->fields)._isVisiblePanel != false) {
            uVar9 = 0;
          }
          auVar2._4_8_ = 0;
          auVar2._0_4_ = uVar9;
          UnityEngine_Transform__set_eulerAngles
                    ((UnityEngine_Transform_o *)CONCAT71(uStack_37,uStack_38),
                     (UnityEngine_Vector3_o)(auVar2 << 0x40),(MethodInfo *)0x0);
          (__this_01->fields)._panelIsMoving = false;
          (__this_01->fields)._isVisiblePanel =
               (bool_conflict)((__this_01->fields)._isVisiblePanel ^ 1);
          return false;
        }
      }
    }
  }
  else if (pUVar5 != (UnityEngine_RectTransform_o *)0x0) {
    fVar10 = fVar10 / fVar12;
    fVar12 = 1.0;
    if (fVar10 <= 1.0) {
      fVar12 = fVar10;
    }
    UVar11 = (__this->fields)._startInventory_5__6.fields;
    UVar14 = (__this->fields)._endInventory_5__7.fields;
    fVar13 = 0.0;
    if (0.0 <= fVar10) {
      fVar13 = fVar12;
    }
    fVar10 = UVar11.x;
    fVar12 = UVar11.y;
    UVar15.fields.x = fVar10 + (UVar14.x - fVar10) * fVar13;
    UVar15.fields.y = fVar12 + (UVar14.y - fVar12) * fVar13;
    UnityEngine_RectTransform__set_anchoredPosition(pUVar5,UVar15,(MethodInfo *)0x0);
    pUVar5 = (__this->fields)._eventMessageRect_5__5;
    if (pUVar5 != (UnityEngine_RectTransform_o *)0x0) {
      fVar12 = (__this->fields)._elapsed_5__2 / (__this->fields)._duration_5__3;
      fVar10 = 1.0;
      if (fVar12 <= 1.0) {
        fVar10 = fVar12;
      }
      UVar11 = (__this->fields)._startEventMessage_5__8.fields;
      UVar14 = (__this->fields)._endEventMessage_5__9.fields;
      fVar13 = 0.0;
      if (0.0 <= fVar12) {
        fVar13 = fVar10;
      }
      fVar10 = UVar11.x;
      fVar12 = UVar11.y;
      UVar16.fields.x = fVar10 + (UVar14.x - fVar10) * fVar13;
      UVar16.fields.y = fVar12 + (UVar14.y - fVar12) * fVar13;
      UnityEngine_RectTransform__set_anchoredPosition(pUVar5,UVar16,(MethodInfo *)0x0);
      fVar12 = (__this->fields)._elapsed_5__2;
      fVar10 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 1;
      (__this->fields)._elapsed_5__2 = fVar12 + fVar10;
      return true;
    }
  }
LAB_00e52594:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD.<MovePanel>d__37$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE52598 (file offset 0xE4E598)
// il2cpp signature: Il2CppObject* HUD__MovePanel_d__37__System_Collections_Generic_IEnumerator_System_Object__get_Current (HUD__MovePanel_d__37_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HUD_<MovePanel>d__37__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (HUD__MovePanel_d__37_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== HUD.<MovePanel>d__37$$System.Collections.IEnumerator.Reset  @ VA 0xE525A0 (file offset 0xE4E5A0)
// il2cpp signature: void HUD__MovePanel_d__37__System_Collections_IEnumerator_Reset (HUD__MovePanel_d__37_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<MovePanel>d__37__System_Collections_IEnumerator_Reset
               (HUD__MovePanel_d__37_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_HUD_<MovePanel>d__37_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== HUD.<MovePanel>d__37$$System.Collections.IEnumerator.get_Current  @ VA 0xE525D8 (file offset 0xE4E5D8)
// il2cpp signature: Il2CppObject* HUD__MovePanel_d__37__System_Collections_IEnumerator_get_Current (HUD__MovePanel_d__37_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HUD_<MovePanel>d__37__System_Collections_IEnumerator_get_Current
          (HUD__MovePanel_d__37_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== HUD.<ShowGhostAdsAfterText>d__45$$System.IDisposable.Dispose  @ VA 0xE525E0 (file offset 0xE4E5E0)
// il2cpp signature: void HUD__ShowGhostAdsAfterText_d__45__System_IDisposable_Dispose (HUD__ShowGhostAdsAfterText_d__45_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<ShowGhostAdsAfterText>d__45__System_IDisposable_Dispose
               (HUD__ShowGhostAdsAfterText_d__45_o *__this,MethodInfo *method)

{
  return;
}



// ===== HUD.<ShowGhostAdsAfterText>d__45$$MoveNext  @ VA 0xE525E4 (file offset 0xE4E5E4)
// il2cpp signature: bool HUD__ShowGhostAdsAfterText_d__45__MoveNext (HUD__ShowGhostAdsAfterText_d__45_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HUD_<ShowGhostAdsAfterText>d__45__MoveNext
               (HUD__ShowGhostAdsAfterText_d__45_o *__this,MethodInfo *method)

{
  int iVar1;
  System_Func_bool__o *predicate;
  UnityEngine_WaitWhile_o *__this_00;
  UnityEngine_GameObject_o *pUVar2;
  UnityEngine_WaitForSeconds_o *__this_01;
  Il2CppObject *pIVar3;
  long *plVar4;
  MethodInfo *extraout_x1;
  HUD_o *pHVar5;
  
  if ((bRam000000000205a2d2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed73d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_<ShowGhostAdsAfterText>b__45_0__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitWhile_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5421);
    bRam000000000205a2d2 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  pHVar5 = (__this->fields).__4__this;
  if (iVar1 == 2) {
    (__this->fields).__1__state = -1;
    pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((((pIVar3 == (Il2CppObject *)0x0) ||
         (plVar4 = (long *)pIVar3[2].monitor, plVar4 == (long *)0x0)) ||
        ((**(code **)(*plVar4 + 0x188))(plVar4,_StringLiteral_5421,*(undefined8 *)(*plVar4 + 400)),
        pHVar5 == (HUD_o *)0x0)) ||
       (pUVar2 = (pHVar5->fields).ghostAds, pUVar2 == (UnityEngine_GameObject_o *)0x0))
    goto LAB_00e52788;
    UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
  }
  else {
    if (iVar1 == 1) {
      (__this->fields).__1__state = -1;
      if ((pHVar5 != (HUD_o *)0x0) &&
         (pUVar2 = (pHVar5->fields).ghostAds, pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
        UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
        __this_01 = (UnityEngine_WaitForSeconds_o *)
                    il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
        UnityEngine_WaitForSeconds___ctor(__this_01,3.0,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)__this_01;
        (__this->fields).__1__state = 2;
        return true;
      }
LAB_00e52788:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if (iVar1 == 0) {
      (__this->fields).__1__state = -1;
      predicate = (System_Func_bool__o *)il2cpp_codegen_object_new(_DAT_01ed73d8,method);
      System_Func<__Il2CppFullySharedGenericType>___ctor();
      __this_00 = (UnityEngine_WaitWhile_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitWhile_TypeInfo);
      UnityEngine_WaitWhile___ctor(__this_00,predicate,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_00;
      (__this->fields).__1__state = 1;
      return true;
    }
  }
  return false;
}



// ===== HUD.<ShowGhostAdsAfterText>d__45$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE5278C (file offset 0xE4E78C)
// il2cpp signature: Il2CppObject* HUD__ShowGhostAdsAfterText_d__45__System_Collections_Generic_IEnumerator_System_Object__get_Current (HUD__ShowGhostAdsAfterText_d__45_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HUD_<ShowGhostAdsAfterText>d__45__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (HUD__ShowGhostAdsAfterText_d__45_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== HUD.<ShowGhostAdsAfterText>d__45$$System.Collections.IEnumerator.Reset  @ VA 0xE52794 (file offset 0xE4E794)
// il2cpp signature: void HUD__ShowGhostAdsAfterText_d__45__System_Collections_IEnumerator_Reset (HUD__ShowGhostAdsAfterText_d__45_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<ShowGhostAdsAfterText>d__45__System_Collections_IEnumerator_Reset
               (HUD__ShowGhostAdsAfterText_d__45_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_HUD_<ShowGhostAdsAfterText>d__45_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== HUD.<ShowGhostAdsAfterText>d__45$$System.Collections.IEnumerator.get_Current  @ VA 0xE527CC (file offset 0xE4E7CC)
// il2cpp signature: Il2CppObject* HUD__ShowGhostAdsAfterText_d__45__System_Collections_IEnumerator_get_Current (HUD__ShowGhostAdsAfterText_d__45_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HUD_<ShowGhostAdsAfterText>d__45__System_Collections_IEnumerator_get_Current
          (HUD__ShowGhostAdsAfterText_d__45_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== HUD.<ShowGoldPanel>d__53$$System.IDisposable.Dispose  @ VA 0xE527D4 (file offset 0xE4E7D4)
// il2cpp signature: void HUD__ShowGoldPanel_d__53__System_IDisposable_Dispose (HUD__ShowGoldPanel_d__53_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<ShowGoldPanel>d__53__System_IDisposable_Dispose
               (HUD__ShowGoldPanel_d__53_o *__this,MethodInfo *method)

{
  return;
}



// ===== HUD.<ShowGoldPanel>d__53$$MoveNext  @ VA 0xE527D8 (file offset 0xE4E7D8)
// il2cpp signature: bool HUD__ShowGoldPanel_d__53__MoveNext (HUD__ShowGoldPanel_d__53_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HUD_<ShowGoldPanel>d__53__MoveNext(HUD__ShowGoldPanel_d__53_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_WaitForSeconds_o *__this_00;
  UnityEngine_GameObject_o *pUVar2;
  Il2CppObject *arg0;
  System_String_o *pSVar3;
  UnityEngine_UI_Image_o *pUVar4;
  UnityEngine_UI_Text_o *pUVar5;
  MethodInfo *extraout_x1;
  int32_t iVar6;
  UnityEngine_UI_Image_o *pUVar7;
  UnityEngine_UI_Text_o *pUVar8;
  HUD_o *pHVar9;
  float fVar10;
  uint uVar11;
  undefined4 in_s1;
  undefined1 in_q2 [16];
  float fVar12;
  float fVar13;
  int32_t iStack_48;
  undefined4 uStack_44;
  
  if ((bRam000000000205a2d3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponentInChildren<Image>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponentInChildren<Text>__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_787);
    bRam000000000205a2d3 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  pHVar9 = (__this->fields).__4__this;
  if (1 < iVar1) {
    if (iVar1 == 2) {
      fVar12 = 0.0;
      (__this->fields)._counter_5__5 = 0.0;
    }
    else {
      if (iVar1 != 3) {
        return false;
      }
      fVar12 = (__this->fields)._counter_5__5;
    }
    (__this->fields).__1__state = -1;
    if ((__this->fields)._speed_5__4 <= fVar12) {
      if ((pHVar9 != (HUD_o *)0x0) &&
         (pUVar2 = (pHVar9->fields).goldPanel, pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
        UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
        return false;
      }
    }
    else {
      fVar10 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
      pUVar7 = (__this->fields)._goldImage_5__2;
      (__this->fields)._counter_5__5 = fVar12 + fVar10;
      if (pUVar7 != (UnityEngine_UI_Image_o *)0x0) {
        fVar13 = (__this->fields)._speed_5__4;
        uVar11 = (*(pUVar7->klass->vtable)._22_get_color.methodPtr)
                           (pUVar7,(pUVar7->klass->vtable)._22_get_color.method);
        pUVar4 = (__this->fields)._goldImage_5__2;
        if (pUVar4 != (UnityEngine_UI_Image_o *)0x0) {
          (*(pUVar4->klass->vtable)._22_get_color.methodPtr)
                    (pUVar4,(pUVar4->klass->vtable)._22_get_color.method);
          pUVar4 = (__this->fields)._goldImage_5__2;
          if (pUVar4 != (UnityEngine_UI_Image_o *)0x0) {
            fVar12 = 1.0 - (fVar12 + fVar10) / fVar13;
            (*(pUVar4->klass->vtable)._22_get_color.methodPtr)
                      (pUVar4,(pUVar4->klass->vtable)._22_get_color.method);
            (*(pUVar7->klass->vtable)._23_set_color.methodPtr)
                      ((ulong)uVar11,in_s1,in_q2,(ulong)(uint)fVar12,pUVar7,
                       (pUVar7->klass->vtable)._23_set_color.method);
            pUVar8 = (__this->fields)._goldCount_5__3;
            if (pUVar8 != (UnityEngine_UI_Text_o *)0x0) {
              uVar11 = (*(pUVar8->klass->vtable)._22_get_color.methodPtr)
                                 (pUVar8,(pUVar8->klass->vtable)._22_get_color.method);
              pUVar5 = (__this->fields)._goldCount_5__3;
              if (pUVar5 != (UnityEngine_UI_Text_o *)0x0) {
                (*(pUVar5->klass->vtable)._22_get_color.methodPtr)
                          (pUVar5,(pUVar5->klass->vtable)._22_get_color.method);
                pUVar5 = (__this->fields)._goldCount_5__3;
                if (pUVar5 != (UnityEngine_UI_Text_o *)0x0) {
                  (*(pUVar5->klass->vtable)._22_get_color.methodPtr)
                            (pUVar5,(pUVar5->klass->vtable)._22_get_color.method);
                  (*(pUVar8->klass->vtable)._23_set_color.methodPtr)
                            ((ulong)uVar11,in_s1,in_q2,(ulong)(uint)fVar12,pUVar8,
                             (pUVar8->klass->vtable)._23_set_color.method);
                  (__this->fields).__2__current = (Il2CppObject *)0x0;
                  iVar6 = 3;
                  goto LAB_00e52ca0;
                }
              }
            }
          }
        }
      }
    }
    goto LAB_00e52ce0;
  }
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    if ((pHVar9 == (HUD_o *)0x0) ||
       (pUVar2 = (pHVar9->fields).goldPanel, pUVar2 == (UnityEngine_GameObject_o *)0x0))
    goto LAB_00e52ce0;
    UnityEngine_GameObject__GetComponentInChildren<__Il2CppFullySharedGenericType>
              (pUVar2,(MethodInfo_F2A240 *)&stack0xffffffffffffffb8);
    (__this->fields)._goldImage_5__2 = (UnityEngine_UI_Image_o *)CONCAT44(uStack_44,iStack_48);
    pUVar2 = (pHVar9->fields).goldPanel;
    if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e52ce0;
    UnityEngine_GameObject__GetComponentInChildren<__Il2CppFullySharedGenericType>
              (pUVar2,(MethodInfo_F2A240 *)&stack0xffffffffffffffb8);
    pUVar8 = (UnityEngine_UI_Text_o *)CONCAT44(uStack_44,iStack_48);
    iStack_48 = (__this->fields).coins;
    (__this->fields)._goldCount_5__3 = pUVar8;
    arg0 = (Il2CppObject *)func_0x00d216f0(uRam0000000002067380,&stack0xffffffffffffffb8);
    pSVar3 = System_String__Format(_StringLiteral_787,arg0,(MethodInfo *)0x0);
    if (pUVar8 == (UnityEngine_UI_Text_o *)0x0) goto LAB_00e52ce0;
    (*(pUVar8->klass->vtable)._75_set_text.methodPtr)
              (pUVar8,pSVar3,(pUVar8->klass->vtable)._75_set_text.method);
    pUVar7 = (__this->fields)._goldImage_5__2;
    if (pUVar7 == (UnityEngine_UI_Image_o *)0x0) goto LAB_00e52ce0;
    uVar11 = (*(pUVar7->klass->vtable)._22_get_color.methodPtr)
                       (pUVar7,(pUVar7->klass->vtable)._22_get_color.method);
    pUVar4 = (__this->fields)._goldImage_5__2;
    if (pUVar4 == (UnityEngine_UI_Image_o *)0x0) goto LAB_00e52ce0;
    (*(pUVar4->klass->vtable)._22_get_color.methodPtr)
              (pUVar4,(pUVar4->klass->vtable)._22_get_color.method);
    pUVar4 = (__this->fields)._goldImage_5__2;
    if (pUVar4 == (UnityEngine_UI_Image_o *)0x0) goto LAB_00e52ce0;
    (*(pUVar4->klass->vtable)._22_get_color.methodPtr)
              (pUVar4,(pUVar4->klass->vtable)._22_get_color.method);
    (*(pUVar7->klass->vtable)._23_set_color.methodPtr)
              ((ulong)uVar11,in_s1,in_q2,0,pUVar7,(pUVar7->klass->vtable)._23_set_color.method);
    pUVar8 = (__this->fields)._goldCount_5__3;
    if (pUVar8 == (UnityEngine_UI_Text_o *)0x0) goto LAB_00e52ce0;
    uVar11 = (*(pUVar8->klass->vtable)._22_get_color.methodPtr)
                       (pUVar8,(pUVar8->klass->vtable)._22_get_color.method);
    pUVar5 = (__this->fields)._goldCount_5__3;
    if (pUVar5 == (UnityEngine_UI_Text_o *)0x0) goto LAB_00e52ce0;
    (*(pUVar5->klass->vtable)._22_get_color.methodPtr)
              (pUVar5,(pUVar5->klass->vtable)._22_get_color.method);
    pUVar5 = (__this->fields)._goldCount_5__3;
    if (pUVar5 == (UnityEngine_UI_Text_o *)0x0) goto LAB_00e52ce0;
    (*(pUVar5->klass->vtable)._22_get_color.methodPtr)
              (pUVar5,(pUVar5->klass->vtable)._22_get_color.method);
    fVar12 = 0.0;
    (*(pUVar8->klass->vtable)._23_set_color.methodPtr)
              ((ulong)uVar11,in_s1,in_q2,0,pUVar8,(pUVar8->klass->vtable)._23_set_color.method);
    pUVar2 = (pHVar9->fields).goldPanel;
    if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e52ce0;
    UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
    (__this->fields)._speed_5__4 = 0.5;
    (__this->fields)._counter_5__5 = 0.0;
  }
  else {
    if (iVar1 != 1) {
      return false;
    }
    fVar12 = (__this->fields)._counter_5__5;
    (__this->fields).__1__state = -1;
    if ((__this->fields)._speed_5__4 <= fVar12) {
      __this_00 = (UnityEngine_WaitForSeconds_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,method);
      UnityEngine_WaitForSeconds___ctor(__this_00,0.5,(MethodInfo *)0x0);
      iVar6 = 2;
      (__this->fields).__2__current = (Il2CppObject *)__this_00;
LAB_00e52ca0:
      (__this->fields).__1__state = iVar6;
      return true;
    }
  }
  fVar10 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
  pUVar7 = (__this->fields)._goldImage_5__2;
  (__this->fields)._counter_5__5 = fVar12 + fVar10;
  if (pUVar7 != (UnityEngine_UI_Image_o *)0x0) {
    fVar13 = (__this->fields)._speed_5__4;
    uVar11 = (*(pUVar7->klass->vtable)._22_get_color.methodPtr)
                       (pUVar7,(pUVar7->klass->vtable)._22_get_color.method);
    pUVar4 = (__this->fields)._goldImage_5__2;
    if (pUVar4 != (UnityEngine_UI_Image_o *)0x0) {
      (*(pUVar4->klass->vtable)._22_get_color.methodPtr)
                (pUVar4,(pUVar4->klass->vtable)._22_get_color.method);
      pUVar4 = (__this->fields)._goldImage_5__2;
      if (pUVar4 != (UnityEngine_UI_Image_o *)0x0) {
        fVar13 = (fVar12 + fVar10) / fVar13;
        (*(pUVar4->klass->vtable)._22_get_color.methodPtr)
                  (pUVar4,(pUVar4->klass->vtable)._22_get_color.method);
        (*(pUVar7->klass->vtable)._23_set_color.methodPtr)
                  ((ulong)uVar11,in_s1,in_q2,(ulong)(uint)fVar13,pUVar7,
                   (pUVar7->klass->vtable)._23_set_color.method);
        pUVar8 = (__this->fields)._goldCount_5__3;
        if (pUVar8 != (UnityEngine_UI_Text_o *)0x0) {
          uVar11 = (*(pUVar8->klass->vtable)._22_get_color.methodPtr)
                             (pUVar8,(pUVar8->klass->vtable)._22_get_color.method);
          pUVar5 = (__this->fields)._goldCount_5__3;
          if (pUVar5 != (UnityEngine_UI_Text_o *)0x0) {
            (*(pUVar5->klass->vtable)._22_get_color.methodPtr)
                      (pUVar5,(pUVar5->klass->vtable)._22_get_color.method);
            pUVar5 = (__this->fields)._goldCount_5__3;
            if (pUVar5 != (UnityEngine_UI_Text_o *)0x0) {
              (*(pUVar5->klass->vtable)._22_get_color.methodPtr)
                        (pUVar5,(pUVar5->klass->vtable)._22_get_color.method);
              (*(pUVar8->klass->vtable)._23_set_color.methodPtr)
                        ((ulong)uVar11,in_s1,in_q2,(ulong)(uint)fVar13,pUVar8,
                         (pUVar8->klass->vtable)._23_set_color.method);
              (__this->fields).__2__current = (Il2CppObject *)0x0;
              (__this->fields).__1__state = 1;
              return true;
            }
          }
        }
      }
    }
  }
LAB_00e52ce0:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD.<ShowGoldPanel>d__53$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE52CE4 (file offset 0xE4ECE4)
// il2cpp signature: Il2CppObject* HUD__ShowGoldPanel_d__53__System_Collections_Generic_IEnumerator_System_Object__get_Current (HUD__ShowGoldPanel_d__53_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HUD_<ShowGoldPanel>d__53__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (HUD__ShowGoldPanel_d__53_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== HUD.<ShowGoldPanel>d__53$$System.Collections.IEnumerator.Reset  @ VA 0xE52CEC (file offset 0xE4ECEC)
// il2cpp signature: void HUD__ShowGoldPanel_d__53__System_Collections_IEnumerator_Reset (HUD__ShowGoldPanel_d__53_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<ShowGoldPanel>d__53__System_Collections_IEnumerator_Reset
               (HUD__ShowGoldPanel_d__53_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_HUD_<ShowGoldPanel>d__53_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== HUD.<ShowGoldPanel>d__53$$System.Collections.IEnumerator.get_Current  @ VA 0xE52D24 (file offset 0xE4ED24)
// il2cpp signature: Il2CppObject* HUD__ShowGoldPanel_d__53__System_Collections_IEnumerator_get_Current (HUD__ShowGoldPanel_d__53_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HUD_<ShowGoldPanel>d__53__System_Collections_IEnumerator_get_Current
          (HUD__ShowGoldPanel_d__53_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== HUD.<ShowHiddenItem>d__51$$.ctor  @ VA 0xE52D7C (file offset 0xE4ED7C)
// il2cpp signature: void HUD__ShowHiddenItem_d__51___ctor (HUD__ShowHiddenItem_d__51_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<ShowHiddenItem>d__51___ctor
               (HUD__ShowHiddenItem_d__51_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== HUD.<ShowHiddenItem>d__51$$System.IDisposable.Dispose  @ VA 0xE52DA4 (file offset 0xE4EDA4)
// il2cpp signature: void HUD__ShowHiddenItem_d__51__System_IDisposable_Dispose (HUD__ShowHiddenItem_d__51_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<ShowHiddenItem>d__51__System_IDisposable_Dispose
               (HUD__ShowHiddenItem_d__51_o *__this,MethodInfo *method)

{
  return;
}



// ===== HUD.<ShowHiddenItem>d__51$$MoveNext  @ VA 0xE52DA8 (file offset 0xE4EDA8)
// il2cpp signature: bool HUD__ShowHiddenItem_d__51__MoveNext (HUD__ShowHiddenItem_d__51_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HUD_<ShowHiddenItem>d__51__MoveNext(HUD__ShowHiddenItem_d__51_o *__this,MethodInfo *method)

{
  int iVar1;
  ItemData_o *item;
  long lVar2;
  bool bVar3;
  UnityEngine_Transform_o *pUVar4;
  UnityEngine_GameObject_o *pUVar5;
  UnityEngine_UI_Text_o *pUVar6;
  UnityEngine_UI_Image_o *__this_00;
  UnityEngine_WaitForSeconds_o *__this_01;
  Il2CppObject *pIVar7;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_02;
  System_String_o *pSVar8;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *extraout_x1_03;
  MethodInfo *extraout_x1_04;
  MethodInfo *extraout_x1_05;
  MethodInfo *extraout_x1_06;
  MethodInfo *pMVar9;
  MethodInfo_F25B98 *in_x4;
  HiddenObject_o *pHVar10;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  EventManager_o *pEVar11;
  System_Func_TSource__bool__o *predicate;
  HUD_o *pHVar12;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar13;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam_00;
  undefined1 uStack_48;
  undefined7 uStack_47;
  
  if ((bRam000000000205a2d5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Text>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_First<ItemData>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<HiddenObject>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ad0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edddd0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HUD_<>c_<ShowHiddenItem>b__51_0__);
    il2cpp_codegen_initialize_runtime_metadata(&HUD_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5076);
    bRam000000000205a2d5 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  pHVar12 = (__this->fields).__4__this;
  if (iVar1 == 2) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 1) {
      if (iVar1 != 0) {
        return false;
      }
      (__this->fields).__1__state = -1;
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
      pEVar11 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
      }
      if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (pEVar11 != (EventManager_o *)0x0)) {
        uStack_48 = 1;
        UVar13.monitor = _Method_EventManager_SendEvent<bool>__;
        UVar13.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                       &stack0xffffffffffffffb8;
        EventManager__SendEvent<__Il2CppFullySharedGenericType>
                  (pEVar11,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x90),UVar13,
                   in_x4);
        if ((pHVar12 != (HUD_o *)0x0) &&
           (pUVar4 = (pHVar12->fields).eventMessage, pUVar4 != (UnityEngine_Transform_o *)0x0)) {
          UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)pUVar4,(MethodInfo_F0B840 *)&stack0xffffffffffffffb8
                    );
          (__this->fields)._eventText_5__2 = (UnityEngine_UI_Text_o *)CONCAT71(uStack_47,uStack_48);
          pUVar4 = (pHVar12->fields).inventory;
          if ((pUVar4 != (UnityEngine_Transform_o *)0x0) &&
             (pUVar5 = UnityEngine_Component__get_gameObject
                                 ((UnityEngine_Component_o *)pUVar4,(MethodInfo *)0x0),
             pUVar5 != (UnityEngine_GameObject_o *)0x0)) {
            UnityEngine_GameObject__SetActive(pUVar5,false,(MethodInfo *)0x0);
            pUVar4 = (pHVar12->fields).mobileControl;
            if ((pUVar4 != (UnityEngine_Transform_o *)0x0) &&
               (pUVar5 = UnityEngine_Component__get_gameObject
                                   ((UnityEngine_Component_o *)pUVar4,(MethodInfo *)0x0),
               pUVar5 != (UnityEngine_GameObject_o *)0x0)) {
              UnityEngine_GameObject__SetActive(pUVar5,false,(MethodInfo *)0x0);
              pUVar6 = (__this->fields)._eventText_5__2;
              if (pUVar6 != (UnityEngine_UI_Text_o *)0x0) {
                UnityEngine_Behaviour__set_enabled
                          ((UnityEngine_Behaviour_o *)pUVar6,false,(MethodInfo *)0x0);
                pUVar5 = (pHVar12->fields).itemView;
                if (pUVar5 != (UnityEngine_GameObject_o *)0x0) {
                  UnityEngine_GameObject__SetActive(pUVar5,true,(MethodInfo *)0x0);
                  pHVar10 = (__this->fields).item;
                  if ((pHVar10 != (HiddenObject_o *)0x0) &&
                     (__this_00 = (pHVar12->fields).itemImage,
                     __this_00 != (UnityEngine_UI_Image_o *)0x0)) {
                    UnityEngine_UI_Image__set_sprite
                              (__this_00,(pHVar10->fields).image,(MethodInfo *)0x0);
                    pHVar10 = (__this->fields).item;
                    if ((pHVar10 != (HiddenObject_o *)0x0) &&
                       (pUVar6 = (pHVar12->fields).itemMessage,
                       pUVar6 != (UnityEngine_UI_Text_o *)0x0)) {
                      (*(pUVar6->klass->vtable)._75_set_text.methodPtr)
                                (pUVar6,(pHVar10->fields).messageOnPickup,
                                 (pUVar6->klass->vtable)._75_set_text.method);
                      UnityEngine_AudioListener__set_pause(true,(MethodInfo *)0x0);
                      (pHVar12->fields)._resumeAfterItem = false;
                      __this_01 = (UnityEngine_WaitForSeconds_o *)
                                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
                      UnityEngine_WaitForSeconds___ctor(__this_01,0.3,(MethodInfo *)0x0);
                      (__this->fields).__2__current = (Il2CppObject *)__this_01;
                      (__this->fields).__1__state = 1;
                      return true;
                    }
                  }
                }
              }
            }
          }
        }
      }
      goto LAB_00e5344c;
    }
    (__this->fields).__1__state = -1;
    UnityEngine_Time__set_timeScale(0.0,(MethodInfo *)0x0);
  }
  if (pHVar12 != (HUD_o *)0x0) {
    if ((pHVar12->fields)._resumeAfterItem == false) {
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 2;
      return true;
    }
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
    pEVar11 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (pEVar11 != (EventManager_o *)0x0)) {
      uStack_48 = 0;
      eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
      eventParam.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffb8;
      EventManager__SendEvent<__Il2CppFullySharedGenericType>
                (pEVar11,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x90),eventParam,
                 in_x4);
      pUVar4 = (pHVar12->fields).inventory;
      if ((pUVar4 != (UnityEngine_Transform_o *)0x0) &&
         (pUVar5 = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)pUVar4,(MethodInfo *)0x0),
         pUVar5 != (UnityEngine_GameObject_o *)0x0)) {
        UnityEngine_GameObject__SetActive(pUVar5,true,(MethodInfo *)0x0);
        pUVar4 = (pHVar12->fields).mobileControl;
        if ((pUVar4 != (UnityEngine_Transform_o *)0x0) &&
           (pUVar5 = UnityEngine_Component__get_gameObject
                               ((UnityEngine_Component_o *)pUVar4,(MethodInfo *)0x0),
           pUVar5 != (UnityEngine_GameObject_o *)0x0)) {
          UnityEngine_GameObject__SetActive(pUVar5,true,(MethodInfo *)0x0);
          pUVar6 = (__this->fields)._eventText_5__2;
          if (pUVar6 != (UnityEngine_UI_Text_o *)0x0) {
            UnityEngine_Behaviour__set_enabled
                      ((UnityEngine_Behaviour_o *)pUVar6,true,(MethodInfo *)0x0);
            pUVar5 = (pHVar12->fields).itemView;
            if (pUVar5 != (UnityEngine_GameObject_o *)0x0) {
              UnityEngine_GameObject__SetActive(pUVar5,false,(MethodInfo *)0x0);
              pIVar7 = Singleton<object>__get_Instance
                                 (_Method_Singleton<GameManager>_get_Instance__);
              if (pIVar7 != (Il2CppObject *)0x0) {
                UnityEngine_Time__set_timeScale(*(float *)&pIVar7[10].klass,(MethodInfo *)0x0);
                UnityEngine_AudioListener__set_pause(false,(MethodInfo *)0x0);
                pMVar9 = extraout_x1_03;
                if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
                  il2cpp_codegen_runtime_class_init();
                  pMVar9 = extraout_x1_04;
                }
                if (cRam000000000205a0d0 == '\0') {
                  il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
                  cRam000000000205a0d0 = '\x01';
                  pMVar9 = extraout_x1_05;
                }
                if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
                  il2cpp_codegen_runtime_class_init();
                  pMVar9 = extraout_x1_06;
                }
                if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
                    (GeneralProgressManager_o *)0x0) {
                  bVar3 = GeneralProgressManager__get_AllJacks
                                    ((GeneralProgressManager_o *)
                                     **(undefined8 **)(_DAT_01eddb00 + 0xb8),pMVar9);
                  if (!bVar3) {
                    return false;
                  }
                  pHVar10 = (__this->fields).item;
                  if (pHVar10 != (HiddenObject_o *)0x0) {
                    bVar3 = System_String__op_Inequality
                                      ((pHVar10->fields).name,_StringLiteral_5076,(MethodInfo *)0x0)
                    ;
                    if (!bVar3) {
                      return false;
                    }
                    pIVar7 = Singleton<object>__get_Instance
                                       (_Method_Singleton<GameManager>_get_Instance__);
                    if ((pIVar7 != (Il2CppObject *)0x0) && (pIVar7[4].klass != (Il2CppClass *)0x0))
                    {
                      source = (System_Collections_Generic_IEnumerable_TSource__o *)
                               ((pIVar7[4].klass)->_1).namespaze;
                      if (*(int *)(_HUD_<>c_TypeInfo + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      predicate = *(System_Func_TSource__bool__o **)
                                   (*(long *)(_HUD_<>c_TypeInfo + 0xb8) + 0x18);
                      if (predicate == (System_Func_TSource__bool__o *)0x0) {
                        if (*(int *)(_HUD_<>c_TypeInfo + 0xe4) == 0) {
                          il2cpp_codegen_runtime_class_init();
                        }
                        predicate = (System_Func_TSource__bool__o *)
                                    il2cpp_codegen_object_new(_DAT_01ed7ad0);
                        System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                                  ();
                        *(System_Func_TSource__bool__o **)
                         (*(long *)(_HUD_<>c_TypeInfo + 0xb8) + 0x18) = predicate;
                      }
                      UVar13 = System_Linq_Enumerable__First<__Il2CppFullySharedGenericType>
                                         (source,predicate,
                                          (MethodInfo_F1A9DC *)&stack0xffffffffffffffb8);
                      item = (ItemData_o *)CONCAT71(uStack_47,uStack_48);
                      __this_02 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                                  il2cpp_codegen_object_new(_DAT_01edddd0,UVar13.monitor);
                      pMVar9 = (MethodInfo *)0x0;
                      HiddenObject___ctor((HiddenObject_o *)__this_02,item,(MethodInfo *)0x0);
                      if (*(int *)((long)&_DAT_01edf848[9].monitor + 4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      if (cRam000000000205a0cf == '\0') {
                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
                        cRam000000000205a0cf = '\x01';
                      }
                      if (*(int *)((long)&_DAT_01edf848[9].monitor + 4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      if ((__this_02 !=
                           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) &&
                         (**(long **)&_DAT_01edf848[7].fields != 0)) {
                        pSVar8 = MessageManager__GetMessageByPhraseName
                                           (_DAT_01edf848,
                                            (System_String_o *)(__this_02->_1).byval_arg.data,pMVar9
                                           );
                        lVar2 = _DAT_01edd5a0;
                        (__this_02->_1).byval_arg.data = pSVar8;
                        if (*(int *)(lVar2 + 0xe4) == 0) {
                          il2cpp_codegen_runtime_class_init();
                        }
                        if (cRam000000000205a0cb == '\0') {
                          il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                          cRam000000000205a0cb = '\x01';
                        }
                        if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                          il2cpp_codegen_runtime_class_init();
                        }
                        pEVar11 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                        if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
                          il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
                        }
                        if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) &&
                           (pEVar11 != (EventManager_o *)0x0)) {
                          eventParam_00.monitor = _Method_EventManager_SendEvent<HiddenObject>__;
                          eventParam_00.klass = __this_02;
                          EventManager__SendEvent<__Il2CppFullySharedGenericType>
                                    (pEVar11,*(System_String_o **)
                                              (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x78),
                                     eventParam_00,in_x4);
                          return false;
                        }
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
  }
LAB_00e5344c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD.<ShowHiddenItem>d__51$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE534FC (file offset 0xE4F4FC)
// il2cpp signature: Il2CppObject* HUD__ShowHiddenItem_d__51__System_Collections_Generic_IEnumerator_System_Object__get_Current (HUD__ShowHiddenItem_d__51_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HUD_<ShowHiddenItem>d__51__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (HUD__ShowHiddenItem_d__51_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== HUD.<ShowHiddenItem>d__51$$System.Collections.IEnumerator.Reset  @ VA 0xE53504 (file offset 0xE4F504)
// il2cpp signature: void HUD__ShowHiddenItem_d__51__System_Collections_IEnumerator_Reset (HUD__ShowHiddenItem_d__51_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<ShowHiddenItem>d__51__System_Collections_IEnumerator_Reset
               (HUD__ShowHiddenItem_d__51_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_HUD_<ShowHiddenItem>d__51_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== HUD.<ShowHiddenItem>d__51$$System.Collections.IEnumerator.get_Current  @ VA 0xE5353C (file offset 0xE4F53C)
// il2cpp signature: Il2CppObject* HUD__ShowHiddenItem_d__51__System_Collections_IEnumerator_get_Current (HUD__ShowHiddenItem_d__51_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HUD_<ShowHiddenItem>d__51__System_Collections_IEnumerator_get_Current
          (HUD__ShowHiddenItem_d__51_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== HUD.<ShowItem>d__49$$.ctor  @ VA 0xE53544 (file offset 0xE4F544)
// il2cpp signature: void HUD__ShowItem_d__49___ctor (HUD__ShowItem_d__49_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<ShowItem>d__49___ctor(HUD__ShowItem_d__49_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== HUD.<ShowItem>d__49$$System.IDisposable.Dispose  @ VA 0xE5356C (file offset 0xE4F56C)
// il2cpp signature: void HUD__ShowItem_d__49__System_IDisposable_Dispose (HUD__ShowItem_d__49_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<ShowItem>d__49__System_IDisposable_Dispose
               (HUD__ShowItem_d__49_o *__this,MethodInfo *method)

{
  return;
}



// ===== HUD.<ShowItem>d__49$$MoveNext  @ VA 0xE53570 (file offset 0xE4F570)
// il2cpp signature: bool HUD__ShowItem_d__49__MoveNext (HUD__ShowItem_d__49_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HUD_<ShowItem>d__49__MoveNext(HUD__ShowItem_d__49_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_Transform_o *pUVar2;
  UnityEngine_GameObject_o *pUVar3;
  UnityEngine_UI_Text_o *pUVar4;
  UnityEngine_UI_Image_o *__this_00;
  System_String_o *pSVar5;
  UnityEngine_WaitForSeconds_o *__this_01;
  Il2CppObject *pIVar6;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *method_00;
  MethodInfo_F25B98 *in_x4;
  InventoryCell_o *pIVar7;
  long lVar8;
  EventManager_o *pEVar9;
  HUD_o *pHVar10;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam_01;
  undefined1 auStack_48 [8];
  undefined1 uStack_38;
  undefined1 uStack_34;
  
  if ((bRam000000000205a2d6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Text>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a2d6 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  pHVar10 = (__this->fields).__4__this;
  if (iVar1 == 2) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 1) {
      if (iVar1 != 0) {
        return false;
      }
      (__this->fields).__1__state = -1;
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
      pEVar9 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
      }
      if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (pEVar9 != (EventManager_o *)0x0)) {
        uStack_38 = 1;
        eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
        eventParam.klass =
             (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffc8;
        EventManager__SendEvent<__Il2CppFullySharedGenericType>
                  (pEVar9,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x90),eventParam
                   ,in_x4);
        if ((pHVar10 != (HUD_o *)0x0) &&
           (pUVar2 = (pHVar10->fields).eventMessage, pUVar2 != (UnityEngine_Transform_o *)0x0)) {
          UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)pUVar2,(MethodInfo_F0B840 *)auStack_48);
          pUVar2 = (pHVar10->fields).inventory;
          (__this->fields)._eventText_5__2 = (UnityEngine_UI_Text_o *)auStack_48;
          if ((pUVar2 != (UnityEngine_Transform_o *)0x0) &&
             (pUVar3 = UnityEngine_Component__get_gameObject
                                 ((UnityEngine_Component_o *)pUVar2,(MethodInfo *)0x0),
             pUVar3 != (UnityEngine_GameObject_o *)0x0)) {
            UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
            pUVar2 = (pHVar10->fields).mobileControl;
            if ((pUVar2 != (UnityEngine_Transform_o *)0x0) &&
               (pUVar3 = UnityEngine_Component__get_gameObject
                                   ((UnityEngine_Component_o *)pUVar2,(MethodInfo *)0x0),
               pUVar3 != (UnityEngine_GameObject_o *)0x0)) {
              UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
              pUVar4 = (__this->fields)._eventText_5__2;
              if (pUVar4 != (UnityEngine_UI_Text_o *)0x0) {
                UnityEngine_Behaviour__set_enabled
                          ((UnityEngine_Behaviour_o *)pUVar4,false,(MethodInfo *)0x0);
                pUVar3 = (pHVar10->fields).itemView;
                if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
                  UnityEngine_GameObject__SetActive(pUVar3,true,(MethodInfo *)0x0);
                  pIVar7 = (__this->fields).item;
                  if ((pIVar7 != (InventoryCell_o *)0x0) &&
                     (__this_00 = (pHVar10->fields).itemImage,
                     __this_00 != (UnityEngine_UI_Image_o *)0x0)) {
                    method_00 = (MethodInfo *)0x0;
                    UnityEngine_UI_Image__set_sprite
                              (__this_00,(pIVar7->fields).image,(MethodInfo *)0x0);
                    pUVar4 = (pHVar10->fields).itemMessage;
                    if (*(int *)((long)&_DAT_01edf848[9].monitor + 4) == 0) {
                      il2cpp_codegen_runtime_class_init();
                    }
                    if (cRam000000000205a0cf == '\0') {
                      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
                      cRam000000000205a0cf = '\x01';
                    }
                    if (*(int *)((long)&_DAT_01edf848[9].monitor + 4) == 0) {
                      il2cpp_codegen_runtime_class_init();
                    }
                    pIVar7 = (__this->fields).item;
                    if (((pIVar7 != (InventoryCell_o *)0x0) &&
                        (**(long **)&_DAT_01edf848[7].fields != 0)) &&
                       (pSVar5 = MessageManager__GetMessageByPhraseName
                                           (_DAT_01edf848,(pIVar7->fields).messageOnPickup,method_00
                                           ), pUVar4 != (UnityEngine_UI_Text_o *)0x0)) {
                      (*(pUVar4->klass->vtable)._75_set_text.methodPtr)
                                (pUVar4,pSVar5,(pUVar4->klass->vtable)._75_set_text.method);
                      UnityEngine_AudioListener__set_pause(true,(MethodInfo *)0x0);
                      (pHVar10->fields)._resumeAfterItem = false;
                      __this_01 = (UnityEngine_WaitForSeconds_o *)
                                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
                      UnityEngine_WaitForSeconds___ctor(__this_01,0.3,(MethodInfo *)0x0);
                      (__this->fields).__2__current = (Il2CppObject *)__this_01;
                      (__this->fields).__1__state = 1;
                      return true;
                    }
                  }
                }
              }
            }
          }
        }
      }
      goto LAB_00e53a3c;
    }
    (__this->fields).__1__state = -1;
    UnityEngine_Time__set_timeScale(0.0,(MethodInfo *)0x0);
  }
  if (pHVar10 != (HUD_o *)0x0) {
    if ((pHVar10->fields)._resumeAfterItem == false) {
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 2;
      return true;
    }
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
    pEVar9 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (pEVar9 != (EventManager_o *)0x0)) {
      uStack_34 = 0;
      eventParam_00.monitor = _Method_EventManager_SendEvent<bool>__;
      eventParam_00.klass =
           (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffcc;
      EventManager__SendEvent<__Il2CppFullySharedGenericType>
                (pEVar9,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x90),
                 eventParam_00,in_x4);
      pUVar2 = (pHVar10->fields).inventory;
      if ((pUVar2 != (UnityEngine_Transform_o *)0x0) &&
         (pUVar3 = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)pUVar2,(MethodInfo *)0x0),
         pUVar3 != (UnityEngine_GameObject_o *)0x0)) {
        UnityEngine_GameObject__SetActive(pUVar3,true,(MethodInfo *)0x0);
        pUVar2 = (pHVar10->fields).mobileControl;
        if ((pUVar2 != (UnityEngine_Transform_o *)0x0) &&
           (pUVar3 = UnityEngine_Component__get_gameObject
                               ((UnityEngine_Component_o *)pUVar2,(MethodInfo *)0x0),
           pUVar3 != (UnityEngine_GameObject_o *)0x0)) {
          UnityEngine_GameObject__SetActive(pUVar3,true,(MethodInfo *)0x0);
          pUVar4 = (__this->fields)._eventText_5__2;
          if (pUVar4 != (UnityEngine_UI_Text_o *)0x0) {
            UnityEngine_Behaviour__set_enabled
                      ((UnityEngine_Behaviour_o *)pUVar4,true,(MethodInfo *)0x0);
            pUVar3 = (pHVar10->fields).itemView;
            if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
              UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
              pIVar6 = Singleton<object>__get_Instance
                                 (_Method_Singleton<GameManager>_get_Instance__);
              if (pIVar6 != (Il2CppObject *)0x0) {
                UnityEngine_Time__set_timeScale(*(float *)&pIVar6[10].klass,(MethodInfo *)0x0);
                UnityEngine_AudioListener__set_pause(false,(MethodInfo *)0x0);
                if (cRam000000000205a0cb == '\0') {
                  il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                  cRam000000000205a0cb = '\x01';
                }
                if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                  il2cpp_codegen_runtime_class_init();
                }
                lVar8 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
                if ((lVar8 != 0) &&
                   ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8) !=
                    (EventManager_o *)0x0)) {
                  eventParam_01.klass =
                       (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                       (__this->fields).item;
                  eventParam_01.monitor = _Method_EventManager_SendEvent<InventoryCell>__;
                  EventManager__SendEvent<__Il2CppFullySharedGenericType>
                            ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8),
                             *(System_String_o **)(lVar8 + 0x48),eventParam_01,in_x4);
                  return false;
                }
              }
            }
          }
        }
      }
    }
  }
LAB_00e53a3c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD.<ShowItem>d__49$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE53A40 (file offset 0xE4FA40)
// il2cpp signature: Il2CppObject* HUD__ShowItem_d__49__System_Collections_Generic_IEnumerator_System_Object__get_Current (HUD__ShowItem_d__49_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HUD_<ShowItem>d__49__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (HUD__ShowItem_d__49_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== HUD.<ShowItem>d__49$$System.Collections.IEnumerator.Reset  @ VA 0xE53A48 (file offset 0xE4FA48)
// il2cpp signature: void HUD__ShowItem_d__49__System_Collections_IEnumerator_Reset (HUD__ShowItem_d__49_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<ShowItem>d__49__System_Collections_IEnumerator_Reset
               (HUD__ShowItem_d__49_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_HUD_<ShowItem>d__49_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== HUD.<ShowItem>d__49$$System.Collections.IEnumerator.get_Current  @ VA 0xE53A80 (file offset 0xE4FA80)
// il2cpp signature: Il2CppObject* HUD__ShowItem_d__49__System_Collections_IEnumerator_get_Current (HUD__ShowItem_d__49_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HUD_<ShowItem>d__49__System_Collections_IEnumerator_get_Current
          (HUD__ShowItem_d__49_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== HUD.<StartIceEffect>d__57$$.ctor  @ VA 0xE53A88 (file offset 0xE4FA88)
// il2cpp signature: void HUD__StartIceEffect_d__57___ctor (HUD__StartIceEffect_d__57_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<StartIceEffect>d__57___ctor
               (HUD__StartIceEffect_d__57_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== HUD.<StartIceEffect>d__57$$System.IDisposable.Dispose  @ VA 0xE53AB0 (file offset 0xE4FAB0)
// il2cpp signature: void HUD__StartIceEffect_d__57__System_IDisposable_Dispose (HUD__StartIceEffect_d__57_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<StartIceEffect>d__57__System_IDisposable_Dispose
               (HUD__StartIceEffect_d__57_o *__this,MethodInfo *method)

{
  return;
}



// ===== HUD.<StartIceEffect>d__57$$MoveNext  @ VA 0xE53AB4 (file offset 0xE4FAB4)
// il2cpp signature: bool HUD__StartIceEffect_d__57__MoveNext (HUD__StartIceEffect_d__57_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HUD_<StartIceEffect>d__57__MoveNext(HUD__StartIceEffect_d__57_o *__this,MethodInfo *method)

{
  int iVar1;
  Il2CppObject *pIVar2;
  UnityEngine_Material_o *__this_00;
  MethodInfo *in_x2;
  EventManager_o *__this_01;
  HUD_o *pHVar3;
  float fVar4;
  float fVar5;
  float fVar6;
  
  if ((bRam000000000205a2d7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10946);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4321);
    bRam000000000205a2d7 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pHVar3 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if (pHVar3 == (HUD_o *)0x0) goto LAB_00e53d14;
    fVar6 = (pHVar3->fields).deathTime;
    fVar5 = (__this->fields)._time_5__3;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    fVar4 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
    if (pHVar3 == (HUD_o *)0x0) goto LAB_00e53d14;
    fVar6 = (pHVar3->fields).deathTime;
    fVar5 = 0.0;
    (__this->fields)._time_5__3 = 0.0;
    (__this->fields)._cutoff_5__4 = 1.0;
    (__this->fields)._curCutoff_5__5 = 1.0;
    (__this->fields)._step_5__2 = fVar4 / fVar6;
  }
  if (fVar5 <= fVar6) {
    fVar5 = UnityEngine_Time__get_timeScale((MethodInfo *)0x0);
    if (fVar5 != 1.0) {
LAB_00e53cec:
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 1;
      return true;
    }
    if ((pHVar3->fields)._isFreezing == false) {
      fVar5 = (__this->fields)._curCutoff_5__5 + (__this->fields)._step_5__2 * 3.0;
    }
    else {
      fVar6 = (__this->fields)._time_5__3;
      fVar5 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
      fVar6 = fVar6 + fVar5;
      fVar5 = (pHVar3->fields).deathTime;
      (__this->fields)._time_5__3 = fVar6;
      fVar5 = (__this->fields)._cutoff_5__4 + (fVar6 * -0.77) / fVar5;
    }
    __this_00 = (pHVar3->fields)._iceMaterial;
    (__this->fields)._curCutoff_5__5 = fVar5;
    if (__this_00 == (UnityEngine_Material_o *)0x0) goto LAB_00e53d14;
    in_x2 = (MethodInfo *)0x0;
    UnityEngine_Material__SetFloat(__this_00,_StringLiteral_10946,fVar5,(MethodInfo *)0x0);
    if (((pHVar3->fields)._isFreezing != false) ||
       ((__this->fields)._curCutoff_5__5 < (__this->fields)._cutoff_5__4)) goto LAB_00e53cec;
    fVar5 = (__this->fields)._time_5__3;
    fVar6 = (pHVar3->fields).deathTime;
  }
  if (fVar6 <= fVar5) {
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
    __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    if ((**(long **)(_DAT_01edd5d8 + 0xb8) == 0) || (__this_01 == (EventManager_o *)0x0))
    goto LAB_00e53d14;
    EventManager__SendEvent
              (__this_01,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x58),in_x2);
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) &&
     ((HintManager_o *)pIVar2[7].monitor != (HintManager_o *)0x0)) {
    HintManager__Done((HintManager_o *)pIVar2[7].monitor,_StringLiteral_4321,in_x2);
    return false;
  }
LAB_00e53d14:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HUD.<StartIceEffect>d__57$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE53E18 (file offset 0xE4FE18)
// il2cpp signature: Il2CppObject* HUD__StartIceEffect_d__57__System_Collections_Generic_IEnumerator_System_Object__get_Current (HUD__StartIceEffect_d__57_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HUD_<StartIceEffect>d__57__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (HUD__StartIceEffect_d__57_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== HUD.<StartIceEffect>d__57$$System.Collections.IEnumerator.Reset  @ VA 0xE53E20 (file offset 0xE4FE20)
// il2cpp signature: void HUD__StartIceEffect_d__57__System_Collections_IEnumerator_Reset (HUD__StartIceEffect_d__57_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HUD_<StartIceEffect>d__57__System_Collections_IEnumerator_Reset
               (HUD__StartIceEffect_d__57_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_HUD_<StartIceEffect>d__57_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== HUD.<StartIceEffect>d__57$$System.Collections.IEnumerator.get_Current  @ VA 0xE53E58 (file offset 0xE4FE58)
// il2cpp signature: Il2CppObject* HUD__StartIceEffect_d__57__System_Collections_IEnumerator_get_Current (HUD__StartIceEffect_d__57_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HUD_<StartIceEffect>d__57__System_Collections_IEnumerator_get_Current
          (HUD__StartIceEffect_d__57_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


