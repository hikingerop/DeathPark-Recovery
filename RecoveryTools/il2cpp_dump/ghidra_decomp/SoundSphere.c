// Ghidra 11.4.2 decompilation of IL2CPP class SoundSphere from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== SoundSphere$$Start  @ VA 0xE891E4 (file offset 0xE851E4)
// il2cpp signature: void SoundSphere__Start (SoundSphere_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundSphere__Start(SoundSphere_o *__this,MethodInfo *method)

{
  UnityEngine_SphereCollider_o *pUStack_28;
  
  if ((bRam000000000205a50c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<SphereCollider>__);
    bRam000000000205a50c = 1;
  }
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
  (__this->fields)._sphere = pUStack_28;
  return;
}



// ===== SoundSphere$$Update  @ VA 0xE89244 (file offset 0xE85244)
// il2cpp signature: void SoundSphere__Update (SoundSphere_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundSphere__Update(SoundSphere_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_AudioSource_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  Player_o *pPVar2;
  
  __this_00 = (__this->fields).footsteps;
  if (__this_00 != (UnityEngine_AudioSource_o *)0x0) {
    bVar1 = UnityEngine_AudioSource__get_isPlaying(__this_00,(MethodInfo *)0x0);
    if ((bVar1) && ((__this->fields)._isBusy == false)) {
      pPVar2 = (__this->fields).playerScript;
      if (pPVar2 == (Player_o *)0x0) goto LAB_00e8929c;
      if ((pPVar2->fields)._IsSitting_k__BackingField == false) {
        routine = SoundSphere__CreateSoundSphere(__this,method_00);
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
        return;
      }
    }
    return;
  }
LAB_00e8929c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SoundSphere$$CreateSoundSphere  @ VA 0xE892A0 (file offset 0xE852A0)
// il2cpp signature: System_Collections_IEnumerator_o* SoundSphere__CreateSoundSphere (SoundSphere_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
SoundSphere__CreateSoundSphere(SoundSphere_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a50d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SoundSphere_<CreateSoundSphere>d__9_TypeInfo);
    bRam000000000205a50d = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_SoundSphere_<CreateSoundSphere>d__9_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== SoundSphere$$OnDisable  @ VA 0xE89300 (file offset 0xE85300)
// il2cpp signature: void SoundSphere__OnDisable (SoundSphere_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundSphere__OnDisable(SoundSphere_o *__this,MethodInfo *method)

{
  (__this->fields)._isBusy = false;
  return;
}



