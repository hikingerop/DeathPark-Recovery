// Ghidra 11.4.2 decompilation of IL2CPP class CodeLock from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== CodeLock$$Start  @ VA 0xE2EA30 (file offset 0xE2AA30)
// il2cpp signature: void CodeLock__Start (CodeLock_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CodeLock__Start(CodeLock_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_Material_o *pUVar1;
  UnityEngine_Collider_o *__this_01;
  MethodInfo *method_00;
  long lVar2;
  UnityEngine_Renderer_o *pUStack_28;
  
  if ((bRam000000000205a139 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<BoxCollider>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Renderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a139 = 1;
  }
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
  __this_00 = (__this->fields).signalLamp;
  (__this->fields)._boxCollider = (UnityEngine_BoxCollider_o *)pUStack_28;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              (__this_00,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
    if (pUStack_28 != (UnityEngine_Renderer_o *)0x0) {
      pUVar1 = UnityEngine_Renderer__get_material(pUStack_28,(MethodInfo *)0x0);
      lVar2 = _DAT_01ee0538;
      (__this->fields)._buttonMaterial = pUVar1;
      if (*(int *)(lVar2 + 0xe4) == 0) {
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
         (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 != 0)) {
        if (*(char *)(lVar2 + 0x19) != '\0') {
          __this_01 = (UnityEngine_Collider_o *)(__this->fields)._boxCollider;
          if (__this_01 == (UnityEngine_Collider_o *)0x0) goto LAB_00e2eb60;
          UnityEngine_Collider__set_enabled(__this_01,false,(MethodInfo *)0x0);
          CodeLock__OpenDoor(__this,method_00);
        }
        return;
      }
    }
  }
LAB_00e2eb60:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CodeLock$$OpenDoor  @ VA 0xE2EB64 (file offset 0xE2AB64)
// il2cpp signature: void CodeLock__OpenDoor (CodeLock_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CodeLock__OpenDoor(CodeLock_o *__this,MethodInfo *method)

{
  ChangeLevelDoor_o *__this_00;
  UnityEngine_Material_o *__this_01;
  UnityEngine_Color_o value;
  
  __this_00 = (__this->fields).door;
  if (__this_00 != (ChangeLevelDoor_o *)0x0) {
    ChangeLevelDoor__Unlock(__this_00,method);
    __this_01 = (__this->fields)._buttonMaterial;
    if (__this_01 != (UnityEngine_Material_o *)0x0) {
      value.fields.b = 0.0;
      value.fields.a = 1.0;
      value.fields.r = 0.0;
      value.fields.g = 1.0;
      UnityEngine_Material__set_color(__this_01,value,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CodeLock$$Operate  @ VA 0xE2EBA0 (file offset 0xE2ABA0)
// il2cpp signature: void CodeLock__Operate (CodeLock_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CodeLock__Operate(CodeLock_o *__this,MethodInfo *method)

{
  MethodInfo_1053344 *method_00;
  UnityEngine_Collider_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  Il2CppObject *pIVar1;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_01;
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *extraout_x1_02;
  MethodInfo *method_01;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  long lVar2;
  Il2CppClass *__this_02;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  
  if ((bRam000000000205a13a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b68);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2552);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10239);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5095);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5682);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1933);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13754);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3170);
    bRam000000000205a13a = 1;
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
  if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
     (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 != 0)) {
    if (*(char *)(lVar2 + 0x18) == '\0') {
      if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edf848,method);
      }
      if (cRam000000000205a0cf == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
        cRam000000000205a0cf = '\x01';
      }
      if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8) != (MessageManager_o *)0x0) {
        MessageManager__ShowMessageWithDuration
                  ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),_StringLiteral_5095,
                   (MethodInfo *)0x0);
        pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if (pIVar1 != (Il2CppObject *)0x0) {
          __this_02 = pIVar1[5].klass;
          sourceObject = UnityEngine_Component__get_gameObject
                                   ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
          if (__this_02 != (Il2CppClass *)0x0) {
            AudioManager__Play((AudioManager_o *)__this_02,_StringLiteral_1933,sourceObject,false,
                               (MethodInfo *)0x0);
            return;
          }
        }
      }
    }
    else {
      __this_00 = (UnityEngine_Collider_o *)(__this->fields)._boxCollider;
      if (__this_00 != (UnityEngine_Collider_o *)0x0) {
        UnityEngine_Collider__set_enabled(__this_00,false,(MethodInfo *)0x0);
        routine = CodeLock__OpenDoorWithDuration(__this,method_01);
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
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
        if ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8) != (MessageManager_o *)0x0)
        {
          MessageManager__ShowMessageWithDuration
                    ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),_StringLiteral_5682
                     ,(MethodInfo *)0x0);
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
          method_00 = _Method_Singleton<GameManager>_get_Instance__;
          if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
             (lVar2 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar2 != 0)) {
            *(undefined1 *)(lVar2 + 0x19) = 1;
            pIVar1 = Singleton<object>__get_Instance(method_00);
            if ((pIVar1 != (Il2CppObject *)0x0) &&
               ((HintManager_o *)pIVar1[7].monitor != (HintManager_o *)0x0)) {
              HintManager__Done((HintManager_o *)pIVar1[7].monitor,_StringLiteral_10239,
                                (MethodInfo *)0x0);
              __this_01 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
                          il2cpp_codegen_object_new(_DAT_01ed6b68);
              System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                        (__this_01,
                         _Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
              if (__this_01 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0) {
                key.monitor = _StringLiteral_2552;
                key.klass = _StringLiteral_13754;
                value.monitor = in_x4;
                value.klass = _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
                System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                          (__this_01,key,value,in_x5);
                UnityEngine_Analytics_Analytics__CustomEvent
                          (_StringLiteral_3170,
                           (System_Collections_Generic_IDictionary_string__object__o *)__this_01,
                           (MethodInfo *)0x0);
                return;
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



// ===== CodeLock$$OpenDoorWithDuration  @ VA 0xE2EF18 (file offset 0xE2AF18)
// il2cpp signature: System_Collections_IEnumerator_o* CodeLock__OpenDoorWithDuration (CodeLock_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
CodeLock__OpenDoorWithDuration(CodeLock_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a13b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&CodeLock_<OpenDoorWithDuration>d__7_TypeInfo);
    bRam000000000205a13b = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_CodeLock_<OpenDoorWithDuration>d__7_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== CodeLock.<OpenDoorWithDuration>d__7$$.ctor  @ VA 0xE2EF78 (file offset 0xE2AF78)
// il2cpp signature: void CodeLock__OpenDoorWithDuration_d__7___ctor (CodeLock__OpenDoorWithDuration_d__7_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CodeLock_<OpenDoorWithDuration>d__7___ctor
               (CodeLock__OpenDoorWithDuration_d__7_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== CodeLock$$.ctor  @ VA 0xE2F054 (file offset 0xE2B054)
// il2cpp signature: void CodeLock___ctor (CodeLock_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CodeLock___ctor(CodeLock_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== CodeLock.<OpenDoorWithDuration>d__7$$System.IDisposable.Dispose  @ VA 0xE2F05C (file offset 0xE2B05C)
// il2cpp signature: void CodeLock__OpenDoorWithDuration_d__7__System_IDisposable_Dispose (CodeLock__OpenDoorWithDuration_d__7_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CodeLock_<OpenDoorWithDuration>d__7__System_IDisposable_Dispose
               (CodeLock__OpenDoorWithDuration_d__7_o *__this,MethodInfo *method)

{
  return;
}



// ===== CodeLock.<OpenDoorWithDuration>d__7$$MoveNext  @ VA 0xE2F060 (file offset 0xE2B060)
// il2cpp signature: bool CodeLock__OpenDoorWithDuration_d__7__MoveNext (CodeLock__OpenDoorWithDuration_d__7_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool CodeLock_<OpenDoorWithDuration>d__7__MoveNext
               (CodeLock__OpenDoorWithDuration_d__7_o *__this,MethodInfo *method)

{
  int iVar1;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *sourceObject;
  UnityEngine_WaitForSeconds_o *__this_00;
  MethodInfo *extraout_x1;
  CodeLock_o *__this_01;
  Il2CppClass *__this_02;
  
  if ((bRam000000000205a13c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3245);
    bRam000000000205a13c = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_01 = (__this->fields).__4__this;
  if (iVar1 != 0) {
    if (iVar1 == 1) {
      (__this->fields).__1__state = -1;
      if (__this_01 == (CodeLock_o *)0x0) goto LAB_00e2f16c;
      CodeLock__OpenDoor(__this_01,method);
    }
LAB_00e2f154:
    return iVar1 == 0;
  }
  (__this->fields).__1__state = -1;
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) && (__this_01 != (CodeLock_o *)0x0)) {
    __this_02 = pIVar2[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0);
    if (__this_02 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_02,_StringLiteral_3245,sourceObject,false,
                         (MethodInfo *)0x0);
      __this_00 = (UnityEngine_WaitForSeconds_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(__this_00,3.0,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_00;
      (__this->fields).__1__state = 1;
      goto LAB_00e2f154;
    }
  }
LAB_00e2f16c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CodeLock.<OpenDoorWithDuration>d__7$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE2F170 (file offset 0xE2B170)
// il2cpp signature: Il2CppObject* CodeLock__OpenDoorWithDuration_d__7__System_Collections_Generic_IEnumerator_System_Object__get_Current (CodeLock__OpenDoorWithDuration_d__7_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
CodeLock_<OpenDoorWithDuration>d__7__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (CodeLock__OpenDoorWithDuration_d__7_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== CodeLock.<OpenDoorWithDuration>d__7$$System.Collections.IEnumerator.Reset  @ VA 0xE2F178 (file offset 0xE2B178)
// il2cpp signature: void CodeLock__OpenDoorWithDuration_d__7__System_Collections_IEnumerator_Reset (CodeLock__OpenDoorWithDuration_d__7_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CodeLock_<OpenDoorWithDuration>d__7__System_Collections_IEnumerator_Reset
               (CodeLock__OpenDoorWithDuration_d__7_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_CodeLock_<OpenDoorWithDuration>d__7_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== CodeLock.<OpenDoorWithDuration>d__7$$System.Collections.IEnumerator.get_Current  @ VA 0xE2F1B0 (file offset 0xE2B1B0)
// il2cpp signature: Il2CppObject* CodeLock__OpenDoorWithDuration_d__7__System_Collections_IEnumerator_get_Current (CodeLock__OpenDoorWithDuration_d__7_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
CodeLock_<OpenDoorWithDuration>d__7__System_Collections_IEnumerator_get_Current
          (CodeLock__OpenDoorWithDuration_d__7_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


