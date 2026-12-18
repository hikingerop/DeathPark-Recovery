// Ghidra 11.4.2 decompilation of IL2CPP class SettingsManager from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== SettingsManager$$.ctor  @ VA 0xE73A30 (file offset 0xE6FA30)
// il2cpp signature: void SettingsManager___ctor (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager___ctor(SettingsManager_o *__this,MethodInfo *method)

{
  MethodInfo *method_00;
  
  (__this->fields)._TimeShowFollowUsThanks_k__BackingField = 2.5;
  (__this->fields)._Difficulty_k__BackingField = 1;
  (__this->fields)._FirstStart_k__BackingField = true;
  (__this->fields)._MusicEnabled_k__BackingField = true;
  (__this->fields)._SoundEnabled_k__BackingField = true;
  (__this->fields)._ClownActive_k__BackingField = true;
  (__this->fields)._TimePurchaseWindow_k__BackingField = 2.0;
  (__this->fields)._TimeShowLoading_k__BackingField = 4.0;
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  SettingsManager__Init(__this,method_00);
  return;
}



// ===== SettingsManager$$Init  @ VA 0xE73A68 (file offset 0xE6FA68)
// il2cpp signature: void SettingsManager__Init (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__Init(SettingsManager_o *__this,MethodInfo *method)

{
  undefined8 uVar1;
  long lVar2;
  int32_t iVar3;
  PaidSettings_o *__this_00;
  System_Collections_Generic_List_T__o *__this_01;
  MethodInfo *extraout_x1;
  undefined4 uStack_34;
  
  if ((bRam000000000205a40f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<SkinType>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<SkinType>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9350);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edffa8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee06b0);
    bRam000000000205a40f = 1;
    method = extraout_x1;
  }
  __this_00 = (PaidSettings_o *)il2cpp_codegen_object_new(_DAT_01edffa8,method);
  PaidSettings___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = _DAT_01ed9350;
  (__this->fields)._PaidSettings_k__BackingField = __this_00;
  __this_01 = (System_Collections_Generic_List_T__o *)il2cpp_codegen_object_new(uVar1);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            (__this_01,_Method_System_Collections_Generic_List<SkinType>__ctor__);
  if (__this_01 != (System_Collections_Generic_List_T__o *)0x0) {
    uStack_34 = 1;
    func_0x00e271f8(__this_01,&uStack_34,_Method_System_Collections_Generic_List<SkinType>_Add__);
    lVar2 = _DAT_01ee06b0;
    (__this->fields)._EnemySkins_k__BackingField =
         (System_Collections_Generic_List_SkinType__o *)__this_01;
    if (*(int *)(lVar2 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    iVar3 = Quality_QualityExtension__GetRecommendedQuality((MethodInfo *)0x0);
    (__this->fields)._Quality_k__BackingField = iVar3;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== SettingsManager$$get_Instance  @ VA 0xE73B74 (file offset 0xE6FB74)
// il2cpp signature: SettingsManager_o* SettingsManager__get_Instance (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

SettingsManager_o * SettingsManager__get_Instance(MethodInfo *method)

{
  if ((bRam000000000205a410 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a410 = 1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  return (SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8);
}



// ===== SettingsManager$$get_ImageEffects  @ VA 0xE73BCC (file offset 0xE6FBCC)
// il2cpp signature: bool SettingsManager__get_ImageEffects (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SettingsManager__get_ImageEffects(SettingsManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._ImageEffects_k__BackingField;
}



// ===== SettingsManager$$set_ImageEffects  @ VA 0xE73BD4 (file offset 0xE6FBD4)
// il2cpp signature: void SettingsManager__set_ImageEffects (SettingsManager_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_ImageEffects(SettingsManager_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._ImageEffects_k__BackingField = value;
  return;
}



// ===== SettingsManager$$get_Quality  @ VA 0xE73BDC (file offset 0xE6FBDC)
// il2cpp signature: int32_t SettingsManager__get_Quality (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t SettingsManager__get_Quality(SettingsManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._Quality_k__BackingField;
}



// ===== SettingsManager$$set_Quality  @ VA 0xE73BE4 (file offset 0xE6FBE4)
// il2cpp signature: void SettingsManager__set_Quality (SettingsManager_o* __this, int32_t value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_Quality(SettingsManager_o *__this,int32_t value,MethodInfo *method)

{
  (__this->fields)._Quality_k__BackingField = value;
  return;
}



// ===== SettingsManager$$get_Difficulty  @ VA 0xE73BEC (file offset 0xE6FBEC)
// il2cpp signature: int32_t SettingsManager__get_Difficulty (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t SettingsManager__get_Difficulty(SettingsManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._Difficulty_k__BackingField;
}



// ===== SettingsManager$$set_Difficulty  @ VA 0xE73BF4 (file offset 0xE6FBF4)
// il2cpp signature: void SettingsManager__set_Difficulty (SettingsManager_o* __this, int32_t value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_Difficulty(SettingsManager_o *__this,int32_t value,MethodInfo *method)

{
  (__this->fields)._Difficulty_k__BackingField = value;
  return;
}



// ===== SettingsManager$$get_FirstStart  @ VA 0xE73BFC (file offset 0xE6FBFC)
// il2cpp signature: bool SettingsManager__get_FirstStart (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SettingsManager__get_FirstStart(SettingsManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._FirstStart_k__BackingField;
}



