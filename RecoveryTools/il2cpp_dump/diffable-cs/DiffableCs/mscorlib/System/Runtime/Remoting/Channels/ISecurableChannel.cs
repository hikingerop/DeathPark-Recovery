namespace System.Runtime.Remoting.Channels;

[Token(Token = "0x2000365")]
public interface ISecurableChannel
{

	[Token(Token = "0x17000306")]
	public bool IsSecured
	{
		[Token(Token = "0x6001B62")]
		 set { } //Length: 0
	}

	[Token(Token = "0x6001B62")]
	public void set_IsSecured(bool value) { }

}

