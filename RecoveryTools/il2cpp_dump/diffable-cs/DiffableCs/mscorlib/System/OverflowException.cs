namespace System;

[Token(Token = "0x20000F7")]
public class OverflowException : ArithmeticException
{

	[Address(RVA = "0x12A6FA0", Offset = "0x12A6FA0", Length = "0x5C")]
	[Token(Token = "0x60008EC")]
	public OverflowException() { }

	[Address(RVA = "0x12A6FFC", Offset = "0x12A6FFC", Length = "0x24")]
	[Token(Token = "0x60008ED")]
	public OverflowException(string message) { }

	[Address(RVA = "0x12A7020", Offset = "0x12A7020", Length = "0x24")]
	[Token(Token = "0x60008EE")]
	public OverflowException(string message, Exception innerException) { }

	[Address(RVA = "0x12A7044", Offset = "0x12A7044", Length = "0x8")]
	[Token(Token = "0x60008EF")]
	protected OverflowException(SerializationInfo info, StreamingContext context) { }

}

