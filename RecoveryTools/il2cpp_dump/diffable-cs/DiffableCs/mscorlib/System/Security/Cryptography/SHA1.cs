namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002EC")]
public abstract class SHA1 : HashAlgorithm
{

	[Address(RVA = "0x1178CD4", Offset = "0x1178CD4", Length = "0x20")]
	[Token(Token = "0x600186F")]
	protected SHA1() { }

	[Address(RVA = "0x1178CF4", Offset = "0x1178CF4", Length = "0x54")]
	[Token(Token = "0x6001870")]
	public static SHA1 Create() { }

}

