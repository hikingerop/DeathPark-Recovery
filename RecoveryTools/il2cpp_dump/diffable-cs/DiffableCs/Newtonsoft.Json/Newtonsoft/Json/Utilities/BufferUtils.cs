namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x2000075")]
internal static class BufferUtils
{

	[Address(RVA = "0x13425BC", Offset = "0x13425BC", Length = "0x13C")]
	[Token(Token = "0x6000314")]
	public static Char[] EnsureBufferSize(IArrayPool<Char> bufferPool, int size, Char[] buffer) { }

	[Address(RVA = "0x1342444", Offset = "0x1342444", Length = "0xC8")]
	[NullableContext(1)]
	[Token(Token = "0x6000312")]
	public static Char[] RentBuffer(IArrayPool<Char> bufferPool, int minSize) { }

	[Address(RVA = "0x134250C", Offset = "0x134250C", Length = "0xB0")]
	[Token(Token = "0x6000313")]
	public static void ReturnBuffer(IArrayPool<Char> bufferPool, Char[] buffer) { }

}

