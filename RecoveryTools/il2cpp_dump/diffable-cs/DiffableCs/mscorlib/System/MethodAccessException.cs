namespace System;

[Token(Token = "0x20000E7")]
public class MethodAccessException : MemberAccessException
{

	[Address(RVA = "0x1299AFC", Offset = "0x1299AFC", Length = "0x5C")]
	[Token(Token = "0x6000858")]
	public MethodAccessException() { }

	[Address(RVA = "0x1299B58", Offset = "0x1299B58", Length = "0x24")]
	[Token(Token = "0x6000859")]
	public MethodAccessException(string message) { }

	[Address(RVA = "0x1299B7C", Offset = "0x1299B7C", Length = "0x8")]
	[Token(Token = "0x600085A")]
	protected MethodAccessException(SerializationInfo info, StreamingContext context) { }

}

