namespace Mono.Http;

[Token(Token = "0x2000069")]
internal class NtlmClient : IAuthenticationModule
{
	[CompilerGenerated]
	[Token(Token = "0x200006A")]
	private sealed class <>c
	{
		[Token(Token = "0x400012F")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000130")]
		public static CreateValueCallback<HttpWebRequest, NtlmSession> <>9__1_0; //Field offset: 0x8

		[Address(RVA = "0x1433A64", Offset = "0x1433A64", Length = "0x5C")]
		[Token(Token = "0x6000176")]
		private static <>c() { }

		[Address(RVA = "0x1433AC0", Offset = "0x1433AC0", Length = "0x8")]
		[Token(Token = "0x6000177")]
		public <>c() { }

		[Address(RVA = "0x1433AC8", Offset = "0x1433AC8", Length = "0x54")]
		[Token(Token = "0x6000178")]
		internal NtlmSession <Authenticate>b__1_0(HttpWebRequest x) { }

	}

	[Token(Token = "0x400012E")]
	private static readonly ConditionalWeakTable<HttpWebRequest, NtlmSession> cache; //Field offset: 0x0

	[Token(Token = "0x17000052")]
	public override string AuthenticationType
	{
		[Address(RVA = "0x1433990", Offset = "0x1433990", Length = "0x40")]
		[Token(Token = "0x6000173")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x14339D8", Offset = "0x14339D8", Length = "0x8C")]
	[Token(Token = "0x6000175")]
	private static NtlmClient() { }

	[Address(RVA = "0x14339D0", Offset = "0x14339D0", Length = "0x8")]
	[Token(Token = "0x6000174")]
	public NtlmClient() { }

	[Address(RVA = "0x1433620", Offset = "0x1433620", Length = "0x368")]
	[Token(Token = "0x6000171")]
	public override Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

	[Address(RVA = "0x1433990", Offset = "0x1433990", Length = "0x40")]
	[Token(Token = "0x6000173")]
	public override string get_AuthenticationType() { }

	[Address(RVA = "0x1433988", Offset = "0x1433988", Length = "0x8")]
	[Token(Token = "0x6000172")]
	public override Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials) { }

}

