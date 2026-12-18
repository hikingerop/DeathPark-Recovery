namespace System.Net;

[Token(Token = "0x200023B")]
internal class BasicClient : IAuthenticationModule
{

	[Token(Token = "0x17000329")]
	public override string AuthenticationType
	{
		[Address(RVA = "0x177784C", Offset = "0x177784C", Length = "0x40")]
		[Token(Token = "0x6000EB0")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x1776928", Offset = "0x1776928", Length = "0x8")]
	[Token(Token = "0x6000EB1")]
	public BasicClient() { }

	[Address(RVA = "0x17773E4", Offset = "0x17773E4", Length = "0xAC")]
	[Token(Token = "0x6000EAC")]
	public override Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

	[Address(RVA = "0x177784C", Offset = "0x177784C", Length = "0x40")]
	[Token(Token = "0x6000EB0")]
	public override string get_AuthenticationType() { }

	[Address(RVA = "0x1777794", Offset = "0x1777794", Length = "0xAC")]
	[Token(Token = "0x6000EAD")]
	private static Byte[] GetBytes(string str) { }

	[Address(RVA = "0x1777490", Offset = "0x1777490", Length = "0x304")]
	[Token(Token = "0x6000EAE")]
	private static Authorization InternalAuthenticate(WebRequest webRequest, ICredentials credentials) { }

	[Address(RVA = "0x1777840", Offset = "0x1777840", Length = "0xC")]
	[Token(Token = "0x6000EAF")]
	public override Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials) { }

}

