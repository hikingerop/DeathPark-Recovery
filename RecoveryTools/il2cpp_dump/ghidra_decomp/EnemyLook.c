// Ghidra 11.4.2 decompilation of IL2CPP class EnemyLook from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== EnemyLook$$LookingAtPlayer  @ VA 0xE1F180 (file offset 0xE1B180)
// il2cpp signature: bool EnemyLook__LookingAtPlayer (EnemyLook_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EnemyLook__LookingAtPlayer(EnemyLook_o *__this,MethodInfo *method)

{
  bool bVar1;
  bool bVar2;
  Enemy_o *__this_00;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *method_02;
  MethodInfo *method_03;
  float fVar3;
  float fVar4;
  
  __this_00 = (__this->fields)._enemy;
  if (__this_00 == (Enemy_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  fVar3 = Enemy__get_DistanceToPlayer(__this_00,method);
  fVar4 = EnemyLook__GetEnemyLookDistance(__this,method_00);
  if ((fVar3 < fVar4) && (bVar1 = EnemyLook__PlayerInLookAngle(__this,method_01), bVar1)) {
    bVar1 = EnemyLook__RayToScanHorizontal(__this,method_02);
    bVar2 = EnemyLook__RayToScanVertical(__this,method_03);
    if (bVar1) {
      return true;
    }
    if (bVar2) {
      return true;
    }
  }
  return false;
}



// ===== EnemyLook$$Start  @ VA 0xE1FA10 (file offset 0xE1BA10)
// il2cpp signature: void EnemyLook__Start (EnemyLook_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyLook__Start(EnemyLook_o *__this,MethodInfo *method)

{
  Enemy_o *pEStack_28;
  
  if ((bRam000000000205a05d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInParent<Enemy>__);
    bRam000000000205a05d = 1;
  }
  UnityEngine_Component__GetComponentInParent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0BBD8 *)&stack0xffffffffffffffd8);
  (__this->fields)._enemy = pEStack_28;
  return;
}



// ===== EnemyLook$$GetEnemyLookDistance  @ VA 0xE1FA70 (file offset 0xE1BA70)
// il2cpp signature: float EnemyLook__GetEnemyLookDistance (EnemyLook_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float EnemyLook__GetEnemyLookDistance(EnemyLook_o *__this,MethodInfo *method)

