// Ghidra 11.4.2 decompilation of IL2CPP class ClownFootsteps from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ClownFootsteps$$Awake  @ VA 0xE1CBD8 (file offset 0xE18BD8)
// il2cpp signature: void ClownFootsteps__Awake (ClownFootsteps_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ClownFootsteps__Awake(ClownFootsteps_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  UnityEngine_Animator_o *pUStack_18;
  
  if ((bRam000000000205a03c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<Animator>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<AudioSource>__);
    bRam000000000205a03c = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields).footstepsSource;
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              (__this_00,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffe8);
    (__this->fields).audioSource = (UnityEngine_AudioSource_o *)pUStack_18;
    UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
              ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffe8);
    (__this->fields).animator = pUStack_18;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,method);
}



// ===== ClownFootsteps$$Step  @ VA 0xE1CC64 (file offset 0xE18C64)
// il2cpp signature: void ClownFootsteps__Step (ClownFootsteps_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ClownFootsteps__Step(ClownFootsteps_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *pUVar2;
  UnityEngine_Transform_o *__this_00;
  UnityEngine_Object_o *x;
  Il2CppObject *pIVar3;
  long *plVar4;
  UnityEngine_Component_o *pUVar5;
  UnityEngine_AudioClip_o *clip;
  ClownFootsteps_o *__this_01;
  UnityEngine_AudioClip_array *clips;
  MethodInfo *pMVar6;
  long lVar7;
  UnityEngine_AudioSource_o *pUVar8;
  float fVar9;
  float fVar10;
  float fVar11;
  UnityEngine_Vector3_o origin;
  UnityEngine_Vector3_o direction;
  UnityEngine_RaycastHit_o UStack_80;
  
  if ((bRam000000000205a03d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee00d0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6616);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_9671);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6489);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3316);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10536);
    bRam000000000205a03d = 1;
  }
  pUVar2 = (__this->fields).footstepsSource;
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
  if ((pUVar2 != (UnityEngine_GameObject_o *)0x0) &&
     (__this_00 = UnityEngine_GameObject__get_transform(pUVar2,(MethodInfo *)0x0),
     __this_00 != (UnityEngine_Transform_o *)0x0)) {
    origin = UnityEngine_Transform__get_position(__this_00,(MethodInfo *)0x0);
    if (cRam000000000205a0ce == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
      cRam000000000205a0ce = '\x01';
    }
    lVar7 = *(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8);
    fVar9 = *(float *)(lVar7 + 0x18);
    fVar10 = *(float *)(lVar7 + 0x1c);
    fVar11 = *(float *)(lVar7 + 0x20);
    if (*(int *)(_DAT_01ee00d0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    direction.fields.y = -fVar10;
    direction.fields.x = -fVar9;
    direction.fields.z = -fVar11;
    UnityEngine_Physics__Raycast(origin,direction,&UStack_80,(MethodInfo *)0x0);
    x = (UnityEngine_Object_o *)UnityEngine_RaycastHit__get_collider(&UStack_80,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
    }
    bVar1 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    pUVar8 = (__this->fields).audioSource;
    pIVar3 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((((pIVar3 != (Il2CppObject *)0x0) && (pIVar3[4].monitor != (void *)0x0)) &&
        (lVar7 = *(long *)((long)pIVar3[4].monitor + 0x18), lVar7 != 0)) &&
       ((plVar4 = *(long **)(lVar7 + 0x80), plVar4 != (long *)0x0 &&
        (fVar9 = (float)(**(code **)(*plVar4 + 0x198))(plVar4,*(undefined8 *)(*plVar4 + 0x1a0)),
        pUVar8 != (UnityEngine_AudioSource_o *)0x0)))) {
      UnityEngine_AudioSource__set_maxDistance(pUVar8,fVar9,(MethodInfo *)0x0);
      pUVar5 = (UnityEngine_Component_o *)
               UnityEngine_RaycastHit__get_collider(&UStack_80,(MethodInfo *)0x0);
      if ((pUVar5 != (UnityEngine_Component_o *)0x0) &&
         (pUVar2 = UnityEngine_Component__get_gameObject(pUVar5,(MethodInfo *)0x0),
         pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
        pMVar6 = (MethodInfo *)0x0;
        bVar1 = UnityEngine_GameObject__CompareTag(pUVar2,_StringLiteral_3316,(MethodInfo *)0x0);
        if (bVar1) {
          clip = ClownFootsteps__GetRandomClip
                           ((ClownFootsteps_o *)(ulong)bVar1,(__this->fields).clipsConcrete,pMVar6);
          pUVar8 = (__this->fields).audioSource;
          if (pUVar8 == (UnityEngine_AudioSource_o *)0x0) goto LAB_00e1cfc8;
          UnityEngine_AudioSource__set_pitch(pUVar8,(__this->fields).pitch,(MethodInfo *)0x0);
          pUVar8 = (__this->fields).audioSource;
        }
        else {
          pUVar5 = (UnityEngine_Component_o *)
                   UnityEngine_RaycastHit__get_collider(&UStack_80,(MethodInfo *)0x0);
          if ((pUVar5 == (UnityEngine_Component_o *)0x0) ||
             (pUVar2 = UnityEngine_Component__get_gameObject(pUVar5,(MethodInfo *)0x0),
             pUVar2 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e1cfc8;
          pMVar6 = (MethodInfo *)0x0;
          bVar1 = UnityEngine_GameObject__CompareTag(pUVar2,_StringLiteral_6616,(MethodInfo *)0x0);
          __this_01 = (ClownFootsteps_o *)(ulong)bVar1;
          if (bVar1) {
            clips = (__this->fields).clipsMud;
          }
          else {
            pUVar5 = (UnityEngine_Component_o *)
                     UnityEngine_RaycastHit__get_collider(&UStack_80,(MethodInfo *)0x0);
            if ((pUVar5 == (UnityEngine_Component_o *)0x0) ||
               (pUVar2 = UnityEngine_Component__get_gameObject(pUVar5,(MethodInfo *)0x0),
               pUVar2 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e1cfc8;
            pMVar6 = (MethodInfo *)0x0;
            bVar1 = UnityEngine_GameObject__CompareTag(pUVar2,_StringLiteral_6489,(MethodInfo *)0x0)
            ;
            __this_01 = (ClownFootsteps_o *)(ulong)bVar1;
            if (bVar1) {
              clips = (__this->fields).clipsMetal;
            }
            else {
              pUVar5 = (UnityEngine_Component_o *)
                       UnityEngine_RaycastHit__get_collider(&UStack_80,(MethodInfo *)0x0);
              if ((pUVar5 == (UnityEngine_Component_o *)0x0) ||
                 (pUVar2 = UnityEngine_Component__get_gameObject(pUVar5,(MethodInfo *)0x0),
                 pUVar2 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e1cfc8;
              pMVar6 = (MethodInfo *)0x0;
              bVar1 = UnityEngine_GameObject__CompareTag
                                (pUVar2,_StringLiteral_10536,(MethodInfo *)0x0);
              __this_01 = (ClownFootsteps_o *)(ulong)bVar1;
              if (bVar1) {
                clips = (__this->fields).clipsWood;
              }
              else {
                pUVar5 = (UnityEngine_Component_o *)
                         UnityEngine_RaycastHit__get_collider(&UStack_80,(MethodInfo *)0x0);
                if ((pUVar5 == (UnityEngine_Component_o *)0x0) ||
                   (pUVar2 = UnityEngine_Component__get_gameObject(pUVar5,(MethodInfo *)0x0),
                   pUVar2 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e1cfc8;
                pMVar6 = (MethodInfo *)0x0;
                bVar1 = UnityEngine_GameObject__CompareTag
                                  (pUVar2,_StringLiteral_9671,(MethodInfo *)0x0);
                __this_01 = (ClownFootsteps_o *)(ulong)bVar1;
                if (bVar1) {
                  clips = (__this->fields).clipsTrash;
                }
                else {
                  clips = (__this->fields).clipsConcrete;
                }
              }
            }
          }
          clip = ClownFootsteps__GetRandomClip(__this_01,clips,pMVar6);
          pUVar8 = (__this->fields).audioSource;
        }
        if (pUVar8 != (UnityEngine_AudioSource_o *)0x0) {
          UnityEngine_AudioSource__PlayOneShot(pUVar8,clip,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
LAB_00e1cfc8:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== ClownFootsteps$$GetRandomClip  @ VA 0xE1CFCC (file offset 0xE18FCC)
// il2cpp signature: UnityEngine_AudioClip_o* ClownFootsteps__GetRandomClip (ClownFootsteps_o* __this, UnityEngine_AudioClip_array* clips, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_AudioClip_o *
ClownFootsteps__GetRandomClip
          (ClownFootsteps_o *__this,UnityEngine_AudioClip_array *clips,MethodInfo *method)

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



// ===== ClownFootsteps$$.ctor  @ VA 0xE1D00C (file offset 0xE1900C)
// il2cpp signature: void ClownFootsteps___ctor (ClownFootsteps_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ClownFootsteps___ctor(ClownFootsteps_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