// ===== SettingsManager$$set_FirstStart  @ VA 0xE73C04 (file offset 0xE6FC04)
// il2cpp signature: void SettingsManager__set_FirstStart (SettingsManager_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_FirstStart(SettingsManager_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._FirstStart_k__BackingField = value;
  return;
}



// ===== SettingsManager$$get_SensitivityHor  @ VA 0xE73C0C (file offset 0xE6FC0C)
// il2cpp signature: float SettingsManager__get_SensitivityHor (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float SettingsManager__get_SensitivityHor(SettingsManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  int32_t iVar2;
  float fVar3;
  
  if ((bRam000000000205a411 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8129);
    bRam000000000205a411 = 1;
  }
  bVar1 = UnityEngine_PlayerPrefs__HasKey(_StringLiteral_8129,(MethodInfo *)0x0);
  if (bVar1) {
    fVar3 = UnityEngine_PlayerPrefs__GetFloat(_StringLiteral_8129,(MethodInfo *)0x0);
    return fVar3;
  }
  iVar2 = UnityEngine_Screen__get_width((MethodInfo *)0x0);
  return ((float)iVar2 * -0.33 + 1056.0) / 1760.0;
}



// ===== SettingsManager$$set_SensitivityHor  @ VA 0xE73C9C (file offset 0xE6FC9C)
// il2cpp signature: void SettingsManager__set_SensitivityHor (SettingsManager_o* __this, float value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_SensitivityHor(SettingsManager_o *__this,float value,MethodInfo *method)

{
  if ((bRam000000000205a412 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8129);
    bRam000000000205a412 = 1;
  }
  UnityEngine_PlayerPrefs__SetFloat(_StringLiteral_8129,value,(MethodInfo *)0x0);
  return;
}



// ===== SettingsManager$$get_SensitivityVert  @ VA 0xE73CF0 (file offset 0xE6FCF0)
// il2cpp signature: float SettingsManager__get_SensitivityVert (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float SettingsManager__get_SensitivityVert(SettingsManager_o *__this,MethodInfo *method)

{
  float fVar1;
  
  fVar1 = SettingsManager__get_SensitivityHor(__this,method);
  return fVar1 * 0.67;
}



// ===== SettingsManager$$get_MusicEnabled  @ VA 0xE73D0C (file offset 0xE6FD0C)
// il2cpp signature: bool SettingsManager__get_MusicEnabled (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SettingsManager__get_MusicEnabled(SettingsManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._MusicEnabled_k__BackingField;
}



// ===== SettingsManager$$set_MusicEnabled  @ VA 0xE73D14 (file offset 0xE6FD14)
// il2cpp signature: void SettingsManager__set_MusicEnabled (SettingsManager_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_MusicEnabled(SettingsManager_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._MusicEnabled_k__BackingField = value;
  return;
}



// ===== SettingsManager$$get_SoundEnabled  @ VA 0xE73D1C (file offset 0xE6FD1C)
// il2cpp signature: bool SettingsManager__get_SoundEnabled (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SettingsManager__get_SoundEnabled(SettingsManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._SoundEnabled_k__BackingField;
}



