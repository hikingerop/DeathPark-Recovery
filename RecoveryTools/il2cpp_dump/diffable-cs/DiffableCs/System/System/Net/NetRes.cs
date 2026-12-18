namespace System.Net;

[Token(Token = "0x2000213")]
internal class NetRes
{

	[Address(RVA = "0x1767024", Offset = "0x1767024", Length = "0x1FC")]
	[Token(Token = "0x6000DB9")]
	public static string GetWebStatusCodeString(FtpStatusCode statusCode, string statusDescription) { }

	[Address(RVA = "0x1766FC4", Offset = "0x1766FC4", Length = "0x60")]
	[Token(Token = "0x6000DB8")]
	public static string GetWebStatusString(WebExceptionStatus Status) { }

	[Address(RVA = "0x1766F04", Offset = "0x1766F04", Length = "0xC0")]
	[Token(Token = "0x6000DB7")]
	public static string GetWebStatusString(string Res, WebExceptionStatus Status) { }

}

