// Ghidra 11.4.2 decompilation of IL2CPP class ItemDragAndDropHandler from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ItemDragAndDropHandler$$get_IsDragable  @ VA 0xE546D8 (file offset 0xE506D8)
// il2cpp signature: bool ItemDragAndDropHandler__get_IsDragable (ItemDragAndDropHandler_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool ItemDragAndDropHandler__get_IsDragable(ItemDragAndDropHandler_o *__this,MethodInfo *method)

{
  return (__this->fields)._InventoryItem_k__BackingField != (InventoryCell_o *)0x0;
}



// ===== ItemDragAndDropHandler$$get_InventoryItem  @ VA 0xE546E8 (file offset 0xE506E8)
// il2cpp signature: InventoryCell_o* ItemDragAndDropHandler__get_InventoryItem (ItemDragAndDropHandler_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

InventoryCell_o *
ItemDragAndDropHandler__get_InventoryItem(ItemDragAndDropHandler_o *__this,MethodInfo *method)

{
  return (__this->fields)._InventoryItem_k__BackingField;
}



// ===== ItemDragAndDropHandler$$set_InventoryItem  @ VA 0xE546F0 (file offset 0xE506F0)
// il2cpp signature: void ItemDragAndDropHandler__set_InventoryItem (ItemDragAndDropHandler_o* __this, InventoryCell_o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ItemDragAndDropHandler__set_InventoryItem
               (ItemDragAndDropHandler_o *__this,InventoryCell_o *value,MethodInfo *method)

{
  (__this->fields)._InventoryItem_k__BackingField = value;
  return;
}



// ===== ItemDragAndDropHandler$$Start  @ VA 0xE546F8 (file offset 0xE506F8)
// il2cpp signature: void ItemDragAndDropHandler__Start (ItemDragAndDropHandler_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ItemDragAndDropHandler__Start(ItemDragAndDropHandler_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_Transform_o *pUVar1;
  
  if ((bRam000000000205a2db & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5005);
    bRam000000000205a2db = 1;
  }
  __this_00 = UnityEngine_GameObject__Find(_StringLiteral_5005,(MethodInfo *)0x0);
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    pUVar1 = UnityEngine_GameObject__get_transform(__this_00,(MethodInfo *)0x0);
    (__this->fields)._HUD = pUVar1;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ItemDragAndDropHandler$$SetInventoryItem  @ VA 0xE54758 (file offset 0xE50758)
