namespace System.Buffers.Binary;

[Token(Token = "0x2000608")]
public static class BinaryPrimitives
{

	[Address(RVA = "0x1255634", Offset = "0x1255634", Length = "0x8")]
	[Token(Token = "0x6002D1A")]
	public static int ReverseEndianness(int value) { }

	[Address(RVA = "0x125563C", Offset = "0x125563C", Length = "0xC")]
	[CLSCompliant(False)]
	[Token(Token = "0x6002D1B")]
	public static ushort ReverseEndianness(ushort value) { }

	[Address(RVA = "0x1255648", Offset = "0x1255648", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6002D1C")]
	public static uint ReverseEndianness(uint value) { }

}

