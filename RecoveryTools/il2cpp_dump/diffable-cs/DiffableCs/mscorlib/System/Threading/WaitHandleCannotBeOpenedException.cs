namespace System.Threading;

[Token(Token = "0x20001D4")]
public class WaitHandleCannotBeOpenedException : ApplicationException
{

	[Address(RVA = "0x12F716C", Offset = "0x12F716C", Length = "0x5C")]
	[Token(Token = "0x60010F1")]
	public WaitHandleCannotBeOpenedException() { }

	[Address(RVA = "0x12F71C8", Offset = "0x12F71C8", Length = "0x24")]
	[Token(Token = "0x60010F2")]
	public WaitHandleCannotBeOpenedException(string message) { }

	[Address(RVA = "0x12F71EC", Offset = "0x12F71EC", Length = "0x8")]
	[Token(Token = "0x60010F3")]
	protected WaitHandleCannotBeOpenedException(SerializationInfo info, StreamingContext context) { }

}

