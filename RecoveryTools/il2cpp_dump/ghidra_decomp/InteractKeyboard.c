// Ghidra 11.4.2 decompilation of IL2CPP class InteractKeyboard from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== InteractKeyboard$$GetRaycastHit  @ VA 0xE56784 (file offset 0xE52784)
// il2cpp signature: UnityEngine_RaycastHit_o InteractKeyboard__GetRaycastHit (InteractKeyboard_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InteractKeyboard__GetRaycastHit
               (UnityEngine_RaycastHit_o *__return_storage_ptr__,InteractKeyboard_o *__this,
               MethodInfo *method)

{
  UnityEngine_Camera_o *pUVar1;
  UnityEngine_Transform_o *pUVar2;
  float fVar3;
  UnityEngine_Vector3_o UVar4;
  UnityEngine_Vector3_o dir;
  UnityEngine_Vector3_o direction;
  UnityEngine_Ray_o UStack_a8;
  UnityEngine_RaycastHit_o UStack_90;
  
  if ((bRam000000000205a2ea & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee00d0);
    bRam000000000205a2ea = 1;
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
  pUVar1 = UnityEngine_Camera__get_main((MethodInfo *)0x0);
  UVar4 = UnityEngine_Input__get_mousePosition((MethodInfo *)0x0);
  if (pUVar1 != (UnityEngine_Camera_o *)0x0) {
    UnityEngine_Camera__ScreenPointToRay(&UStack_a8,pUVar1,UVar4,(MethodInfo *)0x0);
    pUVar1 = UnityEngine_Camera__get_main((MethodInfo *)0x0);
    if ((pUVar1 != (UnityEngine_Camera_o *)0x0) &&
       (pUVar2 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)pUVar1,(MethodInfo *)0x0),
       pUVar2 != (UnityEngine_Transform_o *)0x0)) {
      UVar4 = UnityEngine_Transform__get_position(pUVar2,(MethodInfo *)0x0);
      fVar3 = (__this->fields).super.maxDistanceToInteract;
      if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      dir.fields.y = UStack_a8.fields.m_Direction.fields.y * fVar3;
      dir.fields.x = UStack_a8.fields.m_Direction.fields.x * fVar3;
      dir.fields.z = UStack_a8.fields.m_Direction.fields.z * fVar3;
      UnityEngine_Debug__DrawRay(UVar4,dir,(MethodInfo *)0x0);
      pUVar1 = UnityEngine_Camera__get_main((MethodInfo *)0x0);
      if ((pUVar1 != (UnityEngine_Camera_o *)0x0) &&
         (pUVar2 = UnityEngine_Component__get_transform
                             ((UnityEngine_Component_o *)pUVar1,(MethodInfo *)0x0),
         pUVar2 != (UnityEngine_Transform_o *)0x0)) {
        UVar4 = UnityEngine_Transform__get_position(pUVar2,(MethodInfo *)0x0);
        fVar3 = (__this->fields).super.maxDistanceToInteract;
        if (*(int *)(_DAT_01ee00d0 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        direction.fields.y = UStack_a8.fields.m_Direction.fields.y;
        direction.fields.x = UStack_a8.fields.m_Direction.fields.x;
        direction.fields.z = UStack_a8.fields.m_Direction.fields.z;
        UnityEngine_Physics__Raycast(UVar4,direction,&UStack_90,fVar3,(MethodInfo *)0x0);
        *(undefined8 *)&(__return_storage_ptr__->fields).m_Point.fields.z = UStack_90.fields._8_8_;
        (__return_storage_ptr__->fields).m_Point.fields.x = UStack_90.fields.m_Point.fields.x;
        (__return_storage_ptr__->fields).m_Point.fields.y = UStack_90.fields.m_Point.fields.y;
        (__return_storage_ptr__->fields).m_FaceID = UStack_90.fields.m_FaceID;
        (__return_storage_ptr__->fields).m_Distance = UStack_90.fields.m_Distance;
        (__return_storage_ptr__->fields).m_Normal.fields.y = UStack_90.fields.m_Normal.fields.y;
        (__return_storage_ptr__->fields).m_Normal.fields.z = UStack_90.fields.m_Normal.fields.z;
        *(undefined8 *)&(__return_storage_ptr__->fields).m_UV.fields.y = UStack_90.fields._36_8_;
        (__return_storage_ptr__->fields).m_Distance = UStack_90.fields.m_Distance;
        (__return_storage_ptr__->fields).m_UV.fields.x = UStack_90.fields.m_UV.fields.x;
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== InteractKeyboard$$.ctor  @ VA 0xE5692C (file offset 0xE5292C)
// il2cpp signature: void InteractKeyboard___ctor (InteractKeyboard_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InteractKeyboard___ctor(InteractKeyboard_o *__this,MethodInfo *method)

{
  (__this->fields).super.maxDistanceToInteract = 1.5;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


