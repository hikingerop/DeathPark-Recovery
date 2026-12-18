namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002CA")]
public class CryptographicException : SystemException
{

	[Address(RVA = "0x116E070", Offset = "0x116E070", Length = "0x6C")]
	[Token(Token = "0x60017B9")]
	public CryptographicException() { }

	[Address(RVA = "0x116DED8", Offset = "0x116DED8", Length = "0x28")]
	[Token(Token = "0x60017BA")]
	public CryptographicException(string message) { }

	[Address(RVA = "0x116E0DC", Offset = "0x116E0DC", Length = "0x98")]
	[Token(Token = "0x60017BB")]
	public CryptographicException(string format, string insert) { }

	[Address(RVA = "0x116E174", Offset = "0x116E174", Length = "0x28")]
	[Token(Token = "0x60017BC")]
	public CryptographicException(string message, Exception inner) { }

	[Address(RVA = "0x116E19C", Offset = "0x116E19C", Length = "0x8")]
	[Token(Token = "0x60017BD")]
	protected CryptographicException(SerializationInfo info, StreamingContext context) { }

}

