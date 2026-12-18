namespace System.Runtime.Remoting.Contexts;

[Token(Token = "0x200034D")]
internal class CrossContextChannel : IMessageSink
{
	[Token(Token = "0x200034E")]
	private class ContextRestoreSink : IMessageSink
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000DC2")]
		private IMessageSink _next; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000DC3")]
		private Context _context; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000DC4")]
		private IMessage _call; //Field offset: 0x20

		[Address(RVA = "0x11A54A8", Offset = "0x11A54A8", Length = "0x3C")]
		[Token(Token = "0x6001B23")]
		public ContextRestoreSink(IMessageSink next, Context context, IMessage call) { }

		[Address(RVA = "0x11A578C", Offset = "0x11A578C", Length = "0x38")]
		[Token(Token = "0x6001B25")]
		public override IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

		[Address(RVA = "0x11A54EC", Offset = "0x11A54EC", Length = "0x2A0")]
		[Token(Token = "0x6001B24")]
		public override IMessage SyncProcessMessage(IMessage msg) { }

	}


	[Address(RVA = "0x11A54E4", Offset = "0x11A54E4", Length = "0x8")]
	[Token(Token = "0x6001B22")]
	public CrossContextChannel() { }

	[Address(RVA = "0x11A50DC", Offset = "0x11A50DC", Length = "0x3CC")]
	[Token(Token = "0x6001B21")]
	public override IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	[Address(RVA = "0x11A4D20", Offset = "0x11A4D20", Length = "0x3BC")]
	[Token(Token = "0x6001B20")]
	public override IMessage SyncProcessMessage(IMessage msg) { }

}

