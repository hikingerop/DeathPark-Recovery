// Ghidra 11.4.2 decompilation of IL2CPP class CopyTransform from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== CopyTransform$$Update  @ VA 0xE15264 (file offset 0xE11264)
// il2cpp signature: void CopyTransform__Update (CopyTransform_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CopyTransform__Update(CopyTransform_o *__this,MethodInfo *method)

{
  UnityEngine_Transform_o *pUVar1;
  UnityEngine_Transform_o *pUVar2;
  UnityEngine_Vector3_o UVar3;
  
  pUVar1 = UnityEngine_Component__get_transform((UnityEngine_Component_o *)__this,(MethodInfo *)0x0)
  ;
  pUVar2 = (__this->fields).copy;
  if ((pUVar2 != (UnityEngine_Transform_o *)0x0) &&
     (UVar3 = UnityEngine_Transform__get_localEulerAngles(pUVar2,(MethodInfo *)0x0),
     pUVar1 != (UnityEngine_Transform_o *)0x0)) {
    UnityEngine_Transform__set_localEulerAngles(pUVar1,UVar3,(MethodInfo *)0x0);
    pUVar1 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    pUVar2 = (__this->fields).copy;
    if ((pUVar2 != (UnityEngine_Transform_o *)0x0) &&
       (UVar3 = UnityEngine_Transform__get_localPosition(pUVar2,(MethodInfo *)0x0),
       pUVar1 != (UnityEngine_Transform_o *)0x0)) {
      UnityEngine_Transform__set_localPosition(pUVar1,UVar3,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== CopyTransform$$.ctor  @ VA 0xE152E0 (file offset 0xE112E0)
// il2cpp signature: void CopyTransform___ctor (CopyTransform_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void CopyTransform___ctor(CopyTransform_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