// il2cpp signature: void ItemDragAndDropHandler__SetInventoryItem (ItemDragAndDropHandler_o* __this, InventoryCell_o* inventoryItem, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ItemDragAndDropHandler__SetInventoryItem
               (ItemDragAndDropHandler_o *__this,InventoryCell_o *inventoryItem,MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  UnityEngine_Sprite_o *value;
  float opacity;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  UnityEngine_UI_Image_o *pUStack_28;
  
  if ((bRam000000000205a2dc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Image>__);
    bRam000000000205a2dc = 1;
  }
  (__this->fields)._InventoryItem_k__BackingField = inventoryItem;
  __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
              UnityEngine_Component__get_transform
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
    UVar1 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                      ((UnityEngine_Component_o *)__this_00,
                       (MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
    __this_00 = UVar1.klass;
    if (inventoryItem == (InventoryCell_o *)0x0) {
      value = (UnityEngine_Sprite_o *)0x0;
    }
    else {
      value = (inventoryItem->fields).image;
    }
    if (pUStack_28 != (UnityEngine_UI_Image_o *)0x0) {
      UnityEngine_UI_Image__set_sprite(pUStack_28,value,(MethodInfo *)0x0);
      opacity = 0.0;
      if ((__this->fields)._InventoryItem_k__BackingField != (InventoryCell_o *)0x0) {
        opacity = 0.8;
      }
      ImageExtention__SetOpacity(pUStack_28,opacity,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this_00);
}



// ===== ItemDragAndDropHandler$$OnBeginDrag  @ VA 0xE54810 (file offset 0xE50810)
// il2cpp signature: void ItemDragAndDropHandler__OnBeginDrag (ItemDragAndDropHandler_o* __this, UnityEngine_EventSystems_PointerEventData_o* eventData, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ItemDragAndDropHandler__OnBeginDrag
               (ItemDragAndDropHandler_o *__this,
               UnityEngine_EventSystems_PointerEventData_o *eventData,MethodInfo *method)

{
  UnityEngine_Transform_o *pUVar1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  MethodInfo_F25B98 *in_x4;
  long lVar2;
  EventManager_o *__this_01;
  System_String_o *eventName;
  UnityEngine_Vector3_o UVar3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  
  if ((bRam000000000205a2dd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<HapticVibration>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddd38);
    bRam000000000205a2dd = 1;
  }
  if ((__this->fields)._InventoryItem_k__BackingField != (InventoryCell_o *)0x0) {
    pUVar1 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (pUVar1 != (UnityEngine_Transform_o *)0x0) {
      UVar3 = UnityEngine_Transform__get_localPosition(pUVar1,(MethodInfo *)0x0);
      (__this->fields)._startPosition.fields.x = UVar3.fields.x;
      (__this->fields)._startPosition.fields.y = UVar3.fields.y;
      (__this->fields)._startPosition.fields.z = UVar3.fields.z;
      pUVar1 = UnityEngine_Component__get_transform
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (pUVar1 != (UnityEngine_Transform_o *)0x0) {
        pUVar1 = UnityEngine_Transform__get_parent(pUVar1,(MethodInfo *)0x0);
        lVar2 = _DAT_01edd5a0;
        (__this->fields)._inventoryPanel = pUVar1;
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
        __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
        }
        lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
        if (lVar2 != 0) {
          eventName = *(System_String_o **)(lVar2 + 0xf8);
          __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                      il2cpp_codegen_object_new(_DAT_01eddd38);
          Events_EventsParams_Game_HapticVibration___ctor
                    ((Events_EventsParams_Game_HapticVibration_o *)__this_00,4,0.0,(MethodInfo *)0x0
                    );
          if (__this_01 != (EventManager_o *)0x0) {
            eventParam.monitor = _Method_EventManager_SendEvent<HapticVibration>__;
            eventParam.klass = __this_00;
            EventManager__SendEvent<__Il2CppFullySharedGenericType>
                      (__this_01,eventName,eventParam,in_x4);
            return;
          }
        }
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== ItemDragAndDropHandler$$OnDrag  @ VA 0xE54988 (file offset 0xE50988)
// il2cpp signature: void ItemDragAndDropHandler__OnDrag (ItemDragAndDropHandler_o* __this, UnityEngine_EventSystems_PointerEventData_o* eventData, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ItemDragAndDropHandler__OnDrag
               (ItemDragAndDropHandler_o *__this,
               UnityEngine_EventSystems_PointerEventData_o *eventData,MethodInfo *method)

{
  UnityEngine_Transform_o *pUVar1;
  UnityEngine_Vector3_o value;
  
  if ((__this->fields)._InventoryItem_k__BackingField == (InventoryCell_o *)0x0) {
    return;
  }
  pUVar1 = UnityEngine_Component__get_transform((UnityEngine_Component_o *)__this,(MethodInfo *)0x0)
  ;
  if ((eventData != (UnityEngine_EventSystems_PointerEventData_o *)0x0) &&
     (pUVar1 != (UnityEngine_Transform_o *)0x0)) {
    value.fields.z = 0.0;
    value.fields._0_8_ = (eventData->fields)._position_k__BackingField.fields;
    UnityEngine_Transform__set_position(pUVar1,value,(MethodInfo *)0x0);
    pUVar1 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (pUVar1 != (UnityEngine_Transform_o *)0x0) {
      UnityEngine_Transform__SetParent(pUVar1,(__this->fields)._HUD,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ItemDragAndDropHandler$$OnEndDrag  @ VA 0xE549F8 (file offset 0xE509F8)
// il2cpp signature: void ItemDragAndDropHandler__OnEndDrag (ItemDragAndDropHandler_o* __this, UnityEngine_EventSystems_PointerEventData_o* eventData, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ItemDragAndDropHandler__OnEndDrag
               (ItemDragAndDropHandler_o *__this,
               UnityEngine_EventSystems_PointerEventData_o *eventData,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Transform_o *pUVar2;
  InventoryCell_o *pIVar3;
  Il2CppObject *pIVar4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo_F25B98 *in_x4;
  long lVar5;
  EventManager_o *__this_01;
  System_String_o *eventName;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  
  if ((bRam000000000205a2de & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<HapticVibration>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddd38);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a2de = 1;
  }
  if ((__this->fields)._InventoryItem_k__BackingField == (InventoryCell_o *)0x0) {
    return;
  }
  pUVar2 = UnityEngine_Component__get_transform((UnityEngine_Component_o *)__this,(MethodInfo *)0x0)
  ;
  if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
    method_01 = (MethodInfo *)0x0;
    UnityEngine_Transform__SetParent(pUVar2,(__this->fields)._inventoryPanel,(MethodInfo *)0x0);
    pUVar2 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
      UnityEngine_Transform__set_localPosition
                (pUVar2,(UnityEngine_Vector3_o)(__this->fields)._startPosition.fields,
                 (MethodInfo *)0x0);
      pIVar3 = (__this->fields)._InventoryItem_k__BackingField;
      if (pIVar3 != (InventoryCell_o *)0x0) {
        bVar1 = InventoryCell__OnApply(pIVar3,method_00);
        if (!bVar1) {
          return;
        }
        pIVar3 = (__this->fields)._InventoryItem_k__BackingField;
        if (pIVar3 != (InventoryCell_o *)0x0) {
          if ((pIVar3->fields).notDropped != false) {
            return;
          }
          bVar1 = System_String__IsNullOrEmpty((pIVar3->fields).hintIdDrop,(MethodInfo *)0x0);
          if (!bVar1) {
            pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if (((pIVar4 == (Il2CppObject *)0x0) ||
                (pIVar3 = (__this->fields)._InventoryItem_k__BackingField,
                pIVar3 == (InventoryCell_o *)0x0)) ||
               ((HintManager_o *)pIVar4[7].monitor == (HintManager_o *)0x0)) goto LAB_00e54bf4;
            HintManager__Done((HintManager_o *)pIVar4[7].monitor,(pIVar3->fields).hintIdDrop,
                              method_01);
          }
          pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if ((pIVar4 != (Il2CppObject *)0x0) && (pIVar4[4].klass != (Il2CppClass *)0x0)) {
            InventoryManager__RemoveItem
                      ((InventoryManager_o *)pIVar4[4].klass,
                       (__this->fields)._InventoryItem_k__BackingField,method_01);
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
            lVar5 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
            if (lVar5 != 0) {
              eventName = *(System_String_o **)(lVar5 + 0xf8);
              __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                          il2cpp_codegen_object_new(_DAT_01eddd38);
              Events_EventsParams_Game_HapticVibration___ctor
                        ((Events_EventsParams_Game_HapticVibration_o *)__this_00,1,0.0,
                         (MethodInfo *)0x0);
              if (__this_01 != (EventManager_o *)0x0) {
                eventParam.monitor = _Method_EventManager_SendEvent<HapticVibration>__;
                eventParam.klass = __this_00;
                EventManager__SendEvent<__Il2CppFullySharedGenericType>
                          (__this_01,eventName,eventParam,in_x4);
                return;
              }
            }
          }
        }
      }
    }
  }
LAB_00e54bf4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ItemDragAndDropHandler$$.ctor  @ VA 0xE54CA8 (file offset 0xE50CA8)
// il2cpp signature: void ItemDragAndDropHandler___ctor (ItemDragAndDropHandler_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ItemDragAndDropHandler___ctor(ItemDragAndDropHandler_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


