// Ghidra 11.4.2 decompilation of IL2CPP class Menu.SpecialOrderMenu from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== Menu.SpecialOrderMenu$$get_Player  @ VA 0xEA8AB0 (file offset 0xEA4AB0)
// il2cpp signature: Player_o* Menu_SpecialOrderMenu__get_Player (Menu_SpecialOrderMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Player_o * Menu_SpecialOrderMenu__get_Player(Menu_SpecialOrderMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  
  if ((bRam000000000205a688 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a688 = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[3].monitor != (void *)0x0)) {
    return *(Player_o **)((long)pIVar1[3].monitor + 0x18);
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.SpecialOrderMenu$$OnApplicationQuit  @ VA 0xEA8B08 (file offset 0xEA4B08)
// il2cpp signature: void Menu_SpecialOrderMenu__OnApplicationQuit (Menu_SpecialOrderMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu__OnApplicationQuit(Menu_SpecialOrderMenu_o *__this,MethodInfo *method)

{
  (__this->fields)._isQuitting = true;
  return;
}



// ===== Menu.SpecialOrderMenu$$OnEnable  @ VA 0xEA8B14 (file offset 0xEA4B14)
// il2cpp signature: void Menu_SpecialOrderMenu__OnEnable (Menu_SpecialOrderMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu__OnEnable(Menu_SpecialOrderMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  IapManager_OnSuccessPurchase_o *value;
  IapManager_OnFailedPurchase_o *value_00;
  Menu_SpecialOrderMenu_o *__this_00;
  Player_o *x;
  System_Collections_IEnumerator_o *pSVar3;
  UnityEngine_UI_Button_o *__this_01;
  MethodInfo *method_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *method_01;
  MethodInfo *method_02;
  Il2CppClass *pIVar4;
  
  if ((bRam000000000205a689 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnFailedPurchase_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnSuccessPurchase_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Menu_SpecialOrderMenu_OnPurchaseFailed__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_Menu_SpecialOrderMenu_OnPurchaseNonConsumable__);
    bRam000000000205a689 = 1;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar2 != (Il2CppObject *)0x0) {
    pIVar4 = pIVar2[3].klass;
    value = (IapManager_OnSuccessPurchase_o *)
            il2cpp_codegen_object_new(_IapManager_OnSuccessPurchase_TypeInfo);
    IapManager_OnSuccessPurchase___ctor();
    if (pIVar4 != (Il2CppClass *)0x0) {
      IapManager__add_OnPurchaseNonConsumable((IapManager_o *)pIVar4,value,(MethodInfo *)0x0);
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (pIVar2 != (Il2CppObject *)0x0) {
        pIVar4 = pIVar2[3].klass;
        value_00 = (IapManager_OnFailedPurchase_o *)
                   il2cpp_codegen_object_new(_IapManager_OnFailedPurchase_TypeInfo);
        IapManager_OnFailedPurchase___ctor();
        if (pIVar4 != (Il2CppClass *)0x0) {
          IapManager__add_PurchaseFailed((IapManager_o *)pIVar4,value_00,(MethodInfo *)0x0);
          x = Menu_SpecialOrderMenu__get_Player(__this_00,method_00);
          if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
          }
          bVar1 = UnityEngine_Object__op_Inequality
                            ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0
                            );
          method_01 = extraout_x1;
          if (bVar1) {
            pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
            if ((pIVar2 == (Il2CppObject *)0x0) ||
               ((PlayerManager_o *)pIVar2[3].monitor == (PlayerManager_o *)0x0)) goto LAB_00ea8cd8;
            PlayerManager__SetActiveOnlyCamera
                      ((PlayerManager_o *)pIVar2[3].monitor,false,(MethodInfo *)0x0);
            method_01 = extraout_x1_00;
          }
          if ((__this->fields)._priceIsExists == false) {
            pSVar3 = Menu_SpecialOrderMenu__TryGetPriceFromStore(__this,method_01);
            UnityEngine_MonoBehaviour__StartCoroutine
                      ((UnityEngine_MonoBehaviour_o *)__this,pSVar3,(MethodInfo *)0x0);
          }
          __this_01 = (__this->fields).buyButton;
          if (__this_01 != (UnityEngine_UI_Button_o *)0x0) {
            UnityEngine_UI_Selectable__set_interactable
                      ((UnityEngine_UI_Selectable_o *)__this_01,(__this->fields)._priceIsExists,
                       (MethodInfo *)0x0);
            pSVar3 = Menu_SpecialOrderMenu__StartTimer(__this,method_02);
            UnityEngine_MonoBehaviour__StartCoroutine
                      ((UnityEngine_MonoBehaviour_o *)__this,pSVar3,(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
LAB_00ea8cd8:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.SpecialOrderMenu$$TryGetPriceFromStore  @ VA 0xEA8CDC (file offset 0xEA4CDC)
// il2cpp signature: System_Collections_IEnumerator_o* Menu_SpecialOrderMenu__TryGetPriceFromStore (Menu_SpecialOrderMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
Menu_SpecialOrderMenu__TryGetPriceFromStore(Menu_SpecialOrderMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a68e & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Menu_SpecialOrderMenu_<TryGetPriceFromStore>d__20_TypeInfo);
    bRam000000000205a68e = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new
                        (_Menu_SpecialOrderMenu_<TryGetPriceFromStore>d__20_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Menu.SpecialOrderMenu$$StartTimer  @ VA 0xEA8D3C (file offset 0xEA4D3C)
// il2cpp signature: System_Collections_IEnumerator_o* Menu_SpecialOrderMenu__StartTimer (Menu_SpecialOrderMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
Menu_SpecialOrderMenu__StartTimer(Menu_SpecialOrderMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *__this_00;
  MethodInfo *extraout_x1;
  
  if ((bRam000000000205a68f & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Menu_SpecialOrderMenu_<StartTimer>d__21_TypeInfo);
    bRam000000000205a68f = 1;
    method = extraout_x1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_Menu_SpecialOrderMenu_<StartTimer>d__21_TypeInfo,method);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[2].klass = (Il2CppClass *)__this;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Menu.SpecialOrderMenu$$OnDisable  @ VA 0xEA8D9C (file offset 0xEA4D9C)
// il2cpp signature: void Menu_SpecialOrderMenu__OnDisable (Menu_SpecialOrderMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu__OnDisable(Menu_SpecialOrderMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  Il2CppObject *pIVar2;
  IapManager_OnSuccessPurchase_o *value;
  IapManager_OnFailedPurchase_o *value_00;
  Menu_SpecialOrderMenu_o *__this_00;
  Player_o *x;
  MethodInfo *method_00;
  Il2CppClass *pIVar3;
  
  if ((bRam000000000205a68a & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnFailedPurchase_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&IapManager_OnSuccessPurchase_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Menu_SpecialOrderMenu_OnPurchaseFailed__);
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_Menu_SpecialOrderMenu_OnPurchaseNonConsumable__);
    bRam000000000205a68a = 1;
  }
  if ((__this->fields)._isQuitting != false) {
    return;
  }
  pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if (pIVar2 != (Il2CppObject *)0x0) {
    pIVar3 = pIVar2[3].klass;
    value = (IapManager_OnSuccessPurchase_o *)
            il2cpp_codegen_object_new(_IapManager_OnSuccessPurchase_TypeInfo);
    IapManager_OnSuccessPurchase___ctor();
    if (pIVar3 != (Il2CppClass *)0x0) {
      IapManager__remove_OnPurchaseNonConsumable((IapManager_o *)pIVar3,value,(MethodInfo *)0x0);
      pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
      if (pIVar2 != (Il2CppObject *)0x0) {
        pIVar3 = pIVar2[3].klass;
        value_00 = (IapManager_OnFailedPurchase_o *)
                   il2cpp_codegen_object_new(_IapManager_OnFailedPurchase_TypeInfo);
        IapManager_OnFailedPurchase___ctor();
        if (pIVar3 != (Il2CppClass *)0x0) {
          IapManager__remove_PurchaseFailed((IapManager_o *)pIVar3,value_00,(MethodInfo *)0x0);
          x = Menu_SpecialOrderMenu__get_Player(__this_00,method_00);
          if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
          }
          bVar1 = UnityEngine_Object__op_Inequality
                            ((UnityEngine_Object_o *)x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0
                            );
          if (!bVar1) {
            return;
          }
          pIVar2 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
          if ((pIVar2 != (Il2CppObject *)0x0) &&
             ((PlayerManager_o *)pIVar2[3].monitor != (PlayerManager_o *)0x0)) {
            PlayerManager__SetActiveOnlyCamera
                      ((PlayerManager_o *)pIVar2[3].monitor,true,(MethodInfo *)0x0);
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.SpecialOrderMenu$$Start  @ VA 0xEA8F30 (file offset 0xEA4F30)
// il2cpp signature: void Menu_SpecialOrderMenu__Start (Menu_SpecialOrderMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu__Start(Menu_SpecialOrderMenu_o *__this,MethodInfo *method)

{
  UnityEngine_Events_UnityAction_o *pUVar1;
  MethodInfo *extraout_x1;
  UnityEngine_UI_Button_o *pUVar2;
  UnityEngine_Events_UnityEvent_o *pUVar3;
  
  if ((bRam000000000205a68b & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Menu_SpecialOrderMenu_Close__);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Menu_SpecialOrderMenu_OnBuyButtonClick__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_Events_UnityAction_TypeInfo);
    bRam000000000205a68b = 1;
    method = extraout_x1;
  }
  pUVar2 = (__this->fields).buyButton;
  if (pUVar2 != (UnityEngine_UI_Button_o *)0x0) {
    pUVar3 = (UnityEngine_Events_UnityEvent_o *)(pUVar2->fields).m_OnClick;
    pUVar1 = (UnityEngine_Events_UnityAction_o *)
             il2cpp_codegen_object_new(_UnityEngine_Events_UnityAction_TypeInfo,method);
    UnityEngine_Events_UnityAction___ctor();
    if (pUVar3 != (UnityEngine_Events_UnityEvent_o *)0x0) {
      UnityEngine_Events_UnityEvent__AddListener(pUVar3,pUVar1,(MethodInfo *)0x0);
      pUVar2 = (__this->fields).refuseButton;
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
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.SpecialOrderMenu$$OnBuyButtonClick  @ VA 0xEA9018 (file offset 0xEA5018)
// il2cpp signature: void Menu_SpecialOrderMenu__OnBuyButtonClick (Menu_SpecialOrderMenu_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu__OnBuyButtonClick(Menu_SpecialOrderMenu_o *__this,MethodInfo *method)

{
  Il2CppObject *pIVar1;
  
  if ((bRam000000000205a68c & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    bRam000000000205a68c = 1;
  }
  pIVar1 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
  if ((pIVar1 != (Il2CppObject *)0x0) && (pIVar1[3].klass != (Il2CppClass *)0x0)) {
    IapManager__BuyProduct
              ((IapManager_o *)pIVar1[3].klass,(__this->fields)._product,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.SpecialOrderMenu$$OnPurchaseNonConsumable  @ VA 0xEA9078 (file offset 0xEA5078)
// il2cpp signature: void Menu_SpecialOrderMenu__OnPurchaseNonConsumable (Menu_SpecialOrderMenu_o* __this, int32_t product, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu__OnPurchaseNonConsumable
               (Menu_SpecialOrderMenu_o *__this,int32_t product,MethodInfo *method)

{
  System_Collections_IEnumerator_o *routine;
  MethodInfo *in_x3;
  
  if ((__this->fields)._product == product) {
    routine = Menu_SpecialOrderMenu__ShowWindow(__this,(__this->fields).successWindow,10000,in_x3);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== Menu.SpecialOrderMenu$$ShowWindow  @ VA 0xEA90B0 (file offset 0xEA50B0)
// il2cpp signature: System_Collections_IEnumerator_o* Menu_SpecialOrderMenu__ShowWindow (Menu_SpecialOrderMenu_o* __this, UnityEngine_GameObject_o* window, int32_t coins, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_Collections_IEnumerator_o *
Menu_SpecialOrderMenu__ShowWindow
          (Menu_SpecialOrderMenu_o *__this,UnityEngine_GameObject_o *window,int32_t coins,
          MethodInfo *method)

{
  Il2CppObject *__this_00;
  
  if ((bRam000000000205a68d & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&Menu_SpecialOrderMenu_<ShowWindow>d__19_TypeInfo);
    bRam000000000205a68d = 1;
  }
  __this_00 = (Il2CppObject *)
              il2cpp_codegen_object_new(_Menu_SpecialOrderMenu_<ShowWindow>d__19_TypeInfo);
  System_Object___ctor(__this_00,(MethodInfo *)0x0);
  *(undefined4 *)&__this_00[1].klass = 0;
  __this_00[3].klass = (Il2CppClass *)__this;
  __this_00[2].klass = (Il2CppClass *)window;
  *(int32_t *)&__this_00[2].monitor = coins;
  return (System_Collections_IEnumerator_o *)__this_00;
}



// ===== Menu.SpecialOrderMenu$$OnPurchaseFailed  @ VA 0xEA9128 (file offset 0xEA5128)
// il2cpp signature: void Menu_SpecialOrderMenu__OnPurchaseFailed (Menu_SpecialOrderMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu__OnPurchaseFailed(Menu_SpecialOrderMenu_o *__this,MethodInfo *method)

{
  bool bVar1;
  UnityEngine_GameObject_o *__this_00;
  System_Collections_IEnumerator_o *routine;
  MethodInfo *in_x3;
  
  __this_00 = UnityEngine_Component__get_gameObject
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 == (UnityEngine_GameObject_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  bVar1 = UnityEngine_GameObject__get_activeSelf(__this_00,(MethodInfo *)0x0);
  if (bVar1) {
    routine = Menu_SpecialOrderMenu__ShowWindow(__this,(__this->fields).errorWindow,0,in_x3);
    UnityEngine_MonoBehaviour__StartCoroutine
              ((UnityEngine_MonoBehaviour_o *)__this,routine,(MethodInfo *)0x0);
    return;
  }
  return;
}



// ===== Menu.SpecialOrderMenu.<ShowWindow>d__19$$.ctor  @ VA 0xEA9178 (file offset 0xEA5178)
// il2cpp signature: void Menu_SpecialOrderMenu__ShowWindow_d__19___ctor (Menu_SpecialOrderMenu__ShowWindow_d__19_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu_<ShowWindow>d__19___ctor
               (Menu_SpecialOrderMenu__ShowWindow_d__19_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Menu.SpecialOrderMenu.<TryGetPriceFromStore>d__20$$.ctor  @ VA 0xEA91A0 (file offset 0xEA51A0)
// il2cpp signature: void Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20___ctor (Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu_<TryGetPriceFromStore>d__20___ctor
               (Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Menu.SpecialOrderMenu.<StartTimer>d__21$$.ctor  @ VA 0xEA91C8 (file offset 0xEA51C8)
// il2cpp signature: void Menu_SpecialOrderMenu__StartTimer_d__21___ctor (Menu_SpecialOrderMenu__StartTimer_d__21_o* __this, int32_t __1__state, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu_<StartTimer>d__21___ctor
               (Menu_SpecialOrderMenu__StartTimer_d__21_o *__this,int32_t __1__state,
               MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  (__this->fields).__1__state = __1__state;
  return;
}



// ===== Menu.SpecialOrderMenu$$FormatTimer  @ VA 0xEA91F0 (file offset 0xEA51F0)
// il2cpp signature: System_String_o* Menu_SpecialOrderMenu__FormatTimer (Menu_SpecialOrderMenu_o* __this, System_TimeSpan_o time, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o *
Menu_SpecialOrderMenu__FormatTimer
          (Menu_SpecialOrderMenu_o *__this,System_TimeSpan_o time,MethodInfo *method)

{
  uint uVar1;
  int32_t iVar2;
  System_String_o *pSVar3;
  System_String_o *pSVar4;
  System_String_o *pSVar5;
  System_String_array *values;
  int32_t iStack_3c;
  System_TimeSpan_Fields SStack_38;
  
  SStack_38 = time.fields._ticks;
  if ((bRam000000000205a690 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edb1d8);
    il2cpp_codegen_initialize_runtime_metadata(&System_TimeSpan_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1540);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_1026);
    bRam000000000205a690 = 1;
  }
  iStack_3c = 0;
  if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  iVar2 = System_TimeSpan__get_Hours((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
  if (iVar2 < 10) {
    if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    iStack_3c = System_TimeSpan__get_Hours((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
    pSVar3 = System_Int32__ToString((int32_t)&iStack_3c,(MethodInfo *)0x0);
    pSVar3 = System_String__Concat(_StringLiteral_1026,pSVar3,(MethodInfo *)0x0);
  }
  else {
    if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    iStack_3c = System_TimeSpan__get_Hours((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
    pSVar3 = System_Int32__ToString((int32_t)&iStack_3c,(MethodInfo *)0x0);
  }
  if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  iVar2 = System_TimeSpan__get_Minutes((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
  if (iVar2 < 10) {
    if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    iStack_3c = System_TimeSpan__get_Minutes((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
    pSVar4 = System_Int32__ToString((int32_t)&iStack_3c,(MethodInfo *)0x0);
    pSVar4 = System_String__Concat(_StringLiteral_1026,pSVar4,(MethodInfo *)0x0);
  }
  else {
    if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    iStack_3c = System_TimeSpan__get_Minutes((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
    pSVar4 = System_Int32__ToString((int32_t)&iStack_3c,(MethodInfo *)0x0);
  }
  if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  iVar2 = System_TimeSpan__get_Seconds((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
  if (iVar2 < 10) {
    if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    iStack_3c = System_TimeSpan__get_Seconds((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
    pSVar5 = System_Int32__ToString((int32_t)&iStack_3c,(MethodInfo *)0x0);
    pSVar5 = System_String__Concat(_StringLiteral_1026,pSVar5,(MethodInfo *)0x0);
  }
  else {
    if (*(int *)(_System_TimeSpan_TypeInfo + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    iStack_3c = System_TimeSpan__get_Seconds((System_TimeSpan_o)&SStack_38,(MethodInfo *)0x0);
    pSVar5 = System_Int32__ToString((int32_t)&iStack_3c,(MethodInfo *)0x0);
  }
  values = (System_String_array *)il2cpp_codegen_array_new(_DAT_01edb1d8,5);
  if (values != (System_String_array *)0x0) {
    uVar1 = (uint)values->max_length;
    if ((uVar1 != 0) && (values->m_Items[0] = pSVar3, uVar1 != 1)) {
      values->m_Items[1] = _StringLiteral_1540;
      if ((2 < uVar1) &&
         ((values->m_Items[2] = pSVar4, uVar1 != 3 &&
          (values->m_Items[3] = _StringLiteral_1540, 4 < uVar1)))) {
        values->m_Items[4] = pSVar5;
        pSVar3 = System_String__Concat(values,(MethodInfo *)0x0);
        return pSVar3;
      }
    }
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_index_out_of_range_exception();
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.SpecialOrderMenu$$Close  @ VA 0xEA94A0 (file offset 0xEA54A0)
// il2cpp signature: void Menu_SpecialOrderMenu__Close (Menu_SpecialOrderMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu__Close(Menu_SpecialOrderMenu_o *__this,MethodInfo *method)

{
  UnityEngine_GameObject_o *__this_00;
  
  __this_00 = UnityEngine_Component__get_gameObject
                        ((UnityEngine_Component_o *)__this,(MethodInfo *)0x0);
  if (__this_00 != (UnityEngine_GameObject_o *)0x0) {
    UnityEngine_GameObject__SetActive(__this_00,false,(MethodInfo *)0x0);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.SpecialOrderMenu$$.ctor  @ VA 0xEA94C4 (file offset 0xEA54C4)
// il2cpp signature: void Menu_SpecialOrderMenu___ctor (Menu_SpecialOrderMenu_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu___ctor(Menu_SpecialOrderMenu_o *__this,MethodInfo *method)

{
  (__this->fields)._product = 0xd;
  UnityEngine_MonoBehaviour___ctor((UnityEngine_MonoBehaviour_o *)__this,(MethodInfo *)0x0);
  return;
}



// ===== Menu.SpecialOrderMenu.<ShowWindow>d__19$$System.IDisposable.Dispose  @ VA 0xEA94D4 (file offset 0xEA54D4)
// il2cpp signature: void Menu_SpecialOrderMenu__ShowWindow_d__19__System_IDisposable_Dispose (Menu_SpecialOrderMenu__ShowWindow_d__19_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu_<ShowWindow>d__19__System_IDisposable_Dispose
               (Menu_SpecialOrderMenu__ShowWindow_d__19_o *__this,MethodInfo *method)

{
  return;
}



// ===== Menu.SpecialOrderMenu.<ShowWindow>d__19$$MoveNext  @ VA 0xEA94D8 (file offset 0xEA54D8)
// il2cpp signature: bool Menu_SpecialOrderMenu__ShowWindow_d__19__MoveNext (Menu_SpecialOrderMenu__ShowWindow_d__19_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Menu_SpecialOrderMenu_<ShowWindow>d__19__MoveNext
               (Menu_SpecialOrderMenu__ShowWindow_d__19_o *__this,MethodInfo *method)

{
  int iVar1;
  UnityEngine_GameObject_o *pUVar2;
  UnityEngine_WaitForSecondsRealtime_o *__this_00;
  MethodInfo *method_00;
  long lVar3;
  EventManager_o *__this_01;
  Menu_SpecialOrderMenu_o *__this_02;
  float time;
  
  if ((bRam000000000205a691 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddb00);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a691 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  if (iVar1 == 0) {
    pUVar2 = (__this->fields).window;
    (__this->fields).__1__state = -1;
    if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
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
        time = *(float *)(**(long **)(_SettingsManager_TypeInfo + 0xb8) + 0x20);
        __this_00 = (UnityEngine_WaitForSecondsRealtime_o *)
                    il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
        UnityEngine_WaitForSecondsRealtime___ctor(__this_00,time,(MethodInfo *)0x0);
        (__this->fields).__2__current = (Il2CppObject *)__this_00;
        (__this->fields).__1__state = 1;
        goto LAB_00ea9724;
      }
    }
  }
  else {
    if (iVar1 != 1) {
LAB_00ea9724:
      return iVar1 == 0;
    }
    pUVar2 = (__this->fields).window;
    __this_02 = (__this->fields).__4__this;
    (__this->fields).__1__state = -1;
    if (pUVar2 != (UnityEngine_GameObject_o *)0x0) {
      UnityEngine_GameObject__SetActive(pUVar2,false,(MethodInfo *)0x0);
      if ((__this->fields).coins < 1) goto LAB_00ea9724;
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
        GeneralProgressManager__AddCoins
                  ((GeneralProgressManager_o *)**(undefined8 **)(_DAT_01eddb00 + 0xb8),
                   (__this->fields).coins,(MethodInfo *)0x0);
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
        lVar3 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 0x10);
        if (((lVar3 != 0) && (__this_01 != (EventManager_o *)0x0)) &&
           (EventManager__SendEvent(__this_01,*(System_String_o **)(lVar3 + 0xd8),(MethodInfo *)0x0)
           , __this_02 != (Menu_SpecialOrderMenu_o *)0x0)) {
          Menu_SpecialOrderMenu__Close(__this_02,method_00);
          goto LAB_00ea9724;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.SpecialOrderMenu.<ShowWindow>d__19$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xEA9744 (file offset 0xEA5744)
// il2cpp signature: Il2CppObject* Menu_SpecialOrderMenu__ShowWindow_d__19__System_Collections_Generic_IEnumerator_System_Object__get_Current (Menu_SpecialOrderMenu__ShowWindow_d__19_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Menu_SpecialOrderMenu_<ShowWindow>d__19__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Menu_SpecialOrderMenu__ShowWindow_d__19_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Menu.SpecialOrderMenu.<ShowWindow>d__19$$System.Collections.IEnumerator.Reset  @ VA 0xEA974C (file offset 0xEA574C)
// il2cpp signature: void Menu_SpecialOrderMenu__ShowWindow_d__19__System_Collections_IEnumerator_Reset (Menu_SpecialOrderMenu__ShowWindow_d__19_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu_<ShowWindow>d__19__System_Collections_IEnumerator_Reset
               (Menu_SpecialOrderMenu__ShowWindow_d__19_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_Menu_SpecialOrderMenu_<ShowWindow>d__19_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Menu.SpecialOrderMenu.<ShowWindow>d__19$$System.Collections.IEnumerator.get_Current  @ VA 0xEA9784 (file offset 0xEA5784)
// il2cpp signature: Il2CppObject* Menu_SpecialOrderMenu__ShowWindow_d__19__System_Collections_IEnumerator_get_Current (Menu_SpecialOrderMenu__ShowWindow_d__19_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Menu_SpecialOrderMenu_<ShowWindow>d__19__System_Collections_IEnumerator_get_Current
          (Menu_SpecialOrderMenu__ShowWindow_d__19_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Menu.SpecialOrderMenu.<StartTimer>d__21$$System.IDisposable.Dispose  @ VA 0xEA978C (file offset 0xEA578C)
// il2cpp signature: void Menu_SpecialOrderMenu__StartTimer_d__21__System_IDisposable_Dispose (Menu_SpecialOrderMenu__StartTimer_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu_<StartTimer>d__21__System_IDisposable_Dispose
               (Menu_SpecialOrderMenu__StartTimer_d__21_o *__this,MethodInfo *method)

{
  return;
}



// ===== Menu.SpecialOrderMenu.<StartTimer>d__21$$MoveNext  @ VA 0xEA9790 (file offset 0xEA5790)
// il2cpp signature: bool Menu_SpecialOrderMenu__StartTimer_d__21__MoveNext (Menu_SpecialOrderMenu__StartTimer_d__21_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Menu_SpecialOrderMenu_<StartTimer>d__21__MoveNext
               (Menu_SpecialOrderMenu__StartTimer_d__21_o *__this,MethodInfo *method)

{
  int iVar1;
  bool bVar2;
  System_DateTime_o SVar3;
  System_DateTime_o t2;
  System_TimeSpan_o time;
  System_String_o *pSVar4;
  UnityEngine_WaitForSecondsRealtime_o *__this_00;
  MethodInfo *extraout_x1;
  MethodInfo *extraout_x1_00;
  MethodInfo *extraout_x1_01;
  MethodInfo *method_00;
  System_DateTime_o *__this_01;
  UnityEngine_UI_Text_o *pUVar5;
  Menu_SpecialOrderMenu_o *pMVar6;
  System_DateTime_Fields SStack_38;
  
  if ((bRam000000000205a692 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edcde0);
    il2cpp_codegen_initialize_runtime_metadata(&SettingsManager_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    bRam000000000205a692 = 1;
    method = extraout_x1;
  }
  iVar1 = (__this->fields).__1__state;
  pMVar6 = (__this->fields).__4__this;
  SStack_38._dateData = 0;
  if (iVar1 == 1) {
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    (__this->fields).__1__state = -1;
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
    if ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8) ==
        (SettingsManager_o *)0x0) goto LAB_00ea998c;
    SStack_38._dateData =
         (uint64_t)
         SettingsManager__GetStartSpecialOffer
                   ((SettingsManager_o *)**(undefined8 **)(_SettingsManager_TypeInfo + 0xb8),
                    (MethodInfo *)0x0);
    if (*(int *)(_DAT_01edcde0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edcde0);
    }
    SVar3 = System_DateTime__AddHours((System_DateTime_o)&SStack_38,24.0,(MethodInfo *)0x0);
    (__this->fields)._endOffer_5__2.fields._dateData = (uint64_t)SVar3.fields._dateData;
    SVar3 = System_DateTime__get_Now((MethodInfo *)0x0);
    bVar2 = System_DateTime__op_GreaterThan
                      (SVar3,(System_DateTime_o)(__this->fields)._endOffer_5__2.fields._dateData,
                       (MethodInfo *)0x0);
    if (bVar2) {
      return false;
    }
  }
  __this_01 = &(__this->fields)._endOffer_5__2;
  SVar3.fields._dateData = (System_DateTime_Fields)(__this_01->fields)._dateData;
  if (*(int *)(_DAT_01edcde0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  t2 = System_DateTime__get_Now((MethodInfo *)0x0);
  bVar2 = System_DateTime__op_GreaterThan(SVar3,t2,(MethodInfo *)0x0);
  if (!bVar2) {
    return false;
  }
  if (*(int *)(_DAT_01edcde0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  SVar3 = System_DateTime__get_Now((MethodInfo *)0x0);
  method_00 = (MethodInfo *)0x0;
  time = System_DateTime__Subtract((System_DateTime_o)__this_01,SVar3,(MethodInfo *)0x0);
  if (pMVar6 != (Menu_SpecialOrderMenu_o *)0x0) {
    pUVar5 = (pMVar6->fields).timer;
    pSVar4 = Menu_SpecialOrderMenu__FormatTimer
                       ((Menu_SpecialOrderMenu_o *)time.fields._ticks,
                        (System_TimeSpan_o)time.fields._ticks,method_00);
    if (pUVar5 != (UnityEngine_UI_Text_o *)0x0) {
      (*(pUVar5->klass->vtable)._75_set_text.methodPtr)
                (pUVar5,pSVar4,(pUVar5->klass->vtable)._75_set_text.method);
      __this_00 = (UnityEngine_WaitForSecondsRealtime_o *)
                  il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
      UnityEngine_WaitForSecondsRealtime___ctor(__this_00,1.0,(MethodInfo *)0x0);
      (__this->fields).__2__current = (Il2CppObject *)__this_00;
      (__this->fields).__1__state = 1;
      return true;
    }
  }
LAB_00ea998c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.SpecialOrderMenu.<StartTimer>d__21$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xEA9990 (file offset 0xEA5990)
// il2cpp signature: Il2CppObject* Menu_SpecialOrderMenu__StartTimer_d__21__System_Collections_Generic_IEnumerator_System_Object__get_Current (Menu_SpecialOrderMenu__StartTimer_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Menu_SpecialOrderMenu_<StartTimer>d__21__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Menu_SpecialOrderMenu__StartTimer_d__21_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Menu.SpecialOrderMenu.<StartTimer>d__21$$System.Collections.IEnumerator.Reset  @ VA 0xEA9998 (file offset 0xEA5998)
// il2cpp signature: void Menu_SpecialOrderMenu__StartTimer_d__21__System_Collections_IEnumerator_Reset (Menu_SpecialOrderMenu__StartTimer_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu_<StartTimer>d__21__System_Collections_IEnumerator_Reset
               (Menu_SpecialOrderMenu__StartTimer_d__21_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_Menu_SpecialOrderMenu_<StartTimer>d__21_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Menu.SpecialOrderMenu.<StartTimer>d__21$$System.Collections.IEnumerator.get_Current  @ VA 0xEA99D0 (file offset 0xEA59D0)
// il2cpp signature: Il2CppObject* Menu_SpecialOrderMenu__StartTimer_d__21__System_Collections_IEnumerator_get_Current (Menu_SpecialOrderMenu__StartTimer_d__21_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Menu_SpecialOrderMenu_<StartTimer>d__21__System_Collections_IEnumerator_get_Current
          (Menu_SpecialOrderMenu__StartTimer_d__21_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Menu.SpecialOrderMenu.<TryGetPriceFromStore>d__20$$System.IDisposable.Dispose  @ VA 0xEA99D8 (file offset 0xEA59D8)
// il2cpp signature: void Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20__System_IDisposable_Dispose (Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu_<TryGetPriceFromStore>d__20__System_IDisposable_Dispose
               (Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20_o *__this,MethodInfo *method)

{
  return;
}



// ===== Menu.SpecialOrderMenu.<TryGetPriceFromStore>d__20$$MoveNext  @ VA 0xEA99DC (file offset 0xEA59DC)
// il2cpp signature: bool Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20__MoveNext (Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20_o* __this, const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool Menu_SpecialOrderMenu_<TryGetPriceFromStore>d__20__MoveNext
               (Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20_o *__this,MethodInfo *method)

{
  int iVar1;
  MethodInfo_1053344 *method_00;
  bool bVar2;
  System_String_o *pSVar3;
  Il2CppObject *pIVar4;
  System_Enum_o *pSVar5;
  UnityEngine_WaitForSecondsRealtime_o *__this_00;
  System_Text_RegularExpressions_Regex_o *__this_01;
  System_Globalization_CultureInfo_o *method_01;
  System_String_o *replacement;
  UnityEngine_UI_Button_o *__this_02;
  Il2CppClass *pIVar6;
  UnityEngine_UI_Text_o *pUVar7;
  Menu_SpecialOrderMenu_o *pMVar8;
  float fVar9;
  float __this_03;
  double dVar10;
  System_Decimal_Fields SVar11;
  int32_t iStack_58;
  float fStack_54;
  int32_t iStack_48;
  undefined4 uStack_44;
  
  if ((bRam000000000205a693 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edc9c0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edced0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0448);
    il2cpp_codegen_initialize_runtime_metadata(&System_Text_RegularExpressions_Regex_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&Method_Singleton<GameManager>_get_Instance__);
    il2cpp_codegen_initialize_runtime_metadata(&UnityEngine_WaitForSecondsRealtime_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_10707);
    bRam000000000205a693 = 1;
  }
  iVar1 = (__this->fields).__1__state;
  pMVar8 = (__this->fields).__4__this;
  fStack_54 = 0.0;
  if (iVar1 == 1) {
    pSVar3 = (__this->fields)._price_5__2;
    (__this->fields).__1__state = -1;
  }
  else {
    if (iVar1 != 0) {
      return false;
    }
    pSVar3 = (System_String_o *)0x0;
    (__this->fields)._priceDecimal_5__3.fields.flags = 0;
    (__this->fields)._priceDecimal_5__3.fields.hi = 0;
    (__this->fields)._priceDecimal_5__3.fields.lo = 0;
    (__this->fields)._priceDecimal_5__3.fields.mid = 0;
    (__this->fields).__1__state = -1;
    (__this->fields)._price_5__2 = (System_String_o *)0x0;
  }
  bVar2 = System_String__IsNullOrEmpty(pSVar3,(MethodInfo *)0x0);
  if (bVar2) {
    pIVar4 = Singleton<object>__get_Instance(_Method_Singleton<GameManager>_get_Instance__);
    if ((pIVar4 != (Il2CppObject *)0x0) && (pMVar8 != (Menu_SpecialOrderMenu_o *)0x0)) {
      iStack_48 = (pMVar8->fields)._product;
      pIVar6 = pIVar4[3].klass;
      pSVar5 = (System_Enum_o *)func_0x00d216f0(_DAT_01ee0448,&iStack_48);
      pSVar3 = EnumExtention__GetPurchaseId(pSVar5,(MethodInfo *)0x0);
      if (pIVar6 != (Il2CppClass *)0x0) {
        pSVar3 = IapManager__GetProductPriceFromStore
                           ((IapManager_o *)pIVar6,pSVar3,(MethodInfo *)0x0);
        method_00 = _Method_Singleton<GameManager>_get_Instance__;
        (__this->fields)._price_5__2 = pSVar3;
        pIVar4 = Singleton<object>__get_Instance(method_00);
        if (pIVar4 != (Il2CppObject *)0x0) {
          iStack_58 = (pMVar8->fields)._product;
          pIVar6 = pIVar4[3].klass;
          pSVar5 = (System_Enum_o *)func_0x00d216f0(_DAT_01ee0448,&iStack_58);
          pSVar3 = EnumExtention__GetPurchaseId(pSVar5,(MethodInfo *)0x0);
          if (pIVar6 != (Il2CppClass *)0x0) {
            SVar11 = (System_Decimal_Fields)
                     IapManager__GetProductDecimalPriceFromStore
                               ((IapManager_o *)pIVar6,pSVar3,(MethodInfo *)0x0);
            (__this->fields)._priceDecimal_5__3.fields = SVar11;
            __this_00 = (UnityEngine_WaitForSecondsRealtime_o *)
                        il2cpp_codegen_object_new(_UnityEngine_WaitForSecondsRealtime_TypeInfo);
            UnityEngine_WaitForSecondsRealtime___ctor(__this_00,1.0,(MethodInfo *)0x0);
            (__this->fields).__2__current = (Il2CppObject *)__this_00;
            (__this->fields).__1__state = 1;
            return true;
          }
        }
      }
    }
    goto LAB_00ea9d3c;
  }
  __this_01 = (System_Text_RegularExpressions_Regex_o *)
              il2cpp_codegen_object_new(_System_Text_RegularExpressions_Regex_TypeInfo);
  System_Text_RegularExpressions_Regex___ctor(__this_01,_StringLiteral_10707,(MethodInfo *)0x0);
  if (pMVar8 == (Menu_SpecialOrderMenu_o *)0x0) goto LAB_00ea9d3c;
  pSVar3 = (__this->fields)._price_5__2;
  pUVar7 = (pMVar8->fields).fullPrice;
  SVar11 = (__this->fields)._priceDecimal_5__3.fields;
  if (*(int *)(_DAT_01edced0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  fVar9 = System_Decimal__op_Explicit((System_Decimal_o)SVar11,(MethodInfo *)0x0);
  fVar9 = (fVar9 / 0.3) * 100.0;
  dVar10 = (double)func_0x01d1c5f0((double)fVar9,&iStack_48);
  if (0.0 <= fVar9) {
    if (dVar10 == 0.5) {
      fVar9 = 1.0;
      goto LAB_00ea9c38;
    }
    fStack_54 = (float)(int)(fVar9 + 0.5);
  }
  else if (dVar10 == -0.5) {
    fVar9 = -1.0;
LAB_00ea9c38:
    fStack_54 = (float)(double)CONCAT44(uStack_44,iStack_48);
    if (((long)(double)CONCAT44(uStack_44,iStack_48) & 1U) != 0) {
      fStack_54 = fStack_54 + fVar9;
    }
  }
  else {
    fStack_54 = (float)(int)(fVar9 + -0.5);
  }
  fStack_54 = fStack_54 / 100.0;
  if (*(int *)(_DAT_01edc9c0 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  method_01 = System_Globalization_CultureInfo__get_InvariantCulture((MethodInfo *)0x0);
  replacement = System_Single__ToString
                          (__this_03,(System_IFormatProvider_o *)&fStack_54,(MethodInfo *)method_01)
  ;
  if ((__this_01 != (System_Text_RegularExpressions_Regex_o *)0x0) &&
     (pSVar3 = System_Text_RegularExpressions_Regex__Replace
                         (__this_01,pSVar3,replacement,1,(MethodInfo *)0x0),
     pUVar7 != (UnityEngine_UI_Text_o *)0x0)) {
    (*(pUVar7->klass->vtable)._75_set_text.methodPtr)
              (pUVar7,pSVar3,(pUVar7->klass->vtable)._75_set_text.method);
    pUVar7 = (pMVar8->fields).discountPrice;
    if (pUVar7 != (UnityEngine_UI_Text_o *)0x0) {
      (*(pUVar7->klass->vtable)._75_set_text.methodPtr)
                (pUVar7,(__this->fields)._price_5__2,(pUVar7->klass->vtable)._75_set_text.method);
      __this_02 = (pMVar8->fields).buyButton;
      (pMVar8->fields)._priceIsExists = true;
      if (__this_02 != (UnityEngine_UI_Button_o *)0x0) {
        UnityEngine_UI_Selectable__set_interactable
                  ((UnityEngine_UI_Selectable_o *)__this_02,true,(MethodInfo *)0x0);
        return false;
      }
    }
  }
LAB_00ea9d3c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== Menu.SpecialOrderMenu.<TryGetPriceFromStore>d__20$$System.Collections.Generic.IEnumerator<System.Object>.get_Current  @ VA 0xEA9D40 (file offset 0xEA5D40)
// il2cpp signature: Il2CppObject* Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20__System_Collections_Generic_IEnumerator_System_Object__get_Current (Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Menu_SpecialOrderMenu_<TryGetPriceFromStore>d__20__System_Collections_Generic_IEnumerator<System_Object>_get_Current
          (Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}



// ===== Menu.SpecialOrderMenu.<TryGetPriceFromStore>d__20$$System.Collections.IEnumerator.Reset  @ VA 0xEA9D48 (file offset 0xEA5D48)
// il2cpp signature: void Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20__System_Collections_IEnumerator_Reset (Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void Menu_SpecialOrderMenu_<TryGetPriceFromStore>d__20__System_Collections_IEnumerator_Reset
               (Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20_o *__this,MethodInfo *method)

{
  System_NotSupportedException_o *__this_00;
  undefined8 uVar1;
  
  il2cpp_codegen_initialize_runtime_metadata_b(&DAT_01edfcf0);
  __this_00 = (System_NotSupportedException_o *)il2cpp_codegen_object_new();
  System_NotSupportedException___ctor(__this_00,(MethodInfo *)0x0);
  uVar1 = il2cpp_codegen_initialize_runtime_metadata_b
                    (&
                     Method_Menu_SpecialOrderMenu_<TryGetPriceFromStore>d__20_System_Collections_IEnumerator_Reset__
                    );
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_exception(__this_00,uVar1);
}



// ===== Menu.SpecialOrderMenu.<TryGetPriceFromStore>d__20$$System.Collections.IEnumerator.get_Current  @ VA 0xEA9D80 (file offset 0xEA5D80)
// il2cpp signature: Il2CppObject* Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20__System_Collections_IEnumerator_get_Current (Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

Il2CppObject *
Menu_SpecialOrderMenu_<TryGetPriceFromStore>d__20__System_Collections_IEnumerator_get_Current
          (Menu_SpecialOrderMenu__TryGetPriceFromStore_d__20_o *__this,MethodInfo *method)

{
  return (__this->fields).__2__current;
}


