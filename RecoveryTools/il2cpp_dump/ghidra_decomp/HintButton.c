// Ghidra 11.4.2 decompilation of IL2CPP class HintButton from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== HintButton$$DisableHint  @ VA 0xE4C494 (file offset 0xE48494)
// il2cpp signature: void HintButton__DisableHint (HintButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintButton__DisableHint(HintButton_o *__this,MethodInfo *method)

{
  UnityEngine_UI_Image_o *pUVar1;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *method_00;
  long lVar2;
  
  if ((bRam000000000205a2a5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a2a5 = 1;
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
  if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
     (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 != 0)) {
    if (*(char *)(lVar2 + 0x27) != '\0') {
      return;
    }
    pUVar1 = (__this->fields)._image;
    (__this->fields)._isActive = false;
    if (pUVar1 != (UnityEngine_UI_Image_o *)0x0) {
      UnityEngine_UI_Image__set_fillAmount(pUVar1,0.0,(MethodInfo *)0x0);
      pUVar1 = (__this->fields).background;
      if (pUVar1 != (UnityEngine_UI_Image_o *)0x0) {
        UnityEngine_Behaviour__set_enabled((UnityEngine_Behaviour_o *)pUVar1,true,(MethodInfo *)0x0)
        ;
        routine = HintButton__Fill(__this,method_00);
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HintButton$$Start  @ VA 0xE4D318 (file offset 0xE49318)
// il2cpp signature: void HintButton__Start (HintButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintButton__Start(HintButton_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Events_UnityAction_o *call;
  UnityEngine_Events_UnityEvent_o *__this_00;
  UnityEngine_UI_Image_o *pUVar2;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  UnityEngine_UI_Image_o *pUStack_28;
  
  if ((bRam000000000205a2a3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Button>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Image>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_HintButton_OnClick__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a2a3 = 1;
  }
  UVar3 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  (__this->fields)._button = (UnityEngine_UI_Button_o *)pUStack_28;
  if (pUStack_28 != (UnityEngine_UI_Image_o *)0x0) {
    __this_00 = *(UnityEngine_Events_UnityEvent_o **)&(pUStack_28->fields).m_FillClockwise;
    call = (UnityEngine_Events_UnityAction_o *)
           il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,UVar3.monitor);
    UnityEngine_Events_UnityAction___ctor();
    if (__this_00 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(__this_00,call,(MethodInfo *)0x0);
      UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
      (__this->fields)._image = pUStack_28;
      if (pUStack_28 != (UnityEngine_UI_Image_o *)0x0) {
        UnityEngine_UI_Image__set_fillAmount(pUStack_28,1.0,(MethodInfo *)0x0);
        pUVar2 = (__this->fields).background;
        if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        bVar1 = UnityEngine_Object__op_Inequality
                          ((UnityEngine_Object_o *)pUVar2,(UnityEngine_Object_o *)0x0,
                           (MethodInfo *)0x0);
        if (bVar1) {
          pUVar2 = (__this->fields).background;
          if (pUVar2 == (UnityEngine_UI_Image_o *)0x0) goto LAB_00e4d464;
          UnityEngine_Behaviour__set_enabled
                    ((UnityEngine_Behaviour_o *)pUVar2,false,(MethodInfo *)0x0);
        }
        return;
      }
    }
  }
LAB_00e4d464:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HintButton$$OnEnable  @ VA 0xE4D468 (file offset 0xE49468)
// il2cpp signature: void HintButton__OnEnable (HintButton_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintButton__OnEnable(HintButton_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  if (0.0 < (__this->fields)._counter) {
    routine = HintButton__Fill(__this,method);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== HintButton$$Fill  @ VA 0xE4D498 (file offset 0xE49498)
// il2cpp signature: System_Collections_IEnumerator_o* HintButton__Fill (HintButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * HintButton__Fill(HintButton_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a2a6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&HintButton_<Fill>d__10_TypeInfo);
    bRam000000000205a2a6 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_HintButton_<Fill>d__10_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== HintButton$$OnClick  @ VA 0xE4D4F8 (file offset 0xE494F8)
// il2cpp signature: void HintButton__OnClick (HintButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintButton__OnClick(HintButton_o *__this,MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo_F25B98 *in_x4;
  long lVar1;
  EventManager_o *pEVar2;
  System_String_o *eventName;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam_00;
  undefined1 uStack_34;
  
  if ((bRam000000000205a2a4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<HapticVibration>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddd38);
    bRam000000000205a2a4 = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isActive == false) {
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
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if ((lVar1 != 0) && (pEVar2 != (EventManager_o *)0x0)) {
    uStack_34 = 1;
    eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
    eventParam.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffcc;
    EventManager__SendEvent<__Il2CppFullySharedGenericType>
              (pEVar2,*(System_String_o **)(lVar1 + 0x98),eventParam,in_x4);
    if (cRam000000000205a0cb == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
      cRam000000000205a0cb = '\x01';
    }
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
    if (lVar1 != 0) {
      eventName = *(System_String_o **)(lVar1 + 0xf8);
      pEVar2 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
      __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                  il2cpp_codegen_object_new(_DAT_01eddd38);
      Events_EventsParams_Game_HapticVibration___ctor
                ((Events_EventsParams_Game_HapticVibration_o *)__this_00,4,0.0,(MethodInfo *)0x0);
      if (pEVar2 != (EventManager_o *)0x0) {
        eventParam_00.monitor = _Method_EventManager_SendEvent<HapticVibration>__;
        eventParam_00.klass = __this_00;
        EventManager__SendEvent<__Il2CppFullySharedGenericType>
                  (pEVar2,eventName,eventParam_00,in_x4);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HintButton.<Fill>d__10$$.ctor  @ VA 0xE4D6B0 (file offset 0xE496B0)
// il2cpp signature: void HintButton__Fill_d__10___ctor (HintButton__Fill_d__10_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintButton_<Fill>d__10___ctor
               (HintButton__Fill_d__10_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== HintButton$$.ctor  @ VA 0xE4D6D8 (file offset 0xE496D8)
// il2cpp signature: void HintButton___ctor (HintButton_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintButton___ctor(HintButton_o *__this,MethodInfo *method)

{
  (__this->fields)._isActive = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== HintButton.<Fill>d__10$$System.IDisposable.Dispose  @ VA 0xE4D6E8 (file offset 0xE496E8)
// il2cpp signature: void HintButton__Fill_d__10__System_IDisposable_Dispose (HintButton__Fill_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintButton_<Fill>d__10__System_IDisposable_Dispose
               (HintButton__Fill_d__10_o *__this,MethodInfo *method)

{
  return;
}



// ===== HintButton.<Fill>d__10$$MoveNext  @ VA 0xE4D6EC (file offset 0xE496EC)
// il2cpp signature: bool HintButton__Fill_d__10__MoveNext (HintButton__Fill_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool HintButton_<Fill>d__10__MoveNext(HintButton__Fill_d__10_o *__this,MethodInfo *method)

{
  UnityEngine_UI_Image_o *pUVar1;
  HintButton_o *pHVar2;
  float fVar3;
  float fVar4;
  
  if (1 < (uint)(__this->fields).__1__state) {
    return false;
  }
  pHVar2 = (__this->fields).__4__this;
  (__this->fields).__1__state = -1;
  if (pHVar2 != (HintButton_o *)0x0) {
    fVar4 = (pHVar2->fields)._counter;
    if (fVar4 <= (pHVar2->fields).time) {
      fVar3 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
      fVar4 = fVar4 + fVar3;
      pUVar1 = (pHVar2->fields)._image;
      (pHVar2->fields)._counter = fVar4;
      if (pUVar1 != (UnityEngine_UI_Image_o *)0x0) {
        UnityEngine_UI_Image__set_fillAmount(pUVar1,fVar4 / (pHVar2->fields).time,(MethodInfo *)0x0)
        ;
        (__this->fields).__2__current = (Il2CppObject *)0x0;
        (__this->fields).__1__state = 1;
        return true;
      }
    }
    else {
      pUVar1 = (pHVar2->fields).background;
      (pHVar2->fields)._isActive = true;
      if (pUVar1 != (UnityEngine_UI_Image_o *)0x0) {
        UnityEngine_Behaviour__set_enabled
                  ((UnityEngine_Behaviour_o *)pUVar1,false,(MethodInfo *)0x0);
        (pHVar2->fields)._counter = 0.0;
        return false;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HintButton.<Fill>d__10$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE4D79C (file offset 0xE4979C)
// il2cpp signature: Il2CppObject* HintButton__Fill_d__10__System_Collections_Generic_IEnumerator_System_Object__get_Current (HintButton__Fill_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HintButton_<Fill>d__10__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (HintButton__Fill_d__10_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== HintButton.<Fill>d__10$$System.Collections.IEnumerator.Reset  @ VA 0xE4D7A4 (file offset 0xE497A4)
// il2cpp signature: void HintButton__Fill_d__10__System_Collections_IEnumerator_Reset (HintButton__Fill_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HintButton_<Fill>d__10__System_Collections_IEnumerator_Reset
               (HintButton__Fill_d__10_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_HintButton_<Fill>d__10_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== HintButton.<Fill>d__10$$System.Collections.IEnumerator.get_Current  @ VA 0xE4D7DC (file offset 0xE497DC)
// il2cpp signature: Il2CppObject* HintButton__Fill_d__10__System_Collections_IEnumerator_get_Current (HintButton__Fill_d__10_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
HintButton_<Fill>d__10__System_Collections_IEnumerator_get_Current
          (HintButton__Fill_d__10_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


