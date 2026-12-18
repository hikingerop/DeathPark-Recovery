namespace System.IO.Enumeration;

[Token(Token = "0x2000659")]
public static class FileSystemName
{
	[Token(Token = "0x4001974")]
	private static readonly Char[] s_wildcardChars; //Field offset: 0x0
	[Token(Token = "0x4001975")]
	private static readonly Char[] s_simpleWildcardChars; //Field offset: 0x8

	[Address(RVA = "0x1275940", Offset = "0x1275940", Length = "0xD8")]
	[Token(Token = "0x6002FE8")]
	private static FileSystemName() { }

	[Address(RVA = "0x1274764", Offset = "0x1274764", Length = "0x88")]
	[Token(Token = "0x6002FE6")]
	public static bool MatchesSimpleExpression(ReadOnlySpan<Char> expression, ReadOnlySpan<Char> name, bool ignoreCase = true) { }

	[Address(RVA = "0x12747EC", Offset = "0x12747EC", Length = "0x88")]
	[Token(Token = "0x6002FE5")]
	public static bool MatchesWin32Expression(ReadOnlySpan<Char> expression, ReadOnlySpan<Char> name, bool ignoreCase = true) { }

	[Address(RVA = "0x12750AC", Offset = "0x12750AC", Length = "0x894")]
	[Token(Token = "0x6002FE7")]
	private static bool MatchPattern(ReadOnlySpan<Char> expression, ReadOnlySpan<Char> name, bool ignoreCase, bool useExtendedWildcards) { }

	[Address(RVA = "0x1274124", Offset = "0x1274124", Length = "0x418")]
	[Token(Token = "0x6002FE4")]
	public static string TranslateWin32Expression(string expression) { }

}

