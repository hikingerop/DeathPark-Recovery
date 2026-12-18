namespace System;

[Token(Token = "0x2000110")]
public class SystemException : Exception
{

	[Address(RVA = "0x12AE5A0", Offset = "0x12AE5A0", Length = "0x80")]
	[Token(Token = "0x60009CD")]
	public SystemException() { }

	[Address(RVA = "0x12A6E54", Offset = "0x12A6E54", Length = "0x78")]
	[Token(Token = "0x60009CE")]
	public SystemException(string message) { }

	[Address(RVA = "0x12AE620", Offset = "0x12AE620", Length = "0x80")]
	[Token(Token = "0x60009CF")]
	public SystemException(string message, Exception innerException) { }

	[Address(RVA = "0x12A6F20", Offset = "0x12A6F20", Length = "0x80")]
	[Token(Token = "0x60009D0")]
	protected SystemException(SerializationInfo info, StreamingContext context) { }

}

