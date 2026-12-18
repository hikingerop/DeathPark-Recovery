// Ghidra 11.4.2 decompilation of IL2CPP class InteractWithInventoryItem from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== InteractWithInventoryItem$$Start  @ VA 0xE2754C (file offset 0xE2354C)
// il2cpp signature: void InteractWithInventoryItem__Start (InteractWithInventoryItem_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InteractWithInventoryItem__Start(InteractWithInventoryItem_o *__this,MethodInfo *method)

{
  int iVar1;
  long lVar2;
  bool bVar3;
  int32_t iVar4;
  UnityEngine_Object_o *__this_00;
  System_String_o *name;
  ProgressInfo_o *pPVar5;
  UnityEngine_Renderer_o *__this_01;
  UnityEngine_Material_o *__this_02;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  System_Boolean_array *pSVar6;
  ProgressManager_o *__this_03;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar7;
  UnityEngine_Color_o UVar8;
  UnityEngine_Object_o *pUStack_28;
  
  if ((bRam000000000205a0f8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edabb8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<Renderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a0f8 = 1;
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
  if ((__this_00 == (UnityEngine_Object_o *)0x0) ||
     (name = UnityEngine_Object__get_name(__this_00,(MethodInfo *)0x0),
     __this_03 == (ProgressManager_o *)0x0)) goto LAB_00e276f4;
  pPVar5 = ProgressManager__GetInteractableObject(__this_03,name,(MethodInfo *)0x0);
  if ((pPVar5 == (ProgressInfo_o *)0x0) ||
     (pSVar6 = (pPVar5->fields)._UsedList_k__BackingField, pSVar6 == (System_Boolean_array *)0x0)) {
    pSVar6 = (__this->fields).usedList;
    if (pSVar6 != (System_Boolean_array *)0x0) goto LAB_00e27648;
LAB_00e27650:
    pSVar6 = (System_Boolean_array *)il2cpp_codegen_array_new(_DAT_01edabb8,1);
    (__this->fields).usedList = pSVar6;
  }
  else {
    if (__this == (InteractWithInventoryItem_o *)0x0) goto LAB_00e276f4;
    (__this->fields).usedList = pSVar6;
LAB_00e27648:
    if (pSVar6->max_length == 0) goto LAB_00e27650;
  }
  UVar7 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  lVar2 = _DAT_01edfdb0;
  iVar1 = *(int *)(_DAT_01edfdb0 + 0xe4);
  (__this->fields)._renderer = (UnityEngine_Renderer_o *)pUStack_28;
  if (iVar1 == 0) {
    il2cpp_codegen_runtime_class_init(lVar2,UVar7.monitor);
  }
  bVar3 = UnityEngine_Object__op_Inequality
                    (pUStack_28,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if ((bVar3) && ((__this->fields).notFlashing == false)) {
    __this_01 = (__this->fields)._renderer;
    if ((__this_01 == (UnityEngine_Renderer_o *)0x0) ||
       (__this_02 = UnityEngine_Renderer__get_material(__this_01,(MethodInfo *)0x0),
       __this_02 == (UnityEngine_Material_o *)0x0)) {
LAB_00e276f4:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UVar8 = UnityEngine_Material__get_color(__this_02,(MethodInfo *)0x0);
    iVar4 = func_0x00e3c5b0(UVar8.fields.r,UVar8.fields.g,UVar8.fields.b,UVar8.fields.a,0);
    (__this->fields)._realColor.fields.rgba = iVar4;
  }
  return;
}



// ===== InteractWithInventoryItem$$.ctor  @ VA 0xE27A28 (file offset 0xE23A28)
// il2cpp signature: void InteractWithInventoryItem___ctor (InteractWithInventoryItem_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InteractWithInventoryItem___ctor(InteractWithInventoryItem_o *__this,MethodInfo *method)

{
  (__this->fields).flashingIn = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== InteractWithInventoryItem$$OnApplicationQuit  @ VA 0xE29C58 (file offset 0xE25C58)
// il2cpp signature: void InteractWithInventoryItem__OnApplicationQuit (InteractWithInventoryItem_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InteractWithInventoryItem__OnApplicationQuit
               (InteractWithInventoryItem_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== InteractWithInventoryItem$$OnEnable  @ VA 0xE29C64 (file offset 0xE25C64)
// il2cpp signature: void InteractWithInventoryItem__OnEnable (InteractWithInventoryItem_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InteractWithInventoryItem__OnEnable(InteractWithInventoryItem_o *__this,MethodInfo *method)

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
  
  if ((bRam000000000205a0f9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d30);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EventManager_StartListening<InteractWithInventoryItem>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_InteractWithInventoryItem_OffHighlightItem__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_InteractWithInventoryItem_OnHighlightItem__);
    bRam000000000205a0f9 = 1;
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
    pSVar3 = *(System_String_o **)(lVar1 + 0x50);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d30);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar2 != (EventManager_o *)0x0) {
      EventManager__StartListening<__Il2CppFullySharedGenericType>
                (pEVar2,pSVar3,listener,
                 _Method_EventManager_StartListening<InteractWithInventoryItem>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if (lVar1 != 0) {
        pSVar3 = *(System_String_o **)(lVar1 + 0x58);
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



// ===== InteractWithInventoryItem$$OnDisable  @ VA 0xE29E54 (file offset 0xE25E54)
// il2cpp signature: void InteractWithInventoryItem__OnDisable (InteractWithInventoryItem_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InteractWithInventoryItem__OnDisable(InteractWithInventoryItem_o *__this,MethodInfo *method)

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
  
  if ((bRam000000000205a0fa & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d30);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EventManager_StopListening<InteractWithInventoryItem>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_InteractWithInventoryItem_OffHighlightItem__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_InteractWithInventoryItem_OnHighlightItem__);
    bRam000000000205a0fa = 1;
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
    pSVar3 = *(System_String_o **)(lVar1 + 0x50);
    listener = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d30);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar2 != (EventManager_o *)0x0) {
      EventManager__StopListening<__Il2CppFullySharedGenericType>
                (pEVar2,pSVar3,listener,
                 _Method_EventManager_StopListening<InteractWithInventoryItem>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if (lVar1 != 0) {
        pSVar3 = *(System_String_o **)(lVar1 + 0x58);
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



// ===== InteractWithInventoryItem$$OnHighlightItem  @ VA 0xE2A060 (file offset 0xE26060)
// il2cpp signature: void InteractWithInventoryItem__OnHighlightItem (InteractWithInventoryItem_o* __this, InteractWithInventoryItem_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InteractWithInventoryItem__OnHighlightItem
               (InteractWithInventoryItem_o *__this,InteractWithInventoryItem_o *item,
               MethodInfo *method)

{
  bool bVar1;
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Coroutine_o *pUVar2;
  MethodInfo *method_00;
  UnityEngine_Object_o *x;
  
  if ((bRam000000000205a0fb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a0fb = 1;
  }
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Equality
                    ((UnityEngine_Object_o *)__this,(UnityEngine_Object_o *)item,(MethodInfo *)0x0);
  if (bVar1) {
    x = (UnityEngine_Object_o *)(__this->fields)._renderer;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar1 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if (((bVar1) && ((__this->fields)._isFlashing == false)) &&
       ((__this->fields).notFlashing == false)) {
      routine = InteractWithInventoryItem__FlashObject(__this,method_00);
      pUVar2 = UnityEngine_MonoBehaviour__StartCoroutine
                         ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      (__this->fields)._flashCoroutine = pUVar2;
    }
  }
  return;
}



// ===== InteractWithInventoryItem$$FlashObject  @ VA 0xE2A124 (file offset 0xE26124)
// il2cpp signature: System_Collections_IEnumerator_o* InteractWithInventoryItem__FlashObject (InteractWithInventoryItem_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
InteractWithInventoryItem__FlashObject(InteractWithInventoryItem_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a0fd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&InteractWithInventoryItem_<FlashObject>d__22_TypeInfo);
    bRam000000000205a0fd = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new
                        (_InteractWithInventoryItem_<FlashObject>d__22_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== InteractWithInventoryItem$$OffHighlightItem  @ VA 0xE2A184 (file offset 0xE26184)
// il2cpp signature: void InteractWithInventoryItem__OffHighlightItem (InteractWithInventoryItem_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InteractWithInventoryItem__OffHighlightItem
               (InteractWithInventoryItem_o *__this,MethodInfo *method)

{
  uint uVar1;
  bool bVar2;
  UnityEngine_Renderer_o *__this_00;
  UnityEngine_Material_o *__this_01;
  MethodInfo *extraout_x1;
  UnityEngine_Coroutine_o *routine;
  UnityEngine_Object_o *x;
  UnityEngine_Color_o value;
  
  if ((bRam000000000205a0fc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a0fc = 1;
    method = extraout_x1;
  }
  x = (UnityEngine_Object_o *)(__this->fields)._renderer;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar2 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar2) {
    if (((__this->fields)._isFlashing != false) &&
       (routine = (__this->fields)._flashCoroutine, routine != (UnityEngine_Coroutine_o *)0x0)) {
      UnityEngine_MonoBehaviour__StopCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      (__this->fields)._isFlashing = false;
    }
    if ((__this->fields).notFlashing == false) {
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
  }
  return;
}



// ===== InteractWithInventoryItem.<FlashObject>d__22$$.ctor  @ VA 0xE2A278 (file offset 0xE26278)
// il2cpp signature: void InteractWithInventoryItem__FlashObject_d__22___ctor (InteractWithInventoryItem__FlashObject_d__22_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InteractWithInventoryItem_<FlashObject>d__22___ctor
               (InteractWithInventoryItem__FlashObject_d__22_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== InteractWithInventoryItem$$.cctor  @ VA 0xE2A2A0 (file offset 0xE262A0)
// il2cpp signature: void InteractWithInventoryItem___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InteractWithInventoryItem___cctor(MethodInfo *method)

{
  if ((bRam000000000205a0fe & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eded50);
    bRam000000000205a0fe = 1;
  }
  **(undefined4 **)(_DAT_01eded50 + 0xb8) = 0x3e19999a;
  return;
}



// ===== InteractWithInventoryItem.<FlashObject>d__22$$System.IDisposable.Dispose  @ VA 0xE2A2F0 (file offset 0xE262F0)
// il2cpp signature: void InteractWithInventoryItem__FlashObject_d__22__System_IDisposable_Dispose (InteractWithInventoryItem__FlashObject_d__22_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InteractWithInventoryItem_<FlashObject>d__22__System_IDisposable_Dispose
               (InteractWithInventoryItem__FlashObject_d__22_o *__this,MethodInfo *method)

{
  return;
}



// ===== InteractWithInventoryItem.<FlashObject>d__22$$MoveNext  @ VA 0xE2A2F4 (file offset 0xE262F4)
// il2cpp signature: bool InteractWithInventoryItem__FlashObject_d__22__MoveNext (InteractWithInventoryItem__FlashObject_d__22_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool InteractWithInventoryItem_<FlashObject>d__22__MoveNext
               (InteractWithInventoryItem__FlashObject_d__22_o *__this,MethodInfo *method)

{
  UnityEngine_Renderer_o *__this_00;
  UnityEngine_Material_o *__this_01;
  UnityEngine_WaitForSeconds_o *__this_02;
  int iVar1;
  InteractWithInventoryItem_o *pIVar2;
  float fVar3;
  UnityEngine_Color_o value;
  
  if ((bRam000000000205a0ff & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eded50);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a0ff = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pIVar2 = (__this->fields).__4__this;
  if (iVar1 != 1) {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (pIVar2 == (InteractWithInventoryItem_o *)0x0) goto LAB_00e2a458;
    (pIVar2->fields)._isFlashing = true;
    goto LAB_00e2a3f8;
  }
  (__this->fields).__1__state = -1;
  if (pIVar2 == (InteractWithInventoryItem_o *)0x0) goto LAB_00e2a458;
  iVar1 = (pIVar2->fields).redCol;
  if ((pIVar2->fields).flashingIn == false) {
    if (iVar1 < 0xfa) goto LAB_00e2a3a4;
    (pIVar2->fields).flashingIn = true;
  }
  else {
    if (iVar1 < 0x65) {
      (pIVar2->fields).flashingIn = false;
LAB_00e2a3a4:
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
LAB_00e2a458:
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
LAB_00e2a3f8:
  if (*(int *)(_DAT_01eded50 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  fVar3 = **(float **)(_DAT_01eded50 + 0xb8);
  __this_02 = (UnityEngine_WaitForSeconds_o *)
              il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
  UnityEngine_WaitForSeconds___ctor(__this_02,fVar3,(MethodInfo *)0x0);
  (__this->fields).__2__current = (Il2CppObject *)__this_02;
  (__this->fields).__1__state = 1;
  return true;
}



// ===== InteractWithInventoryItem.<FlashObject>d__22$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE2A45C (file offset 0xE2645C)
// il2cpp signature: Il2CppObject* InteractWithInventoryItem__FlashObject_d__22__System_Collections_Generic_IEnumerator_System_Object__get_Current (InteractWithInventoryItem__FlashObject_d__22_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
InteractWithInventoryItem_<FlashObject>d__22__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (InteractWithInventoryItem__FlashObject_d__22_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== InteractWithInventoryItem.<FlashObject>d__22$$System.Collections.IEnumerator.Reset  @ VA 0xE2A464 (file offset 0xE26464)
// il2cpp signature: void InteractWithInventoryItem__FlashObject_d__22__System_Collections_IEnumerator_Reset (InteractWithInventoryItem__FlashObject_d__22_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InteractWithInventoryItem_<FlashObject>d__22__System_Collections_IEnumerator_Reset
               (InteractWithInventoryItem__FlashObject_d__22_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_InteractWithInventoryItem_<FlashObject>d__22_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== InteractWithInventoryItem.<FlashObject>d__22$$System.Collections.IEnumerator.get_Current  @ VA 0xE2A49C (file offset 0xE2649C)
// il2cpp signature: Il2CppObject* InteractWithInventoryItem__FlashObject_d__22__System_Collections_IEnumerator_get_Current (InteractWithInventoryItem__FlashObject_d__22_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
InteractWithInventoryItem_<FlashObject>d__22__System_Collections_IEnumerator_get_Current
          (InteractWithInventoryItem__FlashObject_d__22_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


