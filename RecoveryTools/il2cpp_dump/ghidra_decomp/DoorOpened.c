// Ghidra 11.4.2 decompilation of IL2CPP class DoorOpened from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== DoorOpened$$get_Instanse  @ VA 0xE3130C (file offset 0xE2D30C)
// il2cpp signature: DoorOpened_o* DoorOpened__get_Instanse (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

DoorOpened_o * DoorOpened__get_Instanse(MethodInfo *method)

{
  DoorOpened_o *pDVar1;
  undefined1 auVar2 [16];
  
  if ((bRam000000000205a15b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd1b0);
    bRam000000000205a15b = 1;
  }
  pDVar1 = (DoorOpened_o *)**(undefined8 **)(_DAT_01edd1b0 + 0xb8);
  if (pDVar1 == (DoorOpened_o *)0x0) {
    auVar2 = il2cpp_codegen_object_new();
    DoorOpened___ctor(auVar2._0_8_,auVar2._8_8_);
    pDVar1 = (DoorOpened_o *)**(undefined8 **)(_DAT_01edd1b0 + 0xb8);
  }
  return pDVar1;
}



// ===== DoorOpened$$.ctor  @ VA 0xE31370 (file offset 0xE2D370)
// il2cpp signature: void DoorOpened___ctor (DoorOpened_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorOpened___ctor(DoorOpened_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a15a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd1b0);
    bRam000000000205a15a = 1;
    method = extraout_x1;
  }
  DoorBase___ctor((DoorBase_o *)__this,method);
  if (**(long **)(_DAT_01edd1b0 + 0xb8) == 0) {
    **(long **)(_DAT_01edd1b0 + 0xb8) = (long)__this;
  }
  return;
}



// ===== DoorOpened$$get_IsOpen  @ VA 0xE313CC (file offset 0xE2D3CC)
// il2cpp signature: bool DoorOpened__get_IsOpen (DoorOpened_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool DoorOpened__get_IsOpen(DoorOpened_o *__this,MethodInfo *method)

{
  return true;
}



// ===== DoorOpened$$EnterState  @ VA 0xE313D4 (file offset 0xE2D3D4)
// il2cpp signature: void DoorOpened__EnterState (DoorOpened_o* __this, Door_o* door, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorOpened__EnterState(DoorOpened_o *__this,Door_o *door,MethodInfo *method)

{
  return;
}



// ===== DoorOpened$$ExitState  @ VA 0xE313D8 (file offset 0xE2D3D8)
// il2cpp signature: void DoorOpened__ExitState (DoorOpened_o* __this, Door_o* door, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorOpened__ExitState(DoorOpened_o *__this,Door_o *door,MethodInfo *method)

{
  return;
}



// ===== DoorOpened$$UpdateState  @ VA 0xE313DC (file offset 0xE2D3DC)
// il2cpp signature: void DoorOpened__UpdateState (DoorOpened_o* __this, Door_o* door, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void DoorOpened__UpdateState(DoorOpened_o *__this,Door_o *door,MethodInfo *method)

{
  System_Collections_IEnumerator_o *pSVar1;
  MethodInfo *pMVar2;
  DoorClosed_o *newState;
  DoorBase_o *__this_00;
  MethodInfo *extraout_x1;
  StateMachine_Door__o *__this_01;
  
  pMVar2 = (MethodInfo *)door;
  if ((bRam000000000205a15c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_StateMachine<Door>_ChangeState__);
    bRam000000000205a15c = 1;
    pMVar2 = extraout_x1;
  }
  if (door != (Door_o *)0x0) {
    (door->fields)._RotationAngle_k__BackingField = -(door->fields)._RotationAngle_k__BackingField;
    Door__PlayCloseSound(door,pMVar2);
    pSVar1 = DoorBase__Rotate((DoorBase_o *)__this,door,method);
    pMVar2 = (MethodInfo *)
             UnityEngine_MonoBehaviour__StartCoroutine
                       ((UnityEngine_MonoBehaviour_o *)door,pSVar1,(MethodInfo *)0x0);
    __this_01 = (door->fields)._StateMachine_k__BackingField;
    newState = DoorClosed__get_Instanse(pMVar2);
    if (__this_01 != (StateMachine_Door__o *)0x0) {
      pMVar2 = _Method_StateMachine<Door>_ChangeState__;
      StateMachine<__Il2CppFullySharedGenericType>__ChangeState
                ((StateMachine_T__o *)__this_01,(State_T__o *)newState,
                 (MethodInfo_1060EF4 *)_Method_StateMachine<Door>_ChangeState__);
      pSVar1 = DoorBase__CloseDoorOcclusion(__this_00,door,pMVar2);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)door,pSVar1,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


