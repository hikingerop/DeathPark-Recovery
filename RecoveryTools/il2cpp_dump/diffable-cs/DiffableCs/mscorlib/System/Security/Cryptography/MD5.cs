namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002DF")]
public abstract class MD5 : HashAlgorithm
{

	[Address(RVA = "0x1172168", Offset = "0x1172168", Length = "0x20")]
	[Token(Token = "0x6001819")]
	protected MD5() { }

	[Address(RVA = "0x1172188", Offset = "0x1172188", Length = "0x54")]
	[Token(Token = "0x600181A")]
	public static MD5 Create() { }

}

