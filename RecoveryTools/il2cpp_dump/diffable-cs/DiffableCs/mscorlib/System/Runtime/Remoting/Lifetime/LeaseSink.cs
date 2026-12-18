namespace System.Runtime.Remoting.Lifetime;

[Token(Token = "0x2000346")]
internal class LeaseSink : IMessageSink
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DA4")]
	private IMessageSink _nextSink; //Field offset: 0x10

	[Address(RVA = "0x11A22EC", Offset = "0x11A22EC", Length = "0x28")]
	[Token(Token = "0x6001AE5")]
	public LeaseSink(IMessageSink nextSink) { }

	[Address(RVA = "0x11A2650", Offset = "0x11A2650", Length = "0xC4")]
	[Token(Token = "0x6001AE7")]
	public override IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	[Address(RVA = "0x11A23C4", Offset = "0x11A23C4", Length = "0x28C")]
	[Token(Token = "0x6001AE8")]
	private void RenewLease(IMessage msg) { }

	[Address(RVA = "0x11A2314", Offset = "0x11A2314", Length = "0xB0")]
	[Token(Token = "0x6001AE6")]
	public override IMessage SyncProcessMessage(IMessage msg) { }

}

