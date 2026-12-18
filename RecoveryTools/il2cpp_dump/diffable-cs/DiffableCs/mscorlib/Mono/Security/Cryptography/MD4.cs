namespace Mono.Security.Cryptography;

[Token(Token = "0x2000046")]
internal abstract class MD4 : HashAlgorithm
{

	[Address(RVA = "0x1135E8C", Offset = "0x1135E8C", Length = "0x20")]
	[Token(Token = "0x6000136")]
	protected MD4() { }

	[Address(RVA = "0x1135EAC", Offset = "0x1135EAC", Length = "0x50")]
	[Token(Token = "0x6000137")]
	public static MD4 Create() { }

}

