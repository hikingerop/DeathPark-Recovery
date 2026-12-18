// Ghidra 11.4.2 decompilation of IL2CPP class SoundManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== SoundManager$$Start  @ VA 0xE74DBC (file offset 0xE70DBC)
// il2cpp signature: void SoundManager__Start (SoundManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundManager__Start(SoundManager_o *__this,MethodInfo *method)

{
  int iVar1;
  long lVar2;
  bool bVar3;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_AudioSource_o *pUVar4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar5;
  UnityEngine_Object_o *pUStack_28;
  
  if ((bRam000000000205a42a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<AudioSource>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a42a = 1;
  }
  UVar5 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  lVar2 = _DAT_01edfdb0;
  iVar1 = *(int *)(_DAT_01edfdb0 + 0xe4);
  (__this->fields)._audioSource = (UnityEngine_AudioSource_o *)pUStack_28;
  if (iVar1 == 0) {
    il2cpp_codegen_runtime_class_init(lVar2,UVar5.monitor);
  }
  bVar3 = UnityEngine_Object__op_Equality(pUStack_28,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar3) {
    __this_00 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 == (UnityEngine_GameObject_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    pUVar4 = (UnityEngine_AudioSource_o *)
             UnityEngine_GameObject__AddComponent<object>
                       (__this_00,_Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
    (__this->fields)._audioSource = pUVar4;
  }
  return;
}



// ===== SoundManager$$Play  @ VA 0xE74E88 (file offset 0xE70E88)
// il2cpp signature: void SoundManager__Play (SoundManager_o* __this, System_String_o* name, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundManager__Play(SoundManager_o *__this,System_String_o *name,MethodInfo *method)

{
  undefined8 uVar1;
  bool bVar2;
  Il2CppObject *__this_00;
  System_Func_TSource__bool__o *predicate;
  System_String_o *message;
  UnityEngine_AudioSource_o *__this_01;
  MethodInfo *method_00;
  Sound_array *source;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  Sound_o *pSStack_48;
  
  if ((bRam000000000205a42b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_FirstOrDefault<Sound>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7c68);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_SoundManager_<>c__DisplayClass4_0_<Play>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&SoundManager_<>c__DisplayClass4_0_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_349);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_9657);
    bRam000000000205a42b = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_SoundManager_<>c__DisplayClass4_0_TypeInfo)
  ;
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = _DAT_01ed7c68;
  if (__this_00 != (Il2CppObject *)0x0) {
    source = (__this->fields).tracks;
    __this_00[1].klass = (Il2CppClass *)name;
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(uVar1);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    method_00 = _Method_System_Linq_Enumerable_FirstOrDefault<Sound>__;
    UVar3 = System_Linq_Enumerable__FirstOrDefault<__Il2CppFullySharedGenericType>
                      ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                       (MethodInfo_F1B3C8 *)&stack0xffffffffffffffb8);
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,UVar3.monitor);
    }
    bVar2 = UnityEngine_Object__op_Equality
                      ((UnityEngine_Object_o *)pSStack_48,(UnityEngine_Object_o *)0x0,
                       (MethodInfo *)0x0);
    if (bVar2) {
      message = System_String__Concat
                          (_StringLiteral_9657,(System_String_o *)__this_00[1].klass,
                           _StringLiteral_349,(MethodInfo *)0x0);
      if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edce48);
      }
      UnityEngine_Debug__Log((Il2CppObject *)message,(MethodInfo *)0x0);
    }
    else {
      SoundManager__FillAudioSourceByTrack
                ((SoundManager_o *)(ulong)bVar2,(__this->fields)._audioSource,pSStack_48,method_00);
      if ((pSStack_48 == (Sound_o *)0x0) ||
         (__this_01 = (__this->fields)._audioSource, __this_01 == (UnityEngine_AudioSource_o *)0x0))
      goto LAB_00e75048;
      UnityEngine_AudioSource__PlayDelayed
                (__this_01,(pSStack_48->fields).preDelayTime,(MethodInfo *)0x0);
    }
    return;
  }
