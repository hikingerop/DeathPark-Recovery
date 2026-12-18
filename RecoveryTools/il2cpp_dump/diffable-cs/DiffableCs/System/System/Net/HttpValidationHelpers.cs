namespace System.Net;

[Token(Token = "0x20001C8")]
internal static class HttpValidationHelpers
{
	[Token(Token = "0x4000668")]
	private static readonly Char[] s_httpTrimCharacters; //Field offset: 0x0

	[Address(RVA = "0x174C858", Offset = "0x174C858", Length = "0x94")]
	[Token(Token = "0x6000BC8")]
	private static HttpValidationHelpers() { }

	[Address(RVA = "0x174C744", Offset = "0x174C744", Length = "0x114")]
	[Token(Token = "0x6000BC7")]
	public static bool IsInvalidMethodOrHeaderString(string stringValue) { }

}

