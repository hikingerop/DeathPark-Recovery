namespace System.Net;

[Token(Token = "0x200023A")]
public class AuthenticationManager
{
	[Token(Token = "0x40008EA")]
	private static ArrayList modules; //Field offset: 0x0
	[Token(Token = "0x40008EB")]
	private static object locker; //Field offset: 0x8
	[Token(Token = "0x40008EC")]
	private static ICredentialPolicy credential_policy; //Field offset: 0x10

	[Address(RVA = "0x1777374", Offset = "0x1777374", Length = "0x70")]
	[Token(Token = "0x6000EAB")]
	private static AuthenticationManager() { }

	[Address(RVA = "0x1776930", Offset = "0x1776930", Length = "0x100")]
	[Token(Token = "0x6000EA8")]
	public static Authorization Authenticate(string challenge, WebRequest request, ICredentials credentials) { }

	[Address(RVA = "0x1776A30", Offset = "0x1776A30", Length = "0x478")]
	[Token(Token = "0x6000EA9")]
	private static Authorization DoAuthenticate(string challenge, WebRequest request, ICredentials credentials) { }

	[Address(RVA = "0x17766AC", Offset = "0x17766AC", Length = "0x274")]
	[Token(Token = "0x6000EA7")]
	private static void EnsureModules() { }

	[Address(RVA = "0x1776EA8", Offset = "0x1776EA8", Length = "0x4CC")]
	[Token(Token = "0x6000EAA")]
	public static Authorization PreAuthenticate(WebRequest request, ICredentials credentials) { }

}

