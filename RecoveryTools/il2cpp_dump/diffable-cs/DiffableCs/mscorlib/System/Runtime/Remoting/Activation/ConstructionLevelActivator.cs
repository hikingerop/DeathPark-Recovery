namespace System.Runtime.Remoting.Activation;

[Token(Token = "0x200036A")]
internal class ConstructionLevelActivator : IActivator
{

	[Token(Token = "0x1700030C")]
	public override IActivator NextActivator
	{
		[Address(RVA = "0x11A874C", Offset = "0x11A874C", Length = "0x8")]
		[Token(Token = "0x6001B72")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11A7D8C", Offset = "0x11A7D8C", Length = "0x8")]
	[Token(Token = "0x6001B74")]
	public ConstructionLevelActivator() { }

	[Address(RVA = "0x11A8754", Offset = "0x11A8754", Length = "0xF0")]
	[Token(Token = "0x6001B73")]
	public override IConstructionReturnMessage Activate(IConstructionCallMessage msg) { }

	[Address(RVA = "0x11A874C", Offset = "0x11A874C", Length = "0x8")]
	[Token(Token = "0x6001B72")]
	public override IActivator get_NextActivator() { }

}

