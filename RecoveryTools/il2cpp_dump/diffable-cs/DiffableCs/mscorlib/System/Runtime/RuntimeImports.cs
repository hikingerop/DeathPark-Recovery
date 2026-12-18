namespace System.Runtime;

[Token(Token = "0x200031A")]
internal static class RuntimeImports
{

	[Address(RVA = "0x118BAF8", Offset = "0x118BAF8", Length = "0x4")]
	[Token(Token = "0x60019C4")]
	internal static void Memmove(Byte* dest, Byte* src, uint len) { }

	[Address(RVA = "0x118BAFC", Offset = "0x118BAFC", Length = "0x4")]
	[Token(Token = "0x60019C5")]
	internal static void Memmove_wbarrier(Byte* dest, Byte* src, uint len, IntPtr type_handle) { }

	[Address(RVA = "0x118BAF0", Offset = "0x118BAF0", Length = "0x4")]
	[Token(Token = "0x60019C2")]
	internal static void RhZeroMemory(ref byte b, ulong byteLength) { }

	[Address(RVA = "0x118BAF4", Offset = "0x118BAF4", Length = "0x4")]
	[Token(Token = "0x60019C3")]
	private static void ZeroMemory(Void* p, uint byteLength) { }

}

