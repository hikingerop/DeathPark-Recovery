// Ghidra 11.4.2 decompilation of IL2CPP class SaveConfirmMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== SaveConfirmMenu$$Start  @ VA 0xE82804 (file offset 0xE7E804)
// il2cpp signature: void SaveConfirmMenu__Start (SaveConfirmMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveConfirmMenu__Start(SaveConfirmMenu_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *pUVar1;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *pUVar2;
  UnityEngine_Events_UnityEvent_o *pUVar3;
  
  if ((bRam000000000205a4b4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_SaveConfirmMenu_OnNoClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_SaveConfirmMenu_OnYesClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a4b4 = 1;
    method = extraout_x1;
  }
  pUVar2 = (__this->fields).yes;
  if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
    pUVar3 = (UnityEngine_Events_UnityEvent_o *)(pUVar2->fields).m_OnClick;
    pUVar1 = (UnityEngine_Events_UnityAction_o *)
             il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,method);
    UnityEngine_Events_UnityAction___ctor();
    if (pUVar3 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(pUVar3,pUVar1,(MethodInfo *)0x0);
      pUVar2 = (__this->fields).no;
      if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
        pUVar3 = (UnityEngine_Events_UnityEvent_o *)(pUVar2->fields).m_OnClick;
        pUVar1 = (UnityEngine_Events_UnityAction_o *)
                 il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
        UnityEngine_Events_UnityAction___ctor();
        if (pUVar3 != (UnityEngine_Events_UnityEvent_o *)0x0) {
          UnityEngine_Events_UnityEvent__AddListener(pUVar3,pUVar1,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SaveConfirmMenu$$OnYesClick  @ VA 0xE828EC (file offset 0xE7E8EC)
// il2cpp signature: void SaveConfirmMenu__OnYesClick (SaveConfirmMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveConfirmMenu__OnYesClick(SaveConfirmMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  System_Collections_IEnumerator_o *pSVar2;
  Il2CppObject *pIVar3;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  UnityEngine_GameObject_o *window;
  MethodInfo *method_00;
  long lVar4;
  long lVar5;
  SaveLoadManager_o *__this_00;
  System_Nullable_T__o __this_01;
  int32_t iStack_34;
  
  if ((bRam000000000205a4b5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Nullable<PlayerStartPoint>_get_Value__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a4b5 = 1;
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
    method = extraout_x1_02;
  }
  lVar5 = _SaveLoadManager_TypeInfo;
  if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
     (lVar4 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar4 != 0)) {
    *(int *)(lVar4 + 0x14) = *(int *)(lVar4 + 0x14) + -1;
    if (*(int *)(lVar5 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(lVar5,method);
    }
    if (cRam000000000205a2d4 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SaveLoadManager_TypeInfo);
      cRam000000000205a2d4 = '\x01';
    }
    if (*(int *)(_SaveLoadManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_00 = (SaveLoadManager_o *)**(undefined8 **)(_SaveLoadManager_TypeInfo + 0xb8);
    __this_01.fields.value = (Il2CppObject *)&iStack_34;
    __this_01.fields._0_8_ = &(__this->fields)._savePoint;
    method_00 = _Method_System_Nullable<PlayerStartPoint>_get_Value__;
    System_Nullable<__Il2CppFullySharedGenericStructType>__get_Value
              (__this_01,(MethodInfo_1028080 *)_Method_System_Nullable<PlayerStartPoint>_get_Value__
              );
    if (__this_00 != (SaveLoadManager_o *)0x0) {
      bVar1 = SaveLoadManager__Save(__this_00,iStack_34,method_00);
      (__this->fields)._isSuccessSave = bVar1;
      if (bVar1) {
        pSVar2 = SaveConfirmMenu__ShowWindow(__this,(__this->fields).successWindow,method_00);
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this,pSVar2,(MethodInfo *)0x0);
        pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar3 != (Il2CppObject *)0x0) && (pIVar3[9].klass != (Il2CppClass *)0x0)) {
          return;
        }
      }
      else {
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
           (lVar5 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar5 != 0)) {
          window = (__this->fields).errorWindow;
          *(int *)(lVar5 + 0x14) = *(int *)(lVar5 + 0x14) + 1;
          pSVar2 = SaveConfirmMenu__ShowWindow(__this,window,method_00);
          UnityEngine_MonoBehaviour__StartCoroutine
                    ((UnityEngine_MonoBehaviour_o *)__this,pSVar2,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SaveConfirmMenu$$ShowWindow  @ VA 0xE82B08 (file offset 0xE7EB08)
// il2cpp signature: System_Collections_IEnumerator_o* SaveConfirmMenu__ShowWindow (SaveConfirmMenu_o* __this, UnityEngine_GameObject_o* window, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
SaveConfirmMenu__ShowWindow
          (SaveConfirmMenu_o *__this,UnityEngine_GameObject_o *window,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a4b8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SaveConfirmMenu_<ShowWindow>d__13_TypeInfo);
    bRam000000000205a4b8 = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_SaveConfirmMenu_<ShowWindow>d__13_TypeInfo)
  ;
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)window;
  __this_00[2].monitor = __this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== SaveConfirmMenu$$OnNoClick  @ VA 0xE82B74 (file offset 0xE7EB74)
// il2cpp signature: void SaveConfirmMenu__OnNoClick (SaveConfirmMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveConfirmMenu__OnNoClick(SaveConfirmMenu_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo_F25B98 *in_x4;
  long lVar1;
  EventManager_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_14;
  
  if ((bRam000000000205a4b6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a4b6 = 1;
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
  __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8,method);
  }
  lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if ((lVar1 != 0) && (__this_00 != (EventManager_o *)0x0)) {
    uStack_14 = 0;
    eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
    eventParam.klass =
         (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffec;
    EventManager__SendEvent<__Il2CppFullySharedGenericType>
              (__this_00,*(System_String_o **)(lVar1 + 0xa0),eventParam,in_x4);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SaveConfirmMenu$$OnEnable  @ VA 0xE82C68 (file offset 0xE7EC68)
// il2cpp signature: void SaveConfirmMenu__OnEnable (SaveConfirmMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveConfirmMenu__OnEnable(SaveConfirmMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  System_String_o *pSVar2;
  Il2CppObject *pIVar3;
  long lVar4;
  System_Nullable_PlayerStartPoint__Fields SVar5;
  UnityEngine_UI_Text_o *pUVar6;
  undefined4 uStack_34;
  
  if ((bRam000000000205a4b7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6459);
    bRam000000000205a4b7 = 1;
  }
  pUVar1 = (__this->fields).question;
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
    pUVar1 = (__this->fields).connectionError;
    if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
      pUVar6 = (__this->fields).saveCountText;
      if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (cRam000000000205a0cf == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
        cRam000000000205a0cf = '\x01';
      }
      if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8) != (MessageManager_o *)0x0) {
        pSVar2 = MessageManager__GetMessageByPhraseName
                           ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),
                            _StringLiteral_6459,(MethodInfo *)0x0);
        if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(_DAT_01ee0538);
        }
        if (cRam000000000205a0ca == '\0') {
          il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
          cRam000000000205a0ca = '\x01';
        }
        if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
           (lVar4 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar4 != 0)) {
          uStack_34 = *(undefined4 *)(lVar4 + 0x14);
          pIVar3 = (Il2CppObject *)func_0x00d216f0(uRam0000000002067380,&uStack_34);
          pSVar2 = System_String__Format(pSVar2,pIVar3,(MethodInfo *)0x0);
          if (pUVar6 != (UnityEngine_UI_Text_o *)0x0) {
            (*(pUVar6->klass->vtable)._75_set_text.methodPtr)
                      (pUVar6,pSVar2,(pUVar6->klass->vtable)._75_set_text.method);
            pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if ((pIVar3 != (Il2CppObject *)0x0) && (pIVar3[3].monitor != (void *)0x0)) {
              SVar5 = *(System_Nullable_PlayerStartPoint__Fields *)((long)pIVar3[3].monitor + 0x18);
              if (SVar5 != (System_Nullable_PlayerStartPoint__Fields)0x0) {
                SVar5 = *(System_Nullable_PlayerStartPoint__Fields *)((long)SVar5 + 0xc0);
              }
              (__this->fields)._savePoint.fields = SVar5;
              return;
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SaveConfirmMenu.<ShowWindow>d__13$$.ctor  @ VA 0xE82E4C (file offset 0xE7EE4C)
// il2cpp signature: void SaveConfirmMenu__ShowWindow_d__13___ctor (SaveConfirmMenu__ShowWindow_d__13_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveConfirmMenu_<ShowWindow>d__13___ctor
               (SaveConfirmMenu__ShowWindow_d__13_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== SaveConfirmMenu$$ShowError  @ VA 0xE82E74 (file offset 0xE7EE74)
// il2cpp signature: System_Collections_IEnumerator_o* SaveConfirmMenu__ShowError (SaveConfirmMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
SaveConfirmMenu__ShowError(SaveConfirmMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a4b9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SaveConfirmMenu_<ShowError>d__14_TypeInfo);
    bRam000000000205a4b9 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_SaveConfirmMenu_<ShowError>d__14_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== SaveConfirmMenu.<ShowError>d__14$$.ctor  @ VA 0xE82ED4 (file offset 0xE7EED4)
// il2cpp signature: void SaveConfirmMenu__ShowError_d__14___ctor (SaveConfirmMenu__ShowError_d__14_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveConfirmMenu_<ShowError>d__14___ctor
               (SaveConfirmMenu__ShowError_d__14_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== SaveConfirmMenu$$.ctor  @ VA 0xE82EFC (file offset 0xE7EEFC)
// il2cpp signature: void SaveConfirmMenu___ctor (SaveConfirmMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveConfirmMenu___ctor(SaveConfirmMenu_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== SaveConfirmMenu.<ShowError>d__14$$System.IDisposable.Dispose  @ VA 0xE82F04 (file offset 0xE7EF04)
// il2cpp signature: void SaveConfirmMenu__ShowError_d__14__System_IDisposable_Dispose (SaveConfirmMenu__ShowError_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveConfirmMenu_<ShowError>d__14__System_IDisposable_Dispose
               (SaveConfirmMenu__ShowError_d__14_o *__this,MethodInfo *method)

{
  return;
}



// ===== SaveConfirmMenu.<ShowError>d__14$$MoveNext  @ VA 0xE82F08 (file offset 0xE7EF08)
// il2cpp signature: bool SaveConfirmMenu__ShowError_d__14__MoveNext (SaveConfirmMenu__ShowError_d__14_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SaveConfirmMenu_<ShowError>d__14__MoveNext
               (SaveConfirmMenu__ShowError_d__14_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_WaitForSecondsRealtime_o *__this_01;
  SaveConfirmMenu_o *pSVar2;
  undefined1 auVar3 [16];
  
  auVar3._8_8_ = method;
  auVar3._0_8_ = __this;
  if ((bRam000000000205a4ba & 1) == 0) {
    auVar3 = il2cpp_codegen_initialize_runtime_metadata
                       (&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a4ba = 1;
  }
  __this_00 = auVar3._0_8_;
  iVar1 = (__this->fields).__1__state;
  pSVar2 = (__this->fields).__4__this;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    if ((pSVar2 == (SaveConfirmMenu_o *)0x0) ||
       (__this_00 = (pSVar2->fields).connectionError, __this_00 == (UnityEngine_GameObject_o *)0x0))
    {
LAB_00e82fd4:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception(__this_00,auVar3._8_8_);
    }
    UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
    __this_01 = (UnityEngine_WaitForSecondsRealtime_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
    UnityEngine_WaitForSecondsRealtime___ctor(__this_01,3.0,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_01;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if ((pSVar2 == (SaveConfirmMenu_o *)0x0) ||
       (__this_00 = (pSVar2->fields).connectionError, __this_00 == (UnityEngine_GameObject_o *)0x0))
    goto LAB_00e82fd4;
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
  }
  return iVar1 == 0;
}



// ===== SaveConfirmMenu.<ShowError>d__14$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE82FD8 (file offset 0xE7EFD8)
// il2cpp signature: Il2CppObject* SaveConfirmMenu__ShowError_d__14__System_Collections_Generic_IEnumerator_System_Object__get_Current (SaveConfirmMenu__ShowError_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
SaveConfirmMenu_<ShowError>d__14__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (SaveConfirmMenu__ShowError_d__14_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== SaveConfirmMenu.<ShowError>d__14$$System.Collections.IEnumerator.Reset  @ VA 0xE82FE0 (file offset 0xE7EFE0)
// il2cpp signature: void SaveConfirmMenu__ShowError_d__14__System_Collections_IEnumerator_Reset (SaveConfirmMenu__ShowError_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveConfirmMenu_<ShowError>d__14__System_Collections_IEnumerator_Reset
               (SaveConfirmMenu__ShowError_d__14_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_SaveConfirmMenu_<ShowError>d__14_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== SaveConfirmMenu.<ShowError>d__14$$System.Collections.IEnumerator.get_Current  @ VA 0xE83018 (file offset 0xE7F018)
// il2cpp signature: Il2CppObject* SaveConfirmMenu__ShowError_d__14__System_Collections_IEnumerator_get_Current (SaveConfirmMenu__ShowError_d__14_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
SaveConfirmMenu_<ShowError>d__14__System_Collections_IEnumerator_get_Current
          (SaveConfirmMenu__ShowError_d__14_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== SaveConfirmMenu.<ShowWindow>d__13$$System.IDisposable.Dispose  @ VA 0xE83020 (file offset 0xE7F020)
// il2cpp signature: void SaveConfirmMenu__ShowWindow_d__13__System_IDisposable_Dispose (SaveConfirmMenu__ShowWindow_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveConfirmMenu_<ShowWindow>d__13__System_IDisposable_Dispose
               (SaveConfirmMenu__ShowWindow_d__13_o *__this,MethodInfo *method)

{
  return;
}



// ===== SaveConfirmMenu.<ShowWindow>d__13$$MoveNext  @ VA 0xE83024 (file offset 0xE7F024)
// il2cpp signature: bool SaveConfirmMenu__ShowWindow_d__13__MoveNext (SaveConfirmMenu__ShowWindow_d__13_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SaveConfirmMenu_<ShowWindow>d__13__MoveNext
               (SaveConfirmMenu__ShowWindow_d__13_o *__this,MethodInfo *method)

{
  SaveConfirmMenu_o *pSVar1;
  int iVar2;
  Il2CppObject *pIVar3;
  long *plVar4;
  UnityEngine_GameObject_o *pUVar5;
  UnityEngine_WaitForSecondsRealtime_o *__this_00;
  MethodInfo_F25B98 *in_x4;
  long lVar6;
  EventManager_o *__this_01;
  float time;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_34;
  
  if ((bRam000000000205a4bb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5425);
    bRam000000000205a4bb = 1;
  }
  iVar2 = (__this->fields).__1__state;
  if (iVar2 == 0) {
    pUVar5 = (__this->fields).window;
    (__this->fields).__1__state = -1;
    if (pUVar5 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar5,true,(MethodInfo *)0x0);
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
      if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
        time = *(float *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x20);
        __this_00 = (UnityEngine_WaitForSecondsRealtime_o *)
                    il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
        UnityEngine_WaitForSecondsRealtime___ctor(__this_00,time,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)__this_00;
        (__this->fields).__1__state = 1;
        goto LAB_00e8325c;
      }
    }
  }
  else {
    if (iVar2 != 1) goto LAB_00e8325c;
    pUVar5 = (__this->fields).window;
    pSVar1 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if (pUVar5 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar5,false,(MethodInfo *)0x0);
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
      lVar6 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
      if ((lVar6 != 0) && (__this_01 != (EventManager_o *)0x0)) {
        uStack_34 = 0;
        eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
        eventParam.klass =
             (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffcc;
        EventManager__SendEvent<__Il2CppFullySharedGenericType>
                  (__this_01,*(System_String_o **)(lVar6 + 0xa0),eventParam,in_x4);
        if (pSVar1 != (SaveConfirmMenu_o *)0x0) {
          if ((pSVar1->fields)._isSuccessSave != false) {
            pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if ((pIVar3 == (Il2CppObject *)0x0) ||
               (plVar4 = (long *)pIVar3[2].monitor, plVar4 == (long *)0x0)) goto LAB_00e8327c;
            (**(code **)(*plVar4 + 0x188))
                      (plVar4,_StringLiteral_5425,*(undefined8 *)(*plVar4 + 400));
          }
LAB_00e8325c:
          return iVar2 == 0;
        }
      }
    }
  }
LAB_00e8327c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SaveConfirmMenu.<ShowWindow>d__13$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE83280 (file offset 0xE7F280)
// il2cpp signature: Il2CppObject* SaveConfirmMenu__ShowWindow_d__13__System_Collections_Generic_IEnumerator_System_Object__get_Current (SaveConfirmMenu__ShowWindow_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
SaveConfirmMenu_<ShowWindow>d__13__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (SaveConfirmMenu__ShowWindow_d__13_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== SaveConfirmMenu.<ShowWindow>d__13$$System.Collections.IEnumerator.Reset  @ VA 0xE83288 (file offset 0xE7F288)
// il2cpp signature: void SaveConfirmMenu__ShowWindow_d__13__System_Collections_IEnumerator_Reset (SaveConfirmMenu__ShowWindow_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SaveConfirmMenu_<ShowWindow>d__13__System_Collections_IEnumerator_Reset
               (SaveConfirmMenu__ShowWindow_d__13_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_SaveConfirmMenu_<ShowWindow>d__13_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== SaveConfirmMenu.<ShowWindow>d__13$$System.Collections.IEnumerator.get_Current  @ VA 0xE832C0 (file offset 0xE7F2C0)
// il2cpp signature: Il2CppObject* SaveConfirmMenu__ShowWindow_d__13__System_Collections_IEnumerator_get_Current (SaveConfirmMenu__ShowWindow_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
SaveConfirmMenu_<ShowWindow>d__13__System_Collections_IEnumerator_get_Current
          (SaveConfirmMenu__ShowWindow_d__13_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


