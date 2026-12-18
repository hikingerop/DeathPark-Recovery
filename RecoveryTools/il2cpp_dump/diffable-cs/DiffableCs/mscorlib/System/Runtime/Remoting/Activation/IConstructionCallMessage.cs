namespace System.Runtime.Remoting.Activation;

[ComVisible(True)]
[Token(Token = "0x200036D")]
public interface IConstructionCallMessage : IMessage, IMethodCallMessage, IMethodMessage
{

	[Token(Token = "0x1700030F")]
	public Type ActivationType
	{
		[Token(Token = "0x6001B7A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000310")]
	public string ActivationTypeName
	{
		[Token(Token = "0x6001B7B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000311")]
	public IActivator Activator
	{
		[Token(Token = "0x6001B7C")]
		 get { } //Length: 0
		[Token(Token = "0x6001B7D")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000312")]
	public Object[] CallSiteActivationAttributes
	{
		[Token(Token = "0x6001B7E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000313")]
	public IList ContextProperties
	{
		[Token(Token = "0x6001B7F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6001B7A")]
	public Type get_ActivationType() { }

	[Token(Token = "0x6001B7B")]
	public string get_ActivationTypeName() { }

	[Token(Token = "0x6001B7C")]
	public IActivator get_Activator() { }

	[Token(Token = "0x6001B7E")]
	public Object[] get_CallSiteActivationAttributes() { }

	[Token(Token = "0x6001B7F")]
	public IList get_ContextProperties() { }

	[Token(Token = "0x6001B7D")]
	public void set_Activator(IActivator value) { }

}

