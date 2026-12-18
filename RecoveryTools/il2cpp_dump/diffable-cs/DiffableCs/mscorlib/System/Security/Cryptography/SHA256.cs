namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002EE")]
public abstract class SHA256 : HashAlgorithm
{

	[Address(RVA = "0x1179538", Offset = "0x1179538", Length = "0x20")]
	[Token(Token = "0x600187A")]
	protected SHA256() { }

	[Address(RVA = "0x1179558", Offset = "0x1179558", Length = "0x50")]
	[Token(Token = "0x600187B")]
	public static SHA256 Create() { }

}

