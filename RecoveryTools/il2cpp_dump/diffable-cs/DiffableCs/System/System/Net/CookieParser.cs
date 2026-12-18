namespace System.Net;

[Token(Token = "0x2000222")]
internal class CookieParser
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008A2")]
	private CookieTokenizer m_tokenizer; //Field offset: 0x10

	[Address(RVA = "0x176BA80", Offset = "0x176BA80", Length = "0x70")]
	[Token(Token = "0x6000E18")]
	internal CookieParser(string cookieString) { }

	[Address(RVA = "0x176A474", Offset = "0x176A474", Length = "0x98")]
	[Token(Token = "0x6000E1A")]
	internal static string CheckQuoted(string value) { }

	[Address(RVA = "0x176BAF0", Offset = "0x176BAF0", Length = "0x584")]
	[Token(Token = "0x6000E19")]
	internal Cookie Get() { }

}

