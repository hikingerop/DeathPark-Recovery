namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002D9")]
public class HMACSHA384 : HMAC
{
	[FieldOffset(Offset = "0x61")]
	[Token(Token = "0x4000C44")]
	private bool m_useLegacyBlockSize; //Field offset: 0x61

	[Token(Token = "0x17000270")]
	private int BlockSize
	{
		[Address(RVA = "0x11714E8", Offset = "0x11714E8", Length = "0x18")]
		[Token(Token = "0x60017F9")]
		private get { } //Length: 24
	}

	[Address(RVA = "0x11712C4", Offset = "0x11712C4", Length = "0x24")]
	[Token(Token = "0x60017F7")]
	public HMACSHA384() { }

	[Address(RVA = "0x11712E8", Offset = "0x11712E8", Length = "0xD8")]
	[Token(Token = "0x60017F8")]
	public HMACSHA384(Byte[] key) { }

	[Address(RVA = "0x11714E8", Offset = "0x11714E8", Length = "0x18")]
	[Token(Token = "0x60017F9")]
	private int get_BlockSize() { }

}

