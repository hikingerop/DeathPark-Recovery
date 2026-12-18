namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x2000385")]
internal class ClientContextTerminatorSink : IMessageSink
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E22")]
	private Context _context; //Field offset: 0x10

	[Address(RVA = "0x11AE640", Offset = "0x11AE640", Length = "0x28")]
	[Token(Token = "0x6001BED")]
	public ClientContextTerminatorSink(Context ctx) { }

	[Address(RVA = "0x11AE854", Offset = "0x11AE854", Length = "0x244")]
	[Token(Token = "0x6001BEF")]
	public override IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	[Address(RVA = "0x11AE668", Offset = "0x11AE668", Length = "0x1EC")]
	[Token(Token = "0x6001BEE")]
	public override IMessage SyncProcessMessage(IMessage msg) { }

}

