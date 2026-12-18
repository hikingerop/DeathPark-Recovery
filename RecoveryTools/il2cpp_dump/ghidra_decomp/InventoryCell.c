// Ghidra 11.4.2 decompilation of IL2CPP class InventoryCell from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== InventoryCell$$.ctor  @ VA 0xE53E60 (file offset 0xE4FE60)
// il2cpp signature: void InventoryCell___ctor (InventoryCell_o* __this, ItemData_o* item, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryCell___ctor(InventoryCell_o *__this,ItemData_o *item,MethodInfo *method)

{
  bool_conflict bVar1;
  System_String_o *pSVar2;
  undefined1 auVar3 [16];
  
  (__this->fields)._distanceToApply = 1.5;
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  if (item != (ItemData_o *)0x0) {
    pSVar2 = (item->fields).name;
    bVar1 = (item->fields).notDropped;
    (__this->fields).image = (item->fields).image;
    (__this->fields).name = pSVar2;
    (__this->fields).notDropped = bVar1;
    bVar1 = (item->fields).reusable;
    (__this->fields).notShowInInventory = (item->fields).notShowInInventory;
    (__this->fields).reusable = bVar1;
    auVar3._0_8_ = (item->fields).messageOnPickup;
    auVar3._8_8_ = (item->fields).messageOnDrop;
    auVar3 = NEON_ext(auVar3,auVar3,8,1);
    (__this->fields).messageOnPickup = auVar3._8_8_;
    (__this->fields).messageOnDrop = auVar3._0_8_;
    pSVar2 = (item->fields).hintIdPickup;
    (__this->fields).hintIdDrop = (item->fields).hintIdDrop;
    (__this->fields).hintIdPickup = pSVar2;
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== InventoryCell$$OnApply  @ VA 0xE53EC0 (file offset 0xE4FEC0)
// il2cpp signature: bool InventoryCell__OnApply (InventoryCell_o* __this, const MethodInfo* method);

/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool InventoryCell__OnApply(InventoryCell_o *__this,MethodInfo *method)

{
  uint uVar1;
  int iVar2;
  bool bVar3;
  UnityEngine_Camera_o *__this_00;
  UnityEngine_Object_o *x;
  UnityEngine_Component_o *__this_01;
  ulong uVar4;
  MessageManager_o *pMVar5;
  ProgressManager_o *__this_02;
  System_String_o *name;
  EventManager_o *__this_03;
  MethodInfo *pMVar6;
  void *pvVar7;
  System_Collections_Generic_IEnumerable_TSource__o *source;
  UnityEngine_Object_c *pUVar8;
  System_Func_TSource__bool__o *predicate;
  long lVar9;
  float fVar10;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o UVar11;
  UnityEngine_Vector3_o pos;
  UnityEngine_Object_o *pUStack_a0;
  Il2CppMethodPointer pIStack_98;
  InvokerMethod pIStack_90;
  UnityEngine_Object_o *pUStack_88;
  Il2CppMethodPointer pIStack_80;
  InvokerMethod pIStack_78;
  char *pcStack_70;
  UnityEngine_Component_c *pUStack_68;
  Il2CppType *pIStack_60;
  uint32_t uStack_58;
  float fStack_54;
  float fStack_50;
  undefined8 uStack_4c;
  
  if ((bRam000000000205a2d8 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata
              (&Method_UnityEngine_Component_GetComponent<InteractWithInventoryItem>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edce48);
    il2cpp_codegen_initialize_runtime_metadata(&Method_System_Linq_Enumerable_Any<bool>__);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5a0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edd5d8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ed7878);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edfdb0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee00d0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0530);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ee0538);
    il2cpp_codegen_initialize_runtime_metadata(&Method_InventoryCell_<>c_<OnApply>b__11_0__);
    il2cpp_codegen_initialize_runtime_metadata(&InventoryCell_<>c_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_4764);
    il2cpp_codegen_initialize_runtime_metadata(&StringLiteral_15802);
    bRam000000000205a2d8 = 1;
  }
  uStack_4c._0_4_ = 0.0;
  uStack_4c._4_4_ = 0;
  fStack_50 = 0.0;
  pUStack_68 = (UnityEngine_Component_c *)0x0;
  pcStack_70 = (char *)0x0;
  uStack_58 = 0;
  fStack_54 = 0.0;
  pIStack_60 = (Il2CppType *)0x0;
  __this_00 = UnityEngine_Camera__get_main((MethodInfo *)0x0);
  pos = UnityEngine_Input__get_mousePosition((MethodInfo *)0x0);
  if (__this_00 != (UnityEngine_Camera_o *)0x0) {
    UnityEngine_Camera__ScreenPointToRay
              ((UnityEngine_Ray_o *)&pUStack_88,__this_00,pos,(MethodInfo *)0x0);
    fVar10 = (__this->fields)._distanceToApply;
    if (*(int *)(_DAT_01ee00d0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init();
    }
    pIStack_98 = pIStack_80;
    pUStack_a0 = pUStack_88;
    pIStack_90 = pIStack_78;
    UnityEngine_Physics__Raycast
              ((UnityEngine_Ray_o *)&pUStack_a0,(UnityEngine_RaycastHit_o *)&pcStack_70,fVar10,
               (MethodInfo *)0x0);
    x = (UnityEngine_Object_o *)
        UnityEngine_RaycastHit__get_collider
                  ((UnityEngine_RaycastHit_o *)&pcStack_70,(MethodInfo *)0x0);
    if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
      il2cpp_codegen_runtime_class_init(_DAT_01edfdb0);
    }
    bVar3 = UnityEngine_Object__op_Equality(x,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
    if (bVar3) {
      return false;
    }
    __this_01 = (UnityEngine_Component_o *)
                UnityEngine_RaycastHit__get_collider
                          ((UnityEngine_RaycastHit_o *)&pcStack_70,(MethodInfo *)0x0);
    if (__this_01 != (UnityEngine_Component_o *)0x0) {
      UVar11 = UnityEngine_Component__GetComponent<__Il2CppFullySharedGenericType>
                         (__this_01,(MethodInfo_F0B840 *)&pUStack_88);
      if (*(int *)(_DAT_01edfdb0 + 0xe4) == 0) {
        il2cpp_codegen_runtime_class_init(_DAT_01edfdb0,UVar11.monitor);
      }
      bVar3 = UnityEngine_Object__op_Inequality
                        (pUStack_88,(UnityEngine_Object_o *)0x0,(MethodInfo *)0x0);
      if (!bVar3) {
        return false;
      }
      if (pUStack_88 != (UnityEngine_Object_o *)0x0) {
        source = (System_Collections_Generic_IEnumerable_TSource__o *)pUStack_88[3].monitor;
        if (*(int *)(_InventoryCell_<>c_TypeInfo + 0xe4) == 0) {
          il2cpp_codegen_runtime_class_init();
        }
        predicate = *(System_Func_TSource__bool__o **)
                     (*(long *)(_InventoryCell_<>c_TypeInfo + 0xb8) + 8);
        if (predicate == (System_Func_TSource__bool__o *)0x0) {
          if (*(int *)(_InventoryCell_<>c_TypeInfo + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          predicate = (System_Func_TSource__bool__o *)il2cpp_codegen_object_new(_DAT_01ed7878);
          System_Func<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>___ctor();
          *(System_Func_TSource__bool__o **)(*(long *)(_InventoryCell_<>c_TypeInfo + 0xb8) + 8) =
               predicate;
        }
        pMVar6 = _Method_System_Linq_Enumerable_Any<bool>__;
        bVar3 = System_Linq_Enumerable__Any<__Il2CppFullySharedGenericType>
                          (source,predicate,
                           (MethodInfo_F1863C *)_Method_System_Linq_Enumerable_Any<bool>__);
        if (!bVar3) {
          return false;
        }
        pUVar8 = pUStack_88[3].klass;
        if (pUVar8 != (UnityEngine_Object_c *)0x0) {
          uVar1 = *(uint *)&(pUVar8->_1).namespaze;
          if (0 < (int)uVar1) {
            lVar9 = 0;
            do {
              if (uVar1 <= (uint)lVar9) {
                    /* WARNING: Subroutine does not return */
                il2cpp_codegen_raise_index_out_of_range_exception();
              }
              pvVar7 = (&(pUVar8->_1).byval_arg.data)[lVar9];
              if (pvVar7 == (void *)0x0) goto LAB_00e5439c;
              pMVar6 = (MethodInfo *)0x0;
              bVar3 = System_String__op_Equality
                                (*(System_String_o **)((long)pvVar7 + 0x18),(__this->fields).name,
                                 (MethodInfo *)0x0);
              if (bVar3) {
                if (*(int *)(_DAT_01edce48 + 0xe4) == 0) {
                  il2cpp_codegen_runtime_class_init();
                }
                UnityEngine_Debug__Log(_StringLiteral_15802,(MethodInfo *)0x0);
                pMVar6 = (MethodInfo *)pUStack_88->klass[1]._1.gc_desc;
                uVar4 = (*(code *)pUStack_88->klass[1]._1.image)(pUStack_88,__this);
                iVar2 = *(int *)((long)&_DAT_01edf848[9].monitor + 4);
                if ((uVar4 & 1) != 0) {
                  if (iVar2 == 0) {
                    il2cpp_codegen_runtime_class_init();
                  }
                  pMVar5 = (MessageManager_o *)func_0x00e6d65c(0);
                  if (pMVar5 != (MessageManager_o *)0x0) {
                    MessageManager__ShowMessageWithDuration
                              (pMVar5,(__this->fields).messageOnDrop,
                               (pMVar5->fields)._defaultDuration,pMVar6);
                    if (*(int *)(_DAT_01ee0538 + 0xe4) == 0) {
                      il2cpp_codegen_runtime_class_init();
                    }
                    __this_02 = (ProgressManager_o *)func_0x00e6d6ac(0);
                    name = UnityEngine_Object__get_name(pUStack_88,(MethodInfo *)0x0);
                    pMVar6 = (MethodInfo *)il2cpp_codegen_object_new(_DAT_01ee0530);
                    ProgressInfo___ctor((ProgressInfo_o *)pMVar6,(MethodInfo *)0x0);
                    if ((pMVar6 != (MethodInfo *)0x0) &&
                       (((ProgressInfo_Fields *)&pMVar6->invoker_method)->_UsedList_k__BackingField
                             = (System_Boolean_array *)pUStack_88[3].monitor,
                       __this_02 != (ProgressManager_o *)0x0)) {
                      ProgressManager__AddInteractableObject
                                (__this_02,name,(ProgressInfo_o *)pMVar6,(MethodInfo *)0x0);
                      if (*(int *)(_DAT_01edd5a0 + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init();
                      }
                      __this_03 = (EventManager_o *)func_0x00e52d2c(0);
                      if (*(int *)(_DAT_01edd5d8 + 0xe4) == 0) {
                        il2cpp_codegen_runtime_class_init(_DAT_01edd5d8);
                      }
                      lVar9 = *(long *)(*(long *)(_DAT_01edd5d8 + 0xb8) + 8);
                      if ((lVar9 != 0) && (__this_03 != (EventManager_o *)0x0)) {
                        EventManager__SendEvent
                                  (__this_03,*(System_String_o **)(lVar9 + 0x28),pMVar6);
                        return true;
                      }
                    }
                  }
                  goto LAB_00e5439c;
                }
                if (iVar2 == 0) {
                  il2cpp_codegen_runtime_class_init();
                }
                pMVar5 = (MessageManager_o *)func_0x00e6d65c(0);
                if (pMVar5 == (MessageManager_o *)0x0) goto LAB_00e5439c;
                fVar10 = (pMVar5->fields)._defaultDuration;
                goto LAB_00e541f8;
              }
              uVar1 = *(uint *)&(pUVar8->_1).namespaze;
              lVar9 = lVar9 + 1;
            } while ((int)lVar9 < (int)uVar1);
          }
          if (*(int *)((long)&_DAT_01edf848[9].monitor + 4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          if (cRam000000000205a0cf == '\0') {
            il2cpp_codegen_initialize_runtime_metadata(&DAT_01edf848);
            cRam000000000205a0cf = '\x01';
          }
          if (*(int *)((long)&_DAT_01edf848[9].monitor + 4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          if (**(long **)&_DAT_01edf848[7].fields != 0) {
            fVar10 = *(float *)(**(long **)&_DAT_01edf848[7].fields + 0x10);
            pMVar5 = _DAT_01edf848;
LAB_00e541f8:
            MessageManager__ShowMessageWithDuration(pMVar5,_StringLiteral_4764,fVar10,pMVar6);
            return false;
          }
        }
      }
    }
  }
LAB_00e5439c:
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}



// ===== InventoryCell.<>c$$.cctor  @ VA 0xE543AC (file offset 0xE503AC)
// il2cpp signature: void InventoryCell___c___cctor (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryCell_<>c___cctor(MethodInfo *method)

{
  Il2CppObject *__this;
  
  if ((bRam000000000205a2d9 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&InventoryCell_<>c_TypeInfo);
    bRam000000000205a2d9 = 1;
  }
  __this = (Il2CppObject *)il2cpp_codegen_object_new(_InventoryCell_<>c_TypeInfo);
  System_Object___ctor(__this,(MethodInfo *)0x0);
  **(undefined8 **)(_InventoryCell_<>c_TypeInfo + 0xb8) = __this;
  return;
}



// ===== InventoryCell.<>c$$.ctor  @ VA 0xE54408 (file offset 0xE50408)
// il2cpp signature: void InventoryCell___c___ctor (InventoryCell___c_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InventoryCell_<>c___ctor(InventoryCell___c_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}



// ===== InventoryCell.<>c$$<OnApply>b__11_0  @ VA 0xE54410 (file offset 0xE50410)
// il2cpp signature: bool InventoryCell___c___OnApply_b__11_0 (InventoryCell___c_o* __this, bool x, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool InventoryCell_<>c__<OnApply>b__11_0(InventoryCell___c_o *__this,bool x,MethodInfo *method)

{
  return (bool)((x ^ 0xffU) & 1);
}