// ===== SettingsManager$$set_SoundEnabled  @ VA 0xE73D24 (file offset 0xE6FD24)
// il2cpp signature: void SettingsManager__set_SoundEnabled (SettingsManager_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_SoundEnabled(SettingsManager_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._SoundEnabled_k__BackingField = value;
  return;
}



// ===== SettingsManager$$get_ClownActive  @ VA 0xE73D2C (file offset 0xE6FD2C)
// il2cpp signature: bool SettingsManager__get_ClownActive (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SettingsManager__get_ClownActive(SettingsManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._ClownActive_k__BackingField;
}



// ===== SettingsManager$$set_ClownActive  @ VA 0xE73D34 (file offset 0xE6FD34)
// il2cpp signature: void SettingsManager__set_ClownActive (SettingsManager_o* __this, bool value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_ClownActive(SettingsManager_o *__this,bool value,MethodInfo *method)

{
  (__this->fields)._ClownActive_k__BackingField = value;
  return;
}



// ===== SettingsManager$$get_TimePurchaseWindow  @ VA 0xE73D3C (file offset 0xE6FD3C)
// il2cpp signature: float SettingsManager__get_TimePurchaseWindow (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float SettingsManager__get_TimePurchaseWindow(SettingsManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._TimePurchaseWindow_k__BackingField;
}



// ===== SettingsManager$$set_TimePurchaseWindow  @ VA 0xE73D44 (file offset 0xE6FD44)
// il2cpp signature: void SettingsManager__set_TimePurchaseWindow (SettingsManager_o* __this, float value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_TimePurchaseWindow
               (SettingsManager_o *__this,float value,MethodInfo *method)

{
  (__this->fields)._TimePurchaseWindow_k__BackingField = value;
  return;
}



// ===== SettingsManager$$get_TimeShowLoading  @ VA 0xE73D4C (file offset 0xE6FD4C)
// il2cpp signature: float SettingsManager__get_TimeShowLoading (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float SettingsManager__get_TimeShowLoading(SettingsManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._TimeShowLoading_k__BackingField;
}



// ===== SettingsManager$$set_TimeShowLoading  @ VA 0xE73D54 (file offset 0xE6FD54)
// il2cpp signature: void SettingsManager__set_TimeShowLoading (SettingsManager_o* __this, float value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_TimeShowLoading(SettingsManager_o *__this,float value,MethodInfo *method)

{
  (__this->fields)._TimeShowLoading_k__BackingField = value;
  return;
}



// ===== SettingsManager$$get_TimeShowFollowUsThanks  @ VA 0xE73D5C (file offset 0xE6FD5C)
// il2cpp signature: float SettingsManager__get_TimeShowFollowUsThanks (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

float SettingsManager__get_TimeShowFollowUsThanks(SettingsManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._TimeShowFollowUsThanks_k__BackingField;
}



// ===== SettingsManager$$set_TimeShowFollowUsThanks  @ VA 0xE73D64 (file offset 0xE6FD64)
// il2cpp signature: void SettingsManager__set_TimeShowFollowUsThanks (SettingsManager_o* __this, float value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_TimeShowFollowUsThanks
               (SettingsManager_o *__this,float value,MethodInfo *method)

{
  (__this->fields)._TimeShowFollowUsThanks_k__BackingField = value;
  return;
}



// ===== SettingsManager$$get_FogColor  @ VA 0xE73D6C (file offset 0xE6FD6C)
// il2cpp signature: UnityEngine_Color_o SettingsManager__get_FogColor (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

UnityEngine_Color_o SettingsManager__get_FogColor(SettingsManager_o *__this,MethodInfo *method)

{
  UnityEngine_Color_o UVar1;
  
  UVar1.fields.g = 0.37254903;
  UVar1.fields.r = 0.4117647;
  UVar1.fields.a = 1.0;
  UVar1.fields.b = 0.23529412;
  return (UnityEngine_Color_o)UVar1.fields;
}



