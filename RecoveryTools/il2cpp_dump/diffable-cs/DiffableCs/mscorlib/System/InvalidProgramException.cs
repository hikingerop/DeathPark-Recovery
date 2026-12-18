namespace System;

[Token(Token = "0x20000DB")]
public sealed class InvalidProgramException : SystemException
{

	[Address(RVA = "0x1297818", Offset = "0x1297818", Length = "0x5C")]
	[Token(Token = "0x60007D1")]
	public InvalidProgramException() { }

	[Address(RVA = "0x1297874", Offset = "0x1297874", Length = "0x24")]
	[Token(Token = "0x60007D2")]
	public InvalidProgramException(string message) { }

	[Address(RVA = "0x1297898", Offset = "0x1297898", Length = "0x8")]
	[Token(Token = "0x60007D3")]
	internal InvalidProgramException(SerializationInfo info, StreamingContext context) { }

}

