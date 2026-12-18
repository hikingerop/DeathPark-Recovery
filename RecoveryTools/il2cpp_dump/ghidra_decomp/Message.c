// Ghidra 11.4.2 decompilation of IL2CPP class Message from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Message$$Awake  @ VA 0xE570FC (file offset 0xE530FC)
// il2cpp signature: void Message__Awake (Message_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Message__Awake(Message_o *__this,MethodInfo *method)

{
  UnityEngine_UI_Text_o *pUStack_28;
  
  if ((bRam000000000205a2ef & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Text>__);
    bRam000000000205a2ef = 1;
  }
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
  (__this->fields)._canUse = true;
  (__this->fields)._text = pUStack_28;
  return;
}



// ===== Message$$OnApplicationQuit  @ VA 0xE57164 (file offset 0xE53164)
// il2cpp signature: void Message__OnApplicationQuit (Message_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Message__OnApplicationQuit(Message_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== Message$$OnEnable  @ VA 0xE57170 (file offset 0xE53170)
// il2cpp signature: void Message__OnEnable (Message_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Message__OnEnable(Message_o *__this,MethodInfo *method)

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
  
  if ((bRam000000000205a2f0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e58);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d70);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<MessageInfo>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<string>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Message_HideMessage__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Message_ShowBigMessageWithDuration__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Message_ShowMessageWithDuration__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Message_ShowMessage__);
    bRam000000000205a2f0 = 1;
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
  lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if (lVar2 != 0) {
    pSVar4 = *(System_String_o **)(lVar2 + 0x60);
    pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d70);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar3 != (EventManager_o *)0x0) {
      EventManager__StartListening<__Il2CppFullySharedGenericType>
                (pEVar3,pSVar4,pSVar1,_Method_EventManager_StartListening<MessageInfo>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
      if (lVar2 != 0) {
        pSVar4 = *(System_String_o **)(lVar2 + 0x68);
        pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d70);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pEVar3 != (EventManager_o *)0x0) {
          EventManager__StartListening<__Il2CppFullySharedGenericType>
                    (pEVar3,pSVar4,pSVar1,_Method_EventManager_StartListening<MessageInfo>__);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
          if (lVar2 != 0) {
            pSVar4 = *(System_String_o **)(lVar2 + 0x70);
            pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
            pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5e58);
            System_Action<__Il2CppFullySharedGenericType>___ctor();
            if (pEVar3 != (EventManager_o *)0x0) {
              EventManager__StartListening<__Il2CppFullySharedGenericType>
                        (pEVar3,pSVar4,pSVar1,_Method_EventManager_StartListening<string>__);
              if (cRam000000000205a0cb == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                cRam000000000205a0cb = '\x01';
              }
              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
              if (lVar2 != 0) {
                pSVar4 = *(System_String_o **)(lVar2 + 0x78);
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



// ===== Message$$OnDisable  @ VA 0xE574B4 (file offset 0xE534B4)
// il2cpp signature: void Message__OnDisable (Message_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Message__OnDisable(Message_o *__this,MethodInfo *method)

{
  System_Action_T__o *pSVar1;
  System_Action_o *listener;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  long lVar2;
  EventManager_o *pEVar3;
  System_String_o *pSVar4;
  
  if ((bRam000000000205a2f1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e58);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d70);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<MessageInfo>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<string>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Message_HideMessage__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Message_ShowBigMessageWithDuration__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Message_ShowMessageWithDuration__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Message_ShowMessage__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4197);
    bRam000000000205a2f1 = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_4197,(MethodInfo *)0x0);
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
  pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if (lVar2 != 0) {
    pSVar4 = *(System_String_o **)(lVar2 + 0x60);
    pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d70);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar3 != (EventManager_o *)0x0) {
      EventManager__StopListening<__Il2CppFullySharedGenericType>
                (pEVar3,pSVar4,pSVar1,_Method_EventManager_StopListening<MessageInfo>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
      if (lVar2 != 0) {
        pSVar4 = *(System_String_o **)(lVar2 + 0x68);
        pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5d70);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pEVar3 != (EventManager_o *)0x0) {
          EventManager__StopListening<__Il2CppFullySharedGenericType>
                    (pEVar3,pSVar4,pSVar1,_Method_EventManager_StopListening<MessageInfo>__);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
          if (lVar2 != 0) {
            pSVar4 = *(System_String_o **)(lVar2 + 0x70);
            pEVar3 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
            pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5e58);
            System_Action<__Il2CppFullySharedGenericType>___ctor();
            if (pEVar3 != (EventManager_o *)0x0) {
              EventManager__StopListening<__Il2CppFullySharedGenericType>
                        (pEVar3,pSVar4,pSVar1,_Method_EventManager_StopListening<string>__);
              if (cRam000000000205a0cb == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                cRam000000000205a0cb = '\x01';
              }
              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
              if (lVar2 != 0) {
                pSVar4 = *(System_String_o **)(lVar2 + 0x78);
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



// ===== Message$$ShowMessageWithDuration  @ VA 0xE5785C (file offset 0xE5385C)
// il2cpp signature: void Message__ShowMessageWithDuration (Message_o* __this, MessageInfo_o* messageInfo, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Message__ShowMessageWithDuration
               (Message_o *__this,MessageInfo_o *messageInfo,MethodInfo *method)

{
  UnityEngine_UI_Text_o *pUVar1;
  System_Action_o *action;
  
  if ((bRam000000000205a2f2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Message_AfterDuration__);
    bRam000000000205a2f2 = 1;
  }
  if ((__this->fields)._canUse != false) {
    (__this->fields)._canUse = false;
    if ((messageInfo != (MessageInfo_o *)0x0) &&
       (pUVar1 = (__this->fields)._text, pUVar1 != (UnityEngine_UI_Text_o *)0x0)) {
      (*(pUVar1->klass->vtable)._75_set_text.methodPtr)
                (pUVar1,(messageInfo->fields)._Message_k__BackingField,
                 (pUVar1->klass->vtable)._75_set_text.method);
      pUVar1 = (__this->fields)._text;
      if (pUVar1 != (UnityEngine_UI_Text_o *)0x0) {
        UnityEngine_Behaviour__set_enabled((UnityEngine_Behaviour_o *)pUVar1,true,(MethodInfo *)0x0)
        ;
        action = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
        System_Action___ctor();
        MonoBehaviourExtention__Invoke
                  ((UnityEngine_MonoBehaviour_o *)__this,action,
                   (messageInfo->fields)._Duration_k__BackingField,(MethodInfo *)0x0);
        return;
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== Message$$AfterDuration  @ VA 0xE5793C (file offset 0xE5393C)
// il2cpp signature: void Message__AfterDuration (Message_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Message__AfterDuration(Message_o *__this,MethodInfo *method)

{
  (__this->fields)._canUse = true;
  Message__HideMessage(__this,method);
  return;
}



// ===== Message$$HideMessage  @ VA 0xE57948 (file offset 0xE53948)
// il2cpp signature: void Message__HideMessage (Message_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Message__HideMessage(Message_o *__this,MethodInfo *method)

{
  UnityEngine_UI_Text_o *__this_00;
  MethodInfo *extraout_x1;
  
  if ((__this->fields)._canUse == false) {
    return;
  }
  __this_00 = (__this->fields)._text;
  if (__this_00 != (UnityEngine_UI_Text_o *)0x0) {
    (*(__this_00->klass->vtable)._75_set_text.methodPtr)
              (__this_00,**(undefined8 **)(lRam00000000020673c8 + 0xb8),
               (__this_00->klass->vtable)._75_set_text.method);
    __this_00 = (__this->fields)._text;
    method = extraout_x1;
    if (__this_00 != (UnityEngine_UI_Text_o *)0x0) {
      UnityEngine_Behaviour__set_enabled
                ((UnityEngine_Behaviour_o *)__this_00,false,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this_00,method);
}



// ===== Message$$ShowMessage  @ VA 0xE579A8 (file offset 0xE539A8)
// il2cpp signature: void Message__ShowMessage (Message_o* __this, System_String_o* message, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Message__ShowMessage(Message_o *__this,System_String_o *message,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_UI_Text_o *pUVar2;
  
  bVar1 = System_String__IsNullOrEmpty(message,(MethodInfo *)0x0);
  if ((!bVar1) && ((__this->fields)._canUse != false)) {
    pUVar2 = (__this->fields)._text;
    if (pUVar2 != (UnityEngine_UI_Text_o *)0x0) {
      (*(pUVar2->klass->vtable)._75_set_text.methodPtr)
                (pUVar2,message,(pUVar2->klass->vtable)._75_set_text.method);
      pUVar2 = (__this->fields)._text;
      if (pUVar2 != (UnityEngine_UI_Text_o *)0x0) {
        UnityEngine_Behaviour__set_enabled((UnityEngine_Behaviour_o *)pUVar2,true,(MethodInfo *)0x0)
        ;
        return;
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== Message$$ShowBigMessageWithDuration  @ VA 0xE57A18 (file offset 0xE53A18)
// il2cpp signature: void Message__ShowBigMessageWithDuration (Message_o* __this, MessageInfo_o* messageInfo, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Message__ShowBigMessageWithDuration
               (Message_o *__this,MessageInfo_o *messageInfo,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  routine = Message__WaitIfNeed(__this,messageInfo,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== Message$$WaitIfNeed  @ VA 0xE57A38 (file offset 0xE53A38)
// il2cpp signature: System_Collections_IEnumerator_o* Message__WaitIfNeed (Message_o* __this, MessageInfo_o* messageInfo, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
Message__WaitIfNeed(Message_o *__this,MessageInfo_o *messageInfo,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a2f3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Message_<WaitIfNeed>d__12_TypeInfo);
    bRam000000000205a2f3 = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_Message_<WaitIfNeed>d__12_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  __this_00[2].monitor = messageInfo;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Message.<WaitIfNeed>d__12$$.ctor  @ VA 0xE57AA4 (file offset 0xE53AA4)
// il2cpp signature: void Message__WaitIfNeed_d__12___ctor (Message__WaitIfNeed_d__12_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Message_<WaitIfNeed>d__12___ctor
               (Message__WaitIfNeed_d__12_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Message$$ShowBigMessage  @ VA 0xE57ACC (file offset 0xE53ACC)
// il2cpp signature: System_Collections_IEnumerator_o* Message__ShowBigMessage (Message_o* __this, MessageInfo_o* messageInfo, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
Message__ShowBigMessage(Message_o *__this,MessageInfo_o *messageInfo,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a2f4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Message_<ShowBigMessage>d__13_TypeInfo);
    bRam000000000205a2f4 = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_Message_<ShowBigMessage>d__13_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)messageInfo;
  __this_00[2].monitor = __this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Message.<ShowBigMessage>d__13$$.ctor  @ VA 0xE57B38 (file offset 0xE53B38)
// il2cpp signature: void Message__ShowBigMessage_d__13___ctor (Message__ShowBigMessage_d__13_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Message_<ShowBigMessage>d__13___ctor
               (Message__ShowBigMessage_d__13_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Message$$.ctor  @ VA 0xE57B60 (file offset 0xE53B60)
// il2cpp signature: void Message___ctor (Message_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Message___ctor(Message_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Message.<ShowBigMessage>d__13$$System.IDisposable.Dispose  @ VA 0xE57B68 (file offset 0xE53B68)
// il2cpp signature: void Message__ShowBigMessage_d__13__System_IDisposable_Dispose (Message__ShowBigMessage_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Message_<ShowBigMessage>d__13__System_IDisposable_Dispose
               (Message__ShowBigMessage_d__13_o *__this,MethodInfo *method)

{
  return;
}



// ===== Message.<ShowBigMessage>d__13$$MoveNext  @ VA 0xE57B6C (file offset 0xE53B6C)
// il2cpp signature: bool Message__ShowBigMessage_d__13__MoveNext (Message__ShowBigMessage_d__13_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Message_<ShowBigMessage>d__13__MoveNext
               (Message__ShowBigMessage_d__13_o *__this,MethodInfo *method)

{
  int iVar1;
  uint uVar2;
  System_String_array *pSVar3;
  System_String_o *__this_00;
  UnityEngine_UI_Text_o *pUVar4;
  UnityEngine_WaitForSeconds_o *__this_01;
  uint uVar5;
  MessageInfo_o *pMVar6;
  Message_o *pMVar7;
  float seconds;
  
  if ((bRam000000000205a2f5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb1d8);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_47);
    bRam000000000205a2f5 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pMVar7 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    pSVar3 = (__this->fields).__7__wrap1;
    (__this->fields).__1__state = -1;
    uVar5 = (__this->fields).__7__wrap2 + 1;
    (__this->fields).__7__wrap2 = uVar5;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    pSVar3 = (System_String_array *)il2cpp_codegen_array_new(_DAT_01edb1d8,1);
    if (pSVar3 == (System_String_array *)0x0) goto LAB_00e57d08;
    if ((int)pSVar3->max_length == 0) goto LAB_00e57d0c;
    pSVar3->m_Items[0] = _StringLiteral_47;
    pMVar6 = (__this->fields).messageInfo;
    if (((pMVar6 == (MessageInfo_o *)0x0) ||
        (__this_00 = (pMVar6->fields)._Message_k__BackingField, __this_00 == (System_String_o *)0x0)
        ) || (pSVar3 = System_String__Split(__this_00,pSVar3,1,(MethodInfo *)0x0),
             pMVar7 == (Message_o *)0x0)) goto LAB_00e57d08;
    pUVar4 = (pMVar7->fields)._text;
    (pMVar7->fields)._canUse = false;
    if (pUVar4 == (UnityEngine_UI_Text_o *)0x0) goto LAB_00e57d08;
    UnityEngine_Behaviour__set_enabled((UnityEngine_Behaviour_o *)pUVar4,true,(MethodInfo *)0x0);
    uVar5 = 0;
    (__this->fields).__7__wrap1 = pSVar3;
    (__this->fields).__7__wrap2 = 0;
  }
  if (pSVar3 != (System_String_array *)0x0) {
    uVar2 = (uint)pSVar3->max_length;
    if ((int)uVar5 < (int)uVar2) {
      if (uVar2 <= uVar5) {
LAB_00e57d0c:
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      if ((pMVar7 != (Message_o *)0x0) &&
         (pUVar4 = (pMVar7->fields)._text, pUVar4 != (UnityEngine_UI_Text_o *)0x0)) {
        (*(pUVar4->klass->vtable)._75_set_text.methodPtr)
                  (pUVar4,pSVar3->m_Items[(int)uVar5],(pUVar4->klass->vtable)._75_set_text.method);
        pMVar6 = (__this->fields).messageInfo;
        if (pMVar6 != (MessageInfo_o *)0x0) {
          seconds = (pMVar6->fields)._Duration_k__BackingField;
          __this_01 = (UnityEngine_WaitForSeconds_o *)
                      il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
          UnityEngine_WaitForSeconds___ctor(__this_01,seconds,(MethodInfo *)0x0);
          (__this->fields).__2__current = (Il2CppObject *)__this_01;
          (__this->fields).__1__state = 1;
          return true;
        }
      }
    }
    else {
      (__this->fields).__7__wrap1 = (System_String_array *)0x0;
      if (pMVar7 != (Message_o *)0x0) {
        (pMVar7->fields)._canUse = true;
        return false;
      }
    }
  }
LAB_00e57d08:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Message.<ShowBigMessage>d__13$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE57D10 (file offset 0xE53D10)
// il2cpp signature: Il2CppObject* Message__ShowBigMessage_d__13__System_Collections_Generic_IEnumerator_System_Object__get_Current (Message__ShowBigMessage_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Message_<ShowBigMessage>d__13__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Message__ShowBigMessage_d__13_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Message.<ShowBigMessage>d__13$$System.Collections.IEnumerator.Reset  @ VA 0xE57D18 (file offset 0xE53D18)
// il2cpp signature: void Message__ShowBigMessage_d__13__System_Collections_IEnumerator_Reset (Message__ShowBigMessage_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Message_<ShowBigMessage>d__13__System_Collections_IEnumerator_Reset
               (Message__ShowBigMessage_d__13_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_Message_<ShowBigMessage>d__13_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Message.<ShowBigMessage>d__13$$System.Collections.IEnumerator.get_Current  @ VA 0xE57D50 (file offset 0xE53D50)
// il2cpp signature: Il2CppObject* Message__ShowBigMessage_d__13__System_Collections_IEnumerator_get_Current (Message__ShowBigMessage_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Message_<ShowBigMessage>d__13__System_Collections_IEnumerator_get_Current
          (Message__ShowBigMessage_d__13_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Message.<WaitIfNeed>d__12$$System.IDisposable.Dispose  @ VA 0xE57D58 (file offset 0xE53D58)
// il2cpp signature: void Message__WaitIfNeed_d__12__System_IDisposable_Dispose (Message__WaitIfNeed_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Message_<WaitIfNeed>d__12__System_IDisposable_Dispose
               (Message__WaitIfNeed_d__12_o *__this,MethodInfo *method)

{
  return;
}



// ===== Message.<WaitIfNeed>d__12$$MoveNext  @ VA 0xE57D5C (file offset 0xE53D5C)
// il2cpp signature: bool Message__WaitIfNeed_d__12__MoveNext (Message__WaitIfNeed_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Message_<WaitIfNeed>d__12__MoveNext(Message__WaitIfNeed_d__12_o *__this,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  MethodInfo *in_x2;
  Message_o *__this_00;
  
  if ((uint)(__this->fields).__1__state < 2) {
    __this_00 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if (__this_00 == (Message_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if ((__this_00->fields)._canUse == false) {
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 1;
      return true;
    }
    routine = Message__ShowBigMessage(__this_00,(__this->fields).messageInfo,in_x2);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this_00,routine,(MethodInfo *)0x0);
  }
  return false;
}



// ===== Message.<WaitIfNeed>d__12$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE57DC4 (file offset 0xE53DC4)
// il2cpp signature: Il2CppObject* Message__WaitIfNeed_d__12__System_Collections_Generic_IEnumerator_System_Object__get_Current (Message__WaitIfNeed_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Message_<WaitIfNeed>d__12__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Message__WaitIfNeed_d__12_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Message.<WaitIfNeed>d__12$$System.Collections.IEnumerator.Reset  @ VA 0xE57DCC (file offset 0xE53DCC)
// il2cpp signature: void Message__WaitIfNeed_d__12__System_Collections_IEnumerator_Reset (Message__WaitIfNeed_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Message_<WaitIfNeed>d__12__System_Collections_IEnumerator_Reset
               (Message__WaitIfNeed_d__12_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_Message_<WaitIfNeed>d__12_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Message.<WaitIfNeed>d__12$$System.Collections.IEnumerator.get_Current  @ VA 0xE57E04 (file offset 0xE53E04)
// il2cpp signature: Il2CppObject* Message__WaitIfNeed_d__12__System_Collections_IEnumerator_get_Current (Message__WaitIfNeed_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Message_<WaitIfNeed>d__12__System_Collections_IEnumerator_get_Current
          (Message__WaitIfNeed_d__12_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


