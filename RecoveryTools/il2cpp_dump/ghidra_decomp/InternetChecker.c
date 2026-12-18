// Ghidra 11.4.2 decompilation of IL2CPP class InternetChecker from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== InternetChecker$$IsConnection  @ VA 0xE49164 (file offset 0xE45164)
// il2cpp signature: bool InternetChecker__IsConnection (const MethodInfo* method);

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

bool InternetChecker__IsConnection(MethodInfo *method)

{
  int32_t iVar1;
  
  if ((bRam000000000205a284 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edba30);
    bRam000000000205a284 = 1;
  }
  if (*(int *)(_DAT_01edba30 + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init();
  }
  iVar1 = UnityEngine_Application__get_internetReachability((MethodInfo *)0x0);
  return iVar1 != 0;
}



// ===== InternetChecker$$GetHtmlFromUri  @ VA 0xE491C0 (file offset 0xE451C0)
// il2cpp signature: System_String_o* InternetChecker__GetHtmlFromUri (System_String_o* resource, const MethodInfo* method);

/* WARNING: Removing unreachable block (ram,0x00e49584) */
/* WARNING: Removing unreachable block (ram,0x00e49574) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Restarted to delay deadcode elimination for space: stack */
/* WARNING: Unknown calling convention -- yet parameter storage is locked */

System_String_o * InternetChecker__GetHtmlFromUri(System_String_o *resource,MethodInfo *method)

{
  byte bVar1;
  ushort uVar2;
  int iVar3;
  System_Net_WebRequest_o *pSVar4;
  long *plVar5;
  System_IO_Stream_o *stream;
  System_IO_StreamReader_o *pSVar6;
  long lVar7;
  System_String_o *str1;
  VirtualInvokeData *pVVar8;
  undefined8 *puVar9;
  MethodInfo *extraout_x1;
  System_Net_WebRequest_c *pSVar10;
  ulong uVar11;
  System_IO_StreamReader_c *pSVar12;
  int32_t *piVar13;
  int *piVar14;
  System_String_o *str0;
  ulong uVar15;
  undefined2 auStack_4c [2];
  System_IO_StreamReader_o *pSStack_48;
  
  if ((bRam000000000205a285 & 1) == 0) {
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01edabf0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddec0);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01eddec8);
    il2cpp_codegen_initialize_runtime_metadata(&DAT_01ede240);
    il2cpp_codegen_initialize_runtime_metadata(&System_IO_StreamReader_TypeInfo);
    il2cpp_codegen_initialize_runtime_metadata(&System_Net_WebRequest_TypeInfo);
    bRam000000000205a285 = 1;
    method = extraout_x1;
  }
  pSStack_48 = (System_IO_StreamReader_o *)0x0;
  auStack_4c[0] = 0;
  str0 = (System_String_o *)**(undefined8 **)(lRam00000000020673c8 + 0xb8);
  if (*(int *)(_System_Net_WebRequest_TypeInfo + 0xe4) == 0) {
    il2cpp_codegen_runtime_class_init(_System_Net_WebRequest_TypeInfo,method);
  }
  pSVar4 = System_Net_WebRequest__Create(resource,(MethodInfo *)0x0);
  if (pSVar4 == (System_Net_WebRequest_o *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  pSVar10 = pSVar4->klass;
  bVar1 = (_DAT_01eddec0->_2).naturalAligment;
  if (((pSVar10->_2).naturalAligment < bVar1) ||
     ((pSVar10->_2).typeHierarchy[(ulong)bVar1 - 1] != _DAT_01eddec0)) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_invalid_cast_exception(pSVar4);
  }
  (*(pSVar10->vtable)._20_set_Timeout.methodPtr)
            (pSVar4,&UNK_00001388,(pSVar10->vtable)._20_set_Timeout.method);
  plVar5 = (long *)(*(pSVar4->klass->vtable)._21_GetResponse.methodPtr)
                             (pSVar4,(pSVar4->klass->vtable)._21_GetResponse.method);
  if (plVar5 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_null_reference_exception();
  }
  if ((*(byte *)(*plVar5 + 0x130) < *(byte *)(_DAT_01eddec8 + 0x130)) ||
     (*(long *)(*(long *)(*plVar5 + 200) + (ulong)*(byte *)(_DAT_01eddec8 + 0x130) * 8 + -8) !=
      _DAT_01eddec8)) {
                    /* WARNING: Subroutine does not return */
    il2cpp_codegen_raise_invalid_cast_exception();
  }
  iVar3 = (**(code **)(*plVar5 + 0x228))(plVar5,*(undefined8 *)(*plVar5 + 0x230));
  if (iVar3 < 299) {
    if (plVar5 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
      il2cpp_codegen_raise_null_reference_exception();
    }
    iVar3 = (**(code **)(*plVar5 + 0x228))(plVar5,*(undefined8 *)(*plVar5 + 0x230));
    if (199 < iVar3) {
      if (plVar5 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      stream = (System_IO_Stream_o *)
               (**(code **)(*plVar5 + 0x1f8))(plVar5,*(undefined8 *)(*plVar5 + 0x200));
      pSVar6 = (System_IO_StreamReader_o *)
               il2cpp_codegen_object_new(_System_IO_StreamReader_TypeInfo);
      System_IO_StreamReader___ctor(pSVar6,stream,(MethodInfo *)0x0);
      pSStack_48 = pSVar6;
      lVar7 = il2cpp_codegen_array_new(_DAT_01edabf0,0x50);
      if ((lVar7 == 0) || (pSStack_48 == (System_IO_StreamReader_o *)0x0)) {
                    /* WARNING: Subroutine does not return */
        il2cpp_codegen_raise_null_reference_exception();
      }
      (*(pSStack_48->klass->vtable)._11_Read.methodPtr)
                (pSStack_48,lVar7,0,(ulong)*(uint *)(lVar7 + 0x18),
                 (pSStack_48->klass->vtable)._11_Read.method);
      if (0 < (int)*(ulong *)(lVar7 + 0x18)) {
        uVar15 = 0;
        uVar11 = *(ulong *)(lVar7 + 0x18) & 0xffffffff;
        do {
          if (uVar11 <= uVar15) {
                    /* WARNING: Subroutine does not return */
            il2cpp_codegen_raise_index_out_of_range_exception();
          }
          auStack_4c[0] = *(undefined2 *)(lVar7 + 0x20 + uVar15 * 2);
          if (*(int *)(lRam00000000020673c0 + 0xe4) == 0) {
            il2cpp_codegen_runtime_class_init();
          }
          str1 = System_Char__ToString((uint16_t)auStack_4c,(MethodInfo *)0x0);
          str0 = System_String__Concat(str0,str1,(MethodInfo *)0x0);
          uVar11 = (ulong)*(uint *)(lVar7 + 0x18);
          uVar15 = uVar15 + 1;
        } while ((long)uVar15 < (long)(int)*(uint *)(lVar7 + 0x18));
      }
      pSVar6 = pSStack_48;
      if (pSStack_48 != (System_IO_StreamReader_o *)0x0) {
        pSVar12 = pSStack_48->klass;
        uVar2._0_1_ = (pSVar12->_2).rank;
        uVar2._1_1_ = (pSVar12->_2).minimumAlignment;
        uVar15 = (ulong)uVar2;
        if (uVar15 != 0) {
          piVar13 = &((pSVar12->_1).interfaceOffsets)->offset;
          do {
            if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2))->interfaceType == _DAT_01ede240
               ) {
              pVVar8 = &(pSVar12->vtable)._0_Equals + *piVar13;
              goto LAB_00e494b8;
            }
            uVar15 = uVar15 - 1;
            piVar13 = piVar13 + 4;
          } while (uVar15 != 0);
        }
        pVVar8 = (VirtualInvokeData *)
                 il2cpp_codegen_get_interface_invoke_data(pSStack_48,_DAT_01ede240,0);
LAB_00e494b8:
        (*pVVar8->methodPtr)(pSVar6,pVVar8->method);
      }
    }
  }
  if (plVar5 != (long *)0x0) {
    lVar7 = *plVar5;
    uVar15 = (ulong)*(ushort *)(lVar7 + 0x12e);
    if (uVar15 != 0) {
      piVar14 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
      do {
        if (*(Il2CppClass **)(piVar14 + -2) == _DAT_01ede240) {
          puVar9 = (undefined8 *)(lVar7 + (long)*piVar14 * 0x10 + 0x138);
          goto LAB_00e49520;
        }
        uVar15 = uVar15 - 1;
        piVar14 = piVar14 + 4;
      } while (uVar15 != 0);
    }
    puVar9 = (undefined8 *)il2cpp_codegen_get_interface_invoke_data(plVar5,_DAT_01ede240,0);
LAB_00e49520:
    (*(code *)*puVar9)(plVar5,puVar9[1]);
  }
  return str0;
}



// ===== InternetChecker$$.ctor  @ VA 0xE496E0 (file offset 0xE456E0)
// il2cpp signature: void InternetChecker___ctor (InternetChecker_o* __this, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void InternetChecker___ctor(InternetChecker_o *__this,MethodInfo *method)

{
  System_Object___ctor((Il2CppObject *)__this,(MethodInfo *)0x0);
  return;
}


