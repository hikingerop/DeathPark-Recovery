namespace UnityEngine.Purchasing;

[Token(Token = "0x2000068")]
public class InvalidProductTypeException : ReceiptParserException
{

	[Address(RVA = "0x1885CB4", Offset = "0x1885CB4", Length = "0x4")]
	[Token(Token = "0x6000129")]
	public InvalidProductTypeException() { }

	[Address(RVA = "0x18887DC", Offset = "0x18887DC", Length = "0x4")]
	[Token(Token = "0x600012A")]
	protected InvalidProductTypeException(SerializationInfo info, StreamingContext context) { }

}

