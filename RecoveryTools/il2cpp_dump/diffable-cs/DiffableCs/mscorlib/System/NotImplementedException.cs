namespace System;

[Token(Token = "0x20000EC")]
public class NotImplementedException : SystemException
{

	[Address(RVA = "0x1299DB0", Offset = "0x1299DB0", Length = "0x5C")]
	[Token(Token = "0x6000864")]
	public NotImplementedException() { }

	[Address(RVA = "0x1299E0C", Offset = "0x1299E0C", Length = "0x24")]
	[Token(Token = "0x6000865")]
	public NotImplementedException(string message) { }

	[Address(RVA = "0x1299E30", Offset = "0x1299E30", Length = "0x8")]
	[Token(Token = "0x6000866")]
	protected NotImplementedException(SerializationInfo info, StreamingContext context) { }

}

