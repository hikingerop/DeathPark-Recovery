// Ghidra 11.4.2 decompilation of IL2CPP class Projector from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Projector$$Awake  @ VA 0xE2B14C (file offset 0xE2714C)
// il2cpp signature: void Projector__Awake (Projector_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Projector__Awake(Projector_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  UnityEngine_Material_o *pUVar2;
  System_Boolean_array *pSVar3;
  MethodInfo *method_00;
  UnityEngine_Light_o *pUStack_18;
  
  if ((bRam000000000205a10c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edabb8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_GameObject_GetComponent<Light>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Renderer>__);
    bRam000000000205a10c = 1;
  }
  pUVar1 = (__this->fields).projectorPlane;
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              (pUVar1,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8);
    if (pUStack_18 != (UnityEngine_Light_o *)0x0) {
      pUVar2 = UnityEngine_Renderer__get_material
                         ((UnityEngine_Renderer_o *)pUStack_18,(MethodInfo *)0x0);
      pUVar1 = (__this->fields).projectorLight;
      (__this->fields)._material = pUVar2;
      if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                  (pUVar1,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8);
        pUVar1 = (__this->fields).projectorLens;
        (__this->fields)._light = pUStack_18;
        if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                    (pUVar1,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8);
          if (pUStack_18 != (UnityEngine_Light_o *)0x0) {
            pUVar2 = UnityEngine_Renderer__get_material
                               ((UnityEngine_Renderer_o *)pUStack_18,(MethodInfo *)0x0);
            (__this->fields).lensLightOff = pUVar2;
            Projector__HideSlide(__this,method_00);
            pSVar3 = (System_Boolean_array *)il2cpp_codegen_array_new(_DAT_01edabb8,5);
            (__this->fields).super.usedList = pSVar3;
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Projector$$HideSlide  @ VA 0xE2B240 (file offset 0xE27240)
// il2cpp signature: void Projector__HideSlide (Projector_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Projector__HideSlide(Projector_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *pUVar1;
  UnityEngine_Light_o *__this_00;
  UnityEngine_Renderer_o *pUStack_18;
  
  if ((bRam000000000205a10e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Renderer>__);
    bRam000000000205a10e = 1;
  }
  pUVar1 = (__this->fields).projectorPlane;
  if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(pUVar1,false,(MethodInfo *)0x0);
    __this_00 = (__this->fields)._light;
    if (__this_00 != (UnityEngine_Light_o *)0x0) {
      UnityEngine_Behaviour__set_enabled
                ((UnityEngine_Behaviour_o *)__this_00,false,(MethodInfo *)0x0);
      pUVar1 = (__this->fields).projectorLens;
      if (pUVar1 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                  (pUVar1,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8);
        if (pUStack_18 != (UnityEngine_Renderer_o *)0x0) {
          UnityEngine_Renderer__set_material
                    (pUStack_18,(__this->fields).lensLightOff,(MethodInfo *)0x0);
          (__this->fields)._canUse = true;
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Projector$$Operate  @ VA 0xE2B2DC (file offset 0xE272DC)
// il2cpp signature: bool Projector__Operate (Projector_o* __this, InventoryCell_o* item, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Projector__Operate(Projector_o *__this,InventoryCell_o *item,MethodInfo *method)

{
  bool_conflict bVar1;
  
  bVar1 = (__this->fields)._canUse;
  if (bVar1 != false) {
    if (item == (InventoryCell_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    Projector__ShowSlide(__this,(item->fields).name,method);
  }
  return bVar1 != false;
}



// ===== Projector$$ShowSlide  @ VA 0xE2B308 (file offset 0xE27308)
// il2cpp signature: void Projector__ShowSlide (Projector_o* __this, System_String_o* slideName, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Projector__ShowSlide(Projector_o *__this,System_String_o *slideName,MethodInfo *method)

{
  Projector_o *__this_00;
  MethodInfo_1053344 *method_00;
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  UnityEngine_Light_o *__this_01;
  Il2CppObject *pIVar3;
  UnityEngine_Material_o *pUVar4;
  Projector_o *__this_02;
  System_Collections_IEnumerator_o *pSVar5;
  Projector_o *__this_03;
  Projector_o *__this_04;
  Projector_o *__this_05;
  Projector_o *__this_06;
  System_Action_o *action;
  MethodInfo *method_01;
  MethodInfo *pMVar6;
  System_Boolean_array *pSVar7;
  bool_conflict *pbVar8;
  UnityEngine_GameObject_c *pUVar9;
  void *pvVar10;
  Il2CppClass *__this_07;
  System_Func_TSource__bool__o *predicate;
  UnityEngine_Renderer_o *pUStack_38;
  
  if ((bRam000000000205a10d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_All<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Renderer>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Projector_HideSlide__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Projector_<>c_<ShowSlide>b__19_0__);
    il2cpp_codegen_initialize_runtime_metadata(&Projector_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8289);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8298);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8284);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8290);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_11060);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8294);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8297);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8288);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8295);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8299);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8296);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7518);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8285);
    bRam000000000205a10d = 1;
  }
  pUVar2 = (__this->fields).projectorPlane;
  if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e2b8dc;
  UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
  __this_01 = (__this->fields)._light;
  if (__this_01 == (UnityEngine_Light_o *)0x0) goto LAB_00e2b8dc;
  UnityEngine_Behaviour__set_enabled((UnityEngine_Behaviour_o *)__this_01,true,(MethodInfo *)0x0);
  pUVar2 = (__this->fields).projectorLens;
  if (pUVar2 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e2b8dc;
  UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
            (pUVar2,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffc8);
  if (pUStack_38 == (UnityEngine_Renderer_o *)0x0) goto LAB_00e2b8dc;
  UnityEngine_Renderer__set_material(pUStack_38,(__this->fields).lensLightOn,(MethodInfo *)0x0);
  method_00 = _Method_Singleton<GameManager>_get_Instance__;
  (__this->fields)._canUse = false;
  pIVar3 = Singleton<object>__get_Instance(method_00);
  if (pIVar3 == (Il2CppObject *)0x0) goto LAB_00e2b8dc;
  __this_07 = pIVar3[5].klass;
  pUVar2 = UnityEngine_Component__get_gameObject
                     ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_07 == (Il2CppClass *)0x0) goto LAB_00e2b8dc;
  AudioManager__Play((AudioManager_o *)__this_07,_StringLiteral_7518,pUVar2,false,(MethodInfo *)0x0)
  ;
  bVar1 = System_String__op_Equality(slideName,_StringLiteral_8285,(MethodInfo *)0x0);
  if (bVar1) {
    pUVar4 = (__this->fields)._material;
    if (pUVar4 == (UnityEngine_Material_o *)0x0) goto LAB_00e2b8dc;
    pMVar6 = (MethodInfo *)(__this->fields).FilmArmy;
    UnityEngine_Material__SetTexture
              (pUVar4,_StringLiteral_11060,(UnityEngine_Texture_o *)pMVar6,(MethodInfo *)0x0);
    pSVar5 = Projector__ShowMessageToSlide(__this_02,_StringLiteral_8296,5.0,pMVar6);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,pSVar5,(MethodInfo *)0x0);
    pSVar7 = (__this->fields).super.usedList;
    if (pSVar7 == (System_Boolean_array *)0x0) goto LAB_00e2b8dc;
    if ((int)pSVar7->max_length == 0) {
LAB_00e2b8e0:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_index_out_of_range_exception();
    }
    pbVar8 = pSVar7->m_Items;
