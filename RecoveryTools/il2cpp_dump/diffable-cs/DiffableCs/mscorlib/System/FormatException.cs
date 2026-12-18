namespace System;

[Token(Token = "0x20000AF")]
public class FormatException : SystemException
{

	[Address(RVA = "0x127FDA4", Offset = "0x127FDA4", Length = "0x5C")]
	[Token(Token = "0x600065C")]
	public FormatException() { }

	[Address(RVA = "0x127FE00", Offset = "0x127FE00", Length = "0x24")]
	[Token(Token = "0x600065D")]
	public FormatException(string message) { }

	[Address(RVA = "0x127FE24", Offset = "0x127FE24", Length = "0x24")]
	[Token(Token = "0x600065E")]
	public FormatException(string message, Exception innerException) { }

	[Address(RVA = "0x127FE48", Offset = "0x127FE48", Length = "0x8")]
	[Token(Token = "0x600065F")]
	protected FormatException(SerializationInfo info, StreamingContext context) { }

}

