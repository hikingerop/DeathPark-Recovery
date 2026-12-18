namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x20003A5")]
internal class StackBuilderSink : IMessageSink
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E79")]
	private MarshalByRefObject _target; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E7A")]
	private RealProxy _rp; //Field offset: 0x18

	[Address(RVA = "0x11B6D1C", Offset = "0x11B6D1C", Length = "0xA4")]
	[Token(Token = "0x6001CC6")]
	public StackBuilderSink(MarshalByRefObject obj, bool forceInternalExecute) { }

	[Address(RVA = "0x11B7534", Offset = "0x11B7534", Length = "0x80")]
	[CompilerGenerated]
	[Token(Token = "0x6001CCB")]
	private void <AsyncProcessMessage>b__4_0(object data) { }

	[Address(RVA = "0x11B7214", Offset = "0x11B7214", Length = "0x11C")]
	[Token(Token = "0x6001CC8")]
	public override IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	[Address(RVA = "0x11B6E8C", Offset = "0x11B6E8C", Length = "0x388")]
	[Token(Token = "0x6001CCA")]
	private void CheckParameters(IMessage msg) { }

	[Address(RVA = "0x11B7330", Offset = "0x11B7330", Length = "0x204")]
	[Token(Token = "0x6001CC9")]
	private void ExecuteAsyncMessage(object ob) { }

	[Address(RVA = "0x11B6DC0", Offset = "0x11B6DC0", Length = "0xCC")]
	[Token(Token = "0x6001CC7")]
	public override IMessage SyncProcessMessage(IMessage msg) { }

}

