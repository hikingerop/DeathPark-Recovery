namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x20003A4")]
internal class ServerObjectReplySink : IMessageSink
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E77")]
	private IMessageSink _replySink; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E78")]
	private ServerIdentity _identity; //Field offset: 0x18

	[Address(RVA = "0x11B6BF0", Offset = "0x11B6BF0", Length = "0x2C")]
	[Token(Token = "0x6001CC3")]
	public ServerObjectReplySink(ServerIdentity identity, IMessageSink replySink) { }

	[Address(RVA = "0x11B6CE4", Offset = "0x11B6CE4", Length = "0x38")]
	[Token(Token = "0x6001CC5")]
	public override IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	[Address(RVA = "0x11B6C1C", Offset = "0x11B6C1C", Length = "0xC8")]
	[Token(Token = "0x6001CC4")]
	public override IMessage SyncProcessMessage(IMessage msg) { }

}

