namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x20003A3")]
internal class ServerObjectTerminatorSink : IMessageSink
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E76")]
	private IMessageSink _nextSink; //Field offset: 0x10

	[Address(RVA = "0x11B688C", Offset = "0x11B688C", Length = "0x28")]
	[Token(Token = "0x6001CC0")]
	public ServerObjectTerminatorSink(IMessageSink nextSink) { }

	[Address(RVA = "0x11B6A28", Offset = "0x11B6A28", Length = "0x1C8")]
	[Token(Token = "0x6001CC2")]
	public override IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	[Address(RVA = "0x11B68B4", Offset = "0x11B68B4", Length = "0x174")]
	[Token(Token = "0x6001CC1")]
	public override IMessage SyncProcessMessage(IMessage msg) { }

}