// ===== SettingsManager$$get_LaunchCount  @ VA 0xE73D8C (file offset 0xE6FD8C)
// il2cpp signature: int32_t SettingsManager__get_LaunchCount (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t SettingsManager__get_LaunchCount(SettingsManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  int32_t iVar2;
  
  if ((bRam000000000205a413 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6018);
    bRam000000000205a413 = 1;
  }
  bVar1 = UnityEngine_PlayerPrefs__HasKey(_StringLiteral_6018,(MethodInfo *)0x0);
  if (bVar1) {
    iVar2 = UnityEngine_PlayerPrefs__GetInt(_StringLiteral_6018,(MethodInfo *)0x0);
    return iVar2;
  }
  return 0;
}



// ===== SettingsManager$$set_LaunchCount  @ VA 0xE73DF0 (file offset 0xE6FDF0)
// il2cpp signature: void SettingsManager__set_LaunchCount (SettingsManager_o* __this, int32_t value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_LaunchCount(SettingsManager_o *__this,int32_t value,MethodInfo *method)

{
  if ((bRam000000000205a414 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_6018);
    bRam000000000205a414 = 1;
  }
  UnityEngine_PlayerPrefs__SetInt(_StringLiteral_6018,value,(MethodInfo *)0x0);
  return;
}



// ===== SettingsManager$$get_RateUsNever  @ VA 0xE73E3C (file offset 0xE6FE3C)
// il2cpp signature: bool SettingsManager__get_RateUsNever (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SettingsManager__get_RateUsNever(SettingsManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  
  if ((bRam000000000205a415 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14986);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7641);
    bRam000000000205a415 = 1;
  }
  bVar1 = UnityEngine_PlayerPrefs__HasKey(_StringLiteral_7641,(MethodInfo *)0x0);
  if (bVar1) {
    a = UnityEngine_PlayerPrefs__GetString(_StringLiteral_7641,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_14986,(MethodInfo *)0x0);
    return bVar1;
  }
  return false;
}



// ===== SettingsManager$$set_RateUsNever  @ VA 0xE73EC0 (file offset 0xE6FEC0)
// il2cpp signature: void SettingsManager__set_RateUsNever (SettingsManager_o* __this, bool value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_RateUsNever(SettingsManager_o *__this,bool value,MethodInfo *method)

{
  if ((bRam000000000205a416 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14986);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7641);
    bRam000000000205a416 = 1;
  }
  if (value) {
    UnityEngine_PlayerPrefs__SetString(_StringLiteral_7641,_StringLiteral_14986,(MethodInfo *)0x0);
    return;
  }
  UnityEngine_PlayerPrefs__DeleteKey(_StringLiteral_7641,(MethodInfo *)0x0);
  return;
}



// ===== SettingsManager$$get_FollowUsActive  @ VA 0xE73F34 (file offset 0xE6FF34)
// il2cpp signature: bool SettingsManager__get_FollowUsActive (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SettingsManager__get_FollowUsActive(SettingsManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  
  if ((bRam000000000205a417 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14986);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4627);
    bRam000000000205a417 = 1;
  }
  bVar1 = UnityEngine_PlayerPrefs__HasKey(_StringLiteral_4627,(MethodInfo *)0x0);
  if (bVar1) {
    a = UnityEngine_PlayerPrefs__GetString(_StringLiteral_4627,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_14986,(MethodInfo *)0x0);
    return bVar1;
  }
  return true;
}



// ===== SettingsManager$$set_FollowUsActive  @ VA 0xE73FB8 (file offset 0xE6FFB8)
// il2cpp signature: void SettingsManager__set_FollowUsActive (SettingsManager_o* __this, bool value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_FollowUsActive(SettingsManager_o *__this,bool value,MethodInfo *method)

{
  undefined8 *puVar1;
  
  if ((bRam000000000205a418 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_12570);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14986);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4627);
    bRam000000000205a418 = 1;
  }
  puVar1 = (undefined8 *)&StringLiteral_14986;
  if (!value) {
    puVar1 = (undefined8 *)&StringLiteral_12570;
  }
  UnityEngine_PlayerPrefs__SetString
            (_StringLiteral_4627,(System_String_o *)*puVar1,(MethodInfo *)0x0);
  return;
}



