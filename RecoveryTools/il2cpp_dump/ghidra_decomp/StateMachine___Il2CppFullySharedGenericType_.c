// Ghidra 11.4.2 decompilation of IL2CPP class StateMachine<__Il2CppFullySharedGenericType> from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== StateMachine<__Il2CppFullySharedGenericType>$$get_CurrentState  @ VA 0x1060D78 (file offset 0x105CD78)
// il2cpp signature: State_T__o* StateMachine___Il2CppFullySharedGenericType___get_CurrentState (StateMachine_T__o* __this, const MethodInfo_1060D78* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

State_T__o *
StateMachine<__Il2CppFullySharedGenericType>__get_CurrentState
          (StateMachine_T__o *__this,MethodInfo_1060D78 *method)

{
  undefined8 *puVar1;
  
  puVar1 = (undefined8 *)
           il2cpp_codegen_get_instance_field_address
                     (__this,(method->klass->rgctx_data->_0_StateMachine_T_->_1).fields);
  return (State_T__o *)*puVar1;
}



// ===== StateMachine<__Il2CppFullySharedGenericType>$$set_CurrentState  @ VA 0x1060D9C (file offset 0x105CD9C)
// il2cpp signature: void StateMachine___Il2CppFullySharedGenericType___set_CurrentState (StateMachine_T__o* __this, State_T__o* value, const MethodInfo_1060D9C* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void StateMachine<__Il2CppFullySharedGenericType>__set_CurrentState
               (StateMachine_T__o *__this,State_T__o *value,MethodInfo_1060D9C *method)

{
  undefined8 *puVar1;
  void *pvVar2;
  
  pvVar2 = (method->klass->rgctx_data->_0_StateMachine_T_->_1).fields;
  func_0x00d215d4(pvVar2,8);
  puVar1 = (undefined8 *)il2cpp_codegen_get_instance_field_address(__this,pvVar2);
  *puVar1 = value;
  return;
}



// ===== StateMachine<__Il2CppFullySharedGenericType>$$.ctor  @ VA 0x1060DE4 (file offset 0x105CDE4)
// il2cpp signature: void StateMachine___Il2CppFullySharedGenericType____ctor (StateMachine_T__o* __this, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o owner, const MethodInfo_1060DE4* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void StateMachine<__Il2CppFullySharedGenericType>___ctor
               (StateMachine_T__o *__this,
               Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o owner,
               MethodInfo_1060DE4 *method)

