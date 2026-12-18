// Ghidra 11.4.2 decompilation of IL2CPP class LettersLock from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== LettersLock$$Start  @ VA 0xE32440 (file offset 0xE2E440)
// il2cpp signature: void LettersLock__Start (LettersLock_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LettersLock__Start(LettersLock_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_Material_o *pUVar1;
  UnityEngine_Collider_o *__this_01;
  MethodInfo *method_00;
  long lVar2;
  UnityEngine_Renderer_o *pUStack_28;
  
  if ((bRam000000000205a166 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<BoxCollider>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Renderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    bRam000000000205a166 = 1;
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
        if (*(char *)(lVar2 + 0x1b) != '\0') {
          __this_01 = (UnityEngine_Collider_o *)(__this->fields)._boxCollider;
          if (__this_01 == (UnityEngine_Collider_o *)0x0) goto LAB_00e32570;
          UnityEngine_Collider__set_enabled(__this_01,false,(MethodInfo *)0x0);
          LettersLock__OpenDoor(__this,method_00);
        }
        return;
      }
    }
  }
LAB_00e32570:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LettersLock$$OpenDoor  @ VA 0xE32574 (file offset 0xE2E574)
// il2cpp signature: void LettersLock__OpenDoor (LettersLock_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LettersLock__OpenDoor(LettersLock_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Material_o *__this_00;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *__this_01;
  Door_o *pDVar3;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  System_Func_TSource__bool__o *predicate;
  UnityEngine_Color_o value;
  
  if ((bRam000000000205a169 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Any<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ac8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_AddComponent<RequiredAlarmClock>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_LettersLock_<>c_<OpenDoor>b__7_0__);
    il2cpp_codegen_initialize_runtime_metadata(&LettersLock_<>c_TypeInfo);
    bRam000000000205a169 = 1;
  }
  pDVar3 = (__this->fields).door;
  if (pDVar3 != (Door_o *)0x0) {
    __this_00 = (__this->fields)._buttonMaterial;
    (pDVar3->fields).Locked = false;
    if (__this_00 != (UnityEngine_Material_o *)0x0) {
      value.fields.b = 0.0;
      value.fields.a = 1.0;
      value.fields.r = 0.0;
      value.fields.g = 1.0;
      UnityEngine_Material__set_color(__this_00,value,(MethodInfo *)0x0);
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[4].klass != (Il2CppClass *)0x0)) {
        source = (System_Collections_Generic_IEnumerable_TSource__o *)
                 ((pIVar2[4].klass)->_1).byval_arg.data;
        if (*(int *)(_LettersLock_<>c_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        predicate = *(System_Func_TSource__bool__o **)
                     (*(long *)(_LettersLock_<>c_TypeInfo + 0xb8) + 8);
        if (predicate == (System_Func_TSource__bool__o *)0x0) {
          if (*(int *)(_LettersLock_<>c_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7ac8);
          System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
          *(System_Func_TSource__bool__o **)(*(long *)(_LettersLock_<>c_TypeInfo + 0xb8) + 8) =
               predicate;
        }
        bVar1 = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                          (source,predicate,_Method_System_Linq_Enumerable_Any<InventoryCell>__);
        if (bVar1) {
          return;
        }
        pDVar3 = (__this->fields).door;
        if ((pDVar3 != (Door_o *)0x0) &&
           (__this_01 = UnityEngine_Component__get_gameObject
                                  ((UnityEngine_Component_o *)pDVar3,(MethodInfo *)0x0),
           __this_01 != (UnityEngine_GameObject_o *)0x0)) {
          UnityEngine_GameObject__AddComponent<object>
                    (__this_01,_Method_UnityEngine_GameObject_AddComponent<RequiredAlarmClock>__);
          pDVar3 = (__this->fields).door;
          if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          UnityEngine_Object__Destroy((UnityEngine_Object_o *)pDVar3,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LettersLock$$Operate  @ VA 0xE32744 (file offset 0xE2E744)
// il2cpp signature: void LettersLock__Operate (LettersLock_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LettersLock__Operate(LettersLock_o *__this,MethodInfo *method)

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
  
  if ((bRam000000000205a167 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b68);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8735);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5095);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1933);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5683);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13754);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3170);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2154);
    bRam000000000205a167 = 1;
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
    if (*(char *)(lVar2 + 0x1a) == '\0') {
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
        routine = LettersLock__OpenDoorWithDuration(__this,method_01);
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
                    ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),_StringLiteral_5683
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
            *(undefined1 *)(lVar2 + 0x1b) = 1;
            pIVar1 = Singleton<object>__get_Instance(method_00);
            if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[8].klass != (Il2CppClass *)0x0)) {
              TargetManager__Done((TargetManager_o *)pIVar1[8].klass,_StringLiteral_8735,
                                  (MethodInfo *)0x0);
              __this_01 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
                          il2cpp_codegen_object_new(_DAT_01ed6b68);
              System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                        (__this_01,
                         _Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
              if (__this_01 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0) {
                key.monitor = _StringLiteral_2154;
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



// ===== LettersLock$$OpenDoorWithDuration  @ VA 0xE32ABC (file offset 0xE2EABC)
// il2cpp signature: System_Collections_IEnumerator_o* LettersLock__OpenDoorWithDuration (LettersLock_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
LettersLock__OpenDoorWithDuration(LettersLock_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a168 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&LettersLock_<OpenDoorWithDuration>d__6_TypeInfo);
    bRam000000000205a168 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_LettersLock_<OpenDoorWithDuration>d__6_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== LettersLock.<OpenDoorWithDuration>d__6$$.ctor  @ VA 0xE32B1C (file offset 0xE2EB1C)
// il2cpp signature: void LettersLock__OpenDoorWithDuration_d__6___ctor (LettersLock__OpenDoorWithDuration_d__6_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LettersLock_<OpenDoorWithDuration>d__6___ctor
               (LettersLock__OpenDoorWithDuration_d__6_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== LettersLock$$.ctor  @ VA 0xE32B44 (file offset 0xE2EB44)
// il2cpp signature: void LettersLock___ctor (LettersLock_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LettersLock___ctor(LettersLock_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== LettersLock.<>c$$.cctor  @ VA 0xE32B4C (file offset 0xE2EB4C)
// il2cpp signature: void LettersLock___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LettersLock_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a16a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&LettersLock_<>c_TypeInfo);
    bRam000000000205a16a = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_LettersLock_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_LettersLock_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== LettersLock.<>c$$.ctor  @ VA 0xE32BA8 (file offset 0xE2EBA8)
// il2cpp signature: void LettersLock___c___ctor (LettersLock___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LettersLock_<>c___ctor(LettersLock___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== LettersLock.<>c$$<OpenDoor>b__7_0  @ VA 0xE32BB0 (file offset 0xE2EBB0)
// il2cpp signature: bool LettersLock___c___OpenDoor_b__7_0 (LettersLock___c_o* __this, InventoryCell_o* x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LettersLock_<>c__<OpenDoor>b__7_0
               (LettersLock___c_o *__this,InventoryCell_o *x,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a16b & 1) == 0) {
    __this = (LettersLock___c_o *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1993);
    bRam000000000205a16b = 1;
  }
  if (x != (InventoryCell_o *)0x0) {
    bVar1 = System_String__op_Equality((x->fields).name,_StringLiteral_1993,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== LettersLock.<OpenDoorWithDuration>d__6$$System.IDisposable.Dispose  @ VA 0xE32C04 (file offset 0xE2EC04)
// il2cpp signature: void LettersLock__OpenDoorWithDuration_d__6__System_IDisposable_Dispose (LettersLock__OpenDoorWithDuration_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LettersLock_<OpenDoorWithDuration>d__6__System_IDisposable_Dispose
               (LettersLock__OpenDoorWithDuration_d__6_o *__this,MethodInfo *method)

{
  return;
}



// ===== LettersLock.<OpenDoorWithDuration>d__6$$MoveNext  @ VA 0xE32C08 (file offset 0xE2EC08)
// il2cpp signature: bool LettersLock__OpenDoorWithDuration_d__6__MoveNext (LettersLock__OpenDoorWithDuration_d__6_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool LettersLock_<OpenDoorWithDuration>d__6__MoveNext
               (LettersLock__OpenDoorWithDuration_d__6_o *__this,MethodInfo *method)

{
  int iVar1;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *sourceObject;
  UnityEngine_WaitForSeconds_o *__this_00;
  MethodInfo *extraout_x1;
  LettersLock_o *__this_01;
  Il2CppClass *__this_02;
  
  if ((bRam000000000205a16c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3249);
    bRam000000000205a16c = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_01 = (__this->fields).__4__this;
  if (iVar1 != 0) {
    if (iVar1 == 1) {
      (__this->fields).__1__state = -1;
      if (__this_01 == (LettersLock_o *)0x0) goto LAB_00e32d14;
      LettersLock__OpenDoor(__this_01,method);
    }
LAB_00e32cfc:
    return iVar1 == 0;
  }
  (__this->fields).__1__state = -1;
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) && (__this_01 != (LettersLock_o *)0x0)) {
    __this_02 = pIVar2[5].klass;
    sourceObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0);
    if (__this_02 != (Il2CppClass *)0x0) {
      AudioManager__Play((AudioManager_o *)__this_02,_StringLiteral_3249,sourceObject,false,
                         (MethodInfo *)0x0);
      __this_00 = (UnityEngine_WaitForSeconds_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(__this_00,3.5,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_00;
      (__this->fields).__1__state = 1;
      goto LAB_00e32cfc;
    }
  }
LAB_00e32d14:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LettersLock.<OpenDoorWithDuration>d__6$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE32D18 (file offset 0xE2ED18)
// il2cpp signature: Il2CppObject* LettersLock__OpenDoorWithDuration_d__6__System_Collections_Generic_IEnumerator_System_Object__get_Current (LettersLock__OpenDoorWithDuration_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LettersLock_<OpenDoorWithDuration>d__6__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (LettersLock__OpenDoorWithDuration_d__6_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== LettersLock.<OpenDoorWithDuration>d__6$$System.Collections.IEnumerator.Reset  @ VA 0xE32D20 (file offset 0xE2ED20)
// il2cpp signature: void LettersLock__OpenDoorWithDuration_d__6__System_Collections_IEnumerator_Reset (LettersLock__OpenDoorWithDuration_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LettersLock_<OpenDoorWithDuration>d__6__System_Collections_IEnumerator_Reset
               (LettersLock__OpenDoorWithDuration_d__6_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_LettersLock_<OpenDoorWithDuration>d__6_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== LettersLock.<OpenDoorWithDuration>d__6$$System.Collections.IEnumerator.get_Current  @ VA 0xE32D58 (file offset 0xE2ED58)
// il2cpp signature: Il2CppObject* LettersLock__OpenDoorWithDuration_d__6__System_Collections_IEnumerator_get_Current (LettersLock__OpenDoorWithDuration_d__6_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
LettersLock_<OpenDoorWithDuration>d__6__System_Collections_IEnumerator_get_Current
          (LettersLock__OpenDoorWithDuration_d__6_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


