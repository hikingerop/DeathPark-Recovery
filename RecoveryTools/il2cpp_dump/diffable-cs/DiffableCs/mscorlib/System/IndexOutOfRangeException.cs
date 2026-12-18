namespace System;

[Token(Token = "0x20000D4")]
public sealed class IndexOutOfRangeException : SystemException
{

	[Address(RVA = "0x1292BC8", Offset = "0x1292BC8", Length = "0x5C")]
	[Token(Token = "0x6000763")]
	public IndexOutOfRangeException() { }

	[Address(RVA = "0x1292C24", Offset = "0x1292C24", Length = "0x24")]
	[Token(Token = "0x6000764")]
	public IndexOutOfRangeException(string message) { }

	[Address(RVA = "0x1292C48", Offset = "0x1292C48", Length = "0x24")]
	[Token(Token = "0x6000765")]
	public IndexOutOfRangeException(string message, Exception innerException) { }

	[Address(RVA = "0x1292C6C", Offset = "0x1292C6C", Length = "0x8")]
	[Token(Token = "0x6000766")]
	internal IndexOutOfRangeException(SerializationInfo info, StreamingContext context) { }

}

