namespace System.Text;

[Token(Token = "0x2000288")]
internal static class StringBuilderCache
{
	[ThreadStatic]
	[Token(Token = "0x4000B05")]
	private static StringBuilder t_cachedInstance; //Field offset: 0x80000000

	[Address(RVA = "0x1150F3C", Offset = "0x1150F3C", Length = "0xCC")]
	[Token(Token = "0x60015A9")]
	public static StringBuilder Acquire(int capacity = 16) { }

	[Address(RVA = "0x1151088", Offset = "0x1151088", Length = "0x3C")]
	[Token(Token = "0x60015AB")]
	public static string GetStringAndRelease(StringBuilder sb) { }

	[Address(RVA = "0x1151008", Offset = "0x1151008", Length = "0x80")]
	[Token(Token = "0x60015AA")]
	public static void Release(StringBuilder sb) { }

}

