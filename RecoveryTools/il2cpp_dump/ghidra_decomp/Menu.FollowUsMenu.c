// Ghidra 11.4.2 decompilation of IL2CPP class Menu.FollowUsMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Menu.FollowUsMenu$$get_Player  @ VA 0xEA7F60 (file offset 0xEA3F60)
// il2cpp signature: Player_o* Menu_FollowUsMenu__get_Player (Menu_FollowUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Player_o * Menu_FollowUsMenu__get_Player(Menu_FollowUsMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  
  if ((bRam000000000205a679 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a679 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[3].monitor != (void *)0x0)) {
    return *(Player_o **)((long)pIVar1[3].monitor + 0x18);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.FollowUsMenu$$OnEnable  @ VA 0xEA7FB8 (file offset 0xEA3FB8)
// il2cpp signature: void Menu_FollowUsMenu__OnEnable (Menu_FollowUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_FollowUsMenu__OnEnable(Menu_FollowUsMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  Menu_FollowUsMenu_o *__this_00;
  Player_o *x;
  Il2CppObject *pIVar2;
  MethodInfo *method_00;
  
  if ((bRam000000000205a67a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a67a = 1;
  }
  UnityEngine_Time__set_timeScale(0.0,(MethodInfo *)0x0);
  x = Menu_FollowUsMenu__get_Player(__this_00,method_00);
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) &&
       ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
      PlayerManager__SetActiveOnlyCamera
                ((PlayerManager_o *)pIVar2[3].monitor,false,(MethodInfo *)0x0);
      return;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== Menu.FollowUsMenu$$OnDisable  @ VA 0xEA8070 (file offset 0xEA4070)
// il2cpp signature: void Menu_FollowUsMenu__OnDisable (Menu_FollowUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_FollowUsMenu__OnDisable(Menu_FollowUsMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  Menu_FollowUsMenu_o *__this_00;
  Player_o *x;
  Il2CppObject *pIVar2;
  MethodInfo *method_00;
  
  if ((bRam000000000205a67b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a67b = 1;
  }
  UnityEngine_Time__set_timeScale(1.0,(MethodInfo *)0x0);
  x = Menu_FollowUsMenu__get_Player(__this_00,method_00);
  if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
  }
  bVar1 = UnityEngine_Object__op_Inequality
                    ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
  if (bVar1) {
    pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar2 != (Il2CppObject *)0x0) &&
       ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
      PlayerManager__SetActiveOnlyCamera
                ((PlayerManager_o *)pIVar2[3].monitor,true,(MethodInfo *)0x0);
      return;
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  return;
}



