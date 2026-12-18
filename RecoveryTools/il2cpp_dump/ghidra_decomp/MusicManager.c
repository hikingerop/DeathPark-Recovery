// Ghidra 11.4.2 decompilation of IL2CPP class MusicManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== MusicManager$$Play  @ VA 0xE6015C (file offset 0xE5C15C)
// il2cpp signature: void MusicManager__Play (MusicManager_o* __this, System_String_o* name, bool ignoreListenerPause, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicManager__Play(MusicManager_o *__this,System_String_o *name,bool ignoreListenerPause,
                       MethodInfo *method)

{
  undefined8 uVar1;
  bool bVar2;
  MusicManager___c__DisplayClass7_0_o *__this_00;
  System_Func_TSource__bool__o *predicate;
  System_String_o *message;
  UnityEngine_AudioSource_o *__this_01;
  MethodInfo *method_00;
  Sound_array *source;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  Sound_o *pSStack_48;
  
  if ((bRam000000000205a3ce & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48,name,ignoreListenerPause);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_FirstOrDefault<Sound>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7c68);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_MusicManager_<>c__DisplayClass7_0_<Play>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&MusicManager_<>c__DisplayClass7_0_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_349);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_9657);
    bRam000000000205a3ce = 1;
  }
  __this_00 = (MusicManager___c__DisplayClass7_0_o *)
              il2cpp_codegen_object_new(_MusicManager_<>c__DisplayClass7_0_TypeInfo);
  MusicManager_<>c__DisplayClass7_0___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = _DAT_01ed7c68;
  if (__this_00 != (MusicManager___c__DisplayClass7_0_o *)0x0) {
    source = (__this->fields).tracks;
    (__this_00->fields).name = name;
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
                          (_StringLiteral_9657,(__this_00->fields).name,_StringLiteral_349,
                           (MethodInfo *)0x0);
      if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edce48);
      }
      UnityEngine_Debug__Log((Il2CppObject *)message,(MethodInfo *)0x0);
    }
    else {
      MusicManager__FillAudioSourceByTrack
                ((MusicManager_o *)(ulong)bVar2,(__this->fields)._audioSource,pSStack_48,method_00);
      if ((pSStack_48 == (Sound_o *)0x0) ||
         (__this_01 = (__this->fields)._audioSource, __this_01 == (UnityEngine_AudioSource_o *)0x0))
      goto LAB_00e6031c;
      UnityEngine_AudioSource__PlayDelayed
                (__this_01,(pSStack_48->fields).preDelayTime,(MethodInfo *)0x0);
    }
    return;
  }
LAB_00e6031c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MusicManager$$StopPlaying  @ VA 0xE6A8E4 (file offset 0xE668E4)
// il2cpp signature: void MusicManager__StopPlaying (MusicManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicManager__StopPlaying(MusicManager_o *__this,MethodInfo *method)

