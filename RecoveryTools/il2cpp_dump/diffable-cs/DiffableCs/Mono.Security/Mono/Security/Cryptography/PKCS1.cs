namespace Mono.Security.Cryptography;

[Token(Token = "0x200003A")]
public sealed class PKCS1
{
	[Token(Token = "0x400020E")]
	private static Byte[] emptySHA1; //Field offset: 0x0
	[Token(Token = "0x400020F")]
	private static Byte[] emptySHA256; //Field offset: 0x8
	[Token(Token = "0x4000210")]
	private static Byte[] emptySHA384; //Field offset: 0x10
	[Token(Token = "0x4000211")]
	private static Byte[] emptySHA512; //Field offset: 0x18

	[Address(RVA = "0x110B874", Offset = "0x110B874", Length = "0x150")]
	[Token(Token = "0x600017D")]
	private static PKCS1() { }

	[Address(RVA = "0x110A930", Offset = "0x110A930", Length = "0x68")]
	[Token(Token = "0x6000174")]
	private static bool Compare(Byte[] array1, Byte[] array2) { }

	[Address(RVA = "0x110B484", Offset = "0x110B484", Length = "0x3F0")]
	[Token(Token = "0x600017C")]
	internal static HashAlgorithm CreateFromName(string name) { }

	[Address(RVA = "0x110B428", Offset = "0x110B428", Length = "0x5C")]
	[Token(Token = "0x600017B")]
	internal static HashAlgorithm CreateFromOid(string oid) { }

	[Address(RVA = "0x110ACD8", Offset = "0x110ACD8", Length = "0x348")]
	[Token(Token = "0x6000179")]
	public static Byte[] Encode_v15(HashAlgorithm hash, Byte[] hashValue, int emLength) { }

	[Address(RVA = "0x110B020", Offset = "0x110B020", Length = "0x38C")]
	[Token(Token = "0x600017A")]
	internal static string HashNameFromOid(string oid, bool throwOnError = true) { }

	[Address(RVA = "0x110A998", Offset = "0x110A998", Length = "0x8C")]
	[Token(Token = "0x6000175")]
	public static Byte[] I2OSP(Byte[] x, int size) { }

	[Address(RVA = "0x110AA24", Offset = "0x110AA24", Length = "0xC4")]
	[Token(Token = "0x6000176")]
	public static Byte[] OS2IP(Byte[] x) { }

	[Address(RVA = "0x110AAE8", Offset = "0x110AAE8", Length = "0x18")]
	[Token(Token = "0x6000177")]
	public static Byte[] RSAVP1(RSA rsa, Byte[] s) { }

	[Address(RVA = "0x110AB00", Offset = "0x110AB00", Length = "0x1D8")]
	[Token(Token = "0x6000178")]
	public static bool Verify_v15(RSA rsa, HashAlgorithm hash, Byte[] hashValue, Byte[] signature, bool tryNonStandardEncoding) { }

}

