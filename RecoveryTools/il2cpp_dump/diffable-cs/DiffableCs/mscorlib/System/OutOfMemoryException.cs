namespace System;

[Token(Token = "0x200013F")]
public class OutOfMemoryException : SystemException
{

	[Address(RVA = "0x12B98B4", Offset = "0x12B98B4", Length = "0x58")]
	[Token(Token = "0x6000C14")]
	public OutOfMemoryException() { }

	[Address(RVA = "0x12B990C", Offset = "0x12B990C", Length = "0x20")]
	[Token(Token = "0x6000C15")]
	public OutOfMemoryException(string message) { }

	[Address(RVA = "0x12B992C", Offset = "0x12B992C", Length = "0x20")]
	[Token(Token = "0x6000C16")]
	public OutOfMemoryException(string message, Exception innerException) { }

	[Address(RVA = "0x12B994C", Offset = "0x12B994C", Length = "0x4")]
	[Token(Token = "0x6000C17")]
	protected OutOfMemoryException(SerializationInfo info, StreamingContext context) { }

}

