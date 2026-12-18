// Ghidra 11.4.2 decompilation of IL2CPP class Player from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Player$$get_IsSitting  @ VA 0xE3979C (file offset 0xE3579C)
// il2cpp signature: bool Player__get_IsSitting (Player_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Player__get_IsSitting(Player_o *__this,MethodInfo *method)

{
  return (__this->fields)._IsSitting_k__BackingField;
}



// ===== Player$$set_IsSitting  @ VA 0xE397A4 (file offset 0xE357A4)
// il2cpp signature: void Player__set_IsSitting (Player_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__set_IsSitting(Player_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._IsSitting_k__BackingField = value;
  return;
}



// ===== Player$$get_IsHidding  @ VA 0xE397AC (file offset 0xE357AC)
// il2cpp signature: bool Player__get_IsHidding (Player_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Player__get_IsHidding(Player_o *__this,MethodInfo *method)

{
  return (__this->fields)._IsHidding_k__BackingField;
}



// ===== Player$$set_IsHidding  @ VA 0xE397B4 (file offset 0xE357B4)
// il2cpp signature: void Player__set_IsHidding (Player_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__set_IsHidding(Player_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._IsHidding_k__BackingField = value;
  return;
}



// ===== Player$$get_IsActive  @ VA 0xE397BC (file offset 0xE357BC)
// il2cpp signature: bool Player__get_IsActive (Player_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Player__get_IsActive(Player_o *__this,MethodInfo *method)

{
  return (__this->fields)._IsActive_k__BackingField;
}



// ===== Player$$set_IsActive  @ VA 0xE397C4 (file offset 0xE357C4)
// il2cpp signature: void Player__set_IsActive (Player_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__set_IsActive(Player_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._IsActive_k__BackingField = value;
  return;
}



// ===== Player$$get_FlashlightOn  @ VA 0xE397CC (file offset 0xE357CC)
// il2cpp signature: bool Player__get_FlashlightOn (Player_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Player__get_FlashlightOn(Player_o *__this,MethodInfo *method)

{
  return (__this->fields)._FlashlightOn_k__BackingField;
}



// ===== Player$$set_FlashlightOn  @ VA 0xE397D4 (file offset 0xE357D4)
// il2cpp signature: void Player__set_FlashlightOn (Player_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__set_FlashlightOn(Player_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._FlashlightOn_k__BackingField = value;
  return;
}



// ===== Player$$get_Settings  @ VA 0xE397DC (file offset 0xE357DC)
// il2cpp signature: PlayerSettings_o* Player__get_Settings (Player_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

PlayerSettings_o * Player__get_Settings(Player_o *__this,MethodInfo *method)

{
  return (__this->fields)._Settings_k__BackingField;
}



// ===== Player$$set_Settings  @ VA 0xE397E4 (file offset 0xE357E4)
// il2cpp signature: void Player__set_Settings (Player_o* __this, PlayerSettings_o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__set_Settings(Player_o *__this,PlayerSettings_o *value,MethodInfo *method)

{
  (__this->fields)._Settings_k__BackingField = value;
  return;
}



// ===== Player$$get_SavePoint  @ VA 0xE397EC (file offset 0xE357EC)
// il2cpp signature: System_Nullable_PlayerStartPoint__o Player__get_SavePoint (Player_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Nullable_PlayerStartPoint__o Player__get_SavePoint(Player_o *__this,MethodInfo *method)

{
  return (System_Nullable_PlayerStartPoint__o)(__this->fields)._SavePoint_k__BackingField.fields;
}



// ===== Player$$set_SavePoint  @ VA 0xE397F4 (file offset 0xE357F4)
// il2cpp signature: void Player__set_SavePoint (Player_o* __this, System_Nullable_PlayerStartPoint__o value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__set_SavePoint
               (Player_o *__this,System_Nullable_PlayerStartPoint__o value,MethodInfo *method)

{
  (__this->fields)._SavePoint_k__BackingField.fields = value.fields;
  return;
}



// ===== Player$$get_Weapon  @ VA 0xE397FC (file offset 0xE357FC)
// il2cpp signature: IWeapon_o* Player__get_Weapon (Player_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

IWeapon_o * Player__get_Weapon(Player_o *__this,MethodInfo *method)

{
  return (__this->fields)._Weapon_k__BackingField;
}



// ===== Player$$set_Weapon  @ VA 0xE39804 (file offset 0xE35804)
// il2cpp signature: void Player__set_Weapon (Player_o* __this, IWeapon_o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__set_Weapon(Player_o *__this,IWeapon_o *value,MethodInfo *method)

{
  (__this->fields)._Weapon_k__BackingField = value;
  return;
}



// ===== Player$$Awake  @ VA 0xE3980C (file offset 0xE3580C)
// il2cpp signature: void Player__Awake (Player_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__Awake(Player_o *__this,MethodInfo *method)

{
  SoundSphere_o *pSStack_48;
  
  if ((bRam000000000205a1bc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<Camera>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<Light>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<SoundSphere>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<Animator>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<CharacterController>__);
    bRam000000000205a1bc = 1;
  }
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffb8);
  (__this->fields)._charController = (UnityEngine_CharacterController_o *)pSStack_48;
  UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B840 *)&stack0xffffffffffffffb8);
  (__this->fields)._animator = (UnityEngine_Animator_o *)pSStack_48;
  UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B99C *)&stack0xffffffffffffffb8);
  (__this->fields)._camera = (UnityEngine_Camera_o *)pSStack_48;
  UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B99C *)&stack0xffffffffffffffb8);
  (__this->fields)._flashlight = (UnityEngine_Light_o *)pSStack_48;
  UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
            ((UnityEngine_Component_o *)__this,(MethodInfo_F0B99C *)&stack0xffffffffffffffb8);
  (__this->fields)._soundSphere = pSStack_48;
  return;
}



// ===== Player$$SetActive  @ VA 0xE3992C (file offset 0xE3592C)
// il2cpp signature: void Player__SetActive (Player_o* __this, bool isActive, bool onlyCamera, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__SetActive(Player_o *__this,bool isActive,bool onlyCamera,MethodInfo *method)

{
  UnityEngine_Camera_o *pUVar1;
  UnityEngine_Collider_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  MethodInfo_F25B98 *in_x4;
  EventManager_o *__this_02;
  UnityEngine_CharacterController_o *__this_03;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  undefined1 uStack_28;
  undefined7 uStack_27;
  
  if ((bRam000000000205a1bd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<AudioListener>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponentInChildren<SkinnedMeshRenderer>__);
    bRam000000000205a1bd = 1;
  }
  pUVar1 = (__this->fields)._camera;
  (__this->fields)._IsActive_k__BackingField = isActive;
  if (pUVar1 != (UnityEngine_Camera_o *)0x0) {
    UnityEngine_Behaviour__set_enabled((UnityEngine_Behaviour_o *)pUVar1,isActive,(MethodInfo *)0x0)
    ;
    pUVar1 = (__this->fields)._camera;
    if (pUVar1 != (UnityEngine_Camera_o *)0x0) {
      UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                ((UnityEngine_Component_o *)pUVar1,(MethodInfo_F0B840 *)&stack0xffffffffffffffd8);
      if ((UnityEngine_Behaviour_o *)CONCAT71(uStack_27,uStack_28) != (UnityEngine_Behaviour_o *)0x0
         ) {
        UnityEngine_Behaviour__set_enabled
                  ((UnityEngine_Behaviour_o *)CONCAT71(uStack_27,uStack_28),isActive,
                   (MethodInfo *)0x0);
        __this_03 = (__this->fields)._charController;
        if (cRam000000000205a1e6 == '\0') {
          il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
          cRam000000000205a1e6 = '\x01';
        }
        if (__this_03 != (UnityEngine_CharacterController_o *)0x0) {
          UnityEngine_CharacterController__Move
                    (__this_03,
                     (UnityEngine_Vector3_o)
                     **(UnityEngine_Vector3_Fields **)(_UnityEngine_Vector3_TypeInfo + 0xb8),
                     (MethodInfo *)0x0);
          __this_00 = (UnityEngine_Collider_o *)(__this->fields)._charController;
          if (__this_00 != (UnityEngine_Collider_o *)0x0) {
            UnityEngine_Collider__set_enabled
                      (__this_00,(__this->fields)._IsActive_k__BackingField,(MethodInfo *)0x0);
            if (!onlyCamera) {
              __this_01 = UnityEngine_Component__get_gameObject
                                    ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
              if (__this_01 == (UnityEngine_GameObject_o *)0x0) goto LAB_00e39b30;
              UnityEngine_GameObject__GetComponentInChildren<__Il2CppFullySharedGenericType>
                        (__this_01,(MethodInfo_F2A240 *)&stack0xffffffffffffffd8);
              if ((UnityEngine_Renderer_o *)CONCAT71(uStack_27,uStack_28) ==
                  (UnityEngine_Renderer_o *)0x0) goto LAB_00e39b30;
              UnityEngine_Renderer__set_enabled
                        ((UnityEngine_Renderer_o *)CONCAT71(uStack_27,uStack_28),
                         (__this->fields)._IsActive_k__BackingField,(MethodInfo *)0x0);
            }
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
            __this_02 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
            if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
            }
            if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_02 != (EventManager_o *)0x0)) {
              uStack_28 = (__this->fields)._IsActive_k__BackingField;
              eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
              eventParam.klass =
                   (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)
                   &stack0xffffffffffffffd8;
              EventManager__SendEvent<__Il2CppFullySharedGenericType>
                        (__this_02,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x10),
                         eventParam,in_x4);
              return;
            }
          }
        }
      }
    }
  }
LAB_00e39b30:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$SetActiveShelter  @ VA 0xE39B34 (file offset 0xE35B34)
// il2cpp signature: void Player__SetActiveShelter (Player_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__SetActiveShelter(Player_o *__this,bool isActive,MethodInfo *method)