LAB_00e75048:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SoundManager.<>c__DisplayClass4_0$$.ctor  @ VA 0xE7504C (file offset 0xE7104C)
// il2cpp signature: void SoundManager___c__DisplayClass4_0___ctor (SoundManager___c__DisplayClass4_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundManager_<>c__DisplayClass4_0___ctor
               (SoundManager___c__DisplayClass4_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== SoundManager$$FillAudioSourceByTrack  @ VA 0xE75054 (file offset 0xE71054)
// il2cpp signature: void SoundManager__FillAudioSourceByTrack (SoundManager_o* __this, UnityEngine_AudioSource_o* audioSource, Sound_o* track, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundManager__FillAudioSourceByTrack
               (SoundManager_o *__this,UnityEngine_AudioSource_o *audioSource,Sound_o *track,
               MethodInfo *method)

{
  bool bVar1;
  int32_t iVar2;
  UnityEngine_Object_o *x;
  
  if ((bRam000000000205a42f & 1) == 0) {
    __this = (SoundManager_o *)il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a42f = 1;
  }
  if ((track != (Sound_o *)0x0) && (audioSource != (UnityEngine_AudioSource_o *)0x0)) {
    UnityEngine_AudioSource__set_clip(audioSource,(track->fields).clip,(MethodInfo *)0x0);
    UnityEngine_AudioSource__set_volume(audioSource,(track->fields).volume,(MethodInfo *)0x0);
    UnityEngine_AudioSource__set_pitch(audioSource,(track->fields).pitch,(MethodInfo *)0x0);
    UnityEngine_AudioSource__set_loop(audioSource,(track->fields).loop,(MethodInfo *)0x0);
    UnityEngine_AudioSource__set_spatialBlend
              (audioSource,(track->fields).spatialBlend,(MethodInfo *)0x0);
    UnityEngine_AudioSource__set_reverbZoneMix(audioSource,(track->fields).reverb,(MethodInfo *)0x0)
    ;
    UnityEngine_AudioSource__set_maxDistance
              (audioSource,(track->fields).maxDistance,(MethodInfo *)0x0);
    UnityEngine_AudioSource__set_playOnAwake(audioSource,false,(MethodInfo *)0x0);
    __this = (SoundManager_o *)(track->fields).VolumeRolloff;
    if (__this != (SoundManager_o *)0x0) {
      iVar2 = UnityEngine_AnimationCurve__get_length
                        ((UnityEngine_AnimationCurve_o *)__this,(MethodInfo *)0x0);
      if (0 < iVar2) {
        UnityEngine_AudioSource__set_rolloffMode(audioSource,2,(MethodInfo *)0x0);
        UnityEngine_AudioSource__SetCustomCurve
                  (audioSource,0,(track->fields).VolumeRolloff,(MethodInfo *)0x0);
      }
      x = (UnityEngine_Object_o *)(track->fields).output;
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      bVar1 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
      if (bVar1) {
        UnityEngine_AudioSource__set_outputAudioMixerGroup
                  (audioSource,(track->fields).output,(MethodInfo *)0x0);
        return;
      }
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== SoundManager$$StopPlaying  @ VA 0xE751A0 (file offset 0xE711A0)
// il2cpp signature: void SoundManager__StopPlaying (SoundManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundManager__StopPlaying(SoundManager_o *__this,MethodInfo *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar1;
  UnityEngine_AudioSource_o *pUStack_28;
  
  if ((bRam000000000205a42c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<AudioSource>__);
    bRam000000000205a42c = 1;
  }
  UVar1 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8
                    );
  if (pUStack_28 != (UnityEngine_AudioSource_o *)0x0) {
    UnityEngine_AudioSource__Stop(pUStack_28,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,UVar1.monitor);
}



// ===== SoundManager$$TurnOnSound  @ VA 0xE7520C (file offset 0xE7120C)
// il2cpp signature: void SoundManager__TurnOnSound (SoundManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundManager__TurnOnSound(SoundManager_o *__this,MethodInfo *method)

{
  UnityEngine_Audio_AudioMixer_o *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a42d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8326);
    bRam000000000205a42d = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields).audioMixer;
  if (__this_00 != (UnityEngine_Audio_AudioMixer_o *)0x0) {
    UnityEngine_Audio_AudioMixer__SetFloat(__this_00,_StringLiteral_8326,0.01,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,method);
}



// ===== SoundManager$$TurnOffSound  @ VA 0xE75268 (file offset 0xE71268)
// il2cpp signature: void SoundManager__TurnOffSound (SoundManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundManager__TurnOffSound(SoundManager_o *__this,MethodInfo *method)

{
  UnityEngine_Audio_AudioMixer_o *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a42e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8326);
    bRam000000000205a42e = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields).audioMixer;
  if (__this_00 != (UnityEngine_Audio_AudioMixer_o *)0x0) {
    UnityEngine_Audio_AudioMixer__SetFloat(__this_00,_StringLiteral_8326,-80.0,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,method);
}



// ===== SoundManager$$.ctor  @ VA 0xE752C4 (file offset 0xE712C4)
// il2cpp signature: void SoundManager___ctor (SoundManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SoundManager___ctor(SoundManager_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== SoundManager.<>c__DisplayClass4_0$$<Play>b__0  @ VA 0xE752CC (file offset 0xE712CC)
// il2cpp signature: bool SoundManager___c__DisplayClass4_0___Play_b__0 (SoundManager___c__DisplayClass4_0_o* __this, Sound_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SoundManager_<>c__DisplayClass4_0__<Play>b__0
               (SoundManager___c__DisplayClass4_0_o *__this,Sound_o *x,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  
  if (x != (Sound_o *)0x0) {
    a = UnityEngine_Object__get_name((UnityEngine_Object_o *)x,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,(__this->fields).name,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


