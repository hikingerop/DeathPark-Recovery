// Ghidra 11.4.2 decompilation of IL2CPP class AudioManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== AudioManager$$Play  @ VA 0xE5A524 (file offset 0xE56524)
// il2cpp signature: void AudioManager__Play (AudioManager_o* __this, System_String_o* name, UnityEngine_GameObject_o* sourceObject, bool ignoreListenerPause, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager__Play(AudioManager_o *__this,System_String_o *name,
                       UnityEngine_GameObject_o *sourceObject,bool ignoreListenerPause,
                       MethodInfo *method)

{
  UnityEngine_Object_o *x;
  bool bVar1;
  int32_t iVar2;
  Il2CppObject *__this_00;
  System_Func_TSource__bool__o *predicate;
  System_String_o *message;
  UnityEngine_Object_o *__this_01;
  UnityEngine_Object_o *x_00;
  Sound_array *source;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  UnityEngine_Object_o *pUStack_38;
  
  if ((bRam000000000205a324 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_FirstOrDefault<Sound>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7c68);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<AudioSource>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_AudioManager_<>c__DisplayClass4_0_<Play>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&AudioManager_<>c__DisplayClass4_0_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8325);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_349);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15792);
    bRam000000000205a324 = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_AudioManager_<>c__DisplayClass4_0_TypeInfo)
  ;
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  if (__this_00 != (Il2CppObject *)0x0) {
    __this_00[1].klass = (Il2CppClass *)name;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar1 = UnityEngine_Object__op_Equality
                      ((UnityEngine_Object_o *)sourceObject,(UnityEngine_Object_o *)0x0,
                       (MethodInfo *)0x0);
    if (bVar1) {
      if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      UnityEngine_Debug__Log(_StringLiteral_15792,(MethodInfo *)0x0);
      return;
    }
    source = (__this->fields).sounds;
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7c68);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    UVar3 = System_Linq_Enumerable__FirstOrDefault<__Il2CppFullySharedGenericType>
                      ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                       (MethodInfo_F1B3C8 *)&stack0xffffffffffffffc8);
    x = pUStack_38;
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,UVar3.monitor);
    }
    bVar1 = UnityEngine_Object__op_Equality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if (bVar1) {
      message = System_String__Concat
                          (_StringLiteral_8325,(System_String_o *)__this_00[1].klass,
                           _StringLiteral_349,(MethodInfo *)0x0);
      if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edce48);
      }
      UnityEngine_Debug__Log((Il2CppObject *)message,(MethodInfo *)0x0);
      return;
    }
    if (sourceObject != (UnityEngine_GameObject_o *)0x0) {
      UVar3 = UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                        (sourceObject,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffc8);
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,UVar3.monitor);
      }
      bVar1 = UnityEngine_Object__op_Equality
                        (pUStack_38,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
      __this_01 = pUStack_38;
      if (bVar1) {
        __this_01 = (UnityEngine_Object_o *)
                    UnityEngine_GameObject__AddComponent<object>
                              (sourceObject,
                               _Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
      }
      if ((x != (UnityEngine_Object_o *)0x0) && (__this_01 != (UnityEngine_Object_o *)0x0)) {
        UnityEngine_AudioSource__set_clip
                  ((UnityEngine_AudioSource_o *)__this_01,(UnityEngine_AudioClip_o *)x[1].monitor,
                   (MethodInfo *)0x0);
        UnityEngine_AudioSource__set_volume
                  ((UnityEngine_AudioSource_o *)__this_01,*(float *)&x[2].klass,(MethodInfo *)0x0);
        UnityEngine_AudioSource__set_pitch
                  ((UnityEngine_AudioSource_o *)__this_01,*(float *)((long)&x[2].klass + 4),
                   (MethodInfo *)0x0);
        UnityEngine_AudioSource__set_loop
                  ((UnityEngine_AudioSource_o *)__this_01,*(bool *)&x[2].monitor,(MethodInfo *)0x0);
        UnityEngine_AudioSource__set_spatialBlend
                  ((UnityEngine_AudioSource_o *)__this_01,*(float *)((long)&x[2].monitor + 4),
                   (MethodInfo *)0x0);
        UnityEngine_AudioSource__set_reverbZoneMix
                  ((UnityEngine_AudioSource_o *)__this_01,
                   *(float *)((long)&x[2].fields.m_CachedPtr + 4),(MethodInfo *)0x0);
        UnityEngine_AudioSource__set_maxDistance
                  ((UnityEngine_AudioSource_o *)__this_01,*(float *)&x[3].klass,(MethodInfo *)0x0);
        UnityEngine_AudioSource__set_playOnAwake
                  ((UnityEngine_AudioSource_o *)__this_01,false,(MethodInfo *)0x0);
        UnityEngine_AudioSource__set_ignoreListenerPause
                  ((UnityEngine_AudioSource_o *)__this_01,ignoreListenerPause,(MethodInfo *)0x0);
        if ((UnityEngine_AnimationCurve_o *)x[3].monitor != (UnityEngine_AnimationCurve_o *)0x0) {
          iVar2 = UnityEngine_AnimationCurve__get_length
                            ((UnityEngine_AnimationCurve_o *)x[3].monitor,(MethodInfo *)0x0);
          if (0 < iVar2) {
            UnityEngine_AudioSource__set_rolloffMode
                      ((UnityEngine_AudioSource_o *)__this_01,2,(MethodInfo *)0x0);
            UnityEngine_AudioSource__SetCustomCurve
                      ((UnityEngine_AudioSource_o *)__this_01,0,
                       (UnityEngine_AnimationCurve_o *)x[3].monitor,(MethodInfo *)0x0);
          }
          x_00 = (UnityEngine_Object_o *)x[1].fields.m_CachedPtr;
          if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          bVar1 = UnityEngine_Object__op_Inequality
                            (x_00,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
          if (bVar1) {
            UnityEngine_AudioSource__set_outputAudioMixerGroup
                      ((UnityEngine_AudioSource_o *)__this_01,
                       (UnityEngine_Audio_AudioMixerGroup_o *)x[1].fields.m_CachedPtr,
                       (MethodInfo *)0x0);
          }
          UnityEngine_AudioSource__PlayDelayed
                    ((UnityEngine_AudioSource_o *)__this_01,*(float *)&x[2].fields.m_CachedPtr,
                     (MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== AudioManager$$get_Player  @ VA 0xE5D9DC (file offset 0xE599DC)
// il2cpp signature: UnityEngine_GameObject_o* AudioManager__get_Player (AudioManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_GameObject_o * AudioManager__get_Player(AudioManager_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  UnityEngine_Component_o *__this_00;
  UnityEngine_GameObject_o *pUVar2;
  
  if ((bRam000000000205a323 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a323 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[3].monitor != (void *)0x0)) {
    __this_00 = *(UnityEngine_Component_o **)((long)pIVar1[3].monitor + 0x18);
    if (__this_00 != (UnityEngine_Component_o *)0x0) {
      pUVar2 = UnityEngine_Component__get_gameObject(__this_00,(MethodInfo *)0x0);
      return pUVar2;
    }
    return (UnityEngine_GameObject_o *)0x0;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== AudioManager.<>c__DisplayClass4_0$$.ctor  @ VA 0xE5DA48 (file offset 0xE59A48)
// il2cpp signature: void AudioManager___c__DisplayClass4_0___ctor (AudioManager___c__DisplayClass4_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager_<>c__DisplayClass4_0___ctor
               (AudioManager___c__DisplayClass4_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== AudioManager$$StopPlaying  @ VA 0xE5DA50 (file offset 0xE59A50)
// il2cpp signature: void AudioManager__StopPlaying (AudioManager_o* __this, UnityEngine_GameObject_o* sourceObject, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager__StopPlaying
               (AudioManager_o *__this,UnityEngine_GameObject_o *sourceObject,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_AudioSource_o *pUStack_28;
  
  if ((bRam000000000205a325 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<AudioSource>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15792);
    bRam000000000205a325 = 1;
  }
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Equality
                    ((UnityEngine_Object_o *)sourceObject,(UnityEngine_Object_o *)0x0,
                     (MethodInfo *)0x0);
  if (bVar1) {
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log(_StringLiteral_15792,(MethodInfo *)0x0);
    return;
  }
  if (sourceObject != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              (sourceObject,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
    if (pUStack_28 != (UnityEngine_AudioSource_o *)0x0) {
      UnityEngine_AudioSource__Stop(pUStack_28,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== AudioManager$$OnApplicationQuit  @ VA 0xE5DB48 (file offset 0xE59B48)
// il2cpp signature: void AudioManager__OnApplicationQuit (AudioManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager__OnApplicationQuit(AudioManager_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== AudioManager$$OnEnable  @ VA 0xE5DB54 (file offset 0xE59B54)
// il2cpp signature: void AudioManager__OnEnable (AudioManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager__OnEnable(AudioManager_o *__this,MethodInfo *method)

{
  System_Action_o *pSVar1;
  System_Action_T__o *pSVar2;
  MethodInfo *extraout_x1;
  MethodInfo *pMVar3;
  long lVar4;
  EventManager_o *pEVar5;
  System_String_o *pSVar6;
  
  if ((bRam000000000205a326 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e58);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5ce0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d38);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d28);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_ChangeFlashlight__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnHit__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnPlayerHiding__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnPlayerSitDown__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnPlayerStandUp__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnPlayerTakeFirework__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnPlayerTakeGold__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnPlayerTakeHiddenItem__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnPlayerTakeItem__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnPlayerUnhiding__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnTentAttack__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<HiddenObject>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<int>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<InventoryCell>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<string>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2301);
    bRam000000000205a326 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_2301,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    pSVar6 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x98);
    pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    pMVar3 = (MethodInfo *)0x0;
    System_Action___ctor();
    if (pEVar5 != (EventManager_o *)0x0) {
      EventManager__StartListening(pEVar5,pSVar6,pSVar1,pMVar3);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
        pSVar6 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x30);
        pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
        pMVar3 = (MethodInfo *)0x0;
        System_Action___ctor();
        if (pEVar5 != (EventManager_o *)0x0) {
          EventManager__StartListening(pEVar5,pSVar6,pSVar1,pMVar3);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
            pSVar6 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x40);
            pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
            pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
            pMVar3 = (MethodInfo *)0x0;
            System_Action___ctor();
            if (pEVar5 != (EventManager_o *)0x0) {
              EventManager__StartListening(pEVar5,pSVar6,pSVar1,pMVar3);
              if (cRam000000000205a0cb == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                cRam000000000205a0cb = '\x01';
              }
              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                pSVar6 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x48);
                pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                pMVar3 = (MethodInfo *)0x0;
                System_Action___ctor();
                if (pEVar5 != (EventManager_o *)0x0) {
                  EventManager__StartListening(pEVar5,pSVar6,pSVar1,pMVar3);
                  if (cRam000000000205a0cb == '\0') {
                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                    cRam000000000205a0cb = '\x01';
                  }
                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                    il2cpp_codegen_runtime_class_init();
                  }
                  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                    pSVar6 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x50);
                    pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                    pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                    pMVar3 = (MethodInfo *)0x0;
                    System_Action___ctor();
                    if (pEVar5 != (EventManager_o *)0x0) {
                      EventManager__StartListening(pEVar5,pSVar6,pSVar1,pMVar3);
                      if (cRam000000000205a0cb == '\0') {
                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                        cRam000000000205a0cb = '\x01';
                      }
                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                        pSVar6 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x60);
                        pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                        pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                        pMVar3 = (MethodInfo *)0x0;
                        System_Action___ctor();
                        if (pEVar5 != (EventManager_o *)0x0) {
                          EventManager__StartListening(pEVar5,pSVar6,pSVar1,pMVar3);
                          if (cRam000000000205a0cb == '\0') {
                            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                            cRam000000000205a0cb = '\x01';
                          }
                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                            il2cpp_codegen_runtime_class_init();
                          }
                          if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                            pSVar6 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x68)
                            ;
                            pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                            pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                            pMVar3 = (MethodInfo *)0x0;
                            System_Action___ctor();
                            if (pEVar5 != (EventManager_o *)0x0) {
                              EventManager__StartListening(pEVar5,pSVar6,pSVar1,pMVar3);
                              if (cRam000000000205a0cb == '\0') {
                                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                cRam000000000205a0cb = '\x01';
                              }
                              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                il2cpp_codegen_runtime_class_init();
                              }
                              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                pSVar6 = *(System_String_o **)
                                          (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x70);
                                pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                pSVar2 = (System_Action_T__o *)
                                         il2cpp_codegen_object_new(_DAT_01ed5d38);
                                System_Action<__Il2CppFullySharedGenericType>___ctor();
                                if (pEVar5 != (EventManager_o *)0x0) {
                                  EventManager__StartListening<__Il2CppFullySharedGenericType>
                                            (pEVar5,pSVar6,pSVar2,
                                             _Method_EventManager_StartListening<InventoryCell>__);
                                  if (cRam000000000205a0cb == '\0') {
                                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                    cRam000000000205a0cb = '\x01';
                                  }
                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                    il2cpp_codegen_runtime_class_init();
                                  }
                                  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                    pSVar6 = *(System_String_o **)
                                              (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x78);
                                    pEVar5 = (EventManager_o *)
                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                    pSVar2 = (System_Action_T__o *)
                                             il2cpp_codegen_object_new(_DAT_01ed5ce0);
                                    System_Action<__Il2CppFullySharedGenericType>___ctor();
                                    if (pEVar5 != (EventManager_o *)0x0) {
                                      EventManager__StartListening<__Il2CppFullySharedGenericType>
                                                (pEVar5,pSVar6,pSVar2,
                                                 _Method_EventManager_StartListening<HiddenObject>__
                                                );
                                      if (cRam000000000205a0cb == '\0') {
                                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                        cRam000000000205a0cb = '\x01';
                                      }
                                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                        il2cpp_codegen_runtime_class_init();
                                      }
                                      if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                        pSVar6 = *(System_String_o **)
                                                  (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x80);
                                        pEVar5 = (EventManager_o *)
                                                 **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                        pSVar2 = (System_Action_T__o *)
                                                 il2cpp_codegen_object_new(_DAT_01ed5d28);
                                        System_Action<__Il2CppFullySharedGenericType>___ctor();
                                        if (pEVar5 != (EventManager_o *)0x0) {
                                          EventManager__StartListening<__Il2CppFullySharedGenericType>
                                                    (pEVar5,pSVar6,pSVar2,
                                                     _Method_EventManager_StartListening<int>__);
                                          if (cRam000000000205a0cb == '\0') {
                                            il2cpp_codegen_initialize_runtime_metadata
                                                      (&DAT_01edd5a0);
                                            cRam000000000205a0cb = '\x01';
                                          }
                                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                            il2cpp_codegen_runtime_class_init();
                                          }
                                          if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                            pSVar6 = *(System_String_o **)
                                                      (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x88);
                                            pEVar5 = (EventManager_o *)
                                                     **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                            pSVar1 = (System_Action_o *)
                                                     il2cpp_codegen_object_new(_DAT_01edb680);
                                            pMVar3 = (MethodInfo *)0x0;
                                            System_Action___ctor();
                                            if (pEVar5 != (EventManager_o *)0x0) {
                                              EventManager__StartListening
                                                        (pEVar5,pSVar6,pSVar1,pMVar3);
                                              if (cRam000000000205a0cb == '\0') {
                                                il2cpp_codegen_initialize_runtime_metadata
                                                          (&DAT_01edd5a0);
                                                cRam000000000205a0cb = '\x01';
                                              }
                                              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                il2cpp_codegen_runtime_class_init();
                                              }
                                              lVar4 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) +
                                                               0x10);
                                              if (lVar4 != 0) {
                                                pSVar6 = *(System_String_o **)(lVar4 + 0x40);
                                                pEVar5 = (EventManager_o *)
                                                         **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                                pSVar2 = (System_Action_T__o *)
                                                         il2cpp_codegen_object_new(_DAT_01ed5e58);
                                                System_Action<__Il2CppFullySharedGenericType>___ctor
                                                          ();
                                                if (pEVar5 != (EventManager_o *)0x0) {
                                                  EventManager__StartListening<__Il2CppFullySharedGenericType>
                                                            (pEVar5,pSVar6,pSVar2,
                                                                                                                          
                                                  _Method_EventManager_StartListening<string>__);
                                                  return;
                                                }
                                              }
                                            }
                                          }
                                        }
                                      }
                                    }
                                  }
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== AudioManager$$OnDisable  @ VA 0xE5E39C (file offset 0xE5A39C)
// il2cpp signature: void AudioManager__OnDisable (AudioManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager__OnDisable(AudioManager_o *__this,MethodInfo *method)

{
  System_Action_o *pSVar1;
  System_Action_T__o *pSVar2;
  MethodInfo *extraout_x1;
  MethodInfo *pMVar3;
  long lVar4;
  EventManager_o *pEVar5;
  System_String_o *pSVar6;
  
  if ((bRam000000000205a327 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e58);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5ce0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d38);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5d28);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_ChangeFlashlight__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnHit__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnPlayerHiding__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnPlayerSitDown__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnPlayerStandUp__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnPlayerTakeFirework__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnPlayerTakeGold__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnPlayerTakeHiddenItem__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnPlayerTakeItem__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnPlayerUnhiding__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_AudioManager_OnTentAttack__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<HiddenObject>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<int>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<string>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_2300);
    bRam000000000205a327 = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_2300,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0cb == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    cRam000000000205a0cb = '\x01';
  }
  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    pSVar6 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x98);
    pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
    pMVar3 = (MethodInfo *)0x0;
    System_Action___ctor();
    if (pEVar5 != (EventManager_o *)0x0) {
      EventManager__StopListening(pEVar5,pSVar6,pSVar1,pMVar3);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
        pSVar6 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x30);
        pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
        pMVar3 = (MethodInfo *)0x0;
        System_Action___ctor();
        if (pEVar5 != (EventManager_o *)0x0) {
          EventManager__StopListening(pEVar5,pSVar6,pSVar1,pMVar3);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
            pSVar6 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x40);
            pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
            pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
            pMVar3 = (MethodInfo *)0x0;
            System_Action___ctor();
            if (pEVar5 != (EventManager_o *)0x0) {
              EventManager__StopListening(pEVar5,pSVar6,pSVar1,pMVar3);
              if (cRam000000000205a0cb == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                cRam000000000205a0cb = '\x01';
              }
              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                pSVar6 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x48);
                pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                pMVar3 = (MethodInfo *)0x0;
                System_Action___ctor();
                if (pEVar5 != (EventManager_o *)0x0) {
                  EventManager__StopListening(pEVar5,pSVar6,pSVar1,pMVar3);
                  if (cRam000000000205a0cb == '\0') {
                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                    cRam000000000205a0cb = '\x01';
                  }
                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                    il2cpp_codegen_runtime_class_init();
                  }
                  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                    pSVar6 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x50);
                    pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                    pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                    pMVar3 = (MethodInfo *)0x0;
                    System_Action___ctor();
                    if (pEVar5 != (EventManager_o *)0x0) {
                      EventManager__StopListening(pEVar5,pSVar6,pSVar1,pMVar3);
                      if (cRam000000000205a0cb == '\0') {
                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                        cRam000000000205a0cb = '\x01';
                      }
                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                        pSVar6 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x60);
                        pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                        pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                        pMVar3 = (MethodInfo *)0x0;
                        System_Action___ctor();
                        if (pEVar5 != (EventManager_o *)0x0) {
                          EventManager__StopListening(pEVar5,pSVar6,pSVar1,pMVar3);
                          if (cRam000000000205a0cb == '\0') {
                            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                            cRam000000000205a0cb = '\x01';
                          }
                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                            il2cpp_codegen_runtime_class_init();
                          }
                          if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                            pSVar6 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x68)
                            ;
                            pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                            pSVar1 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                            pMVar3 = (MethodInfo *)0x0;
                            System_Action___ctor();
                            if (pEVar5 != (EventManager_o *)0x0) {
                              EventManager__StopListening(pEVar5,pSVar6,pSVar1,pMVar3);
                              if (cRam000000000205a0cb == '\0') {
                                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                cRam000000000205a0cb = '\x01';
                              }
                              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                il2cpp_codegen_runtime_class_init();
                              }
                              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                pSVar6 = *(System_String_o **)
                                          (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x70);
                                pEVar5 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                pSVar2 = (System_Action_T__o *)
                                         il2cpp_codegen_object_new(_DAT_01ed5d38);
                                System_Action<__Il2CppFullySharedGenericType>___ctor();
                                if (pEVar5 != (EventManager_o *)0x0) {
                                  EventManager__StopListening<__Il2CppFullySharedGenericType>
                                            (pEVar5,pSVar6,pSVar2,
                                             _Method_EventManager_StopListening<InventoryCell>__);
                                  if (cRam000000000205a0cb == '\0') {
                                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                    cRam000000000205a0cb = '\x01';
                                  }
                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                    il2cpp_codegen_runtime_class_init();
                                  }
                                  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                    pSVar6 = *(System_String_o **)
                                              (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x78);
                                    pEVar5 = (EventManager_o *)
                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                    pSVar2 = (System_Action_T__o *)
                                             il2cpp_codegen_object_new(_DAT_01ed5ce0);
                                    System_Action<__Il2CppFullySharedGenericType>___ctor();
                                    if (pEVar5 != (EventManager_o *)0x0) {
                                      EventManager__StopListening<__Il2CppFullySharedGenericType>
                                                (pEVar5,pSVar6,pSVar2,
                                                 _Method_EventManager_StopListening<HiddenObject>__)
                                      ;
                                      if (cRam000000000205a0cb == '\0') {
                                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                        cRam000000000205a0cb = '\x01';
                                      }
                                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                        il2cpp_codegen_runtime_class_init();
                                      }
                                      if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                        pSVar6 = *(System_String_o **)
                                                  (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x80);
                                        pEVar5 = (EventManager_o *)
                                                 **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                        pSVar2 = (System_Action_T__o *)
                                                 il2cpp_codegen_object_new(_DAT_01ed5d28);
                                        System_Action<__Il2CppFullySharedGenericType>___ctor();
                                        if (pEVar5 != (EventManager_o *)0x0) {
                                          EventManager__StopListening<__Il2CppFullySharedGenericType>
                                                    (pEVar5,pSVar6,pSVar2,
                                                     _Method_EventManager_StopListening<int>__);
                                          if (cRam000000000205a0cb == '\0') {
                                            il2cpp_codegen_initialize_runtime_metadata
                                                      (&DAT_01edd5a0);
                                            cRam000000000205a0cb = '\x01';
                                          }
                                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                            il2cpp_codegen_runtime_class_init();
                                          }
                                          if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                            pSVar6 = *(System_String_o **)
                                                      (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x88);
                                            pEVar5 = (EventManager_o *)
                                                     **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                            pSVar1 = (System_Action_o *)
                                                     il2cpp_codegen_object_new(_DAT_01edb680);
                                            pMVar3 = (MethodInfo *)0x0;
                                            System_Action___ctor();
                                            if (pEVar5 != (EventManager_o *)0x0) {
                                              EventManager__StopListening
                                                        (pEVar5,pSVar6,pSVar1,pMVar3);
                                              if (cRam000000000205a0cb == '\0') {
                                                il2cpp_codegen_initialize_runtime_metadata
                                                          (&DAT_01edd5a0);
                                                cRam000000000205a0cb = '\x01';
                                              }
                                              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                il2cpp_codegen_runtime_class_init();
                                              }
                                              lVar4 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) +
                                                               0x10);
                                              if (lVar4 != 0) {
                                                pSVar6 = *(System_String_o **)(lVar4 + 0x40);
                                                pEVar5 = (EventManager_o *)
                                                         **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                                pSVar2 = (System_Action_T__o *)
                                                         il2cpp_codegen_object_new(_DAT_01ed5e58);
                                                System_Action<__Il2CppFullySharedGenericType>___ctor
                                                          ();
                                                if (pEVar5 != (EventManager_o *)0x0) {
                                                  EventManager__StopListening<__Il2CppFullySharedGenericType>
                                                            (pEVar5,pSVar6,pSVar2,
                                                                                                                          
                                                  _Method_EventManager_StopListening<string>__);
                                                  return;
                                                }
                                              }
                                            }
                                          }
                                        }
                                      }
                                    }
                                  }
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== AudioManager$$OnTentAttack  @ VA 0xE5EC04 (file offset 0xE5AC04)
// il2cpp signature: void AudioManager__OnTentAttack (AudioManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager__OnTentAttack(AudioManager_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *in_x4;
  undefined1 auVar1 [16];
  
  auVar1._8_8_ = method;
  auVar1._0_8_ = __this;
  if ((bRam000000000205a328 & 1) == 0) {
    auVar1 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7205);
    bRam000000000205a328 = 1;
  }
  sourceObject = AudioManager__get_Player(auVar1._0_8_,auVar1._8_8_);
  AudioManager__Play(__this,_StringLiteral_7205,sourceObject,false,in_x4);
  return;
}