{
  Shelter_o *__this_00;
  
  __this_00 = (__this->fields)._currentShelter;
  if (__this_00 != (Shelter_o *)0x0) {
    Shelter__SetActiveCamera(__this_00,isActive,method);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$SetSettings  @ VA 0xE39B4C (file offset 0xE35B4C)
// il2cpp signature: void Player__SetSettings (Player_o* __this, PlayerSettings_o* settings, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__SetSettings(Player_o *__this,PlayerSettings_o *settings,MethodInfo *method)

{
  (__this->fields)._Settings_k__BackingField = settings;
  Player__UpdateSettings(__this,(MethodInfo *)settings);
  return;
}



// ===== Player$$UpdateSettings  @ VA 0xE39B54 (file offset 0xE35B54)
// il2cpp signature: void Player__UpdateSettings (Player_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__UpdateSettings(Player_o *__this,MethodInfo *method)

{
  PlayerSettings_o *pPVar1;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  UnityEngine_Camera_o *__this_00;
  SoundSphere_o *pSVar2;
  float extraout_s0;
  float value;
  
  pPVar1 = (__this->fields)._Settings_k__BackingField;
  if (pPVar1 != (PlayerSettings_o *)0x0) {
    pSVar2 = (__this->fields)._soundSphere;
    pPVar1 = (PlayerSettings_o *)
             (*(code *)pPVar1->klass[1]._1.name)(pPVar1,pPVar1->klass[1]._1.namespaze);
    method = extraout_x1;
    if (pSVar2 != (SoundSphere_o *)0x0) {
      pPVar1 = (__this->fields)._Settings_k__BackingField;
      (pSVar2->fields).sphereRadius = extraout_s0;
      if (pPVar1 != (PlayerSettings_o *)0x0) {
        __this_00 = (__this->fields)._camera;
        pPVar1 = (PlayerSettings_o *)
                 (*(code *)pPVar1->klass[1]._1.image)(pPVar1,pPVar1->klass[1]._1.gc_desc);
        method = extraout_x1_00;
        if (__this_00 != (UnityEngine_Camera_o *)0x0) {
          UnityEngine_Camera__set_farClipPlane(__this_00,value,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(pPVar1,method);
}



// ===== Player$$SetWeapon  @ VA 0xE39BB4 (file offset 0xE35BB4)
// il2cpp signature: void Player__SetWeapon (Player_o* __this, int32_t type, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__SetWeapon(Player_o *__this,int32_t type,MethodInfo *method)

{
  uint uVar1;
  int iVar2;
  UnityEngine_GameObject_o *__this_00;
  WeaponObject_o *__this_01;
  WeaponObject_array *pWVar3;
  long lVar4;
  
  pWVar3 = (__this->fields).weapons;
  if (pWVar3 == (WeaponObject_array *)0x0) {
LAB_00e39c58:
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  uVar1 = (uint)pWVar3->max_length;
  if (0 < (int)uVar1) {
    lVar4 = 0;
    do {
      if (uVar1 <= (uint)lVar4) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_index_out_of_range_exception();
      }
      __this_01 = pWVar3->m_Items[lVar4];
      if (__this_01 == (WeaponObject_o *)0x0) goto LAB_00e39c58;
      iVar2 = (*(__this_01->klass->vtable)._6_get_WeaponType.methodPtr)
                        (__this_01,(__this_01->klass->vtable)._6_get_WeaponType.method);
      if (iVar2 == type) {
        __this_00 = UnityEngine_Component__get_gameObject
                              ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0);
        if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
          UnityEngine_GameObject__SetActive(__this_00,true,(MethodInfo *)0x0);
          (__this->fields)._Weapon_k__BackingField = (IWeapon_o *)__this_01;
          return;
        }
        goto LAB_00e39c58;
      }
      uVar1 = (uint)pWVar3->max_length;
      lVar4 = lVar4 + 1;
    } while ((int)lVar4 < (int)uVar1);
  }
  return;
}



// ===== Player$$RemoveWeapons  @ VA 0xE39C60 (file offset 0xE35C60)
// il2cpp signature: void Player__RemoveWeapons (Player_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__RemoveWeapons(Player_o *__this,MethodInfo *method)

{
  uint uVar1;
  UnityEngine_GameObject_o *__this_00;
  WeaponObject_array *pWVar2;
  long lVar3;
  
  pWVar2 = (__this->fields).weapons;
  (__this->fields)._Weapon_k__BackingField = (IWeapon_o *)0x0;
  if (pWVar2 != (WeaponObject_array *)0x0) {
    uVar1 = (uint)pWVar2->max_length;
    if (0 < (int)uVar1) {
      lVar3 = 0;
      do {
        if (uVar1 <= (uint)lVar3) {
                    /* WARNING: Subroutine does not return */
          il2cpp_codegen_raise_index_out_of_range_exception();
        }
        if ((pWVar2->m_Items[lVar3] == (WeaponObject_o *)0x0) ||
           (__this_00 = UnityEngine_Component__get_gameObject
                                  ((UnityEngine_Component_o *)pWVar2->m_Items[lVar3],
                                   (MethodInfo *)0x0), __this_00 == (UnityEngine_GameObject_o *)0x0)
           ) goto LAB_00e39ccc;
        UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
        uVar1 = (uint)pWVar2->max_length;
        lVar3 = lVar3 + 1;
      } while ((int)lVar3 < (int)uVar1);
    }
    return;
  }
LAB_00e39ccc:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$Move  @ VA 0xE39CD4 (file offset 0xE35CD4)
// il2cpp signature: void Player__Move (Player_o* __this, float deltaX, float deltaZ, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__Move(Player_o *__this,float deltaX,float deltaZ,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Collider_o *__this_00;
  UnityEngine_Transform_o *__this_01;
  UnityEngine_CharacterController_o *pUVar2;
  UnityEngine_Animator_o *pUVar3;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  MethodInfo *method_01;
  float *pfVar4;
  float deltaX_00;
  float fVar5;
  float fVar6;
  float fVar7;
  float fVar8;
  UnityEngine_Vector3_o UVar9;
  UnityEngine_Vector3_o UVar10;
  
  if ((bRam000000000205a1be & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7877);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8399);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6055);
    bRam000000000205a1be = 1;
    method = extraout_x1;
  }
  if (cRam000000000205a1e6 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo,method);
    cRam000000000205a1e6 = '\x01';
  }
  __this_00 = (UnityEngine_Collider_o *)(__this->fields)._charController;
  if (__this_00 != (UnityEngine_Collider_o *)0x0) {
    pfVar4 = *(float **)(_UnityEngine_Vector3_TypeInfo + 0xb8);
    fVar6 = *pfVar4;
    fVar5 = pfVar4[1];
    fVar7 = pfVar4[2];
    bVar1 = UnityEngine_Collider__get_enabled(__this_00,(MethodInfo *)0x0);
    if (bVar1) {
      fVar6 = Player__GetCurrentSpeed(__this,deltaX_00,deltaZ,method_00);
      fVar7 = fVar6 * deltaX;
      fVar8 = fVar6 * deltaZ;
      if (cRam000000000205a1e7 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8);
        cRam000000000205a1e7 = '\x01';
      }
      fVar5 = fVar8 * fVar8 + fVar5 * fVar5 + fVar7 * fVar7;
      if (fVar6 * fVar6 < fVar5) {
        if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        fVar5 = SQRT(fVar5);
        fVar7 = fVar6 * (fVar7 / fVar5);
        fVar8 = fVar6 * (fVar8 / fVar5);
      }
      fVar5 = (__this->fields).gravity;
      fVar6 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
      __this_01 = UnityEngine_Component__get_transform
                            ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (__this_01 == (UnityEngine_Transform_o *)0x0) goto LAB_00e3a014;
      UVar9.fields.z = fVar8 * fVar6;
      UVar9.fields.y = fVar5 * fVar6;
      UVar9.fields.x = fVar7 * fVar6;
      UVar9 = UnityEngine_Transform__TransformDirection(__this_01,UVar9,(MethodInfo *)0x0);
      fVar7 = UVar9.fields.z;
      fVar5 = UVar9.fields.y;
      fVar6 = UVar9.fields.x;
    }
    pUVar2 = (__this->fields)._charController;
    if (pUVar2 != (UnityEngine_CharacterController_o *)0x0) {
      UVar10.fields.y = fVar5;
      UVar10.fields.x = fVar6;
      UVar10.fields.z = fVar7;
      UnityEngine_CharacterController__Move(pUVar2,UVar10,(MethodInfo *)0x0);
      pUVar2 = (__this->fields)._charController;
      if (pUVar2 != (UnityEngine_CharacterController_o *)0x0) {
        UnityEngine_CharacterController__get_velocity(pUVar2,(MethodInfo *)0x0);
        pUVar2 = (__this->fields)._charController;
        if (pUVar2 != (UnityEngine_CharacterController_o *)0x0) {
          UVar9 = UnityEngine_CharacterController__get_velocity(pUVar2,(MethodInfo *)0x0);
          pUVar2 = (__this->fields)._charController;
          if (pUVar2 != (UnityEngine_CharacterController_o *)0x0) {
            UVar10 = UnityEngine_CharacterController__get_velocity(pUVar2,(MethodInfo *)0x0);
            if (cRam000000000205a0d2 == '\0') {
              il2cpp_codegen_initialize_runtime_metadata
                        (UVar10.fields.x,UVar10.fields.y,&DAT_01edf6c8);
              cRam000000000205a0d2 = '\x01';
            }
            if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            pUVar3 = (__this->fields)._animator;
            (__this->fields).right = false;
            (__this->fields).left = false;
            (__this->fields).up = false;
            (__this->fields).down = false;
            (__this->fields).horizontalSpeed =
                 SQRT(UVar9.fields.x * UVar9.fields.x + UVar10.fields.z * UVar10.fields.z);
            if (pUVar3 != (UnityEngine_Animator_o *)0x0) {
              UnityEngine_Animator__SetBool(pUVar3,_StringLiteral_7877,false,(MethodInfo *)0x0);
              pUVar3 = (__this->fields)._animator;
              if (pUVar3 != (UnityEngine_Animator_o *)0x0) {
                method_01 = (MethodInfo *)0x0;
                UnityEngine_Animator__SetBool(pUVar3,_StringLiteral_6055,false,(MethodInfo *)0x0);
                fVar6 = (__this->fields).horizontalSpeed;
                if (0.1 < fVar6) {
                  if (ABS(deltaZ) <= ABS(deltaX)) {
                    if (ABS(deltaX) <= 0.01) {
                      return;
                    }
                    Player__SetCrossHor(__this,0.0 <= deltaX,method_01);
                    pUVar3 = (__this->fields)._animator;
                    if (pUVar3 != (UnityEngine_Animator_o *)0x0) {
                      fVar6 = (__this->fields).horizontalSpeed;
                      goto LAB_00e39f84;
                    }
                  }
                  else {
                    if (ABS(deltaZ) <= 0.01) {
                      return;
                    }
                    if (0.0 <= deltaZ) {
                      pUVar3 = (__this->fields)._animator;
                      (__this->fields).up = true;
                      (__this->fields).down = false;
                      if (pUVar3 != (UnityEngine_Animator_o *)0x0) goto LAB_00e39f84;
                    }
                    else {
                      pUVar3 = (__this->fields)._animator;
                      (__this->fields).up = false;
                      (__this->fields).down = true;
                      if (pUVar3 != (UnityEngine_Animator_o *)0x0) {
                        fVar6 = -fVar6;
LAB_00e39f84:
                        UnityEngine_Animator__SetFloat
                                  (pUVar3,_StringLiteral_8399,fVar6,(MethodInfo *)0x0);
                        return;
                      }
                    }
                  }
                }
                else {
                  pUVar3 = (__this->fields)._animator;
                  if (pUVar3 != (UnityEngine_Animator_o *)0x0) {
                    fVar6 = 0.0;
                    goto LAB_00e39f84;
                  }
                }
              }
            }
          }
        }
      }
    }
  }
LAB_00e3a014:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$GetCurrentSpeed  @ VA 0xE3A018 (file offset 0xE36018)
// il2cpp signature: float Player__GetCurrentSpeed (Player_o* __this, float deltaX, float deltaZ, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float Player__GetCurrentSpeed(Player_o *__this,float deltaX,float deltaZ,MethodInfo *method)

{
  float fVar1;
  float fVar2;
  
  if ((__this->fields)._IsSitting_k__BackingField != false) {
    return (__this->fields).speedSitting;
  }
  if (deltaZ < 0.0) {
    return (__this->fields).speedBack;
  }
  if (((__this->fields).left == false) && ((__this->fields).right == false)) {
    fVar2 = (__this->fields).speed;
    fVar1 = PerkHelper__GetSpeedСoeff((MethodInfo *)0x0);
    return fVar2 * fVar1;
  }
  return (__this->fields).speedSide;
}



// ===== Player$$ClearCross  @ VA 0xE3A074 (file offset 0xE36074)
// il2cpp signature: void Player__ClearCross (Player_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__ClearCross(Player_o *__this,MethodInfo *method)

{
  (__this->fields).right = false;
  (__this->fields).left = false;
  (__this->fields).up = false;
  (__this->fields).down = false;
  return;
}



// ===== Player$$SetCrossVer  @ VA 0xE3A07C (file offset 0xE3607C)
// il2cpp signature: void Player__SetCrossVer (Player_o* __this, bool _up, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__SetCrossVer(Player_o *__this,bool _up,MethodInfo *method)

{
  (__this->fields).up = _up;
  (__this->fields).down = !_up;
  return;
}



// ===== Player$$SetCrossHor  @ VA 0xE3A08C (file offset 0xE3608C)
// il2cpp signature: void Player__SetCrossHor (Player_o* __this, bool _right, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__SetCrossHor(Player_o *__this,bool _right,MethodInfo *method)

{
  UnityEngine_Animator_o *pUVar1;
  
  if ((bRam000000000205a1bf & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7877);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6055);
    bRam000000000205a1bf = 1;
  }
  pUVar1 = (__this->fields)._animator;
  (__this->fields).right = _right;
  if (pUVar1 != (UnityEngine_Animator_o *)0x0) {
    UnityEngine_Animator__SetBool(pUVar1,_StringLiteral_7877,_right,(MethodInfo *)0x0);
    pUVar1 = (__this->fields)._animator;
    (__this->fields).left = !_right;
    if (pUVar1 != (UnityEngine_Animator_o *)0x0) {
      UnityEngine_Animator__SetBool(pUVar1,_StringLiteral_6055,!_right,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$Rotate  @ VA 0xE3A120 (file offset 0xE36120)
// il2cpp signature: void Player__Rotate (Player_o* __this, UnityEngine_Vector3_o rotation, float minimumVert, float maximumVert, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__Rotate(Player_o *__this,UnityEngine_Vector3_o rotation,float minimumVert,
                   float maximumVert,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Collider_o *__this_00;
  UnityEngine_Camera_o *pUVar2;
  UnityEngine_Transform_o *pUVar3;
  UnityEngine_Transform_o *pUVar4;
  float fVar5;
  float fVar6;
  UnityEngine_Vector3_o UVar7;
  
  __this_00 = (UnityEngine_Collider_o *)(__this->fields)._charController;
  if (__this_00 != (UnityEngine_Collider_o *)0x0) {
    bVar1 = UnityEngine_Collider__get_enabled(__this_00,(MethodInfo *)0x0);
    if (!bVar1) {
      return;
    }
    pUVar2 = (__this->fields)._camera;
    if ((pUVar2 != (UnityEngine_Camera_o *)0x0) &&
       (pUVar3 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)pUVar2,(MethodInfo *)0x0),
       pUVar3 != (UnityEngine_Transform_o *)0x0)) {
      UVar7 = UnityEngine_Transform__get_eulerAngles(pUVar3,(MethodInfo *)0x0);
      fVar5 = UVar7.fields.x - rotation.fields.x;
      pUVar2 = (__this->fields)._camera;
      fVar6 = fVar5 + -360.0;
      if (fVar5 <= 180.0) {
        fVar6 = fVar5;
      }
      if (fVar6 <= maximumVert) {
        maximumVert = fVar6;
      }
      if (minimumVert <= fVar6) {
        minimumVert = maximumVert;
      }
      if (pUVar2 != (UnityEngine_Camera_o *)0x0) {
        pUVar3 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)pUVar2,(MethodInfo *)0x0);
        pUVar2 = (__this->fields)._camera;
        if ((pUVar2 != (UnityEngine_Camera_o *)0x0) &&
           (pUVar4 = UnityEngine_Component__get_transform
                               ((UnityEngine_Component_o *)pUVar2,(MethodInfo *)0x0),
           pUVar4 != (UnityEngine_Transform_o *)0x0)) {
          UVar7 = UnityEngine_Transform__get_eulerAngles(pUVar4,(MethodInfo *)0x0);
          TransformExtention__SetEulerAngles
                    (pUVar3,minimumVert,UVar7.fields.y,0.0,(MethodInfo *)0x0);
          pUVar3 = UnityEngine_Component__get_transform
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
          pUVar4 = UnityEngine_Component__get_transform
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
          if (pUVar4 != (UnityEngine_Transform_o *)0x0) {
            UVar7 = UnityEngine_Transform__get_eulerAngles(pUVar4,(MethodInfo *)0x0);
            TransformExtention__SetEulerAngles
                      (pUVar3,0.0,rotation.fields.y + UVar7.fields.y,0.0,(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$Rotate  @ VA 0xE3A254 (file offset 0xE36254)
// il2cpp signature: void Player__Rotate (Player_o* __this, UnityEngine_Vector3_o rotation, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__Rotate(Player_o *__this,UnityEngine_Vector3_o rotation,MethodInfo *method)

{
  UnityEngine_Camera_o *pUVar1;
  UnityEngine_Transform_o *pUVar2;
  UnityEngine_Transform_o *pUVar3;
  UnityEngine_Vector3_o UVar4;
  
  pUVar1 = (__this->fields)._camera;
  if (pUVar1 != (UnityEngine_Camera_o *)0x0) {
    pUVar2 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)pUVar1,(MethodInfo *)0x0);
    pUVar1 = (__this->fields)._camera;
    if ((pUVar1 != (UnityEngine_Camera_o *)0x0) &&
       (pUVar3 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)pUVar1,(MethodInfo *)0x0),
       pUVar3 != (UnityEngine_Transform_o *)0x0)) {
      UVar4 = UnityEngine_Transform__get_eulerAngles(pUVar3,(MethodInfo *)0x0);
      TransformExtention__SetEulerAngles
                (pUVar2,rotation.fields.x,UVar4.fields.y,0.0,(MethodInfo *)0x0);
      pUVar2 = UnityEngine_Component__get_transform
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      pUVar3 = UnityEngine_Component__get_transform
                         ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      if (pUVar3 != (UnityEngine_Transform_o *)0x0) {
        UVar4 = UnityEngine_Transform__get_eulerAngles(pUVar3,(MethodInfo *)0x0);
        TransformExtention__SetEulerAngles
                  (pUVar2,0.0,rotation.fields.y + UVar4.fields.y,0.0,(MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$SitDown  @ VA 0xE3A304 (file offset 0xE36304)
// il2cpp signature: void Player__SitDown (Player_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__SitDown(Player_o *__this,MethodInfo *method)

{
  UnityEngine_Animator_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  
  if ((bRam000000000205a1c0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8266);
    bRam000000000205a1c0 = 1;
    method = extraout_x1;
  }
  __this_00 = (__this->fields)._animator;
  (__this->fields)._IsSitting_k__BackingField = true;
  if (__this_00 != (UnityEngine_Animator_o *)0x0) {
    UnityEngine_Animator__SetBool(__this_00,_StringLiteral_8266,true,(MethodInfo *)0x0);
    routine = Player__ChangeSitDownCapsule(__this,method_00);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(0,method);
}



// ===== Player$$ChangeSitDownCapsule  @ VA 0xE3A37C (file offset 0xE3637C)
// il2cpp signature: System_Collections_IEnumerator_o* Player__ChangeSitDownCapsule (Player_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * Player__ChangeSitDownCapsule(Player_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a1c1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Player_<ChangeSitDownCapsule>d__69_TypeInfo);
    bRam000000000205a1c1 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_Player_<ChangeSitDownCapsule>d__69_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Player.<ChangeSitDownCapsule>d__69$$.ctor  @ VA 0xE3A3DC (file offset 0xE363DC)
// il2cpp signature: void Player__ChangeSitDownCapsule_d__69___ctor (Player__ChangeSitDownCapsule_d__69_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player_<ChangeSitDownCapsule>d__69___ctor
               (Player__ChangeSitDownCapsule_d__69_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Player$$StandUp  @ VA 0xE3A404 (file offset 0xE36404)
// il2cpp signature: void Player__StandUp (Player_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__StandUp(Player_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Animator_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  
  if ((bRam000000000205a1c2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8266);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4763);
    bRam000000000205a1c2 = 1;
    method = extraout_x1;
  }
  bVar1 = Player__CanStand(__this,method);
  if (bVar1) {
    __this_00 = (__this->fields)._animator;
    (__this->fields)._IsSitting_k__BackingField = false;
    if (__this_00 != (UnityEngine_Animator_o *)0x0) {
      UnityEngine_Animator__SetBool(__this_00,_StringLiteral_8266,false,(MethodInfo *)0x0);
      routine = Player__ChangeStandUpCapsule(__this,method_00);
      UnityEngine_MonoBehaviour__StartCoroutine
                ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
      return;
    }
  }
  else {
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
    if ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8) != (MessageManager_o *)0x0) {
      MessageManager__ShowMessageWithDuration
                ((MessageManager_o *)**(undefined8 **)(_DAT_01edf848 + 0xb8),_StringLiteral_4763,
                 (MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$CanStand  @ VA 0xE3A510 (file offset 0xE36510)
// il2cpp signature: bool Player__CanStand (Player_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Player__CanStand(Player_o *__this,MethodInfo *method)

{
  UnityEngine_Vector3_Fields UVar1;
  bool bVar2;
  UnityEngine_Camera_o *pUVar3;
  UnityEngine_Transform_o *pUVar4;
  float fVar5;
  UnityEngine_Vector3_o UVar6;
  UnityEngine_RaycastHit_o UStack_90;
  
  if ((bRam000000000205a1c4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee00d0);
    bRam000000000205a1c4 = 1;
  }
  pUVar3 = (__this->fields)._camera;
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
  if ((pUVar3 != (UnityEngine_Camera_o *)0x0) &&
     (pUVar4 = UnityEngine_Component__get_transform
                         ((UnityEngine_Component_o *)pUVar3,(MethodInfo *)0x0),
     pUVar4 != (UnityEngine_Transform_o *)0x0)) {
    UVar6 = UnityEngine_Transform__get_position(pUVar4,(MethodInfo *)0x0);
    if (cRam000000000205a0ce == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
      cRam000000000205a0ce = '\x01';
    }
    UVar1 = *(UnityEngine_Vector3_Fields *)(*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x18);
    if (*(int *)(_DAT_01ee00d0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    UnityEngine_Physics__Raycast(UVar6,(UnityEngine_Vector3_o)UVar1,&UStack_90,(MethodInfo *)0x0);
    pUVar3 = (__this->fields)._camera;
    if ((pUVar3 != (UnityEngine_Camera_o *)0x0) &&
       (pUVar4 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)pUVar3,(MethodInfo *)0x0),
       pUVar4 != (UnityEngine_Transform_o *)0x0)) {
      UVar6 = UnityEngine_Transform__get_position(pUVar4,(MethodInfo *)0x0);
      if (cRam000000000205a0ce == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
        cRam000000000205a0ce = '\x01';
      }
      UVar1 = *(UnityEngine_Vector3_Fields *)
               (*(long *)(_UnityEngine_Vector3_TypeInfo + 0xb8) + 0x18);
      if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      UnityEngine_Debug__DrawRay(UVar6,(UnityEngine_Vector3_o)UVar1,(MethodInfo *)0x0);
      fVar5 = UnityEngine_RaycastHit__get_distance(&UStack_90,(MethodInfo *)0x0);
      if (fVar5 == 0.0) {
        bVar2 = true;
      }
      else {
        fVar5 = UnityEngine_RaycastHit__get_distance(&UStack_90,(MethodInfo *)0x0);
        bVar2 = (__this->fields)._distanceToStand <= fVar5;
      }
      return bVar2;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$ChangeStandUpCapsule  @ VA 0xE3A6E8 (file offset 0xE366E8)
// il2cpp signature: System_Collections_IEnumerator_o* Player__ChangeStandUpCapsule (Player_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o * Player__ChangeStandUpCapsule(Player_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a1c3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Player_<ChangeStandUpCapsule>d__71_TypeInfo);
    bRam000000000205a1c3 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_Player_<ChangeStandUpCapsule>d__71_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Player.<ChangeStandUpCapsule>d__71$$.ctor  @ VA 0xE3A748 (file offset 0xE36748)
// il2cpp signature: void Player__ChangeStandUpCapsule_d__71___ctor (Player__ChangeStandUpCapsule_d__71_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player_<ChangeStandUpCapsule>d__71___ctor
               (Player__ChangeStandUpCapsule_d__71_o *__this,int32_t __1__state,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Player$$Hide  @ VA 0xE3A770 (file offset 0xE36770)
// il2cpp signature: void Player__Hide (Player_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__Hide(Player_o *__this,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  MethodInfo *in_x3;
  Shelter_o *pSVar3;
  Enemy_o *__this_01;
  
  if ((bRam000000000205a1c5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a1c5 = 1;
    method = extraout_x1;
  }
  pSVar3 = (__this->fields)._possibleShelter;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar1 = UnityEngine_Object__op_Equality
                    ((UnityEngine_Object_o *)pSVar3,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    return;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[4].monitor != (void *)0x0)) {
    __this_01 = *(Enemy_o **)((long)pIVar2[4].monitor + 0x18);
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar1 = UnityEngine_Object__op_Inequality
                      ((UnityEngine_Object_o *)__this_01,(UnityEngine_Object_o *)0x0,
                       (MethodInfo *)0x0);
    if (bVar1) {
      if ((__this_01 == (Enemy_o *)0x0) ||
         (__this_00 = UnityEngine_Component__get_gameObject
                                ((UnityEngine_Component_o *)__this_01,(MethodInfo *)0x0),
         __this_00 == (UnityEngine_GameObject_o *)0x0)) goto LAB_00e3a88c;
      bVar1 = UnityEngine_GameObject__get_activeSelf(__this_00,(MethodInfo *)0x0);
      if ((bVar1) && (bVar1 = Enemy__LookingAtPlayer(__this_01,(MethodInfo *)0x0), bVar1)) {
        (__this_01->fields)._ShelterWithPlayer_k__BackingField = (__this->fields)._possibleShelter;
      }
    }
    method_00 = (MethodInfo *)0x0;
    Player__SetActive(__this,false,false,in_x3);
    pSVar3 = (__this->fields)._possibleShelter;
    (__this->fields)._currentShelter = pSVar3;
    if (pSVar3 != (Shelter_o *)0x0) {
      Shelter__SetActiveCamera(pSVar3,true,method_00);
      (__this->fields)._IsHidding_k__BackingField = true;
      return;
    }
  }
LAB_00e3a88c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$Unhide  @ VA 0xE3A890 (file offset 0xE36890)
// il2cpp signature: void Player__Unhide (Player_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__Unhide(Player_o *__this,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  UnityEngine_Transform_o *pUVar3;
  UnityEngine_Transform_o *pUVar4;
  MethodInfo *method_00;
  MethodInfo *in_x3;
  UnityEngine_Camera_o *pUVar5;
  Shelter_o *pSVar6;
  UnityEngine_Object_o *x;
  PlayerManager_o *__this_00;
  UnityEngine_Vector3_o UVar7;
  
  if ((bRam000000000205a1c6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a1c6 = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[4].monitor != (void *)0x0)) {
    x = *(UnityEngine_Object_o **)((long)pIVar2[4].monitor + 0x18);
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    bVar1 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if (bVar1) {
      if (x == (UnityEngine_Object_o *)0x0) goto LAB_00e3aa20;
      x[5].fields.m_CachedPtr = 0;
    }
    method_00 = (MethodInfo *)0x0;
    Player__SetActive(__this,true,false,in_x3);
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) &&
       (pUVar5 = (__this->fields)._camera, pUVar5 != (UnityEngine_Camera_o *)0x0)) {
      __this_00 = (PlayerManager_o *)pIVar2[3].monitor;
      pUVar3 = UnityEngine_Component__get_transform
                         ((UnityEngine_Component_o *)pUVar5,(MethodInfo *)0x0);
      if ((pUVar3 != (UnityEngine_Transform_o *)0x0) &&
         (UVar7 = UnityEngine_Transform__get_eulerAngles(pUVar3,(MethodInfo *)0x0),
         __this_00 != (PlayerManager_o *)0x0)) {
        PlayerManager__Rotate(__this_00,UVar7,(MethodInfo *)0x0);
        pUVar3 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        pSVar6 = (__this->fields)._currentShelter;
        if (((pSVar6 != (Shelter_o *)0x0) &&
            (pUVar5 = (pSVar6->fields).camShelter, pUVar5 != (UnityEngine_Camera_o *)0x0)) &&
           (pUVar4 = UnityEngine_Component__get_transform
                               ((UnityEngine_Component_o *)pUVar5,(MethodInfo *)0x0),
           pUVar4 != (UnityEngine_Transform_o *)0x0)) {
          UVar7 = UnityEngine_Transform__get_eulerAngles(pUVar4,(MethodInfo *)0x0);
          TransformExtention__SetEulerAngles(pUVar3,0.0,UVar7.fields.y,0.0,(MethodInfo *)0x0);
          pUVar5 = (__this->fields)._camera;
          if (pUVar5 != (UnityEngine_Camera_o *)0x0) {
            pUVar3 = UnityEngine_Component__get_transform
                               ((UnityEngine_Component_o *)pUVar5,(MethodInfo *)0x0);
            pUVar5 = (__this->fields)._camera;
            if ((pUVar5 != (UnityEngine_Camera_o *)0x0) &&
               (pUVar4 = UnityEngine_Component__get_transform
                                   ((UnityEngine_Component_o *)pUVar5,(MethodInfo *)0x0),
               pUVar4 != (UnityEngine_Transform_o *)0x0)) {
              UVar7 = UnityEngine_Transform__get_eulerAngles(pUVar4,(MethodInfo *)0x0);
              TransformExtention__SetEulerAngles(pUVar3,0.0,UVar7.fields.y,0.0,(MethodInfo *)0x0);
              pSVar6 = (__this->fields)._currentShelter;
              if (pSVar6 != (Shelter_o *)0x0) {
                Shelter__SetActiveCamera(pSVar6,false,method_00);
                (__this->fields)._currentShelter = (Shelter_o *)0x0;
                (__this->fields)._IsHidding_k__BackingField = false;
                return;
              }
            }
          }
        }
      }
    }
  }
LAB_00e3aa20:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$Die  @ VA 0xE3AA24 (file offset 0xE36A24)
// il2cpp signature: void Player__Die (Player_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__Die(Player_o *__this,MethodInfo *method)

{
  bool bVar1;
  Player_o *extraout_x0;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  MethodInfo *method_01;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_02;
  Shelter_o *pSVar2;
  Player_o *__this_00;
  
  if ((bRam000000000205a1c7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a1c7 = 1;
    method = extraout_x1;
  }
  pSVar2 = (__this->fields)._currentShelter;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pSVar2,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  __this_00 = (Player_o *)(ulong)bVar1;
  method_02 = method_00;
  if (bVar1) {
    pSVar2 = (__this->fields)._currentShelter;
    if (pSVar2 == (Shelter_o *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    bVar1 = Shelter__IsActiveCamera(pSVar2,method_00);
    __this_00 = (Player_o *)(ulong)bVar1;
    method_02 = method_01;
    if (bVar1) {
      Player__Unhide(__this,method_01);
      __this_00 = extraout_x0;
      method_02 = extraout_x1_00;
    }
  }
  Player__Respawn(__this_00,method_02);
  return;
}



// ===== Player$$Respawn  @ VA 0xE3AAA8 (file offset 0xE36AA8)
// il2cpp signature: void Player__Respawn (Player_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__Respawn(Player_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  
  if ((bRam000000000205a1c8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7286);
    bRam000000000205a1c8 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) &&
     ((LevelManager_o *)pIVar1[5].monitor != (LevelManager_o *)0x0)) {
    LevelManager__ActivateBedroom((LevelManager_o *)pIVar1[5].monitor,(MethodInfo *)0x0);
    pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar1 != (Il2CppObject *)0x0) &&
       ((PlayerManager_o *)pIVar1[3].monitor != (PlayerManager_o *)0x0)) {
      PlayerManager__Create((PlayerManager_o *)pIVar1[3].monitor,0,1,true,(MethodInfo *)0x0);
      pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar1 != (Il2CppObject *)0x0) &&
         ((MusicManager_o *)pIVar1[6].monitor != (MusicManager_o *)0x0)) {
        MusicManager__Play((MusicManager_o *)pIVar1[6].monitor,_StringLiteral_7286,false,
                           (MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$SetPossibleShelter  @ VA 0xE3AB60 (file offset 0xE36B60)
// il2cpp signature: void Player__SetPossibleShelter (Player_o* __this, Shelter_o* shelter, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__SetPossibleShelter(Player_o *__this,Shelter_o *shelter,MethodInfo *method)

{
  (__this->fields)._possibleShelter = shelter;
  return;
}



// ===== Player$$SetSavePoint  @ VA 0xE3AB68 (file offset 0xE36B68)
// il2cpp signature: void Player__SetSavePoint (Player_o* __this, System_Nullable_PlayerStartPoint__o savePoint, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__SetSavePoint
               (Player_o *__this,System_Nullable_PlayerStartPoint__o savePoint,MethodInfo *method)

{
  (__this->fields)._SavePoint_k__BackingField.fields = savePoint.fields;
  return;
}



// ===== Player$$MoveToStartPoint  @ VA 0xE3AB70 (file offset 0xE36B70)
// il2cpp signature: void Player__MoveToStartPoint (Player_o* __this, int32_t startPoint, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__MoveToStartPoint(Player_o *__this,int32_t startPoint,MethodInfo *method)

{
  int iVar1;
  Il2CppObject *__this_00;
  System_Object_array *source;
  System_Func_TSource__bool__o *predicate;
  UnityEngine_GameObject_o *gameObject;
  UnityEngine_Transform_o *pUVar2;
  UnityEngine_Transform_o *__this_01;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar3;
  UnityEngine_Vector3_o UVar4;
  UnityEngine_Component_o *pUStack_48;
  
  if ((bRam000000000205a1c9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Linq_Enumerable_Single<PlayerLevelStart>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7bd0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Object_FindObjectsOfType<PlayerLevelStart>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_Player_<>c__DisplayClass79_0_<MoveToStartPoint>b__0__);
    il2cpp_codegen_initialize_runtime_metadata(&Player_<>c__DisplayClass79_0_TypeInfo);
    bRam000000000205a1c9 = 1;
  }
  __this_00 = (Il2CppObject *)il2cpp_codegen_object_new(_Player_<>c__DisplayClass79_0_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  if (__this_00 != (Il2CppObject *)0x0) {
    iVar1 = *(int *)(_DAT_01edfdb0 + 0xe4);
    *(int32_t *)&__this_00[1].klass = startPoint;
    if (iVar1 == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    source = UnityEngine_Object__FindObjectsOfType<object>
                       (_Method_UnityEngine_Object_FindObjectsOfType<PlayerLevelStart>__);
    predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7bd0);
    System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
    UVar3 = System_Linq_Enumerable__Single<__Il2CppFullySharedGenericType>
                      ((System_Collections_Generic_IEnumerable_TSource__o *)source,predicate,
                       (MethodInfo_F1E490 *)&stack0xffffffffffffffb8);
    if (pUStack_48 != (UnityEngine_Component_o *)0x0) {
      if (*(char *)((long)&pUStack_48[1].monitor + 4) != '\0') {
        Player__SitDown(__this,(MethodInfo *)UVar3.monitor);
      }
      gameObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
      pUVar2 = UnityEngine_Component__get_transform(pUStack_48,(MethodInfo *)0x0);
      if (pUVar2 != (UnityEngine_Transform_o *)0x0) {
        UVar4 = UnityEngine_Transform__get_position(pUVar2,(MethodInfo *)0x0);
        Teleport__Move(gameObject,UVar4,(MethodInfo *)0x0);
        pUVar2 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
        __this_01 = UnityEngine_Component__get_transform(pUStack_48,(MethodInfo *)0x0);
        if ((__this_01 != (UnityEngine_Transform_o *)0x0) &&
           (UVar4 = UnityEngine_Transform__get_eulerAngles(__this_01,(MethodInfo *)0x0),
           pUVar2 != (UnityEngine_Transform_o *)0x0)) {
          UnityEngine_Transform__set_eulerAngles(pUVar2,UVar4,(MethodInfo *)0x0);
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player.<>c__DisplayClass79_0$$.ctor  @ VA 0xE3AD24 (file offset 0xE36D24)
// il2cpp signature: void Player___c__DisplayClass79_0___ctor (Player___c__DisplayClass79_0_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player_<>c__DisplayClass79_0___ctor(Player___c__DisplayClass79_0_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Player$$MoveToObject  @ VA 0xE3AD2C (file offset 0xE36D2C)
// il2cpp signature: void Player__MoveToObject (Player_o* __this, UnityEngine_GameObject_o* gameObject, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__MoveToObject(Player_o *__this,UnityEngine_GameObject_o *gameObject,MethodInfo *method)

{
  UnityEngine_Transform_o *pUVar1;
  Il2CppObject *pIVar2;
  PlayerManager_o *__this_00;
  UnityEngine_Vector3_o UVar3;
  UnityEngine_Vector3_o UVar4;
  
  if ((bRam000000000205a1ca & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a1ca = 1;
  }
  if ((gameObject != (UnityEngine_GameObject_o *)0x0) &&
     (pUVar1 = UnityEngine_GameObject__get_transform(gameObject,(MethodInfo *)0x0),
     pUVar1 != (UnityEngine_Transform_o *)0x0)) {
    UVar3 = UnityEngine_Transform__get_position(pUVar1,(MethodInfo *)0x0);
    pUVar1 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (pUVar1 != (UnityEngine_Transform_o *)0x0) {
      UVar4 = UnityEngine_Transform__get_position(pUVar1,(MethodInfo *)0x0);
      UVar3.fields.y = UVar4.fields.y;
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if ((pIVar2 != (Il2CppObject *)0x0) &&
         ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
        PlayerManager__Move((PlayerManager_o *)pIVar2[3].monitor,UVar3,(MethodInfo *)0x0);
        pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
        if (pIVar2 != (Il2CppObject *)0x0) {
          __this_00 = (PlayerManager_o *)pIVar2[3].monitor;
          pUVar1 = UnityEngine_GameObject__get_transform(gameObject,(MethodInfo *)0x0);
          if ((pUVar1 != (UnityEngine_Transform_o *)0x0) &&
             (UVar3 = UnityEngine_Transform__get_eulerAngles(pUVar1,(MethodInfo *)0x0),
             __this_00 != (PlayerManager_o *)0x0)) {
            PlayerManager__Rotate(__this_00,UVar3,(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$HaveFlashlight  @ VA 0xE3AE20 (file offset 0xE36E20)
// il2cpp signature: bool Player__HaveFlashlight (Player_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Player__HaveFlashlight(Player_o *__this,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  System_Func_TSource__bool__o *predicate;
  
  if ((bRam000000000205a1cb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Any<InventoryCell>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7ac8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Player_<>c_<HaveFlashlight>b__81_0__);
    il2cpp_codegen_initialize_runtime_metadata(&Player_<>c_TypeInfo);
    bRam000000000205a1cb = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[4].klass != (Il2CppClass *)0x0)) {
    source = (System_Collections_Generic_IEnumerable_TSource__o *)
             ((pIVar2[4].klass)->_1).byval_arg.data;
    if (*(int *)(_Player_<>c_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    predicate = *(System_Func_TSource__bool__o **)(*(long *)(_Player_<>c_TypeInfo + 0xb8) + 8);
    if (predicate == (System_Func_TSource__bool__o *)0x0) {
      if (*(int *)(_Player_<>c_TypeInfo + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7ac8);
      System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
      *(System_Func_TSource__bool__o **)(*(long *)(_Player_<>c_TypeInfo + 0xb8) + 8) = predicate;
    }
    bVar1 = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                      (source,predicate,_Method_System_Linq_Enumerable_Any<InventoryCell>__);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$OnFlashlight  @ VA 0xE3AF3C (file offset 0xE36F3C)
// il2cpp signature: void Player__OnFlashlight (Player_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__OnFlashlight(Player_o *__this,MethodInfo *method)

{
  UnityEngine_Light_o *__this_00;
  
  __this_00 = (__this->fields)._flashlight;
  (__this->fields)._FlashlightOn_k__BackingField = true;
  if (__this_00 != (UnityEngine_Light_o *)0x0) {
    UnityEngine_Behaviour__set_enabled((UnityEngine_Behaviour_o *)__this_00,true,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$OffFlashlight  @ VA 0xE3AF64 (file offset 0xE36F64)
// il2cpp signature: void Player__OffFlashlight (Player_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__OffFlashlight(Player_o *__this,MethodInfo *method)

{
  UnityEngine_Light_o *__this_00;
  
  __this_00 = (__this->fields)._flashlight;
  (__this->fields)._FlashlightOn_k__BackingField = false;
  if (__this_00 != (UnityEngine_Light_o *)0x0) {
    UnityEngine_Behaviour__set_enabled((UnityEngine_Behaviour_o *)__this_00,false,(MethodInfo *)0x0)
    ;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$LockControl  @ VA 0xE3AF88 (file offset 0xE36F88)
// il2cpp signature: void Player__LockControl (Player_o* __this, bool isLock, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__LockControl(Player_o *__this,bool isLock,MethodInfo *method)

{
  UnityEngine_Collider_o *__this_00;
  UnityEngine_CharacterController_o *__this_01;
  
  __this_01 = (__this->fields)._charController;
  if (cRam000000000205a1e6 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
    cRam000000000205a1e6 = '\x01';
  }
  if (__this_01 != (UnityEngine_CharacterController_o *)0x0) {
    UnityEngine_CharacterController__Move
              (__this_01,
               (UnityEngine_Vector3_o)
               **(UnityEngine_Vector3_Fields **)(_UnityEngine_Vector3_TypeInfo + 0xb8),
               (MethodInfo *)0x0);
    __this_00 = (UnityEngine_Collider_o *)(__this->fields)._charController;
    if (__this_00 != (UnityEngine_Collider_o *)0x0) {
      UnityEngine_Collider__set_enabled(__this_00,(bool)((isLock ^ 0xffU) & 1),(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$OnControllerColliderHit  @ VA 0xE3B010 (file offset 0xE37010)
// il2cpp signature: void Player__OnControllerColliderHit (Player_o* __this, UnityEngine_ControllerColliderHit_o* hit, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__OnControllerColliderHit
               (Player_o *__this,UnityEngine_ControllerColliderHit_o *hit,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Collider_o *__this_00;
  UnityEngine_Object_o *x;
  float fVar2;
  UnityEngine_Vector3_o UVar3;
  UnityEngine_Vector3_o value;
  
  if ((bRam000000000205a1cc & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a1cc = 1;
  }
  if ((hit != (UnityEngine_ControllerColliderHit_o *)0x0) &&
     (__this_00 = UnityEngine_ControllerColliderHit__get_collider(hit,(MethodInfo *)0x0),
     __this_00 != (UnityEngine_Collider_o *)0x0)) {
    x = (UnityEngine_Object_o *)
        UnityEngine_Collider__get_attachedRigidbody(__this_00,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
    }
    bVar1 = UnityEngine_Object__op_Inequality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if (bVar1) {
      if (x == (UnityEngine_Object_o *)0x0) goto LAB_00e3b0e0;
      bVar1 = UnityEngine_Rigidbody__get_isKinematic((UnityEngine_Rigidbody_o *)x,(MethodInfo *)0x0)
      ;
      if (!bVar1) {
        UVar3 = UnityEngine_ControllerColliderHit__get_moveDirection(hit,(MethodInfo *)0x0);
        fVar2 = (__this->fields).pushForce;
        value.fields.x = UVar3.fields.x * fVar2;
        value.fields.y = UVar3.fields.y * fVar2;
        value.fields.z = UVar3.fields.z * fVar2;
        UnityEngine_Rigidbody__set_linearVelocity
                  ((UnityEngine_Rigidbody_o *)x,value,(MethodInfo *)0x0);
        return;
      }
    }
    return;
  }
LAB_00e3b0e0:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player$$RotateOnClown  @ VA 0xE3B0E4 (file offset 0xE370E4)
// il2cpp signature: void Player__RotateOnClown (Player_o* __this, Enemy_o* enemy, float speed, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player__RotateOnClown(Player_o *__this,Enemy_o *enemy,float speed,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  routine = Player__RotateOnClownCoroutine(__this,enemy,speed,method);
  UnityEngine_MonoBehaviour__StartCoroutine
            ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
  return;
}



// ===== Player$$RotateOnClownCoroutine  @ VA 0xE3B104 (file offset 0xE37104)
// il2cpp signature: System_Collections_IEnumerator_o* Player__RotateOnClownCoroutine (Player_o* __this, Enemy_o* enemy, float speed, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
Player__RotateOnClownCoroutine(Player_o *__this,Enemy_o *enemy,float speed,MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a1cd & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Player_<RotateOnClownCoroutine>d__87_TypeInfo);
    bRam000000000205a1cd = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_Player_<RotateOnClownCoroutine>d__87_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)enemy;
  __this_00[2].monitor = __this;
  *(float *)&__this_00[3].klass = speed;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Player.<RotateOnClownCoroutine>d__87$$.ctor  @ VA 0xE3B180 (file offset 0xE37180)
// il2cpp signature: void Player__RotateOnClownCoroutine_d__87___ctor (Player__RotateOnClownCoroutine_d__87_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player_<RotateOnClownCoroutine>d__87___ctor
               (Player__RotateOnClownCoroutine_d__87_o *__this,int32_t __1__state,MethodInfo *method
               )

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Player$$.ctor  @ VA 0xE3B1A8 (file offset 0xE371A8)
// il2cpp signature: void Player___ctor (Player_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player___ctor(Player_o *__this,MethodInfo *method)

{
  (__this->fields)._sitCenter.fields.y = 0.46;
  (__this->fields)._sitCenter.fields.z = 0.18;
  (__this->fields)._sitHeight = 0.7;
  (__this->fields)._sitCenter.fields.x = 0.0;
  (__this->fields)._defaultRadius = 0.33;
  (__this->fields)._defaultCenter.fields.x = 0.0;
  (__this->fields)._sitRadius = 0.46;
  (__this->fields)._defautHeight = 1.45;
  (__this->fields)._defaultCenter.fields.y = 0.77;
  (__this->fields)._defaultCenter.fields.z = 0.08;
  (__this->fields).speedSide = 2.5;
  (__this->fields).speedSitting = 2.0;
  (__this->fields).speed = 4.5;
  (__this->fields).speedBack = 3.5;
  (__this->fields)._distanceToStand = 1.0;
  (__this->fields).gravity = -9.8;
  (__this->fields).pushForce = 3.0;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Player.<>c$$.cctor  @ VA 0xE3B1F0 (file offset 0xE371F0)
// il2cpp signature: void Player___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a1ce & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Player_<>c_TypeInfo);
    bRam000000000205a1ce = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_Player_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_Player_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== Player.<>c$$.ctor  @ VA 0xE3B24C (file offset 0xE3724C)
// il2cpp signature: void Player___c___ctor (Player___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player_<>c___ctor(Player___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Player.<>c$$<HaveFlashlight>b__81_0  @ VA 0xE3B254 (file offset 0xE37254)
// il2cpp signature: bool Player___c___HaveFlashlight_b__81_0 (Player___c_o* __this, InventoryCell_o* x, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Player_<>c__<HaveFlashlight>b__81_0(Player___c_o *__this,InventoryCell_o *x,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a1cf & 1) == 0) {
    __this = (Player___c_o *)il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4611);
    bRam000000000205a1cf = 1;
  }
  if (x != (InventoryCell_o *)0x0) {
    bVar1 = System_String__op_Equality((x->fields).name,_StringLiteral_4611,(MethodInfo *)0x0);
    return bVar1;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception(__this);
}



// ===== Player.<>c__DisplayClass79_0$$<MoveToStartPoint>b__0  @ VA 0xE3B2A8 (file offset 0xE372A8)
// il2cpp signature: bool Player___c__DisplayClass79_0___MoveToStartPoint_b__0 (Player___c__DisplayClass79_0_o* __this, PlayerLevelStart_o* x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Player_<>c__DisplayClass79_0__<MoveToStartPoint>b__0
               (Player___c__DisplayClass79_0_o *__this,PlayerLevelStart_o *x,MethodInfo *method)

{
  if (x != (PlayerLevelStart_o *)0x0) {
    return (x->fields).startPoint == (__this->fields).startPoint;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player.<ChangeSitDownCapsule>d__69$$System.IDisposable.Dispose  @ VA 0xE3B2C8 (file offset 0xE372C8)
// il2cpp signature: void Player__ChangeSitDownCapsule_d__69__System_IDisposable_Dispose (Player__ChangeSitDownCapsule_d__69_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player_<ChangeSitDownCapsule>d__69__System_IDisposable_Dispose
               (Player__ChangeSitDownCapsule_d__69_o *__this,MethodInfo *method)

{
  return;
}



// ===== Player.<ChangeSitDownCapsule>d__69$$MoveNext  @ VA 0xE3B2CC (file offset 0xE372CC)
// il2cpp signature: bool Player__ChangeSitDownCapsule_d__69__MoveNext (Player__ChangeSitDownCapsule_d__69_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Player_<ChangeSitDownCapsule>d__69__MoveNext
               (Player__ChangeSitDownCapsule_d__69_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_CharacterController_o *pUVar2;
  UnityEngine_WaitForSeconds_o *__this_00;
  MethodInfo *extraout_x1;
  Player_o *pPVar3;
  
  if ((bRam000000000205a1d0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a1d0 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    __this_00 = (UnityEngine_WaitForSeconds_o *)
                il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo,method);
    UnityEngine_WaitForSeconds___ctor(__this_00,0.25,(MethodInfo *)0x0);
    (__this->fields).__2__current = (Il2CppObject *)__this_00;
    (__this->fields).__1__state = 1;
  }
  else if (iVar1 == 1) {
    pPVar3 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if ((pPVar3 != (Player_o *)0x0) &&
       (pUVar2 = (pPVar3->fields)._charController,
       pUVar2 != (UnityEngine_CharacterController_o *)0x0)) {
      UnityEngine_CharacterController__set_height
                (pUVar2,(pPVar3->fields)._sitHeight,(MethodInfo *)0x0);
      pUVar2 = (pPVar3->fields)._charController;
      if (pUVar2 != (UnityEngine_CharacterController_o *)0x0) {
        UnityEngine_CharacterController__set_center
                  (pUVar2,(UnityEngine_Vector3_o)(pPVar3->fields)._sitCenter.fields,
                   (MethodInfo *)0x0);
        pUVar2 = (pPVar3->fields)._charController;
        if (pUVar2 != (UnityEngine_CharacterController_o *)0x0) {
          UnityEngine_CharacterController__set_radius
                    (pUVar2,(pPVar3->fields)._sitRadius,(MethodInfo *)0x0);
          goto LAB_00e3b390;
        }
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
LAB_00e3b390:
  return iVar1 == 0;
}



// ===== Player.<ChangeSitDownCapsule>d__69$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3B3A8 (file offset 0xE373A8)
// il2cpp signature: Il2CppObject* Player__ChangeSitDownCapsule_d__69__System_Collections_Generic_IEnumerator_System_Object__get_Current (Player__ChangeSitDownCapsule_d__69_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Player_<ChangeSitDownCapsule>d__69__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Player__ChangeSitDownCapsule_d__69_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Player.<ChangeSitDownCapsule>d__69$$System.Collections.IEnumerator.Reset  @ VA 0xE3B3B0 (file offset 0xE373B0)
// il2cpp signature: void Player__ChangeSitDownCapsule_d__69__System_Collections_IEnumerator_Reset (Player__ChangeSitDownCapsule_d__69_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player_<ChangeSitDownCapsule>d__69__System_Collections_IEnumerator_Reset
               (Player__ChangeSitDownCapsule_d__69_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_Player_<ChangeSitDownCapsule>d__69_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Player.<ChangeSitDownCapsule>d__69$$System.Collections.IEnumerator.get_Current  @ VA 0xE3B3E8 (file offset 0xE373E8)
// il2cpp signature: Il2CppObject* Player__ChangeSitDownCapsule_d__69__System_Collections_IEnumerator_get_Current (Player__ChangeSitDownCapsule_d__69_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Player_<ChangeSitDownCapsule>d__69__System_Collections_IEnumerator_get_Current
          (Player__ChangeSitDownCapsule_d__69_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Player.<ChangeStandUpCapsule>d__71$$System.IDisposable.Dispose  @ VA 0xE3B3F0 (file offset 0xE373F0)
// il2cpp signature: void Player__ChangeStandUpCapsule_d__71__System_IDisposable_Dispose (Player__ChangeStandUpCapsule_d__71_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player_<ChangeStandUpCapsule>d__71__System_IDisposable_Dispose
               (Player__ChangeStandUpCapsule_d__71_o *__this,MethodInfo *method)

{
  return;
}



// ===== Player.<ChangeStandUpCapsule>d__71$$MoveNext  @ VA 0xE3B3F4 (file offset 0xE373F4)
// il2cpp signature: bool Player__ChangeStandUpCapsule_d__71__MoveNext (Player__ChangeStandUpCapsule_d__71_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Player_<ChangeStandUpCapsule>d__71__MoveNext
               (Player__ChangeStandUpCapsule_d__71_o *__this,MethodInfo *method)

{
  int iVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  UnityEngine_CharacterController_o *pUVar4;
  UnityEngine_WaitForSeconds_o *__this_00;
  Player_o *pPVar5;
  UnityEngine_Vector3_o value;
  
  if ((bRam000000000205a1d1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSeconds_TypeInfo);
    bRam000000000205a1d1 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pPVar5 = (__this->fields).__4__this;
  if (iVar1 == 0) {
    (__this->fields).__1__state = -1;
    if ((pPVar5 != (Player_o *)0x0) &&
       (pUVar4 = (pPVar5->fields)._charController,
       pUVar4 != (UnityEngine_CharacterController_o *)0x0)) {
      UnityEngine_CharacterController__set_height
                (pUVar4,(pPVar5->fields)._defautHeight,(MethodInfo *)0x0);
      pUVar4 = (pPVar5->fields)._charController;
      if (pUVar4 != (UnityEngine_CharacterController_o *)0x0) {
        uVar2 = (pPVar5->fields)._defaultCenter.fields.x;
        uVar3 = (pPVar5->fields)._defaultCenter.fields.y;
        value.fields.y = (float)uVar3;
        value.fields.x = (float)uVar2;
        value.fields.z = (pPVar5->fields)._sitCenter.fields.z;
        UnityEngine_CharacterController__set_center(pUVar4,value,(MethodInfo *)0x0);
        __this_00 = (UnityEngine_WaitForSeconds_o *)
                    il2cpp_codegen_object_new(_UnityEngine_WaitForSeconds_TypeInfo);
        UnityEngine_WaitForSeconds___ctor(__this_00,0.25,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)__this_00;
        (__this->fields).__1__state = 1;
        goto LAB_00e3b4d4;
      }
    }
  }
  else {
    if (iVar1 != 1) {
LAB_00e3b4d4:
      return iVar1 == 0;
    }
    (__this->fields).__1__state = -1;
    if ((pPVar5 != (Player_o *)0x0) &&
       (pUVar4 = (pPVar5->fields)._charController,
       pUVar4 != (UnityEngine_CharacterController_o *)0x0)) {
      UnityEngine_CharacterController__set_radius
                (pUVar4,(pPVar5->fields)._defaultRadius,(MethodInfo *)0x0);
      pUVar4 = (pPVar5->fields)._charController;
      if (pUVar4 != (UnityEngine_CharacterController_o *)0x0) {
        UnityEngine_CharacterController__set_center
                  (pUVar4,(UnityEngine_Vector3_o)(pPVar5->fields)._defaultCenter.fields,
                   (MethodInfo *)0x0);
        goto LAB_00e3b4d4;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player.<ChangeStandUpCapsule>d__71$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3B4EC (file offset 0xE374EC)
// il2cpp signature: Il2CppObject* Player__ChangeStandUpCapsule_d__71__System_Collections_Generic_IEnumerator_System_Object__get_Current (Player__ChangeStandUpCapsule_d__71_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Player_<ChangeStandUpCapsule>d__71__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Player__ChangeStandUpCapsule_d__71_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Player.<ChangeStandUpCapsule>d__71$$System.Collections.IEnumerator.Reset  @ VA 0xE3B4F4 (file offset 0xE374F4)
// il2cpp signature: void Player__ChangeStandUpCapsule_d__71__System_Collections_IEnumerator_Reset (Player__ChangeStandUpCapsule_d__71_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player_<ChangeStandUpCapsule>d__71__System_Collections_IEnumerator_Reset
               (Player__ChangeStandUpCapsule_d__71_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_Player_<ChangeStandUpCapsule>d__71_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Player.<ChangeStandUpCapsule>d__71$$System.Collections.IEnumerator.get_Current  @ VA 0xE3B52C (file offset 0xE3752C)
// il2cpp signature: Il2CppObject* Player__ChangeStandUpCapsule_d__71__System_Collections_IEnumerator_get_Current (Player__ChangeStandUpCapsule_d__71_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Player_<ChangeStandUpCapsule>d__71__System_Collections_IEnumerator_get_Current
          (Player__ChangeStandUpCapsule_d__71_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Player.<RotateOnClownCoroutine>d__87$$System.IDisposable.Dispose  @ VA 0xE3B534 (file offset 0xE37534)
// il2cpp signature: void Player__RotateOnClownCoroutine_d__87__System_IDisposable_Dispose (Player__RotateOnClownCoroutine_d__87_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player_<RotateOnClownCoroutine>d__87__System_IDisposable_Dispose
               (Player__RotateOnClownCoroutine_d__87_o *__this,MethodInfo *method)

{
  return;
}



// ===== Player.<RotateOnClownCoroutine>d__87$$MoveNext  @ VA 0xE3B538 (file offset 0xE37538)
// il2cpp signature: bool Player__RotateOnClownCoroutine_d__87__MoveNext (Player__RotateOnClownCoroutine_d__87_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Player_<RotateOnClownCoroutine>d__87__MoveNext
               (Player__RotateOnClownCoroutine_d__87_o *__this,MethodInfo *method)

{
  int iVar1;
  Enemy_o *pEVar2;
  UnityEngine_Transform_o *pUVar3;
  UnityEngine_Camera_o *pUVar4;
  float *pfVar5;
  Player_o *__this_00;
  float fVar6;
  float fVar7;
  float fVar8;
  float fVar9;
  float fVar10;
  float fVar11;
  float fVar12;
  UnityEngine_Vector3_o UVar13;
  UnityEngine_Vector3_o UVar14;
  UnityEngine_Vector3_o euler;
  UnityEngine_Vector3_o UVar15;
  UnityEngine_Vector3_o euler_00;
  UnityEngine_Vector3_o euler_01;
  UnityEngine_Quaternion_o UVar16;
  UnityEngine_Component_o *pUStack_38;
  
  if ((bRam000000000205a1d2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponentInChildren<EnemyLook>__);
    bRam000000000205a1d2 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  __this_00 = (__this->fields).__4__this;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    pEVar2 = (__this->fields).enemy;
    (__this->fields)._elapsed_5__2 = 0.0;
    (__this->fields).__1__state = -1;
    if (((pEVar2 == (Enemy_o *)0x0) ||
        (UnityEngine_Component__GetComponentInChildren<__Il2CppFullySharedGenericType>
                   ((UnityEngine_Component_o *)pEVar2,(MethodInfo_F0B99C *)&stack0xffffffffffffffc8)
        , __this_00 == (Player_o *)0x0)) ||
       (pUVar3 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
       pUVar3 == (UnityEngine_Transform_o *)0x0)) goto LAB_00e3ba10;
    UVar16 = UnityEngine_Transform__get_rotation(pUVar3,(MethodInfo *)0x0);
    (__this->fields)._from_5__3.fields.x = UVar16.fields.x;
    (__this->fields)._from_5__3.fields.y = UVar16.fields.y;
    (__this->fields)._from_5__3.fields.z = UVar16.fields.z;
    (__this->fields)._from_5__3.fields.w = UVar16.fields.w;
    pUVar4 = (__this_00->fields)._camera;
    if ((pUVar4 == (UnityEngine_Camera_o *)0x0) ||
       (pUVar3 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)pUVar4,(MethodInfo *)0x0),
       pUVar3 == (UnityEngine_Transform_o *)0x0)) goto LAB_00e3ba10;
    UVar16 = UnityEngine_Transform__get_rotation(pUVar3,(MethodInfo *)0x0);
    pEVar2 = (__this->fields).enemy;
    (__this->fields)._fromCam_5__4.fields.x = UVar16.fields.x;
    (__this->fields)._fromCam_5__4.fields.y = UVar16.fields.y;
    (__this->fields)._fromCam_5__4.fields.z = UVar16.fields.z;
    (__this->fields)._fromCam_5__4.fields.w = UVar16.fields.w;
    if (pEVar2 == (Enemy_o *)0x0) goto LAB_00e3ba10;
    UVar13 = Enemy__get_Position(pEVar2,(MethodInfo *)0x0);
    pUVar3 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    if (pUVar3 == (UnityEngine_Transform_o *)0x0) goto LAB_00e3ba10;
    UVar14 = UnityEngine_Transform__get_position(pUVar3,(MethodInfo *)0x0);
    if (cRam000000000205a1e2 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8);
      cRam000000000205a1e2 = '\x01';
    }
    fVar8 = UVar13.fields.x - UVar14.fields.x;
    fVar10 = UVar13.fields.y - UVar14.fields.y;
    fVar9 = UVar13.fields.z - UVar14.fields.z;
    if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    fVar6 = SQRT(fVar9 * fVar9 + fVar8 * fVar8 + fVar10 * fVar10);
    if (fVar6 <= 1e-05) {
      if (cRam000000000205a1e6 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
        cRam000000000205a1e6 = '\x01';
      }
      pfVar5 = *(float **)(_UnityEngine_Vector3_TypeInfo + 0xb8);
      fVar8 = *pfVar5;
      fVar10 = pfVar5[1];
      fVar9 = pfVar5[2];
    }
    else {
      fVar8 = fVar8 / fVar6;
      fVar10 = fVar10 / fVar6;
      fVar9 = fVar9 / fVar6;
    }
    if ((pUStack_38 == (UnityEngine_Component_o *)0x0) ||
       (pUVar3 = UnityEngine_Component__get_transform(pUStack_38,(MethodInfo *)0x0),
       pUVar3 == (UnityEngine_Transform_o *)0x0)) goto LAB_00e3ba10;
    UVar13 = UnityEngine_Transform__get_position(pUVar3,(MethodInfo *)0x0);
    pUVar4 = (__this_00->fields)._camera;
    if ((pUVar4 == (UnityEngine_Camera_o *)0x0) ||
       (pUVar3 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)pUVar4,(MethodInfo *)0x0),
       pUVar3 == (UnityEngine_Transform_o *)0x0)) goto LAB_00e3ba10;
    UVar14 = UnityEngine_Transform__get_position(pUVar3,(MethodInfo *)0x0);
    if (cRam000000000205a1e2 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf6c8);
      cRam000000000205a1e2 = '\x01';
    }
    fVar11 = UVar13.fields.x - UVar14.fields.x;
    fVar12 = UVar13.fields.y - UVar14.fields.y;
    fVar6 = UVar13.fields.z - UVar14.fields.z;
    if (*(int *)(_DAT_01edf6c8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    fVar7 = SQRT(fVar6 * fVar6 + fVar11 * fVar11 + fVar12 * fVar12);
    if (fVar7 <= 1e-05) {
      if (cRam000000000205a1e6 == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
        cRam000000000205a1e6 = '\x01';
      }
      pfVar5 = *(float **)(_UnityEngine_Vector3_TypeInfo + 0xb8);
      fVar11 = *pfVar5;
      fVar12 = pfVar5[1];
      fVar6 = pfVar5[2];
    }
    else {
      fVar11 = fVar11 / fVar7;
      fVar12 = fVar12 / fVar7;
      fVar6 = fVar6 / fVar7;
    }
    UVar13.fields.y = fVar10;
    UVar13.fields.x = fVar8;
    UVar13.fields.z = fVar9;
    UVar16 = UnityEngine_Quaternion__LookRotation(UVar13,(MethodInfo *)0x0);
    (__this->fields)._to_5__5.fields.x = UVar16.fields.x;
    (__this->fields)._to_5__5.fields.y = UVar16.fields.y;
    (__this->fields)._to_5__5.fields.z = UVar16.fields.z;
    (__this->fields)._to_5__5.fields.w = UVar16.fields.w;
    UVar14.fields.y = fVar12;
    UVar14.fields.x = fVar11;
    UVar14.fields.z = fVar6;
    UVar16 = UnityEngine_Quaternion__LookRotation(UVar14,(MethodInfo *)0x0);
    UVar13 = UnityEngine_Quaternion__Internal_ToEulerRad(UVar16,(MethodInfo *)0x0);
    UVar15.fields.x = UVar13.fields.x * 57.29578;
    UVar15.fields.y = UVar13.fields.y * 57.29578;
    UVar15.fields.z = UVar13.fields.z * 57.29578;
    UVar13 = UnityEngine_Quaternion__Internal_MakePositive(UVar15,(MethodInfo *)0x0);
    UVar14 = UnityEngine_Quaternion__Internal_ToEulerRad
                       ((UnityEngine_Quaternion_o)(__this->fields)._to_5__5.fields,(MethodInfo *)0x0
                       );
    euler.fields.x = UVar14.fields.x * 57.29578;
    euler.fields.y = UVar14.fields.y * 57.29578;
    euler.fields.z = UVar14.fields.z * 57.29578;
    UVar14 = UnityEngine_Quaternion__Internal_MakePositive(euler,(MethodInfo *)0x0);
    UVar15 = UnityEngine_Quaternion__Internal_ToEulerRad
                       ((UnityEngine_Quaternion_o)(__this->fields)._to_5__5.fields,(MethodInfo *)0x0
                       );
    euler_00.fields.x = UVar15.fields.x * 57.29578;
    euler_00.fields.y = UVar15.fields.y * 57.29578;
    euler_00.fields.z = UVar15.fields.z * 57.29578;
    UVar15 = UnityEngine_Quaternion__Internal_MakePositive(euler_00,(MethodInfo *)0x0);
    euler_01.fields.x = UVar13.fields.x * 0.017453292;
    euler_01.fields.y = UVar14.fields.y * 0.017453292;
    euler_01.fields.z = UVar15.fields.z * 0.017453292;
    UVar16 = UnityEngine_Quaternion__Internal_FromEulerRad(euler_01,(MethodInfo *)0x0);
    (__this->fields)._toCam_5__6.fields.x = UVar16.fields.x;
    (__this->fields)._toCam_5__6.fields.y = UVar16.fields.y;
    (__this->fields)._toCam_5__6.fields.z = UVar16.fields.z;
    (__this->fields)._toCam_5__6.fields.w = UVar16.fields.w;
  }
  fVar8 = (__this->fields).speed;
  if ((fVar8 <= 0.0) || (fVar8 <= (__this->fields)._elapsed_5__2)) {
    if ((__this_00 != (Player_o *)0x0) &&
       (pUVar3 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0),
       pUVar3 != (UnityEngine_Transform_o *)0x0)) {
      UnityEngine_Transform__set_rotation
                (pUVar3,(UnityEngine_Quaternion_o)(__this->fields)._to_5__5.fields,(MethodInfo *)0x0
                );
      pUVar4 = (__this_00->fields)._camera;
      if ((pUVar4 != (UnityEngine_Camera_o *)0x0) &&
         (pUVar3 = UnityEngine_Component__get_transform
                             ((UnityEngine_Component_o *)pUVar4,(MethodInfo *)0x0),
         pUVar3 != (UnityEngine_Transform_o *)0x0)) {
        UnityEngine_Transform__set_rotation
                  (pUVar3,(UnityEngine_Quaternion_o)(__this->fields)._toCam_5__6.fields,
                   (MethodInfo *)0x0);
        return false;
      }
    }
  }
  else if (__this_00 != (Player_o *)0x0) {
    pUVar3 = UnityEngine_Component__get_transform
                       ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    UVar16 = UnityEngine_Quaternion__Slerp
                       ((__this->fields)._from_5__3.fields,(__this->fields)._to_5__5.fields,
                        (__this->fields)._elapsed_5__2 / (__this->fields).speed,(MethodInfo *)0x0);
    if (pUVar3 != (UnityEngine_Transform_o *)0x0) {
      UnityEngine_Transform__set_rotation(pUVar3,UVar16,(MethodInfo *)0x0);
      pUVar4 = (__this_00->fields)._camera;
      if (pUVar4 != (UnityEngine_Camera_o *)0x0) {
        pUVar3 = UnityEngine_Component__get_transform
                           ((UnityEngine_Component_o *)pUVar4,(MethodInfo *)0x0);
        UVar16 = UnityEngine_Quaternion__Slerp
                           ((__this->fields)._fromCam_5__4.fields,
                            (__this->fields)._toCam_5__6.fields,
                            (__this->fields)._elapsed_5__2 / (__this->fields).speed,
                            (MethodInfo *)0x0);
        if (pUVar3 != (UnityEngine_Transform_o *)0x0) {
          UnityEngine_Transform__set_rotation(pUVar3,UVar16,(MethodInfo *)0x0);
          fVar10 = (__this->fields)._elapsed_5__2;
          fVar8 = UnityEngine_Time__get_deltaTime((MethodInfo *)0x0);
          (__this->fields).__2__current = (Il2CppObject *)0x0;
          (__this->fields).__1__state = 1;
          (__this->fields)._elapsed_5__2 = fVar10 + fVar8;
          return true;
        }
      }
    }
  }
LAB_00e3ba10:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Player.<RotateOnClownCoroutine>d__87$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xE3BA14 (file offset 0xE37A14)
// il2cpp signature: Il2CppObject* Player__RotateOnClownCoroutine_d__87__System_Collections_Generic_IEnumerator_System_Object__get_Current (Player__RotateOnClownCoroutine_d__87_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Player_<RotateOnClownCoroutine>d__87__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Player__RotateOnClownCoroutine_d__87_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Player.<RotateOnClownCoroutine>d__87$$System.Collections.IEnumerator.Reset  @ VA 0xE3BA1C (file offset 0xE37A1C)
// il2cpp signature: void Player__RotateOnClownCoroutine_d__87__System_Collections_IEnumerator_Reset (Player__RotateOnClownCoroutine_d__87_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Player_<RotateOnClownCoroutine>d__87__System_Collections_IEnumerator_Reset
               (Player__RotateOnClownCoroutine_d__87_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_Player_<RotateOnClownCoroutine>d__87_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Player.<RotateOnClownCoroutine>d__87$$System.Collections.IEnumerator.get_Current  @ VA 0xE3BA54 (file offset 0xE37A54)
// il2cpp signature: Il2CppObject* Player__RotateOnClownCoroutine_d__87__System_Collections_IEnumerator_get_Current (Player__RotateOnClownCoroutine_d__87_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Player_<RotateOnClownCoroutine>d__87__System_Collections_IEnumerator_get_Current
          (Player__RotateOnClownCoroutine_d__87_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


