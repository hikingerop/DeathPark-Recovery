namespace System.Runtime.Remoting.Messaging;

[ComVisible(True)]
[Token(Token = "0x2000394")]
public interface IMethodReturnMessage : IMethodMessage, IMessage
{

	[Token(Token = "0x17000354")]
	public Exception Exception
	{
		[Token(Token = "0x6001C2D")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000355")]
	public Object[] OutArgs
	{
		[Token(Token = "0x6001C2E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000356")]
	public object ReturnValue
	{
		[Token(Token = "0x6001C2F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6001C2D")]
	public Exception get_Exception() { }

	[Token(Token = "0x6001C2E")]
	public Object[] get_OutArgs() { }

	[Token(Token = "0x6001C2F")]
	public object get_ReturnValue() { }

}

