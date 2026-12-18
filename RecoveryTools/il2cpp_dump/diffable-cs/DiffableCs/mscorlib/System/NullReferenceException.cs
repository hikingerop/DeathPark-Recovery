namespace System;

[Token(Token = "0x20000EE")]
public class NullReferenceException : SystemException
{

	[Address(RVA = "0x1299EC0", Offset = "0x1299EC0", Length = "0x5C")]
	[Token(Token = "0x600086B")]
	public NullReferenceException() { }

	[Address(RVA = "0x1299F1C", Offset = "0x1299F1C", Length = "0x24")]
	[Token(Token = "0x600086C")]
	public NullReferenceException(string message) { }

	[Address(RVA = "0x1299F40", Offset = "0x1299F40", Length = "0x24")]
	[Token(Token = "0x600086D")]
	public NullReferenceException(string message, Exception innerException) { }

	[Address(RVA = "0x1299F64", Offset = "0x1299F64", Length = "0x8")]
	[Token(Token = "0x600086E")]
	protected NullReferenceException(SerializationInfo info, StreamingContext context) { }

}

