namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x20003A2")]
internal class ServerContextTerminatorSink : IMessageSink
{

	[Address(RVA = "0x11B6884", Offset = "0x11B6884", Length = "0x8")]
	[Token(Token = "0x6001CBF")]
	public ServerContextTerminatorSink() { }

	[Address(RVA = "0x11B67C4", Offset = "0x11B67C4", Length = "0xC0")]
	[Token(Token = "0x6001CBE")]
	public override IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	[Address(RVA = "0x11B66B8", Offset = "0x11B66B8", Length = "0x10C")]
	[Token(Token = "0x6001CBD")]
	public override IMessage SyncProcessMessage(IMessage msg) { }

}

