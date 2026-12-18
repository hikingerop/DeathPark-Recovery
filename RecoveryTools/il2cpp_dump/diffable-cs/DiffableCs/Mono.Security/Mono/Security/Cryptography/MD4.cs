namespace Mono.Security.Cryptography;

[Token(Token = "0x2000038")]
public abstract class MD4 : HashAlgorithm
{

	[Address(RVA = "0x1109B90", Offset = "0x1109B90", Length = "0x20")]
	[Token(Token = "0x6000163")]
	protected MD4() { }

	[Address(RVA = "0x1109BB0", Offset = "0x1109BB0", Length = "0x50")]
	[Token(Token = "0x6000164")]
	public static MD4 Create() { }

}

