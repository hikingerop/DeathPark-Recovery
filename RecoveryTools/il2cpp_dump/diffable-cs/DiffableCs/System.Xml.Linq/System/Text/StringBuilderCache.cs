namespace System.Text;

[Token(Token = "0x2000025")]
internal static class StringBuilderCache
{
	[ThreadStatic]
	[Token(Token = "0x400005E")]
	private static StringBuilder t_cachedInstance; //Field offset: 0x80000000

	[Address(RVA = "0x15479F0", Offset = "0x15479F0", Length = "0xC0")]
	[Token(Token = "0x60000E1")]
	public static StringBuilder Acquire(int capacity = 16) { }

	[Address(RVA = "0x1547AB0", Offset = "0x1547AB0", Length = "0x3C")]
	[Token(Token = "0x60000E3")]
	public static string GetStringAndRelease(StringBuilder sb) { }

	[Address(RVA = "0x154B6FC", Offset = "0x154B6FC", Length = "0x78")]
	[Token(Token = "0x60000E2")]
	public static void Release(StringBuilder sb) { }

}

