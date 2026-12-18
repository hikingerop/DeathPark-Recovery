namespace System;

[Token(Token = "0x2000116")]
public class TimeoutException : SystemException
{

	[Address(RVA = "0x12AF62C", Offset = "0x12AF62C", Length = "0x58")]
	[Token(Token = "0x6000A04")]
	public TimeoutException() { }

	[Address(RVA = "0x12AF684", Offset = "0x12AF684", Length = "0x20")]
	[Token(Token = "0x6000A05")]
	public TimeoutException(string message) { }

	[Address(RVA = "0x12AF6A4", Offset = "0x12AF6A4", Length = "0x4")]
	[Token(Token = "0x6000A06")]
	protected TimeoutException(SerializationInfo info, StreamingContext context) { }

}