{
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUVar1;
  long lVar2;
  undefined8 *puVar3;
  void *pvVar4;
  undefined8 uVar5;
  ulong uVar6;
  long *plVar7;
  Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *pUStack_60;
  void *pvStack_58;
  
  pvVar4 = owner.monitor;
  lVar2 = tpidr_el0;
  pvStack_58 = *(void **)(lVar2 + 0x28);
  uVar6 = (ulong)*(uint *)(*(long *)(*(long *)(*(long *)((long)pvVar4 + 0x20) + 0xc0) + 0x10) + 0xfc
                          );
  pUStack_60 = owner.klass;
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  plVar7 = *(long **)(*(long *)((long)pvVar4 + 0x20) + 0xc0);
  pUVar1 = owner.klass;
  if (-1 < *(int *)(plVar7[2] + 0x28)) {
    pUVar1 = (Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_c *)&stack0xffffffffffffffa0;
  }
  func_0x01d1c5e0((undefined1 *)((long)&stack0xffffffffffffffa0 + -(uVar6 + 0xf & 0x1fffffff0)),
                  pUVar1,uVar6);
  il2cpp_codegen_write_instance_field_data
            (__this,*(long *)(*plVar7 + 0x80) + 0x20,
             (undefined1 *)((long)&stack0xffffffffffffffa0 + -(uVar6 + 0xf & 0x1fffffff0)),uVar6);
  uVar5 = *(undefined8 *)
           (**(long **)(*(long *)(*(long *)(*(long *)(*(long *)((long)pvVar4 + 0x20) + 0xc0) + 0x18)
                                 + 0x20) + 0xc0) + 0x80);
  func_0x00d215d4(uVar5,8);
  puVar3 = (undefined8 *)il2cpp_codegen_get_instance_field_address(__this,uVar5);
  *puVar3 = 0;
  if (*(void **)(lVar2 + 0x28) == pvStack_58) {
    return;
  }
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== StateMachine<__Il2CppFullySharedGenericType>$$ChangeState  @ VA 0x1060EF4 (file offset 0x105CEF4)
// il2cpp signature: void StateMachine___Il2CppFullySharedGenericType___ChangeState (StateMachine_T__o* __this, State_T__o* newState, const MethodInfo_1060EF4* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void StateMachine<__Il2CppFullySharedGenericType>__ChangeState
               (StateMachine_T__o *__this,State_T__o *newState,MethodInfo_1060EF4 *method)

{
  long lVar1;
  long *plVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  long lVar5;
  StateMachine_T__RGCTXs *pSVar6;
  undefined8 *puVar7;
  ulong uVar8;
  void *pvVar9;
  undefined8 *puStack_60;
  long lStack_58;
  
  lVar1 = tpidr_el0;
  lStack_58 = *(long *)(lVar1 + 0x28);
  pSVar6 = method->klass->rgctx_data;
  uVar8 = (ulong)(pSVar6->_2_T->_2).actualSize;
  puVar7 = (undefined8 *)((long)&puStack_60 - (uVar8 + 0xf & 0x1fffffff0));
  plVar2 = (long *)il2cpp_codegen_get_instance_field_address
                             (__this,(pSVar6->_4_StateMachine_T__get_CurrentState->klass->rgctx_data
                                      ->klass->_1).fields);
  if (*plVar2 == 0) {
LAB_01060ffc:
    pvVar9 = (method->klass->rgctx_data->_3_StateMachine_T__set_CurrentState->klass->rgctx_data->
              klass->_1).fields;
    func_0x00d215d4(pvVar9,8);
    puVar3 = (undefined8 *)il2cpp_codegen_get_instance_field_address(__this,pvVar9);
    *puVar3 = newState;
    puVar3 = (undefined8 *)
             il2cpp_codegen_get_instance_field_address
                       (__this,(method->klass->rgctx_data->_4_StateMachine_T__get_CurrentState->
                                klass->rgctx_data->klass->_1).fields);
    plVar2 = (long *)*puVar3;
    uVar4 = il2cpp_codegen_get_instance_field_address
                      (__this,(long)(method->klass->rgctx_data->_0_StateMachine_T_->_1).fields +
                              0x20);
    func_0x01d1c5e0(puVar7,uVar4,uVar8);
    if (plVar2 != (long *)0x0) {
      if (-1 < (int)(method->klass->rgctx_data->_2_T->_1).byval_arg.bits) {
        puVar7 = (undefined8 *)*puVar7;
      }
      lVar5 = *(long *)(*plVar2 + 0x180);
      puStack_60 = puVar7;
      (**(code **)(lVar5 + 0x10))(*(undefined8 *)(lVar5 + 8),lVar5,plVar2,&puStack_60,puVar7);
      if (*(long *)(lVar1 + 0x28) == lStack_58) {
        return;
      }
      goto LAB_01061104;
    }
  }
  else {
    puVar3 = (undefined8 *)
             il2cpp_codegen_get_instance_field_address
                       (__this,(method->klass->rgctx_data->_4_StateMachine_T__get_CurrentState->
                                klass->rgctx_data->klass->_1).fields);
    plVar2 = (long *)*puVar3;
    uVar4 = il2cpp_codegen_get_instance_field_address
                      (__this,(long)(method->klass->rgctx_data->_0_StateMachine_T_->_1).fields +
                              0x20);
    func_0x01d1c5e0(puVar7,uVar4,uVar8);
    if (plVar2 != (long *)0x0) {
      puStack_60 = puVar7;
      if (-1 < (int)(method->klass->rgctx_data->_2_T->_1).byval_arg.bits) {
        puStack_60 = (undefined8 *)*puVar7;
      }
      lVar5 = *(long *)(*plVar2 + 0x1a0);
      (**(code **)(lVar5 + 0x10))(*(undefined8 *)(lVar5 + 8),lVar5,plVar2,&puStack_60);
      goto LAB_01060ffc;
    }
  }
  if (*(long *)(lVar1 + 0x28) == lStack_58) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
LAB_01061104:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}



// ===== StateMachine<__Il2CppFullySharedGenericType>$$Update  @ VA 0x1061108 (file offset 0x105D108)
// il2cpp signature: void StateMachine___Il2CppFullySharedGenericType___Update (StateMachine_T__o* __this, const MethodInfo_1061108* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void StateMachine<__Il2CppFullySharedGenericType>__Update
               (StateMachine_T__o *__this,MethodInfo_1061108 *method)

{
  long lVar1;
  long *plVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  long lVar5;
  StateMachine_T__RGCTXs *pSVar6;
  long *plVar7;
  ulong uVar8;
  long alStack_50 [2];
  
  lVar1 = tpidr_el0;
  alStack_50[1] = *(long *)(lVar1 + 0x28);
  pSVar6 = method->klass->rgctx_data;
  uVar8 = (ulong)(pSVar6->_2_T->_2).actualSize;
  plVar7 = (long *)((long)alStack_50 - (uVar8 + 0xf & 0x1fffffff0));
  plVar2 = (long *)il2cpp_codegen_get_instance_field_address
                             (__this,(pSVar6->_4_StateMachine_T__get_CurrentState->klass->rgctx_data
                                      ->klass->_1).fields);
  if (*plVar2 != 0) {
    puVar3 = (undefined8 *)
             il2cpp_codegen_get_instance_field_address
                       (__this,(method->klass->rgctx_data->_4_StateMachine_T__get_CurrentState->
                                klass->rgctx_data->klass->_1).fields);
    plVar2 = (long *)*puVar3;
    uVar4 = il2cpp_codegen_get_instance_field_address
                      (__this,(long)(method->klass->rgctx_data->_0_StateMachine_T_->_1).fields +
                              0x20);
    func_0x01d1c5e0(plVar7,uVar4,uVar8);
    if (plVar2 == (long *)0x0) {
      if (*(long *)(lVar1 + 0x28) == alStack_50[1]) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      goto LAB_01061244;
    }
    if (-1 < (int)(method->klass->rgctx_data->_2_T->_1).byval_arg.bits) {
      plVar7 = (long *)*plVar7;
    }
    lVar5 = *(long *)(*plVar2 + 400);
    alStack_50[0] = (long)plVar7;
    (**(code **)(lVar5 + 0x10))(*(undefined8 *)(lVar5 + 8),lVar5,plVar2,alStack_50,plVar7);
  }
  if (*(long *)(lVar1 + 0x28) == alStack_50[1]) {
    return;
  }
LAB_01061244:
                    /* WARNING: Subroutine does not return */
  __stack_chk_fail();
}