// ===== Menu.FollowUsMenu$$Start  @ VA 0xEA8128 (file offset 0xEA4128)
// il2cpp signature: void Menu_FollowUsMenu__Start (Menu_FollowUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_FollowUsMenu__Start(Menu_FollowUsMenu_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *pUVar1;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *pUVar2;
  UnityEngine_Events_UnityEvent_o *pUVar3;
  
  if ((bRam000000000205a67c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Menu_FollowUsMenu_OnFacebookClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Menu_FollowUsMenu_OnInstagramClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Menu_FollowUsMenu_OnResumeClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Menu_FollowUsMenu_OnVkClick__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Menu_FollowUsMenu_OnYoutubeClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a67c = 1;
    method = extraout_x1;
  }
  pUVar2 = (__this->fields).facebook;
  if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
    pUVar3 = (UnityEngine_Events_UnityEvent_o *)(pUVar2->fields).m_OnClick;
    pUVar1 = (UnityEngine_Events_UnityAction_o *)
             il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,method);
    UnityEngine_Events_UnityAction___ctor();
    if (pUVar3 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(pUVar3,pUVar1,(MethodInfo *)0x0);
      pUVar2 = (__this->fields).vk;
      if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
        pUVar3 = (UnityEngine_Events_UnityEvent_o *)(pUVar2->fields).m_OnClick;
        pUVar1 = (UnityEngine_Events_UnityAction_o *)
                 il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
        UnityEngine_Events_UnityAction___ctor();
        if (pUVar3 != (UnityEngine_Events_UnityEvent_o *)0x0) {
          UnityEngine_Events_UnityEvent__AddListener(pUVar3,pUVar1,(MethodInfo *)0x0);
          pUVar2 = (__this->fields).instagram;
          if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
            pUVar3 = (UnityEngine_Events_UnityEvent_o *)(pUVar2->fields).m_OnClick;
            pUVar1 = (UnityEngine_Events_UnityAction_o *)
                     il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
            UnityEngine_Events_UnityAction___ctor();
            if (pUVar3 != (UnityEngine_Events_UnityEvent_o *)0x0) {
              UnityEngine_Events_UnityEvent__AddListener(pUVar3,pUVar1,(MethodInfo *)0x0);
              pUVar2 = (__this->fields).youtube;
              if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
                pUVar3 = (UnityEngine_Events_UnityEvent_o *)(pUVar2->fields).m_OnClick;
                pUVar1 = (UnityEngine_Events_UnityAction_o *)
                         il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
                UnityEngine_Events_UnityAction___ctor();
                if (pUVar3 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                  UnityEngine_Events_UnityEvent__AddListener(pUVar3,pUVar1,(MethodInfo *)0x0);
                  pUVar2 = (__this->fields).resume;
                  if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
                    pUVar3 = (UnityEngine_Events_UnityEvent_o *)(pUVar2->fields).m_OnClick;
                    pUVar1 = (UnityEngine_Events_UnityAction_o *)
                             il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo);
                    UnityEngine_Events_UnityAction___ctor();
                    if (pUVar3 != (UnityEngine_Events_UnityEvent_o *)0x0) {
                      UnityEngine_Events_UnityEvent__AddListener(pUVar3,pUVar1,(MethodInfo *)0x0);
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
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.FollowUsMenu$$OnApplicationFocus  @ VA 0xEA8300 (file offset 0xEA4300)
// il2cpp signature: void Menu_FollowUsMenu__OnApplicationFocus (Menu_FollowUsMenu_o* __this, bool hasFocus, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_FollowUsMenu__OnApplicationFocus
               (Menu_FollowUsMenu_o *__this,bool hasFocus,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  
  if ((hasFocus) && ((__this->fields).showFollowThanks != false)) {
    routine = Menu_FollowUsMenu__ShowThanksWindow(__this,(MethodInfo *)(ulong)hasFocus);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    (__this->fields).showFollowThanks = false;
  }
  return;
}



// ===== Menu.FollowUsMenu$$ShowThanksWindow  @ VA 0xEA8338 (file offset 0xEA4338)
// il2cpp signature: System_Collections_IEnumerator_o* Menu_FollowUsMenu__ShowThanksWindow (Menu_FollowUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
Menu_FollowUsMenu__ShowThanksWindow(Menu_FollowUsMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a683 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Menu_FollowUsMenu_<ShowThanksWindow>d__21_TypeInfo);
    bRam000000000205a683 = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_Menu_FollowUsMenu_<ShowThanksWindow>d__21_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Menu.FollowUsMenu$$OnFacebookClick  @ VA 0xEA8398 (file offset 0xEA4398)
// il2cpp signature: void Menu_FollowUsMenu__OnFacebookClick (Menu_FollowUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_FollowUsMenu__OnFacebookClick(Menu_FollowUsMenu_o *__this,MethodInfo *method)

{
  MethodInfo *in_x2;
  
  if ((bRam000000000205a67d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13055);
    bRam000000000205a67d = 1;
  }
  Menu_FollowUsMenu__OpenUrl(__this,_StringLiteral_13055,in_x2);
  return;
}



// ===== Menu.FollowUsMenu$$OpenUrl  @ VA 0xEA83E0 (file offset 0xEA43E0)
// il2cpp signature: void Menu_FollowUsMenu__OpenUrl (Menu_FollowUsMenu_o* __this, System_String_o* url, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_FollowUsMenu__OpenUrl(Menu_FollowUsMenu_o *__this,System_String_o *url,MethodInfo *method)

{
  bool bVar1;
  System_Collections_Generic_List_string__o *pSVar2;
  MethodInfo_1016FA8 *in_x3;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o item;
  
  if ((bRam000000000205a682 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edba30);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_Add__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>_Contains__);
    bRam000000000205a682 = 1;
  }
  if (*(int *)(_DAT_01edba30 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  UnityEngine_Application__OpenURL(url,(MethodInfo *)0x0);
  pSVar2 = (__this->fields).openedUrls;
  if (pSVar2 != (System_Collections_Generic_List_string__o *)0x0) {
    item.monitor = _Method_System_Collections_Generic_List<string>_Contains__;
    item.klass = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)url;
    bVar1 = System_Collections_Generic_List<__Il2CppFullySharedGenericType>__Contains
                      ((System_Collections_Generic_List_T__o *)pSVar2,item,in_x3);
    if (!bVar1) {
      pSVar2 = (__this->fields).openedUrls;
      if (pSVar2 == (System_Collections_Generic_List_string__o *)0x0) goto LAB_00ea84a4;
      func_0x00e271f8(pSVar2,url,_Method_System_Collections_Generic_List<string>_Add__);
      (__this->fields).showFollowThanks = true;
    }
    return;
  }
LAB_00ea84a4:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.FollowUsMenu$$OnVkClick  @ VA 0xEA84A8 (file offset 0xEA44A8)
// il2cpp signature: void Menu_FollowUsMenu__OnVkClick (Menu_FollowUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_FollowUsMenu__OnVkClick(Menu_FollowUsMenu_o *__this,MethodInfo *method)

{
  MethodInfo *in_x2;
  
  if ((bRam000000000205a67e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13053);
    bRam000000000205a67e = 1;
  }
  Menu_FollowUsMenu__OpenUrl(__this,_StringLiteral_13053,in_x2);
  return;
}



// ===== Menu.FollowUsMenu$$OnInstagramClick  @ VA 0xEA84F0 (file offset 0xEA44F0)
// il2cpp signature: void Menu_FollowUsMenu__OnInstagramClick (Menu_FollowUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_FollowUsMenu__OnInstagramClick(Menu_FollowUsMenu_o *__this,MethodInfo *method)

{
  MethodInfo *in_x2;
  
  if ((bRam000000000205a67f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13057);
    bRam000000000205a67f = 1;
  }
  Menu_FollowUsMenu__OpenUrl(__this,_StringLiteral_13057,in_x2);
  return;
}



// ===== Menu.FollowUsMenu$$OnYoutubeClick  @ VA 0xEA8538 (file offset 0xEA4538)
// il2cpp signature: void Menu_FollowUsMenu__OnYoutubeClick (Menu_FollowUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_FollowUsMenu__OnYoutubeClick(Menu_FollowUsMenu_o *__this,MethodInfo *method)

{
  MethodInfo *in_x2;
  
  if ((bRam000000000205a680 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_13059);
    bRam000000000205a680 = 1;
  }
  Menu_FollowUsMenu__OpenUrl(__this,_StringLiteral_13059,in_x2);
  return;
}



// ===== Menu.FollowUsMenu$$OnResumeClick  @ VA 0xEA8580 (file offset 0xEA4580)
// il2cpp signature: void Menu_FollowUsMenu__OnResumeClick (Menu_FollowUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_FollowUsMenu__OnResumeClick(Menu_FollowUsMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  
  if ((bRam000000000205a681 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    bRam000000000205a681 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0c9 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    cRam000000000205a0c9 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_SettingsManager_TypeInfo,method);
  }
  if ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8) !=
      (SettingsManager_o *)0x0) {
    SettingsManager__set_FollowUsActive
              ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8),false,
               (MethodInfo *)0x0);
    __this_00 = UnityEngine_Component__get_gameObject
                          ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
    if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.FollowUsMenu.<ShowThanksWindow>d__21$$.ctor  @ VA 0xEA8638 (file offset 0xEA4638)
// il2cpp signature: void Menu_FollowUsMenu__ShowThanksWindow_d__21___ctor (Menu_FollowUsMenu__ShowThanksWindow_d__21_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_FollowUsMenu_<ShowThanksWindow>d__21___ctor
               (Menu_FollowUsMenu__ShowThanksWindow_d__21_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Menu.FollowUsMenu$$AddCoins  @ VA 0xEA8660 (file offset 0xEA4660)
// il2cpp signature: void Menu_FollowUsMenu__AddCoins (Menu_FollowUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_FollowUsMenu__AddCoins(Menu_FollowUsMenu_o *__this,MethodInfo *method)

{
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  long lVar1;
  EventManager_o *__this_00;
  
  if ((bRam000000000205a684 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    bRam000000000205a684 = 1;
    method = extraout_x1;
  }
  if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eddb00,method);
    method = extraout_x1_00;
  }
  if (cRam000000000205a0d0 == '\0') {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    cRam000000000205a0d0 = '\x01';
    method = extraout_x1_01;
  }
  if (*(int *)(_DAT_01eddb00 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_DAT_01eddb00,method);
  }
  if ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8) !=
      (GeneralProgressManager_o *)0x0) {
    GeneralProgressManager__AddCoins
              ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8),0x32,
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
    __this_00 = (EventManager_o *)**(undefined8 **)(_DAT_01edd5a0 + 0xb8);
    if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
    }
    lVar1 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
    if ((lVar1 != 0) && (__this_00 != (EventManager_o *)0x0)) {
      EventManager__SendEvent(__this_00,*(System_String_o **)(lVar1 + 0xd8),(MethodInfo *)0x0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.FollowUsMenu$$.ctor  @ VA 0xEA87A4 (file offset 0xEA47A4)
// il2cpp signature: void Menu_FollowUsMenu___ctor (Menu_FollowUsMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_FollowUsMenu___ctor(Menu_FollowUsMenu_o *__this,MethodInfo *method)

{
  System_Collections_Generic_List_string__o *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a685 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_System_Collections_Generic_List<string>__ctor__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed9380);
    bRam000000000205a685 = 1;
    method = extraout_x1;
  }
  __this_00 = (System_Collections_Generic_List_string__o *)
              il2cpp_codegen_object_new(_DAT_01ed9380,method);
  System_Collections_Generic_List<__Il2CppFullySharedGenericType>___ctor
            ((System_Collections_Generic_List_T__o *)__this_00,
             _Method_System_Collections_Generic_List<string>__ctor__);
  (__this->fields).openedUrls = __this_00;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Menu.FollowUsMenu.<ShowThanksWindow>d__21$$System.IDisposable.Dispose  @ VA 0xEA8820 (file offset 0xEA4820)
// il2cpp signature: void Menu_FollowUsMenu__ShowThanksWindow_d__21__System_IDisposable_Dispose (Menu_FollowUsMenu__ShowThanksWindow_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_FollowUsMenu_<ShowThanksWindow>d__21__System_IDisposable_Dispose
               (Menu_FollowUsMenu__ShowThanksWindow_d__21_o *__this,MethodInfo *method)

{
  return;
}



// ===== Menu.FollowUsMenu.<ShowThanksWindow>d__21$$MoveNext  @ VA 0xEA8824 (file offset 0xEA4824)
// il2cpp signature: bool Menu_FollowUsMenu__ShowThanksWindow_d__21__MoveNext (Menu_FollowUsMenu__ShowThanksWindow_d__21_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Menu_FollowUsMenu_<ShowThanksWindow>d__21__MoveNext
               (Menu_FollowUsMenu__ShowThanksWindow_d__21_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *pUVar2;
  Menu_FollowUsMenu_o *__this_00;
  UnityEngine_WaitForSecondsRealtime_o *__this_01;
  MethodInfo *method_00;
  Menu_FollowUsMenu_o *pMVar3;
  float time;
  
  if ((bRam000000000205a686 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a686 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pMVar3 = (__this->fields).__4__this;
  if (iVar1 != 0) {
    if (iVar1 == 1) {
      (__this->fields).__1__state = -1;
      if ((pMVar3 == (Menu_FollowUsMenu_o *)0x0) ||
         (pUVar2 = (pMVar3->fields).thanksWindow, pUVar2 == (UnityEngine_GameObject_o *)0x0))
      goto LAB_00ea8964;
      UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
      Menu_FollowUsMenu__AddCoins(__this_00,method_00);
    }
LAB_00ea8948:
    return iVar1 == 0;
  }
  (__this->fields).__1__state = -1;
  if ((pMVar3 != (Menu_FollowUsMenu_o *)0x0) &&
     (pUVar2 = (pMVar3->fields).thanksWindow, pUVar2 != (UnityEngine_GameObject_o *)0x0)) {
    UnityEngine_GameObject__SetActive(pUVar2,true,(MethodInfo *)0x0);
    if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (cRam000000000205a0c9 == '\0') {
      il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
      cRam000000000205a0c9 = '\x01';
    }
    if (*(int *)(_SettingsManager_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    if (**(long **)(_SettingsManager_TypeInfo + 0xb8) != 0) {
      time = *(float *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x28);
      __this_01 = (UnityEngine_WaitForSecondsRealtime_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
      UnityEngine_WaitForSecondsRealtime___ctor(__this_01,time,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_01;
      (__this->fields).__1__state = 1;
      goto LAB_00ea8948;
    }
  }
LAB_00ea8964:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.FollowUsMenu.<ShowThanksWindow>d__21$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xEA8968 (file offset 0xEA4968)
// il2cpp signature: Il2CppObject* Menu_FollowUsMenu__ShowThanksWindow_d__21__System_Collections_Generic_IEnumerator_System_Object__get_Current (Menu_FollowUsMenu__ShowThanksWindow_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Menu_FollowUsMenu_<ShowThanksWindow>d__21__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Menu_FollowUsMenu__ShowThanksWindow_d__21_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Menu.FollowUsMenu.<ShowThanksWindow>d__21$$System.Collections.IEnumerator.Reset  @ VA 0xEA8970 (file offset 0xEA4970)
// il2cpp signature: void Menu_FollowUsMenu__ShowThanksWindow_d__21__System_Collections_IEnumerator_Reset (Menu_FollowUsMenu__ShowThanksWindow_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_FollowUsMenu_<ShowThanksWindow>d__21__System_Collections_IEnumerator_Reset
               (Menu_FollowUsMenu__ShowThanksWindow_d__21_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_Menu_FollowUsMenu_<ShowThanksWindow>d__21_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Menu.FollowUsMenu.<ShowThanksWindow>d__21$$System.Collections.IEnumerator.get_Current  @ VA 0xEA89A8 (file offset 0xEA49A8)
// il2cpp signature: Il2CppObject* Menu_FollowUsMenu__ShowThanksWindow_d__21__System_Collections_IEnumerator_get_Current (Menu_FollowUsMenu__ShowThanksWindow_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Menu_FollowUsMenu_<ShowThanksWindow>d__21__System_Collections_IEnumerator_get_Current
          (Menu_FollowUsMenu__ShowThanksWindow_d__21_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


