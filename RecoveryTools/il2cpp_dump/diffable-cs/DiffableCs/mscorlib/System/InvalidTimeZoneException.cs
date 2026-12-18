namespace System;

[Token(Token = "0x20000DC")]
[TypeForwardedFrom("System.Core, Version=2.0.5.0, Culture=Neutral, PublicKeyToken=7cec85d7bea7798e")]
public class InvalidTimeZoneException : Exception
{

	[Address(RVA = "0x12978A0", Offset = "0x12978A0", Length = "0x58")]
	[Token(Token = "0x60007D4")]
	public InvalidTimeZoneException() { }

	[Address(RVA = "0x12978F8", Offset = "0x12978F8", Length = "0x68")]
	[Token(Token = "0x60007D5")]
	public InvalidTimeZoneException(string message) { }

	[Address(RVA = "0x1297960", Offset = "0x1297960", Length = "0x80")]
	[Token(Token = "0x60007D6")]
	protected InvalidTimeZoneException(SerializationInfo info, StreamingContext context) { }

}

