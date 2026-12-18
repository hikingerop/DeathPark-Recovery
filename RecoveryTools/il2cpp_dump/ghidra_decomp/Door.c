// Ghidra 11.4.2 decompilation of IL2CPP class Door from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Door$$get_RotationAngle  @ VA 0xE301FC (file offset 0xE2C1FC)
// il2cpp signature: float Door__get_RotationAngle (Door_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float Door__get_RotationAngle(Door_o *__this,MethodInfo *method)

{
  return (__this->fields)._RotationAngle_k__BackingField;
}



// ===== Door$$set_RotationAngle  @ VA 0xE30204 (file offset 0xE2C204)
// il2cpp signature: void Door__set_RotationAngle (Door_o* __this, float value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Door__set_RotationAngle(Door_o *__this,float value,MethodInfo *method)

{
  (__this->fields)._RotationAngle_k__BackingField = value;
  return;
}



// ===== Door$$get_CanUse  @ VA 0xE3020C (file offset 0xE2C20C)
// il2cpp signature: bool Door__get_CanUse (Door_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Door__get_CanUse(Door_o *__this,MethodInfo *method)

{
  return (__this->fields)._CanUse_k__BackingField;
}



// ===== Door$$set_CanUse  @ VA 0xE30214 (file offset 0xE2C214)
// il2cpp signature: void Door__set_CanUse (Door_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Door__set_CanUse(Door_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._CanUse_k__BackingField = value;
  return;
}



// ===== Door$$get_IsOpen  @ VA 0xE3021C (file offset 0xE2C21C)
// il2cpp signature: bool Door__get_IsOpen (Door_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Door__get_IsOpen(Door_o *__this,MethodInfo *method)

