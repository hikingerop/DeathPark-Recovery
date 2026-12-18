namespace UnityEngine.Purchasing;

[Token(Token = "0x2000067")]
public class ReceiptParserException : IapException
{

	[Address(RVA = "0x18887D0", Offset = "0x18887D0", Length = "0x4")]
	[Token(Token = "0x6000126")]
	public ReceiptParserException() { }

	[Address(RVA = "0x18887D4", Offset = "0x18887D4", Length = "0x4")]
	[Token(Token = "0x6000127")]
	public ReceiptParserException(string message) { }

	[Address(RVA = "0x18887D8", Offset = "0x18887D8", Length = "0x4")]
	[Token(Token = "0x6000128")]
	protected ReceiptParserException(SerializationInfo info, StreamingContext context) { }

}

