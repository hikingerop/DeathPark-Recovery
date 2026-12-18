namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x200038A")]
internal class EnvoyTerminatorSink : IMessageSink
{
	[Token(Token = "0x4000E2D")]
	public static EnvoyTerminatorSink Instance; //Field offset: 0x0

	[Address(RVA = "0x11B1194", Offset = "0x11B1194", Length = "0x5C")]
	[Token(Token = "0x6001C0F")]
	private static EnvoyTerminatorSink() { }

	[Address(RVA = "0x11B118C", Offset = "0x11B118C", Length = "0x8")]
	[Token(Token = "0x6001C0E")]
	public EnvoyTerminatorSink() { }

	[Address(RVA = "0x11B10C8", Offset = "0x11B10C8", Length = "0xC4")]
	[Token(Token = "0x6001C0D")]
	public override IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	[Address(RVA = "0x11B1010", Offset = "0x11B1010", Length = "0xB8")]
	[Token(Token = "0x6001C0C")]
	public override IMessage SyncProcessMessage(IMessage msg) { }

}

