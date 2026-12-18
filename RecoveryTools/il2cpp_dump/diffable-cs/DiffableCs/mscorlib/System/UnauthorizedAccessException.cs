namespace System;

[Token(Token = "0x2000123")]
public class UnauthorizedAccessException : SystemException
{

	[Address(RVA = "0x12B59FC", Offset = "0x12B59FC", Length = "0x58")]
	[Token(Token = "0x6000B2D")]
	public UnauthorizedAccessException() { }

	[Address(RVA = "0x12B5A54", Offset = "0x12B5A54", Length = "0x20")]
	[Token(Token = "0x6000B2E")]
	public UnauthorizedAccessException(string message) { }

	[Address(RVA = "0x12B5A74", Offset = "0x12B5A74", Length = "0x20")]
	[Token(Token = "0x6000B2F")]
	public UnauthorizedAccessException(string message, Exception inner) { }

	[Address(RVA = "0x12B5A94", Offset = "0x12B5A94", Length = "0x4")]
	[Token(Token = "0x6000B30")]
	protected UnauthorizedAccessException(SerializationInfo info, StreamingContext context) { }

}