// ===== AudioManager$$OnHit  @ VA 0xE5EC58 (file offset 0xE5AC58)
// il2cpp signature: void AudioManager__OnHit (AudioManager_o* __this, System_String_o* soundName, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager__OnHit(AudioManager_o *__this,System_String_o *soundName,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  UnityEngine_Transform_o *pUVar2;
  MethodInfo *in_x4;
  undefined1 auVar3 [16];
  
  auVar3._8_8_ = soundName;
  auVar3._0_8_ = __this;
  if ((bRam000000000205a329 & 1) == 0) {
    auVar3 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5102);
    bRam000000000205a329 = 1;
  }
  pUVar1 = AudioManager__get_Player(auVar3._0_8_,auVar3._8_8_);
  if (((pUVar1 != (UnityEngine_GameObject_o *)0x0) &&
      (pUVar2 = UnityEngine_GameObject__get_transform(pUVar1,(MethodInfo *)0x0),
      pUVar2 != (UnityEngine_Transform_o *)0x0)) &&
     (pUVar2 = UnityEngine_Transform__Find(pUVar2,_StringLiteral_5102,(MethodInfo *)0x0),
     pUVar2 != (UnityEngine_Transform_o *)0x0)) {
    pUVar1 = UnityEngine_Component__get_gameObject
                       ((UnityEngine_Component_o *)pUVar2,(MethodInfo *)0x0);
    AudioManager__Play(__this,soundName,pUVar1,false,in_x4);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== AudioManager$$OnPlayerSitDown  @ VA 0xE5ECDC (file offset 0xE5ACDC)
// il2cpp signature: void AudioManager__OnPlayerSitDown (AudioManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager__OnPlayerSitDown(AudioManager_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *in_x4;
  undefined1 auVar1 [16];
  
  auVar1._8_8_ = method;
  auVar1._0_8_ = __this;
  if ((bRam000000000205a32a & 1) == 0) {
    auVar1 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8265);
    bRam000000000205a32a = 1;
  }
  sourceObject = AudioManager__get_Player(auVar1._0_8_,auVar1._8_8_);
  AudioManager__Play(__this,_StringLiteral_8265,sourceObject,false,in_x4);
  return;
}



