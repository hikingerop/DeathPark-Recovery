namespace System.Runtime.Remoting.Activation;

[ComVisible(True)]
[Token(Token = "0x200036C")]
public interface IActivator
{

	[Token(Token = "0x1700030E")]
	public IActivator NextActivator
	{
		[Token(Token = "0x6001B78")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6001B79")]
	public IConstructionReturnMessage Activate(IConstructionCallMessage msg) { }

	[Token(Token = "0x6001B78")]
	public IActivator get_NextActivator() { }

}

