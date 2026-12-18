namespace Unity.Collections;

[NativeClass(null)]
[Token(Token = "0x2000055")]
internal struct NativeArrayDisposeJob : IJob
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000102")]
	internal NativeArrayDispose Data; //Field offset: 0x0

	[Address(RVA = "0x19F059C", Offset = "0x19F059C", Length = "0x44")]
	[Token(Token = "0x60000E6")]
	public override void Execute() { }

	[Address(RVA = "0x19F05E0", Offset = "0x19F05E0", Length = "0x40")]
	[RequiredByNativeCode]
	[Token(Token = "0x60000E7")]
	internal static void RegisterNativeArrayDisposeJobReflectionData() { }

}