// ===== AudioManager$$OnPlayerStandUp  @ VA 0xE5ED30 (file offset 0xE5AD30)
// il2cpp signature: void AudioManager__OnPlayerStandUp (AudioManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager__OnPlayerStandUp(AudioManager_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *in_x4;
  undefined1 auVar1 [16];
  
  auVar1._8_8_ = method;
  auVar1._0_8_ = __this;
  if ((bRam000000000205a32b & 1) == 0) {
    auVar1 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8426);
    bRam000000000205a32b = 1;
  }
  sourceObject = AudioManager__get_Player(auVar1._0_8_,auVar1._8_8_);
  AudioManager__Play(__this,_StringLiteral_8426,sourceObject,false,in_x4);
  return;
}



// ===== AudioManager$$OnPlayerHiding  @ VA 0xE5ED84 (file offset 0xE5AD84)
// il2cpp signature: void AudioManager__OnPlayerHiding (AudioManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager__OnPlayerHiding(AudioManager_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *in_x4;
  undefined1 auVar1 [16];
  
  auVar1._8_8_ = method;
  auVar1._0_8_ = __this;
  if ((bRam000000000205a32c & 1) == 0) {
    auVar1 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5077);
    bRam000000000205a32c = 1;
  }
  sourceObject = AudioManager__get_Player(auVar1._0_8_,auVar1._8_8_);
  AudioManager__Play(__this,_StringLiteral_5077,sourceObject,false,in_x4);
  return;
}



