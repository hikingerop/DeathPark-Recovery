namespace UnityEngineInternal;

[Token(Token = "0x2000002")]
internal static class WebRequestUtils
{
	[Token(Token = "0x4000001")]
	private static Regex domainRegex; //Field offset: 0x0

	[Address(RVA = "0x1D13F70", Offset = "0x1D13F70", Length = "0x90")]
	[Token(Token = "0x6000005")]
	private static WebRequestUtils() { }

	[Address(RVA = "0x1D13718", Offset = "0x1D13718", Length = "0x370")]
	[Token(Token = "0x6000002")]
	internal static string MakeInitialUrl(string targetUrl, string localUrl) { }

	[Address(RVA = "0x1D13A88", Offset = "0x1D13A88", Length = "0x3E0")]
	[Token(Token = "0x6000003")]
	internal static string MakeUriString(Uri targetUri, string targetUrl, bool prependProtocol) { }

	[Address(RVA = "0x1D1362C", Offset = "0x1D1362C", Length = "0xEC")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000001")]
	internal static string RedirectTo(string baseUri, string redirectUri) { }

	[Address(RVA = "0x1D13E68", Offset = "0x1D13E68", Length = "0xA4")]
	[Token(Token = "0x6000004")]
	private static string URLDecode(string encoded) { }

}

