// Ghidra 11.4.2 decompilation of IL2CPP class Singleton<object> from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Singleton<object>$$get_Instance  @ VA 0x1053344 (file offset 0x104F344)
// il2cpp signature: Il2CppObject* Singleton_object___get_Instance (const MethodInfo_1053344* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject * Singleton<object>__get_Instance(MethodInfo_1053344 *method)

{
  bool bVar1;
  Singleton_T__c *pSVar2;
  Il2CppClass *pIVar3;
  Il2CppObject *pIVar4;
  System_Type_o *pSVar5;
  System_String_o *value;
  UnityEngine_Object_o *pUVar6;
  System_RuntimeTypeHandle_o handle;
  
  if ((bRam000000000205af52 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddaf0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205af52 = 1;
  }
  pSVar2 = method->klass;
  if ((*(ushort *)&(pSVar2->_2).field_0x6d & 1) == 0) {
    pSVar2 = (Singleton_T__c *)func_0x00d58bd8();
  }
  pIVar3 = pSVar2->rgctx_data->_2_Singleton_T_;
  if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
    pIVar3 = (Il2CppClass *)func_0x00d58bd8();
  }
                    /* WARNING: Load size is inaccurate */
  pUVar6 = *pIVar3->static_fields;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
  }
  bVar1 = UnityEngine_Object__op_Equality(pUVar6,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pSVar2 = method->klass;
    if ((*(ushort *)&(pSVar2->_2).field_0x6d & 1) == 0) {
      pSVar2 = (Singleton_T__c *)func_0x00d58bd8();
    }
    pIVar4 = UnityEngine_Object__FindObjectOfType<object>
                       ((MethodInfo_F45B98 *)
                        pSVar2->rgctx_data->_3_UnityEngine_Object_FindObjectOfType_T_);
    pSVar2 = method->klass;
    if ((*(ushort *)&(pSVar2->_2).field_0x6d & 1) == 0) {
      pSVar2 = (Singleton_T__c *)func_0x00d58bd8(pSVar2);
    }
    pIVar3 = pSVar2->rgctx_data->_2_Singleton_T_;
    if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
      pIVar3 = (Il2CppClass *)func_0x00d58bd8();
    }
    pSVar2 = method->klass;
    *(Il2CppObject **)pIVar3->static_fields = pIVar4;
    if ((*(ushort *)&(pSVar2->_2).field_0x6d & 1) == 0) {
      pSVar2 = (Singleton_T__c *)func_0x00d58bd8();
    }
    if ((*(ushort *)&(pSVar2->rgctx_data->_2_Singleton_T_->_2).field_0x6d & 1) == 0) {
      func_0x00d58bd8();
    }
    pSVar2 = method->klass;
    if ((*(ushort *)&(pSVar2->_2).field_0x6d & 1) == 0) {
      pSVar2 = (Singleton_T__c *)func_0x00d58bd8();
    }
    pIVar3 = pSVar2->rgctx_data->_2_Singleton_T_;
    if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
      pIVar3 = (Il2CppClass *)func_0x00d58bd8();
    }
                    /* WARNING: Load size is inaccurate */
    bVar1 = UnityEngine_Object__op_Equality
                      (*pIVar3->static_fields,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if (bVar1) {
      pUVar6 = (UnityEngine_Object_o *)il2cpp_codegen_object_new(_DAT_01eddaf0);
      UnityEngine_GameObject___ctor((UnityEngine_GameObject_o *)pUVar6,(MethodInfo *)0x0);
      pSVar2 = method->klass;
      if ((*(ushort *)&(pSVar2->_2).field_0x6d & 1) == 0) {
        pSVar2 = (Singleton_T__c *)func_0x00d58bd8();
      }
      handle.fields.value = (System_RuntimeTypeHandle_Fields)pSVar2->rgctx_data->_4_T;
      if (*(int *)(lRam0000000002067418 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(lRam0000000002067418);
      }
      pSVar5 = System_Type__GetTypeFromHandle(handle,(MethodInfo *)0x0);
      if (pSVar5 != (System_Type_o *)0x0) {
        value = (System_String_o *)
                (*(pSVar5->klass->vtable)._8_unknown.methodPtr)
                          (pSVar5,(pSVar5->klass->vtable)._8_unknown.method);
        if (pUVar6 != (UnityEngine_Object_o *)0x0) {
          UnityEngine_Object__set_name(pUVar6,value,(MethodInfo *)0x0);
          pSVar2 = method->klass;
          if ((*(ushort *)&(pSVar2->_2).field_0x6d & 1) == 0) {
            pSVar2 = (Singleton_T__c *)func_0x00d58bd8();
          }
          pIVar4 = UnityEngine_GameObject__AddComponent<object>
                             ((UnityEngine_GameObject_o *)pUVar6,
                              (MethodInfo_F2A054 *)
                              pSVar2->rgctx_data->_5_UnityEngine_GameObject_AddComponent_T_);
          pSVar2 = method->klass;
          if ((*(ushort *)&(pSVar2->_2).field_0x6d & 1) == 0) {
            pSVar2 = (Singleton_T__c *)func_0x00d58bd8(pSVar2);
          }
          pIVar3 = pSVar2->rgctx_data->_2_Singleton_T_;
          if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
            pIVar3 = (Il2CppClass *)func_0x00d58bd8();
          }
          pSVar2 = method->klass;
          *(Il2CppObject **)pIVar3->static_fields = pIVar4;
          if ((*(ushort *)&(pSVar2->_2).field_0x6d & 1) == 0) {
            pSVar2 = (Singleton_T__c *)func_0x00d58bd8();
          }
          if ((*(ushort *)&(pSVar2->rgctx_data->_2_Singleton_T_->_2).field_0x6d & 1) == 0) {
            func_0x00d58bd8();
          }
          goto LAB_010535d4;
        }
      }
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
  }
LAB_010535d4:
  pSVar2 = method->klass;
  if ((*(ushort *)&(pSVar2->_2).field_0x6d & 1) == 0) {
    pSVar2 = (Singleton_T__c *)func_0x00d58bd8();
  }
  pIVar3 = pSVar2->rgctx_data->_2_Singleton_T_;
  if ((*(ushort *)&(pIVar3->_2).field_0x6d & 1) == 0) {
    pIVar3 = (Il2CppClass *)func_0x00d58bd8();
  }
                    /* WARNING: Load size is inaccurate */
  return *pIVar3->static_fields;
}



