namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002E3")]
public abstract class Rijndael : SymmetricAlgorithm
{
	[Token(Token = "0x4000C55")]
	private static KeySizes[] s_legalBlockSizes; //Field offset: 0x0
	[Token(Token = "0x4000C56")]
	private static KeySizes[] s_legalKeySizes; //Field offset: 0x8

	[Address(RVA = "0x11729E4", Offset = "0x11729E4", Length = "0x114")]
	[Token(Token = "0x600182D")]
	private static Rijndael() { }

	[Address(RVA = "0x1172968", Offset = "0x1172968", Length = "0x7C")]
	[Token(Token = "0x600182C")]
	protected Rijndael() { }

}

