namespace System.Runtime.Remoting.Messaging;

[ComVisible(True)]
[Token(Token = "0x2000393")]
public interface IMethodMessage : IMessage
{

	[Token(Token = "0x1700034C")]
	public int ArgCount
	{
		[Token(Token = "0x6001C24")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700034D")]
	public Object[] Args
	{
		[Token(Token = "0x6001C25")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700034E")]
	public LogicalCallContext LogicalCallContext
	{
		[Token(Token = "0x6001C26")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700034F")]
	public MethodBase MethodBase
	{
		[Token(Token = "0x6001C27")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000350")]
	public string MethodName
	{
		[Token(Token = "0x6001C28")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000351")]
	public object MethodSignature
	{
		[Token(Token = "0x6001C29")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000352")]
	public string TypeName
	{
		[Token(Token = "0x6001C2A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000353")]
	public string Uri
	{
		[Token(Token = "0x6001C2B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6001C24")]
	public int get_ArgCount() { }

	[Token(Token = "0x6001C25")]
	public Object[] get_Args() { }

	[Token(Token = "0x6001C26")]
	public LogicalCallContext get_LogicalCallContext() { }

	[Token(Token = "0x6001C27")]
	public MethodBase get_MethodBase() { }

	[Token(Token = "0x6001C28")]
	public string get_MethodName() { }

	[Token(Token = "0x6001C29")]
	public object get_MethodSignature() { }

	[Token(Token = "0x6001C2A")]
	public string get_TypeName() { }

	[Token(Token = "0x6001C2B")]
	public string get_Uri() { }

	[Token(Token = "0x6001C2C")]
	public object GetArg(int argNum) { }

}

