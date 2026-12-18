// Ghidra 11.4.2 decompilation of IL2CPP class InventoryItem from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== InventoryItem$$Start  @ VA 0xE36808 (file offset 0xE32808)
// il2cpp signature: void InventoryItem__Start (InventoryItem_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryItem__Start(InventoryItem_o *__this,MethodInfo *method)

{
  UnityEngine_Object_o *x;
  long lVar1;
  bool bVar2;
  int32_t iVar3;
  UnityEngine_Object_o *pUVar4;
  System_String_o *name;
  ProgressInfo_o *pPVar5;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_Renderer_o *__this_01;
  UnityEngine_Material_o *__this_02;
  MethodInfo_1016FA8 *in_x3;
  System_Collections_Generic_List_T__o *__this_03;
  ProgressManager_o *__this_04;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar6;
  UnityEngine_Color_o UVar7;
  undefined4 uStack_28;
  undefined4 uStack_24;
  
  if ((bRam000000000205a198 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<BoxCollider>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<Renderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Any<DifficultyType>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<DifficultyType>_Contains__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a198 = 1;
  }
  bVar2 = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)
                     (__this->fields).difficultyTypes,
                     _Method_System_Linq_Enumerable_Any<DifficultyType>__);
  if (bVar2) {
    __this_03 = (System_Collections_Generic_List_T__o *)(__this->fields).difficultyTypes;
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
    if ((**(long **)(_SettingsManager_TypeInfo + 0xb8) == 0) ||
       (__this_03 == (System_Collections_Generic_List_T__o *)0x0)) goto LAB_00e36b64;
    uStack_28 = *(undefined4 *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x18);
    UVar6.monitor = _Method_System_Collections_Generic_List<DifficultyType>_Contains__;
    UVar6.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffd8
    ;
    bVar2 = System_Collections_Generic_List<__Il2CppFullySharedGenericType>__Contains
                      (__this_03,UVar6,in_x3);
    if (!bVar2) {
      pUVar4 = (UnityEngine_Object_o *)
               UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
      }
      UnityEngine_Object__Destroy(pUVar4,(MethodInfo *)0x0);
      return;
    }
  }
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
  __this_04 = (ProgressManager_o *)**(undefined8 **)(_DAT_01ee0538 + 0xb8);
  pUVar4 = (UnityEngine_Object_o *)
           UnityEngine_Component__get_gameObject
                     ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if ((pUVar4 != (UnityEngine_Object_o *)0x0) &&
     (name = UnityEngine_Object__get_name(pUVar4,(MethodInfo *)0x0),
     __this_04 != (ProgressManager_o *)0x0)) {
    pPVar5 = ProgressManager__GetInventoryObject(__this_04,name,(MethodInfo *)0x0);
    if (pPVar5 != (ProgressInfo_o *)0x0) {
      if ((pPVar5->fields)._Taken_k__BackingField != false) {
        __this_00 = UnityEngine_Component__get_gameObject
                              ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
          return;
        }
        goto LAB_00e36b64;
      }
      UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
      pUVar4 = (UnityEngine_Object_o *)CONCAT44(uStack_24,uStack_28);
      UVar6 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                        ((UnityEngine_Component_o *)__this,
                         (MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
      x = (UnityEngine_Object_o *)CONCAT44(uStack_24,uStack_28);
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,UVar6.monitor);
      }
      bVar2 = UnityEngine_Object__op_Inequality
                        (pUVar4,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
      if (bVar2) {
        if (pUVar4 == (UnityEngine_Object_o *)0x0) goto LAB_00e36b64;
        bVar2 = UnityEngine_Renderer__get_enabled
                          ((UnityEngine_Renderer_o *)pUVar4,(MethodInfo *)0x0);
        if (!bVar2) {
          UnityEngine_Renderer__set_enabled((UnityEngine_Renderer_o *)pUVar4,true,(MethodInfo *)0x0)
          ;
        }
      }
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      bVar2 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
      if (bVar2) {
        if (x == (UnityEngine_Object_o *)0x0) goto LAB_00e36b64;
        bVar2 = UnityEngine_Collider__get_enabled((UnityEngine_Collider_o *)x,(MethodInfo *)0x0);
        if (!bVar2) {
          UnityEngine_Collider__set_enabled((UnityEngine_Collider_o *)x,true,(MethodInfo *)0x0);
        }
      }
    }
    UVar6 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                      ((UnityEngine_Component_o *)__this,
                       (MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
    lVar1 = _DAT_01edfdb0;
    pUVar4 = (UnityEngine_Object_o *)CONCAT44(uStack_24,uStack_28);
    (__this->fields)._renderer = (UnityEngine_Renderer_o *)pUVar4;
    if (*(int *)(lVar1 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(lVar1,UVar6.monitor);
    }
    bVar2 = UnityEngine_Object__op_Inequality(pUVar4,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if (bVar2) {
      __this_01 = (__this->fields)._renderer;
      if ((__this_01 == (UnityEngine_Renderer_o *)0x0) ||
         (__this_02 = UnityEngine_Renderer__get_material(__this_01,(MethodInfo *)0x0),
         __this_02 == (UnityEngine_Material_o *)0x0)) goto LAB_00e36b64;
      UVar7 = UnityEngine_Material__get_color(__this_02,(MethodInfo *)0x0);
      iVar3 = func_0x00e3c5b0(UVar7.fields.r,UVar7.fields.g,UVar7.fields.b,UVar7.fields.a,0);
      (__this->fields)._realColor.fields.rgba = iVar3;
    }
    return;
  }
LAB_00e36b64:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== InventoryItem$$OnPickup  @ VA 0xE36B68 (file offset 0xE32B68)
// il2cpp signature: void InventoryItem__OnPickup (InventoryItem_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryItem__OnPickup(InventoryItem_o *__this,MethodInfo *method)

{
  UnityEngine_Object_o *__this_00;
  System_String_o *name;
  ProgressInfo_o *__this_01;
  UnityEngine_GameObject_o *__this_02;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  ProgressManager_o *__this_03;
  
  if ((bRam000000000205a199 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0530);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a199 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0ca == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a0ca = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
  }
  __this_03 = (ProgressManager_o *)**(undefined8 **)(_DAT_01ee0538 + 0xb8);
  __this_00 = (UnityEngine_Object_o *)
              UnityEngine_Component__get_gameObject
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 != (UnityEngine_Object_o *)0x0) {
    name = UnityEngine_Object__get_name(__this_00,(MethodInfo *)0x0);
    __this_01 = (ProgressInfo_o *)il2cpp_codegen_object_new(_DAT_01ee0530);
    ProgressInfo___ctor(__this_01,(MethodInfo *)0x0);
    if ((__this_01 != (ProgressInfo_o *)0x0) &&
       ((__this_01->fields)._Taken_k__BackingField = true, __this_03 != (ProgressManager_o *)0x0)) {
      ProgressManager__AddInventoryObject(__this_03,name,__this_01,(MethodInfo *)0x0);
      __this_02 = UnityEngine_Component__get_gameObject
                            ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (__this_02 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(__this_02,false,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== InventoryItem$$OnApplicationQuit  @ VA 0xE36C84 (file offset 0xE32C84)
// il2cpp signature: void InventoryItem__OnApplicationQuit (InventoryItem_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryItem__OnApplicationQuit(InventoryItem_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== InventoryItem$$OnEnable  @ VA 0xE36C90 (file offset 0xE32C90)
// il2cpp signature: void InventoryItem__OnEnable (InventoryItem_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryItem__OnEnable(InventoryItem_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  System_Action_o *listener_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *pEVar2;
  System_String_o *pSVar3;
  
  if ((bRam000000000205a19a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d08);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<IInteractable>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_InventoryItem_OffHighlightItem__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_InventoryItem_OnHighlightItem__);
    bRam000000000205a19a = 1;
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
  pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar1 != 0) {
    pSVar3 = *(System_String_o **)(lVar1 + 0x60);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d08);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar2 != (EventManager_o *)0x0) {
      EventManager__StartListening<__Il2CppFullySharedGenericType>
                (pEVar2,pSVar3,listener,_Method_EventManager_StartListening<IInteractable>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if (lVar1 != 0) {
        pSVar3 = *(System_String_o **)(lVar1 + 0x68);
        pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        listener_00 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
        System_Action___ctor();
        if (pEVar2 != (EventManager_o *)0x0) {
          EventManager__StartListening(pEVar2,pSVar3,listener_00,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== InventoryItem$$OnDisable  @ VA 0xE36E80 (file offset 0xE32E80)
// il2cpp signature: void InventoryItem__OnDisable (InventoryItem_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryItem__OnDisable(InventoryItem_o *__this,MethodInfo *method)

{
  System_Action_T__o *listener;
  System_Action_o *listener_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  long lVar1;
  EventManager_o *pEVar2;
  System_String_o *pSVar3;
  
  if ((bRam000000000205a19b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d08);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<IInteractable>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_InventoryItem_OffHighlightItem__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_InventoryItem_OnHighlightItem__);
    bRam000000000205a19b = 1;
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
  pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
  if (lVar1 != 0) {
    pSVar3 = *(System_String_o **)(lVar1 + 0x60);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d08);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar2 != (EventManager_o *)0x0) {
      EventManager__StopListening<__Il2CppFullySharedGenericType>
                (pEVar2,pSVar3,listener,_Method_EventManager_StopListening<IInteractable>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if (lVar1 != 0) {
        pSVar3 = *(System_String_o **)(lVar1 + 0x68);
        pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        listener_00 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
        System_Action___ctor();
        if (pEVar2 != (EventManager_o *)0x0) {
          EventManager__StopListening(pEVar2,pSVar3,listener_00,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== InventoryItem$$OnHighlightItem  @ VA 0xE3708C (file offset 0xE3308C)
// il2cpp signature: void InventoryItem__OnHighlightItem (InventoryItem_o* __this, IInteractable_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryItem__OnHighlightItem
               (InventoryItem_o *__this,IInteractable_o *item,MethodInfo *method)

{
  bool bVar1;
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Coroutine_o *pUVar2;
  MethodInfo *method_00;
  UnityEngine_Object_o *x;
  
  if ((bRam000000000205a19c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a19c = 1;
  }
  if (__this == (InventoryItem_o *)item) {
    x = (UnityEngine_Object_o *)(__this->fields)._renderer;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar1 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if ((bVar1) && ((__this->fields)._isFlashing == false)) {
      routine = InventoryItem__FlashObject(__this,method_00);
      pUVar2 = UnityEngine_MonoBehaviour__StartCoroutine
                         ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      (__this->fields)._flashCoroutine = pUVar2;
    }
  }
  return;
}



// ===== InventoryItem$$FlashObject  @ VA 0xE37124 (file offset 0xE33124)
// il2cpp signature: System_Collections_IEnumerator_o* InventoryItem__FlashObject (InventoryItem_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
InventoryItem__FlashObject(InventoryItem_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a19e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&InventoryItem_<FlashObject>d__20_TypeInfo);
    bRam000000000205a19e = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_InventoryItem_<FlashObject>d__20_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== InventoryItem$$OffHighlightItem  @ VA 0xE37184 (file offset 0xE33184)
// il2cpp signature: void InventoryItem__OffHighlightItem (InventoryItem_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryItem__OffHighlightItem(InventoryItem_o *__this,MethodInfo *method)

{
  uint uVar1;
  bool bVar2;
  UnityEngine_Renderer_o *__this_00;
  UnityEngine_Material_o *__this_01;
  MethodInfo *extraout_x1;
  UnityEngine_Object_o *x;
  UnityEngine_Color_o value;
  
  if ((bRam000000000205a19d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a19d = 1;
    method = extraout_x1;
  }
  x = (UnityEngine_Object_o *)(__this->fields)._renderer;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar2 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar2) {
    if ((__this->fields)._isFlashing != false) {
      UnityEngine_MonoBehaviour__StopCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,(__this->fields)._flashCoroutine,
                 (MethodInfo *)0x0);
      (__this->fields)._isFlashing = false;
    }
    __this_00 = (__this->fields)._renderer;
    if ((__this_00 != (UnityEngine_Renderer_o *)0x0) &&
       (__this_01 = UnityEngine_Renderer__get_material(__this_00,(MethodInfo *)0x0),
       __this_01 != (UnityEngine_Material_o *)0x0)) {
      uVar1 = (__this->fields)._realColor.fields.rgba;
      value.fields.a = (float)(uVar1 >> 0x18) / 255.0;
      value.fields.g = (float)(uVar1 >> 8 & 0xff) / 255.0;
      value.fields.r = (float)(uVar1 & 0xff) / 255.0;
      value.fields.b = (float)(uVar1 >> 0x10 & 0xff) / 255.0;
      UnityEngine_Material__set_color(__this_01,value,(MethodInfo *)0x0);
      return;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== InventoryItem.<FlashObject>d__20$$.ctor  @ VA 0xE3726C (file offset 0xE3326C)
// il2cpp signature: void InventoryItem__FlashObject_d__20___ctor (InventoryItem__FlashObject_d__20_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryItem_<FlashObject>d__20___ctor
               (InventoryItem__FlashObject_d__20_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== InventoryItem$$.ctor  @ VA 0xE37294 (file offset 0xE33294)
// il2cpp signature: void InventoryItem___ctor (InventoryItem_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryItem___ctor(InventoryItem_o *__this,MethodInfo *method)

{
  (__this->fields).flashingIn = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== InventoryItem$$.cctor  @ VA 0xE372A4 (file offset 0xE332A4)
// il2cpp signature: void InventoryItem___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryItem___cctor(MethodInfo *method)

{
  if ((bRam000000000205a19f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edee80);
    bRam000000000205a19f = 1;
  }
  **(undefined4 **)(_DAT_01edee80 + 0xb8) = 0x3e19999a;
  return;
}



// ===== InventoryItem.<FlashObject>d__20$$System.IDisposable.Dispose  @ VA 0xE372F4 (file offset 0xE332F4)
// il2cpp signature: void InventoryItem__FlashObject_d__20__System_IDisposable_Dispose (InventoryItem__FlashObject_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryItem_<FlashObject>d__20__System_IDisposable_Dispose
               (InventoryItem__FlashObject_d__20_o *__this,MethodInfo *method)

{
  return;
}



// ===== InventoryItem.<FlashObject>d__20$$MoveNext  @ VA 0xE372F8 (file offset 0xE332F8)
// il2cpp signature: bool InventoryItem__FlashObject_d__20__MoveNext (InventoryItem__FlashObject_d__20_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool InventoryItem_<FlashObject>d__20__MoveNext
               (InventoryItem__FlashObject_d__20_o *__this,MethodInfo *method)

{
  UnityEngine_Renderer_o *__this_00;
  UnityEngine_Material_o *__this_01;
  UnityEngine_WaitForSeconds_o *__this_02;
  int iVar1;
  InventoryItem_o *pIVar2;
  float fVar3;
  UnityEngine_Color_o value;
  
  if ((bRam000000000205a1a0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edee80);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a1a0 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pIVar2 = (__this->fields).__4__this;
  if (iVar1 != 1) {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (pIVar2 == (InventoryItem_o *)0x0) goto LAB_00e3745c;
    (pIVar2->fields)._isFlashing = true;
    goto LAB_00e373fc;
  }
  (__this->fields).__1__state = -1;
  if (pIVar2 == (InventoryItem_o *)0x0) goto LAB_00e3745c;
  iVar1 = (pIVar2->fields).redCol;
  if ((pIVar2->fields).flashingIn == false) {
    if (iVar1 < 0xfa) goto LAB_00e373a8;
    (pIVar2->fields).flashingIn = true;
  }
  else {
    if (iVar1 < 0x65) {
      (pIVar2->fields).flashingIn = false;
LAB_00e373a8:
      iVar1 = iVar1 + 0x19;
    }
    else {
      iVar1 = iVar1 + -0x19;
    }
    (pIVar2->fields).redCol = iVar1;
  }
  __this_00 = (pIVar2->fields)._renderer;
  if ((__this_00 == (UnityEngine_Renderer_o *)0x0) ||
     (__this_01 = UnityEngine_Renderer__get_material(__this_00,(MethodInfo *)0x0),
     __this_01 == (UnityEngine_Material_o *)0x0)) {
LAB_00e3745c:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  fVar3 = (float)NEON_ucvtf((uint)(byte)(pIVar2->fields).blueCol);
  value.fields.b = fVar3 / 255.0;
  fVar3 = (float)NEON_ucvtf((uint)(byte)(pIVar2->fields).greenCol);
  value.fields.g = fVar3 / 255.0;
  fVar3 = (float)NEON_ucvtf((uint)(byte)(pIVar2->fields).redCol);
  value.fields.r = fVar3 / 255.0;
  value.fields.a = 1.0;
  UnityEngine_Material__set_color(__this_01,value,(MethodInfo *)0x0);
LAB_00e373fc:
  if (*(int *)(_DAT_01edee80 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  fVar3 = **(float **)(_DAT_01edee80 + 0xb8);
  __this_02 = (UnityEngine_WaitForSeconds_o *)
              il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
  UnityEngine_WaitForSeconds___ctor(__this_02,fVar3,(MethodInfo *)0x0);
  (__this->fields).__2__current = (Il2CppObject *)__this_02;
  (__this->fields).__1__state = 1;
  return true;
}



// ===== InventoryItem.<FlashObject>d__20$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE37460 (file offset 0xE33460)
// il2cpp signature: Il2CppObject* InventoryItem__FlashObject_d__20__System_Collections_Generic_IEnumerator_System_Object__get_Current (InventoryItem__FlashObject_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
InventoryItem_<FlashObject>d__20__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (InventoryItem__FlashObject_d__20_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== InventoryItem.<FlashObject>d__20$$System.Collections.IEnumerator.Reset  @ VA 0xE37468 (file offset 0xE33468)
// il2cpp signature: void InventoryItem__FlashObject_d__20__System_Collections_IEnumerator_Reset (InventoryItem__FlashObject_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryItem_<FlashObject>d__20__System_Collections_IEnumerator_Reset
               (InventoryItem__FlashObject_d__20_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_InventoryItem_<FlashObject>d__20_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== InventoryItem.<FlashObject>d__20$$System.Collections.IEnumerator.get_Current  @ VA 0xE374A0 (file offset 0xE334A0)
// il2cpp signature: Il2CppObject* InventoryItem__FlashObject_d__20__System_Collections_IEnumerator_get_Current (InventoryItem__FlashObject_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
InventoryItem_<FlashObject>d__20__System_Collections_IEnumerator_get_Current
          (InventoryItem__FlashObject_d__20_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


