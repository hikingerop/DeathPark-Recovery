namespace System.Net;

[Token(Token = "0x20001F7")]
internal static class ValidationHelper
{
	[Token(Token = "0x40007CF")]
	public static String[] EmptyArray; //Field offset: 0x0
	[Token(Token = "0x40007D0")]
	internal static readonly Char[] InvalidMethodChars; //Field offset: 0x8
	[Token(Token = "0x40007D1")]
	internal static readonly Char[] InvalidParamChars; //Field offset: 0x10

	[Address(RVA = "0x175EF80", Offset = "0x175EF80", Length = "0x104")]
	[Token(Token = "0x6000D08")]
	private static ValidationHelper() { }

	[Address(RVA = "0x175EF58", Offset = "0x175EF58", Length = "0x1C")]
	[Token(Token = "0x6000D06")]
	public static bool IsBlankString(string stringValue) { }

	[Address(RVA = "0x175E4B4", Offset = "0x175E4B4", Length = "0x14")]
	[Token(Token = "0x6000D05")]
	public static string MakeStringNull(string stringValue) { }

	[Address(RVA = "0x175EF74", Offset = "0x175EF74", Length = "0xC")]
	[Token(Token = "0x6000D07")]
	public static bool ValidateTcpPort(int port) { }

}

