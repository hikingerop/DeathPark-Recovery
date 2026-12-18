namespace System.Runtime.Remoting.Activation;

[Token(Token = "0x200036B")]
internal class ContextLevelActivator : IActivator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DDB")]
	private IActivator m_NextActivator; //Field offset: 0x10

	[Token(Token = "0x1700030D")]
	public override IActivator NextActivator
	{
		[Address(RVA = "0x11A8844", Offset = "0x11A8844", Length = "0x8")]
		[Token(Token = "0x6001B76")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11A7F90", Offset = "0x11A7F90", Length = "0x28")]
	[Token(Token = "0x6001B75")]
	public ContextLevelActivator(IActivator next) { }

	[Address(RVA = "0x11A884C", Offset = "0x11A884C", Length = "0x314")]
	[Token(Token = "0x6001B77")]
	public override IConstructionReturnMessage Activate(IConstructionCallMessage ctorCall) { }

	[Address(RVA = "0x11A8844", Offset = "0x11A8844", Length = "0x8")]
	[Token(Token = "0x6001B76")]
	public override IActivator get_NextActivator() { }

}

