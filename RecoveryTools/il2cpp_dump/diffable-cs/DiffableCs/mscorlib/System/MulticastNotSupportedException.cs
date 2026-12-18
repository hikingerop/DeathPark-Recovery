namespace System;

[Token(Token = "0x20000EA")]
public sealed class MulticastNotSupportedException : SystemException
{

	[Address(RVA = "0x1299D20", Offset = "0x1299D20", Length = "0x5C")]
	[Token(Token = "0x6000860")]
	public MulticastNotSupportedException() { }

	[Address(RVA = "0x1299D7C", Offset = "0x1299D7C", Length = "0x24")]
	[Token(Token = "0x6000861")]
	public MulticastNotSupportedException(string message) { }

	[Address(RVA = "0x1299DA0", Offset = "0x1299DA0", Length = "0x8")]
	[Token(Token = "0x6000862")]
	internal MulticastNotSupportedException(SerializationInfo info, StreamingContext context) { }

}

