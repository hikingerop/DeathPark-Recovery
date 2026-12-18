namespace Mono.Security;

[Token(Token = "0x2000041")]
internal sealed class BitConverterLE
{

	[Address(RVA = "0x1133CA8", Offset = "0x1133CA8", Length = "0x18")]
	[Token(Token = "0x6000108")]
	internal static Byte[] GetBytes(float value) { }

	[Address(RVA = "0x1133CC0", Offset = "0x1133CC0", Length = "0x18")]
	[Token(Token = "0x6000109")]
	internal static Byte[] GetBytes(double value) { }

	[Address(RVA = "0x1133B38", Offset = "0x1133B38", Length = "0x98")]
	[Token(Token = "0x6000106")]
	private static Byte[] GetUIntBytes(Byte* bytes) { }

	[Address(RVA = "0x1133BD0", Offset = "0x1133BD0", Length = "0xD8")]
	[Token(Token = "0x6000107")]
	private static Byte[] GetULongBytes(Byte* bytes) { }

	[Address(RVA = "0x1133DD4", Offset = "0x1133DD4", Length = "0x20")]
	[Token(Token = "0x600010D")]
	internal static double ToDouble(Byte[] value, int startIndex) { }

	[Address(RVA = "0x1133DB0", Offset = "0x1133DB0", Length = "0x24")]
	[Token(Token = "0x600010C")]
	internal static float ToSingle(Byte[] value, int startIndex) { }

	[Address(RVA = "0x1133CD8", Offset = "0x1133CD8", Length = "0x84")]
	[Token(Token = "0x600010A")]
	private static void UIntFromBytes(Byte* dst, Byte[] src, int startIndex) { }

	[Address(RVA = "0x1133D5C", Offset = "0x1133D5C", Length = "0x54")]
	[Token(Token = "0x600010B")]
	private static void ULongFromBytes(Byte* dst, Byte[] src, int startIndex) { }

}

