// Ghidra 11.4.2 decompilation of IL2CPP class PlayerInCabin from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== PlayerInCabin$$Start  @ VA 0xE26CBC (file offset 0xE22CBC)
// il2cpp signature: void PlayerInCabin__Start (PlayerInCabin_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerInCabin__Start(PlayerInCabin_o *__this,MethodInfo *method)

{
  System_Action_PlayableDirector__o *value;
  MethodInfo *extraout_x1;
  UnityEngine_Playables_PlayableDirector_o *__this_00;
  
  if ((bRam000000000205a0c2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5da0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerInCabin_CutsceneStopped__);
    bRam000000000205a0c2 = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields).director;
  value = (System_Action_PlayableDirector__o *)il2cpp_codegen_object_new(_DAT_01ed5da0,method);
  System_Action<__Il2CppFullySharedGenericType>___ctor();
  if (__this_00 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
    UnityEngine_Playables_PlayableDirector__add_stopped(__this_00,value,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PlayerInCabin$$OnTriggerEnter  @ VA 0xE26D4C (file offset 0xE22D4C)
// il2cpp signature: void PlayerInCabin__OnTriggerEnter (PlayerInCabin_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerInCabin__OnTriggerEnter
               (PlayerInCabin_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  UnityEngine_GameObject_o *pUVar2;
  Il2CppObject *pIVar3;
  UnityEngine_Component_o *__this_00;
  UnityEngine_Transform_o *pUVar4;
  UnityEngine_Playables_PlayableDirector_o *__this_01;
  UnityEngine_Transform_o *__this_02;
  UnityEngine_Vector3_o value;
  
  if ((bRam000000000205a0c3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4878);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a0c3 = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)collider,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if ((!bVar1) || ((__this->fields).isPlayerOnTop != false)) {
      return;
    }
    pUVar2 = (__this->fields).Enter1;
    if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
      pUVar2 = (__this->fields).Enter2;
      if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
        pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((((pIVar3 != (Il2CppObject *)0x0) && (pIVar3[3].monitor != (void *)0x0)) &&
            (__this_00 = *(UnityEngine_Component_o **)((long)pIVar3[3].monitor + 0x18),
            __this_00 != (UnityEngine_Component_o *)0x0)) &&
           (pUVar2 = UnityEngine_Component__get_gameObject(__this_00,(MethodInfo *)0x0),
           pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
          pUVar4 = UnityEngine_GameObject__get_transform(pUVar2,(MethodInfo *)0x0);
          __this_01 = (__this->fields).director;
          (__this->fields)._player = pUVar4;
          if (__this_01 != (UnityEngine_Playables_PlayableDirector_o *)0x0) {
            UnityEngine_Playables_PlayableDirector__Play(__this_01,(MethodInfo *)0x0);
            pUVar2 = (__this->fields).centerOfRotation;
            if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
              __this_02 = (__this->fields)._player;
              pUVar4 = UnityEngine_GameObject__get_transform(pUVar2,(MethodInfo *)0x0);
              if (__this_02 != (UnityEngine_Transform_o *)0x0) {
                UnityEngine_Transform__SetParent(__this_02,pUVar4,(MethodInfo *)0x0);
                pUVar4 = (__this->fields)._player;
                if (pUVar4 != (UnityEngine_Transform_o *)0x0) {
                  value.fields.z = 1.0;
                  value.fields.x = 1.0;
                  value.fields.y = 1.0;
                  UnityEngine_Transform__set_localScale(pUVar4,value,(MethodInfo *)0x0);
                  UnityEngine_Time__set_fixedDeltaTime(0.01,(MethodInfo *)0x0);
                  pIVar3 = Singleton<object>__get_Instance
                                     (_Method_Singleton<GameManager>_get_Instance__);
                  if ((pIVar3 != (Il2CppObject *)0x0) &&
                     ((HintManager_o *)pIVar3[7].monitor != (HintManager_o *)0x0)) {
                    HintManager__Done((HintManager_o *)pIVar3[7].monitor,_StringLiteral_4878,
                                      (MethodInfo *)0x0);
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
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PlayerInCabin$$CutsceneStopped  @ VA 0xE26ED0 (file offset 0xE22ED0)
// il2cpp signature: void PlayerInCabin__CutsceneStopped (PlayerInCabin_o* __this, UnityEngine_Playables_PlayableDirector_o* obj, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerInCabin__CutsceneStopped
               (PlayerInCabin_o *__this,UnityEngine_Playables_PlayableDirector_o *obj,
               MethodInfo *method)

{
  MethodInfo_1053344 *method_00;
  Il2CppObject *pIVar1;
  UnityEngine_Component_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  UnityEngine_Playables_PlayableDirector_o *extraout_x1;
  MethodInfo *method_01;
  UnityEngine_Collider_o *pUStack_28;
  
  if ((bRam000000000205a0c4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<CharacterController>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15729);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8746);
    bRam000000000205a0c4 = 1;
    obj = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,obj);
  }
  UnityEngine_Debug__Log(_StringLiteral_15729,(MethodInfo *)0x0);
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[3].monitor != (void *)0x0)) &&
     (__this_00 = *(UnityEngine_Component_o **)((long)pIVar1[3].monitor + 0x18),
     __this_00 != (UnityEngine_Component_o *)0x0)) {
    UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
              (__this_00,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
    if (pUStack_28 != (UnityEngine_Collider_o *)0x0) {
      UnityEngine_Collider__set_enabled(pUStack_28,true,(MethodInfo *)0x0);
      routine = PlayerInCabin__ShowRoadToBedroom(__this,method_01);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      method_00 = _Method_Singleton<GameManager>_get_Instance__;
      (__this->fields).isPlayerOnTop = true;
      pIVar1 = Singleton<object>__get_Instance(method_00);
      if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[8].klass != (Il2CppClass *)0x0)) {
        TargetManager__Done((TargetManager_o *)pIVar1[8].klass,_StringLiteral_8746,(MethodInfo *)0x0
                           );
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PlayerInCabin$$ShowRoadToBedroom  @ VA 0xE27004 (file offset 0xE23004)
// il2cpp signature: System_Collections_IEnumerator_o* PlayerInCabin__ShowRoadToBedroom (PlayerInCabin_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
PlayerInCabin__ShowRoadToBedroom(PlayerInCabin_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a0c5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&PlayerInCabin_<ShowRoadToBedroom>d__11_TypeInfo);
    bRam000000000205a0c5 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_PlayerInCabin_<ShowRoadToBedroom>d__11_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== PlayerInCabin.<ShowRoadToBedroom>d__11$$.ctor  @ VA 0xE27064 (file offset 0xE23064)
// il2cpp signature: void PlayerInCabin__ShowRoadToBedroom_d__11___ctor (PlayerInCabin__ShowRoadToBedroom_d__11_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerInCabin_<ShowRoadToBedroom>d__11___ctor
               (PlayerInCabin__ShowRoadToBedroom_d__11_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== PlayerInCabin$$.ctor  @ VA 0xE2708C (file offset 0xE2308C)
// il2cpp signature: void PlayerInCabin___ctor (PlayerInCabin_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerInCabin___ctor(PlayerInCabin_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== PlayerInCabin.<ShowRoadToBedroom>d__11$$System.IDisposable.Dispose  @ VA 0xE27094 (file offset 0xE23094)
// il2cpp signature: void PlayerInCabin__ShowRoadToBedroom_d__11__System_IDisposable_Dispose (PlayerInCabin__ShowRoadToBedroom_d__11_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerInCabin_<ShowRoadToBedroom>d__11__System_IDisposable_Dispose
               (PlayerInCabin__ShowRoadToBedroom_d__11_o *__this,MethodInfo *method)

{
  return;
}



// ===== PlayerInCabin.<ShowRoadToBedroom>d__11$$MoveNext  @ VA 0xE27098 (file offset 0xE23098)
// il2cpp signature: bool PlayerInCabin__ShowRoadToBedroom_d__11__MoveNext (PlayerInCabin__ShowRoadToBedroom_d__11_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool PlayerInCabin_<ShowRoadToBedroom>d__11__MoveNext
               (PlayerInCabin__ShowRoadToBedroom_d__11_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  Il2CppObject *pIVar3;
  PlayerInCabin_o *pPVar4;
  
  if ((bRam000000000205a0c6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15760);
    bRam000000000205a0c6 = 1;
  }
  if (1 < (uint)(__this->fields).__1__state) {
    return false;
  }
  pPVar4 = (__this->fields).__4__this;
  (__this->fields).__1__state = -1;
  if ((pPVar4 != (PlayerInCabin_o *)0x0) &&
     (pUVar2 = (pPVar4->fields).lastScene, pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
    bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
    if (bVar1) {
      if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      UnityEngine_Debug__Log(_StringLiteral_15760,(MethodInfo *)0x0);
      return false;
    }
    pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar3 != (Il2CppObject *)0x0) &&
       ((PlayerManager_o *)pIVar3[3].monitor != (PlayerManager_o *)0x0)) {
      bVar1 = PlayerManager__СheckVisible
                        ((PlayerManager_o *)pIVar3[3].monitor,(pPVar4->fields).viewPlan,
                         (MethodInfo *)0x0);
      if (bVar1) {
LAB_00e27194:
        (__this->fields).__2__current = (Il2CppObject *)0x0;
        (__this->fields).__1__state = 1;
        return true;
      }
      pUVar2 = (pPVar4->fields).lastScene;
      if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
        pUVar2 = (pPVar4->fields).Enter1;
        if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
          goto LAB_00e27194;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PlayerInCabin.<ShowRoadToBedroom>d__11$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE271B0 (file offset 0xE231B0)
// il2cpp signature: Il2CppObject* PlayerInCabin__ShowRoadToBedroom_d__11__System_Collections_Generic_IEnumerator_System_Object__get_Current (PlayerInCabin__ShowRoadToBedroom_d__11_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
PlayerInCabin_<ShowRoadToBedroom>d__11__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (PlayerInCabin__ShowRoadToBedroom_d__11_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== PlayerInCabin.<ShowRoadToBedroom>d__11$$System.Collections.IEnumerator.Reset  @ VA 0xE271B8 (file offset 0xE231B8)
// il2cpp signature: void PlayerInCabin__ShowRoadToBedroom_d__11__System_Collections_IEnumerator_Reset (PlayerInCabin__ShowRoadToBedroom_d__11_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerInCabin_<ShowRoadToBedroom>d__11__System_Collections_IEnumerator_Reset
               (PlayerInCabin__ShowRoadToBedroom_d__11_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_PlayerInCabin_<ShowRoadToBedroom>d__11_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== PlayerInCabin.<ShowRoadToBedroom>d__11$$System.Collections.IEnumerator.get_Current  @ VA 0xE271F0 (file offset 0xE231F0)
// il2cpp signature: Il2CppObject* PlayerInCabin__ShowRoadToBedroom_d__11__System_Collections_IEnumerator_get_Current (PlayerInCabin__ShowRoadToBedroom_d__11_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
PlayerInCabin_<ShowRoadToBedroom>d__11__System_Collections_IEnumerator_get_Current
          (PlayerInCabin__ShowRoadToBedroom_d__11_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


