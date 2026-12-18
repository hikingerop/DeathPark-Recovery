// Ghidra 11.4.2 decompilation of IL2CPP class ImageExtention from libil2cpp.so (arm64), names/signatures from Il2CppDumper script.json

// ===== ImageExtention$$SetOpacity  @ VA 0xE47AA8 (file offset 0xE43AA8)
// il2cpp signature: void ImageExtention__SetOpacity (UnityEngine_UI_Image_o* image, float opacity, const MethodInfo* method);

/* WARNING: Unknown calling convention -- yet parameter storage is locked */

void ImageExtention__SetOpacity(UnityEngine_UI_Image_o *image,float opacity,MethodInfo *method)

{
  undefined4 uVar1;
  undefined4 in_s1;
  undefined1 in_q2 [16];
  
  if (image != (UnityEngine_UI_Image_o *)0x0) {
    uVar1 = (*(image->klass->vtable)._22_get_color.methodPtr)
                      (image,(image->klass->vtable)._22_get_color.method);
    (*(image->klass->vtable)._22_get_color.methodPtr)
              (image,(image->klass->vtable)._22_get_color.method);
    (*(image->klass->vtable)._22_get_color.methodPtr)
              (image,(image->klass->vtable)._22_get_color.method);
                    /* WARNING: Could not recover jumptable at 0x00e47b28. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(image->klass->vtable)._23_set_color.methodPtr)
              (uVar1,in_s1,in_q2,opacity,image,(image->klass->vtable)._23_set_color.method);
    return;
  }
                    /* WARNING: Subroutine does not return */
  il2cpp_codegen_raise_null_reference_exception();
}