{
  EnemySettings_o *pEVar1;
  Enemy_o *pEVar2;
  float fVar3;
  float fVar4;
  
  pEVar2 = (__this->fields)._enemy;
  if ((pEVar2 != (Enemy_o *)0x0) &&
     (pEVar1 = (pEVar2->fields)._Settings_k__BackingField, pEVar1 != (EnemySettings_o *)0x0)) {
    fVar3 = (float)(*(code *)pEVar1->klass[1]._1.image)(pEVar1,pEVar1->klass[1]._1.gc_desc);
    fVar4 = PerkHelper__GetGlassesСoeff((MethodInfo *)0x0);
    return fVar3 * fVar4;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyLook$$PlayerInLookAngle  @ VA 0xE1FAB4 (file offset 0xE1BAB4)
// il2cpp signature: bool EnemyLook__PlayerInLookAngle (EnemyLook_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EnemyLook__PlayerInLookAngle(EnemyLook_o *__this,MethodInfo *method)

{
  UnityEngine_Transform_o *__this_00;
  EnemySettings_o *pEVar1;
  MethodInfo *method_00;
  Enemy_o *pEVar2;
  float fVar3;
  float fVar4;
  double dVar5;
  float fVar6;
  float fVar7;
  float fVar8;
  float fVar9;
  float fVar10;
  float fVar11;
  UnityEngine_Vector3_o UVar12;
  UnityEngine_Vector3_o UVar13;
  
  pEVar2 = (__this->fields)._enemy;
  if (pEVar2 != (Enemy_o *)0x0) {
    UVar12 = Enemy__get_PlayerPosition(pEVar2,method);
    UVar13 = Enemy__get_Position(pEVar2,method_00);
    __this_00 = UnityEngine_Component__get_transform
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (UnityEngine_Transform_o *)0x0) {
      fVar11 = UVar12.fields.x - UVar13.fields.x;
      fVar9 = UVar12.fields.y - UVar13.fields.y;
      fVar8 = UVar12.fields.z - UVar13.fields.z;
      UVar12 = UnityEngine_Transform__get_forward(__this_00,(MethodInfo *)0x0);
      fVar7 = UVar12.fields.z;
      fVar6 = UVar12.fields.y;
      fVar4 = UVar12.fields.x;
      if (cRam000000000205a0d3 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8);
        cRam000000000205a0d3 = '\x01';
      }
      if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      fVar10 = 0.0;
      fVar3 = SQRT((fVar8 * fVar8 + fVar11 * fVar11 + fVar9 * fVar9) *
                   (fVar7 * fVar7 + fVar4 * fVar4 + fVar6 * fVar6));
      if (1e-15 <= fVar3) {
        fVar3 = (fVar8 * fVar7 + fVar11 * fVar4 + fVar9 * fVar6) / fVar3;
        fVar4 = 1.0;
        if (fVar3 <= 1.0) {
          fVar4 = fVar3;
        }
        fVar6 = -1.0;
        if (-1.0 <= fVar3) {
          fVar6 = fVar4;
        }
        if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        dVar5 = (double)func_0x01d1c600((double)fVar6);
        fVar10 = (float)dVar5 * 57.29578 + (float)dVar5 * 57.29578;
      }
      pEVar2 = (__this->fields)._enemy;
      if ((pEVar2 != (Enemy_o *)0x0) &&
         (pEVar1 = (pEVar2->fields)._Settings_k__BackingField, pEVar1 != (EnemySettings_o *)0x0)) {
        fVar4 = (float)(*(code *)pEVar1->klass[1]._1.name)(pEVar1,pEVar1->klass[1]._1.namespaze);
        return fVar10 <= fVar4;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyLook$$RayToScan  @ VA 0xE1FC4C (file offset 0xE1BC4C)
// il2cpp signature: bool EnemyLook__RayToScan (EnemyLook_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EnemyLook__RayToScan(EnemyLook_o *__this,MethodInfo *method)

{
  bool bVar1;
  bool bVar2;
  MethodInfo *method_00;
  
  bVar1 = EnemyLook__RayToScanHorizontal(__this,method);
  bVar2 = EnemyLook__RayToScanVertical(__this,method_00);
  return bVar1 || bVar2;
}



// ===== EnemyLook$$RayToScanHorizontal  @ VA 0xE1FC7C (file offset 0xE1BC7C)
// il2cpp signature: bool EnemyLook__RayToScanHorizontal (EnemyLook_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EnemyLook__RayToScanHorizontal(EnemyLook_o *__this,MethodInfo *method)

{
  bool bVar1;
  Enemy_o *pEVar2;
  UnityEngine_Transform_o *__this_00;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *method_02;
  MethodInfo *method_03;
  bool bVar3;
  int iVar4;
  float fVar5;
  float fVar6;
  float fVar7;
  float fVar8;
  float fVar9;
  float fVar10;
  float fVar11;
  UnityEngine_Vector3_o UVar12;
  UnityEngine_Vector3_o UVar13;
  
  pEVar2 = (__this->fields)._enemy;
  if (pEVar2 != (Enemy_o *)0x0) {
    fVar9 = (__this->fields).deltaRayH;
    fVar5 = Enemy__get_DistanceToPlayer(pEVar2,method);
    pEVar2 = (__this->fields)._enemy;
    if (pEVar2 != (Enemy_o *)0x0) {
      UVar12 = Enemy__get_PlayerPosition(pEVar2,method_00);
      UVar13 = Enemy__get_Position(pEVar2,method_01);
      if ((__this->fields)._lookRays < 1) {
        bVar3 = false;
      }
      else {
        bVar3 = false;
        iVar4 = 0;
        fVar5 = (fVar9 * 0.017453292) / fVar5;
        fVar7 = (UVar12.fields.z - UVar13.fields.z) - (__this->fields).offsetLook.fields.z;
        fVar9 = (UVar12.fields.x - UVar13.fields.x) - (__this->fields).offsetLook.fields.x;
        fVar8 = ((UVar12.fields.y - UVar13.fields.y) - (__this->fields).offsetLook.fields.y) +
                (__this->fields).deltaRayY;
        do {
          __this_00 = UnityEngine_Component__get_transform
                                ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
          if (__this_00 == (UnityEngine_Transform_o *)0x0) goto LAB_00e1fddc;
          UVar12 = UnityEngine_Transform__get_up(__this_00,(MethodInfo *)0x0);
          fVar6 = (float)iVar4;
          fVar10 = fVar5 * (fVar8 * UVar12.fields.z - fVar7 * UVar12.fields.y) * fVar6;
          fVar11 = fVar5 * (fVar7 * UVar12.fields.x - fVar9 * UVar12.fields.z) * fVar6;
          fVar6 = fVar5 * (fVar9 * UVar12.fields.y - fVar8 * UVar12.fields.x) * fVar6;
          UVar12.fields.x = fVar9 + fVar10;
          UVar12.fields.y = fVar8 + fVar11;
          UVar12.fields.z = fVar7 + fVar6;
          bVar1 = EnemyLook__GetRaycast(__this,UVar12,method_02);
          bVar3 = (bool)(bVar1 | bVar3);
          if (iVar4 != 0) {
            UVar13.fields.x = fVar9 - fVar10;
            UVar13.fields.y = fVar8 - fVar11;
            UVar13.fields.z = fVar7 - fVar6;
            bVar1 = EnemyLook__GetRaycast(__this,UVar13,method_03);
            bVar3 = (bool)(bVar1 | bVar3);
          }
          iVar4 = iVar4 + 1;
        } while (iVar4 < (__this->fields)._lookRays);
      }
      return bVar3;
    }
  }
LAB_00e1fddc:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyLook$$RayToScanVertical  @ VA 0xE1FDE0 (file offset 0xE1BDE0)
// il2cpp signature: bool EnemyLook__RayToScanVertical (EnemyLook_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EnemyLook__RayToScanVertical(EnemyLook_o *__this,MethodInfo *method)

{
  bool bVar1;
  bool bVar2;
  MethodInfo *method_00;
  MethodInfo *extraout_x1;
  MethodInfo *method_01;
  MethodInfo *method_02;
  MethodInfo *extraout_x1_00;
  Enemy_o *__this_00;
  bool bVar3;
  int iVar4;
  float fVar5;
  float fVar6;
  float fVar7;
  float fVar8;
  float fVar9;
  UnityEngine_Vector3_o UVar10;
  UnityEngine_Vector3_o UVar11;
  
  __this_00 = (__this->fields)._enemy;
  if (__this_00 == (Enemy_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  fVar7 = (__this->fields).deltaRayV;
  UVar10 = Enemy__get_PlayerPosition(__this_00,method);
  UVar11 = Enemy__get_Position(__this_00,method_00);
  if ((__this->fields)._lookRays < 2) {
    bVar3 = false;
  }
  else {
    bVar3 = false;
    iVar4 = 1;
    fVar5 = (UVar10.fields.z - UVar11.fields.z) - (__this->fields).offsetLook.fields.z;
    fVar6 = (UVar10.fields.x - UVar11.fields.x) - (__this->fields).offsetLook.fields.x;
    fVar8 = ((UVar10.fields.y - UVar11.fields.y) - (__this->fields).offsetLook.fields.y) +
            (__this->fields).deltaRayY;
    method_01 = extraout_x1;
    do {
      fVar9 = fVar7 * (float)iVar4;
      UVar10.fields.y = fVar8 + fVar9;
      UVar10.fields.x = fVar6 + 0.0;
      UVar10.fields.z = fVar5 + 0.0;
      bVar1 = EnemyLook__GetRaycast(__this,UVar10,method_01);
      UVar11.fields.y = fVar8 - fVar9;
      UVar11.fields.x = fVar6;
      UVar11.fields.z = fVar5;
      bVar2 = EnemyLook__GetRaycast(__this,UVar11,method_02);
      iVar4 = iVar4 + 1;
      bVar3 = (bool)((bVar2 || bVar1) | bVar3);
      method_01 = extraout_x1_00;
    } while (iVar4 < (__this->fields)._lookRays);
  }
  return bVar3;
}



// ===== EnemyLook$$GetRaycast  @ VA 0xE1FEEC (file offset 0xE1BEEC)
// il2cpp signature: bool EnemyLook__GetRaycast (EnemyLook_o* __this, UnityEngine_Vector3_o dir, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool EnemyLook__GetRaycast(EnemyLook_o *__this,UnityEngine_Vector3_o dir,MethodInfo *method)

{
  UnityEngine_Color_o color;
  UnityEngine_Color_o color_00;
  bool bVar1;
  UnityEngine_Transform_o *__this_00;
  UnityEngine_Component_o *__this_01;
  System_String_o *a;
  MethodInfo *method_00;
  MethodInfo *method_01;
  float fVar2;
  float fVar3;
  float fVar4;
  float fVar5;
  UnityEngine_Vector3_o UVar6;
  UnityEngine_Vector3_o start;
  UnityEngine_Vector3_o start_00;
  UnityEngine_Vector3_o start_01;
  UnityEngine_Vector3_o dir_00;
  UnityEngine_RaycastHit_o UStack_80;
  
  if ((bRam000000000205a05e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee00d0);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7405);
    bRam000000000205a05e = 1;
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
    UVar6 = UnityEngine_Transform__get_position(__this_00,(MethodInfo *)0x0);
    fVar5 = UVar6.fields.x + (__this->fields).offsetLook.fields.x;
    fVar4 = UVar6.fields.y + (__this->fields).offsetLook.fields.y;
    fVar3 = UVar6.fields.z + (__this->fields).offsetLook.fields.z;
    fVar2 = EnemyLook__GetEnemyLookDistance(__this,method_00);
    if (*(int *)(_DAT_01ee00d0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UVar6.fields.y = fVar4;
    UVar6.fields.x = fVar5;
    UVar6.fields.z = fVar3;
    bVar1 = UnityEngine_Physics__Raycast(UVar6,dir,&UStack_80,fVar2,(MethodInfo *)0x0);
    if (bVar1) {
      __this_01 = (UnityEngine_Component_o *)
                  UnityEngine_RaycastHit__get_collider(&UStack_80,(MethodInfo *)0x0);
      if (__this_01 == (UnityEngine_Component_o *)0x0) goto LAB_00e2011c;
      a = UnityEngine_Component__get_tag(__this_01,(MethodInfo *)0x0);
      bVar1 = System_String__op_Equality(a,_StringLiteral_7405,(MethodInfo *)0x0);
      UVar6 = UnityEngine_RaycastHit__get_point(&UStack_80,(MethodInfo *)0x0);
      if (bVar1) {
        if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        color.fields.b = 0.0;
        color.fields.a = 1.0;
        color.fields.r = 0.0;
        color.fields.g = 1.0;
        start.fields.y = fVar4;
        start.fields.x = fVar5;
        start.fields.z = fVar3;
        UnityEngine_Debug__DrawLine(start,UVar6,color,(MethodInfo *)0x0);
        return true;
      }
      if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      start_01.fields.y = fVar4;
      start_01.fields.x = fVar5;
      start_01.fields.z = fVar3;
      UnityEngine_Debug__DrawLine
                (start_01,UVar6,(UnityEngine_Color_o)(ZEXT816(0x3f8000003f800000) << 0x40),
                 (MethodInfo *)0x0);
    }
    else {
      fVar2 = EnemyLook__GetEnemyLookDistance(__this,method_01);
      if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      color_00.fields.b = 0.0;
      color_00.fields.a = 1.0;
      color_00.fields.r = 1.0;
      color_00.fields.g = 0.0;
      start_00.fields.y = fVar4;
      start_00.fields.x = fVar5;
      start_00.fields.z = fVar3;
      dir_00.fields.y = dir.fields.y * fVar2;
      dir_00.fields.x = dir.fields.x * fVar2;
      dir_00.fields.z = dir.fields.z * fVar2;
      UnityEngine_Debug__DrawRay(start_00,dir_00,color_00,(MethodInfo *)0x0);
    }
    return false;
  }
LAB_00e2011c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== EnemyLook$$.ctor  @ VA 0xE20120 (file offset 0xE1C120)
// il2cpp signature: void EnemyLook___ctor (EnemyLook_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void EnemyLook___ctor(EnemyLook_o *__this,MethodInfo *method)

{
  (__this->fields)._lookRays = 2;
  (__this->fields).offsetLook.fields.y = 0.0;
  (__this->fields).offsetLook.fields.z = 0.0;
  (__this->fields).deltaRayY = -0.5;
  (__this->fields).offsetLook.fields.x = 0.0;
  (__this->fields).deltaRayH = 12.0;
  (__this->fields).deltaRayV = 0.55;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}


