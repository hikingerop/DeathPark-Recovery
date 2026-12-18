namespace System;

[Token(Token = "0x2000108")]
public sealed class StackOverflowException : SystemException
{

	[Address(RVA = "0x12AD4F0", Offset = "0x12AD4F0", Length = "0x58")]
	[Token(Token = "0x60009A5")]
	public StackOverflowException() { }

	[Address(RVA = "0x12AD548", Offset = "0x12AD548", Length = "0x20")]
	[Token(Token = "0x60009A6")]
	public StackOverflowException(string message) { }

	[Address(RVA = "0x12AD568", Offset = "0x12AD568", Length = "0x4")]
	[Token(Token = "0x60009A7")]
	internal StackOverflowException(SerializationInfo info, StreamingContext context) { }

}

