namespace UnityEngine.Purchasing;

[Token(Token = "0x200006A")]
public class NullReceiptException : ReceiptParserException
{

	[Address(RVA = "0x1888590", Offset = "0x1888590", Length = "0x4")]
	[Token(Token = "0x600012D")]
	public NullReceiptException() { }

	[Address(RVA = "0x18887E4", Offset = "0x18887E4", Length = "0x4")]
	[Token(Token = "0x600012E")]
	protected NullReceiptException(SerializationInfo info, StreamingContext context) { }

}