LAB_00e2b744:
    *pbVar8 = true;
  }
  else {
    bVar1 = System_String__op_Equality(slideName,_StringLiteral_8290,(MethodInfo *)0x0);
    if (bVar1) {
      pUVar4 = (__this->fields)._material;
      if (pUVar4 == (UnityEngine_Material_o *)0x0) goto LAB_00e2b8dc;
      pMVar6 = (MethodInfo *)(__this->fields).FilmTalk;
      UnityEngine_Material__SetTexture
                (pUVar4,_StringLiteral_11060,(UnityEngine_Texture_o *)pMVar6,(MethodInfo *)0x0);
      pSVar5 = Projector__ShowMessageToSlide(__this_03,_StringLiteral_8299,5.0,pMVar6);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,pSVar5,(MethodInfo *)0x0);
      pSVar7 = (__this->fields).super.usedList;
      if (pSVar7 == (System_Boolean_array *)0x0) goto LAB_00e2b8dc;
      if ((pSVar7->max_length & 0xfffffffe) == 0) goto LAB_00e2b8e0;
      pbVar8 = pSVar7->m_Items + 1;
      goto LAB_00e2b744;
    }
    bVar1 = System_String__op_Equality(slideName,_StringLiteral_8284,(MethodInfo *)0x0);
    if (bVar1) {
      pUVar4 = (__this->fields)._material;
      if (pUVar4 == (UnityEngine_Material_o *)0x0) goto LAB_00e2b8dc;
      pMVar6 = (MethodInfo *)(__this->fields).FilmAlarmClock;
      UnityEngine_Material__SetTexture
                (pUVar4,_StringLiteral_11060,(UnityEngine_Texture_o *)pMVar6,(MethodInfo *)0x0);
      pSVar5 = Projector__ShowMessageToSlide(__this_04,_StringLiteral_8295,5.0,pMVar6);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,pSVar5,(MethodInfo *)0x0);
      pSVar7 = (__this->fields).super.usedList;
      if (pSVar7 == (System_Boolean_array *)0x0) goto LAB_00e2b8dc;
      if ((uint)pSVar7->max_length < 3) goto LAB_00e2b8e0;
      pbVar8 = pSVar7->m_Items + 2;
      goto LAB_00e2b744;
    }
    bVar1 = System_String__op_Equality(slideName,_StringLiteral_8289,(MethodInfo *)0x0);
    if (bVar1) {
      pUVar4 = (__this->fields)._material;
      if (pUVar4 == (UnityEngine_Material_o *)0x0) goto LAB_00e2b8dc;
      pMVar6 = (MethodInfo *)(__this->fields).FilmPlate;
      UnityEngine_Material__SetTexture
                (pUVar4,_StringLiteral_11060,(UnityEngine_Texture_o *)pMVar6,(MethodInfo *)0x0);
      pSVar5 = Projector__ShowMessageToSlide(__this_05,_StringLiteral_8297,5.0,pMVar6);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,pSVar5,(MethodInfo *)0x0);
      pSVar7 = (__this->fields).super.usedList;
      if (pSVar7 == (System_Boolean_array *)0x0) goto LAB_00e2b8dc;
      if ((pSVar7->max_length & 0xfffffffc) == 0) goto LAB_00e2b8e0;
      pbVar8 = pSVar7->m_Items + 3;
      goto LAB_00e2b744;
    }
    bVar1 = System_String__op_Equality(slideName,_StringLiteral_8288,(MethodInfo *)0x0);
    if (bVar1) {
      pUVar4 = (__this->fields)._material;
      if (pUVar4 == (UnityEngine_Material_o *)0x0) goto LAB_00e2b8dc;
      pMVar6 = (MethodInfo *)(__this->fields).FilmPills;
      UnityEngine_Material__SetTexture
                (pUVar4,_StringLiteral_11060,(UnityEngine_Texture_o *)pMVar6,(MethodInfo *)0x0);
      pSVar5 = Projector__ShowMessageToSlide(__this_06,_StringLiteral_8298,5.0,pMVar6);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,pSVar5,(MethodInfo *)0x0);
      pSVar7 = (__this->fields).super.usedList;
      if (pSVar7 == (System_Boolean_array *)0x0) goto LAB_00e2b8dc;
      if ((uint)pSVar7->max_length < 5) goto LAB_00e2b8e0;
      pbVar8 = pSVar7->m_Items + 4;
      goto LAB_00e2b744;
    }
  }
  action = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
  System_Action___ctor();
  MonoBehaviourExtention__Invoke
            ((UnityEngine_MonoBehaviour_o *)__this,action,(__this->fields).timeShowSlide,
             (MethodInfo *)0x0);
  pSVar5 = Projector__OnStroboscope(__this,method_01);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,pSVar5,(MethodInfo *)0x0);
  pSVar7 = (__this->fields).super.usedList;
  if (*(int *)(_Projector_<>c_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  predicate = *(System_Func_TSource__bool__o **)(*(long *)(_Projector_<>c_TypeInfo + 0xb8) + 8);
  if (predicate == (System_Func_TSource__bool__o *)0x0) {
    if (*(int *)(_Projector_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    *(System_Func_TSource__bool__o **)(*(long *)(_Projector_<>c_TypeInfo + 0xb8) + 8) = predicate;
  }
  pMVar6 = _Method_System_Linq_Enumerable_All<bool>__;
  bVar1 = System_Linq_Enumerable__All<__Il2CppFullySharedGenericType>
                    ((System_Collections_Generic_IEnumerable_TSource__o *)pSVar7,predicate,
                     (MethodInfo_F18024 *)_Method_System_Linq_Enumerable_All<bool>__);
  if (bVar1) {
    if (*(int *)((long)&(_DAT_01ee0538->fields).lensLightOn + 4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a0ca == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
      cRam000000000205a0ca = '\x01';
    }
    if (*(int *)((long)&(_DAT_01ee0538->fields).lensLightOn + 4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    __this_00 = _DAT_01ee0538;
    pUVar9 = ((_DAT_01ee0538->fields).projectorLight)->klass;
    if ((pUVar9 == (UnityEngine_GameObject_c *)0x0) ||
       (pvVar10 = (pUVar9->_1).this_arg.data, pvVar10 == (void *)0x0)) {
LAB_00e2b8dc:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    *(undefined1 *)((long)pvVar10 + 0x1a) = 1;
    pSVar5 = Projector__ShowMessageToSlide(__this_00,_StringLiteral_8294,22.0,pMVar6);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,pSVar5,(MethodInfo *)0x0);
  }
  return;
}



// ===== Projector$$ShowMessageToSlide  @ VA 0xE2B8E4 (file offset 0xE278E4)
// il2cpp signature: System_Collections_IEnumerator_o* Projector__ShowMessageToSlide (Projector_o* __this, System_String_o* messageName, float duration, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
Projector__ShowMessageToSlide
          (Projector_o *__this,System_String_o *messageName,float duration,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a110 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Projector_<ShowMessageToSlide>d__22_TypeInfo);
    bRam000000000205a110 = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_Projector_<ShowMessageToSlide>d__22_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].monitor = messageName;
  *(float *)&__this_00[2].klass = duration;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Projector$$OnStroboscope  @ VA 0xE2B954 (file offset 0xE27954)
// il2cpp signature: System_Collections_IEnumerator_o* Projector__OnStroboscope (Projector_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * Projector__OnStroboscope(Projector_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a10f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Projector_<OnStroboscope>d__21_TypeInfo);
    bRam000000000205a10f = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_Projector_<OnStroboscope>d__21_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Projector.<OnStroboscope>d__21$$.ctor  @ VA 0xE2B9B4 (file offset 0xE279B4)
// il2cpp signature: void Projector__OnStroboscope_d__21___ctor (Projector__OnStroboscope_d__21_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Projector_<OnStroboscope>d__21___ctor
               (Projector__OnStroboscope_d__21_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Projector.<ShowMessageToSlide>d__22$$.ctor  @ VA 0xE2B9DC (file offset 0xE279DC)
// il2cpp signature: void Projector__ShowMessageToSlide_d__22___ctor (Projector__ShowMessageToSlide_d__22_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Projector_<ShowMessageToSlide>d__22___ctor
               (Projector__ShowMessageToSlide_d__22_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Projector$$.ctor  @ VA 0xE2BA04 (file offset 0xE27A04)
// il2cpp signature: void Projector___ctor (Projector_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Projector___ctor(Projector_o *__this,MethodInfo *method)

{
  int iVar1;
  long lVar2;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a111 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eded50);
    bRam000000000205a111 = 1;
    method = extraout_x1;
  }
  lVar2 = _DAT_01eded50;
  iVar1 = *(int *)(_DAT_01eded50 + 0xe4);
  (__this->fields).endIntensity = 13.0;
  (__this->fields).deltaIntensity = 2.0;
  (__this->fields).timeShowSlide = 15.0;
  (__this->fields).startIntensity = 3.0;
  if (iVar1 == 0) {
    il2cpp_codegen_runtime_class_init(lVar2,method);
  }
  (__this->fields).super.flashingIn = true;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Projector.<>c$$.cctor  @ VA 0xE2BA70 (file offset 0xE27A70)
// il2cpp signature: void Projector___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Projector_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a112 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Projector_<>c_TypeInfo);
    bRam000000000205a112 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_Projector_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_Projector_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== Projector.<>c$$.ctor  @ VA 0xE2BACC (file offset 0xE27ACC)
// il2cpp signature: void Projector___c___ctor (Projector___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Projector_<>c___ctor(Projector___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Projector.<>c$$<ShowSlide>b__19_0  @ VA 0xE2BAD4 (file offset 0xE27AD4)
// il2cpp signature: bool Projector___c___ShowSlide_b__19_0 (Projector___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Projector_<>c__<ShowSlide>b__19_0(Projector___c_o *__this,bool x,MethodInfo *method)

{
  return x;
}



// ===== Projector.<OnStroboscope>d__21$$System.IDisposable.Dispose  @ VA 0xE2BADC (file offset 0xE27ADC)
// il2cpp signature: void Projector__OnStroboscope_d__21__System_IDisposable_Dispose (Projector__OnStroboscope_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Projector_<OnStroboscope>d__21__System_IDisposable_Dispose
               (Projector__OnStroboscope_d__21_o *__this,MethodInfo *method)

{
  return;
}



// ===== Projector.<OnStroboscope>d__21$$MoveNext  @ VA 0xE2BAE0 (file offset 0xE27AE0)
// il2cpp signature: bool Projector__OnStroboscope_d__21__MoveNext (Projector__OnStroboscope_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Projector_<OnStroboscope>d__21__MoveNext
               (Projector__OnStroboscope_d__21_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_Light_o *pUVar2;
  Projector_o *pPVar3;
  float fVar4;
  
  iVar1 = (__this->fields).__1__state;
  pPVar3 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if (pPVar3 == (Projector_o *)0x0) goto LAB_00e2bbdc;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
    (__this->fields)._flag_5__2 = 1;
    if ((pPVar3 == (Projector_o *)0x0) ||
       (pUVar2 = (pPVar3->fields)._light, pUVar2 == (UnityEngine_Light_o *)0x0)) goto LAB_00e2bbdc;
    UnityEngine_Light__set_intensity(pUVar2,(pPVar3->fields).startIntensity,(MethodInfo *)0x0);
  }
  if ((pPVar3->fields)._canUse != false) {
    return false;
  }
  pUVar2 = (pPVar3->fields)._light;
  if (pUVar2 != (UnityEngine_Light_o *)0x0) {
    fVar4 = UnityEngine_Light__get_intensity(pUVar2,(MethodInfo *)0x0);
    UnityEngine_Light__set_intensity
              (pUVar2,fVar4 + (pPVar3->fields).deltaIntensity * (float)(__this->fields)._flag_5__2,
               (MethodInfo *)0x0);
    pUVar2 = (pPVar3->fields)._light;
    if (pUVar2 != (UnityEngine_Light_o *)0x0) {
      fVar4 = UnityEngine_Light__get_intensity(pUVar2,(MethodInfo *)0x0);
      if (fVar4 <= (pPVar3->fields).startIntensity) {
        (__this->fields)._flag_5__2 = 1;
      }
      pUVar2 = (pPVar3->fields)._light;
      if (pUVar2 != (UnityEngine_Light_o *)0x0) {
        fVar4 = UnityEngine_Light__get_intensity(pUVar2,(MethodInfo *)0x0);
        if ((pPVar3->fields).endIntensity <= fVar4) {
          (__this->fields)._flag_5__2 = -1;
        }
        (__this->fields).__2__current = (Il2CppObject *)0x0;
        (__this->fields).__1__state = 1;
        return true;
      }
    }
  }
LAB_00e2bbdc:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Projector.<OnStroboscope>d__21$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE2BBE0 (file offset 0xE27BE0)
// il2cpp signature: Il2CppObject* Projector__OnStroboscope_d__21__System_Collections_Generic_IEnumerator_System_Object__get_Current (Projector__OnStroboscope_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Projector_<OnStroboscope>d__21__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Projector__OnStroboscope_d__21_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Projector.<OnStroboscope>d__21$$System.Collections.IEnumerator.Reset  @ VA 0xE2BBE8 (file offset 0xE27BE8)
// il2cpp signature: void Projector__OnStroboscope_d__21__System_Collections_IEnumerator_Reset (Projector__OnStroboscope_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Projector_<OnStroboscope>d__21__System_Collections_IEnumerator_Reset
               (Projector__OnStroboscope_d__21_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_Projector_<OnStroboscope>d__21_System_Collections_IEnumerator_Reset__);
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Projector.<OnStroboscope>d__21$$System.Collections.IEnumerator.get_Current  @ VA 0xE2BC20 (file offset 0xE27C20)
// il2cpp signature: Il2CppObject* Projector__OnStroboscope_d__21__System_Collections_IEnumerator_get_Current (Projector__OnStroboscope_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Projector_<OnStroboscope>d__21__System_Collections_IEnumerator_get_Current
          (Projector__OnStroboscope_d__21_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Projector.<ShowMessageToSlide>d__22$$System.IDisposable.Dispose  @ VA 0xE2BC28 (file offset 0xE27C28)
// il2cpp signature: void Projector__ShowMessageToSlide_d__22__System_IDisposable_Dispose (Projector__ShowMessageToSlide_d__22_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Projector_<ShowMessageToSlide>d__22__System_IDisposable_Dispose
               (Projector__ShowMessageToSlide_d__22_o *__this,MethodInfo *method)

{
  return;
}



// ===== Projector.<ShowMessageToSlide>d__22$$MoveNext  @ VA 0xE2BC2C (file offset 0xE27C2C)
// il2cpp signature: bool Projector__ShowMessageToSlide_d__22__MoveNext (Projector__ShowMessageToSlide_d__22_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Projector_<ShowMessageToSlide>d__22__MoveNext
               (Projector__ShowMessageToSlide_d__22_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_WaitForSeconds_o *__this_00;
  MethodInfo *extraout_x1;
  float seconds;
  
  if ((bRam000000000205a113 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a113 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    seconds = (__this->fields).duration;
    (__this->fields).__1__state = -1;
    __this_00 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,method);
    UnityEngine_WaitForSeconds___ctor(__this_00,seconds,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_00;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
    if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a0cf == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
      cRam000000000205a0cf = '\x01';
    }
    if (*(int *)(_DAT_01edf848 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8) == (MessageManager_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    MessageManager__ShowBigMessageWithDuration
              ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),
               (__this->fields).messageName,5.0,(MethodInfo *)0x0);
  }
  return iVar1 == 0;
}



// ===== Projector.<ShowMessageToSlide>d__22$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE2BD48 (file offset 0xE27D48)
// il2cpp signature: Il2CppObject* Projector__ShowMessageToSlide_d__22__System_Collections_Generic_IEnumerator_System_Object__get_Current (Projector__ShowMessageToSlide_d__22_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Projector_<ShowMessageToSlide>d__22__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Projector__ShowMessageToSlide_d__22_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Projector.<ShowMessageToSlide>d__22$$System.Collections.IEnumerator.Reset  @ VA 0xE2BD50 (file offset 0xE27D50)
// il2cpp signature: void Projector__ShowMessageToSlide_d__22__System_Collections_IEnumerator_Reset (Projector__ShowMessageToSlide_d__22_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Projector_<ShowMessageToSlide>d__22__System_Collections_IEnumerator_Reset
               (Projector__ShowMessageToSlide_d__22_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_Projector_<ShowMessageToSlide>d__22_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Projector.<ShowMessageToSlide>d__22$$System.Collections.IEnumerator.get_Current  @ VA 0xE2BD88 (file offset 0xE27D88)
// il2cpp signature: Il2CppObject* Projector__ShowMessageToSlide_d__22__System_Collections_IEnumerator_get_Current (Projector__ShowMessageToSlide_d__22_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Projector_<ShowMessageToSlide>d__22__System_Collections_IEnumerator_get_Current
          (Projector__ShowMessageToSlide_d__22_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


