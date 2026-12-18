namespace System.Runtime.Remoting;

[Token(Token = "0x200031F")]
internal class EnvoyInfo : IEnvoyInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D2F")]
	private IMessageSink envoySinks; //Field offset: 0x10

	[Token(Token = "0x170002BA")]
	public override IMessageSink EnvoySinks
	{
		[Address(RVA = "0x118C320", Offset = "0x118C320", Length = "0x8")]
		[Token(Token = "0x60019D2")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x118C2F8", Offset = "0x118C2F8", Length = "0x28")]
	[Token(Token = "0x60019D1")]
	public EnvoyInfo(IMessageSink sinks) { }

	[Address(RVA = "0x118C320", Offset = "0x118C320", Length = "0x8")]
	[Token(Token = "0x60019D2")]
	public override IMessageSink get_EnvoySinks() { }

}

