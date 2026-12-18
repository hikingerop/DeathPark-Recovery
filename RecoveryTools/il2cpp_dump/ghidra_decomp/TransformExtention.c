// Ghidra 11.4.2 decompilation of IL2CPP class TransformExtention from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== TransformExtention$$SetEulerAngles  @ VA 0xE47CF8 (file offset 0xE43CF8)
// il2cpp signature: void TransformExtention__SetEulerAngles (UnityEngine_Transform_o* transform, float x, float y, float z, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TransformExtention__SetEulerAngles
               (UnityEngine_Transform_o *transform,float x,float y,float z,MethodInfo *method)

{
  UnityEngine_Vector3_o value;
  
  if (transform != (UnityEngine_Transform_o *)0x0) {
    value.fields.y = y;
    value.fields.x = x;
    value.fields.z = z;
    UnityEngine_Transform__set_eulerAngles(transform,value,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TransformExtention$$SetY  @ VA 0xE47D0C (file offset 0xE43D0C)
// il2cpp signature: void TransformExtention__SetY (UnityEngine_Transform_o* transform, float y, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TransformExtention__SetY(UnityEngine_Transform_o *transform,float y,MethodInfo *method)

{
  UnityEngine_Vector3_o UVar1;
  UnityEngine_Vector3_o value;
  
  if (transform != (UnityEngine_Transform_o *)0x0) {
    UVar1 = UnityEngine_Transform__get_position(transform,(MethodInfo *)0x0);
    value.fields.x = UVar1.fields.x;
    UVar1 = UnityEngine_Transform__get_position(transform,(MethodInfo *)0x0);
    value.fields.z = UVar1.fields.z;
    value.fields.y = y;
    UnityEngine_Transform__set_position(transform,value,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


