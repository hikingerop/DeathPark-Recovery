namespace System.Net;

[Token(Token = "0x20001EB")]
public class CredentialCache
{

	[Token(Token = "0x170002B3")]
	public static ICredentials DefaultCredentials
	{
		[Address(RVA = "0x175E56C", Offset = "0x175E56C", Length = "0x58")]
		[Token(Token = "0x6000CEB")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170002B4")]
	public static NetworkCredential DefaultNetworkCredentials
	{
		[Address(RVA = "0x175E5C4", Offset = "0x175E5C4", Length = "0x58")]
		[Token(Token = "0x6000CEC")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x175E56C", Offset = "0x175E56C", Length = "0x58")]
	[Token(Token = "0x6000CEB")]
	public static ICredentials get_DefaultCredentials() { }

	[Address(RVA = "0x175E5C4", Offset = "0x175E5C4", Length = "0x58")]
	[Token(Token = "0x6000CEC")]
	public static NetworkCredential get_DefaultNetworkCredentials() { }

}

