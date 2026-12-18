// Ghidra 11.4.2 decompilation of IL2CPP class InteractTouch from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== InteractTouch$$GetRaycastHit  @ VA 0xE5693C (file offset 0xE5293C)
// il2cpp signature: UnityEngine_RaycastHit_o InteractTouch__GetRaycastHit (InteractTouch_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InteractTouch__GetRaycastHit
               (UnityEngine_RaycastHit_o *__return_storage_ptr__,InteractTouch_o *__this,
               MethodInfo *method)

{
  int iVar1;
  int iVar2;
  UnityEngine_Camera_o *pUVar3;
  UnityEngine_Transform_o *__this_00;
  float fVar4;
  UnityEngine_Vector3_o UVar5;
  UnityEngine_Vector3_o dir;
  UnityEngine_Ray_o UStack_e0;
  UnityEngine_Ray_o UStack_c8;
  UnityEngine_RaycastHit_o UStack_b0;
  UnityEngine_Vector3_Fields UStack_80;
  
  if ((bRam000000000205a2eb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee00d0);
    bRam000000000205a2eb = 1;
  }
  UStack_80.z = 0.0;
  UStack_80.x = 0.0;
  UStack_80.y = 0.0;
  UStack_b0.fields.m_UV.fields.y = 0.0;
  UStack_b0.fields.m_Collider = 0;
  UStack_b0.fields.m_UV.fields.x = 0.0;
  UStack_b0.fields.m_Point.fields.z = 0.0;
  UStack_b0.fields.m_Normal.fields.x = 0.0;
  UStack_b0.fields.m_Point.fields.x = 0.0;
  UStack_b0.fields.m_Point.fields.y = 0.0;
  UStack_b0.fields.m_FaceID = 0;
  UStack_b0.fields.m_Distance = 0.0;
  UStack_b0.fields.m_Normal.fields.y = 0.0;
  UStack_b0.fields.m_Normal.fields.z = 0.0;
  pUVar3 = UnityEngine_Camera__get_main((MethodInfo *)0x0);
  if (pUVar3 != (UnityEngine_Camera_o *)0x0) {
    iVar1 = UnityEngine_Camera__get_pixelWidth(pUVar3,(MethodInfo *)0x0);
    pUVar3 = UnityEngine_Camera__get_main((MethodInfo *)0x0);
    if (pUVar3 != (UnityEngine_Camera_o *)0x0) {
      iVar2 = UnityEngine_Camera__get_pixelHeight(pUVar3,(MethodInfo *)0x0);
      pUVar3 = UnityEngine_Camera__get_main((MethodInfo *)0x0);
      if (pUVar3 != (UnityEngine_Camera_o *)0x0) {
        if (iVar2 < 0) {
          iVar2 = iVar2 + 1;
        }
        if (iVar1 < 0) {
          iVar1 = iVar1 + 1;
        }
        UVar5.fields.y = (float)(iVar2 >> 1);
        UVar5.fields.x = (float)(iVar1 >> 1);
        UVar5.fields.z = 0.0;
        UnityEngine_Camera__ScreenPointToRay(&UStack_c8,pUVar3,UVar5,(MethodInfo *)0x0);
        UStack_80.x = UStack_c8.fields.m_Origin.fields.x;
        UStack_80.y = UStack_c8.fields.m_Origin.fields.y;
        UStack_80.z = UStack_c8.fields.m_Origin.fields.z;
        pUVar3 = UnityEngine_Camera__get_main((MethodInfo *)0x0);
        if ((pUVar3 != (UnityEngine_Camera_o *)0x0) &&
           (__this_00 = UnityEngine_Component__get_transform
                                  ((UnityEngine_Component_o *)pUVar3,(MethodInfo *)0x0),
           __this_00 != (UnityEngine_Transform_o *)0x0)) {
          UVar5 = UnityEngine_Transform__get_position(__this_00,(MethodInfo *)0x0);
          fVar4 = (__this->fields).super.maxDistanceToInteract;
          if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          dir.fields.y = UStack_c8.fields.m_Direction.fields.y * fVar4;
          dir.fields.x = UStack_c8.fields.m_Direction.fields.x * fVar4;
          dir.fields.z = UStack_c8.fields.m_Direction.fields.z * fVar4;
          UnityEngine_Debug__DrawRay(UVar5,dir,(MethodInfo *)0x0);
          fVar4 = (__this->fields).super.maxDistanceToInteract;
          if (*(int *)(_DAT_01ee00d0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          UStack_e0.fields.m_Direction.fields.x = UStack_c8.fields.m_Direction.fields.x;
          UStack_e0.fields.m_Direction.fields.y = UStack_c8.fields.m_Direction.fields.y;
          UStack_e0.fields.m_Origin.fields.x = UStack_80.x;
          UStack_e0.fields.m_Origin.fields.y = UStack_80.y;
          UStack_e0.fields.m_Origin.fields.z = UStack_80.z;
          UStack_e0.fields.m_Direction.fields.z = UStack_c8.fields.m_Direction.fields.z;
          UnityEngine_Physics__Raycast(&UStack_e0,&UStack_b0,fVar4,(MethodInfo *)0x0);
          *(undefined8 *)&(__return_storage_ptr__->fields).m_Point.fields.z = UStack_b0.fields._8_8_
          ;
          (__return_storage_ptr__->fields).m_Point.fields.x = UStack_b0.fields.m_Point.fields.x;
          (__return_storage_ptr__->fields).m_Point.fields.y = UStack_b0.fields.m_Point.fields.y;
          (__return_storage_ptr__->fields).m_FaceID = UStack_b0.fields.m_FaceID;
          (__return_storage_ptr__->fields).m_Distance = UStack_b0.fields.m_Distance;
          (__return_storage_ptr__->fields).m_Normal.fields.y = UStack_b0.fields.m_Normal.fields.y;
          (__return_storage_ptr__->fields).m_Normal.fields.z = UStack_b0.fields.m_Normal.fields.z;
          *(undefined8 *)&(__return_storage_ptr__->fields).m_UV.fields.y = UStack_b0.fields._36_8_;
          (__return_storage_ptr__->fields).m_Distance = UStack_b0.fields.m_Distance;
          (__return_storage_ptr__->fields).m_UV.fields.x = UStack_b0.fields.m_UV.fields.x;
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== InteractTouch$$.ctor  @ VA 0xE56B2C (file offset 0xE52B2C)
// il2cpp signature: void InteractTouch___ctor (InteractTouch_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InteractTouch___ctor(InteractTouch_o *__this,MethodInfo *method)

{
  (__this->fields).super.maxDistanceToInteract = 1.5;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


