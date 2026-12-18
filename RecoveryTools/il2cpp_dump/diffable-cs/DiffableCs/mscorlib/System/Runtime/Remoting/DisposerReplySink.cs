namespace System.Runtime.Remoting;

[Token(Token = "0x2000333")]
internal class DisposerReplySink : IMessageSink
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D72")]
	private IMessageSink _next; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000D73")]
	private IDisposable _disposable; //Field offset: 0x18

	[Address(RVA = "0x119CD28", Offset = "0x119CD28", Length = "0x2C")]
	[Token(Token = "0x6001A7A")]
	public DisposerReplySink(IMessageSink next, IDisposable disposable) { }

	[Address(RVA = "0x119CE70", Offset = "0x119CE70", Length = "0x38")]
	[Token(Token = "0x6001A7C")]
	public override IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	[Address(RVA = "0x119CD54", Offset = "0x119CD54", Length = "0x11C")]
	[Token(Token = "0x6001A7B")]
	public override IMessage SyncProcessMessage(IMessage msg) { }

}