// ===== AudioManager$$OnPlayerUnhiding  @ VA 0xE5EDD8 (file offset 0xE5ADD8)
// il2cpp signature: void AudioManager__OnPlayerUnhiding (AudioManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager__OnPlayerUnhiding(AudioManager_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *in_x4;
  undefined1 auVar1 [16];
  
  auVar1._8_8_ = method;
  auVar1._0_8_ = __this;
  if ((bRam000000000205a32d & 1) == 0) {
    auVar1 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10086);
    bRam000000000205a32d = 1;
  }
  sourceObject = AudioManager__get_Player(auVar1._0_8_,auVar1._8_8_);
  AudioManager__Play(__this,_StringLiteral_10086,sourceObject,false,in_x4);
  return;
}



// ===== AudioManager$$ChangeFlashlight  @ VA 0xE5EE2C (file offset 0xE5AE2C)
// il2cpp signature: void AudioManager__ChangeFlashlight (AudioManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager__ChangeFlashlight(AudioManager_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *in_x4;
  undefined1 auVar1 [16];
  
  auVar1._8_8_ = method;
  auVar1._0_8_ = __this;
  if ((bRam000000000205a32e & 1) == 0) {
    auVar1 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4611);
    bRam000000000205a32e = 1;
  }
  sourceObject = AudioManager__get_Player(auVar1._0_8_,auVar1._8_8_);
  AudioManager__Play(__this,_StringLiteral_4611,sourceObject,false,in_x4);
  return;
}



