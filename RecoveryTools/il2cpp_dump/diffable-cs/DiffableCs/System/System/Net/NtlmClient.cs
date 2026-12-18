namespace System.Net;

[Token(Token = "0x200025B")]
internal class NtlmClient : IAuthenticationModule
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40009B0")]
	private IAuthenticationModule authObject; //Field offset: 0x10

	[Token(Token = "0x17000368")]
	public override string AuthenticationType
	{
		[Address(RVA = "0x1783E04", Offset = "0x1783E04", Length = "0x40")]
		[Token(Token = "0x6000F83")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x1783CC8", Offset = "0x1783CC8", Length = "0x64")]
	[Token(Token = "0x6000F80")]
	public NtlmClient() { }

	[Address(RVA = "0x1783D2C", Offset = "0x1783D2C", Length = "0xD0")]
	[Token(Token = "0x6000F81")]
	public override Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

	[Address(RVA = "0x1783E04", Offset = "0x1783E04", Length = "0x40")]
	[Token(Token = "0x6000F83")]
	public override string get_AuthenticationType() { }

	[Address(RVA = "0x1783DFC", Offset = "0x1783DFC", Length = "0x8")]
	[Token(Token = "0x6000F82")]
	public override Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials) { }

}

