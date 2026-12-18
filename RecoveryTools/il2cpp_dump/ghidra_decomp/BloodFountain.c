// Ghidra 11.4.2 decompilation of IL2CPP class BloodFountain from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== BloodFountain$$Start  @ VA 0xE855DC (file offset 0xE815DC)
// il2cpp signature: void BloodFountain__Start (BloodFountain_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BloodFountain__Start(BloodFountain_o *__this,MethodInfo *method)

{
  bool bVar1;
  long lVar2;
  UnityEngine_GameObject_o *pUVar3;
  UnityEngine_Collider_o *__this_00;
  MethodInfo *extraout_x1;
  void *pvVar4;
  void *extraout_x1_00;
  System_Boolean_array *source;
  System_Func_TSource__bool__o *predicate;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar5;
  UnityEngine_Renderer_o *pUStack_38;
  
  if ((bRam000000000205a4d9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<BoxCollider>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Renderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_BloodFountain_<>c_<Start>b__10_0__);
    il2cpp_codegen_initialize_runtime_metadata(&BloodFountain_<>c_TypeInfo);
    bRam000000000205a4d9 = 1;
    method = extraout_x1;
  }
  Screamer__Start((Screamer_o *)__this,method);
  UVar5 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                    ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffc8
                    );
  lVar2 = _BloodFountain_<>c_TypeInfo;
  pvVar4 = UVar5.monitor;
  source = (__this->fields).super.usedList;
  (__this->fields)._boxCollider = (UnityEngine_BoxCollider_o *)pUStack_38;
  if (*(int *)(lVar2 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(lVar2,pvVar4);
    lVar2 = _BloodFountain_<>c_TypeInfo;
    pvVar4 = extraout_x1_00;
  }
  predicate = *(System_Func_TSource__bool__o **)(*(long *)(lVar2 + 0xb8) + 8);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(lVar2 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(lVar2,pvVar4);
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_BloodFountain_<>c_TypeInfo + 0xb8) + 8) =
         predicate;
  }
  bVar1 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                     _Method_System_Linq_Enumerable_All<bool>__);
  if (!bVar1) {
    return;
  }
  pUVar3 = (__this->fields).sink;
  if ((pUVar3 != (UnityEngine_GameObject_o *)0x0) &&
     (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                (pUVar3,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffc8),
     pUStack_38 != (UnityEngine_Renderer_o *)0x0)) {
    UnityEngine_Renderer__set_sharedMaterial
              (pUStack_38,(__this->fields).sinkWithBlood,(MethodInfo *)0x0);
    pUVar3 = (__this->fields).bloodSplashes;
    if (pUVar3 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar3,true,(MethodInfo *)0x0);
      __this_00 = (UnityEngine_Collider_o *)(__this->fields)._boxCollider;
      if (__this_00 != (UnityEngine_Collider_o *)0x0) {
        UnityEngine_Collider__set_enabled(__this_00,false,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BloodFountain$$OnTriggerEnter  @ VA 0xE85880 (file offset 0xE81880)
// il2cpp signature: void BloodFountain__OnTriggerEnter (BloodFountain_o* __this, UnityEngine_Collider_o* collider, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BloodFountain__OnTriggerEnter
               (BloodFountain_o *__this,UnityEngine_Collider_o *collider,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  System_Collections_IEnumerator_o *pSVar2;
  UnityEngine_Collider_o *__this_00;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *pMVar3;
  MethodInfo_F25B98 *in_x4;
  long lVar4;
  System_Boolean_array *pSVar5;
  EventManager_o *__this_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  
  if ((bRam000000000205a4da & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<string>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15773);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8084);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a4da = 1;
  }
  if (collider != (UnityEngine_Collider_o *)0x0) {
    a = UnityEngine_Component__get_tag((UnityEngine_Component_o *)collider,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Debug__Log(_StringLiteral_15773,(MethodInfo *)0x0);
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
    __this_01 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    lVar4 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
    if ((lVar4 != 0) && (__this_01 != (EventManager_o *)0x0)) {
      eventParam.monitor = _Method_EventManager_SendEvent<string>__;
      eventParam.klass = _StringLiteral_8084;
      EventManager__SendEvent<__Il2CppFullySharedGenericType>
                (__this_01,*(System_String_o **)(lVar4 + 0x40),eventParam,in_x4);
      pSVar2 = BloodFountain__StartBloodFountain(__this,method_00);
      pMVar3 = (MethodInfo *)0x0;
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,pSVar2,(MethodInfo *)0x0);
      pSVar2 = BloodFountain__MakeBloodSplashesVisible
                         (__this,(__this->fields).bloodSplash1,(__this->fields).speed1,pMVar3);
      pMVar3 = (MethodInfo *)0x0;
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,pSVar2,(MethodInfo *)0x0);
      pSVar2 = BloodFountain__MakeBloodSplashesVisible
                         (__this,(__this->fields).bloodSplash2,(__this->fields).speed2,pMVar3);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,pSVar2,(MethodInfo *)0x0);
      pSVar5 = (__this->fields).super.usedList;
      if (pSVar5 != (System_Boolean_array *)0x0) {
        if ((int)pSVar5->max_length == 0) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
        __this_00 = (UnityEngine_Collider_o *)(__this->fields)._boxCollider;
        pSVar5->m_Items[0] = true;
        if (__this_00 != (UnityEngine_Collider_o *)0x0) {
          UnityEngine_Collider__set_enabled(__this_00,false,(MethodInfo *)0x0);
          Screamer__SaveChanges((Screamer_o *)__this,method_01);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BloodFountain$$StartBloodFountain  @ VA 0xE85A9C (file offset 0xE81A9C)
// il2cpp signature: System_Collections_IEnumerator_o* BloodFountain__StartBloodFountain (BloodFountain_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
BloodFountain__StartBloodFountain(BloodFountain_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a4db & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&BloodFountain_<StartBloodFountain>d__12_TypeInfo);
    bRam000000000205a4db = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_BloodFountain_<StartBloodFountain>d__12_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== BloodFountain$$MakeBloodSplashesVisible  @ VA 0xE85AFC (file offset 0xE81AFC)
// il2cpp signature: System_Collections_IEnumerator_o* BloodFountain__MakeBloodSplashesVisible (BloodFountain_o* __this, UnityEngine_Material_o* material, float speed, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
BloodFountain__MakeBloodSplashesVisible
          (BloodFountain_o *__this,UnityEngine_Material_o *material,float speed,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a4dc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&BloodFountain_<MakeBloodSplashesVisible>d__13_TypeInfo);
    bRam000000000205a4dc = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_BloodFountain_<MakeBloodSplashesVisible>d__13_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  __this_00[3].klass = (Il2CppClass *)material;
  *(float *)&__this_00[2].monitor = speed;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== BloodFountain.<StartBloodFountain>d__12$$.ctor  @ VA 0xE85C78 (file offset 0xE81C78)
// il2cpp signature: void BloodFountain__StartBloodFountain_d__12___ctor (BloodFountain__StartBloodFountain_d__12_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BloodFountain_<StartBloodFountain>d__12___ctor
               (BloodFountain__StartBloodFountain_d__12_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== BloodFountain.<MakeBloodSplashesVisible>d__13$$.ctor  @ VA 0xE85CA0 (file offset 0xE81CA0)
// il2cpp signature: void BloodFountain__MakeBloodSplashesVisible_d__13___ctor (BloodFountain__MakeBloodSplashesVisible_d__13_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BloodFountain_<MakeBloodSplashesVisible>d__13___ctor
               (BloodFountain__MakeBloodSplashesVisible_d__13_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== BloodFountain$$.ctor  @ VA 0xE85CC8 (file offset 0xE81CC8)
// il2cpp signature: void BloodFountain___ctor (BloodFountain_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BloodFountain___ctor(BloodFountain_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== BloodFountain.<>c$$.cctor  @ VA 0xE85CD8 (file offset 0xE81CD8)
// il2cpp signature: void BloodFountain___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BloodFountain_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a4dd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&BloodFountain_<>c_TypeInfo);
    bRam000000000205a4dd = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_BloodFountain_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_BloodFountain_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== BloodFountain.<>c$$.ctor  @ VA 0xE85D34 (file offset 0xE81D34)
// il2cpp signature: void BloodFountain___c___ctor (BloodFountain___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BloodFountain_<>c___ctor(BloodFountain___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== BloodFountain.<>c$$<Start>b__10_0  @ VA 0xE85D3C (file offset 0xE81D3C)
// il2cpp signature: bool BloodFountain___c___Start_b__10_0 (BloodFountain___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool BloodFountain_<>c__<Start>b__10_0(BloodFountain___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}



// ===== BloodFountain.<MakeBloodSplashesVisible>d__13$$System.IDisposable.Dispose  @ VA 0xE85D44 (file offset 0xE81D44)
// il2cpp signature: void BloodFountain__MakeBloodSplashesVisible_d__13__System_IDisposable_Dispose (BloodFountain__MakeBloodSplashesVisible_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BloodFountain_<MakeBloodSplashesVisible>d__13__System_IDisposable_Dispose
               (BloodFountain__MakeBloodSplashesVisible_d__13_o *__this,MethodInfo *method)

{
  return;
}



// ===== BloodFountain.<MakeBloodSplashesVisible>d__13$$MoveNext  @ VA 0xE85D48 (file offset 0xE81D48)
// il2cpp signature: bool BloodFountain__MakeBloodSplashesVisible_d__13__MoveNext (BloodFountain__MakeBloodSplashesVisible_d__13_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool BloodFountain_<MakeBloodSplashesVisible>d__13__MoveNext
               (BloodFountain__MakeBloodSplashesVisible_d__13_o *__this,MethodInfo *method)

{
  int iVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  UnityEngine_GameObject_o *__this_00;
  UnityEngine_Material_o *pUVar4;
  Il2CppObject *__this_01;
  BloodFountain_o *pBVar5;
  float fVar6;
  float fVar7;
  UnityEngine_Color_o UVar8;
  
  if ((bRam000000000205a4de & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForFixedUpdate_TypeInfo);
    bRam000000000205a4de = 1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    pBVar5 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if ((pBVar5 == (BloodFountain_o *)0x0) ||
       (__this_00 = (pBVar5->fields).bloodSplashes, __this_00 == (UnityEngine_GameObject_o *)0x0))
    goto LAB_00e85e60;
    UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
    fVar7 = (__this->fields).speed;
    fVar6 = UnityEngine_Time__get_fixedDeltaTime((MethodInfo *)0x0);
    pUVar4 = (__this->fields).material;
    (__this->fields)._t_5__3 = 0.0;
    (__this->fields)._step_5__2 = fVar7 * fVar6;
    if (pUVar4 == (UnityEngine_Material_o *)0x0) goto LAB_00e85e60;
    UVar8 = UnityEngine_Material__get_color(pUVar4,(MethodInfo *)0x0);
    (__this->fields)._color_5__4.fields.r = UVar8.fields.r;
    (__this->fields)._color_5__4.fields.g = UVar8.fields.g;
    (__this->fields)._color_5__4.fields.b = UVar8.fields.b;
    (__this->fields)._color_5__4.fields.a = UVar8.fields.a;
  }
  fVar6 = (__this->fields)._t_5__3;
  if (1.0 < fVar6) {
    return false;
  }
  pUVar4 = (__this->fields).material;
  UVar8.fields.a = fVar6 + (__this->fields)._step_5__2;
  (__this->fields)._t_5__3 = UVar8.fields.a;
  (__this->fields)._color_5__4.fields.a = UVar8.fields.a;
  if (pUVar4 != (UnityEngine_Material_o *)0x0) {
    UVar8.fields.b = (__this->fields)._color_5__4.fields.b;
    uVar2 = (__this->fields)._color_5__4.fields.r;
    uVar3 = (__this->fields)._color_5__4.fields.g;
    UVar8.fields.g = (float)uVar3;
    UVar8.fields.r = (float)uVar2;
    UnityEngine_Material__set_color(pUVar4,UVar8,(MethodInfo *)0x0);
    __this_01 = (Il2CppObject *)il2cpp_codegen_object_new(_UnityEngine_WaitForFixedUpdate_TypeInfo);
    UnityEngine_WaitForFixedUpdate___ctor
              ((UnityEngine_WaitForFixedUpdate_o *)__this_01,(MethodInfo *)0x0);
    (__this->fields).__2__current = __this_01;
    (__this->fields).__1__state = 1;
    return true;
  }
LAB_00e85e60:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BloodFountain.<MakeBloodSplashesVisible>d__13$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE85E64 (file offset 0xE81E64)
// il2cpp signature: Il2CppObject* BloodFountain__MakeBloodSplashesVisible_d__13__System_Collections_Generic_IEnumerator_System_Object__get_Current (BloodFountain__MakeBloodSplashesVisible_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
BloodFountain_<MakeBloodSplashesVisible>d__13__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (BloodFountain__MakeBloodSplashesVisible_d__13_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== BloodFountain.<MakeBloodSplashesVisible>d__13$$System.Collections.IEnumerator.Reset  @ VA 0xE85E6C (file offset 0xE81E6C)
// il2cpp signature: void BloodFountain__MakeBloodSplashesVisible_d__13__System_Collections_IEnumerator_Reset (BloodFountain__MakeBloodSplashesVisible_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BloodFountain_<MakeBloodSplashesVisible>d__13__System_Collections_IEnumerator_Reset
               (BloodFountain__MakeBloodSplashesVisible_d__13_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_BloodFountain_<MakeBloodSplashesVisible>d__13_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== BloodFountain.<MakeBloodSplashesVisible>d__13$$System.Collections.IEnumerator.get_Current  @ VA 0xE85EA4 (file offset 0xE81EA4)
// il2cpp signature: Il2CppObject* BloodFountain__MakeBloodSplashesVisible_d__13__System_Collections_IEnumerator_get_Current (BloodFountain__MakeBloodSplashesVisible_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
BloodFountain_<MakeBloodSplashesVisible>d__13__System_Collections_IEnumerator_get_Current
          (BloodFountain__MakeBloodSplashesVisible_d__13_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== BloodFountain.<StartBloodFountain>d__12$$System.IDisposable.Dispose  @ VA 0xE85EAC (file offset 0xE81EAC)
// il2cpp signature: void BloodFountain__StartBloodFountain_d__12__System_IDisposable_Dispose (BloodFountain__StartBloodFountain_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BloodFountain_<StartBloodFountain>d__12__System_IDisposable_Dispose
               (BloodFountain__StartBloodFountain_d__12_o *__this,MethodInfo *method)

{
  return;
}



// ===== BloodFountain.<StartBloodFountain>d__12$$MoveNext  @ VA 0xE85EB0 (file offset 0xE81EB0)
// il2cpp signature: bool BloodFountain__StartBloodFountain_d__12__MoveNext (BloodFountain__StartBloodFountain_d__12_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool BloodFountain_<StartBloodFountain>d__12__MoveNext
               (BloodFountain__StartBloodFountain_d__12_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *pUVar2;
  UnityEngine_WaitForSeconds_o *__this_00;
  BloodFountain_o *pBVar3;
  float seconds;
  UnityEngine_Renderer_o *pUStack_28;
  
  if ((bRam000000000205a4df & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<AudioSource>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<ParticleSystem>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Renderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a4df = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pBVar3 = (__this->fields).__4__this;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    if ((pBVar3 != (BloodFountain_o *)0x0) &&
       (pUVar2 = (pBVar3->fields).bloodFountain, pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
      UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                (pUVar2,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
      if (pUStack_28 != (UnityEngine_Renderer_o *)0x0) {
        UnityEngine_ParticleSystem__Play
                  ((UnityEngine_ParticleSystem_o *)pUStack_28,(MethodInfo *)0x0);
        pUVar2 = (pBVar3->fields).bloodFountain;
        if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar2,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
          if (pUStack_28 != (UnityEngine_Renderer_o *)0x0) {
            UnityEngine_AudioSource__Play((UnityEngine_AudioSource_o *)pUStack_28,(MethodInfo *)0x0)
            ;
            seconds = (pBVar3->fields).timeToWait;
            __this_00 = (UnityEngine_WaitForSeconds_o *)
                        il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
            UnityEngine_WaitForSeconds___ctor(__this_00,seconds,(MethodInfo *)0x0);
            (__this->fields).__2__current = (Il2CppObject *)__this_00;
            (__this->fields).__1__state = 1;
            goto LAB_00e85fec;
          }
        }
      }
    }
  }
  else {
    if (iVar1 != 1) {
LAB_00e85fec:
      return iVar1 == 0;
    }
    (__this->fields).__1__state = -1;
    if ((pBVar3 != (BloodFountain_o *)0x0) &&
       (pUVar2 = (pBVar3->fields).sink, pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
      UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                (pUVar2,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffd8);
      if (pUStack_28 != (UnityEngine_Renderer_o *)0x0) {
        UnityEngine_Renderer__set_sharedMaterial
                  (pUStack_28,(pBVar3->fields).sinkWithBlood,(MethodInfo *)0x0);
        goto LAB_00e85fec;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== BloodFountain.<StartBloodFountain>d__12$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE86008 (file offset 0xE82008)
// il2cpp signature: Il2CppObject* BloodFountain__StartBloodFountain_d__12__System_Collections_Generic_IEnumerator_System_Object__get_Current (BloodFountain__StartBloodFountain_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
BloodFountain_<StartBloodFountain>d__12__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (BloodFountain__StartBloodFountain_d__12_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== BloodFountain.<StartBloodFountain>d__12$$System.Collections.IEnumerator.Reset  @ VA 0xE86010 (file offset 0xE82010)
// il2cpp signature: void BloodFountain__StartBloodFountain_d__12__System_Collections_IEnumerator_Reset (BloodFountain__StartBloodFountain_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void BloodFountain_<StartBloodFountain>d__12__System_Collections_IEnumerator_Reset
               (BloodFountain__StartBloodFountain_d__12_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_BloodFountain_<StartBloodFountain>d__12_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== BloodFountain.<StartBloodFountain>d__12$$System.Collections.IEnumerator.get_Current  @ VA 0xE86048 (file offset 0xE82048)
// il2cpp signature: Il2CppObject* BloodFountain__StartBloodFountain_d__12__System_Collections_IEnumerator_get_Current (BloodFountain__StartBloodFountain_d__12_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
BloodFountain_<StartBloodFountain>d__12__System_Collections_IEnumerator_get_Current
          (BloodFountain__StartBloodFountain_d__12_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