// ===== Singleton<object>$$Awake  @ VA 0x1053618 (file offset 0x104F618)
// il2cpp signature: void Singleton_object___Awake (Singleton_T__o* __this, const MethodInfo_1053618* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Singleton<object>__Awake(Singleton_T__o *__this,MethodInfo_1053618 *method)

{
  bool bVar1;
  Il2CppClass *pIVar2;
  undefined8 uVar3;
  Singleton_T__RGCTXs *pSVar4;
  UnityEngine_Object_o *pUVar5;
  
  if ((bRam000000000205af53 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205af53 = 1;
  }
  pIVar2 = method->klass->rgctx_data->_2_Singleton_T_;
  if ((*(ushort *)&(pIVar2->_2).field_0x6d & 1) == 0) {
    pIVar2 = (Il2CppClass *)func_0x00d58bd8();
  }
                    /* WARNING: Load size is inaccurate */
  pUVar5 = *pIVar2->static_fields;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
  }
  bVar1 = UnityEngine_Object__op_Equality(pUVar5,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    pIVar2 = method->klass->rgctx_data->_1_T;
    if ((*(ushort *)&(pIVar2->_2).field_0x6d & 1) == 0) {
      pIVar2 = (Il2CppClass *)func_0x00d58bd8(pIVar2);
    }
    uVar3 = il2cpp_codegen_isinst(__this,pIVar2);
    pSVar4 = method->klass->rgctx_data;
    pIVar2 = pSVar4->_2_Singleton_T_;
    if ((*(ushort *)&(pIVar2->_2).field_0x6d & 1) == 0) {
      pIVar2 = (Il2CppClass *)func_0x00d58bd8(pIVar2);
      pSVar4 = method->klass->rgctx_data;
    }
    *(undefined8 *)pIVar2->static_fields = uVar3;
    if ((*(ushort *)&(pSVar4->_2_Singleton_T_->_2).field_0x6d & 1) == 0) {
      func_0x00d58bd8();
      pSVar4 = method->klass->rgctx_data;
    }
    pIVar2 = pSVar4->_1_T;
    if ((*(ushort *)&(pIVar2->_2).field_0x6d & 1) == 0) {
      pIVar2 = (Il2CppClass *)func_0x00d58bd8(pIVar2);
    }
    il2cpp_codegen_isinst(__this,pIVar2);
    if (__this != (Singleton_T__o *)0x0) {
      pUVar5 = (UnityEngine_Object_o *)
               UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
      }
      UnityEngine_Object__DontDestroyOnLoad(pUVar5,(MethodInfo *)0x0);
      return;
    }
  }
  else if (__this != (Singleton_T__o *)0x0) {
    pUVar5 = (UnityEngine_Object_o *)
             UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
    }
    UnityEngine_Object__Destroy(pUVar5,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Singleton<object>$$.ctor  @ VA 0x10537C8 (file offset 0x104F7C8)
// il2cpp signature: void Singleton_object____ctor (Singleton_T__o* __this, const MethodInfo_10537C8* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Singleton<object>___ctor(Singleton_T__o *__this,MethodInfo_10537C8 *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


