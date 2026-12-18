// Ghidra 11.4.2 decompilation of IL2CPP class SitDownButton from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== SitDownButton$$SetDirectionButton  @ VA 0xE4C3A4 (file offset 0xE483A4)
// il2cpp signature: void SitDownButton__SetDirectionButton (SitDownButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SitDownButton__SetDirectionButton(SitDownButton_o *__this,MethodInfo *method)

{
  undefined1 auVar1 [12];
  bool bVar2;
  UnityEngine_UI_Button_o *__this_00;
  Player_o *pPVar3;
  MethodInfo *method_00;
  uint uVar4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar5;
  UnityEngine_Transform_o *pUStack_18;
  
  if ((bRam000000000205a2b5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<RectTransform>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a2b5 = 1;
  }
  __this_00 = (__this->fields)._button;
  if (__this_00 != (UnityEngine_UI_Button_o *)0x0) {
    UVar5 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                      ((UnityEngine_Component_o *)__this_00,
                       (MethodInfo_F0B840 *)&stack0xffffffffffffffe8);
    pPVar3 = SitDownButton__get_Player((SitDownButton_o *)UVar5.klass,(MethodInfo *)UVar5.monitor);
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
    }
    bVar2 = UnityEngine_Object__op_Inequality
                      ((UnityEngine_Object_o *)pPVar3,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0)
    ;
    uVar4 = 0;
    if (bVar2) {
      pPVar3 = SitDownButton__get_Player((SitDownButton_o *)(ulong)bVar2,method_00);
      if (pPVar3 == (Player_o *)0x0) goto LAB_00e4c47c;
      uVar4 = 0;
      if ((pPVar3->fields)._IsSitting_k__BackingField != false) {
        uVar4 = 0x43340000;
      }
    }
    if (pUStack_18 != (UnityEngine_Transform_o *)0x0) {
      auVar1._4_8_ = 0;
      auVar1._0_4_ = uVar4;
      UnityEngine_Transform__set_eulerAngles
                (pUStack_18,(UnityEngine_Vector3_o)(auVar1 << 0x40),(MethodInfo *)0x0);
      return;
    }
  }
LAB_00e4c47c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SitDownButton$$get_Player  @ VA 0xE4E2AC (file offset 0xE4A2AC)
// il2cpp signature: Player_o* SitDownButton__get_Player (SitDownButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Player_o * SitDownButton__get_Player(SitDownButton_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  
  if ((bRam000000000205a2b1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a2b1 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[3].monitor != (void *)0x0)) {
    return *(Player_o **)((long)pIVar1[3].monitor + 0x18);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SitDownButton$$Start  @ VA 0xE4E304 (file offset 0xE4A304)
// il2cpp signature: void SitDownButton__Start (SitDownButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SitDownButton__Start(SitDownButton_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *call;
  MethodInfo *method_00;
  UnityEngine_Events_UnityEvent_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  UnityEngine_UI_Button_o *pUStack_28;
  
  if ((bRam000000000205a2b2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Button>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_SitDownButton_OnClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a2b2 = 1;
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
      SitDownButton__SetDirectionButton(__this,method_00);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SitDownButton$$OnClick  @ VA 0xE4E3D0 (file offset 0xE4A3D0)
// il2cpp signature: void SitDownButton__OnClick (SitDownButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SitDownButton__OnClick(SitDownButton_o *__this,MethodInfo *method)

{
  undefined8 *puVar1;
  Player_o *pPVar2;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar3;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo_F25B98 *in_x4;
  long lVar4;
  System_Threading_CancellationTokenSource_c *pSVar5;
  System_String_o *pSVar6;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam_00;
  
  if ((bRam000000000205a2b3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<HapticVibration>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddd38);
    bRam000000000205a2b3 = 1;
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
  pSVar5 = (_DAT_01edd5a0[4].fields.super.m_CancellationTokenSource)->klass;
  pPVar2 = SitDownButton__get_Player(_DAT_01edd5a0,method);
  if (pPVar2 != (Player_o *)0x0) {
    if ((pPVar2->fields)._IsSitting_k__BackingField == false) {
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (**(long **)(_DAT_01edd5d8 + 0xb8) == 0) goto LAB_00e4e664;
      puVar1 = (undefined8 *)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x30);
    }
    else {
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (**(long **)(_DAT_01edd5d8 + 0xb8) == 0) goto LAB_00e4e664;
      puVar1 = (undefined8 *)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x38);
    }
    if (pSVar5 != (System_Threading_CancellationTokenSource_c *)0x0) {
      EventManager__SendEvent((EventManager_o *)pSVar5,(System_String_o *)*puVar1,(MethodInfo *)0x0)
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
      pSVar5 = (_DAT_01edd5a0[4].fields.super.m_CancellationTokenSource)->klass;
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
      }
      lVar4 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
      if (lVar4 != 0) {
        pSVar6 = *(System_String_o **)(lVar4 + 0xf8);
        pUVar3 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                 il2cpp_codegen_object_new(_DAT_01eddd38);
        Events_EventsParams_Game_HapticVibration___ctor
                  ((Events_EventsParams_Game_HapticVibration_o *)pUVar3,4,0.0,(MethodInfo *)0x0);
        if (pSVar5 != (System_Threading_CancellationTokenSource_c *)0x0) {
          eventParam.monitor = _Method_EventManager_SendEvent<HapticVibration>__;
          eventParam.klass = pUVar3;
          EventManager__SendEvent<__Il2CppFullySharedGenericType>
                    ((EventManager_o *)pSVar5,pSVar6,eventParam,in_x4);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)((long)&_DAT_01edd5a0[5].fields.super.m_CancellationTokenSource + 4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          lVar4 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
          if (lVar4 != 0) {
            pSVar6 = *(System_String_o **)(lVar4 + 0xf8);
            pSVar5 = (_DAT_01edd5a0[4].fields.super.m_CancellationTokenSource)->klass;
            pUVar3 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                     il2cpp_codegen_object_new(_DAT_01eddd38);
            Events_EventsParams_Game_HapticVibration___ctor
                      ((Events_EventsParams_Game_HapticVibration_o *)pUVar3,4,0.1,(MethodInfo *)0x0)
            ;
            if (pSVar5 != (System_Threading_CancellationTokenSource_c *)0x0) {
              eventParam_00.monitor = _Method_EventManager_SendEvent<HapticVibration>__;
              eventParam_00.klass = pUVar3;
              EventManager__SendEvent<__Il2CppFullySharedGenericType>
                        ((EventManager_o *)pSVar5,pSVar6,eventParam_00,in_x4);
              routine = SitDownButton__BlockButton(__this,method_00);
              UnityEngine_MonoBehaviour__StartCoroutine
                        ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
              SitDownButton__SetDirectionButton(__this,method_01);
              return;
            }
          }
        }
      }
    }
  }
LAB_00e4e664:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SitDownButton$$BlockButton  @ VA 0xE4E668 (file offset 0xE4A668)
// il2cpp signature: System_Collections_IEnumerator_o* SitDownButton__BlockButton (SitDownButton_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
SitDownButton__BlockButton(SitDownButton_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a2b4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SitDownButton_<BlockButton>d__5_TypeInfo);
    bRam000000000205a2b4 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_SitDownButton_<BlockButton>d__5_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== SitDownButton.<BlockButton>d__5$$.ctor  @ VA 0xE4E6C8 (file offset 0xE4A6C8)
// il2cpp signature: void SitDownButton__BlockButton_d__5___ctor (SitDownButton__BlockButton_d__5_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SitDownButton_<BlockButton>d__5___ctor
               (SitDownButton__BlockButton_d__5_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== SitDownButton$$.ctor  @ VA 0xE4E6F0 (file offset 0xE4A6F0)
// il2cpp signature: void SitDownButton___ctor (SitDownButton_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SitDownButton___ctor(SitDownButton_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== SitDownButton.<BlockButton>d__5$$System.IDisposable.Dispose  @ VA 0xE4E6F8 (file offset 0xE4A6F8)
// il2cpp signature: void SitDownButton__BlockButton_d__5__System_IDisposable_Dispose (SitDownButton__BlockButton_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SitDownButton_<BlockButton>d__5__System_IDisposable_Dispose
               (SitDownButton__BlockButton_d__5_o *__this,MethodInfo *method)

{
  return;
}



// ===== SitDownButton.<BlockButton>d__5$$MoveNext  @ VA 0xE4E6FC (file offset 0xE4A6FC)
// il2cpp signature: bool SitDownButton__BlockButton_d__5__MoveNext (SitDownButton__BlockButton_d__5_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SitDownButton_<BlockButton>d__5__MoveNext
               (SitDownButton__BlockButton_d__5_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_UI_Button_o *__this_00;
  UnityEngine_WaitForSeconds_o *__this_01;
  SitDownButton_o *pSVar2;
  undefined1 auVar3 [16];
  
  auVar3._8_8_ = method;
  auVar3._0_8_ = __this;
  if ((bRam000000000205a2b6 & 1) == 0) {
    auVar3 = il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a2b6 = 1;
  }
  __this_00 = auVar3._0_8_;
  iVar1 = (__this->fields).__1__state;
  pSVar2 = (__this->fields).__4__this;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    if ((pSVar2 == (SitDownButton_o *)0x0) ||
       (__this_00 = (pSVar2->fields)._button, __this_00 == (UnityEngine_UI_Button_o *)0x0)) {
LAB_00e4e7c4:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(__this_00,auVar3._8_8_);
    }
    UnityEngine_UI_Selectable__set_interactable
              ((UnityEngine_UI_Selectable_o *)__this_00,false,(MethodInfo *)0x0);
    __this_01 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
    UnityEngine_WaitForSeconds___ctor(__this_01,0.3,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_01;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if ((pSVar2 == (SitDownButton_o *)0x0) ||
       (__this_00 = (pSVar2->fields)._button, __this_00 == (UnityEngine_UI_Button_o *)0x0))
    goto LAB_00e4e7c4;
    UnityEngine_UI_Selectable__set_interactable
              ((UnityEngine_UI_Selectable_o *)__this_00,true,(MethodInfo *)0x0);
  }
  return iVar1 == 0;
}



// ===== SitDownButton.<BlockButton>d__5$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE4E7C8 (file offset 0xE4A7C8)
// il2cpp signature: Il2CppObject* SitDownButton__BlockButton_d__5__System_Collections_Generic_IEnumerator_System_Object__get_Current (SitDownButton__BlockButton_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
SitDownButton_<BlockButton>d__5__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (SitDownButton__BlockButton_d__5_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== SitDownButton.<BlockButton>d__5$$System.Collections.IEnumerator.Reset  @ VA 0xE4E7D0 (file offset 0xE4A7D0)
// il2cpp signature: void SitDownButton__BlockButton_d__5__System_Collections_IEnumerator_Reset (SitDownButton__BlockButton_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SitDownButton_<BlockButton>d__5__System_Collections_IEnumerator_Reset
               (SitDownButton__BlockButton_d__5_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_SitDownButton_<BlockButton>d__5_System_Collections_IEnumerator_Reset__)
  ;
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== SitDownButton.<BlockButton>d__5$$System.Collections.IEnumerator.get_Current  @ VA 0xE4E808 (file offset 0xE4A808)
// il2cpp signature: Il2CppObject* SitDownButton__BlockButton_d__5__System_Collections_IEnumerator_get_Current (SitDownButton__BlockButton_d__5_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
SitDownButton_<BlockButton>d__5__System_Collections_IEnumerator_get_Current
          (SitDownButton__BlockButton_d__5_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


