namespace UnityEngine;

[NativeHeader("Runtime/Export/Bootstrap/BootConfig.bindings.h")]
[Token(Token = "0x2000094")]
internal class BootConfigData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001C6")]
	private IntPtr m_Ptr; //Field offset: 0x10

	[Address(RVA = "0x19F5654", Offset = "0x19F5654", Length = "0x74")]
	[Token(Token = "0x60001E1")]
	private BootConfigData(IntPtr nativeHandle) { }

	[Address(RVA = "0x19F55FC", Offset = "0x19F55FC", Length = "0x58")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001E0")]
	private static BootConfigData WrapBootConfigData(IntPtr nativeHandle) { }

}

