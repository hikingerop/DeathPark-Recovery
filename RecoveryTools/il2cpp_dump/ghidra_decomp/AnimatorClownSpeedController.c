// Ghidra 11.4.2 decompilation of IL2CPP class AnimatorClownSpeedController from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== AnimatorClownSpeedController$$Start  @ VA 0xE11ED4 (file offset 0xE0DED4)
// il2cpp signature: void AnimatorClownSpeedController__Start (AnimatorClownSpeedController_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AnimatorClownSpeedController__Start(AnimatorClownSpeedController_o *__this,MethodInfo *method)

{
  Enemy_o *pEStack_28;
  
  if ((bRam0000000002059fd1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<Animator>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Enemy>__);
    bRam0000000002059fd1 = 1;
  }
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
  (__this->fields)._enemy = pEStack_28;
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
  (__this->fields)._animator = (UnityEngine_Animator_o *)pEStack_28;
  return;
}



// ===== AnimatorClownSpeedController$$Update  @ VA 0xE11F60 (file offset 0xE0DF60)
// il2cpp signature: void AnimatorClownSpeedController__Update (AnimatorClownSpeedController_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AnimatorClownSpeedController__Update(AnimatorClownSpeedController_o *__this,MethodInfo *method)

{
  UnityEngine_Animator_o *pUVar1;
  Enemy_o *pEVar2;
  float fVar3;
  float fVar4;
  
  pEVar2 = (__this->fields)._enemy;
  if (pEVar2 != (Enemy_o *)0x0) {
    pUVar1 = (__this->fields)._animator;
    (__this->fields).horizontalSpeed = (pEVar2->fields).horizontalSpeed;
    if (pUVar1 != (UnityEngine_Animator_o *)0x0) {
      UnityEngine_Animator__set_speed(pUVar1,1.0,(MethodInfo *)0x0);
      fVar3 = (__this->fields).horizontalSpeed;
      if ((fVar3 < 0.3) || (2.0 < fVar3)) {
        return;
      }
      pUVar1 = (__this->fields)._animator;
      if (pUVar1 != (UnityEngine_Animator_o *)0x0) {
        fVar4 = (__this->fields).animatorSpeedMin;
        UnityEngine_Animator__set_speed
                  (pUVar1,fVar4 + ((__this->fields).deltaAnimatorMax * (fVar3 - fVar4)) /
                                  (__this->fields).deltaSpeedMax,(MethodInfo *)0x0);
        pUVar1 = (__this->fields)._animator;
        if (pUVar1 != (UnityEngine_Animator_o *)0x0) {
          fVar3 = UnityEngine_Animator__get_speed(pUVar1,(MethodInfo *)0x0);
          (__this->fields).animatorSpeed = fVar3;
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== AnimatorClownSpeedController$$.ctor  @ VA 0xE11FF4 (file offset 0xE0DFF4)
// il2cpp signature: void AnimatorClownSpeedController___ctor (AnimatorClownSpeedController_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AnimatorClownSpeedController___ctor(AnimatorClownSpeedController_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