{
  UnityEngine_AudioSource_o *__this_00;
  
  __this_00 = (__this->fields)._audioSource;
  if (__this_00 != (UnityEngine_AudioSource_o *)0x0) {
    UnityEngine_AudioSource__Stop(__this_00,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MusicManager$$Start  @ VA 0xE6D074 (file offset 0xE69074)
// il2cpp signature: void MusicManager__Start (MusicManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicManager__Start(MusicManager_o *__this,MethodInfo *method)

{
  int iVar1;
  long lVar2;
  bool bVar3;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_AudioSource_o *pUVar4;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar5;
  UnityEngine_Object_o *pUStack_28;
  
  if ((bRam000000000205a3cd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<AudioSource>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a3cd = 1;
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



// ===== MusicManager$$FillAudioSourceByTrack  @ VA 0xE6D140 (file offset 0xE69140)
// il2cpp signature: void MusicManager__FillAudioSourceByTrack (MusicManager_o* __this, UnityEngine_AudioSource_o* audioSource, Sound_o* track, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicManager__FillAudioSourceByTrack
               (MusicManager_o *__this,UnityEngine_AudioSource_o *audioSource,Sound_o *track,
               MethodInfo *method)

{
  bool bVar1;
  int32_t iVar2;
  UnityEngine_Object_o *x;
  
  if ((bRam000000000205a3d4 & 1) == 0) {
    __this = (MusicManager_o *)il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a3d4 = 1;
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
    __this = (MusicManager_o *)(track->fields).VolumeRolloff;
    if (__this != (MusicManager_o *)0x0) {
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



// ===== MusicManager$$PlayNextTrack  @ VA 0xE6D28C (file offset 0xE6928C)
// il2cpp signature: void MusicManager__PlayNextTrack (MusicManager_o* __this, System_String_o* name, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicManager__PlayNextTrack(MusicManager_o *__this,System_String_o *name,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  (__this->fields)._nextTrack = name;
  if ((__this->fields)._waitLoopStop != false) {
    return;
  }
  routine = MusicManager__PlayAfterCurrentStop(__this,(MethodInfo *)name);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== MusicManager$$PlayAfterCurrentStop  @ VA 0xE6D2BC (file offset 0xE692BC)
// il2cpp signature: System_Collections_IEnumerator_o* MusicManager__PlayAfterCurrentStop (MusicManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
MusicManager__PlayAfterCurrentStop(MusicManager_o *__this,MethodInfo *method)

{
  MusicManager__PlayAfterCurrentStop_d__9_o *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a3cf & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&MusicManager_<PlayAfterCurrentStop>d__9_TypeInfo);
    bRam000000000205a3cf = 1;
    method = extraout_x1;
  }
  __this_00 = (MusicManager__PlayAfterCurrentStop_d__9_o *)
              il2cpp_codegen_object_new(_MusicManager_<PlayAfterCurrentStop>d__9_TypeInfo,method);
  MusicManager_<PlayAfterCurrentStop>d__9___ctor(__this_00,0,(MethodInfo *)0x0);
  if (__this_00 != (MusicManager__PlayAfterCurrentStop_d__9_o *)0x0) {
    (__this_00->fields).__4__this = __this;
    return (System_Collections_IEnumerator_o *)__this_00;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MusicManager$$PlayPauseMenu  @ VA 0xE6D324 (file offset 0xE69324)
// il2cpp signature: void MusicManager__PlayPauseMenu (MusicManager_o* __this, System_String_o* name, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicManager__PlayPauseMenu(MusicManager_o *__this,System_String_o *name,MethodInfo *method)

{
  undefined8 uVar1;
  bool bVar2;
  MusicManager___c__DisplayClass11_0_o *__this_00;
  System_Func_TSource__bool__o *predicate;
  System_String_o *message;
  UnityEngine_GameObject_o *__this_01;
  MusicManager_o *__this_02;
  UnityEngine_AudioSource_o *pUVar3;
  MethodInfo *method_00;
  Sound_array *source;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar4;
  Sound_o *pSStack_48;
  
  if ((bRam000000000205a3d0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_FirstOrDefault<Sound>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7c68);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_MusicManager_<>c__DisplayClass11_0_<PlayPauseMenu>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&MusicManager_<>c__DisplayClass11_0_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_349);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_9657);
    bRam000000000205a3d0 = 1;
  }
  __this_00 = (MusicManager___c__DisplayClass11_0_o *)
              il2cpp_codegen_object_new(_MusicManager_<>c__DisplayClass11_0_TypeInfo);
  MusicManager_<>c__DisplayClass11_0___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = _DAT_01ed7c68;
  if (__this_00 != (MusicManager___c__DisplayClass11_0_o *)0x0) {
    source = (__this->fields).tracks;
    (__this_00->fields).name = name;
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(uVar1);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    method_00 = _Method_System_Linq_Enumerable_FirstOrDefault<Sound>__;
    UVar4 = System_Linq_Enumerable__FirstOrDefault<__Il2CppFullySharedGenericType>
                      ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                       (MethodInfo_F1B3C8 *)&stack0xffffffffffffffb8);
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,UVar4.monitor);
    }
    bVar2 = UnityEngine_Object__op_Equality
                      ((UnityEngine_Object_o *)pSStack_48,(UnityEngine_Object_o *)0x0,
                       (MethodInfo *)0x0);
    if (bVar2) {
      message = System_String__Concat
                          (_StringLiteral_9657,(__this_00->fields).name,_StringLiteral_349,
                           (MethodInfo *)0x0);
      if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edce48);
      }
      UnityEngine_Debug__Log((Il2CppObject *)message,(MethodInfo *)0x0);
      return;
    }
    __this_01 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_01 != (UnityEngine_GameObject_o *)0x0) {
      __this_02 = (MusicManager_o *)
                  UnityEngine_GameObject__AddComponent<object>
                            (__this_01,_Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
      (__this->fields)._audioSourcePause = (UnityEngine_AudioSource_o *)__this_02;
      MusicManager__FillAudioSourceByTrack
                (__this_02,(UnityEngine_AudioSource_o *)__this_02,pSStack_48,method_00);
      pUVar3 = (__this->fields)._audioSourcePause;
      if (pUVar3 != (UnityEngine_AudioSource_o *)0x0) {
        UnityEngine_AudioSource__set_ignoreListenerPause(pUVar3,true,(MethodInfo *)0x0);
        UnityEngine_AudioListener__set_pause(true,(MethodInfo *)0x0);
        if ((pSStack_48 != (Sound_o *)0x0) &&
           (pUVar3 = (__this->fields)._audioSourcePause, pUVar3 != (UnityEngine_AudioSource_o *)0x0)
           ) {
          UnityEngine_AudioSource__PlayDelayed
                    (pUVar3,(pSStack_48->fields).preDelayTime,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== MusicManager$$StopPauseMenu  @ VA 0xE6D538 (file offset 0xE69538)
// il2cpp signature: void MusicManager__StopPauseMenu (MusicManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicManager__StopPauseMenu(MusicManager_o *__this,MethodInfo *method)

{
  UnityEngine_Object_o *obj;
  
  if ((bRam000000000205a3d1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a3d1 = 1;
  }
  UnityEngine_AudioListener__set_pause(false,(MethodInfo *)0x0);
  obj = (UnityEngine_Object_o *)(__this->fields)._audioSourcePause;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Object__Destroy(obj,(MethodInfo *)0x0);
  return;
}



// ===== MusicManager$$TurnOnMusic  @ VA 0xE6D5A0 (file offset 0xE695A0)
// il2cpp signature: void MusicManager__TurnOnMusic (MusicManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicManager__TurnOnMusic(MusicManager_o *__this,MethodInfo *method)

{
  UnityEngine_Audio_AudioMixer_o *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a3d2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6646);
    bRam000000000205a3d2 = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields).audioMixer;
  if (__this_00 != (UnityEngine_Audio_AudioMixer_o *)0x0) {
    UnityEngine_Audio_AudioMixer__SetFloat(__this_00,_StringLiteral_6646,-2.0,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,method);
}



// ===== MusicManager$$TurnOffMusic  @ VA 0xE6D5F8 (file offset 0xE695F8)
// il2cpp signature: void MusicManager__TurnOffMusic (MusicManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicManager__TurnOffMusic(MusicManager_o *__this,MethodInfo *method)

{
  UnityEngine_Audio_AudioMixer_o *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a3d3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6646);
    bRam000000000205a3d3 = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields).audioMixer;
  if (__this_00 != (UnityEngine_Audio_AudioMixer_o *)0x0) {
    UnityEngine_Audio_AudioMixer__SetFloat(__this_00,_StringLiteral_6646,-80.0,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,method);
}



// ===== MusicManager$$.ctor  @ VA 0xE6D654 (file offset 0xE69654)
// il2cpp signature: void MusicManager___ctor (MusicManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicManager___ctor(MusicManager_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== MusicManager.<>c__DisplayClass11_0$$.ctor  @ VA 0xE6D74C (file offset 0xE6974C)
// il2cpp signature: void MusicManager___c__DisplayClass11_0___ctor (MusicManager___c__DisplayClass11_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicManager_<>c__DisplayClass11_0___ctor
               (MusicManager___c__DisplayClass11_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== MusicManager.<>c__DisplayClass11_0$$<PlayPauseMenu>b__0  @ VA 0xE6D754 (file offset 0xE69754)
// il2cpp signature: bool MusicManager___c__DisplayClass11_0___PlayPauseMenu_b__0 (MusicManager___c__DisplayClass11_0_o* __this, Sound_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MusicManager_<>c__DisplayClass11_0__<PlayPauseMenu>b__0
               (MusicManager___c__DisplayClass11_0_o *__this,Sound_o *x,MethodInfo *method)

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



// ===== MusicManager.<>c__DisplayClass7_0$$.ctor  @ VA 0xE6D780 (file offset 0xE69780)
// il2cpp signature: void MusicManager___c__DisplayClass7_0___ctor (MusicManager___c__DisplayClass7_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicManager_<>c__DisplayClass7_0___ctor
               (MusicManager___c__DisplayClass7_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== MusicManager.<>c__DisplayClass7_0$$<Play>b__0  @ VA 0xE6D788 (file offset 0xE69788)
// il2cpp signature: bool MusicManager___c__DisplayClass7_0___Play_b__0 (MusicManager___c__DisplayClass7_0_o* __this, Sound_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MusicManager_<>c__DisplayClass7_0__<Play>b__0
               (MusicManager___c__DisplayClass7_0_o *__this,Sound_o *x,MethodInfo *method)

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



// ===== MusicManager.<PlayAfterCurrentStop>d__9$$.ctor  @ VA 0xE6D7B4 (file offset 0xE697B4)
// il2cpp signature: void MusicManager__PlayAfterCurrentStop_d__9___ctor (MusicManager__PlayAfterCurrentStop_d__9_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicManager_<PlayAfterCurrentStop>d__9___ctor
               (MusicManager__PlayAfterCurrentStop_d__9_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== MusicManager.<PlayAfterCurrentStop>d__9$$System.IDisposable.Dispose  @ VA 0xE6D7DC (file offset 0xE697DC)
// il2cpp signature: void MusicManager__PlayAfterCurrentStop_d__9__System_IDisposable_Dispose (MusicManager__PlayAfterCurrentStop_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicManager_<PlayAfterCurrentStop>d__9__System_IDisposable_Dispose
               (MusicManager__PlayAfterCurrentStop_d__9_o *__this,MethodInfo *method)

{
  return;
}



// ===== MusicManager.<PlayAfterCurrentStop>d__9$$MoveNext  @ VA 0xE6D7E0 (file offset 0xE697E0)
// il2cpp signature: bool MusicManager__PlayAfterCurrentStop_d__9__MoveNext (MusicManager__PlayAfterCurrentStop_d__9_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool MusicManager_<PlayAfterCurrentStop>d__9__MoveNext
               (MusicManager__PlayAfterCurrentStop_d__9_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  UnityEngine_AudioSource_o *__this_00;
  MusicManager_o *__this_01;
  UnityEngine_AudioSource_o *pUStack_18;
  
  if ((bRam000000000205a3de & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<AudioSource>__);
    bRam000000000205a3de = 1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_01 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    if (__this_01 == (MusicManager_o *)0x0) goto LAB_00e6d8c8;
    (__this_01->fields)._waitLoopStop = true;
    UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
              ((UnityEngine_Component_o *)__this_01,(MethodInfo_F0B840 *)&stack0xffffffffffffffe8);
    (__this->fields)._source_5__2 = pUStack_18;
    if (pUStack_18 == (UnityEngine_AudioSource_o *)0x0) goto LAB_00e6d8c8;
    UnityEngine_AudioSource__set_loop(pUStack_18,false,(MethodInfo *)0x0);
  }
  __this_00 = (__this->fields)._source_5__2;
  if (__this_00 == (UnityEngine_AudioSource_o *)0x0) {
LAB_00e6d8c8:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  bVar2 = UnityEngine_AudioSource__get_isPlaying(__this_00,(MethodInfo *)0x0);
  if (bVar2) {
    bVar2 = true;
    (__this->fields).__2__current = (Il2CppObject *)0x0;
    (__this->fields).__1__state = 1;
  }
  else {
    if (__this_01 == (MusicManager_o *)0x0) goto LAB_00e6d8c8;
    MusicManager__Play(__this_01,(__this_01->fields)._nextTrack,false,(MethodInfo *)0x0);
    bVar2 = false;
    (__this_01->fields)._waitLoopStop = false;
  }
  return bVar2;
}



// ===== MusicManager.<PlayAfterCurrentStop>d__9$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE6D8CC (file offset 0xE698CC)
// il2cpp signature: Il2CppObject* MusicManager__PlayAfterCurrentStop_d__9__System_Collections_Generic_IEnumerator_System_Object__get_Current (MusicManager__PlayAfterCurrentStop_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MusicManager_<PlayAfterCurrentStop>d__9__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (MusicManager__PlayAfterCurrentStop_d__9_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== MusicManager.<PlayAfterCurrentStop>d__9$$System.Collections.IEnumerator.Reset  @ VA 0xE6D8D4 (file offset 0xE698D4)
// il2cpp signature: void MusicManager__PlayAfterCurrentStop_d__9__System_Collections_IEnumerator_Reset (MusicManager__PlayAfterCurrentStop_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void MusicManager_<PlayAfterCurrentStop>d__9__System_Collections_IEnumerator_Reset
               (MusicManager__PlayAfterCurrentStop_d__9_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_MusicManager_<PlayAfterCurrentStop>d__9_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== MusicManager.<PlayAfterCurrentStop>d__9$$System.Collections.IEnumerator.get_Current  @ VA 0xE6D90C (file offset 0xE6990C)
// il2cpp signature: Il2CppObject* MusicManager__PlayAfterCurrentStop_d__9__System_Collections_IEnumerator_get_Current (MusicManager__PlayAfterCurrentStop_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
MusicManager_<PlayAfterCurrentStop>d__9__System_Collections_IEnumerator_get_Current
          (MusicManager__PlayAfterCurrentStop_d__9_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


