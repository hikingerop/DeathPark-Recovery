namespace System;

[Token(Token = "0x2000088")]
public class ApplicationException : Exception
{

	[Address(RVA = "0x1225B3C", Offset = "0x1225B3C", Length = "0x80")]
	[Token(Token = "0x600039B")]
	public ApplicationException() { }

	[Address(RVA = "0x1225BBC", Offset = "0x1225BBC", Length = "0x78")]
	[Token(Token = "0x600039C")]
	public ApplicationException(string message) { }

	[Address(RVA = "0x1225C34", Offset = "0x1225C34", Length = "0x80")]
	[Token(Token = "0x600039D")]
	public ApplicationException(string message, Exception innerException) { }

	[Address(RVA = "0x1225CB4", Offset = "0x1225CB4", Length = "0x80")]
	[Token(Token = "0x600039E")]
	protected ApplicationException(SerializationInfo info, StreamingContext context) { }

}

