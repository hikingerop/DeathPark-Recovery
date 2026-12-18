namespace System.Runtime.Remoting.Channels;

[Token(Token = "0x200035F")]
internal class AsyncRequest
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DD3")]
	internal IMessageSink ReplySink; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000DD4")]
	internal IMessage MsgRequest; //Field offset: 0x18

	[Address(RVA = "0x11A79C4", Offset = "0x11A79C4", Length = "0x2C")]
	[Token(Token = "0x6001B5B")]
	public AsyncRequest(IMessage msgRequest, IMessageSink replySink) { }

}

