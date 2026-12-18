namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002E7")]
public abstract class RIPEMD160 : HashAlgorithm
{

	[Address(RVA = "0x1175D4C", Offset = "0x1175D4C", Length = "0x20")]
	[Token(Token = "0x6001848")]
	protected RIPEMD160() { }

	[Address(RVA = "0x1175D6C", Offset = "0x1175D6C", Length = "0x50")]
	[Token(Token = "0x6001849")]
	public static RIPEMD160 Create() { }

}

