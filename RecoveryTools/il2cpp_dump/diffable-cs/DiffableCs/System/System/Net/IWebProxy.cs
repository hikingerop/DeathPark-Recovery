namespace System.Net;

[Token(Token = "0x2000230")]
public interface IWebProxy
{

	[Token(Token = "0x17000323")]
	public ICredentials Credentials
	{
		[Token(Token = "0x6000E82")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000E82")]
	public ICredentials get_Credentials() { }

	[Token(Token = "0x6000E80")]
	public Uri GetProxy(Uri destination) { }

	[Token(Token = "0x6000E81")]
	public bool IsBypassed(Uri host) { }

}

