namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x2000386")]
internal class ClientContextReplySink : IMessageSink
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E23")]
	private IMessageSink _replySink; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E24")]
	private Context _context; //Field offset: 0x18

	[Address(RVA = "0x11AEA98", Offset = "0x11AEA98", Length = "0x2C")]
	[Token(Token = "0x6001BF0")]
	public ClientContextReplySink(Context ctx, IMessageSink replySink) { }

	[Address(RVA = "0x11AEBD0", Offset = "0x11AEBD0", Length = "0x38")]
	[Token(Token = "0x6001BF2")]
	public override IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	[Address(RVA = "0x11AEAC4", Offset = "0x11AEAC4", Length = "0x10C")]
	[Token(Token = "0x6001BF1")]
	public override IMessage SyncProcessMessage(IMessage msg) { }

}

