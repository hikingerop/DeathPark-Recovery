namespace Internal.Cryptography;

[Extension]
[Token(Token = "0x2000064")]
internal static class Helpers
{

	[Address(RVA = "0x114169C", Offset = "0x114169C", Length = "0x78")]
	[Extension]
	[Token(Token = "0x6000207")]
	public static Byte[] CloneByteArray(Byte[] src) { }

	[Address(RVA = "0x11417F4", Offset = "0x11417F4", Length = "0x1C")]
	[Token(Token = "0x600020A")]
	private static char NibbleToHex(byte b) { }

	[Address(RVA = "0x1141714", Offset = "0x1141714", Length = "0xE0")]
	[Extension]
	[Token(Token = "0x6000208")]
	public static Char[] ToHexArrayUpper(Byte[] bytes) { }

	[Address(RVA = "0x1141810", Offset = "0x1141810", Length = "0x10")]
	[Extension]
	[Token(Token = "0x6000209")]
	public static string ToHexStringUpper(Byte[] bytes) { }

}

