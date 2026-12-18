namespace System.Threading;

[Token(Token = "0x20001D2")]
public class ThreadStateException : SystemException
{

	[Address(RVA = "0x12F7074", Offset = "0x12F7074", Length = "0x5C")]
	[Token(Token = "0x60010ED")]
	public ThreadStateException() { }

	[Address(RVA = "0x12F70D0", Offset = "0x12F70D0", Length = "0x24")]
	[Token(Token = "0x60010EE")]
	public ThreadStateException(string message) { }

	[Address(RVA = "0x12F70F4", Offset = "0x12F70F4", Length = "0x8")]
	[Token(Token = "0x60010EF")]
	protected ThreadStateException(SerializationInfo info, StreamingContext context) { }

}

