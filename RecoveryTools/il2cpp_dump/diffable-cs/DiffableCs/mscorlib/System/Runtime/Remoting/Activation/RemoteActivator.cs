namespace System.Runtime.Remoting.Activation;

[Token(Token = "0x2000370")]
internal class RemoteActivator : MarshalByRefObject, IActivator
{

	[Token(Token = "0x17000314")]
	public override IActivator NextActivator
	{
		[Address(RVA = "0x11A93C0", Offset = "0x11A93C0", Length = "0x38")]
		[Token(Token = "0x6001B84")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x11A8F40", Offset = "0x11A8F40", Length = "0x474")]
	[Token(Token = "0x6001B83")]
	public override IConstructionReturnMessage Activate(IConstructionCallMessage msg) { }

	[Address(RVA = "0x11A93C0", Offset = "0x11A93C0", Length = "0x38")]
	[Token(Token = "0x6001B84")]
	public override IActivator get_NextActivator() { }

}

