namespace System.Security.Cryptography;

[Token(Token = "0x20002C3")]
[TypeForwardedFrom("System.Core, Version=2.0.5.0, Culture=Neutral, PublicKeyToken=7cec85d7bea7798e")]
public abstract class Aes : SymmetricAlgorithm
{
	[Token(Token = "0x4000C0E")]
	private static KeySizes[] s_legalBlockSizes; //Field offset: 0x0
	[Token(Token = "0x4000C0F")]
	private static KeySizes[] s_legalKeySizes; //Field offset: 0x8

	[Address(RVA = "0x116DC14", Offset = "0x116DC14", Length = "0x11C")]
	[Token(Token = "0x60017A5")]
	private static Aes() { }

	[Address(RVA = "0x116DB90", Offset = "0x116DB90", Length = "0x84")]
	[Token(Token = "0x60017A4")]
	protected Aes() { }

}

