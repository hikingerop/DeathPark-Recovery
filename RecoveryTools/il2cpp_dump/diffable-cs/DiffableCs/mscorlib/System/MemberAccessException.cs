namespace System;

[Token(Token = "0x20000E3")]
public class MemberAccessException : SystemException
{

	[Address(RVA = "0x12990C4", Offset = "0x12990C4", Length = "0x5C")]
	[Token(Token = "0x600082E")]
	public MemberAccessException() { }

	[Address(RVA = "0x1299120", Offset = "0x1299120", Length = "0x24")]
	[Token(Token = "0x600082F")]
	public MemberAccessException(string message) { }

	[Address(RVA = "0x1299144", Offset = "0x1299144", Length = "0x8")]
	[Token(Token = "0x6000830")]
	protected MemberAccessException(SerializationInfo info, StreamingContext context) { }

}

