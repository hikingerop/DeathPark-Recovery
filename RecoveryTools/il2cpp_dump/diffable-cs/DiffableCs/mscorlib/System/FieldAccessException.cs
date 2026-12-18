namespace System;

[Token(Token = "0x20000AD")]
public class FieldAccessException : MemberAccessException
{

	[Address(RVA = "0x127FD14", Offset = "0x127FD14", Length = "0x5C")]
	[Token(Token = "0x6000658")]
	public FieldAccessException() { }

	[Address(RVA = "0x127FD70", Offset = "0x127FD70", Length = "0x24")]
	[Token(Token = "0x6000659")]
	public FieldAccessException(string message) { }

	[Address(RVA = "0x127FD94", Offset = "0x127FD94", Length = "0x8")]
	[Token(Token = "0x600065A")]
	protected FieldAccessException(SerializationInfo info, StreamingContext context) { }

}

