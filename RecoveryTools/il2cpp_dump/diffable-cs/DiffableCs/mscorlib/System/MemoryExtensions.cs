namespace System;

[Extension]
[Token(Token = "0x20000E6")]
public static class MemoryExtensions
{

	[Address(RVA = "0xF3D6C8", Offset = "0xF3D6C8", Length = "0x68")]
	[Extension]
	[Token(Token = "0x6000855")]
	public static Span<T> AsSpan(T[] array, int start, int length) { }

	[Address(RVA = "0xF3D578", Offset = "0xF3D578", Length = "0x150")]
	[Extension]
	[Token(Token = "0x6000846")]
	public static Span<T> AsSpan(T[] array, int start) { }

	[Address(RVA = "0x1299728", Offset = "0x1299728", Length = "0x58")]
	[Extension]
	[Token(Token = "0x6000847")]
	public static ReadOnlySpan<Char> AsSpan(string text) { }

	[Address(RVA = "0x1299780", Offset = "0x1299780", Length = "0x8C")]
	[Extension]
	[Token(Token = "0x6000848")]
	public static ReadOnlySpan<Char> AsSpan(string text, int start) { }

	[Address(RVA = "0x129980C", Offset = "0x129980C", Length = "0xA0")]
	[Extension]
	[Token(Token = "0x6000849")]
	public static ReadOnlySpan<Char> AsSpan(string text, int start, int length) { }

	[Address(RVA = "0xF3D528", Offset = "0xF3D528", Length = "0x50")]
	[Extension]
	[Token(Token = "0x6000854")]
	public static Span<T> AsSpan(T[] array) { }

	[Address(RVA = "0x1299294", Offset = "0x1299294", Length = "0x98")]
	[Extension]
	[Token(Token = "0x6000843")]
	internal static bool Contains(ReadOnlySpan<Char> source, char value) { }

	[Address(RVA = "0xF3D730", Offset = "0xF3D730", Length = "0x80")]
	[Extension]
	[Token(Token = "0x6000856")]
	public static void CopyTo(T[] source, Span<T> destination) { }

	[Address(RVA = "0x12994A4", Offset = "0x12994A4", Length = "0x284")]
	[Extension]
	[Token(Token = "0x6000845")]
	public static bool EndsWith(ReadOnlySpan<Char> span, ReadOnlySpan<Char> value, StringComparison comparisonType) { }

	[Address(RVA = "0xF3D7B0", Offset = "0xF3D7B0", Length = "0x13C")]
	[Extension]
	[Token(Token = "0x6000853")]
	public static bool EndsWith(ReadOnlySpan<T> span, ReadOnlySpan<T> value) { }

	[Address(RVA = "0x129914C", Offset = "0x129914C", Length = "0x9C")]
	[Extension]
	[Token(Token = "0x6000841")]
	internal static bool EqualsOrdinal(ReadOnlySpan<Char> span, ReadOnlySpan<Char> value) { }

	[Address(RVA = "0x12991E8", Offset = "0x12991E8", Length = "0xAC")]
	[Extension]
	[Token(Token = "0x6000842")]
	internal static bool EqualsOrdinalIgnoreCase(ReadOnlySpan<Char> span, ReadOnlySpan<Char> value) { }

	[Address(RVA = "0xF3DB24", Offset = "0xF3DB24", Length = "0x238")]
	[Extension]
	[Token(Token = "0x600084D")]
	public static int IndexOf(Span<T> span, T value) { }

	[Address(RVA = "0xF3DD5C", Offset = "0xF3DD5C", Length = "0xDC")]
	[Extension]
	[Token(Token = "0x600084E")]
	public static int IndexOf(Span<T> span, ReadOnlySpan<T> value) { }

	[Address(RVA = "0xF3D8EC", Offset = "0xF3D8EC", Length = "0x238")]
	[Extension]
	[Token(Token = "0x600084F")]
	public static int IndexOf(ReadOnlySpan<T> span, T value) { }

	[Address(RVA = "0xF3DE38", Offset = "0xF3DE38", Length = "0xDC")]
	[Extension]
	[Token(Token = "0x6000850")]
	public static int IndexOfAny(ReadOnlySpan<T> span, ReadOnlySpan<T> values) { }

	[Address(RVA = "0xF3DF14", Offset = "0xF3DF14", Length = "0x328")]
	[Token(Token = "0x6000857")]
	private static bool IsTypeComparableAsBytes(out ulong size) { }

	[Address(RVA = "0xF3E23C", Offset = "0xF3E23C", Length = "0x124")]
	[Extension]
	[Token(Token = "0x6000851")]
	public static bool SequenceEqual(ReadOnlySpan<T> span, ReadOnlySpan<T> other) { }

	[Address(RVA = "0xF3E360", Offset = "0xF3E360", Length = "0x124")]
	[Extension]
	[Token(Token = "0x6000852")]
	public static bool StartsWith(ReadOnlySpan<T> span, ReadOnlySpan<T> value) { }

	[Address(RVA = "0x129932C", Offset = "0x129932C", Length = "0x178")]
	[Extension]
	[Token(Token = "0x6000844")]
	public static int ToUpperInvariant(ReadOnlySpan<Char> source, Span<Char> destination) { }

	[Address(RVA = "0x12900AC", Offset = "0x12900AC", Length = "0x10")]
	[Extension]
	[Token(Token = "0x600084A")]
	public static ReadOnlySpan<Char> Trim(ReadOnlySpan<Char> span) { }

	[Address(RVA = "0x12999C8", Offset = "0x12999C8", Length = "0x134")]
	[Extension]
	[Token(Token = "0x600084C")]
	public static ReadOnlySpan<Char> TrimEnd(ReadOnlySpan<Char> span) { }

	[Address(RVA = "0x12998AC", Offset = "0x12998AC", Length = "0x11C")]
	[Extension]
	[Token(Token = "0x600084B")]
	public static ReadOnlySpan<Char> TrimStart(ReadOnlySpan<Char> span) { }

}

