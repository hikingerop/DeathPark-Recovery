namespace System;

[Token(Token = "0x20000FB")]
public class PlatformNotSupportedException : NotSupportedException
{

	[Address(RVA = "0x12A88D0", Offset = "0x12A88D0", Length = "0x5C")]
	[Token(Token = "0x6000907")]
	public PlatformNotSupportedException() { }

	[Address(RVA = "0x12A892C", Offset = "0x12A892C", Length = "0x24")]
	[Token(Token = "0x6000908")]
	public PlatformNotSupportedException(string message) { }

	[Address(RVA = "0x12A8950", Offset = "0x12A8950", Length = "0x8")]
	[Token(Token = "0x6000909")]
	protected PlatformNotSupportedException(SerializationInfo info, StreamingContext context) { }

}