// ===== SoundSphere.<CreateSoundSphere>d__9$$.ctor  @ VA 0xE89308 (file offset 0xE85308)
// il2cpp signature: void SoundSphere__CreateSoundSphere_d__9___ctor (SoundSphere__CreateSoundSphere_d__9_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundSphere_<CreateSoundSphere>d__9___ctor
               (SoundSphere__CreateSoundSphere_d__9_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== SoundSphere$$.ctor  @ VA 0xE89330 (file offset 0xE85330)
// il2cpp signature: void SoundSphere___ctor (SoundSphere_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundSphere___ctor(SoundSphere_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== SoundSphere.<CreateSoundSphere>d__9$$System.IDisposable.Dispose  @ VA 0xE89338 (file offset 0xE85338)
// il2cpp signature: void SoundSphere__CreateSoundSphere_d__9__System_IDisposable_Dispose (SoundSphere__CreateSoundSphere_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundSphere_<CreateSoundSphere>d__9__System_IDisposable_Dispose
               (SoundSphere__CreateSoundSphere_d__9_o *__this,MethodInfo *method)

{
  return;
}



// ===== SoundSphere.<CreateSoundSphere>d__9$$MoveNext  @ VA 0xE8933C (file offset 0xE8533C)
// il2cpp signature: bool SoundSphere__CreateSoundSphere_d__9__MoveNext (SoundSphere__CreateSoundSphere_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SoundSphere_<CreateSoundSphere>d__9__MoveNext
               (SoundSphere__CreateSoundSphere_d__9_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_SphereCollider_o *pUVar2;
  Footsteps_o *pFVar3;
  SoundSphere_o *pSVar4;
  float fVar5;
  float fVar6;
  float fVar7;
  float fVar8;
  float fVar9;
  
  iVar1 = (__this->fields).__1__state;
  pSVar4 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (pSVar4 == (SoundSphere_o *)0x0) goto LAB_00e89484;
    pUVar2 = (pSVar4->fields)._sphere;
    (pSVar4->fields)._isBusy = true;
    (__this->fields)._elapsed_5__2 = 0.0;
    (__this->fields)._speed_5__3 = 0.3;
    if (pUVar2 == (UnityEngine_SphereCollider_o *)0x0) goto LAB_00e89484;
    UnityEngine_SphereCollider__set_radius(pUVar2,0.0,(MethodInfo *)0x0);
    pFVar3 = (pSVar4->fields).player;
    if (pFVar3 == (Footsteps_o *)0x0) goto LAB_00e89484;
    fVar7 = (pFVar3->fields).level;
    fVar5 = PerkHelper__GetSpeedСoeff((MethodInfo *)0x0);
    (__this->fields)._curLevel_5__4 = fVar7 / fVar5 + 0.25;
  }
  fVar5 = (__this->fields)._elapsed_5__2;
  fVar7 = (__this->fields)._speed_5__3;
  if (fVar7 <= fVar5) {
    if ((pSVar4 != (SoundSphere_o *)0x0) &&
       (pUVar2 = (pSVar4->fields)._sphere, pUVar2 != (UnityEngine_SphereCollider_o *)0x0)) {
      UnityEngine_SphereCollider__set_radius(pUVar2,0.0,(MethodInfo *)0x0);
      (pSVar4->fields)._isBusy = false;
      return false;
    }
  }
  else if (pSVar4 != (SoundSphere_o *)0x0) {
    pUVar2 = (pSVar4->fields)._sphere;
    fVar9 = (pSVar4->fields).sphereRadius;
    fVar8 = (__this->fields)._curLevel_5__4;
    fVar6 = PerkHelper__GetHeadphonesСoeff((MethodInfo *)0x0);
    if (pUVar2 != (UnityEngine_SphereCollider_o *)0x0) {
      fVar8 = (float)func_0x01d1c690(fVar8,0x40400000);
      UnityEngine_SphereCollider__set_radius
                (pUVar2,fVar6 * ((fVar5 * fVar9 * fVar8) / fVar7),(MethodInfo *)0x0);
      fVar7 = (__this->fields)._elapsed_5__2;
      fVar5 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 1;
      (__this->fields)._elapsed_5__2 = fVar7 + fVar5;
      return true;
    }
  }
LAB_00e89484:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SoundSphere.<CreateSoundSphere>d__9$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE89488 (file offset 0xE85488)
// il2cpp signature: Il2CppObject* SoundSphere__CreateSoundSphere_d__9__System_Collections_Generic_IEnumerator_System_Object__get_Current (SoundSphere__CreateSoundSphere_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
SoundSphere_<CreateSoundSphere>d__9__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (SoundSphere__CreateSoundSphere_d__9_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== SoundSphere.<CreateSoundSphere>d__9$$System.Collections.IEnumerator.Reset  @ VA 0xE89490 (file offset 0xE85490)
// il2cpp signature: void SoundSphere__CreateSoundSphere_d__9__System_Collections_IEnumerator_Reset (SoundSphere__CreateSoundSphere_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundSphere_<CreateSoundSphere>d__9__System_Collections_IEnumerator_Reset
               (SoundSphere__CreateSoundSphere_d__9_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_SoundSphere_<CreateSoundSphere>d__9_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== SoundSphere.<CreateSoundSphere>d__9$$System.Collections.IEnumerator.get_Current  @ VA 0xE894C8 (file offset 0xE854C8)
// il2cpp signature: Il2CppObject* SoundSphere__CreateSoundSphere_d__9__System_Collections_IEnumerator_get_Current (SoundSphere__CreateSoundSphere_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
SoundSphere_<CreateSoundSphere>d__9__System_Collections_IEnumerator_get_Current
          (SoundSphere__CreateSoundSphere_d__9_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


