namespace Newtonsoft.Json.Utilities;

[Extension]
[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000092")]
internal static class StringUtils
{
	[CompilerGenerated]
	[Token(Token = "0x2000094")]
	private sealed class <>c__DisplayClass14_0
	{
		[FieldOffset(Offset = "0x0")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		[Token(Token = "0x400024D")]
		public Func<TSource, String> valueSelector; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Nullable(0)]
		[Token(Token = "0x400024E")]
		public string testValue; //Field offset: 0x0

		[Address(RVA = "0xF6C0A8", Offset = "0xF6C0A8", Length = "0x8")]
		[Token(Token = "0x60003CD")]
		public <>c__DisplayClass14_0`1() { }

		[Address(RVA = "0xF6C0B0", Offset = "0xF6C0B0", Length = "0xE8")]
		[NullableContext(0)]
		[Token(Token = "0x60003CE")]
		internal bool <ForgivingCaseSensitiveFind>b__0(TSource s) { }

		[Address(RVA = "0xF6C198", Offset = "0xF6C198", Length = "0xE8")]
		[NullableContext(0)]
		[Token(Token = "0x60003CF")]
		internal bool <ForgivingCaseSensitiveFind>b__1(TSource s) { }

	}

	[NullableContext(0)]
	[Token(Token = "0x2000093")]
	private enum SeparatedCaseState
	{
		Start = 0,
		Lower = 1,
		Upper = 2,
		NewWord = 3,
	}


	[Address(RVA = "0x1343B64", Offset = "0x1343B64", Length = "0xC8")]
	[Token(Token = "0x60003BF")]
	public static StringWriter CreateStringWriter(int capacity) { }

	[Address(RVA = "0x134ADF0", Offset = "0x134ADF0", Length = "0x40")]
	[Extension]
	[Token(Token = "0x60003CB")]
	public static bool EndsWith(string source, char value) { }

	[Address(RVA = "0xF53604", Offset = "0xF53604", Length = "0x22C")]
	[Extension]
	[Token(Token = "0x60003C1")]
	public static TSource ForgivingCaseSensitiveFind(IEnumerable<TSource> source, Func<TSource, String> valueSelector, string testValue) { }

	[Address(RVA = "0x1335FD8", Offset = "0x1335FD8", Length = "0xA8")]
	[Extension]
	[Token(Token = "0x60003BA")]
	public static string FormatWith(string format, IFormatProvider provider, object arg0) { }

	[Address(RVA = "0x133710C", Offset = "0x133710C", Length = "0xDC")]
	[Extension]
	[Token(Token = "0x60003BB")]
	public static string FormatWith(string format, IFormatProvider provider, object arg0, object arg1) { }

	[Address(RVA = "0x134A5CC", Offset = "0x134A5CC", Length = "0x108")]
	[Extension]
	[Token(Token = "0x60003BC")]
	public static string FormatWith(string format, IFormatProvider provider, object arg0, object arg1, object arg2) { }

	[Address(RVA = "0x134A6D4", Offset = "0x134A6D4", Length = "0x13C")]
	[Extension]
	[NullableContext(2)]
	[Token(Token = "0x60003BD")]
	public static string FormatWith(string format, IFormatProvider provider, object arg0, object arg1, object arg2, object arg3) { }

	[Address(RVA = "0x134A560", Offset = "0x134A560", Length = "0x6C")]
	[Extension]
	[Token(Token = "0x60003BE")]
	private static string FormatWith(string format, IFormatProvider provider, Object[] args) { }

	[Address(RVA = "0x1344C74", Offset = "0x1344C74", Length = "0x14")]
	[Token(Token = "0x60003C9")]
	public static int IndexOf(string s, char c) { }

	[Address(RVA = "0x134AD44", Offset = "0x134AD44", Length = "0x34")]
	[Token(Token = "0x60003C7")]
	public static bool IsHighSurrogate(char c) { }

	[Address(RVA = "0x134AD78", Offset = "0x134AD78", Length = "0x34")]
	[Token(Token = "0x60003C8")]
	public static bool IsLowSurrogate(char c) { }

	[Address(RVA = "0x133BC6C", Offset = "0x133BC6C", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x60003B9")]
	public static bool IsNullOrEmpty(string value) { }

	[Address(RVA = "0x134ADAC", Offset = "0x134ADAC", Length = "0x44")]
	[Extension]
	[Token(Token = "0x60003CA")]
	public static bool StartsWith(string source, char value) { }

	[Address(RVA = "0x134A810", Offset = "0x134A810", Length = "0x1C4")]
	[Token(Token = "0x60003C2")]
	public static string ToCamelCase(string s) { }

	[Address(RVA = "0x13438D8", Offset = "0x13438D8", Length = "0xB8")]
	[Token(Token = "0x60003C0")]
	public static void ToCharAsUnicode(char c, Char[] buffer) { }

	[Address(RVA = "0x134AD3C", Offset = "0x134AD3C", Length = "0x8")]
	[Token(Token = "0x60003C5")]
	public static string ToKebabCase(string s) { }

	[Address(RVA = "0x134A9D4", Offset = "0x134A9D4", Length = "0x84")]
	[Token(Token = "0x60003C3")]
	private static char ToLower(char c) { }

	[Address(RVA = "0x134AA60", Offset = "0x134AA60", Length = "0x2DC")]
	[Token(Token = "0x60003C6")]
	private static string ToSeparatedCase(string s, char separator) { }

	[Address(RVA = "0x134AA58", Offset = "0x134AA58", Length = "0x8")]
	[Token(Token = "0x60003C4")]
	public static string ToSnakeCase(string s) { }

	[Address(RVA = "0x1349004", Offset = "0x1349004", Length = "0x190")]
	[Extension]
	[Token(Token = "0x60003CC")]
	public static string Trim(string s, int start, int length) { }

}

