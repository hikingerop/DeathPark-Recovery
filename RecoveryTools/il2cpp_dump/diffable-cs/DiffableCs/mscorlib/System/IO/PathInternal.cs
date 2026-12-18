namespace System.IO;

[Token(Token = "0x2000616")]
internal static class PathInternal
{
	[Token(Token = "0x4001851")]
	private static readonly bool s_isCaseSensitive; //Field offset: 0x0

	[Token(Token = "0x17000740")]
	internal static bool IsCaseSensitive
	{
		[Address(RVA = "0x1259A68", Offset = "0x1259A68", Length = "0x58")]
		[Token(Token = "0x6002D73")]
		internal get { } //Length: 88
	}

	[Address(RVA = "0x1259F88", Offset = "0x1259F88", Length = "0x50")]
	[Token(Token = "0x6002D76")]
	private static PathInternal() { }

	[Address(RVA = "0x1256198", Offset = "0x1256198", Length = "0x80")]
	[Token(Token = "0x6002D6E")]
	internal static bool EndsInDirectorySeparator(ReadOnlySpan<Char> path) { }

	[Address(RVA = "0x1259A68", Offset = "0x1259A68", Length = "0x58")]
	[Token(Token = "0x6002D73")]
	internal static bool get_IsCaseSensitive() { }

	[Address(RVA = "0x1259AC0", Offset = "0x1259AC0", Length = "0x2E4")]
	[Token(Token = "0x6002D74")]
	private static bool GetIsCaseSensitive() { }

	[Address(RVA = "0x1256268", Offset = "0x1256268", Length = "0x7C")]
	[Token(Token = "0x6002D6C")]
	internal static int GetRootLength(ReadOnlySpan<Char> path) { }

	[Address(RVA = "0x1256218", Offset = "0x1256218", Length = "0x10")]
	[Token(Token = "0x6002D6D")]
	internal static bool IsDirectorySeparator(char c) { }

	[Address(RVA = "0x1259F80", Offset = "0x1259F80", Length = "0x8")]
	[Token(Token = "0x6002D75")]
	public static bool IsPartiallyQualified(string path) { }

	[Address(RVA = "0x12599EC", Offset = "0x12599EC", Length = "0x7C")]
	[Token(Token = "0x6002D72")]
	internal static bool IsRoot(ReadOnlySpan<Char> path) { }

	[Address(RVA = "0x1259970", Offset = "0x1259970", Length = "0x7C")]
	[Token(Token = "0x6002D6F")]
	internal static bool StartsWithDirectorySeparator(ReadOnlySpan<Char> path) { }

	[Address(RVA = "0x1255984", Offset = "0x1255984", Length = "0x140")]
	[Token(Token = "0x6002D70")]
	internal static string TrimEndingDirectorySeparator(string path) { }

	[Address(RVA = "0x1256424", Offset = "0x1256424", Length = "0x114")]
	[Token(Token = "0x6002D71")]
	internal static ReadOnlySpan<Char> TrimEndingDirectorySeparator(ReadOnlySpan<Char> path) { }

}

