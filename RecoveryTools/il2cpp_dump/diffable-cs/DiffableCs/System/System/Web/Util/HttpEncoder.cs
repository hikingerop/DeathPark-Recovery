namespace System.Web.Util;

[Token(Token = "0x2000097")]
public class HttpEncoder
{
	[CompilerGenerated]
	[Token(Token = "0x2000098")]
	private sealed class <>c
	{
		[Token(Token = "0x4000265")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x16E4608", Offset = "0x16E4608", Length = "0x5C")]
		[Token(Token = "0x60002A2")]
		private static <>c() { }

		[Address(RVA = "0x16E4664", Offset = "0x16E4664", Length = "0x8")]
		[Token(Token = "0x60002A3")]
		public <>c() { }

		[Address(RVA = "0x16E466C", Offset = "0x16E466C", Length = "0x54")]
		[Token(Token = "0x60002A4")]
		internal HttpEncoder <.cctor>b__13_0() { }

	}

	[Token(Token = "0x400025F")]
	private static Char[] hexChars; //Field offset: 0x0
	[Token(Token = "0x4000260")]
	private static object entitiesLock; //Field offset: 0x8
	[Token(Token = "0x4000261")]
	private static SortedDictionary<String, Char> entities; //Field offset: 0x10
	[Token(Token = "0x4000262")]
	private static Lazy<HttpEncoder> defaultEncoder; //Field offset: 0x18
	[Token(Token = "0x4000263")]
	private static Lazy<HttpEncoder> currentEncoderLazy; //Field offset: 0x20
	[Token(Token = "0x4000264")]
	private static HttpEncoder currentEncoder; //Field offset: 0x28

	[Token(Token = "0x17000085")]
	public static HttpEncoder Current
	{
		[Address(RVA = "0x16DF060", Offset = "0x16DF060", Length = "0xC4")]
		[Token(Token = "0x6000297")]
		 get { } //Length: 196
	}

	[Token(Token = "0x17000084")]
	private static IDictionary<String, Char> Entities
	{
		[Address(RVA = "0x16DF7F8", Offset = "0x16DF7F8", Length = "0x148")]
		[Token(Token = "0x6000296")]
		private get { } //Length: 328
	}

	[Address(RVA = "0x16E3568", Offset = "0x16E3568", Length = "0x1D0")]
	[Token(Token = "0x6000298")]
	private static HttpEncoder() { }

	[Address(RVA = "0x16E3738", Offset = "0x16E3738", Length = "0x8")]
	[Token(Token = "0x6000299")]
	public HttpEncoder() { }

	[Address(RVA = "0x16DF060", Offset = "0x16DF060", Length = "0xC4")]
	[Token(Token = "0x6000297")]
	public static HttpEncoder get_Current() { }

	[Address(RVA = "0x16DF7F8", Offset = "0x16DF7F8", Length = "0x148")]
	[Token(Token = "0x6000296")]
	private static IDictionary<String, Char> get_Entities() { }

	[Address(RVA = "0x16E429C", Offset = "0x16E429C", Length = "0x84")]
	[Token(Token = "0x600029C")]
	private static HttpEncoder GetCustomEncoderFromConfig() { }

	[Address(RVA = "0x16E3740", Offset = "0x16E3740", Length = "0xBC")]
	[Token(Token = "0x600029A")]
	protected private override void HtmlDecode(string value, TextWriter output) { }

	[Address(RVA = "0x16E37FC", Offset = "0x16E37FC", Length = "0x850")]
	[Token(Token = "0x600029E")]
	internal static string HtmlDecode(string s) { }

	[Address(RVA = "0x16DF940", Offset = "0x16DF940", Length = "0x3C28")]
	[Token(Token = "0x60002A1")]
	private static void InitEntities() { }

	[Address(RVA = "0x16DEFA4", Offset = "0x16DEFA4", Length = "0x24")]
	[Token(Token = "0x600029F")]
	internal static bool NotEncoded(char c) { }

	[Address(RVA = "0x16E404C", Offset = "0x16E404C", Length = "0x6C")]
	[Token(Token = "0x600029B")]
	protected private override Byte[] UrlEncode(Byte[] bytes, int offset, int count) { }

	[Address(RVA = "0x16E4320", Offset = "0x16E4320", Length = "0x2E8")]
	[Token(Token = "0x60002A0")]
	internal static void UrlEncodeChar(char c, Stream result, bool isUnicode) { }

	[Address(RVA = "0x16E40B8", Offset = "0x16E40B8", Length = "0x1E4")]
	[Token(Token = "0x600029D")]
	internal static Byte[] UrlEncodeToBytes(Byte[] bytes, int offset, int count) { }

}

