// Ghidra 11.4.2 decompilation of IL2CPP class MessageManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== MessageManager$$GetMessageByPhraseName  @ VA 0xE534A0 (file offset 0xE4F4A0)
// il2cpp signature: System_String_o* MessageManager__GetMessageByPhraseName (MessageManager_o* __this, System_String_o* phraseName, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
MessageManager__GetMessageByPhraseName
          (MessageManager_o *__this,System_String_o *phraseName,MethodInfo *method)

{
  System_String_o *pSVar1;
  
  if ((bRam000000000205a3cb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf250);
    bRam000000000205a3cb = 1;
  }
  if (*(int *)(_DAT_01edf250 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pSVar1 = Lean_Localization_LeanLocalization__GetTranslationText
                     (phraseName,(System_String_o *)0x0,(MethodInfo *)0x0);
  return pSVar1;
}



// ===== MessageManager$$ShowMessageWithDuration  @ VA 0xE543A4 (file offset 0xE503A4)
// il2cpp signature: void MessageManager__ShowMessageWithDuration (MessageManager_o* __this, System_String_o* phraseName, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MessageManager__ShowMessageWithDuration
               (MessageManager_o *__this,System_String_o *phraseName,MethodInfo *method)

{
  MessageManager__ShowMessageWithDuration
            (__this,phraseName,(__this->fields)._defaultDuration,method);
  return;
}



// ===== MessageManager$$HideMessage  @ VA 0xE55C34 (file offset 0xE51C34)
// il2cpp signature: void MessageManager__HideMessage (MessageManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MessageManager__HideMessage(MessageManager_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *in_x2;
  long lVar1;
  EventManager_o *__this_00;
  
  if ((bRam000000000205a3ca & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a3ca = 1;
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
    EventManager__SendEvent(__this_00,*(System_String_o **)(lVar1 + 0x78),in_x2);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MessageManager$$ShowMessage  @ VA 0xE55D04 (file offset 0xE51D04)
// il2cpp signature: void MessageManager__ShowMessage (MessageManager_o* __this, System_String_o* phraseName, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MessageManager__ShowMessage
               (MessageManager_o *__this,System_String_o *phraseName,MethodInfo *method)

{
  MessageManager_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar1;
  MethodInfo_F25B98 *in_x4;
  long lVar2;
  EventManager_o *__this_01;
  System_String_o *eventName;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  
  if ((bRam000000000205a3c9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<string>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    bRam000000000205a3c9 = 1;
  }
  if (*(int *)((long)&_DAT_01edd5a0[9].monitor + 4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)((long)&_DAT_01edd5a0[9].monitor + 4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  __this_01 = (EventManager_o *)**(undefined8 **)&_DAT_01edd5a0[7].fields;
  __this_00 = _DAT_01edd5a0;
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    __this_00 = (MessageManager_o *)il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
  if (lVar2 != 0) {
    eventName = *(System_String_o **)(lVar2 + 0x70);
    pUVar1 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
             MessageManager__GetMessageByPhraseName(__this_00,phraseName,method);
    if (__this_01 != (EventManager_o *)0x0) {
      eventParam.monitor = _Method_EventManager_SendEvent<string>__;
      eventParam.klass = pUVar1;
      EventManager__SendEvent<__Il2CppFullySharedGenericType>(__this_01,eventName,eventParam,in_x4);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MessageManager$$get_Instance  @ VA 0xE6CD30 (file offset 0xE68D30)
// il2cpp signature: MessageManager_o* MessageManager__get_Instance (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

MessageManager_o * MessageManager__get_Instance(MethodInfo *method)

{
  if ((bRam000000000205a3c6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    bRam000000000205a3c6 = 1;
  }
  if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  return (MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8);
}



// ===== MessageManager$$ShowMessageWithDuration  @ VA 0xE6CD88 (file offset 0xE68D88)
// il2cpp signature: void MessageManager__ShowMessageWithDuration (MessageManager_o* __this, System_String_o* phraseName, float duration, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MessageManager__ShowMessageWithDuration
               (MessageManager_o *__this,System_String_o *phraseName,float duration,
               MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  MessageManager_o *__this_01;
  System_String_o *pSVar1;
  MethodInfo_F25B98 *in_x4;
  long lVar2;
  EventManager_o *__this_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  
  if ((bRam000000000205a3c7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<MessageInfo>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf840);
    bRam000000000205a3c7 = 1;
  }
  __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
              il2cpp_codegen_object_new(_DAT_01edf840);
  MessageInfo___ctor((MessageInfo_o *)__this_00,(MethodInfo *)0x0);
  pSVar1 = MessageManager__GetMessageByPhraseName(__this_01,phraseName,method);
  if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
    ((MessageInfo_Fields *)&(__this_00->_1).name)->_Message_k__BackingField = pSVar1;
    *(float *)&(__this_00->_1).namespaze = duration;
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5a0);
    }
    if (cRam000000000205a0cb == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
      cRam000000000205a0cb = '\x01';
    }
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_02 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
    if ((lVar2 != 0) && (__this_02 != (EventManager_o *)0x0)) {
      eventParam.monitor = _Method_EventManager_SendEvent<MessageInfo>__;
      eventParam.klass = __this_00;
      EventManager__SendEvent<__Il2CppFullySharedGenericType>
                (__this_02,*(System_String_o **)(lVar2 + 0x60),eventParam,in_x4);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MessageManager$$ShowBigMessageWithDuration  @ VA 0xE6CEC4 (file offset 0xE68EC4)
// il2cpp signature: void MessageManager__ShowBigMessageWithDuration (MessageManager_o* __this, System_String_o* phraseName, float duration, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MessageManager__ShowBigMessageWithDuration
               (MessageManager_o *__this,System_String_o *phraseName,float duration,
               MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_00;
  MessageManager_o *__this_01;
  System_String_o *pSVar1;
  MethodInfo_F25B98 *in_x4;
  long lVar2;
  EventManager_o *__this_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  
  if ((bRam000000000205a3c8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<MessageInfo>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf840);
    bRam000000000205a3c8 = 1;
  }
  __this_00 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
              il2cpp_codegen_object_new(_DAT_01edf840);
  MessageInfo___ctor((MessageInfo_o *)__this_00,(MethodInfo *)0x0);
  pSVar1 = MessageManager__GetMessageByPhraseName(__this_01,phraseName,method);
  if (__this_00 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) {
    ((MessageInfo_Fields *)&(__this_00->_1).name)->_Message_k__BackingField = pSVar1;
    *(float *)&(__this_00->_1).namespaze = duration;
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5a0);
    }
    if (cRam000000000205a0cb == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
      cRam000000000205a0cb = '\x01';
    }
    if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_02 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    lVar2 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
    if ((lVar2 != 0) && (__this_02 != (EventManager_o *)0x0)) {
      eventParam.monitor = _Method_EventManager_SendEvent<MessageInfo>__;
      eventParam.klass = __this_00;
      EventManager__SendEvent<__Il2CppFullySharedGenericType>
                (__this_02,*(System_String_o **)(lVar2 + 0x68),eventParam,in_x4);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MessageManager$$.ctor  @ VA 0xE6D000 (file offset 0xE69000)
// il2cpp signature: void MessageManager___ctor (MessageManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MessageManager___ctor(MessageManager_o *__this,MethodInfo *method)

{
  (__this->fields)._defaultDuration = 2.5;
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== MessageManager$$.cctor  @ VA 0xE6D010 (file offset 0xE69010)
// il2cpp signature: void MessageManager___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MessageManager___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a3cc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    bRam000000000205a3cc = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_DAT_01edf848);
  *(undefined4 *)&__this[1].klass = 0x40200000;
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_DAT_01edf848 + 0xb8) = __this;
  return;
}


