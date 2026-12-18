// Ghidra 11.4.2 decompilation of IL2CPP class EnemyCanDead from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EnemyCanDead$$OnTriggerEnter  @ VA 0xE421D4 (file offset 0xE3E1D4)
// il2cpp signature: void EnemyCanDead__OnTriggerEnter (EnemyCanDead_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyCanDead__OnTriggerEnter
               (EnemyCanDead_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  Il2CppObject *pIVar2;
  long lVar3;
  
  if ((bRam000000000205a231 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4194);
    bRam000000000205a231 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_4194,(MethodInfo *)0x0);
    if (bVar1) {
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (((pIVar2 == (Il2CppObject *)0x0) || (pIVar2[4].monitor == (void *)0x0)) ||
         (lVar3 = *(long *)((long)pIVar2[4].monitor + 0x18), lVar3 == 0)) goto LAB_00e42274;
      *(undefined1 *)(lVar3 + 0x78) = 1;
      (__this->fields)._stopClown = false;
      (__this->fields)._screamClown = false;
    }
    return;
  }
LAB_00e42274:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyCanDead$$OnTriggerStay  @ VA 0xE42278 (file offset 0xE3E278)
// il2cpp signature: void EnemyCanDead__OnTriggerStay (EnemyCanDead_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyCanDead__OnTriggerStay
               (EnemyCanDead_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  System_Collections_IEnumerator_o *pSVar2;
  MethodInfo *method_00;
  MethodInfo *extraout_x1;
  MethodInfo *pMVar3;
  ArenaLeverArm_o *pAVar4;
  ArenaLeverArm_o *pAVar5;
  
  if ((bRam000000000205a232 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4194);
    bRam000000000205a232 = 1;
  }
  if (other == (UnityEngine_Collider_o *)0x0) {
LAB_00e42320:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
  bVar1 = System_String__op_Equality(a,_StringLiteral_4194,(MethodInfo *)0x0);
  if (!bVar1) {
    return;
  }
  pAVar4 = (__this->fields).door1;
  if (pAVar4 == (ArenaLeverArm_o *)0x0) goto LAB_00e42320;
  pMVar3 = method_00;
  if ((pAVar4->fields)._TurnedOn_k__BackingField != false) {
    pAVar5 = (__this->fields).door2;
    if (pAVar5 == (ArenaLeverArm_o *)0x0) goto LAB_00e42320;
    if ((pAVar5->fields)._TurnedOn_k__BackingField != false) {
      if ((__this->fields)._screamClown == false) {
        (__this->fields)._screamClown = true;
        pSVar2 = EnemyCanDead__ScreamClown(__this,method_00);
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this,pSVar2,(MethodInfo *)0x0);
        pAVar4 = (__this->fields).door1;
        pMVar3 = extraout_x1;
        if (pAVar4 == (ArenaLeverArm_o *)0x0) goto LAB_00e42320;
      }
      goto LAB_00e42328;
    }
  }
  (__this->fields)._screamClown = false;
LAB_00e42328:
  if (((pAVar4->fields)._TurnedOn_k__BackingField != false) &&
     ((__this->fields)._stopClown == false)) {
    (__this->fields)._stopClown = true;
    pSVar2 = EnemyCanDead__StopClown(__this,pMVar3);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,pSVar2,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== EnemyCanDead$$ScreamClown  @ VA 0xE4236C (file offset 0xE3E36C)
// il2cpp signature: System_Collections_IEnumerator_o* EnemyCanDead__ScreamClown (EnemyCanDead_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
EnemyCanDead__ScreamClown(EnemyCanDead_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a235 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&EnemyCanDead_<ScreamClown>d__9_TypeInfo);
    bRam000000000205a235 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_EnemyCanDead_<ScreamClown>d__9_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== EnemyCanDead$$StopClown  @ VA 0xE423CC (file offset 0xE3E3CC)
// il2cpp signature: System_Collections_IEnumerator_o* EnemyCanDead__StopClown (EnemyCanDead_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
EnemyCanDead__StopClown(EnemyCanDead_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a234 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&EnemyCanDead_<StopClown>d__8_TypeInfo);
    bRam000000000205a234 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_EnemyCanDead_<StopClown>d__8_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== EnemyCanDead$$OnTriggerExit  @ VA 0xE4242C (file offset 0xE3E42C)
// il2cpp signature: void EnemyCanDead__OnTriggerExit (EnemyCanDead_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyCanDead__OnTriggerExit
               (EnemyCanDead_o *__this,UnityEngine_Collider_o *other,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  long lVar2;
  
  if ((bRam000000000205a233 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    __this = (EnemyCanDead_o *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4194);
    bRam000000000205a233 = 1;
  }
  if (other != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)other,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_4194,(MethodInfo *)0x0);
    if (bVar1) {
      __this = (EnemyCanDead_o *)
               Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (((__this == (EnemyCanDead_o *)0x0) || (__this[1].monitor == (void *)0x0)) ||
         (lVar2 = *(long *)((long)__this[1].monitor + 0x18), lVar2 == 0)) goto LAB_00e424c0;
      *(undefined1 *)(lVar2 + 0x78) = 0;
    }
    return;
  }
LAB_00e424c0:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== EnemyCanDead.<StopClown>d__8$$.ctor  @ VA 0xE424C4 (file offset 0xE3E4C4)
// il2cpp signature: void EnemyCanDead__StopClown_d__8___ctor (EnemyCanDead__StopClown_d__8_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyCanDead_<StopClown>d__8___ctor
               (EnemyCanDead__StopClown_d__8_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== EnemyCanDead.<ScreamClown>d__9$$.ctor  @ VA 0xE424EC (file offset 0xE3E4EC)
// il2cpp signature: void EnemyCanDead__ScreamClown_d__9___ctor (EnemyCanDead__ScreamClown_d__9_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyCanDead_<ScreamClown>d__9___ctor
               (EnemyCanDead__ScreamClown_d__9_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== EnemyCanDead$$.ctor  @ VA 0xE42514 (file offset 0xE3E514)
// il2cpp signature: void EnemyCanDead___ctor (EnemyCanDead_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyCanDead___ctor(EnemyCanDead_o *__this,MethodInfo *method)

{
  (__this->fields).stopTime = 1.5;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== EnemyCanDead.<ScreamClown>d__9$$System.IDisposable.Dispose  @ VA 0xE42524 (file offset 0xE3E524)
// il2cpp signature: void EnemyCanDead__ScreamClown_d__9__System_IDisposable_Dispose (EnemyCanDead__ScreamClown_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyCanDead_<ScreamClown>d__9__System_IDisposable_Dispose
               (EnemyCanDead__ScreamClown_d__9_o *__this,MethodInfo *method)

{
  return;
}



// ===== EnemyCanDead.<ScreamClown>d__9$$MoveNext  @ VA 0xE42528 (file offset 0xE3E528)
// il2cpp signature: bool EnemyCanDead__ScreamClown_d__9__MoveNext (EnemyCanDead__ScreamClown_d__9_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EnemyCanDead_<ScreamClown>d__9__MoveNext
               (EnemyCanDead__ScreamClown_d__9_o *__this,MethodInfo *method)

{
  int iVar1;
  undefined8 uVar2;
  Enemy_o *pEVar3;
  Il2CppObject *pIVar4;
  UnityEngine_WaitForSeconds_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  int32_t iVar5;
  EnemyCanDead_o *pEVar6;
  long lVar7;
  
  if ((bRam000000000205a236 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a236 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  pEVar6 = (__this->fields).__4__this;
  if (iVar1 < 2) {
    if (iVar1 == 0) {
      (__this->fields).__1__state = -1;
      pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      uVar2 = _UnityEngine_WaitForSeconds_TypeInfo;
      if ((pIVar4 == (Il2CppObject *)0x0) || (pIVar4[4].monitor == (void *)0x0)) goto LAB_00e42730;
      (__this->fields)._enemy_5__2 = *(Enemy_o **)((long)pIVar4[4].monitor + 0x18);
      __this_00 = (UnityEngine_WaitForSeconds_o *)il2cpp_codegen_object_new(uVar2);
      UnityEngine_WaitForSeconds___ctor(__this_00,2.0,(MethodInfo *)0x0);
      iVar5 = 1;
      goto LAB_00e42718;
    }
    if (iVar1 != 1) {
      return false;
    }
  }
  else {
    if (iVar1 == 2) {
      pEVar3 = (__this->fields)._enemy_5__2;
      (__this->fields).__1__state = -1;
      if (pEVar3 != (Enemy_o *)0x0) {
        Enemy__SetAgentActive(pEVar3,true,(MethodInfo *)0x0);
        __this_00 = (UnityEngine_WaitForSeconds_o *)
                    il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
        UnityEngine_WaitForSeconds___ctor(__this_00,8.0,(MethodInfo *)0x0);
        iVar5 = 3;
        goto LAB_00e42718;
      }
      goto LAB_00e42730;
    }
    if (iVar1 != 3) {
      return false;
    }
  }
  (__this->fields).__1__state = -1;
  if (pEVar6 != (EnemyCanDead_o *)0x0) {
    if ((pEVar6->fields)._screamClown == false) {
      return false;
    }
    if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
      method = extraout_x1_00;
    }
    if (cRam000000000205a0ca == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
      cRam000000000205a0ca = '\x01';
      method = extraout_x1_01;
    }
    if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01ee0538,method);
    }
    if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
       (lVar7 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar7 != 0)) {
      if (*(char *)(lVar7 + 0x24) != '\0') {
        return false;
      }
      pEVar3 = (__this->fields)._enemy_5__2;
      if (pEVar3 != (Enemy_o *)0x0) {
        Enemy__SetAgentActive(pEVar3,false,(MethodInfo *)0x0);
        pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if ((pIVar4 != (Il2CppObject *)0x0) &&
           ((EnemyManager_o *)pIVar4[4].monitor != (EnemyManager_o *)0x0)) {
          EnemyManager__Scream((EnemyManager_o *)pIVar4[4].monitor,(MethodInfo *)0x0);
          __this_00 = (UnityEngine_WaitForSeconds_o *)
                      il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
          UnityEngine_WaitForSeconds___ctor(__this_00,3.0,(MethodInfo *)0x0);
          iVar5 = 2;
LAB_00e42718:
          (__this->fields).__2__current = (Il2CppObject *)__this_00;
          (__this->fields).__1__state = iVar5;
          return true;
        }
      }
    }
  }
LAB_00e42730:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyCanDead.<ScreamClown>d__9$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE42734 (file offset 0xE3E734)
// il2cpp signature: Il2CppObject* EnemyCanDead__ScreamClown_d__9__System_Collections_Generic_IEnumerator_System_Object__get_Current (EnemyCanDead__ScreamClown_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
EnemyCanDead_<ScreamClown>d__9__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (EnemyCanDead__ScreamClown_d__9_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== EnemyCanDead.<ScreamClown>d__9$$System.Collections.IEnumerator.Reset  @ VA 0xE4273C (file offset 0xE3E73C)
// il2cpp signature: void EnemyCanDead__ScreamClown_d__9__System_Collections_IEnumerator_Reset (EnemyCanDead__ScreamClown_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyCanDead_<ScreamClown>d__9__System_Collections_IEnumerator_Reset
               (EnemyCanDead__ScreamClown_d__9_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_EnemyCanDead_<ScreamClown>d__9_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== EnemyCanDead.<ScreamClown>d__9$$System.Collections.IEnumerator.get_Current  @ VA 0xE42774 (file offset 0xE3E774)
// il2cpp signature: Il2CppObject* EnemyCanDead__ScreamClown_d__9__System_Collections_IEnumerator_get_Current (EnemyCanDead__ScreamClown_d__9_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
EnemyCanDead_<ScreamClown>d__9__System_Collections_IEnumerator_get_Current
          (EnemyCanDead__ScreamClown_d__9_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== EnemyCanDead.<StopClown>d__8$$System.IDisposable.Dispose  @ VA 0xE4277C (file offset 0xE3E77C)
// il2cpp signature: void EnemyCanDead__StopClown_d__8__System_IDisposable_Dispose (EnemyCanDead__StopClown_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyCanDead_<StopClown>d__8__System_IDisposable_Dispose
               (EnemyCanDead__StopClown_d__8_o *__this,MethodInfo *method)

{
  return;
}



// ===== EnemyCanDead.<StopClown>d__8$$MoveNext  @ VA 0xE42780 (file offset 0xE3E780)
// il2cpp signature: bool EnemyCanDead__StopClown_d__8__MoveNext (EnemyCanDead__StopClown_d__8_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EnemyCanDead_<StopClown>d__8__MoveNext
               (EnemyCanDead__StopClown_d__8_o *__this,MethodInfo *method)

{
  int iVar1;
  Enemy_o *pEVar2;
  Il2CppObject *pIVar3;
  UnityEngine_WaitForSeconds_o *__this_00;
  EnemyCanDead_o *pEVar4;
  float seconds;
  
  if ((bRam000000000205a237 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a237 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 != 0) {
    if (iVar1 == 1) {
      pEVar2 = (__this->fields)._enemy_5__2;
      (__this->fields).__1__state = -1;
      if (pEVar2 == (Enemy_o *)0x0) goto LAB_00e42878;
      Enemy__SetAgentActive(pEVar2,true,(MethodInfo *)0x0);
    }
LAB_00e42860:
    return iVar1 == 0;
  }
  pEVar4 = (__this->fields).__4__this;
  (__this->fields).__1__state = -1;
  pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar3 != (Il2CppObject *)0x0) && (pIVar3[4].monitor != (void *)0x0)) {
    pEVar2 = *(Enemy_o **)((long)pIVar3[4].monitor + 0x18);
    (__this->fields)._enemy_5__2 = pEVar2;
    if ((pEVar2 != (Enemy_o *)0x0) &&
       (Enemy__SetAgentActive(pEVar2,false,(MethodInfo *)0x0), pEVar4 != (EnemyCanDead_o *)0x0)) {
      seconds = (pEVar4->fields).stopTime;
      __this_00 = (UnityEngine_WaitForSeconds_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
      UnityEngine_WaitForSeconds___ctor(__this_00,seconds,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_00;
      (__this->fields).__1__state = 1;
      goto LAB_00e42860;
    }
  }
LAB_00e42878:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyCanDead.<StopClown>d__8$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE4287C (file offset 0xE3E87C)
// il2cpp signature: Il2CppObject* EnemyCanDead__StopClown_d__8__System_Collections_Generic_IEnumerator_System_Object__get_Current (EnemyCanDead__StopClown_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
EnemyCanDead_<StopClown>d__8__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (EnemyCanDead__StopClown_d__8_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== EnemyCanDead.<StopClown>d__8$$System.Collections.IEnumerator.Reset  @ VA 0xE42884 (file offset 0xE3E884)
// il2cpp signature: void EnemyCanDead__StopClown_d__8__System_Collections_IEnumerator_Reset (EnemyCanDead__StopClown_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyCanDead_<StopClown>d__8__System_Collections_IEnumerator_Reset
               (EnemyCanDead__StopClown_d__8_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_EnemyCanDead_<StopClown>d__8_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== EnemyCanDead.<StopClown>d__8$$System.Collections.IEnumerator.get_Current  @ VA 0xE428BC (file offset 0xE3E8BC)
// il2cpp signature: Il2CppObject* EnemyCanDead__StopClown_d__8__System_Collections_IEnumerator_get_Current (EnemyCanDead__StopClown_d__8_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
EnemyCanDead_<StopClown>d__8__System_Collections_IEnumerator_get_Current
          (EnemyCanDead__StopClown_d__8_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


