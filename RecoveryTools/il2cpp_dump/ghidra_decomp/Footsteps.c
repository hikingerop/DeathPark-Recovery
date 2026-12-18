// Ghidra 11.4.2 decompilation of IL2CPP class Footsteps from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Footsteps$$Awake  @ VA 0xE3868C (file offset 0xE3468C)
// il2cpp signature: void Footsteps__Awake (Footsteps_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Footsteps__Awake(Footsteps_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  Player_o *pPStack_18;
  
  if ((bRam000000000205a1b0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Player>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<AudioSource>__);
    bRam000000000205a1b0 = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields).footstepsSource;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              (__this_00,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8);
    (__this->fields).audioSource = (UnityEngine_AudioSource_o *)pPStack_18;
    UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
              ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffe8);
    (__this->fields).player = pPStack_18;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,method);
}



// ===== Footsteps$$SelectSound  @ VA 0xE38718 (file offset 0xE34718)
// il2cpp signature: void Footsteps__SelectSound (Footsteps_o* __this, UnityEngine_RaycastHit_o hit, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Footsteps__SelectSound(Footsteps_o *__this,UnityEngine_RaycastHit_o *hit,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Component_o *pUVar2;
  UnityEngine_GameObject_o *pUVar3;
  UnityEngine_AudioClip_o *clip;
  UnityEngine_AudioSource_o *pUVar4;
  UnityEngine_AudioClip_array *clips;
  MethodInfo *pMVar5;
  Player_o *pPVar6;
  float fVar7;
  Footsteps_o *__this_00;
  
  if ((bRam000000000205a1b1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6616);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10361);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_9671);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6489);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3316);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10536);
    bRam000000000205a1b1 = 1;
  }
  pUVar2 = (UnityEngine_Component_o *)UnityEngine_RaycastHit__get_collider(hit,(MethodInfo *)0x0);
  if ((pUVar2 == (UnityEngine_Component_o *)0x0) ||
     (pUVar3 = UnityEngine_Component__get_gameObject(pUVar2,(MethodInfo *)0x0),
     pUVar3 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e38990;
  pMVar5 = (MethodInfo *)0x0;
  bVar1 = UnityEngine_GameObject__CompareTag(pUVar3,_StringLiteral_3316,(MethodInfo *)0x0);
  __this_00 = (Footsteps_o *)(ulong)bVar1;
  if (bVar1) {
    clips = (__this->fields).clipsConcrete;
LAB_00e388ac:
    clip = Footsteps__GetRandomClip(__this_00,clips,pMVar5);
    pPVar6 = (__this->fields).player;
    if ((pPVar6 == (Player_o *)0x0) ||
       (pUVar4 = (__this->fields).audioSource, pUVar4 == (UnityEngine_AudioSource_o *)0x0))
    goto LAB_00e38990;
    fVar7 = (pPVar6->fields).horizontalSpeed / 6.0;
LAB_00e388d0:
    UnityEngine_AudioSource__set_volume(pUVar4,fVar7,(MethodInfo *)0x0);
    pUVar4 = (__this->fields).audioSource;
  }
  else {
    pUVar2 = (UnityEngine_Component_o *)UnityEngine_RaycastHit__get_collider(hit,(MethodInfo *)0x0);
    if ((pUVar2 == (UnityEngine_Component_o *)0x0) ||
       (pUVar3 = UnityEngine_Component__get_gameObject(pUVar2,(MethodInfo *)0x0),
       pUVar3 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e38990;
    pMVar5 = (MethodInfo *)0x0;
    bVar1 = UnityEngine_GameObject__CompareTag(pUVar3,_StringLiteral_6616,(MethodInfo *)0x0);
    __this_00 = (Footsteps_o *)(ulong)bVar1;
    if (bVar1) {
      clips = (__this->fields).clipsMud;
      goto LAB_00e388ac;
    }
    pUVar2 = (UnityEngine_Component_o *)UnityEngine_RaycastHit__get_collider(hit,(MethodInfo *)0x0);
    if ((pUVar2 == (UnityEngine_Component_o *)0x0) ||
       (pUVar3 = UnityEngine_Component__get_gameObject(pUVar2,(MethodInfo *)0x0),
       pUVar3 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e38990;
    pMVar5 = (MethodInfo *)0x0;
    bVar1 = UnityEngine_GameObject__CompareTag(pUVar3,_StringLiteral_6489,(MethodInfo *)0x0);
    __this_00 = (Footsteps_o *)(ulong)bVar1;
    if (bVar1) {
      clips = (__this->fields).clipsMetal;
      goto LAB_00e388ac;
    }
    pUVar2 = (UnityEngine_Component_o *)UnityEngine_RaycastHit__get_collider(hit,(MethodInfo *)0x0);
    if ((pUVar2 == (UnityEngine_Component_o *)0x0) ||
       (pUVar3 = UnityEngine_Component__get_gameObject(pUVar2,(MethodInfo *)0x0),
       pUVar3 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e38990;
    pMVar5 = (MethodInfo *)0x0;
    bVar1 = UnityEngine_GameObject__CompareTag(pUVar3,_StringLiteral_10536,(MethodInfo *)0x0);
    __this_00 = (Footsteps_o *)(ulong)bVar1;
    if (bVar1) {
      clips = (__this->fields).clipsWood;
      goto LAB_00e388ac;
    }
    pUVar2 = (UnityEngine_Component_o *)UnityEngine_RaycastHit__get_collider(hit,(MethodInfo *)0x0);
    if ((pUVar2 == (UnityEngine_Component_o *)0x0) ||
       (pUVar3 = UnityEngine_Component__get_gameObject(pUVar2,(MethodInfo *)0x0),
       pUVar3 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e38990;
    pMVar5 = (MethodInfo *)0x0;
    bVar1 = UnityEngine_GameObject__CompareTag(pUVar3,_StringLiteral_9671,(MethodInfo *)0x0);
    __this_00 = (Footsteps_o *)(ulong)bVar1;
    if (bVar1) {
      clips = (__this->fields).clipsTrash;
      goto LAB_00e388ac;
    }
    pUVar2 = (UnityEngine_Component_o *)UnityEngine_RaycastHit__get_collider(hit,(MethodInfo *)0x0);
    if ((pUVar2 == (UnityEngine_Component_o *)0x0) ||
       (pUVar3 = UnityEngine_Component__get_gameObject(pUVar2,(MethodInfo *)0x0),
       pUVar3 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e38990;
    pMVar5 = (MethodInfo *)0x0;
    bVar1 = UnityEngine_GameObject__CompareTag(pUVar3,_StringLiteral_10361,(MethodInfo *)0x0);
    if (!bVar1) {
      clip = Footsteps__GetRandomClip
                       ((Footsteps_o *)(ulong)bVar1,(__this->fields).clipsConcrete,pMVar5);
      pPVar6 = (__this->fields).player;
      if ((pPVar6 == (Player_o *)0x0) ||
         (pUVar4 = (__this->fields).audioSource, pUVar4 == (UnityEngine_AudioSource_o *)0x0))
      goto LAB_00e38990;
      fVar7 = (pPVar6->fields).horizontalSpeed / 6.0 + 0.3;
      goto LAB_00e388d0;
    }
    clip = Footsteps__GetRandomClip
                     ((Footsteps_o *)(ulong)bVar1,(__this->fields)._lipsVentilationHand,pMVar5);
    pUVar4 = (__this->fields).audioSource;
  }
  if (pUVar4 != (UnityEngine_AudioSource_o *)0x0) {
    fVar7 = UnityEngine_AudioSource__get_volume(pUVar4,(MethodInfo *)0x0);
    pUVar4 = (__this->fields).audioSource;
    (__this->fields).level = fVar7;
    if (pUVar4 != (UnityEngine_AudioSource_o *)0x0) {
      UnityEngine_AudioSource__PlayOneShot(pUVar4,clip,(MethodInfo *)0x0);
      return;
    }
  }
LAB_00e38990:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Footsteps$$GetRandomClip  @ VA 0xE38994 (file offset 0xE34994)
// il2cpp signature: UnityEngine_AudioClip_o* Footsteps__GetRandomClip (Footsteps_o* __this, UnityEngine_AudioClip_array* clips, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_AudioClip_o *
Footsteps__GetRandomClip(Footsteps_o *__this,UnityEngine_AudioClip_array *clips,MethodInfo *method)

{
  uint uVar1;
  
  if (clips == (UnityEngine_AudioClip_array *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  uVar1 = UnityEngine_Random__Range(0,(int32_t)clips->max_length,(MethodInfo *)0x0);
  if (uVar1 < (uint)clips->max_length) {
    return clips->m_Items[(int)uVar1];
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_index_out_of_range_exception();
}



// ===== Footsteps$$Step  @ VA 0xE389D4 (file offset 0xE349D4)
// il2cpp signature: void Footsteps__Step (Footsteps_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Footsteps__Step(Footsteps_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Transform_o *__this_00;
  UnityEngine_Object_o *x;
  MethodInfo *method_00;
  long lVar2;
  float fVar3;
  float fVar4;
  float fVar5;
  UnityEngine_Vector3_o origin;
  UnityEngine_Vector3_o direction;
  UnityEngine_RaycastHit_o UStack_b0;
  UnityEngine_RaycastHit_o UStack_80;
  
  if ((bRam000000000205a1b2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee00d0);
    bRam000000000205a1b2 = 1;
  }
  UStack_80.fields.m_UV.fields.y = 0.0;
  UStack_80.fields.m_Collider = 0;
  UStack_80.fields.m_UV.fields.x = 0.0;
  UStack_80.fields.m_Point.fields.z = 0.0;
  UStack_80.fields.m_Normal.fields.x = 0.0;
  UStack_80.fields.m_Point.fields.x = 0.0;
  UStack_80.fields.m_Point.fields.y = 0.0;
  UStack_80.fields.m_FaceID = 0;
  UStack_80.fields.m_Distance = 0.0;
  UStack_80.fields.m_Normal.fields.y = 0.0;
  UStack_80.fields.m_Normal.fields.z = 0.0;
  __this_00 = UnityEngine_Component__get_transform
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 != (UnityEngine_Transform_o *)0x0) {
    origin = UnityEngine_Transform__get_position(__this_00,(MethodInfo *)0x0);
    if (cRam000000000205a0ce == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
      cRam000000000205a0ce = '\x01';
    }
    lVar2 = *(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8);
    fVar3 = *(float *)(lVar2 + 0x18);
    fVar4 = *(float *)(lVar2 + 0x1c);
    fVar5 = *(float *)(lVar2 + 0x20);
    if (*(int *)(_DAT_01ee00d0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    direction.fields.y = -fVar4;
    direction.fields.x = -fVar3;
    direction.fields.z = -fVar5;
    UnityEngine_Physics__Raycast(origin,direction,&UStack_80,(MethodInfo *)0x0);
    x = (UnityEngine_Object_o *)UnityEngine_RaycastHit__get_collider(&UStack_80,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
    }
    method_00 = (MethodInfo *)0x0;
    bVar1 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if (bVar1) {
      UStack_b0.fields.m_Point.fields.z = UStack_80.fields.m_Point.fields.z;
      UStack_b0.fields.m_Normal.fields.x = UStack_80.fields.m_Normal.fields.x;
      UStack_b0.fields.m_Point.fields.x = UStack_80.fields.m_Point.fields.x;
      UStack_b0.fields.m_Point.fields.y = UStack_80.fields.m_Point.fields.y;
      UStack_b0.fields.m_FaceID = UStack_80.fields.m_FaceID;
      UStack_b0.fields.m_Normal.fields.y = UStack_80.fields.m_Normal.fields.y;
      UStack_b0.fields.m_Normal.fields.z = UStack_80.fields.m_Normal.fields.z;
      UStack_b0.fields.m_UV.fields.y = UStack_80.fields.m_UV.fields.y;
      UStack_b0.fields.m_Collider = UStack_80.fields.m_Collider;
      UStack_b0.fields.m_Distance = UStack_80.fields.m_Distance;
      UStack_b0.fields.m_UV.fields.x = UStack_80.fields.m_UV.fields.x;
      Footsteps__SelectSound(__this,&UStack_b0,method_00);
    }
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Footsteps$$SitStep  @ VA 0xE38B48 (file offset 0xE34B48)
// il2cpp signature: void Footsteps__SitStep (Footsteps_o* __this, int32_t i, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Footsteps__SitStep(Footsteps_o *__this,int32_t i,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Transform_o *__this_00;
  UnityEngine_Object_o *x;
  UnityEngine_Component_o *pUVar2;
  UnityEngine_GameObject_o *pUVar3;
  UnityEngine_AudioClip_o *clip;
  UnityEngine_AudioClip_array *clips;
  MethodInfo *pMVar4;
  long lVar5;
  UnityEngine_AudioSource_o *pUVar6;
  Player_o *pPVar7;
  float fVar8;
  float fVar9;
  float fVar10;
  UnityEngine_Vector3_o origin;
  UnityEngine_Vector3_o direction;
  UnityEngine_RaycastHit_o UStack_90;
  
  if ((bRam000000000205a1b3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee00d0);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6616);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10361);
    bRam000000000205a1b3 = 1;
  }
  UStack_90.fields.m_UV.fields.y = 0.0;
  UStack_90.fields.m_Collider = 0;
  UStack_90.fields.m_UV.fields.x = 0.0;
  UStack_90.fields.m_Point.fields.z = 0.0;
  UStack_90.fields.m_Normal.fields.x = 0.0;
  UStack_90.fields.m_Point.fields.x = 0.0;
  UStack_90.fields.m_Point.fields.y = 0.0;
  UStack_90.fields.m_FaceID = 0;
  UStack_90.fields.m_Distance = 0.0;
  UStack_90.fields.m_Normal.fields.y = 0.0;
  UStack_90.fields.m_Normal.fields.z = 0.0;
  __this_00 = UnityEngine_Component__get_transform
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 == (UnityEngine_Transform_o *)0x0) goto LAB_00e38e24;
  origin = UnityEngine_Transform__get_position(__this_00,(MethodInfo *)0x0);
  if (cRam000000000205a0ce == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
    cRam000000000205a0ce = '\x01';
  }
  lVar5 = *(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8);
  fVar8 = *(float *)(lVar5 + 0x18);
  fVar9 = *(float *)(lVar5 + 0x1c);
  fVar10 = *(float *)(lVar5 + 0x20);
  if (*(int *)(_DAT_01ee00d0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  direction.fields.y = -fVar9;
  direction.fields.x = -fVar8;
  direction.fields.z = -fVar10;
  UnityEngine_Physics__Raycast(origin,direction,&UStack_90,(MethodInfo *)0x0);
  x = (UnityEngine_Object_o *)UnityEngine_RaycastHit__get_collider(&UStack_90,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
  }
  bVar1 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (!bVar1) {
    return;
  }
  pUVar2 = (UnityEngine_Component_o *)
           UnityEngine_RaycastHit__get_collider(&UStack_90,(MethodInfo *)0x0);
  if ((pUVar2 == (UnityEngine_Component_o *)0x0) ||
     (pUVar3 = UnityEngine_Component__get_gameObject(pUVar2,(MethodInfo *)0x0),
     pUVar3 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e38e24;
  pMVar4 = (MethodInfo *)0x0;
  bVar1 = UnityEngine_GameObject__CompareTag(pUVar3,_StringLiteral_10361,(MethodInfo *)0x0);
  if (bVar1) {
    if (i == 1) {
      clip = Footsteps__GetRandomClip
                       ((Footsteps_o *)(ulong)bVar1,(__this->fields)._lipsVentilationHand,pMVar4);
      pUVar6 = (__this->fields).audioSource;
      if (pUVar6 == (UnityEngine_AudioSource_o *)0x0) goto LAB_00e38e24;
      fVar8 = 0.4;
    }
    else {
      clip = Footsteps__GetRandomClip
                       ((Footsteps_o *)(ulong)bVar1,(__this->fields)._lipsVentilationFoot,pMVar4);
      pPVar7 = (__this->fields).player;
      if ((pPVar7 == (Player_o *)0x0) ||
         (pUVar6 = (__this->fields).audioSource, pUVar6 == (UnityEngine_AudioSource_o *)0x0))
      goto LAB_00e38e24;
      fVar8 = (pPVar7->fields).horizontalSpeed / 6.0 + 0.3;
    }
  }
  else {
    pUVar2 = (UnityEngine_Component_o *)
             UnityEngine_RaycastHit__get_collider(&UStack_90,(MethodInfo *)0x0);
    if ((pUVar2 == (UnityEngine_Component_o *)0x0) ||
       (pUVar3 = UnityEngine_Component__get_gameObject(pUVar2,(MethodInfo *)0x0),
       pUVar3 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e38e24;
    pMVar4 = (MethodInfo *)0x0;
    bVar1 = UnityEngine_GameObject__CompareTag(pUVar3,_StringLiteral_6616,(MethodInfo *)0x0);
    if (bVar1) {
      clips = (__this->fields).clipsMud;
    }
    else {
      if (i == 1) {
        clip = Footsteps__GetRandomClip
                         ((Footsteps_o *)(ulong)bVar1,(__this->fields)._lipsSitHand,pMVar4);
        pUVar6 = (__this->fields).audioSource;
        if (pUVar6 == (UnityEngine_AudioSource_o *)0x0) goto LAB_00e38e24;
        fVar8 = 0.35;
        goto LAB_00e38dd4;
      }
      clips = (__this->fields).clipsTrash;
    }
    clip = Footsteps__GetRandomClip((Footsteps_o *)(ulong)bVar1,clips,pMVar4);
    pPVar7 = (__this->fields).player;
    if ((pPVar7 == (Player_o *)0x0) ||
       (pUVar6 = (__this->fields).audioSource, pUVar6 == (UnityEngine_AudioSource_o *)0x0))
    goto LAB_00e38e24;
    fVar8 = ((pPVar7->fields).horizontalSpeed / 6.0 + 0.3) * 0.3;
  }
LAB_00e38dd4:
  UnityEngine_AudioSource__set_volume(pUVar6,fVar8,(MethodInfo *)0x0);
  pUVar6 = (__this->fields).audioSource;
  if (pUVar6 != (UnityEngine_AudioSource_o *)0x0) {
    fVar8 = UnityEngine_AudioSource__get_volume(pUVar6,(MethodInfo *)0x0);
    pUVar6 = (__this->fields).audioSource;
    (__this->fields).level = fVar8;
    if (pUVar6 != (UnityEngine_AudioSource_o *)0x0) {
      UnityEngine_AudioSource__PlayOneShot(pUVar6,clip,(MethodInfo *)0x0);
      return;
    }
  }
LAB_00e38e24:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Footsteps$$.ctor  @ VA 0xE38E28 (file offset 0xE34E28)
// il2cpp signature: void Footsteps___ctor (Footsteps_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Footsteps___ctor(Footsteps_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


