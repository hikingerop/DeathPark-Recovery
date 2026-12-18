namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000076")]
internal static class JavaScriptUtils
{
	[Token(Token = "0x4000221")]
	internal static readonly Boolean[] SingleQuoteCharEscapeFlags; //Field offset: 0x0
	[Token(Token = "0x4000222")]
	internal static readonly Boolean[] DoubleQuoteCharEscapeFlags; //Field offset: 0x8
	[Token(Token = "0x4000223")]
	internal static readonly Boolean[] HtmlCharEscapeFlags; //Field offset: 0x10

	[Address(RVA = "0x13426F8", Offset = "0x13426F8", Length = "0xA10")]
	[Token(Token = "0x6000315")]
	private static JavaScriptUtils() { }

	[Address(RVA = "0x1343820", Offset = "0x1343820", Length = "0xB8")]
	[Token(Token = "0x600031A")]
	private static int FirstCharToEscape(string s, Boolean[] charEscapeFlags, StringEscapeHandling stringEscapeHandling) { }

	[Address(RVA = "0x1343108", Offset = "0x1343108", Length = "0xAC")]
	[Token(Token = "0x6000316")]
	public static Boolean[] GetCharEscapeFlags(StringEscapeHandling stringEscapeHandling, char quoteChar) { }

	[Address(RVA = "0x13431B4", Offset = "0x13431B4", Length = "0x7C")]
	[Token(Token = "0x6000317")]
	public static bool ShouldEscapeJavaScriptString(string s, Boolean[] charEscapeFlags) { }

	[Address(RVA = "0x1343990", Offset = "0x1343990", Length = "0x1D4")]
	[Token(Token = "0x6000319")]
	public static string ToEscapedJavaScriptString(string value, char delimiter, bool appendDelimiters, StringEscapeHandling stringEscapeHandling) { }

	[Address(RVA = "0x134408C", Offset = "0x134408C", Length = "0x1A4")]
	[Token(Token = "0x600031C")]
	private static bool TryGetDateConstructorValue(JsonReader reader, out Nullable<Int64>& integer, out string errorMessage) { }

	[Address(RVA = "0x1343C2C", Offset = "0x1343C2C", Length = "0x460")]
	[Token(Token = "0x600031B")]
	public static bool TryGetDateFromConstructorJson(JsonReader reader, out DateTime dateTime, out string errorMessage) { }

	[Address(RVA = "0x1343230", Offset = "0x1343230", Length = "0x5F0")]
	[NullableContext(2)]
	[Token(Token = "0x6000318")]
	public static void WriteEscapedJavaScriptString(TextWriter writer, string s, char delimiter, bool appendDelimiters, Boolean[] charEscapeFlags, StringEscapeHandling stringEscapeHandling, IArrayPool<Char> bufferPool, ref Char[] writeBuffer) { }

}