// ===== SettingsManager$$get_UseGooglePlayGames  @ VA 0xE7403C (file offset 0xE7003C)
// il2cpp signature: bool SettingsManager__get_UseGooglePlayGames (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SettingsManager__get_UseGooglePlayGames(SettingsManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  
  if ((bRam000000000205a419 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10243);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14986);
    bRam000000000205a419 = 1;
  }
  bVar1 = UnityEngine_PlayerPrefs__HasKey(_StringLiteral_10243,(MethodInfo *)0x0);
  if (bVar1) {
    a = UnityEngine_PlayerPrefs__GetString(_StringLiteral_10243,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_14986,(MethodInfo *)0x0);
    return bVar1;
  }
  return true;
}



// ===== SettingsManager$$set_UseGooglePlayGames  @ VA 0xE740C0 (file offset 0xE700C0)
// il2cpp signature: void SettingsManager__set_UseGooglePlayGames (SettingsManager_o* __this, bool value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_UseGooglePlayGames
               (SettingsManager_o *__this,bool value,MethodInfo *method)

{
  undefined8 *puVar1;
  
  if ((bRam000000000205a41a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10243);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_12570);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14986);
    bRam000000000205a41a = 1;
  }
  puVar1 = (undefined8 *)&StringLiteral_14986;
  if (!value) {
    puVar1 = (undefined8 *)&StringLiteral_12570;
  }
  UnityEngine_PlayerPrefs__SetString
            (_StringLiteral_10243,(System_String_o *)*puVar1,(MethodInfo *)0x0);
  return;
}



// ===== SettingsManager$$get_ShowSpecialOrder  @ VA 0xE74144 (file offset 0xE70144)
// il2cpp signature: bool SettingsManager__get_ShowSpecialOrder (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SettingsManager__get_ShowSpecialOrder(SettingsManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  System_String_o *a;
  
  if ((bRam000000000205a41b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8235);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14986);
    bRam000000000205a41b = 1;
  }
  bVar1 = UnityEngine_PlayerPrefs__HasKey(_StringLiteral_8235,(MethodInfo *)0x0);
  if (bVar1) {
    a = UnityEngine_PlayerPrefs__GetString(_StringLiteral_8235,(MethodInfo *)0x0);
    bVar1 = System_String__op_Equality(a,_StringLiteral_14986,(MethodInfo *)0x0);
    return bVar1;
  }
  return true;
}



// ===== SettingsManager$$set_ShowSpecialOrder  @ VA 0xE741C8 (file offset 0xE701C8)
// il2cpp signature: void SettingsManager__set_ShowSpecialOrder (SettingsManager_o* __this, bool value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_ShowSpecialOrder(SettingsManager_o *__this,bool value,MethodInfo *method)

{
  undefined8 *puVar1;
  
  if ((bRam000000000205a41c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8235);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_12570);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_14986);
    bRam000000000205a41c = 1;
  }
  puVar1 = (undefined8 *)&StringLiteral_14986;
  if (!value) {
    puVar1 = (undefined8 *)&StringLiteral_12570;
  }
  UnityEngine_PlayerPrefs__SetString
            (_StringLiteral_8235,(System_String_o *)*puVar1,(MethodInfo *)0x0);
  return;
}



