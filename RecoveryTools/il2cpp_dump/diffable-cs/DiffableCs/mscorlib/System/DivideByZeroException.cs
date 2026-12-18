namespace System;

[Token(Token = "0x20000A5")]
public class DivideByZeroException : ArithmeticException
{

	[Address(RVA = "0x127E780", Offset = "0x127E780", Length = "0x5C")]
	[Token(Token = "0x600061F")]
	public DivideByZeroException() { }

	[Address(RVA = "0x127E7DC", Offset = "0x127E7DC", Length = "0x24")]
	[Token(Token = "0x6000620")]
	public DivideByZeroException(string message) { }

	[Address(RVA = "0x127E800", Offset = "0x127E800", Length = "0x24")]
	[Token(Token = "0x6000621")]
	public DivideByZeroException(string message, Exception innerException) { }

	[Address(RVA = "0x127E824", Offset = "0x127E824", Length = "0x8")]
	[Token(Token = "0x6000622")]
	protected DivideByZeroException(SerializationInfo info, StreamingContext context) { }

}

