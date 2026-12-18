// Ghidra 11.4.2 decompilation of IL2CPP class Shelter from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Shelter$$Start  @ VA 0xE34D08 (file offset 0xE30D08)
// il2cpp signature: void Shelter__Start (Shelter_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Shelter__Start(Shelter_o *__this,MethodInfo *method)

{
  MethodInfo *in_x2;
  
  Shelter__SetActiveCamera(__this,false,in_x2);
  return;
}



// ===== Shelter$$SetActiveCamera  @ VA 0xE34D10 (file offset 0xE30D10)
// il2cpp signature: void Shelter__SetActiveCamera (Shelter_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Shelter__SetActiveCamera(Shelter_o *__this,bool isActive,MethodInfo *method)

{
  UnityEngine_Camera_o *pUVar1;
  UnityEngine_GameObject_o *pUVar2;
  
  pUVar1 = (__this->fields).camShelter;
  if ((pUVar1 != (UnityEngine_Camera_o *)0x0) &&
     (pUVar2 = UnityEngine_Component__get_gameObject
                         ((UnityEngine_Component_o *)pUVar1,(MethodInfo *)0x0),
     pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
    UnityEngine_GameObject__SetActive(pUVar2,isActive,(MethodInfo *)0x0);
    pUVar1 = (__this->fields).camShelter;
    if (pUVar1 != (UnityEngine_Camera_o *)0x0) {
      UnityEngine_Behaviour__set_enabled((UnityEngine_Behaviour_o *)pUVar1,true,(MethodInfo *)0x0);
      pUVar2 = (__this->fields).hud;
      if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
        UnityEngine_GameObject__SetActive(pUVar2,isActive,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Shelter$$IsActiveCamera  @ VA 0xE34D74 (file offset 0xE30D74)
// il2cpp signature: bool Shelter__IsActiveCamera (Shelter_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Shelter__IsActiveCamera(Shelter_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Camera_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  
  __this_00 = (__this->fields).camShelter;
  if ((__this_00 != (UnityEngine_Camera_o *)0x0) &&
     (__this_01 = UnityEngine_Component__get_gameObject
                            ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
     __this_01 != (UnityEngine_GameObject_o *)0x0)) {
    bVar1 = UnityEngine_GameObject__get_activeSelf(__this_01,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Shelter$$SetActiveHideButton  @ VA 0xE34D9C (file offset 0xE30D9C)
// il2cpp signature: void Shelter__SetActiveHideButton (Shelter_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Shelter__SetActiveHideButton(Shelter_o *__this,bool isActive,MethodInfo *method)

{
  HideButton_o *__this_00;
  void *pvVar1;
  void *extraout_x1;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar2;
  HideButton_o *pHStack_28;
  
  pvVar1 = (void *)(ulong)isActive;
  if ((bRam000000000205a188 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Component_GetComponent<Image>__);
    bRam000000000205a188 = 1;
    pvVar1 = extraout_x1;
  }
  __this_00 = (__this->fields).hideButton;
  if (__this_00 != (HideButton_o *)0x0) {
    UVar2 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                      ((UnityEngine_Component_o *)__this_00,
                       (MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
    pvVar1 = UVar2.monitor;
    __this_00 = pHStack_28;
    if (pHStack_28 != (HideButton_o *)0x0) {
      (*(code *)pHStack_28->klass[1].vtable._1_Finalize.method)
                (pHStack_28,isActive,pHStack_28->klass[1].vtable._2_GetHashCode.methodPtr);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this_00,pvVar1);
}



// ===== Shelter$$GetKillPoint  @ VA 0xE34E1C (file offset 0xE30E1C)
// il2cpp signature: UnityEngine_Vector3_o Shelter__GetKillPoint (Shelter_o* __this, Enemy_o* enemy, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Vector3_o Shelter__GetKillPoint(Shelter_o *__this,Enemy_o *enemy,MethodInfo *method)

{
  uint uVar1;
  bool bVar2;
  UnityEngine_GameObject_array *pUVar3;
  UnityEngine_Transform_o *pUVar4;
  UnityEngine_Camera_o *__this_00;
  uint uVar5;
  uint uVar6;
  float fVar7;
  float fVar8;
  float fVar9;
  float fVar10;
  UnityEngine_Vector3_o UVar11;
  UnityEngine_Vector3_o UVar12;
  UnityEngine_Vector3_Fields UVar13;
  
  if ((bRam000000000205a189 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Any<GameObject>__);
    bRam000000000205a189 = 1;
  }
  pUVar3 = (__this->fields).killPoints;
  if ((pUVar3 == (UnityEngine_GameObject_array *)0x0) ||
     (bVar2 = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                        ((System_Collections_Generic_IEnumerable_TSource__o *)pUVar3,
                         _Method_System_Linq_Enumerable_Any<GameObject>__), !bVar2)) {
    __this_00 = (__this->fields).camShelter;
    if (__this_00 == (UnityEngine_Camera_o *)0x0) goto LAB_00e3501c;
    pUVar4 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
  }
  else {
    pUVar3 = (__this->fields).killPoints;
    if (pUVar3 == (UnityEngine_GameObject_array *)0x0) goto LAB_00e3501c;
    if ((int)pUVar3->max_length != 1) {
      if (enemy != (Enemy_o *)0x0) {
        UVar11 = Enemy__get_Position(enemy,(MethodInfo *)0x0);
        pUVar3 = (__this->fields).killPoints;
        if (pUVar3 != (UnityEngine_GameObject_array *)0x0) {
          if ((int)pUVar3->max_length == 0) {
LAB_00e35080:
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_index_out_of_range_exception();
          }
          if ((pUVar3->m_Items[0] != (UnityEngine_GameObject_o *)0x0) &&
             (pUVar4 = UnityEngine_GameObject__get_transform(pUVar3->m_Items[0],(MethodInfo *)0x0),
             pUVar4 != (UnityEngine_Transform_o *)0x0)) {
            UVar12 = UnityEngine_Transform__get_position(pUVar4,(MethodInfo *)0x0);
            if (cRam000000000205a0cc == '\0') {
              il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8);
              cRam000000000205a0cc = '\x01';
            }
            if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            pUVar3 = (__this->fields).killPoints;
            if (pUVar3 != (UnityEngine_GameObject_array *)0x0) {
              fVar7 = UVar11.fields.x - UVar12.fields.x;
              fVar8 = UVar11.fields.y - UVar12.fields.y;
              fVar9 = UVar11.fields.z - UVar12.fields.z;
              uVar6 = 1;
              fVar7 = SQRT(fVar9 * fVar9 + fVar7 * fVar7 + fVar8 * fVar8);
              uVar5 = 0;
              while( true ) {
                uVar1 = (uint)pUVar3->max_length;
                if ((int)uVar1 <= (int)uVar6) {
                  if (uVar1 <= uVar5) goto LAB_00e35080;
                  pUVar3 = (UnityEngine_GameObject_array *)(pUVar3->m_Items + (long)(int)uVar5 + -4)
                  ;
                  goto LAB_00e35044;
                }
                UVar11 = Enemy__get_Position(enemy,(MethodInfo *)0x0);
                pUVar3 = (__this->fields).killPoints;
                if (pUVar3 == (UnityEngine_GameObject_array *)0x0) break;
                if ((uint)pUVar3->max_length <= uVar6) goto LAB_00e35080;
                if ((pUVar3->m_Items[(int)uVar6] == (UnityEngine_GameObject_o *)0x0) ||
                   (pUVar4 = UnityEngine_GameObject__get_transform
                                       (pUVar3->m_Items[(int)uVar6],(MethodInfo *)0x0),
                   pUVar4 == (UnityEngine_Transform_o *)0x0)) break;
                UVar12 = UnityEngine_Transform__get_position(pUVar4,(MethodInfo *)0x0);
                if (cRam000000000205a0cc == '\0') {
                  il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8);
                  cRam000000000205a0cc = '\x01';
                }
                if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
                  il2cpp_codegen_runtime_class_init();
                }
                fVar8 = UVar11.fields.y - UVar12.fields.y;
                fVar9 = UVar11.fields.x - UVar12.fields.x;
                pUVar3 = (__this->fields).killPoints;
                fVar10 = UVar11.fields.z - UVar12.fields.z;
                fVar8 = SQRT(fVar10 * fVar10 + fVar9 * fVar9 + fVar8 * fVar8);
                uVar1 = uVar6;
                if (fVar7 <= fVar8) {
                  uVar1 = uVar5;
                  fVar8 = fVar7;
                }
                fVar7 = fVar8;
                uVar6 = uVar6 + 1;
                uVar5 = uVar1;
                if (pUVar3 == (UnityEngine_GameObject_array *)0x0) break;
              }
            }
          }
        }
      }
      goto LAB_00e3501c;
    }
LAB_00e35044:
    if (pUVar3->m_Items[0] == (UnityEngine_GameObject_o *)0x0) goto LAB_00e3501c;
    pUVar4 = UnityEngine_GameObject__get_transform(pUVar3->m_Items[0],(MethodInfo *)0x0);
  }
  if (pUVar4 != (UnityEngine_Transform_o *)0x0) {
    UVar13 = (UnityEngine_Vector3_Fields)
             UnityEngine_Transform__get_position(pUVar4,(MethodInfo *)0x0);
    return (UnityEngine_Vector3_o)UVar13;
  }
LAB_00e3501c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Shelter$$RotateOnClown  @ VA 0xE35084 (file offset 0xE31084)
// il2cpp signature: void Shelter__RotateOnClown (Shelter_o* __this, Enemy_o* enemy, float speed, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Shelter__RotateOnClown(Shelter_o *__this,Enemy_o *enemy,float speed,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  routine = Shelter__RotateOnClownCoroutine(__this,enemy,speed,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== Shelter$$RotateOnClownCoroutine  @ VA 0xE350A4 (file offset 0xE310A4)
// il2cpp signature: System_Collections_IEnumerator_o* Shelter__RotateOnClownCoroutine (Shelter_o* __this, Enemy_o* enemy, float speed, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
Shelter__RotateOnClownCoroutine(Shelter_o *__this,Enemy_o *enemy,float speed,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a18a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Shelter_<RotateOnClownCoroutine>d__13_TypeInfo);
    bRam000000000205a18a = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_Shelter_<RotateOnClownCoroutine>d__13_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)enemy;
  __this_00[2].monitor = __this;
  *(float *)&__this_00[3].klass = speed;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Shelter.<RotateOnClownCoroutine>d__13$$.ctor  @ VA 0xE35120 (file offset 0xE31120)
// il2cpp signature: void Shelter__RotateOnClownCoroutine_d__13___ctor (Shelter__RotateOnClownCoroutine_d__13_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Shelter_<RotateOnClownCoroutine>d__13___ctor
               (Shelter__RotateOnClownCoroutine_d__13_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Shelter$$OpenDoor  @ VA 0xE35148 (file offset 0xE31148)
// il2cpp signature: void Shelter__OpenDoor (Shelter_o* __this, float speed, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Shelter__OpenDoor(Shelter_o *__this,float speed,MethodInfo *method)

{
  bool bVar1;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  UnityEngine_Object_o *x;
  
  if ((bRam000000000205a18b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a18b = 1;
    method = extraout_x1;
  }
  x = (UnityEngine_Object_o *)(__this->fields).door;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar1 = UnityEngine_Object__op_Equality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    return;
  }
  routine = Shelter__OpenDoorCoroutine(__this,speed,method_00);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== Shelter$$OpenDoorCoroutine  @ VA 0xE351E4 (file offset 0xE311E4)
// il2cpp signature: System_Collections_IEnumerator_o* Shelter__OpenDoorCoroutine (Shelter_o* __this, float speed, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
Shelter__OpenDoorCoroutine(Shelter_o *__this,float speed,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a18c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Shelter_<OpenDoorCoroutine>d__15_TypeInfo);
    bRam000000000205a18c = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_Shelter_<OpenDoorCoroutine>d__15_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  *(float *)&__this_00[2].monitor = speed;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Shelter.<OpenDoorCoroutine>d__15$$.ctor  @ VA 0xE35254 (file offset 0xE31254)
// il2cpp signature: void Shelter__OpenDoorCoroutine_d__15___ctor (Shelter__OpenDoorCoroutine_d__15_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Shelter_<OpenDoorCoroutine>d__15___ctor
               (Shelter__OpenDoorCoroutine_d__15_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Shelter$$.ctor  @ VA 0xE3527C (file offset 0xE3127C)
// il2cpp signature: void Shelter___ctor (Shelter_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Shelter___ctor(Shelter_o *__this,MethodInfo *method)

{
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Shelter.<OpenDoorCoroutine>d__15$$System.IDisposable.Dispose  @ VA 0xE35284 (file offset 0xE31284)
// il2cpp signature: void Shelter__OpenDoorCoroutine_d__15__System_IDisposable_Dispose (Shelter__OpenDoorCoroutine_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Shelter_<OpenDoorCoroutine>d__15__System_IDisposable_Dispose
               (Shelter__OpenDoorCoroutine_d__15_o *__this,MethodInfo *method)

{
  return;
}



// ===== Shelter.<OpenDoorCoroutine>d__15$$MoveNext  @ VA 0xE35288 (file offset 0xE31288)
// il2cpp signature: bool Shelter__OpenDoorCoroutine_d__15__MoveNext (Shelter__OpenDoorCoroutine_d__15_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Shelter_<OpenDoorCoroutine>d__15__MoveNext
               (Shelter__OpenDoorCoroutine_d__15_o *__this,MethodInfo *method)

{
  int iVar1;
  undefined8 uVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  char cVar6;
  UnityEngine_GameObject_o *pUVar7;
  UnityEngine_Transform_o *pUVar8;
  Shelter_o *pSVar9;
  float fVar10;
  undefined4 extraout_var;
  undefined4 extraout_var_00;
  float fVar12;
  undefined1 auVar14 [16];
  float fVar15;
  undefined1 auVar17 [16];
  undefined1 auVar18 [16];
  undefined1 auVar19 [16];
  float fVar20;
  float fVar21;
  undefined1 auVar22 [16];
  float fVar23;
  UnityEngine_Vector3_o euler;
  UnityEngine_Quaternion_o UVar24;
  UnityEngine_Quaternion_o UVar25;
  float fVar11;
  float fVar13;
  float fVar16;
  
  iVar1 = (__this->fields).__1__state;
  pSVar9 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields)._elapsed_5__2 = 0.0;
    (__this->fields).__1__state = -1;
    if (pSVar9 == (Shelter_o *)0x0) goto LAB_00e354e4;
    pUVar7 = (pSVar9->fields).door;
    fVar10 = -120.0;
    if ((pSVar9->fields).clockwise != false) {
      fVar10 = 120.0;
    }
    if ((pUVar7 == (UnityEngine_GameObject_o *)0x0) ||
       (pUVar8 = UnityEngine_GameObject__get_transform(pUVar7,(MethodInfo *)0x0),
       pUVar8 == (UnityEngine_Transform_o *)0x0)) goto LAB_00e354e4;
    UVar24 = UnityEngine_Transform__get_rotation(pUVar8,(MethodInfo *)0x0);
    cVar6 = cRam000000000205a0ce;
    fVar20 = UVar24.fields.w;
    fVar15 = UVar24.fields.z;
    fVar12 = UVar24.fields.y;
    fVar23 = UVar24.fields.x;
    (__this->fields)._from_5__3.fields.x = fVar23;
    (__this->fields)._from_5__3.fields.y = fVar12;
    (__this->fields)._from_5__3.fields.z = fVar15;
    (__this->fields)._from_5__3.fields.w = fVar20;
    if (cVar6 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
      cRam000000000205a0ce = '\x01';
    }
    uVar2 = *(undefined8 *)(*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x18);
    euler.fields.x = (float)uVar2 * fVar10 * 0.017453292;
    euler.fields.z =
         fVar10 * *(float *)(*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x20) * 0.017453292;
    euler.fields.y = (float)((ulong)uVar2 >> 0x20) * fVar10 * 0.017453292;
    UVar25 = UnityEngine_Quaternion__Internal_FromEulerRad(euler,(MethodInfo *)0x0);
    fVar21 = UVar25.fields.w;
    fVar16 = UVar25.fields.z;
    fVar13 = UVar25.fields.y;
    fVar11 = UVar25.fields.x;
    auVar22._4_4_ = fVar21;
    auVar22._0_4_ = fVar21;
    auVar22._8_4_ = fVar21;
    auVar22._12_4_ = fVar21;
    auVar14._4_4_ = fVar21;
    auVar14._0_4_ = fVar11;
    auVar14._8_4_ = extraout_var;
    auVar14._12_4_ = extraout_var_00;
    auVar22 = NEON_ext(auVar22,auVar14,4,1);
    auVar17._4_4_ = fVar21;
    auVar17._0_4_ = fVar11;
    auVar17._8_4_ = fVar16;
    auVar17._12_4_ = extraout_var_00;
    auVar19._4_4_ = fVar21;
    auVar19._0_4_ = fVar11;
    auVar19._8_4_ = fVar16;
    auVar19._12_4_ = extraout_var_00;
    auVar17 = NEON_ext(auVar17,auVar19,4,1);
    fVar10 = auVar17._4_4_;
    uVar2 = UVar24.fields._4_8_;
    auVar3._8_4_ = fVar23;
    auVar3._0_8_ = uVar2;
    auVar3._12_4_ = fVar12;
    auVar4._8_4_ = fVar23;
    auVar4._0_8_ = uVar2;
    auVar4._12_4_ = fVar12;
    auVar14 = NEON_ext(auVar3,auVar4,0xc,1);
    auVar18._4_4_ = fVar13;
    auVar18._0_4_ = fVar10;
    auVar18._8_4_ = fVar10;
    auVar18._12_4_ = auVar17._12_4_;
    auVar5._8_4_ = fVar23;
    auVar5._0_8_ = uVar2;
    auVar5._12_4_ = fVar12;
    auVar14 = NEON_ext(auVar14,auVar5,8,1);
    auVar19 = NEON_rev64(auVar18,4);
    (__this->fields)._to_5__4.fields.z =
         (fVar20 * fVar16 + fVar15 * auVar22._8_4_ + fVar23 * fVar13) -
         auVar14._8_4_ * auVar19._8_4_;
    (__this->fields)._to_5__4.fields.w =
         ((fVar20 * fVar21 - fVar23 * auVar22._12_4_) - fVar12 * fVar13) -
         auVar14._12_4_ * auVar19._12_4_;
    (__this->fields)._to_5__4.fields.x =
         (fVar20 * fVar11 + fVar23 * auVar22._0_4_ + fVar12 * fVar10) -
         auVar14._0_4_ * auVar19._0_4_;
    (__this->fields)._to_5__4.fields.y =
         (fVar12 * fVar21 + fVar20 * fVar13 + fVar15 * auVar17._12_4_) -
         auVar14._4_4_ * auVar19._4_4_;
  }
  if ((__this->fields)._elapsed_5__2 < (__this->fields).speed) {
    if ((pSVar9 != (Shelter_o *)0x0) &&
       (pUVar7 = (pSVar9->fields).door, pUVar7 != (UnityEngine_GameObject_o *)0x0)) {
      pUVar8 = UnityEngine_GameObject__get_transform(pUVar7,(MethodInfo *)0x0);
      UVar24 = UnityEngine_Quaternion__Slerp
                         ((__this->fields)._from_5__3.fields,(__this->fields)._to_5__4.fields,
                          (__this->fields)._elapsed_5__2 / (__this->fields).speed,(MethodInfo *)0x0)
      ;
      if (pUVar8 != (UnityEngine_Transform_o *)0x0) {
        UnityEngine_Transform__set_rotation(pUVar8,UVar24,(MethodInfo *)0x0);
        fVar23 = (__this->fields)._elapsed_5__2;
        fVar10 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)0x0;
        (__this->fields).__1__state = 1;
        (__this->fields)._elapsed_5__2 = fVar23 + fVar10;
        return true;
      }
    }
  }
  else if (((pSVar9 != (Shelter_o *)0x0) &&
           (pUVar7 = (pSVar9->fields).door, pUVar7 != (UnityEngine_GameObject_o *)0x0)) &&
          (pUVar8 = UnityEngine_GameObject__get_transform(pUVar7,(MethodInfo *)0x0),
          pUVar8 != (UnityEngine_Transform_o *)0x0)) {
    UnityEngine_Transform__set_rotation
              (pUVar8,(UnityEngine_Quaternion_o)(__this->fields)._to_5__4.fields,(MethodInfo *)0x0);
    return false;
  }
LAB_00e354e4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Shelter.<OpenDoorCoroutine>d__15$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE354E8 (file offset 0xE314E8)
// il2cpp signature: Il2CppObject* Shelter__OpenDoorCoroutine_d__15__System_Collections_Generic_IEnumerator_System_Object__get_Current (Shelter__OpenDoorCoroutine_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Shelter_<OpenDoorCoroutine>d__15__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Shelter__OpenDoorCoroutine_d__15_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Shelter.<OpenDoorCoroutine>d__15$$System.Collections.IEnumerator.Reset  @ VA 0xE354F0 (file offset 0xE314F0)
// il2cpp signature: void Shelter__OpenDoorCoroutine_d__15__System_Collections_IEnumerator_Reset (Shelter__OpenDoorCoroutine_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Shelter_<OpenDoorCoroutine>d__15__System_Collections_IEnumerator_Reset
               (Shelter__OpenDoorCoroutine_d__15_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&Method_Shelter_<OpenDoorCoroutine>d__15_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Shelter.<OpenDoorCoroutine>d__15$$System.Collections.IEnumerator.get_Current  @ VA 0xE35528 (file offset 0xE31528)
// il2cpp signature: Il2CppObject* Shelter__OpenDoorCoroutine_d__15__System_Collections_IEnumerator_get_Current (Shelter__OpenDoorCoroutine_d__15_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Shelter_<OpenDoorCoroutine>d__15__System_Collections_IEnumerator_get_Current
          (Shelter__OpenDoorCoroutine_d__15_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Shelter.<RotateOnClownCoroutine>d__13$$System.IDisposable.Dispose  @ VA 0xE35530 (file offset 0xE31530)
// il2cpp signature: void Shelter__RotateOnClownCoroutine_d__13__System_IDisposable_Dispose (Shelter__RotateOnClownCoroutine_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Shelter_<RotateOnClownCoroutine>d__13__System_IDisposable_Dispose
               (Shelter__RotateOnClownCoroutine_d__13_o *__this,MethodInfo *method)

{
  return;
}



// ===== Shelter.<RotateOnClownCoroutine>d__13$$MoveNext  @ VA 0xE35534 (file offset 0xE31534)
// il2cpp signature: bool Shelter__RotateOnClownCoroutine_d__13__MoveNext (Shelter__RotateOnClownCoroutine_d__13_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Shelter_<RotateOnClownCoroutine>d__13__MoveNext
               (Shelter__RotateOnClownCoroutine_d__13_o *__this,MethodInfo *method)

{
  int iVar1;
  Enemy_o *__this_00;
  UnityEngine_Transform_o *pUVar2;
  UnityEngine_Camera_o *pUVar3;
  Shelter_o *pSVar4;
  float fVar5;
  float fVar6;
  UnityEngine_Vector3_o UVar7;
  UnityEngine_Vector3_o UVar8;
  UnityEngine_Vector3_o forward;
  UnityEngine_Quaternion_o UVar9;
  UnityEngine_Component_o *pUStack_18;
  
  if ((bRam000000000205a18d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<EnemyLook>__);
    bRam000000000205a18d = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pSVar4 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    __this_00 = (__this->fields).enemy;
    (__this->fields)._elapsed_5__2 = 0.0;
    (__this->fields).__1__state = -1;
    if (((__this_00 == (Enemy_o *)0x0) ||
        (UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
                   ((UnityEngine_Component_o *)__this_00,
                    (MethodInfo_F0B99C *)&stack0xffffffffffffffe8),
        pUStack_18 == (UnityEngine_Component_o *)0x0)) ||
       (pUVar2 = UnityEngine_Component__get_transform(pUStack_18,(MethodInfo *)0x0),
       pUVar2 == (UnityEngine_Transform_o *)0x0)) goto LAB_00e35754;
    UVar7 = UnityEngine_Transform__get_position(pUVar2,(MethodInfo *)0x0);
    fVar5 = UVar7.fields.y;
    if (pSVar4 == (Shelter_o *)0x0) goto LAB_00e35754;
    if ((pSVar4->fields).type == 1) {
      pUVar3 = (pSVar4->fields).camShelter;
      if ((pUVar3 == (UnityEngine_Camera_o *)0x0) ||
         (pUVar2 = UnityEngine_Component__get_transform
                             ((UnityEngine_Component_o *)pUVar3,(MethodInfo *)0x0),
         pUVar2 == (UnityEngine_Transform_o *)0x0)) goto LAB_00e35754;
      UVar8 = UnityEngine_Transform__get_position(pUVar2,(MethodInfo *)0x0);
      fVar5 = UVar8.fields.y;
    }
    pUVar3 = (pSVar4->fields).camShelter;
    if ((pUVar3 == (UnityEngine_Camera_o *)0x0) ||
       (pUVar2 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)pUVar3,(MethodInfo *)0x0),
       pUVar2 == (UnityEngine_Transform_o *)0x0)) goto LAB_00e35754;
    UVar8 = UnityEngine_Transform__get_position(pUVar2,(MethodInfo *)0x0);
    pUVar3 = (pSVar4->fields).camShelter;
    if ((pUVar3 == (UnityEngine_Camera_o *)0x0) ||
       (pUVar2 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)pUVar3,(MethodInfo *)0x0),
       pUVar2 == (UnityEngine_Transform_o *)0x0)) goto LAB_00e35754;
    UVar9 = UnityEngine_Transform__get_rotation(pUVar2,(MethodInfo *)0x0);
    (__this->fields)._from_5__3.fields.x = UVar9.fields.x;
    (__this->fields)._from_5__3.fields.y = UVar9.fields.y;
    (__this->fields)._from_5__3.fields.z = UVar9.fields.z;
    (__this->fields)._from_5__3.fields.w = UVar9.fields.w;
    forward.fields.y = fVar5 - UVar8.fields.y;
    forward.fields.x = UVar7.fields.x - UVar8.fields.x;
    forward.fields.z = UVar7.fields.z - UVar8.fields.z;
    UVar9 = UnityEngine_Quaternion__LookRotation(forward,(MethodInfo *)0x0);
    (__this->fields)._to_5__4.fields.x = UVar9.fields.x;
    (__this->fields)._to_5__4.fields.y = UVar9.fields.y;
    (__this->fields)._to_5__4.fields.z = UVar9.fields.z;
    (__this->fields)._to_5__4.fields.w = UVar9.fields.w;
  }
  fVar5 = (__this->fields).speed;
  if ((fVar5 <= 0.0) || (fVar5 <= (__this->fields)._elapsed_5__2)) {
    if ((pSVar4 != (Shelter_o *)0x0) &&
       ((pUVar3 = (pSVar4->fields).camShelter, pUVar3 != (UnityEngine_Camera_o *)0x0 &&
        (pUVar2 = UnityEngine_Component__get_transform
                            ((UnityEngine_Component_o *)pUVar3,(MethodInfo *)0x0),
        pUVar2 != (UnityEngine_Transform_o *)0x0)))) {
      UnityEngine_Transform__set_rotation
                (pUVar2,(UnityEngine_Quaternion_o)(__this->fields)._to_5__4.fields,(MethodInfo *)0x0
                );
      return false;
    }
  }
  else if ((pSVar4 != (Shelter_o *)0x0) &&
          (pUVar3 = (pSVar4->fields).camShelter, pUVar3 != (UnityEngine_Camera_o *)0x0)) {
    pUVar2 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)pUVar3,(MethodInfo *)0x0);
    UVar9 = UnityEngine_Quaternion__Slerp
                      ((__this->fields)._from_5__3.fields,(__this->fields)._to_5__4.fields,
                       (__this->fields)._elapsed_5__2 / (__this->fields).speed,(MethodInfo *)0x0);
    if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
      UnityEngine_Transform__set_rotation(pUVar2,UVar9,(MethodInfo *)0x0);
      fVar6 = (__this->fields)._elapsed_5__2;
      fVar5 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)0x0;
      (__this->fields).__1__state = 1;
      (__this->fields)._elapsed_5__2 = fVar6 + fVar5;
      return true;
    }
  }
LAB_00e35754:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Shelter.<RotateOnClownCoroutine>d__13$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE35758 (file offset 0xE31758)
// il2cpp signature: Il2CppObject* Shelter__RotateOnClownCoroutine_d__13__System_Collections_Generic_IEnumerator_System_Object__get_Current (Shelter__RotateOnClownCoroutine_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Shelter_<RotateOnClownCoroutine>d__13__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Shelter__RotateOnClownCoroutine_d__13_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Shelter.<RotateOnClownCoroutine>d__13$$System.Collections.IEnumerator.Reset  @ VA 0xE35760 (file offset 0xE31760)
// il2cpp signature: void Shelter__RotateOnClownCoroutine_d__13__System_Collections_IEnumerator_Reset (Shelter__RotateOnClownCoroutine_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Shelter_<RotateOnClownCoroutine>d__13__System_Collections_IEnumerator_Reset
               (Shelter__RotateOnClownCoroutine_d__13_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_Shelter_<RotateOnClownCoroutine>d__13_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Shelter.<RotateOnClownCoroutine>d__13$$System.Collections.IEnumerator.get_Current  @ VA 0xE35798 (file offset 0xE31798)
// il2cpp signature: Il2CppObject* Shelter__RotateOnClownCoroutine_d__13__System_Collections_IEnumerator_get_Current (Shelter__RotateOnClownCoroutine_d__13_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Shelter_<RotateOnClownCoroutine>d__13__System_Collections_IEnumerator_get_Current
          (Shelter__RotateOnClownCoroutine_d__13_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


