namespace Mono.Security.Cryptography;

[Token(Token = "0x2000048")]
internal sealed class PKCS1
{
	[Token(Token = "0x4000153")]
	private static Byte[] emptySHA1; //Field offset: 0x0
	[Token(Token = "0x4000154")]
	private static Byte[] emptySHA256; //Field offset: 0x8
	[Token(Token = "0x4000155")]
	private static Byte[] emptySHA384; //Field offset: 0x10
	[Token(Token = "0x4000156")]
	private static Byte[] emptySHA512; //Field offset: 0x18

	[Address(RVA = "0x113791C", Offset = "0x113791C", Length = "0x3B4")]
	[Token(Token = "0x6000150")]
	private static PKCS1() { }

	[Address(RVA = "0x1136C2C", Offset = "0x1136C2C", Length = "0x68")]
	[Token(Token = "0x6000147")]
	private static bool Compare(Byte[] array1, Byte[] array2) { }

	[Address(RVA = "0x11371E4", Offset = "0x11371E4", Length = "0x3F4")]
	[Token(Token = "0x600014F")]
	internal static HashAlgorithm CreateFromName(string name) { }

	[Address(RVA = "0x11375D8", Offset = "0x11375D8", Length = "0x344")]
	[Token(Token = "0x600014E")]
	public static Byte[] Encode_v15(HashAlgorithm hash, Byte[] hashValue, int emLength) { }

	[Address(RVA = "0x1136C94", Offset = "0x1136C94", Length = "0x8C")]
	[Token(Token = "0x6000148")]
	public static Byte[] I2OSP(Byte[] x, int size) { }

	[Address(RVA = "0x1136D20", Offset = "0x1136D20", Length = "0xC4")]
	[Token(Token = "0x6000149")]
	public static Byte[] OS2IP(Byte[] x) { }

	[Address(RVA = "0x1136DE4", Offset = "0x1136DE4", Length = "0x18")]
	[Token(Token = "0x600014A")]
	public static Byte[] RSAVP1(RSA rsa, Byte[] s) { }

	[Address(RVA = "0x1136DFC", Offset = "0x1136DFC", Length = "0x80")]
	[Token(Token = "0x600014B")]
	public static bool Verify_v15(RSA rsa, HashAlgorithm hash, Byte[] hashValue, Byte[] signature) { }

	[Address(RVA = "0x1137054", Offset = "0x1137054", Length = "0x190")]
	[Token(Token = "0x600014C")]
	internal static bool Verify_v15(RSA rsa, string hashName, Byte[] hashValue, Byte[] signature) { }

	[Address(RVA = "0x1136E7C", Offset = "0x1136E7C", Length = "0x1D8")]
	[Token(Token = "0x600014D")]
	public static bool Verify_v15(RSA rsa, HashAlgorithm hash, Byte[] hashValue, Byte[] signature, bool tryNonStandardEncoding) { }

}

