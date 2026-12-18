namespace Mono.Security.Cryptography;

[Token(Token = "0x2000042")]
internal sealed class KeyBuilder
{
	[Token(Token = "0x400013E")]
	private static RandomNumberGenerator rng; //Field offset: 0x0

	[Token(Token = "0x17000019")]
	private static RandomNumberGenerator Rng
	{
		[Address(RVA = "0x1133DF4", Offset = "0x1133DF4", Length = "0x68")]
		[Token(Token = "0x600010E")]
		private get { } //Length: 104
	}

	[Address(RVA = "0x1133DF4", Offset = "0x1133DF4", Length = "0x68")]
	[Token(Token = "0x600010E")]
	private static RandomNumberGenerator get_Rng() { }

	[Address(RVA = "0x1133ECC", Offset = "0x1133ECC", Length = "0x70")]
	[Token(Token = "0x6000110")]
	public static Byte[] IV(int size) { }

	[Address(RVA = "0x1133E5C", Offset = "0x1133E5C", Length = "0x70")]
	[Token(Token = "0x600010F")]
	public static Byte[] Key(int size) { }

}

