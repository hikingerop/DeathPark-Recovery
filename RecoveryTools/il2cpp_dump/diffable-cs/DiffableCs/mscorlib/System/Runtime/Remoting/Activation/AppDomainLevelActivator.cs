namespace System.Runtime.Remoting.Activation;

[Token(Token = "0x2000369")]
internal class AppDomainLevelActivator : IActivator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DD9")]
	private string _activationUrl; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000DDA")]
	private IActivator _next; //Field offset: 0x18

	[Token(Token = "0x1700030B")]
	public override IActivator NextActivator
	{
		[Address(RVA = "0x11A8294", Offset = "0x11A8294", Length = "0x8")]
		[Token(Token = "0x6001B70")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11A7F64", Offset = "0x11A7F64", Length = "0x2C")]
	[Token(Token = "0x6001B6F")]
	public AppDomainLevelActivator(string activationUrl, IActivator next) { }

	[Address(RVA = "0x11A829C", Offset = "0x11A829C", Length = "0x4B0")]
	[Token(Token = "0x6001B71")]
	public override IConstructionReturnMessage Activate(IConstructionCallMessage ctorCall) { }

	[Address(RVA = "0x11A8294", Offset = "0x11A8294", Length = "0x8")]
	[Token(Token = "0x6001B70")]
	public override IActivator get_NextActivator() { }

}