// ===== SettingsManager$$GetStartSpecialOffer  @ VA 0xE7424C (file offset 0xE7024C)
// il2cpp signature: System_DateTime_o SettingsManager__GetStartSpecialOffer (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_DateTime_o
SettingsManager__GetStartSpecialOffer(SettingsManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  System_String_o *s;
  System_Globalization_CultureInfo_o *provider;
  System_DateTime_Fields *pSVar2;
  System_DateTime_Fields SStack_28;
  
  if ((bRam000000000205a41d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc9c0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edcde0);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8442);
    bRam000000000205a41d = 1;
  }
  SStack_28._dateData = 0;
  s = UnityEngine_PlayerPrefs__GetString(_StringLiteral_8442,(MethodInfo *)0x0);
  if (*(int *)(_DAT_01edc9c0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edc9c0);
  }
  provider = System_Globalization_CultureInfo__get_InvariantCulture((MethodInfo *)0x0);
  if (*(int *)(_DAT_01edcde0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edcde0);
  }
  pSVar2 = &SStack_28;
  bVar1 = System_DateTime__TryParse
                    (s,(System_IFormatProvider_o *)provider,0x50,(System_DateTime_o *)&SStack_28,
                     (MethodInfo *)0x0);
  if (!bVar1) {
    if (*(int *)(_DAT_01edcde0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pSVar2 = (System_DateTime_Fields *)(*(long *)(_DAT_01edcde0 + 0xb8) + 0x10);
  }
  return (System_DateTime_o)pSVar2->_dateData;
}



// ===== SettingsManager$$SetStartSpecialOffer  @ VA 0xE74340 (file offset 0xE70340)
// il2cpp signature: void SettingsManager__SetStartSpecialOffer (SettingsManager_o* __this, System_DateTime_o startTime, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__SetStartSpecialOffer
               (SettingsManager_o *__this,System_DateTime_o startTime,MethodInfo *method)

{
  System_Globalization_CultureInfo_o *provider;
  System_String_o *value;
  System_DateTime_Fields SStack_18;
  
  SStack_18 = startTime.fields._dateData;
  if ((bRam000000000205a41e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc9c0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edcde0);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_8442);
    bRam000000000205a41e = 1;
  }
  if (*(int *)(_DAT_01edc9c0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  provider = System_Globalization_CultureInfo__get_InvariantCulture((MethodInfo *)0x0);
  if (*(int *)(_DAT_01edcde0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edcde0);
  }
  value = System_DateTime__ToString
                    ((System_DateTime_o)&SStack_18,(System_IFormatProvider_o *)provider,
                     (MethodInfo *)0x0);
  UnityEngine_PlayerPrefs__SetString(_StringLiteral_8442,value,(MethodInfo *)0x0);
  return;
}



// ===== SettingsManager$$get_GdprResult  @ VA 0xE743FC (file offset 0xE703FC)
// il2cpp signature: int32_t SettingsManager__get_GdprResult (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t SettingsManager__get_GdprResult(SettingsManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  int32_t iVar2;
  
  if ((bRam000000000205a41f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7836);
    bRam000000000205a41f = 1;
  }
  bVar1 = UnityEngine_PlayerPrefs__HasKey(_StringLiteral_7836,(MethodInfo *)0x0);
  if (bVar1) {
    iVar2 = UnityEngine_PlayerPrefs__GetInt(_StringLiteral_7836,(MethodInfo *)0x0);
    return iVar2;
  }
  return -1;
}



// ===== SettingsManager$$set_GdprResult  @ VA 0xE74460 (file offset 0xE70460)
// il2cpp signature: void SettingsManager__set_GdprResult (SettingsManager_o* __this, int32_t value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_GdprResult(SettingsManager_o *__this,int32_t value,MethodInfo *method)

{
  if ((bRam000000000205a420 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_7836);
    bRam000000000205a420 = 1;
  }
  UnityEngine_PlayerPrefs__SetInt(_StringLiteral_7836,value,(MethodInfo *)0x0);
  return;
}



// ===== SettingsManager$$get_HintTraining  @ VA 0xE744AC (file offset 0xE704AC)
// il2cpp signature: bool SettingsManager__get_HintTraining (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool SettingsManager__get_HintTraining(SettingsManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  
  if ((bRam000000000205a421 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5094);
    bRam000000000205a421 = 1;
  }
  bVar1 = UnityEngine_PlayerPrefs__HasKey(_StringLiteral_5094,(MethodInfo *)0x0);
  return bVar1;
}



// ===== SettingsManager$$set_HintTraining  @ VA 0xE744F0 (file offset 0xE704F0)
// il2cpp signature: void SettingsManager__set_HintTraining (SettingsManager_o* __this, bool value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_HintTraining(SettingsManager_o *__this,bool value,MethodInfo *method)

{
  if ((bRam000000000205a422 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_5094);
    bRam000000000205a422 = 1;
  }
  UnityEngine_PlayerPrefs__SetInt(_StringLiteral_5094,value & 1,(MethodInfo *)0x0);
  return;
}



