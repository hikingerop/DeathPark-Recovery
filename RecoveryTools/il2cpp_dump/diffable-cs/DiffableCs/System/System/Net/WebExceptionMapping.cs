namespace System.Net;

[Token(Token = "0x2000202")]
internal static class WebExceptionMapping
{
	[Token(Token = "0x40007FE")]
	private static readonly String[] s_Mapping; //Field offset: 0x0

	[Address(RVA = "0x17601BC", Offset = "0x17601BC", Length = "0x68")]
	[Token(Token = "0x6000D3E")]
	private static WebExceptionMapping() { }

	[Address(RVA = "0x176002C", Offset = "0x176002C", Length = "0x190")]
	[Token(Token = "0x6000D3D")]
	internal static string GetWebStatusString(WebExceptionStatus status) { }

}

