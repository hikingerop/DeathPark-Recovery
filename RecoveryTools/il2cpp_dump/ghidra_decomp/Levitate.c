// Ghidra 11.4.2 decompilation of IL2CPP class Levitate from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Levitate$$Start  @ VA 0xE5D7E0 (file offset 0xE597E0)
// il2cpp signature: void Levitate__Start (Levitate_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Levitate__Start(Levitate_o *__this,MethodInfo *method)

{
  UnityEngine_Transform_o *__this_00;
  UnityEngine_Vector3_o UVar1;
  
  __this_00 = UnityEngine_Component__get_transform
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 != (UnityEngine_Transform_o *)0x0) {
    UVar1 = UnityEngine_Transform__get_position(__this_00,(MethodInfo *)0x0);
    (__this->fields).posOffset.fields.x = UVar1.fields.x;
    (__this->fields).posOffset.fields.y = UVar1.fields.y;
    (__this->fields).posOffset.fields.z = UVar1.fields.z;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Levitate$$Update  @ VA 0xE5D810 (file offset 0xE59810)
// il2cpp signature: void Levitate__Update (Levitate_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Levitate__Update(Levitate_o *__this,MethodInfo *method)

{
  undefined1 auVar1 [12];
  UnityEngine_Transform_o *pUVar2;
  float fVar3;
  float fVar4;
  
  pUVar2 = UnityEngine_Component__get_transform((UnityEngine_Component_o *)__this,(MethodInfo *)0x0)
  ;
  fVar3 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
  if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
    auVar1._4_8_ = 0;
    auVar1._0_4_ = fVar3 * (__this->fields).degreesPerSecond;
    UnityEngine_Transform__Rotate
              (pUVar2,(UnityEngine_Vector3_o)(auVar1 << 0x20),0,(MethodInfo *)0x0);
    fVar3 = (__this->fields).posOffset.fields.y;
    (__this->fields).tempPos.fields.x = (__this->fields).posOffset.fields.x;
    (__this->fields).tempPos.fields.y = fVar3;
    fVar4 = (__this->fields).tempPos.fields.y;
    (__this->fields).tempPos.fields.z = (__this->fields).posOffset.fields.z;
    fVar3 = UnityEngine_Time__get_fixedTime((MethodInfo *)0x0);
    fVar3 = (float)func_0x01d1c680(fVar3 * 3.1415927 * (__this->fields).frequency);
    (__this->fields).tempPos.fields.y = fVar4 + (__this->fields).amplitude * fVar3;
    pUVar2 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
      UnityEngine_Transform__set_position
                (pUVar2,(UnityEngine_Vector3_o)(__this->fields).tempPos.fields,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Levitate$$.ctor  @ VA 0xE5D8CC (file offset 0xE598CC)
// il2cpp signature: void Levitate___ctor (Levitate_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Levitate___ctor(Levitate_o *__this,MethodInfo *method)

{
  (__this->fields).degreesPerSecond = 20.0;
  (__this->fields).amplitude = 0.06;
  (__this->fields).frequency = 0.2;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


