namespace System.Net;

[Token(Token = "0x2000245")]
internal class DigestClient : IAuthenticationModule
{
	[Token(Token = "0x4000909")]
	private static readonly Hashtable cache; //Field offset: 0x0

	[Token(Token = "0x17000338")]
	public override string AuthenticationType
	{
		[Address(RVA = "0x177A304", Offset = "0x177A304", Length = "0x40")]
		[Token(Token = "0x6000EDC")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000337")]
	private static Hashtable Cache
	{
		[Address(RVA = "0x17795C8", Offset = "0x17795C8", Length = "0x16C")]
		[Token(Token = "0x6000ED8")]
		private get { } //Length: 364
	}

	[Address(RVA = "0x177A344", Offset = "0x177A344", Length = "0x7C")]
	[Token(Token = "0x6000EDE")]
	private static DigestClient() { }

	[Address(RVA = "0x1776920", Offset = "0x1776920", Length = "0x8")]
	[Token(Token = "0x6000EDD")]
	public DigestClient() { }

	[Address(RVA = "0x1779F08", Offset = "0x1779F08", Length = "0x28C")]
	[Token(Token = "0x6000EDA")]
	public override Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

	[Address(RVA = "0x1779734", Offset = "0x1779734", Length = "0x7D4")]
	[Token(Token = "0x6000ED9")]
	private static void CheckExpired(int count) { }

	[Address(RVA = "0x177A304", Offset = "0x177A304", Length = "0x40")]
	[Token(Token = "0x6000EDC")]
	public override string get_AuthenticationType() { }

	[Address(RVA = "0x17795C8", Offset = "0x17795C8", Length = "0x16C")]
	[Token(Token = "0x6000ED8")]
	private static Hashtable get_Cache() { }

	[Address(RVA = "0x177A194", Offset = "0x177A194", Length = "0x170")]
	[Token(Token = "0x6000EDB")]
	public override Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials) { }

}

