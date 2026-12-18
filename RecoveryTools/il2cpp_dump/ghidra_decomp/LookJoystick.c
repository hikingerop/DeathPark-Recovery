// Ghidra 11.4.2 decompilation of IL2CPP class LookJoystick from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== LookJoystick$$GetDeltaRotation  @ VA 0xE57040 (file offset 0xE53040)
// il2cpp signature: UnityEngine_Vector2_o LookJoystick__GetDeltaRotation (LookJoystick_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Vector2_o LookJoystick__GetDeltaRotation(LookJoystick_o *__this,MethodInfo *method)

{
  JoystickLook_o *pJVar1;
  
  pJVar1 = (__this->fields).joystickLook;
  if (pJVar1 != (JoystickLook_o *)0x0) {
    return (UnityEngine_Vector2_o)(pJVar1->fields)._Delta_k__BackingField.fields;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== LookJoystick$$.ctor  @ VA 0xE57058 (file offset 0xE53058)
// il2cpp signature: void LookJoystick___ctor (LookJoystick_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LookJoystick___ctor(LookJoystick_o *__this,MethodInfo *method)

{
  (__this->fields).super.minimumVert = -75.0;
  (__this->fields).super.maximumVert = 65.0;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


