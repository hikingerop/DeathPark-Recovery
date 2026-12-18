namespace Mono.Security.Protocol.Ntlm;

[Token(Token = "0x200001E")]
public static class ChallengeResponse2
{
	[Token(Token = "0x4000088")]
	private static Byte[] magic; //Field offset: 0x0
	[Token(Token = "0x4000089")]
	private static Byte[] nullEncMagic; //Field offset: 0x8

	[Address(RVA = "0x1106FA4", Offset = "0x1106FA4", Length = "0xD0")]
	[Token(Token = "0x60000FA")]
	private static ChallengeResponse2() { }

	[Address(RVA = "0x1106BC0", Offset = "0x1106BC0", Length = "0x1EC")]
	[Token(Token = "0x60000F6")]
	public static void Compute(Type2Message type2, NtlmAuthLevel level, string username, string password, string domain, out Byte[] lm, out Byte[] ntlm) { }

	[Address(RVA = "0x1105BD4", Offset = "0x1105BD4", Length = "0x32C")]
	[Token(Token = "0x60000F1")]
	private static Byte[] Compute_LM(string password, Byte[] challenge) { }

	[Address(RVA = "0x1106460", Offset = "0x1106460", Length = "0x6C")]
	[Token(Token = "0x60000F3")]
	private static Byte[] Compute_NTLM(string password, Byte[] challenge) { }

	[Address(RVA = "0x110635C", Offset = "0x110635C", Length = "0x104")]
	[Token(Token = "0x60000F2")]
	private static Byte[] Compute_NTLM_Password(string password) { }

	[Address(RVA = "0x1106698", Offset = "0x1106698", Length = "0x438")]
	[Token(Token = "0x60000F5")]
	private static Byte[] Compute_NTLMv2(Type2Message type2, string username, string password, string domain) { }

	[Address(RVA = "0x11064CC", Offset = "0x11064CC", Length = "0x1CC")]
	[Token(Token = "0x60000F4")]
	private static void Compute_NTLMv2_Session(string password, Byte[] challenge, out Byte[] lm, out Byte[] ntlm) { }

	[Address(RVA = "0x1106068", Offset = "0x1106068", Length = "0x2F4")]
	[Token(Token = "0x60000F7")]
	private static Byte[] GetResponse(Byte[] challenge, Byte[] pwd) { }

	[Address(RVA = "0x1105F00", Offset = "0x1105F00", Length = "0x168")]
	[Token(Token = "0x60000F9")]
	private static Byte[] PasswordToKey(string password, int position) { }

	[Address(RVA = "0x1106DAC", Offset = "0x1106DAC", Length = "0x1F8")]
	[Token(Token = "0x60000F8")]
	private static Byte[] PrepareDESKey(Byte[] key56bits, int position) { }

}

