namespace System.Net;

[Token(Token = "0x20001F0")]
public interface IAuthenticationModule
{

	[Token(Token = "0x170002B6")]
	public string AuthenticationType
	{
		[Token(Token = "0x6000CF5")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000CF3")]
	public Authorization Authenticate(string challenge, WebRequest request, ICredentials credentials) { }

	[Token(Token = "0x6000CF5")]
	public string get_AuthenticationType() { }

	[Token(Token = "0x6000CF4")]
	public Authorization PreAuthenticate(WebRequest request, ICredentials credentials) { }

}

