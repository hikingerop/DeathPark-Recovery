namespace System.Net;

[Token(Token = "0x20001C7")]
internal static class HttpStatusDescription
{

	[Address(RVA = "0x174BFE8", Offset = "0x174BFE8", Length = "0x4")]
	[Token(Token = "0x6000BC5")]
	internal static string Get(HttpStatusCode code) { }

	[Address(RVA = "0x174BFEC", Offset = "0x174BFEC", Length = "0x758")]
	[Token(Token = "0x6000BC6")]
	internal static string Get(int code) { }

}

