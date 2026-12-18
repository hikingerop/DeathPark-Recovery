// Ghidra 11.4.2 decompilation of IL2CPP class Jack from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Jack$$Start  @ VA 0xE2E040 (file offset 0xE2A040)
// il2cpp signature: void Jack__Start (Jack_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Jack__Start(Jack_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Object_o *__this_00;
  System_String_o *name;
  UnityEngine_GameObject_o *__this_01;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  GeneralProgressManager_o *__this_02;
  
  if ((bRam000000000205a134 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    bRam000000000205a134 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eddb00,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0d0 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    cRam000000000205a0d0 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eddb00,method);
  }
  __this_02 = (GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8);
  __this_00 = (UnityEngine_Object_o *)
              UnityEngine_Component__get_gameObject
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if ((__this_00 != (UnityEngine_Object_o *)0x0) &&
     (name = UnityEngine_Object__get_name(__this_00,(MethodInfo *)0x0),
     __this_02 != (GeneralProgressManager_o *)0x0)) {
    bVar1 = GeneralProgressManager__HasJack(__this_02,name,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    __this_01 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_01 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_01,false,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Jack$$OnPickup  @ VA 0xE2E124 (file offset 0xE2A124)
// il2cpp signature: void Jack__OnPickup (Jack_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Jack__OnPickup(Jack_o *__this,MethodInfo *method)

{
  long lVar1;
  UnityEngine_Object_o *pUVar2;
  System_String_o *pSVar3;
  UnityEngine_GameObject_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *__this_01;
  Il2CppObject *arg0;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_02;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *method_00;
  MethodInfo_F25B98 *in_x4;
  MethodInfo_FC8078 *in_x5;
  GeneralProgressManager_o *__this_03;
  ItemData_o *item;
  EventManager_o *__this_04;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  int32_t iStack_34;
  
  if ((bRam000000000205a135 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b68);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<HiddenObject>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edddd0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8718);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13754);
    bRam000000000205a135 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eddb00,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0d0 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    cRam000000000205a0d0 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eddb00,method);
  }
  __this_03 = (GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8);
  pUVar2 = (UnityEngine_Object_o *)
           UnityEngine_Component__get_gameObject
                     ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if ((pUVar2 != (UnityEngine_Object_o *)0x0) &&
     (pSVar3 = UnityEngine_Object__get_name(pUVar2,(MethodInfo *)0x0),
     __this_03 != (GeneralProgressManager_o *)0x0)) {
    GeneralProgressManager__AddJack(__this_03,pSVar3,(MethodInfo *)0x0);
    __this_00 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
      method_00 = (MethodInfo *)0x0;
      UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
      item = (__this->fields).item;
      __this_01 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                  il2cpp_codegen_object_new(_DAT_01edddd0);
      HiddenObject___ctor((HiddenObject_o *)__this_01,item,method_00);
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
      if ((__this_01 != (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)0x0) &&
         ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8) != (MessageManager_o *)0x0)) {
        pSVar3 = MessageManager__GetMessageByPhraseName
                           ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),
                            (System_String_o *)(__this_01->_1).byval_arg.data,(MethodInfo *)0x0);
        if (cRam000000000205a0d0 == '\0') {
          il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
          cRam000000000205a0d0 = '\x01';
        }
        if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
            (GeneralProgressManager_o *)0x0) {
          iStack_34 = GeneralProgressManager__CountJacks
                                ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8)
                                 ,(MethodInfo *)0x0);
          arg0 = (Il2CppObject *)func_0x00d216f0(uRam0000000002067380,&iStack_34);
          pSVar3 = System_String__Format(pSVar3,arg0,(MethodInfo *)0x0);
          lVar1 = _DAT_01edd5a0;
          (__this_01->_1).byval_arg.data = pSVar3;
          if (*(int *)(lVar1 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init(lVar1);
          }
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          __this_04 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
          if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
          }
          if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_04 != (EventManager_o *)0x0)) {
            eventParam.monitor = _Method_EventManager_SendEvent<HiddenObject>__;
            eventParam.klass = __this_01;
            EventManager__SendEvent<__Il2CppFullySharedGenericType>
                      (__this_04,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x78),
                       eventParam,in_x4);
            __this_02 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
                        il2cpp_codegen_object_new(_DAT_01ed6b68);
            System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                      (__this_02,
                       _Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
            pUVar2 = (UnityEngine_Object_o *)
                     UnityEngine_Component__get_gameObject
                               ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
            if ((pUVar2 != (UnityEngine_Object_o *)0x0) &&
               (pSVar3 = UnityEngine_Object__get_name(pUVar2,(MethodInfo *)0x0),
               __this_02 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0)) {
              key.monitor = pSVar3;
              key.klass = _StringLiteral_13754;
              value.monitor = in_x4;
              value.klass = _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
              System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                        (__this_02,key,value,in_x5);
              UnityEngine_Analytics_Analytics__CustomEvent
                        (_StringLiteral_8718,
                         (System_Collections_Generic_IDictionary_string__object__o *)__this_02,
                         (MethodInfo *)0x0);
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



// ===== Jack$$.ctor  @ VA 0xE2E4A4 (file offset 0xE2A4A4)
// il2cpp signature: void Jack___ctor (Jack_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Jack___ctor(Jack_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


