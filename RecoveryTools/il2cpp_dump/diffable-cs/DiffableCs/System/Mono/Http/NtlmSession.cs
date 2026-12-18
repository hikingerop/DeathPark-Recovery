namespace Mono.Http;

[Token(Token = "0x2000068")]
internal class NtlmSession
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400012D")]
	private MessageBase message; //Field offset: 0x10

	[Address(RVA = "0x14331AC", Offset = "0x14331AC", Length = "0x8")]
	[Token(Token = "0x600016F")]
	public NtlmSession() { }

	[Address(RVA = "0x14331B4", Offset = "0x14331B4", Length = "0x46C")]
	[Token(Token = "0x6000170")]
	public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

}

