// Ghidra 11.4.2 decompilation of IL2CPP class HideButton from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== HideButton$$get_Player  @ VA 0xE4D014 (file offset 0xE49014)
// il2cpp signature: Player_o* HideButton__get_Player (HideButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Player_o * HideButton__get_Player(HideButton_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  
  if ((bRam000000000205a2a0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a2a0 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[3].monitor != (void *)0x0)) {
    return *(Player_o **)((long)pIVar1[3].monitor + 0x18);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HideButton$$Start  @ VA 0xE4D06C (file offset 0xE4906C)
// il2cpp signature: void HideButton__Start (HideButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HideButton__Start(HideButton_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *call;
  UnityEngine_Events_UnityEvent_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  UnityEngine_UI_Button_o *pUStack_28;
  
  if ((bRam000000000205a2a1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Button>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_HideButton_OnClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a2a1 = 1;
  }
  UVar1 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  (__this->fields)._button = pUStack_28;
  if (pUStack_28 != (UnityEngine_UI_Button_o *)0x0) {
    __this_00 = (UnityEngine_Events_UnityEvent_o *)(pUStack_28->fields).m_OnClick;
    call = (UnityEngine_Events_UnityAction_o *)
           il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,UVar1.monitor);
    UnityEngine_Events_UnityAction___ctor();
    if (__this_00 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(__this_00,call,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HideButton$$OnClick  @ VA 0xE4D130 (file offset 0xE49130)
// il2cpp signature: void HideButton__OnClick (HideButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HideButton__OnClick(HideButton_o *__this,MethodInfo *method)

{
  undefined8 *puVar1;
  Player_o *pPVar2;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo_F25B98 *in_x4;
  long lVar3;
  System_Threading_CancellationTokenSource_c *pSVar4;
  System_String_o *eventName;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  
  if ((bRam000000000205a2a2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<HapticVibration>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddd38);
    bRam000000000205a2a2 = 1;
    method = extraout_x1;
  }
  if (*(int *)((long)&_DAT_01edd5a0[5].fields.super.m_CancellationTokenSource + 4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_00;
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)((long)&_DAT_01edd5a0[5].fields.super.m_CancellationTokenSource + 4) == 0) {
    il2cpp_codegen_runtime_class_init();
    method = extraout_x1_02;
  }
  pSVar4 = (_DAT_01edd5a0[4].fields.super.m_CancellationTokenSource)->klass;
  pPVar2 = HideButton__get_Player(_DAT_01edd5a0,method);
  if (pPVar2 != (Player_o *)0x0) {
    if ((pPVar2->fields)._IsHidding_k__BackingField == false) {
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (**(long **)(_DAT_01edd5d8 + 0xb8) == 0) goto LAB_00e4d30c;
      puVar1 = (undefined8 *)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x48);
    }
    else {
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (**(long **)(_DAT_01edd5d8 + 0xb8) == 0) goto LAB_00e4d30c;
      puVar1 = (undefined8 *)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x50);
    }
    if (pSVar4 != (System_Threading_CancellationTokenSource_c *)0x0) {
      EventManager__SendEvent((EventManager_o *)pSVar4,(System_String_o *)*puVar1,(MethodInfo *)0x0)
      ;
      if (*(int *)((long)&_DAT_01edd5a0[5].fields.super.m_CancellationTokenSource + 4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)((long)&_DAT_01edd5a0[5].fields.super.m_CancellationTokenSource + 4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      pSVar4 = (_DAT_01edd5a0[4].fields.super.m_CancellationTokenSource)->klass;
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
      }
      lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if (lVar3 != 0) {
        eventName = *(System_String_o **)(lVar3 + 0xf8);
        __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                    il2cpp_codegen_object_new(_DAT_01eddd38);
        Events_EventsParams_Game_HapticVibration___ctor
                  ((Events_EventsParams_Game_HapticVibration_o *)__this_00,4,0.0,(MethodInfo *)0x0);
        if (pSVar4 != (System_Threading_CancellationTokenSource_c *)0x0) {
          eventParam.monitor = _Method_EventManager_SendEvent<HapticVibration>__;
          eventParam.klass = __this_00;
          EventManager__SendEvent<__Il2CppFullySharedGenericType>
                    ((EventManager_o *)pSVar4,eventName,eventParam,in_x4);
          return;
        }
      }
    }
  }
LAB_00e4d30c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== HideButton$$.ctor  @ VA 0xE4D310 (file offset 0xE49310)
// il2cpp signature: void HideButton___ctor (HideButton_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void HideButton___ctor(HideButton_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