// ===== AudioManager$$OnPlayerTakeItem  @ VA 0xE5EE80 (file offset 0xE5AE80)
// il2cpp signature: void AudioManager__OnPlayerTakeItem (AudioManager_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager__OnPlayerTakeItem(AudioManager_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *in_x4;
  undefined1 auVar1 [16];
  
  auVar1._8_8_ = item;
  auVar1._0_8_ = __this;
  if ((bRam000000000205a32f & 1) == 0) {
    auVar1 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8716);
    bRam000000000205a32f = 1;
  }
  sourceObject = AudioManager__get_Player(auVar1._0_8_,auVar1._8_8_);
  AudioManager__Play(__this,_StringLiteral_8716,sourceObject,true,in_x4);
  return;
}



// ===== AudioManager$$OnPlayerTakeHiddenItem  @ VA 0xE5EED4 (file offset 0xE5AED4)
// il2cpp signature: void AudioManager__OnPlayerTakeHiddenItem (AudioManager_o* __this, HiddenObject_o* item, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager__OnPlayerTakeHiddenItem
               (AudioManager_o *__this,HiddenObject_o *item,MethodInfo *method)

{
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *in_x4;
  undefined1 auVar1 [16];
  
  auVar1._8_8_ = item;
  auVar1._0_8_ = __this;
  if ((bRam000000000205a330 & 1) == 0) {
    auVar1 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8716);
    bRam000000000205a330 = 1;
  }
  sourceObject = AudioManager__get_Player(auVar1._0_8_,auVar1._8_8_);
  AudioManager__Play(__this,_StringLiteral_8716,sourceObject,true,in_x4);
  return;
}



