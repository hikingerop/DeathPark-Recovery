namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002D5")]
public class HMACMD5 : HMAC
{

	[Address(RVA = "0x1170C00", Offset = "0x1170C00", Length = "0x24")]
	[Token(Token = "0x60017EE")]
	public HMACMD5() { }

	[Address(RVA = "0x1170C24", Offset = "0x1170C24", Length = "0xBC")]
	[Token(Token = "0x60017EF")]
	public HMACMD5(Byte[] key) { }

}

