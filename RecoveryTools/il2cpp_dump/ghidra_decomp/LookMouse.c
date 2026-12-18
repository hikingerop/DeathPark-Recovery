// Ghidra 11.4.2 decompilation of IL2CPP class LookMouse from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== LookMouse$$GetDeltaRotation  @ VA 0xE5706C (file offset 0xE5306C)
// il2cpp signature: UnityEngine_Vector2_o LookMouse__GetDeltaRotation (LookMouse_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Vector2_o LookMouse__GetDeltaRotation(LookMouse_o *__this,MethodInfo *method)

{
  float fVar1;
  UnityEngine_Vector2_o UVar2;
  
  if ((bRam000000000205a2ee & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6610);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6609);
    bRam000000000205a2ee = 1;
  }
  UVar2.fields.x = UnityEngine_Input__GetAxis(_StringLiteral_6609,(MethodInfo *)0x0);
  fVar1 = UnityEngine_Input__GetAxis(_StringLiteral_6610,(MethodInfo *)0x0);
  UVar2.fields.y = fVar1;
  return (UnityEngine_Vector2_o)UVar2.fields;
}



// ===== LookMouse$$.ctor  @ VA 0xE570E8 (file offset 0xE530E8)
// il2cpp signature: void LookMouse___ctor (LookMouse_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void LookMouse___ctor(LookMouse_o *__this,MethodInfo *method)

{
  (__this->fields).super.minimumVert = -75.0;
  (__this->fields).super.maximumVert = 65.0;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