// ===== AudioManager$$OnPlayerTakeGold  @ VA 0xE5EF28 (file offset 0xE5AF28)
// il2cpp signature: void AudioManager__OnPlayerTakeGold (AudioManager_o* __this, int32_t coins, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager__OnPlayerTakeGold(AudioManager_o *__this,int32_t coins,MethodInfo *method)

{
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *method_00;
  MethodInfo *in_x4;
  undefined1 auVar1 [16];
  AudioManager_o *__this_00;
  
  method_00 = (MethodInfo *)(ulong)(uint)coins;
  __this_00 = __this;
  if ((bRam000000000205a331 & 1) == 0) {
    auVar1 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4879);
    method_00 = auVar1._8_8_;
    __this_00 = auVar1._0_8_;
    bRam000000000205a331 = 1;
  }
  sourceObject = AudioManager__get_Player(__this_00,method_00);
  AudioManager__Play(__this,_StringLiteral_4879,sourceObject,true,in_x4);
  return;
}



// ===== AudioManager$$OnPlayerTakeFirework  @ VA 0xE5EF7C (file offset 0xE5AF7C)
// il2cpp signature: void AudioManager__OnPlayerTakeFirework (AudioManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager__OnPlayerTakeFirework(AudioManager_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *sourceObject;
  MethodInfo *in_x4;
  undefined1 auVar1 [16];
  
  auVar1._8_8_ = method;
  auVar1._0_8_ = __this;
  if ((bRam000000000205a332 & 1) == 0) {
    auVar1 = il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4602);
    bRam000000000205a332 = 1;
  }
  sourceObject = AudioManager__get_Player(auVar1._0_8_,auVar1._8_8_);
  AudioManager__Play(__this,_StringLiteral_4602,sourceObject,true,in_x4);
  return;
}



// ===== AudioManager$$.ctor  @ VA 0xE5EFD0 (file offset 0xE5AFD0)
// il2cpp signature: void AudioManager___ctor (AudioManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void AudioManager___ctor(AudioManager_o *__this,MethodInfo *method)

{
  UnityEngine_ScriptableObject___ctor((UnityEngine_ScriptableObject_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== AudioManager.<>c__DisplayClass4_0$$<Play>b__0  @ VA 0xE5EFD8 (file offset 0xE5AFD8)
// il2cpp signature: bool AudioManager___c__DisplayClass4_0___Play_b__0 (AudioManager___c__DisplayClass4_0_o* __this, Sound_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool AudioManager_<>c__DisplayClass4_0__<Play>b__0
               (AudioManager___c__DisplayClass4_0_o *__this,Sound_o *x,MethodInfo *method)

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


