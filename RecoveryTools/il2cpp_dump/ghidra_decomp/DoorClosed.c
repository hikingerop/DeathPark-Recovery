// Ghidra 11.4.2 decompilation of IL2CPP class DoorClosed from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== DoorClosed$$get_Instanse  @ VA 0xE303EC (file offset 0xE2C3EC)
// il2cpp signature: DoorClosed_o* DoorClosed__get_Instanse (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

DoorClosed_o * DoorClosed__get_Instanse(MethodInfo *method)

{
  DoorClosed_o *pDVar1;
  undefined1 auVar2 [16];
  
  if ((bRam000000000205a158 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd1a8);
    bRam000000000205a158 = 1;
  }
  pDVar1 = (DoorClosed_o *)**(undefined8 **)(_DAT_01edd1a8 + 0xb8);
  if (pDVar1 == (DoorClosed_o *)0x0) {
    auVar2 = il2cpp_codegen_object_new();
    DoorClosed___ctor(auVar2._0_8_,auVar2._8_8_);
    pDVar1 = (DoorClosed_o *)**(undefined8 **)(_DAT_01edd1a8 + 0xb8);
  }
  return pDVar1;
}



// ===== DoorClosed$$.ctor  @ VA 0xE31040 (file offset 0xE2D040)
// il2cpp signature: void DoorClosed___ctor (DoorClosed_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorClosed___ctor(DoorClosed_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a157 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd1a8);
    bRam000000000205a157 = 1;
    method = extraout_x1;
  }
  (__this->fields)._rotationAngle = 90.0;
  DoorBase___ctor((DoorBase_o *)__this,method);
  if (**(long **)(_DAT_01edd1a8 + 0xb8) == 0) {
    **(long **)(_DAT_01edd1a8 + 0xb8) = (long)__this;
  }
  return;
}



// ===== DoorClosed$$get_IsOpen  @ VA 0xE310A4 (file offset 0xE2D0A4)
// il2cpp signature: bool DoorClosed__get_IsOpen (DoorClosed_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool DoorClosed__get_IsOpen(DoorClosed_o *__this,MethodInfo *method)

{
  return false;
}



// ===== DoorClosed$$EnterState  @ VA 0xE310AC (file offset 0xE2D0AC)
// il2cpp signature: void DoorClosed__EnterState (DoorClosed_o* __this, Door_o* door, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorClosed__EnterState(DoorClosed_o *__this,Door_o *door,MethodInfo *method)

{
  return;
}



// ===== DoorClosed$$ExitState  @ VA 0xE310B0 (file offset 0xE2D0B0)
// il2cpp signature: void DoorClosed__ExitState (DoorClosed_o* __this, Door_o* door, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorClosed__ExitState(DoorClosed_o *__this,Door_o *door,MethodInfo *method)

{
  return;
}



// ===== DoorClosed$$UpdateState  @ VA 0xE310B4 (file offset 0xE2D0B4)
// il2cpp signature: void DoorClosed__UpdateState (DoorClosed_o* __this, Door_o* door, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorClosed__UpdateState(DoorClosed_o *__this,Door_o *door,MethodInfo *method)

{
  UnityEngine_Object_o *x;
  bool bVar1;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  DoorOpened_o *newState;
  UnityEngine_GameObject_o *pUVar2;
  MethodInfo *method_01;
  StateMachine_Door__o *__this_00;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  UnityEngine_Object_o *pUStack_28;
  
  if ((bRam000000000205a159 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<OcclusionPortal>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Door>_ChangeState__);
    bRam000000000205a159 = 1;
  }
  DoorClosed__DefineRotationAngle(__this,door,method);
  if (door != (Door_o *)0x0) {
    Door__PlayOpenSound(door,method_01);
    routine = DoorBase__Rotate((DoorBase_o *)__this,door,method);
    method_00 = (MethodInfo *)
                UnityEngine_MonoBehaviour__StartCoroutine
                          ((UnityEngine_MonoBehaviour_o *)door,routine,(MethodInfo *)0x0);
    __this_00 = (door->fields)._StateMachine_k__BackingField;
    newState = DoorOpened__get_Instanse(method_00);
    if (__this_00 != (StateMachine_Door__o *)0x0) {
      StateMachine<__Il2CppFullySharedGenericType>__ChangeState
                ((StateMachine_T__o *)__this_00,(State_T__o *)newState,
                 _Method_StateMachine<Door>_ChangeState__);
      pUVar2 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)door,(MethodInfo *)0x0);
      if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
        UVar3 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                          (pUVar2,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
        x = pUStack_28;
        if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,UVar3.monitor);
        }
        bVar1 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
        if (!bVar1) {
          return;
        }
        pUVar2 = UnityEngine_Component__get_gameObject
                           ((UnityEngine_Component_o *)door,(MethodInfo *)0x0);
        if ((pUVar2 != (UnityEngine_GameObject_o *)0x0) &&
           (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                      (pUVar2,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8),
           pUStack_28 != (UnityEngine_Object_o *)0x0)) {
          UnityEngine_OcclusionPortal__set_open
                    ((UnityEngine_OcclusionPortal_o *)pUStack_28,true,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== DoorClosed$$DefineRotationAngle  @ VA 0xE311F0 (file offset 0xE2D1F0)
// il2cpp signature: void DoorClosed__DefineRotationAngle (DoorClosed_o* __this, Door_o* door, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorClosed__DefineRotationAngle(DoorClosed_o *__this,Door_o *door,MethodInfo *method)

{
  UnityEngine_Transform_o *pUVar1;
  UnityEngine_GameObject_o *__this_00;
  float fVar2;
  UnityEngine_Vector3_o UVar3;
  UnityEngine_Vector3_o UVar4;
  UnityEngine_Vector3_o UVar5;
  
  if (door != (Door_o *)0x0) {
    pUVar1 = UnityEngine_Component__get_transform((UnityEngine_Component_o *)door,(MethodInfo *)0x0)
    ;
    if (cRam000000000205a0c7 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
      cRam000000000205a0c7 = '\x01';
    }
    if (pUVar1 != (UnityEngine_Transform_o *)0x0) {
      UVar3 = UnityEngine_Transform__TransformDirection
                        (pUVar1,*(UnityEngine_Vector3_Fields *)
                                 (*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x48),
                         (MethodInfo *)0x0);
      pUVar1 = UnityEngine_Component__get_transform
                         ((UnityEngine_Component_o *)door,(MethodInfo *)0x0);
      if (pUVar1 != (UnityEngine_Transform_o *)0x0) {
        UVar4 = UnityEngine_Transform__get_position(pUVar1,(MethodInfo *)0x0);
        __this_00 = (door->fields)._DoorUser_k__BackingField;
        if ((__this_00 != (UnityEngine_GameObject_o *)0x0) &&
           (pUVar1 = UnityEngine_GameObject__get_transform(__this_00,(MethodInfo *)0x0),
           pUVar1 != (UnityEngine_Transform_o *)0x0)) {
          UVar5 = UnityEngine_Transform__get_position(pUVar1,(MethodInfo *)0x0);
          fVar2 = (__this->fields)._rotationAngle;
          if (0.0 <= UVar3.fields.z * (UVar4.fields.z - UVar5.fields.z) +
                     UVar3.fields.x * (UVar4.fields.x - UVar5.fields.x) +
                     UVar3.fields.y * (UVar4.fields.y - UVar5.fields.y)) {
            fVar2 = -fVar2;
          }
          (door->fields)._RotationAngle_k__BackingField = fVar2;
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


