// Ghidra 11.4.2 decompilation of IL2CPP class WalkJoystick from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== WalkJoystick$$GetDeltaMovement  @ VA 0xE56C88 (file offset 0xE52C88)
// il2cpp signature: UnityEngine_Vector2_o WalkJoystick__GetDeltaMovement (WalkJoystick_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Vector2_o WalkJoystick__GetDeltaMovement(WalkJoystick_o *__this,MethodInfo *method)

{
  JoystickWalk_o *__this_00;
  MethodInfo *in_x2;
  float value;
  float value_00;
  UnityEngine_Vector2_o UVar1;
  
  __this_00 = (__this->fields).joystickWalk;
  if (__this_00 == (JoystickWalk_o *)0x0) {
LAB_00e56cec:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  value_00 = (__this_00->fields).input.fields.x;
  if ((__this_00->fields).snapX != false) {
    value_00 = JoystickWalk__SnapFloat(__this_00,value_00,1,in_x2);
    __this_00 = (__this->fields).joystickWalk;
    if (__this_00 == (JoystickWalk_o *)0x0) goto LAB_00e56cec;
  }
  value = (__this_00->fields).input.fields.y;
  if ((__this_00->fields).snapY != false) {
    value = JoystickWalk__SnapFloat(__this_00,value,2,in_x2);
  }
  UVar1.fields.y = value;
  UVar1.fields.x = value_00;
  return (UnityEngine_Vector2_o)UVar1.fields;
}



// ===== WalkJoystick$$.ctor  @ VA 0xE56D20 (file offset 0xE52D20)
// il2cpp signature: void WalkJoystick___ctor (WalkJoystick_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void WalkJoystick___ctor(WalkJoystick_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