// ===== SettingsManager$$get_EnemySkins  @ VA 0xE7453C (file offset 0xE7053C)
// il2cpp signature: System_Collections_Generic_List_SkinType__o* SettingsManager__get_EnemySkins (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_Generic_List_SkinType__o *
SettingsManager__get_EnemySkins(SettingsManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._EnemySkins_k__BackingField;
}



// ===== SettingsManager$$set_EnemySkins  @ VA 0xE74544 (file offset 0xE70544)
// il2cpp signature: void SettingsManager__set_EnemySkins (SettingsManager_o* __this, System_Collections_Generic_List_SkinType__o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_EnemySkins
               (SettingsManager_o *__this,System_Collections_Generic_List_SkinType__o *value,
               MethodInfo *method)

{
  (__this->fields)._EnemySkins_k__BackingField = value;
  return;
}



// ===== SettingsManager$$get_CurrentEnemySkin  @ VA 0xE7454C (file offset 0xE7054C)
// il2cpp signature: int32_t SettingsManager__get_CurrentEnemySkin (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

int32_t SettingsManager__get_CurrentEnemySkin(SettingsManager_o *__this,MethodInfo *method)

{
  bool bVar1;
  int32_t iVar2;
  
  if ((bRam000000000205a423 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3562);
    bRam000000000205a423 = 1;
  }
  bVar1 = UnityEngine_PlayerPrefs__HasKey(_StringLiteral_3562,(MethodInfo *)0x0);
  if (bVar1) {
    iVar2 = UnityEngine_PlayerPrefs__GetInt(_StringLiteral_3562,(MethodInfo *)0x0);
    return iVar2;
  }
  return 1;
}



// ===== SettingsManager$$set_CurrentEnemySkin  @ VA 0xE745B0 (file offset 0xE705B0)
// il2cpp signature: void SettingsManager__set_CurrentEnemySkin (SettingsManager_o* __this, int32_t value, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_CurrentEnemySkin
               (SettingsManager_o *__this,int32_t value,MethodInfo *method)

{
  if ((bRam000000000205a424 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_3562);
    bRam000000000205a424 = 1;
  }
  UnityEngine_PlayerPrefs__SetInt(_StringLiteral_3562,value,(MethodInfo *)0x0);
  return;
}



// ===== SettingsManager$$get_PaidSettings  @ VA 0xE745FC (file offset 0xE705FC)
// il2cpp signature: PaidSettings_o* SettingsManager__get_PaidSettings (SettingsManager_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

PaidSettings_o * SettingsManager__get_PaidSettings(SettingsManager_o *__this,MethodInfo *method)

{
  return (__this->fields)._PaidSettings_k__BackingField;
}



// ===== SettingsManager$$set_PaidSettings  @ VA 0xE74604 (file offset 0xE70604)
// il2cpp signature: void SettingsManager__set_PaidSettings (SettingsManager_o* __this, PaidSettings_o* value, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager__set_PaidSettings
               (SettingsManager_o *__this,PaidSettings_o *value,MethodInfo *method)

{
  (__this->fields)._PaidSettings_k__BackingField = value;
  return;
}



// ===== SettingsManager$$.cctor  @ VA 0xE7460C (file offset 0xE7060C)
// il2cpp signature: void SettingsManager___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void SettingsManager___cctor(MethodInfo *method)

{
  SettingsManager_o *__this;
  MethodInfo *method_00;
  
  if ((bRam000000000205a425 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a425 = 1;
  }
  __this = (SettingsManager_o *)il2cpp_codegen_object_new(_SettingsManager_TypeInfo);
  (__this->fields)._TimeShowFollowUsThanks_k__BackingField = 2.5;
  (__this->fields)._Difficulty_k__BackingField = 1;
  (__this->fields)._FirstStart_k__BackingField = true;
  (__this->fields)._MusicEnabled_k__BackingField = true;
  (__this->fields)._SoundEnabled_k__BackingField = true;
  (__this->fields)._ClownActive_k__BackingField = true;
  (__this->fields)._TimePurchaseWindow_k__BackingField = 2.0;
  (__this->fields)._TimeShowLoading_k__BackingField = 4.0;
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  SettingsManager__Init(__this,method_00);
  **(undefined8 **)(_SettingsManager_TypeInfo + 0xb8) = __this;
  return;
}


