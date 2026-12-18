namespace System;

[Token(Token = "0x200008C")]
public class ArithmeticException : SystemException
{

	[Address(RVA = "0x1226334", Offset = "0x1226334", Length = "0x5C")]
	[Token(Token = "0x60003B2")]
	public ArithmeticException() { }

	[Address(RVA = "0x1226390", Offset = "0x1226390", Length = "0x24")]
	[Token(Token = "0x60003B3")]
	public ArithmeticException(string message) { }

	[Address(RVA = "0x12263B4", Offset = "0x12263B4", Length = "0x24")]
	[Token(Token = "0x60003B4")]
	public ArithmeticException(string message, Exception innerException) { }

	[Address(RVA = "0x12263D8", Offset = "0x12263D8", Length = "0x8")]
	[Token(Token = "0x60003B5")]
	protected ArithmeticException(SerializationInfo info, StreamingContext context) { }

}

