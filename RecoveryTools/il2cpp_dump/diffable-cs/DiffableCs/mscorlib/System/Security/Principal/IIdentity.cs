namespace System.Security.Principal;

[Token(Token = "0x2000310")]
public interface IIdentity
{

	[Token(Token = "0x170002A8")]
	public string AuthenticationType
	{
		[Token(Token = "0x6001980")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002A7")]
	public string Name
	{
		[Token(Token = "0x600197F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6001980")]
	public string get_AuthenticationType() { }

	[Token(Token = "0x600197F")]
	public string get_Name() { }

}

