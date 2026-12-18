namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002DA")]
public class HMACSHA512 : HMAC
{
	[FieldOffset(Offset = "0x61")]
	[Token(Token = "0x4000C45")]
	private bool m_useLegacyBlockSize; //Field offset: 0x61

	[Token(Token = "0x17000271")]
	private int BlockSize
	{
		[Address(RVA = "0x1171604", Offset = "0x1171604", Length = "0x18")]
		[Token(Token = "0x60017FC")]
		private get { } //Length: 24
	}

	[Address(RVA = "0x1171500", Offset = "0x1171500", Length = "0x24")]
	[Token(Token = "0x60017FA")]
	public HMACSHA512() { }

	[Address(RVA = "0x1171524", Offset = "0x1171524", Length = "0xE0")]
	[Token(Token = "0x60017FB")]
	public HMACSHA512(Byte[] key) { }

	[Address(RVA = "0x1171604", Offset = "0x1171604", Length = "0x18")]
	[Token(Token = "0x60017FC")]
	private int get_BlockSize() { }

}

