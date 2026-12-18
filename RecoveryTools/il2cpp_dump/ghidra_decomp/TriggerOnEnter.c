// Ghidra 11.4.2 decompilation of IL2CPP class TriggerOnEnter from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== TriggerOnEnter$$OnTriggerEnter  @ VA 0xE3CABC (file offset 0xE38ABC)
// il2cpp signature: void TriggerOnEnter__OnTriggerEnter (TriggerOnEnter_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnter__OnTriggerEnter
               (TriggerOnEnter_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *method_00;
  
  if ((bRam000000000205a1e9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a1e9 = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    bVar1 = UnityEngine_Component__CompareTag
                      ((UnityEngine_Component_o *)collider,_StringLiteral_7405,(MethodInfo *)0x0);
    if ((bVar1) && ((__this->fields).roomEnabled != false)) {
      (__this->fields).PlayerInTheRoom = true;
      routine = TriggerOnEnter__roomStartWorks(__this,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      return;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TriggerOnEnter$$roomStartWorks  @ VA 0xE3CB4C (file offset 0xE38B4C)
// il2cpp signature: System_Collections_IEnumerator_o* TriggerOnEnter__roomStartWorks (TriggerOnEnter_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
TriggerOnEnter__roomStartWorks(TriggerOnEnter_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a1eb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TriggerOnEnter_<roomStartWorks>d__12_TypeInfo);
    bRam000000000205a1eb = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_TriggerOnEnter_<roomStartWorks>d__12_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TriggerOnEnter$$OnTriggerExit  @ VA 0xE3CBAC (file offset 0xE38BAC)
// il2cpp signature: void TriggerOnEnter__OnTriggerExit (TriggerOnEnter_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnter__OnTriggerExit
               (TriggerOnEnter_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a1ea & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a1ea = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    bVar1 = UnityEngine_Component__CompareTag
                      ((UnityEngine_Component_o *)collider,_StringLiteral_7405,(MethodInfo *)0x0);
    if (bVar1) {
      (__this->fields).PlayerInTheRoom = false;
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TriggerOnEnter.<roomStartWorks>d__12$$.ctor  @ VA 0xE3CC10 (file offset 0xE38C10)
// il2cpp signature: void TriggerOnEnter__roomStartWorks_d__12___ctor (TriggerOnEnter__roomStartWorks_d__12_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnter_<roomStartWorks>d__12___ctor
               (TriggerOnEnter__roomStartWorks_d__12_o *__this,int32_t __1__state,MethodInfo *method
               )

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TriggerOnEnter$$ShowMarker  @ VA 0xE3CC38 (file offset 0xE38C38)
// il2cpp signature: System_Collections_IEnumerator_o* TriggerOnEnter__ShowMarker (TriggerOnEnter_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
TriggerOnEnter__ShowMarker(TriggerOnEnter_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a1ec & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&TriggerOnEnter_<ShowMarker>d__13_TypeInfo);
    bRam000000000205a1ec = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_TriggerOnEnter_<ShowMarker>d__13_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== TriggerOnEnter.<ShowMarker>d__13$$.ctor  @ VA 0xE3CC98 (file offset 0xE38C98)
// il2cpp signature: void TriggerOnEnter__ShowMarker_d__13___ctor (TriggerOnEnter__ShowMarker_d__13_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnter_<ShowMarker>d__13___ctor
               (TriggerOnEnter__ShowMarker_d__13_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== TriggerOnEnter$$СheckVisible  @ VA 0xE3CCC0 (file offset 0xE38CC0)
// il2cpp signature: bool TriggerOnEnter___heckVisible (TriggerOnEnter_o* __this, UnityEngine_GameObject_o* target, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TriggerOnEnter__СheckVisible
               (TriggerOnEnter_o *__this,UnityEngine_GameObject_o *target,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  
  if ((bRam000000000205a1ed & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a1ed = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) &&
     ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
    bVar1 = PlayerManager__СheckVisible
                      ((PlayerManager_o *)pIVar2[3].monitor,target,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TriggerOnEnter$$.ctor  @ VA 0xE3CD20 (file offset 0xE38D20)
// il2cpp signature: void TriggerOnEnter___ctor (TriggerOnEnter_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnter___ctor(TriggerOnEnter_o *__this,MethodInfo *method)

{
  (__this->fields).roomEnabled = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== TriggerOnEnter.<ShowMarker>d__13$$System.IDisposable.Dispose  @ VA 0xE3CD30 (file offset 0xE38D30)
// il2cpp signature: void TriggerOnEnter__ShowMarker_d__13__System_IDisposable_Dispose (TriggerOnEnter__ShowMarker_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnter_<ShowMarker>d__13__System_IDisposable_Dispose
               (TriggerOnEnter__ShowMarker_d__13_o *__this,MethodInfo *method)

{
  return;
}



// ===== TriggerOnEnter.<ShowMarker>d__13$$MoveNext  @ VA 0xE3CD34 (file offset 0xE38D34)
// il2cpp signature: bool TriggerOnEnter__ShowMarker_d__13__MoveNext (TriggerOnEnter__ShowMarker_d__13_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TriggerOnEnter_<ShowMarker>d__13__MoveNext
               (TriggerOnEnter__ShowMarker_d__13_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  UnityEngine_WaitForSeconds_o *__this_00;
  UnityEngine_GameObject_o *pUVar3;
  MethodInfo *extraout_x1;
  MethodInfo *in_x2;
  TriggerOnEnter_o *pTVar4;
  UnityEngine_MonoBehaviour_o *pUStack_18;
  
  if ((bRam000000000205a1ee & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<MarkerThirdRoom>__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15762);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7892);
    bRam000000000205a1ee = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  pTVar4 = (__this->fields).__4__this;
  if (iVar1 == 2) {
    (__this->fields).__1__state = -1;
    if (pTVar4 == (TriggerOnEnter_o *)0x0) goto LAB_00e3cecc;
  }
  else {
    if (iVar1 != 1) {
      if (iVar1 != 0) {
        return false;
      }
      (__this->fields).__1__state = -1;
      __this_00 = (UnityEngine_WaitForSeconds_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,method);
      UnityEngine_WaitForSeconds___ctor(__this_00,0.01,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_00;
      (__this->fields).__1__state = 1;
      return true;
    }
    (__this->fields).__1__state = -1;
    if (pTVar4 == (TriggerOnEnter_o *)0x0) goto LAB_00e3cecc;
    if ((pTVar4->fields).roomThreeAgain != false) {
      pUVar3 = (pTVar4->fields).marker;
      if ((pUVar3 != (UnityEngine_GameObject_o *)0x0) &&
         (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8),
         pUStack_18 != (UnityEngine_MonoBehaviour_o *)0x0)) {
        UnityEngine_MonoBehaviour__StartCoroutine(pUStack_18,_StringLiteral_7892,(MethodInfo *)0x0);
        return false;
      }
      goto LAB_00e3cecc;
    }
  }
  pUVar3 = (pTVar4->fields).marker;
  if (pUVar3 == (UnityEngine_GameObject_o *)0x0) {
LAB_00e3cecc:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  bVar2 = UnityEngine_GameObject__get_activeSelf(pUVar3,(MethodInfo *)0x0);
  if (bVar2) {
    (pTVar4->fields).roomIsActive = false;
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log(_StringLiteral_15762,(MethodInfo *)0x0);
    return false;
  }
  bVar2 = TriggerOnEnter__СheckVisible
                    ((TriggerOnEnter_o *)(ulong)bVar2,(pTVar4->fields).markerPlace,in_x2);
  if (!bVar2) {
    pUVar3 = (pTVar4->fields).marker;
    if (pUVar3 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3cecc;
    UnityEngine_GameObject__SetActive(pUVar3,true,(MethodInfo *)0x0);
  }
  (__this->fields).__2__current = (Il2CppObject *)0x0;
  (__this->fields).__1__state = 2;
  return true;
}



// ===== TriggerOnEnter.<ShowMarker>d__13$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3CED0 (file offset 0xE38ED0)
// il2cpp signature: Il2CppObject* TriggerOnEnter__ShowMarker_d__13__System_Collections_Generic_IEnumerator_System_Object__get_Current (TriggerOnEnter__ShowMarker_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnter_<ShowMarker>d__13__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TriggerOnEnter__ShowMarker_d__13_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnter.<ShowMarker>d__13$$System.Collections.IEnumerator.Reset  @ VA 0xE3CED8 (file offset 0xE38ED8)
// il2cpp signature: void TriggerOnEnter__ShowMarker_d__13__System_Collections_IEnumerator_Reset (TriggerOnEnter__ShowMarker_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnter_<ShowMarker>d__13__System_Collections_IEnumerator_Reset
               (TriggerOnEnter__ShowMarker_d__13_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_TriggerOnEnter_<ShowMarker>d__13_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TriggerOnEnter.<ShowMarker>d__13$$System.Collections.IEnumerator.get_Current  @ VA 0xE3CF10 (file offset 0xE38F10)
// il2cpp signature: Il2CppObject* TriggerOnEnter__ShowMarker_d__13__System_Collections_IEnumerator_get_Current (TriggerOnEnter__ShowMarker_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnter_<ShowMarker>d__13__System_Collections_IEnumerator_get_Current
          (TriggerOnEnter__ShowMarker_d__13_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnter.<roomStartWorks>d__12$$System.IDisposable.Dispose  @ VA 0xE3CF18 (file offset 0xE38F18)
// il2cpp signature: void TriggerOnEnter__roomStartWorks_d__12__System_IDisposable_Dispose (TriggerOnEnter__roomStartWorks_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnter_<roomStartWorks>d__12__System_IDisposable_Dispose
               (TriggerOnEnter__roomStartWorks_d__12_o *__this,MethodInfo *method)

{
  return;
}



// ===== TriggerOnEnter.<roomStartWorks>d__12$$MoveNext  @ VA 0xE3CF1C (file offset 0xE38F1C)
// il2cpp signature: bool TriggerOnEnter__roomStartWorks_d__12__MoveNext (TriggerOnEnter__roomStartWorks_d__12_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool TriggerOnEnter_<roomStartWorks>d__12__MoveNext
               (TriggerOnEnter__roomStartWorks_d__12_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  Il2CppObject *pIVar3;
  System_Collections_IEnumerator_o *routine;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_00;
  MethodInfo *in_x2;
  void *in_x4;
  MethodInfo_FC8078 *in_x5;
  TriggerOnEnter_o *__this_01;
  UnityEngine_Object_o *x;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  
  if ((bRam000000000205a1ef & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b68);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15765);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5101);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4605);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4607);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13754);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3170);
    bRam000000000205a1ef = 1;
  }
  if (1 < (uint)(__this->fields).__1__state) {
    return false;
  }
  __this_01 = (__this->fields).__4__this;
  (__this->fields).__1__state = -1;
  if ((__this_01 != (TriggerOnEnter_o *)0x0) &&
     (pUVar2 = (__this_01->fields).doorOnEnter, pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
    bVar1 = UnityEngine_GameObject__get_activeSelf(pUVar2,(MethodInfo *)0x0);
    if (!bVar1) {
      return false;
    }
    if ((__this_01->fields).PlayerInTheRoom == false) {
      return false;
    }
    bVar1 = TriggerOnEnter__СheckVisible
                      ((TriggerOnEnter_o *)(ulong)bVar1,(__this_01->fields).doorOnEnter,in_x2);
    if ((bVar1) ||
       (bVar1 = TriggerOnEnter__СheckVisible
                          ((TriggerOnEnter_o *)(ulong)bVar1,(__this_01->fields).enterPlace,in_x2),
       bVar1)) {
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 1;
      return true;
    }
    pUVar2 = (__this_01->fields).wallOnEnter;
    if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
      pUVar2 = (__this_01->fields).doorOnEnter;
      if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
        x = (UnityEngine_Object_o *)(__this_01->fields).labrinth;
        (__this_01->fields).roomIsActive = true;
        if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        bVar1 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
        method_00 = extraout_x1;
        if (bVar1) {
          pUVar2 = (__this_01->fields).labrinth;
          if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3d1d8;
          UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
          pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if ((pIVar3 == (Il2CppObject *)0x0) ||
             ((EnemyManager_o *)pIVar3[4].monitor == (EnemyManager_o *)0x0)) goto LAB_00e3d1d8;
          EnemyManager__Remove((EnemyManager_o *)pIVar3[4].monitor,(MethodInfo *)0x0);
          pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if ((pIVar3 == (Il2CppObject *)0x0) ||
             ((MusicManager_o *)pIVar3[6].monitor == (MusicManager_o *)0x0)) goto LAB_00e3d1d8;
          MusicManager__Play((MusicManager_o *)pIVar3[6].monitor,_StringLiteral_4607,false,
                             (MethodInfo *)0x0);
          pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if ((pIVar3 == (Il2CppObject *)0x0) || (pIVar3[7].klass == (Il2CppClass *)0x0))
          goto LAB_00e3d1d8;
          SoundManager__Play((SoundManager_o *)pIVar3[7].klass,_StringLiteral_5101,(MethodInfo *)0x0
                            );
          method_00 = extraout_x1_00;
        }
        routine = TriggerOnEnter__ShowMarker(__this_01,method_00);
        UnityEngine_MonoBehaviour__StartCoroutine
                  ((UnityEngine_MonoBehaviour_o *)__this_01,routine,(MethodInfo *)0x0);
        __this_00 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
                    il2cpp_codegen_object_new(_DAT_01ed6b68);
        System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                  (__this_00,_Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
        if (__this_00 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0) {
          key.monitor = _StringLiteral_4605;
          key.klass = _StringLiteral_13754;
          value.monitor = in_x4;
          value.klass = _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
          System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                    (__this_00,key,value,in_x5);
          UnityEngine_Analytics_Analytics__CustomEvent
                    (_StringLiteral_3170,
                     (System_Collections_Generic_IDictionary_string__object__o *)__this_00,
                     (MethodInfo *)0x0);
          if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          UnityEngine_Debug__Log(_StringLiteral_15765,(MethodInfo *)0x0);
          return false;
        }
      }
    }
  }
LAB_00e3d1d8:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== TriggerOnEnter.<roomStartWorks>d__12$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3D1DC (file offset 0xE391DC)
// il2cpp signature: Il2CppObject* TriggerOnEnter__roomStartWorks_d__12__System_Collections_Generic_IEnumerator_System_Object__get_Current (TriggerOnEnter__roomStartWorks_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnter_<roomStartWorks>d__12__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (TriggerOnEnter__roomStartWorks_d__12_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== TriggerOnEnter.<roomStartWorks>d__12$$System.Collections.IEnumerator.Reset  @ VA 0xE3D1E4 (file offset 0xE391E4)
// il2cpp signature: void TriggerOnEnter__roomStartWorks_d__12__System_Collections_IEnumerator_Reset (TriggerOnEnter__roomStartWorks_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void TriggerOnEnter_<roomStartWorks>d__12__System_Collections_IEnumerator_Reset
               (TriggerOnEnter__roomStartWorks_d__12_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_TriggerOnEnter_<roomStartWorks>d__12_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== TriggerOnEnter.<roomStartWorks>d__12$$System.Collections.IEnumerator.get_Current  @ VA 0xE3D21C (file offset 0xE3921C)
// il2cpp signature: Il2CppObject* TriggerOnEnter__roomStartWorks_d__12__System_Collections_IEnumerator_get_Current (TriggerOnEnter__roomStartWorks_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
TriggerOnEnter_<roomStartWorks>d__12__System_Collections_IEnumerator_get_Current
          (TriggerOnEnter__roomStartWorks_d__12_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


