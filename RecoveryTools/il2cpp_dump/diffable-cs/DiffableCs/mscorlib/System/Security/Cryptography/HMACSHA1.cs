namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002D7")]
public class HMACSHA1 : HMAC
{

	[Address(RVA = "0x117081C", Offset = "0x117081C", Length = "0x28")]
	[Token(Token = "0x60017F2")]
	public HMACSHA1() { }

	[Address(RVA = "0x1170EE0", Offset = "0x1170EE0", Length = "0x8")]
	[Token(Token = "0x60017F3")]
	public HMACSHA1(Byte[] key) { }

	[Address(RVA = "0x1170EE8", Offset = "0x1170EE8", Length = "0xB4")]
	[Token(Token = "0x60017F4")]
	public HMACSHA1(Byte[] key, bool useManagedSha1) { }

}

