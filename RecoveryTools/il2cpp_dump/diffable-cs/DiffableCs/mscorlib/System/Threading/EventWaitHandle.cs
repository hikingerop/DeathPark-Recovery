namespace System.Threading;

[ComVisible(True)]
[Token(Token = "0x20001F5")]
public class EventWaitHandle : WaitHandle
{

	[Address(RVA = "0x12F6B08", Offset = "0x12F6B08", Length = "0x8")]
	[Token(Token = "0x600119F")]
	public EventWaitHandle(bool initialState, EventResetMode mode) { }

	[Address(RVA = "0x12FDCC4", Offset = "0x12FDCC4", Length = "0x2A8")]
	[Token(Token = "0x60011A0")]
	public EventWaitHandle(bool initialState, EventResetMode mode, string name) { }

	[Address(RVA = "0x12FBCC8", Offset = "0x12FBCC8", Length = "0x5C")]
	[Token(Token = "0x60011A1")]
	public bool Reset() { }

	[Address(RVA = "0x12F8538", Offset = "0x12F8538", Length = "0x5C")]
	[Token(Token = "0x60011A2")]
	public bool Set() { }

}

