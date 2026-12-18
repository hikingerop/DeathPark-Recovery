// Ghidra 11.4.2 decompilation of IL2CPP class PlayerManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== PlayerManager$$Create  @ VA 0xE6D914 (file offset 0xE69914)
// il2cpp signature: Player_o* PlayerManager__Create (PlayerManager_o* __this, int32_t startPoint, int32_t settingsType, bool isActive, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Player_o *
PlayerManager__Create
          (PlayerManager_o *__this,int32_t startPoint,int32_t settingsType,bool isActive,
          MethodInfo *method)

{
  PlayerSettings_o *settings;
  Player_o *__this_00;
  Il2CppObject *pIVar1;
  MethodInfo *extraout_x1;
  MethodInfo *pMVar2;
  long lVar3;
  EventManager_o *__this_01;
  UnityEngine_GameObject_o *pUVar4;
  Player_o *pPStack_48;
  
  pMVar2 = (MethodInfo *)(ulong)(uint)startPoint;
  if ((bRam000000000205a3df & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Player>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_UnityEngine_Object_Instantiate<GameObject>__)
    ;
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4548);
    bRam000000000205a3df = 1;
    pMVar2 = extraout_x1;
  }
  PlayerManager__Remove(__this,pMVar2);
  pUVar4 = (__this->fields).playerPrefab;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  pUVar4 = (UnityEngine_GameObject_o *)
           UnityEngine_Object__Instantiate<object>
                     ((Il2CppObject *)pUVar4,_Method_UnityEngine_Object_Instantiate<GameObject>__);
  if (pUVar4 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
              (pUVar4,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffb8);
    (__this->fields)._player = pPStack_48;
    settings = PlayerSettings__GetSettings(settingsType,(MethodInfo *)0x0);
    if (pPStack_48 != (Player_o *)0x0) {
      Player__SetSettings(pPStack_48,settings,(MethodInfo *)0x0);
      __this_00 = (__this->fields)._player;
      if (__this_00 != (Player_o *)0x0) {
        Player__MoveToStartPoint(__this_00,startPoint,(MethodInfo *)0x0);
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
        lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
        if ((lVar3 != 0) && (__this_01 != (EventManager_o *)0x0)) {
          EventManager__SendEvent(__this_01,*(System_String_o **)(lVar3 + 0x58),(MethodInfo *)0x0);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
          if ((lVar3 != 0) &&
             ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8) != (EventManager_o *)0x0)) {
            pMVar2 = (MethodInfo *)0x0;
            EventManager__SendEvent
                      ((EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8),
                       *(System_String_o **)(lVar3 + 0xb0),(MethodInfo *)0x0);
            PlayerManager__SetActive(__this,isActive,pMVar2);
            if (startPoint == 5) {
              pIVar1 = Singleton<object>__get_Instance
                                 (_Method_Singleton<GameManager>_get_Instance__);
              if ((pIVar1 == (Il2CppObject *)0x0) ||
                 ((HintManager_o *)pIVar1[7].monitor == (HintManager_o *)0x0)) goto LAB_00e6db78;
              HintManager__Done((HintManager_o *)pIVar1[7].monitor,_StringLiteral_4548,
                                (MethodInfo *)0x0);
            }
            return (__this->fields)._player;
          }
        }
      }
    }
  }
