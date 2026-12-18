namespace System.Web;

[Token(Token = "0x2000094")]
public sealed class HttpUtility
{
	[Token(Token = "0x2000095")]
	private sealed class HttpQSCollection : NameValueCollection
	{

		[Address(RVA = "0x16DF454", Offset = "0x16DF454", Length = "0x8")]
		[Token(Token = "0x6000294")]
		public HttpQSCollection() { }

		[Address(RVA = "0x16DF5DC", Offset = "0x16DF5DC", Length = "0x1A8")]
		[Token(Token = "0x6000293")]
		public virtual string ToString() { }

	}


	[Address(RVA = "0x16DEC90", Offset = "0x16DEC90", Length = "0xC4")]
	[Token(Token = "0x600028B")]
	private static int GetChar(string str, int offset, int length) { }

	[Address(RVA = "0x16DED54", Offset = "0x16DED54", Length = "0x38")]
	[Token(Token = "0x600028A")]
	private static int GetInt(byte b) { }

	[Address(RVA = "0x16DF124", Offset = "0x16DF124", Length = "0x1B8")]
	[Token(Token = "0x600028F")]
	public static string HtmlDecode(string s) { }

	[Address(RVA = "0x16DF2DC", Offset = "0x16DF2DC", Length = "0x20")]
	[Token(Token = "0x6000290")]
	public static NameValueCollection ParseQueryString(string query) { }

	[Address(RVA = "0x16DF2FC", Offset = "0x16DF2FC", Length = "0x158")]
	[Token(Token = "0x6000291")]
	public static NameValueCollection ParseQueryString(string query, Encoding encoding) { }

	[Address(RVA = "0x16DF45C", Offset = "0x16DF45C", Length = "0x180")]
	[Token(Token = "0x6000292")]
	internal static void ParseQueryString(string query, Encoding encoding, NameValueCollection result) { }

	[Address(RVA = "0x16DEA7C", Offset = "0x16DEA7C", Length = "0x214")]
	[Token(Token = "0x6000289")]
	public static string UrlDecode(string str, Encoding e) { }

	[Address(RVA = "0x16DED8C", Offset = "0x16DED8C", Length = "0x20")]
	[Token(Token = "0x600028C")]
	public static string UrlEncode(string str) { }

	[Address(RVA = "0x16DEDAC", Offset = "0x16DEDAC", Length = "0x1F8")]
	[Token(Token = "0x600028D")]
	public static string UrlEncode(string str, Encoding e) { }

	[Address(RVA = "0x16DEFC8", Offset = "0x16DEFC8", Length = "0x98")]
	[Token(Token = "0x600028E")]
	public static Byte[] UrlEncodeToBytes(Byte[] bytes, int offset, int count) { }

	[Address(RVA = "0x16DE87C", Offset = "0x16DE87C", Length = "0x200")]
	[Token(Token = "0x6000288")]
	private static void WriteCharBytes(IList buf, char ch, Encoding e) { }

}

