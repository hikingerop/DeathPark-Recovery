namespace System.Threading;

[ComVisible(True)]
[Token(Token = "0x200021B")]
public sealed class RegisteredWaitHandle : MarshalByRefObject
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40009B6")]
	private WaitHandle _waitObject; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40009B7")]
	private WaitOrTimerCallback _callback; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40009B8")]
	private object _state; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40009B9")]
	private WaitHandle _finalEvent; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40009BA")]
	private ManualResetEvent _cancelEvent; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40009BB")]
	private TimeSpan _timeout; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40009BC")]
	private int _callsInProcess; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40009BD")]
	private bool _executeOnlyOnce; //Field offset: 0x4C
	[FieldOffset(Offset = "0x4D")]
	[Token(Token = "0x40009BE")]
	private bool _unregistered; //Field offset: 0x4D

	[Address(RVA = "0x1303F6C", Offset = "0x1303F6C", Length = "0xB0")]
	[Token(Token = "0x60012C6")]
	internal RegisteredWaitHandle(WaitHandle waitObject, WaitOrTimerCallback callback, object state, TimeSpan timeout, bool executeOnlyOnce) { }

	[Address(RVA = "0x13065C8", Offset = "0x13065C8", Length = "0xDC")]
	[Token(Token = "0x60012C8")]
	private void DoCallBack(object timedOut) { }

	[Address(RVA = "0x1306064", Offset = "0x1306064", Length = "0x564")]
	[Token(Token = "0x60012C7")]
	internal void Wait(object state) { }

}