LAB_00e6db78:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PlayerManager$$Remove  @ VA 0xE6DB7C (file offset 0xE69B7C)
// il2cpp signature: void PlayerManager__Remove (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__Remove(PlayerManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Object_o *obj;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  Player_o *pPVar2;
  
  if ((bRam000000000205a3e0 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a3e0 = 1;
    method = extraout_x1;
  }
  pPVar2 = (__this->fields)._player;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  method_00 = (MethodInfo *)0x0;
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pPVar2,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    PlayerManager__SetActive(__this,false,method_00);
    pPVar2 = (__this->fields)._player;
    if (pPVar2 != (Player_o *)0x0) {
      obj = (UnityEngine_Object_o *)
            UnityEngine_Component__get_gameObject
                      ((UnityEngine_Component_o *)pPVar2,(MethodInfo *)0x0);
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
      }
      UnityEngine_Object__Destroy(obj,(MethodInfo *)0x0);
      return;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== PlayerManager$$SetActive  @ VA 0xE6DC30 (file offset 0xE69C30)
// il2cpp signature: void PlayerManager__SetActive (PlayerManager_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__SetActive(PlayerManager_o *__this,bool isActive,MethodInfo *method)

{
  Player_o *__this_00;
  
  __this_00 = (__this->fields)._player;
  if (__this_00 != (Player_o *)0x0) {
    Player__SetActive(__this_00,isActive,false,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PlayerManager$$GetPlayer  @ VA 0xE6DC50 (file offset 0xE69C50)
// il2cpp signature: Player_o* PlayerManager__GetPlayer (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Player_o * PlayerManager__GetPlayer(PlayerManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._player;
}



// ===== PlayerManager$$Exists  @ VA 0xE6DC58 (file offset 0xE69C58)
// il2cpp signature: bool PlayerManager__Exists (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool PlayerManager__Exists(PlayerManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  MethodInfo *extraout_x1;
  Player_o *x;
  
  if ((bRam000000000205a3e1 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a3e1 = 1;
    method = extraout_x1;
  }
  x = (__this->fields)._player;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  return bVar1;
}



// ===== PlayerManager$$GetPosition  @ VA 0xE6DCB8 (file offset 0xE69CB8)
// il2cpp signature: UnityEngine_Vector3_o PlayerManager__GetPosition (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Vector3_o PlayerManager__GetPosition(PlayerManager_o *__this,MethodInfo *method)

{
  Player_o *__this_00;
  UnityEngine_GameObject_o *__this_01;
  UnityEngine_Transform_o *__this_02;
  float *pfVar1;
  float fVar2;
  float fVar3;
  float fVar4;
  UnityEngine_Vector3_o UVar5;
  
  __this_00 = (__this->fields)._player;
  if (__this_00 == (Player_o *)0x0) {
    if (cRam000000000205a1e6 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Vector3_TypeInfo);
      cRam000000000205a1e6 = '\x01';
    }
    pfVar1 = *(float **)(_UnityEngine_Vector3_TypeInfo + 0xb8);
    fVar2 = *pfVar1;
    fVar3 = pfVar1[1];
    fVar4 = pfVar1[2];
  }
  else {
    __this_01 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this_00,(MethodInfo *)0x0);
    if ((__this_01 == (UnityEngine_GameObject_o *)0x0) ||
       (__this_02 = UnityEngine_GameObject__get_transform(__this_01,(MethodInfo *)0x0),
       __this_02 == (UnityEngine_Transform_o *)0x0)) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    UVar5 = UnityEngine_Transform__get_position(__this_02,(MethodInfo *)0x0);
    fVar4 = UVar5.fields.z;
    fVar3 = UVar5.fields.y;
    fVar2 = UVar5.fields.x;
  }
  UVar5.fields.y = fVar3;
  UVar5.fields.x = fVar2;
  UVar5.fields.z = fVar4;
  return (UnityEngine_Vector3_o)UVar5.fields;
}



// ===== PlayerManager$$SetActiveOnlyCamera  @ VA 0xE6DD2C (file offset 0xE69D2C)
// il2cpp signature: void PlayerManager__SetActiveOnlyCamera (PlayerManager_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__SetActiveOnlyCamera(PlayerManager_o *__this,bool isActive,MethodInfo *method)

{
  Player_o *__this_00;
  
  __this_00 = (__this->fields)._player;
  if (__this_00 != (Player_o *)0x0) {
    Player__SetActive(__this_00,isActive,true,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PlayerManager$$SetActiveShelter  @ VA 0xE6DD4C (file offset 0xE69D4C)
// il2cpp signature: void PlayerManager__SetActiveShelter (PlayerManager_o* __this, bool isActive, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__SetActiveShelter(PlayerManager_o *__this,bool isActive,MethodInfo *method)

{
  Player_o *__this_00;
  
  __this_00 = (__this->fields)._player;
  if (__this_00 != (Player_o *)0x0) {
    Player__SetActiveShelter(__this_00,isActive,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PlayerManager$$Move  @ VA 0xE6DD68 (file offset 0xE69D68)
// il2cpp signature: void PlayerManager__Move (PlayerManager_o* __this, UnityEngine_Vector3_o destination, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__Move(PlayerManager_o *__this,UnityEngine_Vector3_o destination,
                        MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *gameObject;
  MethodInfo *extraout_x1;
  Player_o *pPVar2;
  
  if ((bRam000000000205a3e2 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a3e2 = 1;
    method = extraout_x1;
  }
  pPVar2 = (__this->fields)._player;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pPVar2,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    pPVar2 = (__this->fields)._player;
    if (pPVar2 != (Player_o *)0x0) {
      gameObject = UnityEngine_Component__get_gameObject
                             ((UnityEngine_Component_o *)pPVar2,(MethodInfo *)0x0);
      Teleport__Move(gameObject,destination,(MethodInfo *)0x0);
      return;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== PlayerManager$$MoveToObject  @ VA 0xE6DE24 (file offset 0xE69E24)
// il2cpp signature: void PlayerManager__MoveToObject (PlayerManager_o* __this, UnityEngine_GameObject_o* gameObject, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__MoveToObject
               (PlayerManager_o *__this,UnityEngine_GameObject_o *gameObject,MethodInfo *method)

{
  bool bVar1;
  Player_o *pPVar2;
  
  if ((bRam000000000205a3e3 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a3e3 = 1;
  }
  pPVar2 = (__this->fields)._player;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pPVar2,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    pPVar2 = (__this->fields)._player;
    if (pPVar2 != (Player_o *)0x0) {
      Player__MoveToObject(pPVar2,gameObject,(MethodInfo *)0x0);
      return;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== PlayerManager$$Rotate  @ VA 0xE6DEBC (file offset 0xE69EBC)
// il2cpp signature: void PlayerManager__Rotate (PlayerManager_o* __this, UnityEngine_Vector3_o rotation, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__Rotate
               (PlayerManager_o *__this,UnityEngine_Vector3_o rotation,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Transform_o *transform;
  MethodInfo *extraout_x1;
  Player_o *pPVar2;
  
  if ((bRam000000000205a3e4 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a3e4 = 1;
    method = extraout_x1;
  }
  pPVar2 = (__this->fields)._player;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pPVar2,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    pPVar2 = (__this->fields)._player;
    if (pPVar2 != (Player_o *)0x0) {
      Player__Rotate(pPVar2,rotation,(MethodInfo *)0x0);
      pPVar2 = (__this->fields)._player;
      if (pPVar2 != (Player_o *)0x0) {
        transform = UnityEngine_Component__get_transform
                              ((UnityEngine_Component_o *)pPVar2,(MethodInfo *)0x0);
        TransformExtention__SetEulerAngles(transform,0.0,rotation.fields.y,0.0,(MethodInfo *)0x0);
        return;
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== PlayerManager$$RotateOnClown  @ VA 0xE6DF94 (file offset 0xE69F94)
// il2cpp signature: void PlayerManager__RotateOnClown (PlayerManager_o* __this, Enemy_o* clown, float speed, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__RotateOnClown
               (PlayerManager_o *__this,Enemy_o *clown,float speed,MethodInfo *method)

{
  bool bVar1;
  Player_o *pPVar2;
  
  if ((bRam000000000205a3e5 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a3e5 = 1;
  }
  pPVar2 = (__this->fields)._player;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pPVar2,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    pPVar2 = (__this->fields)._player;
    if (pPVar2 != (Player_o *)0x0) {
      Player__RotateOnClown(pPVar2,clown,speed,(MethodInfo *)0x0);
      return;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== PlayerManager$$СheckVisible  @ VA 0xE6E040 (file offset 0xE6A040)
// il2cpp signature: bool PlayerManager___heckVisible (PlayerManager_o* __this, UnityEngine_GameObject_o* target, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool PlayerManager__СheckVisible
               (PlayerManager_o *__this,UnityEngine_GameObject_o *target,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_Camera_o *camera;
  UnityEngine_Plane_array *planes;
  Player_o *pPVar2;
  UnityEngine_Collider_o *pUStack_60;
  Il2CppMethodPointer pIStack_58;
  InvokerMethod pIStack_50;
  UnityEngine_Collider_o *pUStack_48;
  Il2CppMethodPointer pIStack_40;
  InvokerMethod pIStack_38;
  
  if ((bRam000000000205a3e6 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_GameObject_GetComponent<Collider>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a3e6 = 1;
  }
  pPVar2 = (__this->fields)._player;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pPVar2,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    pPVar2 = (__this->fields)._player;
    if (pPVar2 == (Player_o *)0x0) {
LAB_00e6e16c:
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    if ((pPVar2->fields)._IsActive_k__BackingField != false) {
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      bVar1 = UnityEngine_Object__op_Inequality
                        ((UnityEngine_Object_o *)target,(UnityEngine_Object_o *)0x0,
                         (MethodInfo *)0x0);
      if (bVar1) {
        camera = UnityEngine_Camera__get_main((MethodInfo *)0x0);
        planes = UnityEngine_GeometryUtility__CalculateFrustumPlanes(camera,(MethodInfo *)0x0);
        if ((target != (UnityEngine_GameObject_o *)0x0) &&
           (UnityEngine_GameObject__GetComponent<__Il2CppFullySharedGenericType>
                      (target,(MethodInfo_F2A0E4 *)&stack0xffffffffffffffb8),
           pUStack_48 != (UnityEngine_Collider_o *)0x0)) {
          UnityEngine_Collider__get_bounds
                    ((UnityEngine_Bounds_o *)&stack0xffffffffffffffb8,pUStack_48,(MethodInfo *)0x0);
          pIStack_58 = pIStack_40;
          pUStack_60 = pUStack_48;
          pIStack_50 = pIStack_38;
          bVar1 = UnityEngine_GeometryUtility__TestPlanesAABB
                            (planes,(UnityEngine_Bounds_o *)&pUStack_60,(MethodInfo *)0x0);
          return bVar1;
        }
        goto LAB_00e6e16c;
      }
    }
  }
  return false;
}



// ===== PlayerManager$$GetSavePoint  @ VA 0xE6E170 (file offset 0xE6A170)
// il2cpp signature: System_Nullable_PlayerStartPoint__o PlayerManager__GetSavePoint (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Nullable_PlayerStartPoint__o
PlayerManager__GetSavePoint(PlayerManager_o *__this,MethodInfo *method)

{
  System_Nullable_PlayerStartPoint__Fields SVar1;
  Player_o *pPVar2;
  
  pPVar2 = (__this->fields)._player;
  if (pPVar2 != (Player_o *)0x0) {
    return (System_Nullable_PlayerStartPoint__o)(pPVar2->fields)._SavePoint_k__BackingField.fields;
  }
  SVar1.hasValue = false;
  SVar1._1_3_ = 0;
  SVar1.value = 0;
  return (System_Nullable_PlayerStartPoint__o)SVar1;
}



// ===== PlayerManager$$RemoveWeapon  @ VA 0xE6E188 (file offset 0xE6A188)
// il2cpp signature: void PlayerManager__RemoveWeapon (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__RemoveWeapon(PlayerManager_o *__this,MethodInfo *method)

{
  Player_o *__this_00;
  
  __this_00 = (__this->fields)._player;
  if (__this_00 != (Player_o *)0x0) {
    Player__RemoveWeapons(__this_00,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== PlayerManager$$OnApplicationQuit  @ VA 0xE6E19C (file offset 0xE6A19C)
// il2cpp signature: void PlayerManager__OnApplicationQuit (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OnApplicationQuit(PlayerManager_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== PlayerManager$$OnEnable  @ VA 0xE6E1A8 (file offset 0xE6A1A8)
// il2cpp signature: void PlayerManager__OnEnable (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OnEnable(PlayerManager_o *__this,MethodInfo *method)

{
  System_Action_T__o *pSVar1;
  System_Action_o *pSVar2;
  MethodInfo *extraout_x1;
  long lVar3;
  EventManager_o *pEVar4;
  System_String_o *pSVar5;
  
  if ((bRam000000000205a3e7 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c40);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5db0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5be8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5db8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5ec0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e20);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EventManager_StartListening<Nullable<PlayerStartPoint>>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EventManager_StartListening<PlayerMovementEventParam>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EventManager_StartListening<PlayerRotationEventParam>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<Shelter>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StartListening<WeaponType>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OffFlashlight__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnFlashlight__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnLockControl__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerAttack__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerDies__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerHiding__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerMovement__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerRespawn__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerRotation__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerSitDown__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerStandUp__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerUnhiding__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnSetWeapon__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnVisibleWeapon__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_SetPossibleShelter__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_SetSavePoint__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7409);
    bRam000000000205a3e7 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_7409,(MethodInfo *)0x0);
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
  pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x18);
    pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5db0);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar4 != (EventManager_o *)0x0) {
      EventManager__StartListening<__Il2CppFullySharedGenericType>
                (pEVar4,pSVar5,pSVar1,
                 _Method_EventManager_StartListening<PlayerMovementEventParam>__);
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
        pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x20);
        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5db8);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pEVar4 != (EventManager_o *)0x0) {
          EventManager__StartListening<__Il2CppFullySharedGenericType>
                    (pEVar4,pSVar5,pSVar1,
                     _Method_EventManager_StartListening<PlayerRotationEventParam>__);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
            pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x30);
            pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
            pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
            System_Action___ctor();
            if (pEVar4 != (EventManager_o *)0x0) {
              EventManager__StartListening(pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
              if (cRam000000000205a0cb == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                cRam000000000205a0cb = '\x01';
              }
              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x38);
                pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                System_Action___ctor();
                if (pEVar4 != (EventManager_o *)0x0) {
                  EventManager__StartListening(pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                  if (cRam000000000205a0cb == '\0') {
                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                    cRam000000000205a0cb = '\x01';
                  }
                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                    il2cpp_codegen_runtime_class_init();
                  }
                  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                    pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x48);
                    pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                    pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                    System_Action___ctor();
                    if (pEVar4 != (EventManager_o *)0x0) {
                      EventManager__StartListening(pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                      if (cRam000000000205a0cb == '\0') {
                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                        cRam000000000205a0cb = '\x01';
                      }
                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                        pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x50);
                        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                        pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                        System_Action___ctor();
                        if (pEVar4 != (EventManager_o *)0x0) {
                          EventManager__StartListening(pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                          if (cRam000000000205a0cb == '\0') {
                            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                            cRam000000000205a0cb = '\x01';
                          }
                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                            il2cpp_codegen_runtime_class_init();
                          }
                          if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                            pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x58)
                            ;
                            pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                            pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                            System_Action___ctor();
                            if (pEVar4 != (EventManager_o *)0x0) {
                              EventManager__StartListening(pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                              if (cRam000000000205a0cb == '\0') {
                                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                cRam000000000205a0cb = '\x01';
                              }
                              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                il2cpp_codegen_runtime_class_init();
                              }
                              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                pSVar5 = *(System_String_o **)
                                          (**(long **)(_DAT_01edd5d8 + 0xb8) + 0xa8);
                                pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680)
                                ;
                                System_Action___ctor();
                                if (pEVar4 != (EventManager_o *)0x0) {
                                  EventManager__StartListening
                                            (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                  if (cRam000000000205a0cb == '\0') {
                                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                    cRam000000000205a0cb = '\x01';
                                  }
                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                    il2cpp_codegen_runtime_class_init();
                                  }
                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
                                  if (lVar3 != 0) {
                                    pSVar5 = *(System_String_o **)(lVar3 + 0x28);
                                    pEVar4 = (EventManager_o *)
                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                    pSVar1 = (System_Action_T__o *)
                                             il2cpp_codegen_object_new(_DAT_01ed5e20);
                                    System_Action<__Il2CppFullySharedGenericType>___ctor();
                                    if (pEVar4 != (EventManager_o *)0x0) {
                                      EventManager__StartListening<__Il2CppFullySharedGenericType>
                                                (pEVar4,pSVar5,pSVar1,
                                                 _Method_EventManager_StartListening<Shelter>__);
                                      if (cRam000000000205a0cb == '\0') {
                                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                        cRam000000000205a0cb = '\x01';
                                      }
                                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                        il2cpp_codegen_runtime_class_init();
                                      }
                                      if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                        pSVar5 = *(System_String_o **)
                                                  (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x60);
                                        pEVar4 = (EventManager_o *)
                                                 **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                        pSVar2 = (System_Action_o *)
                                                 il2cpp_codegen_object_new(_DAT_01edb680);
                                        System_Action___ctor();
                                        if (pEVar4 != (EventManager_o *)0x0) {
                                          EventManager__StartListening
                                                    (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                          if (cRam000000000205a0cb == '\0') {
                                            il2cpp_codegen_initialize_runtime_metadata
                                                      (&DAT_01edd5a0);
                                            cRam000000000205a0cb = '\x01';
                                          }
                                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                            il2cpp_codegen_runtime_class_init();
                                          }
                                          if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                            pSVar5 = *(System_String_o **)
                                                      (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x68);
                                            pEVar4 = (EventManager_o *)
                                                     **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                            pSVar2 = (System_Action_o *)
                                                     il2cpp_codegen_object_new(_DAT_01edb680);
                                            System_Action___ctor();
                                            if (pEVar4 != (EventManager_o *)0x0) {
                                              EventManager__StartListening
                                                        (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                              if (cRam000000000205a0cb == '\0') {
                                                il2cpp_codegen_initialize_runtime_metadata
                                                          (&DAT_01edd5a0);
                                                cRam000000000205a0cb = '\x01';
                                              }
                                              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                il2cpp_codegen_runtime_class_init();
                                              }
                                              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                                pSVar5 = *(System_String_o **)
                                                          (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x90)
                                                ;
                                                pEVar4 = (EventManager_o *)
                                                         **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                                pSVar1 = (System_Action_T__o *)
                                                         il2cpp_codegen_object_new(_DAT_01ed5c40);
                                                System_Action<__Il2CppFullySharedGenericType>___ctor
                                                          ();
                                                if (pEVar4 != (EventManager_o *)0x0) {
                                                  EventManager__StartListening<__Il2CppFullySharedGenericType>
                                                            (pEVar4,pSVar5,pSVar1,
                                                                                                                          
                                                  _Method_EventManager_StartListening<bool>__);
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8)
                                                                   + 0x10);
                                                  if (lVar3 != 0) {
                                                    pSVar5 = *(System_String_o **)(lVar3 + 0xa8);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar1 = (System_Action_T__o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01ed5be8);
                                                                                                        
                                                  System_Action<__Il2CppFullySharedGenericType>___ctor
                                                            ();
                                                  if (pEVar4 != (EventManager_o *)0x0) {
                                                                                                        
                                                  EventManager__StartListening<__Il2CppFullySharedGenericType>
                                                            (pEVar4,pSVar5,pSVar1,
                                                                                                                          
                                                  _Method_EventManager_StartListening<Nullable<PlayerStartPoint>>__
                                                  );
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                                    pSVar5 = *(System_String_o **)
                                                              (**(long **)(_DAT_01edd5d8 + 0xb8) +
                                                              200);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar1 = (System_Action_T__o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01ed5ec0);
                                                                                                        
                                                  System_Action<__Il2CppFullySharedGenericType>___ctor
                                                            ();
                                                  if (pEVar4 != (EventManager_o *)0x0) {
                                                                                                        
                                                  EventManager__StartListening<__Il2CppFullySharedGenericType>
                                                            (pEVar4,pSVar5,pSVar1,
                                                                                                                          
                                                  _Method_EventManager_StartListening<WeaponType>__)
                                                  ;
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                                    pSVar5 = *(System_String_o **)
                                                              (**(long **)(_DAT_01edd5d8 + 0xb8) +
                                                              0xc0);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar2 = (System_Action_o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01edb680);
                                                    System_Action___ctor();
                                                    if (pEVar4 != (EventManager_o *)0x0) {
                                                      EventManager__StartListening
                                                                (pEVar4,pSVar5,pSVar2,
                                                                 (MethodInfo *)0x0);
                                                      if (cRam000000000205a0cb == '\0') {
                                                        il2cpp_codegen_initialize_runtime_metadata
                                                                  (&DAT_01edd5a0);
                                                        cRam000000000205a0cb = '\x01';
                                                      }
                                                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                        il2cpp_codegen_runtime_class_init();
                                                      }
                                                      lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 +
                                                                                 0xb8) + 8);
                                                      if (lVar3 != 0) {
                                                        pSVar5 = *(System_String_o **)(lVar3 + 0x40)
                                                        ;
                                                        pEVar4 = (EventManager_o *)
                                                                 **(undefined8 **)
                                                                   (_DAT_01edd5a0 + 0xb8);
                                                        pSVar1 = (System_Action_T__o *)
                                                                 il2cpp_codegen_object_new
                                                                           (_DAT_01ed5c40);
                                                                                                                
                                                  System_Action<__Il2CppFullySharedGenericType>___ctor
                                                            ();
                                                  if (pEVar4 != (EventManager_o *)0x0) {
                                                                                                        
                                                  EventManager__StartListening<__Il2CppFullySharedGenericType>
                                                            (pEVar4,pSVar5,pSVar1,
                                                                                                                          
                                                  _Method_EventManager_StartListening<bool>__);
                                                  return;
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                }
                                              }
                                            }
                                          }
                                        }
                                      }
                                    }
                                  }
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PlayerManager$$OnDisable  @ VA 0xE6ECCC (file offset 0xE6ACCC)
// il2cpp signature: void PlayerManager__OnDisable (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OnDisable(PlayerManager_o *__this,MethodInfo *method)

{
  System_Action_T__o *pSVar1;
  System_Action_o *pSVar2;
  MethodInfo *extraout_x1;
  long lVar3;
  EventManager_o *pEVar4;
  System_String_o *pSVar5;
  
  if ((bRam000000000205a3e8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5c40);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5db0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5be8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5db8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5ec0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed5e20);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb680);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<bool>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EventManager_StopListening<Nullable<PlayerStartPoint>>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EventManager_StopListening<PlayerMovementEventParam>__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_EventManager_StopListening<PlayerRotationEventParam>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<Shelter>__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_StopListening<WeaponType>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OffFlashlight__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnFlashlight__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnLockControl__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerAttack__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerDies__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerHiding__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerMovement__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerRespawn__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerRotation__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerSitDown__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerStandUp__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnPlayerUnhiding__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnSetWeapon__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_OnVisibleWeapon__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_SetPossibleShelter__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_PlayerManager_SetSavePoint__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7408);
    bRam000000000205a3e8 = 1;
    method = extraout_x1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
  }
  if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edce48,method);
  }
  UnityEngine_Debug__Log(_StringLiteral_7408,(MethodInfo *)0x0);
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
  pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
  if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
  }
  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
    pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x18);
    pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5db0);
    System_Action<__Il2CppFullySharedGenericType>___ctor();
    if (pEVar4 != (EventManager_o *)0x0) {
      EventManager__StopListening<__Il2CppFullySharedGenericType>
                (pEVar4,pSVar5,pSVar1,_Method_EventManager_StopListening<PlayerMovementEventParam>__
                );
      if (cRam000000000205a0cb == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
        cRam000000000205a0cb = '\x01';
      }
      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
        pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x20);
        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
        pSVar1 = (System_Action_T__o *)il2cpp_codegen_object_new(_DAT_01ed5db8);
        System_Action<__Il2CppFullySharedGenericType>___ctor();
        if (pEVar4 != (EventManager_o *)0x0) {
          EventManager__StopListening<__Il2CppFullySharedGenericType>
                    (pEVar4,pSVar5,pSVar1,
                     _Method_EventManager_StopListening<PlayerRotationEventParam>__);
          if (cRam000000000205a0cb == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
            cRam000000000205a0cb = '\x01';
          }
          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
            pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x30);
            pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
            pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
            System_Action___ctor();
            if (pEVar4 != (EventManager_o *)0x0) {
              EventManager__StopListening(pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
              if (cRam000000000205a0cb == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                cRam000000000205a0cb = '\x01';
              }
              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x38);
                pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                System_Action___ctor();
                if (pEVar4 != (EventManager_o *)0x0) {
                  EventManager__StopListening(pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                  if (cRam000000000205a0cb == '\0') {
                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                    cRam000000000205a0cb = '\x01';
                  }
                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                    il2cpp_codegen_runtime_class_init();
                  }
                  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                    pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x48);
                    pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                    pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                    System_Action___ctor();
                    if (pEVar4 != (EventManager_o *)0x0) {
                      EventManager__StopListening(pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                      if (cRam000000000205a0cb == '\0') {
                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                        cRam000000000205a0cb = '\x01';
                      }
                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                        pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x50);
                        pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                        pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                        System_Action___ctor();
                        if (pEVar4 != (EventManager_o *)0x0) {
                          EventManager__StopListening(pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                          if (cRam000000000205a0cb == '\0') {
                            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                            cRam000000000205a0cb = '\x01';
                          }
                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                            il2cpp_codegen_runtime_class_init();
                          }
                          if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                            pSVar5 = *(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x58)
                            ;
                            pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                            pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680);
                            System_Action___ctor();
                            if (pEVar4 != (EventManager_o *)0x0) {
                              EventManager__StopListening(pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                              if (cRam000000000205a0cb == '\0') {
                                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                cRam000000000205a0cb = '\x01';
                              }
                              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                il2cpp_codegen_runtime_class_init();
                              }
                              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                pSVar5 = *(System_String_o **)
                                          (**(long **)(_DAT_01edd5d8 + 0xb8) + 0xa8);
                                pEVar4 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                pSVar2 = (System_Action_o *)il2cpp_codegen_object_new(_DAT_01edb680)
                                ;
                                System_Action___ctor();
                                if (pEVar4 != (EventManager_o *)0x0) {
                                  EventManager__StopListening
                                            (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                  if (cRam000000000205a0cb == '\0') {
                                    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                    cRam000000000205a0cb = '\x01';
                                  }
                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                    il2cpp_codegen_runtime_class_init();
                                  }
                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
                                  if (lVar3 != 0) {
                                    pSVar5 = *(System_String_o **)(lVar3 + 0x28);
                                    pEVar4 = (EventManager_o *)
                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                    pSVar1 = (System_Action_T__o *)
                                             il2cpp_codegen_object_new(_DAT_01ed5e20);
                                    System_Action<__Il2CppFullySharedGenericType>___ctor();
                                    if (pEVar4 != (EventManager_o *)0x0) {
                                      EventManager__StopListening<__Il2CppFullySharedGenericType>
                                                (pEVar4,pSVar5,pSVar1,
                                                 _Method_EventManager_StopListening<Shelter>__);
                                      if (cRam000000000205a0cb == '\0') {
                                        il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                                        cRam000000000205a0cb = '\x01';
                                      }
                                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                        il2cpp_codegen_runtime_class_init();
                                      }
                                      if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                        pSVar5 = *(System_String_o **)
                                                  (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x60);
                                        pEVar4 = (EventManager_o *)
                                                 **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                        pSVar2 = (System_Action_o *)
                                                 il2cpp_codegen_object_new(_DAT_01edb680);
                                        System_Action___ctor();
                                        if (pEVar4 != (EventManager_o *)0x0) {
                                          EventManager__StopListening
                                                    (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                          if (cRam000000000205a0cb == '\0') {
                                            il2cpp_codegen_initialize_runtime_metadata
                                                      (&DAT_01edd5a0);
                                            cRam000000000205a0cb = '\x01';
                                          }
                                          if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                            il2cpp_codegen_runtime_class_init();
                                          }
                                          if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                            pSVar5 = *(System_String_o **)
                                                      (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x68);
                                            pEVar4 = (EventManager_o *)
                                                     **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                            pSVar2 = (System_Action_o *)
                                                     il2cpp_codegen_object_new(_DAT_01edb680);
                                            System_Action___ctor();
                                            if (pEVar4 != (EventManager_o *)0x0) {
                                              EventManager__StopListening
                                                        (pEVar4,pSVar5,pSVar2,(MethodInfo *)0x0);
                                              if (cRam000000000205a0cb == '\0') {
                                                il2cpp_codegen_initialize_runtime_metadata
                                                          (&DAT_01edd5a0);
                                                cRam000000000205a0cb = '\x01';
                                              }
                                              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                il2cpp_codegen_runtime_class_init();
                                              }
                                              if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                                pSVar5 = *(System_String_o **)
                                                          (**(long **)(_DAT_01edd5d8 + 0xb8) + 0x90)
                                                ;
                                                pEVar4 = (EventManager_o *)
                                                         **(undefined8 **)(_DAT_01edd5a0 + 0xb8);
                                                pSVar1 = (System_Action_T__o *)
                                                         il2cpp_codegen_object_new(_DAT_01ed5c40);
                                                System_Action<__Il2CppFullySharedGenericType>___ctor
                                                          ();
                                                if (pEVar4 != (EventManager_o *)0x0) {
                                                  EventManager__StopListening<__Il2CppFullySharedGenericType>
                                                            (pEVar4,pSVar5,pSVar1,
                                                                                                                          
                                                  _Method_EventManager_StopListening<bool>__);
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8)
                                                                   + 0x10);
                                                  if (lVar3 != 0) {
                                                    pSVar5 = *(System_String_o **)(lVar3 + 0xa8);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar1 = (System_Action_T__o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01ed5be8);
                                                                                                        
                                                  System_Action<__Il2CppFullySharedGenericType>___ctor
                                                            ();
                                                  if (pEVar4 != (EventManager_o *)0x0) {
                                                                                                        
                                                  EventManager__StopListening<__Il2CppFullySharedGenericType>
                                                            (pEVar4,pSVar5,pSVar1,
                                                                                                                          
                                                  _Method_EventManager_StopListening<Nullable<PlayerStartPoint>>__
                                                  );
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                                    pSVar5 = *(System_String_o **)
                                                              (**(long **)(_DAT_01edd5d8 + 0xb8) +
                                                              200);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar1 = (System_Action_T__o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01ed5ec0);
                                                                                                        
                                                  System_Action<__Il2CppFullySharedGenericType>___ctor
                                                            ();
                                                  if (pEVar4 != (EventManager_o *)0x0) {
                                                                                                        
                                                  EventManager__StopListening<__Il2CppFullySharedGenericType>
                                                            (pEVar4,pSVar5,pSVar1,
                                                                                                                          
                                                  _Method_EventManager_StopListening<WeaponType>__);
                                                  if (cRam000000000205a0cb == '\0') {
                                                    il2cpp_codegen_initialize_runtime_metadata
                                                              (&DAT_01edd5a0);
                                                    cRam000000000205a0cb = '\x01';
                                                  }
                                                  if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                    il2cpp_codegen_runtime_class_init();
                                                  }
                                                  if (**(long **)(_DAT_01edd5d8 + 0xb8) != 0) {
                                                    pSVar5 = *(System_String_o **)
                                                              (**(long **)(_DAT_01edd5d8 + 0xb8) +
                                                              0xc0);
                                                    pEVar4 = (EventManager_o *)
                                                             **(undefined8 **)(_DAT_01edd5a0 + 0xb8)
                                                    ;
                                                    pSVar2 = (System_Action_o *)
                                                             il2cpp_codegen_object_new
                                                                       (_DAT_01edb680);
                                                    System_Action___ctor();
                                                    if (pEVar4 != (EventManager_o *)0x0) {
                                                      EventManager__StopListening
                                                                (pEVar4,pSVar5,pSVar2,
                                                                 (MethodInfo *)0x0);
                                                      if (cRam000000000205a0cb == '\0') {
                                                        il2cpp_codegen_initialize_runtime_metadata
                                                                  (&DAT_01edd5a0);
                                                        cRam000000000205a0cb = '\x01';
                                                      }
                                                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                                                        il2cpp_codegen_runtime_class_init();
                                                      }
                                                      lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 +
                                                                                 0xb8) + 8);
                                                      if (lVar3 != 0) {
                                                        pSVar5 = *(System_String_o **)(lVar3 + 0x40)
                                                        ;
                                                        pEVar4 = (EventManager_o *)
                                                                 **(undefined8 **)
                                                                   (_DAT_01edd5a0 + 0xb8);
                                                        pSVar1 = (System_Action_T__o *)
                                                                 il2cpp_codegen_object_new
                                                                           (_DAT_01ed5c40);
                                                                                                                
                                                  System_Action<__Il2CppFullySharedGenericType>___ctor
                                                            ();
                                                  if (pEVar4 != (EventManager_o *)0x0) {
                                                                                                        
                                                  EventManager__StopListening<__Il2CppFullySharedGenericType>
                                                            (pEVar4,pSVar5,pSVar1,
                                                                                                                          
                                                  _Method_EventManager_StopListening<bool>__);
                                                  return;
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                  }
                                                }
                                              }
                                            }
                                          }
                                        }
                                      }
                                    }
                                  }
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PlayerManager$$OnPlayerMovement  @ VA 0xE6F814 (file offset 0xE6B814)
// il2cpp signature: void PlayerManager__OnPlayerMovement (PlayerManager_o* __this, PlayerMovementEventParam_o* eventParam, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OnPlayerMovement
               (PlayerManager_o *__this,PlayerMovementEventParam_o *eventParam,MethodInfo *method)

{
  bool bVar1;
  Player_o *pPVar2;
  
  if ((bRam000000000205a3e9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a3e9 = 1;
  }
  pPVar2 = (__this->fields)._player;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pPVar2,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    if ((eventParam != (PlayerMovementEventParam_o *)0x0) &&
       (pPVar2 = (__this->fields)._player, pPVar2 != (Player_o *)0x0)) {
      Player__Move(pPVar2,(eventParam->fields).deltaX,(eventParam->fields).deltaZ,(MethodInfo *)0x0)
      ;
      return;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== PlayerManager$$OnPlayerRotation  @ VA 0xE6F8B0 (file offset 0xE6B8B0)
// il2cpp signature: void PlayerManager__OnPlayerRotation (PlayerManager_o* __this, PlayerRotationEventParam_o* eventParam, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OnPlayerRotation
               (PlayerManager_o *__this,PlayerRotationEventParam_o *eventParam,MethodInfo *method)

{
  bool bVar1;
  Player_o *pPVar2;
  
  if ((bRam000000000205a3ea & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a3ea = 1;
  }
  pPVar2 = (__this->fields)._player;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pPVar2,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    if ((eventParam != (PlayerRotationEventParam_o *)0x0) &&
       (pPVar2 = (__this->fields)._player, pPVar2 != (Player_o *)0x0)) {
      Player__Rotate(pPVar2,(UnityEngine_Vector3_o)(eventParam->fields).rotation.fields,
                     (eventParam->fields).minimumVert,(eventParam->fields).maximumVert,
                     (MethodInfo *)0x0);
      return;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== PlayerManager$$OnPlayerSitDown  @ VA 0xE6F954 (file offset 0xE6B954)
// il2cpp signature: void PlayerManager__OnPlayerSitDown (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OnPlayerSitDown(PlayerManager_o *__this,MethodInfo *method)

{
  Player_o *__this_00;
  
  __this_00 = (__this->fields)._player;
  if (__this_00 != (Player_o *)0x0) {
    Player__SitDown(__this_00,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== PlayerManager$$OnPlayerStandUp  @ VA 0xE6F968 (file offset 0xE6B968)
// il2cpp signature: void PlayerManager__OnPlayerStandUp (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OnPlayerStandUp(PlayerManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  MethodInfo *extraout_x1;
  EventManager_o *__this_00;
  Player_o *pPVar2;
  
  if ((bRam000000000205a3eb & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    bRam000000000205a3eb = 1;
    method = extraout_x1;
  }
  pPVar2 = (__this->fields)._player;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pPVar2,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (!bVar1) {
    return;
  }
  pPVar2 = (__this->fields)._player;
  if (pPVar2 != (Player_o *)0x0) {
    Player__StandUp(pPVar2,(MethodInfo *)0x0);
    pPVar2 = (__this->fields)._player;
    if (pPVar2 != (Player_o *)0x0) {
      if ((pPVar2->fields)._IsSitting_k__BackingField != false) {
        return;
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
      __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
      }
      if ((**(long **)(_DAT_01edd5d8 + 0xb8) != 0) && (__this_00 != (EventManager_o *)0x0)) {
        EventManager__SendEvent
                  (__this_00,*(System_String_o **)(**(long **)(_DAT_01edd5d8 + 0xb8) + 0x40),
                   (MethodInfo *)0x0);
        return;
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PlayerManager$$OnPlayerHiding  @ VA 0xE6FAA8 (file offset 0xE6BAA8)
// il2cpp signature: void PlayerManager__OnPlayerHiding (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OnPlayerHiding(PlayerManager_o *__this,MethodInfo *method)

{
  Player_o *__this_00;
  
  __this_00 = (__this->fields)._player;
  if (__this_00 != (Player_o *)0x0) {
    Player__Hide(__this_00,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== PlayerManager$$OnPlayerUnhiding  @ VA 0xE6FABC (file offset 0xE6BABC)
// il2cpp signature: void PlayerManager__OnPlayerUnhiding (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OnPlayerUnhiding(PlayerManager_o *__this,MethodInfo *method)

{
  Player_o *__this_00;
  
  __this_00 = (__this->fields)._player;
  if (__this_00 != (Player_o *)0x0) {
    Player__Unhide(__this_00,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== PlayerManager$$OnPlayerDies  @ VA 0xE6FAD0 (file offset 0xE6BAD0)
// il2cpp signature: void PlayerManager__OnPlayerDies (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OnPlayerDies(PlayerManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
  void *pvVar3;
  MethodInfo *extraout_x1;
  MethodInfo *method_00;
  MethodInfo_F25B98 *in_x4;
  MethodInfo_FC8078 *in_x5;
  long lVar4;
  long lVar5;
  Player_o *pPVar6;
  EventManager_o *pEVar7;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o key;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o eventParam;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value;
  undefined4 uStack_38;
  undefined1 uStack_34;
  
  if ((bRam000000000205a3ec & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed6b68);
    il2cpp_codegen_initialize_runtime_metadata(&Method_EventManager_SendEvent<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf308);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7406);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13464);
    bRam000000000205a3ec = 1;
    method = extraout_x1;
  }
  pPVar6 = (__this->fields)._player;
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,method);
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)pPVar6,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (!bVar1) {
    return;
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if (cRam000000000205a0ca == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    cRam000000000205a0ca = '\x01';
  }
  if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
     (lVar4 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar4 != 0)) {
    if (*(int *)(lVar4 + 0x10) == 1) {
      if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if (cRam000000000205a0ca == '\0') {
        il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
        cRam000000000205a0ca = '\x01';
      }
      if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init();
      }
      if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
         (lVar4 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar4 != 0)) {
        if (*(char *)(lVar4 + 0x26) == '\0') {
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
          pEVar7 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
          if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
          }
          lVar4 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
          if ((lVar4 != 0) && (pEVar7 != (EventManager_o *)0x0)) {
            uStack_34 = 1;
            eventParam.monitor = _Method_EventManager_SendEvent<bool>__;
            eventParam.klass =
                 (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffcc;
            EventManager__SendEvent<__Il2CppFullySharedGenericType>
                      (pEVar7,*(System_String_o **)(lVar4 + 0xa8),eventParam,in_x4);
            return;
          }
        }
        else {
          if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          if (cRam000000000205a0d0 == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
            cRam000000000205a0d0 = '\x01';
          }
          if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
              (GeneralProgressManager_o *)0x0) {
            GeneralProgressManager__AddOpenedEnding
                      ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8),7,
                       (MethodInfo *)0x0);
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
            pEVar7 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
            if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
            }
            lVar4 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
            if ((lVar4 != 0) && (pEVar7 != (EventManager_o *)0x0)) {
              EventManager__SendEvent(pEVar7,*(System_String_o **)(lVar4 + 0x78),(MethodInfo *)0x0);
              pIVar2 = Singleton<object>__get_Instance
                                 (_Method_Singleton<GameManager>_get_Instance__);
              if ((pIVar2 != (Il2CppObject *)0x0) &&
                 ((LevelManager_o *)pIVar2[5].monitor != (LevelManager_o *)0x0)) {
                LevelManager__StartFinalScene((LevelManager_o *)pIVar2[5].monitor,(MethodInfo *)0x0)
                ;
                PlayerManager__Remove(__this,method_00);
                return;
              }
            }
          }
        }
      }
    }
    else {
      __this_00 = (System_Collections_Generic_Dictionary_TKey__TValue__o *)
                  il2cpp_codegen_object_new(_DAT_01ed6b68);
      System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor
                (__this_00,_Method_System_Collections_Generic_Dictionary<string,_object>__ctor__);
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (((pIVar2 != (Il2CppObject *)0x0) && (pIVar2[5].monitor != (void *)0x0)) &&
         (lVar4 = *(long *)((long)pIVar2[5].monitor + 0x58), lVar4 != 0)) {
        uStack_38 = *(undefined4 *)(lVar4 + 0x10);
        pvVar3 = (void *)func_0x00d216f0(_DAT_01edf308,&uStack_38);
        if (__this_00 != (System_Collections_Generic_Dictionary_TKey__TValue__o *)0x0) {
          key.monitor = pvVar3;
          key.klass = _StringLiteral_13464;
          value.monitor = in_x4;
          value.klass = _Method_System_Collections_Generic_Dictionary<string,_object>_Add__;
          System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>__Add
                    (__this_00,key,value,in_x5);
          UnityEngine_Analytics_Analytics__CustomEvent
                    (_StringLiteral_7406,
                     (System_Collections_Generic_IDictionary_string__object__o *)__this_00,
                     (MethodInfo *)0x0);
          pPVar6 = (__this->fields)._player;
          if (pPVar6 != (Player_o *)0x0) {
            Player__Die(pPVar6,(MethodInfo *)0x0);
            if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            if (cRam000000000205a0ca == '\0') {
              il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
              cRam000000000205a0ca = '\x01';
            }
            if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
              il2cpp_codegen_runtime_class_init();
            }
            lVar4 = _DAT_01edd5a0;
            if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
               (lVar5 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar5 != 0)) {
              *(int *)(lVar5 + 0x10) = *(int *)(lVar5 + 0x10) + -1;
              if (*(int *)(lVar4 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              if (cRam000000000205a0cb == '\0') {
                il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
                cRam000000000205a0cb = '\x01';
              }
              if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init();
              }
              pEVar7 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
              if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
                il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
              }
              lVar4 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
              if ((lVar4 != 0) && (pEVar7 != (EventManager_o *)0x0)) {
                EventManager__SendEvent
                          (pEVar7,*(System_String_o **)(lVar4 + 0x20),(MethodInfo *)0x0);
                if (cRam000000000205a0ca == '\0') {
                  il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
                  cRam000000000205a0ca = '\x01';
                }
                if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
                  il2cpp_codegen_runtime_class_init();
                }
                if ((**(long **)(_DAT_01ee0538 + 0xb8) != 0) &&
                   (lVar4 = *(long *)(**(long **)(_DAT_01ee0538 + 0xb8) + 0x30), lVar4 != 0)) {
                  if (*(int *)(lVar4 + 0x10) == 1) {
                    pIVar2 = Singleton<object>__get_Instance
                                       (_Method_Singleton<GameManager>_get_Instance__);
                    if ((pIVar2 == (Il2CppObject *)0x0) ||
                       ((LevelManager_o *)pIVar2[5].monitor == (LevelManager_o *)0x0))
                    goto LAB_00e70094;
                    LevelManager__LoadFinalSceneAsync
                              ((LevelManager_o *)pIVar2[5].monitor,7,(MethodInfo *)0x0);
                  }
                  return;
                }
              }
            }
          }
        }
      }
    }
  }
LAB_00e70094:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PlayerManager$$OnPlayerRespawn  @ VA 0xE70098 (file offset 0xE6C098)
// il2cpp signature: void PlayerManager__OnPlayerRespawn (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OnPlayerRespawn(PlayerManager_o *__this,MethodInfo *method)

{
  Player_o *__this_00;
  
  __this_00 = (__this->fields)._player;
  if (__this_00 != (Player_o *)0x0) {
    Player__Respawn(__this_00,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PlayerManager$$SetPossibleShelter  @ VA 0xE700B0 (file offset 0xE6C0B0)
// il2cpp signature: void PlayerManager__SetPossibleShelter (PlayerManager_o* __this, Shelter_o* shelter, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__SetPossibleShelter
               (PlayerManager_o *__this,Shelter_o *shelter,MethodInfo *method)

{
  Player_o *pPVar1;
  
  pPVar1 = (__this->fields)._player;
  if (pPVar1 != (Player_o *)0x0) {
    (pPVar1->fields)._possibleShelter = shelter;
  }
  return;
}



// ===== PlayerManager$$OnFlashlight  @ VA 0xE700C0 (file offset 0xE6C0C0)
// il2cpp signature: void PlayerManager__OnFlashlight (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OnFlashlight(PlayerManager_o *__this,MethodInfo *method)

{
  Player_o *__this_00;
  
  __this_00 = (__this->fields)._player;
  if (__this_00 != (Player_o *)0x0) {
    Player__OnFlashlight(__this_00,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== PlayerManager$$OffFlashlight  @ VA 0xE700D4 (file offset 0xE6C0D4)
// il2cpp signature: void PlayerManager__OffFlashlight (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OffFlashlight(PlayerManager_o *__this,MethodInfo *method)

{
  Player_o *__this_00;
  
  __this_00 = (__this->fields)._player;
  if (__this_00 != (Player_o *)0x0) {
    Player__OffFlashlight(__this_00,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== PlayerManager$$OnLockControl  @ VA 0xE700E8 (file offset 0xE6C0E8)
// il2cpp signature: void PlayerManager__OnLockControl (PlayerManager_o* __this, bool isLock, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OnLockControl(PlayerManager_o *__this,bool isLock,MethodInfo *method)

{
  Player_o *__this_00;
  
  __this_00 = (__this->fields)._player;
  if (__this_00 != (Player_o *)0x0) {
    Player__LockControl(__this_00,isLock,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== PlayerManager$$SetSavePoint  @ VA 0xE70100 (file offset 0xE6C100)
// il2cpp signature: void PlayerManager__SetSavePoint (PlayerManager_o* __this, System_Nullable_PlayerStartPoint__o savePoint, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__SetSavePoint
               (PlayerManager_o *__this,System_Nullable_PlayerStartPoint__o savePoint,
               MethodInfo *method)

{
  Player_o *__this_00;
  
  __this_00 = (__this->fields)._player;
  if (__this_00 != (Player_o *)0x0) {
    Player__SetSavePoint(__this_00,savePoint,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== PlayerManager$$OnPlayerAttack  @ VA 0xE70114 (file offset 0xE6C114)
// il2cpp signature: void PlayerManager__OnPlayerAttack (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OnPlayerAttack(PlayerManager_o *__this,MethodInfo *method)

{
  ushort uVar1;
  VirtualInvokeData *pVVar2;
  Player_o *pPVar3;
  IWeapon_c *pIVar4;
  ulong uVar5;
  int32_t *piVar6;
  IWeapon_o *pIVar7;
  undefined1 auVar8 [16];
  
  auVar8._8_8_ = method;
  auVar8._0_8_ = __this;
  if ((bRam000000000205a3ed & 1) == 0) {
    auVar8 = il2cpp_codegen_initialize_runtime_metadata(&DAT_01edeb20);
    bRam000000000205a3ed = 1;
  }
  pPVar3 = (__this->fields)._player;
  if ((pPVar3 == (Player_o *)0x0) ||
     (pIVar7 = (pPVar3->fields)._Weapon_k__BackingField, pIVar7 == (IWeapon_o *)0x0)) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception(auVar8._0_8_,auVar8._8_8_);
  }
  pIVar4 = pIVar7->klass;
  uVar1._0_1_ = (pIVar4->_2).rank;
  uVar1._1_1_ = (pIVar4->_2).minimumAlignment;
  uVar5 = (ulong)uVar1;
  if (uVar5 != 0) {
    piVar6 = &((pIVar4->_1).interfaceOffsets)->offset;
    do {
      if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2))->interfaceType == _DAT_01edeb20) {
        pVVar2 = pIVar4->vtable + (*piVar6 + 1);
        goto LAB_00e701a8;
      }
      uVar5 = uVar5 - 1;
      piVar6 = piVar6 + 4;
    } while (uVar5 != 0);
  }
  pVVar2 = (VirtualInvokeData *)il2cpp_codegen_get_interface_invoke_data(pIVar7,_DAT_01edeb20,1);
LAB_00e701a8:
                    /* WARNING: Could not recover jumptable at 0x00e701b8. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*pVVar2->methodPtr)(pIVar7,pVVar2->method);
  return;
}



// ===== PlayerManager$$OnSetWeapon  @ VA 0xE701C0 (file offset 0xE6C1C0)
// il2cpp signature: void PlayerManager__OnSetWeapon (PlayerManager_o* __this, int32_t type, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OnSetWeapon(PlayerManager_o *__this,int32_t type,MethodInfo *method)

{
  Player_o *__this_00;
  
  __this_00 = (__this->fields)._player;
  if (__this_00 != (Player_o *)0x0) {
    Player__SetWeapon(__this_00,type,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PlayerManager$$OnVisibleWeapon  @ VA 0xE701D8 (file offset 0xE6C1D8)
// il2cpp signature: void PlayerManager__OnVisibleWeapon (PlayerManager_o* __this, bool isVisible, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager__OnVisibleWeapon(PlayerManager_o *__this,bool isVisible,MethodInfo *method)

{
  Player_o *__this_00;
  
  if (isVisible) {
    return;
  }
  __this_00 = (__this->fields)._player;
  if (__this_00 != (Player_o *)0x0) {
    Player__RemoveWeapons(__this_00,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== PlayerManager$$.ctor  @ VA 0xE701F8 (file offset 0xE6C1F8)
// il2cpp signature: void PlayerManager___ctor (PlayerManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void PlayerManager___ctor(PlayerManager_o *__this,MethodInfo *method)

{
  UnityEngine_ScriptableObject___ctor((UnityEngine_ScriptableObject_o *)__this,(MethodInfo *)0x0);
  return;
}


