// Ghidra 11.4.2 decompilation of IL2CPP class Freezing from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Freezing$$Start  @ VA 0xE377A8 (file offset 0xE337A8)
// il2cpp signature: void Freezing__Start (Freezing_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Freezing__Start(Freezing_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  
  pUVar1 = (__this->fields).fogConditioner;
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
    pUVar1 = (__this->fields).fogRoom;
    if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar1,true,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Freezing$$OnTriggerEnter  @ VA 0xE377E0 (file offset 0xE337E0)
// il2cpp signature: void Freezing__OnTriggerEnter (Freezing_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Freezing__OnTriggerEnter
               (Freezing_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *__this_00;
  MethodInfo_F25B98 *in_x4;
  EventManager_o *__this_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 auStack_2c [12];
  
  if ((bRam000000000205a1a5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<BoxCollider>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15784);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4682);
    bRam000000000205a1a5 = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)collider,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log(_StringLiteral_15784,(MethodInfo *)0x0);
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) &&
       ((MusicManager_o *)pIVar2[6].monitor != (MusicManager_o *)0x0)) {
      MusicManager__Play((MusicManager_o *)pIVar2[6].monitor,_StringLiteral_4682,false,
                         (MethodInfo *)0x0);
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
      if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_01 != (EventManager_o *)0x0)) {
        auStack_2c[0] = 1;
        eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
        eventParam.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_2c;
        EventManager__SendEvent<__Il2CppFullySharedGenericType>
                  (__this_01,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0xa0),
                   eventParam,in_x4);
        __this_00 = (__this->fields).pushPanel;
        if ((__this_00 != (UnityEngine_GameObject_o *)0x0) &&
           (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                      (__this_00,(MethodInfo_F2A0E4 *)(auStack_2c + 4)),
           (UnityEngine_Collider_o *)auStack_2c._4_8_ != (UnityEngine_Collider_o *)0x0)) {
          UnityEngine_Collider__set_enabled
                    ((UnityEngine_Collider_o *)auStack_2c._4_8_,true,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Freezing$$OnTriggerExit  @ VA 0xE379E8 (file offset 0xE339E8)
// il2cpp signature: void Freezing__OnTriggerExit (Freezing_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Freezing__OnTriggerExit(Freezing_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *pUVar3;
  MethodInfo_F25B98 *in_x4;
  EventManager_o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 auStack_2c [12];
  
  if ((bRam000000000205a1a6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<BoxCollider>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2552);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15797);
    bRam000000000205a1a6 = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)collider,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log(_StringLiteral_15797,(MethodInfo *)0x0);
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) &&
       ((MusicManager_o *)pIVar2[6].monitor != (MusicManager_o *)0x0)) {
      MusicManager__Play((MusicManager_o *)pIVar2[6].monitor,_StringLiteral_2552,false,
                         (MethodInfo *)0x0);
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
      __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
      }
      if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_00 != (EventManager_o *)0x0)) {
        auStack_2c[0] = 0;
        eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
        eventParam.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)auStack_2c;
        EventManager__SendEvent<__Il2CppFullySharedGenericType>
                  (__this_00,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0xa0),
                   eventParam,in_x4);
        UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                  ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)(auStack_2c + 4));
        if ((UnityEngine_Collider_o *)auStack_2c._4_8_ != (UnityEngine_Collider_o *)0x0) {
          UnityEngine_Collider__set_enabled
                    ((UnityEngine_Collider_o *)auStack_2c._4_8_,false,(MethodInfo *)0x0);
          pUVar3 = (__this->fields).fogConditioner;
          if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
            UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
            pUVar3 = (__this->fields).fogRoom;
            if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
              UnityEngine_GameObject__SetActive(pUVar3,false,(MethodInfo *)0x0);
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



// ===== Freezing$$.ctor  @ VA 0xE37C10 (file offset 0xE33C10)
// il2cpp signature: void Freezing___ctor (Freezing_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Freezing___ctor(Freezing_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


