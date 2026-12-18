namespace System.Runtime.InteropServices;

[Token(Token = "0x2000415")]
public static class MemoryMarshal
{

	[Address(RVA = "0xF3E540", Offset = "0xF3E540", Length = "0xBC")]
	[Token(Token = "0x6001F63")]
	public static Span<Byte> AsBytes(Span<T> span) { }

	[Address(RVA = "0xF3E484", Offset = "0xF3E484", Length = "0xBC")]
	[Token(Token = "0x6001F64")]
	public static ReadOnlySpan<Byte> AsBytes(ReadOnlySpan<T> span) { }

	[Address(RVA = "0xF3E5FC", Offset = "0xF3E5FC", Length = "0x4")]
	[Token(Token = "0x6001F65")]
	public static Memory<T> AsMemory(ReadOnlyMemory<T> memory) { }

	[Address(RVA = "0xF3E600", Offset = "0xF3E600", Length = "0x34")]
	[Token(Token = "0x6001F6A")]
	public static ReadOnlySpan<T> CreateReadOnlySpan(ref T reference, int length) { }

	[Address(RVA = "0xF3E668", Offset = "0xF3E668", Length = "0x34")]
	[Token(Token = "0x6001F68")]
	internal static T GetNonNullPinnableReference(Span<T> span) { }

	[Address(RVA = "0xF3E634", Offset = "0xF3E634", Length = "0x34")]
	[Token(Token = "0x6001F69")]
	internal static T GetNonNullPinnableReference(ReadOnlySpan<T> span) { }

	[Address(RVA = "0xF3E6A0", Offset = "0xF3E6A0", Length = "0x4")]
	[Token(Token = "0x6001F66")]
	public static T GetReference(Span<T> span) { }

	[Address(RVA = "0xF3E69C", Offset = "0xF3E69C", Length = "0x4")]
	[Token(Token = "0x6001F67")]
	public static T GetReference(ReadOnlySpan<T> span) { }

	[Address(RVA = "0xF3E6A4", Offset = "0xF3E6A4", Length = "0x254")]
	[Token(Token = "0x6001F6B")]
	public static bool TryGetArray(ReadOnlyMemory<T> memory, out ArraySegment<T>& segment) { }

}

