namespace Mono.Security.Protocol.Ntlm;

[Token(Token = "0x2000022")]
public static class NtlmSettings
{
	[Token(Token = "0x400009D")]
	private static NtlmAuthLevel defaultAuthLevel; //Field offset: 0x0

	[Token(Token = "0x17000052")]
	public static NtlmAuthLevel DefaultAuthLevel
	{
		[Address(RVA = "0x11074F4", Offset = "0x11074F4", Length = "0x58")]
		[Token(Token = "0x6000104")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x110754C", Offset = "0x110754C", Length = "0x4C")]
	[Token(Token = "0x6000105")]
	private static NtlmSettings() { }

	[Address(RVA = "0x11074F4", Offset = "0x11074F4", Length = "0x58")]
	[Token(Token = "0x6000104")]
	public static NtlmAuthLevel get_DefaultAuthLevel() { }

}

