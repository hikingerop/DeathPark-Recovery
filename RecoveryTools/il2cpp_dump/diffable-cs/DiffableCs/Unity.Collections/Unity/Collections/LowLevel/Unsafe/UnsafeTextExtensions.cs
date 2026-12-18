namespace Unity.Collections.LowLevel.Unsafe;

[Extension]
[Token(Token = "0x2000056")]
internal static class UnsafeTextExtensions
{

	[Address(RVA = "0x17AA250", Offset = "0x17AA250", Length = "0x3C")]
	[Extension]
	[Token(Token = "0x60000A4")]
	public static UnsafeList<Byte>& AsUnsafeListOfBytes(ref UnsafeText text) { }

	[Address(RVA = "0x17AA28C", Offset = "0x17AA28C", Length = "0x4C")]
	[Extension]
	[Token(Token = "0x60000A5")]
	public static UnsafeList<Byte> AsUnsafeListOfBytesRO(UnsafeText text) { }

}

