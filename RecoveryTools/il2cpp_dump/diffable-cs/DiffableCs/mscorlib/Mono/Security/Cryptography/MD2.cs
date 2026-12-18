namespace Mono.Security.Cryptography;

[Token(Token = "0x2000044")]
internal abstract class MD2 : HashAlgorithm
{

	[Address(RVA = "0x11357AC", Offset = "0x11357AC", Length = "0x20")]
	[Token(Token = "0x600012D")]
	protected MD2() { }

	[Address(RVA = "0x11357CC", Offset = "0x11357CC", Length = "0x50")]
	[Token(Token = "0x600012E")]
	public static MD2 Create() { }

}

