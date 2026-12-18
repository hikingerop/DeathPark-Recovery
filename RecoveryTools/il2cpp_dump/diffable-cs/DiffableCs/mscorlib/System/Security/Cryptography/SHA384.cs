namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002F0")]
public abstract class SHA384 : HashAlgorithm
{

	[Address(RVA = "0x117A26C", Offset = "0x117A26C", Length = "0x20")]
	[Token(Token = "0x600188D")]
	protected SHA384() { }

	[Address(RVA = "0x117A28C", Offset = "0x117A28C", Length = "0x50")]
	[Token(Token = "0x600188E")]
	public static SHA384 Create() { }

}

