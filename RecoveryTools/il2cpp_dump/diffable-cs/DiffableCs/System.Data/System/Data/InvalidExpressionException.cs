namespace System.Data;

[Token(Token = "0x2000065")]
public class InvalidExpressionException : DataException
{

	[Address(RVA = "0x1494010", Offset = "0x1494010", Length = "0x8")]
	[Token(Token = "0x6000599")]
	protected InvalidExpressionException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1494018", Offset = "0x1494018", Length = "0x8")]
	[Token(Token = "0x600059A")]
	public InvalidExpressionException() { }

	[Address(RVA = "0x1494020", Offset = "0x1494020", Length = "0x8")]
	[Token(Token = "0x600059B")]
	public InvalidExpressionException(string s) { }

}

