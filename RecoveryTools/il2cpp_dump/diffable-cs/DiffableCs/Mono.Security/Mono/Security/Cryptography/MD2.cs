namespace Mono.Security.Cryptography;

[Token(Token = "0x2000036")]
public abstract class MD2 : HashAlgorithm
{

	[Address(RVA = "0x11094B0", Offset = "0x11094B0", Length = "0x20")]
	[Token(Token = "0x600015A")]
	protected MD2() { }

	[Address(RVA = "0x11094D0", Offset = "0x11094D0", Length = "0x50")]
	[Token(Token = "0x600015B")]
	public static MD2 Create() { }

}

