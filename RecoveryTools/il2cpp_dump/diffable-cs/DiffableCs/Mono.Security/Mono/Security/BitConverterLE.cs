namespace Mono.Security;

[Token(Token = "0x2000005")]
internal sealed class BitConverterLE
{

	[Address(RVA = "0x10F4E64", Offset = "0x10F4E64", Length = "0x18")]
	[Token(Token = "0x600001C")]
	internal static Byte[] GetBytes(int value) { }

	[Address(RVA = "0x10F5AB8", Offset = "0x10F5AB8", Length = "0x14")]
	[Token(Token = "0x600001D")]
	internal static Byte[] GetBytes(long value) { }

	[Address(RVA = "0x10F5948", Offset = "0x10F5948", Length = "0x98")]
	[Token(Token = "0x600001A")]
	private static Byte[] GetUIntBytes(Byte* bytes) { }

	[Address(RVA = "0x10F59E0", Offset = "0x10F59E0", Length = "0xD8")]
	[Token(Token = "0x600001B")]
	private static Byte[] GetULongBytes(Byte* bytes) { }

	[Address(RVA = "0x10F5B9C", Offset = "0x10F5B9C", Length = "0x24")]
	[Token(Token = "0x6000020")]
	internal static int ToInt32(Byte[] value, int startIndex) { }

	[Address(RVA = "0x10F5BC0", Offset = "0x10F5BC0", Length = "0x24")]
	[Token(Token = "0x6000021")]
	internal static ushort ToUInt16(Byte[] value, int startIndex) { }

	[Address(RVA = "0x10F5BE4", Offset = "0x10F5BE4", Length = "0x24")]
	[Token(Token = "0x6000022")]
	internal static uint ToUInt32(Byte[] value, int startIndex) { }

	[Address(RVA = "0x10F5B18", Offset = "0x10F5B18", Length = "0x84")]
	[Token(Token = "0x600001F")]
	private static void UIntFromBytes(Byte* dst, Byte[] src, int startIndex) { }

	[Address(RVA = "0x10F5ACC", Offset = "0x10F5ACC", Length = "0x4C")]
	[Token(Token = "0x600001E")]
	private static void UShortFromBytes(Byte* dst, Byte[] src, int startIndex) { }

}

