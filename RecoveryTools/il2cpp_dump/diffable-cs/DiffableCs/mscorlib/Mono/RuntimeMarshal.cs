namespace Mono;

[Token(Token = "0x2000019")]
internal static class RuntimeMarshal
{

	[Address(RVA = "0x11282A4", Offset = "0x11282A4", Length = "0x2C")]
	[Token(Token = "0x6000055")]
	internal static int AsciHexDigitValue(int c) { }

	[Address(RVA = "0x11281EC", Offset = "0x11281EC", Length = "0xB8")]
	[Token(Token = "0x6000054")]
	internal static Byte[] DecodeBlobArray(IntPtr ptr) { }

	[Address(RVA = "0x1128170", Offset = "0x1128170", Length = "0x7C")]
	[Token(Token = "0x6000053")]
	private static int DecodeBlobSize(IntPtr in_ptr, out IntPtr out_ptr) { }

	[Address(RVA = "0x11282D0", Offset = "0x11282D0", Length = "0x4")]
	[Token(Token = "0x6000056")]
	internal static void FreeAssemblyName(ref MonoAssemblyName name, bool freeStruct) { }

	[Address(RVA = "0x1128160", Offset = "0x1128160", Length = "0x8")]
	[Token(Token = "0x6000052")]
	internal static SafeStringMarshal MarshalString(string str) { }

	[Address(RVA = "0x11280D0", Offset = "0x11280D0", Length = "0x90")]
	[Token(Token = "0x6000051")]
	internal static string PtrToUtf8String(IntPtr ptr) { }

}

