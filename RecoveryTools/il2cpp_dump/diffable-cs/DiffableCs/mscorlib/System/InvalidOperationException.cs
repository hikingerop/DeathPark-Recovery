namespace System;

[Token(Token = "0x20000DA")]
public class InvalidOperationException : SystemException
{

	[Address(RVA = "0x129776C", Offset = "0x129776C", Length = "0x5C")]
	[Token(Token = "0x60007CD")]
	public InvalidOperationException() { }

	[Address(RVA = "0x12977C8", Offset = "0x12977C8", Length = "0x24")]
	[Token(Token = "0x60007CE")]
	public InvalidOperationException(string message) { }

	[Address(RVA = "0x12977EC", Offset = "0x12977EC", Length = "0x24")]
	[Token(Token = "0x60007CF")]
	public InvalidOperationException(string message, Exception innerException) { }

	[Address(RVA = "0x1297810", Offset = "0x1297810", Length = "0x8")]
	[Token(Token = "0x60007D0")]
	protected InvalidOperationException(SerializationInfo info, StreamingContext context) { }

}

