namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002F2")]
public abstract class SHA512 : HashAlgorithm
{

	[Address(RVA = "0x117AFC4", Offset = "0x117AFC4", Length = "0x20")]
	[Token(Token = "0x60018A0")]
	protected SHA512() { }

	[Address(RVA = "0x117AFE4", Offset = "0x117AFE4", Length = "0x50")]
	[Token(Token = "0x60018A1")]
	public static SHA512 Create() { }

}

