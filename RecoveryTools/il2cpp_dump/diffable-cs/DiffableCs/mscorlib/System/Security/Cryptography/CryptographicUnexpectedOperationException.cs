namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002CB")]
public class CryptographicUnexpectedOperationException : CryptographicException
{

	[Address(RVA = "0x116E1A4", Offset = "0x116E1A4", Length = "0x24")]
	[Token(Token = "0x60017BE")]
	public CryptographicUnexpectedOperationException() { }

	[Address(RVA = "0x116D458", Offset = "0x116D458", Length = "0x48")]
	[Token(Token = "0x60017BF")]
	public CryptographicUnexpectedOperationException(string message) { }

	[Address(RVA = "0x116E1C8", Offset = "0x116E1C8", Length = "0x8")]
	[Token(Token = "0x60017C0")]
	protected CryptographicUnexpectedOperationException(SerializationInfo info, StreamingContext context) { }

}