{
  byte bVar1;
  undefined1 uVar2;
  StateMachine_Door__o *pSVar3;
  MethodInfo *extraout_x1;
  StateMachine_Door__c *pSVar4;
  undefined1 auVar5 [16];
  
  if ((bRam000000000205a14a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd1a0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Door>_get_CurrentState__);
    bRam000000000205a14a = 1;
    method = extraout_x1;
  }
  pSVar3 = (__this->fields)._StateMachine_k__BackingField;
  if (pSVar3 != (StateMachine_Door__o *)0x0) {
    auVar5 = il2cpp_codegen_get_instance_field_address
                       (pSVar3,*(undefined8 *)
                                (**(long **)(*(long *)(_Method_StateMachine<Door>_get_CurrentState__
                                                      + 0x20) + 0xc0) + 0x80));
    method = auVar5._8_8_;
    pSVar3 = (StateMachine_Door__o *)*auVar5._0_8_;
    if (pSVar3 != (StateMachine_Door__o *)0x0) {
      pSVar4 = pSVar3->klass;
      bVar1 = (_DAT_01edd1a0->_2).naturalAligment;
      if ((bVar1 <= (pSVar4->_2).naturalAligment) &&
         ((pSVar4->_2).typeHierarchy[(ulong)bVar1 - 1] == _DAT_01edd1a0)) {
                    /* WARNING: Could not recover jumptable at 0x00e302c4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        uVar2 = (*(code *)pSVar4[1]._1.this_arg.data)
                          (pSVar3,*(undefined8 *)&pSVar4[1]._1.this_arg.bits);
        return (bool)uVar2;
      }
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_invalid_cast_exception();
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(pSVar3,method);
}



// ===== Door$$get_DoorUser  @ VA 0xE302D0 (file offset 0xE2C2D0)
// il2cpp signature: UnityEngine_GameObject_o* Door__get_DoorUser (Door_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_GameObject_o * Door__get_DoorUser(Door_o *__this,MethodInfo *method)

{
  return (__this->fields)._DoorUser_k__BackingField;
}



// ===== Door$$set_DoorUser  @ VA 0xE302D8 (file offset 0xE2C2D8)
// il2cpp signature: void Door__set_DoorUser (Door_o* __this, UnityEngine_GameObject_o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Door__set_DoorUser(Door_o *__this,UnityEngine_GameObject_o *value,MethodInfo *method)

{
  (__this->fields)._DoorUser_k__BackingField = value;
  return;
}



// ===== Door$$get_StateMachine  @ VA 0xE302E0 (file offset 0xE2C2E0)
// il2cpp signature: StateMachine_Door__o* Door__get_StateMachine (Door_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

StateMachine_Door__o * Door__get_StateMachine(Door_o *__this,MethodInfo *method)

{
  return (__this->fields)._StateMachine_k__BackingField;
}



// ===== Door$$set_StateMachine  @ VA 0xE302E8 (file offset 0xE2C2E8)
// il2cpp signature: void Door__set_StateMachine (Door_o* __this, StateMachine_Door__o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Door__set_StateMachine(Door_o *__this,StateMachine_Door__o *value,MethodInfo *method)

{
  (__this->fields)._StateMachine_k__BackingField = value;
  return;
}



// ===== Door$$Start  @ VA 0xE302F0 (file offset 0xE2C2F0)
// il2cpp signature: void Door__Start (Door_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Door__Start(Door_o *__this,MethodInfo *method)

{
  StateMachine_Door__o *__this_00;
  MethodInfo *method_00;
  DoorClosed_o *newState;
  UnityEngine_Transform_o *__this_01;
  MethodInfo *extraout_x1;
  MethodInfo_1060DE4 *in_x3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o owner;
  UnityEngine_Vector3_o UVar1;
  UnityEngine_AI_NavMeshObstacle_o *pUStack_28;
  
  if ((bRam000000000205a14b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<NavMeshObstacle>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Door>_ChangeState__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Door>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9ed8);
    bRam000000000205a14b = 1;
    method = extraout_x1;
  }
  __this_00 = (StateMachine_Door__o *)il2cpp_codegen_object_new(_DAT_01ed9ed8,method);
  owner.monitor = _Method_StateMachine<Door>__ctor__;
  owner.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)__this;
  StateMachine<__Il2CppFullySharedGenericType>___ctor((StateMachine_T__o *)__this_00,owner,in_x3);
  (__this->fields)._StateMachine_k__BackingField = __this_00;
  newState = DoorClosed__get_Instanse(method_00);
  if (__this_00 != (StateMachine_Door__o *)0x0) {
    StateMachine<__Il2CppFullySharedGenericType>__ChangeState
              ((StateMachine_T__o *)__this_00,(State_T__o *)newState,
               _Method_StateMachine<Door>_ChangeState__);
    (__this->fields)._CanUse_k__BackingField = true;
    __this_01 = UnityEngine_Component__get_transform
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_01 != (UnityEngine_Transform_o *)0x0) {
      UVar1 = UnityEngine_Transform__get_eulerAngles(__this_01,(MethodInfo *)0x0);
      (__this->fields)._startRotation.fields.x = UVar1.fields.x;
      (__this->fields)._startRotation.fields.y = UVar1.fields.y;
      (__this->fields)._startRotation.fields.z = UVar1.fields.z;
      UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
      (__this->fields)._meshObstacle = pUStack_28;
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Door$$Operate  @ VA 0xE30450 (file offset 0xE2C450)
// il2cpp signature: void Door__Operate (Door_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Door__Operate(Door_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_GameObject_o *pUVar2;
  UnityEngine_Component_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *method_00;
  StateMachine_Door__o *__this_01;
  Il2CppClass *__this_02;
  
  if ((bRam000000000205a14c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Door>_Update__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4765);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3986);
    bRam000000000205a14c = 1;
    method = extraout_x1;
  }
  if ((__this->fields).Locked == false) {
    if ((__this->fields)._CanUse_k__BackingField == false) {
      return;
    }
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[3].monitor != (void *)0x0)) &&
       (__this_00 = *(UnityEngine_Component_o **)((long)pIVar1[3].monitor + 0x18),
       __this_00 != (UnityEngine_Component_o *)0x0)) {
      pUVar2 = UnityEngine_Component__get_gameObject(__this_00,(MethodInfo *)0x0);
      __this_01 = (__this->fields)._StateMachine_k__BackingField;
      (__this->fields)._DoorUser_k__BackingField = pUVar2;
      if (__this_01 != (StateMachine_Door__o *)0x0) {
        StateMachine<__Il2CppFullySharedGenericType>__Update
                  ((StateMachine_T__o *)__this_01,_Method_StateMachine<Door>_Update__);
        routine = Door__SetCarve(__this,method_00);
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
        return;
      }
    }
  }
  else {
    if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edf848,method);
      method = extraout_x1_00;
    }
    if (cRam000000000205a0cf == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
      cRam000000000205a0cf = '\x01';
      method = extraout_x1_01;
    }
    if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edf848,method);
    }
    if ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8) != (MessageManager_o *)0x0) {
      MessageManager__ShowMessageWithDuration
                ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),_StringLiteral_4765,
                 (MethodInfo *)0x0);
      pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (pIVar1 != (Il2CppObject *)0x0) {
        __this_02 = pIVar1[5].klass;
        pUVar2 = UnityEngine_Component__get_gameObject
                           ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        if (__this_02 != (Il2CppClass *)0x0) {
          AudioManager__Play((AudioManager_o *)__this_02,_StringLiteral_3986,pUVar2,false,
                             (MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Door$$SetCarve  @ VA 0xE305FC (file offset 0xE2C5FC)
// il2cpp signature: System_Collections_IEnumerator_o* Door__SetCarve (Door_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * Door__SetCarve(Door_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a151 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Door_<SetCarve>d__29_TypeInfo);
    bRam000000000205a151 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_Door_<SetCarve>d__29_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Door$$Operate  @ VA 0xE3065C (file offset 0xE2C65C)
// il2cpp signature: void Door__Operate (Door_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Door__Operate(Door_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  StateMachine_Door__o *__this_00;
  
  if ((bRam000000000205a14d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Door>_Update__);
    bRam000000000205a14d = 1;
  }
  if ((__this->fields)._CanUse_k__BackingField != false) {
    if (enemy != (Enemy_o *)0x0) {
      pUVar1 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)enemy,(MethodInfo *)0x0);
      __this_00 = (__this->fields)._StateMachine_k__BackingField;
      (__this->fields)._DoorUser_k__BackingField = pUVar1;
      if (__this_00 != (StateMachine_Door__o *)0x0) {
        StateMachine<__Il2CppFullySharedGenericType>__Update
                  ((StateMachine_T__o *)__this_00,_Method_StateMachine<Door>_Update__);
        routine = Door__SetCarve(__this,method_00);
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
        return;
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== Door$$Unlock  @ VA 0xE306F4 (file offset 0xE2C6F4)
// il2cpp signature: void Door__Unlock (Door_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Door__Unlock(Door_o *__this,MethodInfo *method)

{
  (__this->fields).Locked = false;
  return;
}



// ===== Door$$PlayOpenSound  @ VA 0xE306FC (file offset 0xE2C6FC)
// il2cpp signature: void Door__PlayOpenSound (Door_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Door__PlayOpenSound(Door_o *__this,MethodInfo *method)

{
  int iVar1;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *sourceObject;
  undefined8 *puVar3;
  Il2CppClass *__this_00;
  
  if ((bRam000000000205a14e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3990);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3988);
    bRam000000000205a14e = 1;
  }
  iVar1 = (__this->fields).Material;
  if (iVar1 == 1) {
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar2 != (Il2CppObject *)0x0) {
      __this_00 = pIVar2[5].klass;
      sourceObject = UnityEngine_Component__get_gameObject
                               ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (__this_00 != (Il2CppClass *)0x0) {
        puVar3 = (undefined8 *)&StringLiteral_3988;
        goto LAB_00e307bc;
      }
    }
  }
  else {
    if (iVar1 != 0) {
      return;
    }
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar2 != (Il2CppObject *)0x0) {
      __this_00 = pIVar2[5].klass;
      sourceObject = UnityEngine_Component__get_gameObject
                               ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (__this_00 != (Il2CppClass *)0x0) {
        puVar3 = (undefined8 *)&StringLiteral_3990;
LAB_00e307bc:
        AudioManager__Play((AudioManager_o *)__this_00,(System_String_o *)*puVar3,sourceObject,false
                           ,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Door$$PlayCloseSound  @ VA 0xE307E8 (file offset 0xE2C7E8)
// il2cpp signature: void Door__PlayCloseSound (Door_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Door__PlayCloseSound(Door_o *__this,MethodInfo *method)

{
  int iVar1;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *sourceObject;
  undefined8 *puVar3;
  Il2CppClass *__this_00;
  
  if ((bRam000000000205a14f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3989);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3987);
    bRam000000000205a14f = 1;
  }
  iVar1 = (__this->fields).Material;
  if (iVar1 == 1) {
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar2 != (Il2CppObject *)0x0) {
      __this_00 = pIVar2[5].klass;
      sourceObject = UnityEngine_Component__get_gameObject
                               ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (__this_00 != (Il2CppClass *)0x0) {
        puVar3 = (undefined8 *)&StringLiteral_3987;
        goto LAB_00e308a8;
      }
    }
  }
  else {
    if (iVar1 != 0) {
      return;
    }
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if (pIVar2 != (Il2CppObject *)0x0) {
      __this_00 = pIVar2[5].klass;
      sourceObject = UnityEngine_Component__get_gameObject
                               ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (__this_00 != (Il2CppClass *)0x0) {
        puVar3 = (undefined8 *)&StringLiteral_3989;
LAB_00e308a8:
        AudioManager__Play((AudioManager_o *)__this_00,(System_String_o *)*puVar3,sourceObject,false
                           ,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Door$$ResetState  @ VA 0xE308D4 (file offset 0xE2C8D4)
// il2cpp signature: void Door__ResetState (Door_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Door__ResetState(Door_o *__this,MethodInfo *method)

{
  UnityEngine_Transform_o *__this_00;
  MethodInfo *method_00;
  DoorClosed_o *newState;
  StateMachine_Door__o *__this_01;
  
  if ((bRam000000000205a150 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Door>_ChangeState__);
    bRam000000000205a150 = 1;
  }
  __this_00 = UnityEngine_Component__get_transform
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 != (UnityEngine_Transform_o *)0x0) {
    UnityEngine_Transform__set_eulerAngles
              (__this_00,(UnityEngine_Vector3_o)(__this->fields)._startRotation.fields,
               (MethodInfo *)0x0);
    __this_01 = (__this->fields)._StateMachine_k__BackingField;
    newState = DoorClosed__get_Instanse(method_00);
    if (__this_01 != (StateMachine_Door__o *)0x0) {
      StateMachine<__Il2CppFullySharedGenericType>__ChangeState
                ((StateMachine_T__o *)__this_01,(State_T__o *)newState,
                 _Method_StateMachine<Door>_ChangeState__);
      (__this->fields)._CanUse_k__BackingField = true;
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Door.<SetCarve>d__29$$.ctor  @ VA 0xE3095C (file offset 0xE2C95C)
// il2cpp signature: void Door__SetCarve_d__29___ctor (Door__SetCarve_d__29_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Door_<SetCarve>d__29___ctor
               (Door__SetCarve_d__29_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Door$$.ctor  @ VA 0xE30984 (file offset 0xE2C984)
// il2cpp signature: void Door___ctor (Door_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Door___ctor(Door_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Door.<SetCarve>d__29$$System.IDisposable.Dispose  @ VA 0xE3098C (file offset 0xE2C98C)
// il2cpp signature: void Door__SetCarve_d__29__System_IDisposable_Dispose (Door__SetCarve_d__29_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Door_<SetCarve>d__29__System_IDisposable_Dispose
               (Door__SetCarve_d__29_o *__this,MethodInfo *method)

{
  return;
}



// ===== Door.<SetCarve>d__29$$MoveNext  @ VA 0xE30990 (file offset 0xE2C990)
// il2cpp signature: bool Door__SetCarve_d__29__MoveNext (Door__SetCarve_d__29_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Door_<SetCarve>d__29__MoveNext(Door__SetCarve_d__29_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  UnityEngine_WaitForSeconds_o *__this_00;
  UnityEngine_AI_NavMeshObstacle_o *__this_01;
  MethodInfo *extraout_x1;
  Door_o *__this_02;
  
  if ((bRam000000000205a152 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a152 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_02 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if ((__this_02 != (Door_o *)0x0) &&
       (__this_01 = (__this_02->fields)._meshObstacle,
       __this_01 != (UnityEngine_AI_NavMeshObstacle_o *)0x0)) {
      bVar2 = true;
LAB_00e30a40:
      UnityEngine_AI_NavMeshObstacle__set_carving(__this_01,bVar2,(MethodInfo *)0x0);
      return false;
    }
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (__this_02 != (Door_o *)0x0) {
      bVar2 = Door__get_IsOpen(__this_02,method);
      if (bVar2) {
        __this_00 = (UnityEngine_WaitForSeconds_o *)
                    il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
        UnityEngine_WaitForSeconds___ctor(__this_00,0.5,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)__this_00;
        (__this->fields).__1__state = 1;
        return true;
      }
      __this_01 = (__this_02->fields)._meshObstacle;
      if (__this_01 != (UnityEngine_AI_NavMeshObstacle_o *)0x0) {
        bVar2 = false;
        goto LAB_00e30a40;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Door.<SetCarve>d__29$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE30A5C (file offset 0xE2CA5C)
// il2cpp signature: Il2CppObject* Door__SetCarve_d__29__System_Collections_Generic_IEnumerator_System_Object__get_Current (Door__SetCarve_d__29_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Door_<SetCarve>d__29__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Door__SetCarve_d__29_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Door.<SetCarve>d__29$$System.Collections.IEnumerator.Reset  @ VA 0xE30A64 (file offset 0xE2CA64)
// il2cpp signature: void Door__SetCarve_d__29__System_Collections_IEnumerator_Reset (Door__SetCarve_d__29_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Door_<SetCarve>d__29__System_Collections_IEnumerator_Reset
               (Door__SetCarve_d__29_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_Door_<SetCarve>d__29_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Door.<SetCarve>d__29$$System.Collections.IEnumerator.get_Current  @ VA 0xE30A9C (file offset 0xE2CA9C)
// il2cpp signature: Il2CppObject* Door__SetCarve_d__29__System_Collections_IEnumerator_get_Current (Door__SetCarve_d__29_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Door_<SetCarve>d__29__System_Collections_IEnumerator_get_Current
          (Door__SetCarve_d__29_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


