namespace System;

[Token(Token = "0x20000D9")]
public class InvalidCastException : SystemException
{

	[Address(RVA = "0x12976E4", Offset = "0x12976E4", Length = "0x5C")]
	[Token(Token = "0x60007C9")]
	public InvalidCastException() { }

	[Address(RVA = "0x1294D14", Offset = "0x1294D14", Length = "0x24")]
	[Token(Token = "0x60007CA")]
	public InvalidCastException(string message) { }

	[Address(RVA = "0x1297740", Offset = "0x1297740", Length = "0x24")]
	[Token(Token = "0x60007CB")]
	public InvalidCastException(string message, Exception innerException) { }

	[Address(RVA = "0x1297764", Offset = "0x1297764", Length = "0x8")]
	[Token(Token = "0x60007CC")]
	protected InvalidCastException(SerializationInfo info, StreamingContext context) { }

}

