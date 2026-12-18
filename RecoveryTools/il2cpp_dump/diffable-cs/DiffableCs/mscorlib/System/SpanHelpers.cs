namespace System;

[Extension]
[Token(Token = "0x2000107")]
internal static class SpanHelpers
{

	[Address(RVA = "0x12AD174", Offset = "0x12AD174", Length = "0x22C")]
	[Token(Token = "0x60009A3")]
	public static void ClearWithoutReferences(ref byte b, ulong byteLength) { }

	[Address(RVA = "0x12AD3A0", Offset = "0x12AD3A0", Length = "0x150")]
	[Token(Token = "0x60009A4")]
	public static void ClearWithReferences(ref IntPtr ip, ulong pointerSizeLength) { }

	[Address(RVA = "0x12ACE18", Offset = "0x12ACE18", Length = "0x138")]
	[Token(Token = "0x60009A0")]
	public static bool EndsWithCultureHelper(ReadOnlySpan<Char> span, ReadOnlySpan<Char> value, CompareInfo compareInfo) { }

	[Address(RVA = "0x12ACF50", Offset = "0x12ACF50", Length = "0x120")]
	[Token(Token = "0x60009A1")]
	public static bool EndsWithCultureIgnoreCaseHelper(ReadOnlySpan<Char> span, ReadOnlySpan<Char> value, CompareInfo compareInfo) { }

	[Address(RVA = "0x12AD070", Offset = "0x12AD070", Length = "0x104")]
	[Token(Token = "0x60009A2")]
	public static bool EndsWithOrdinalIgnoreCaseHelper(ReadOnlySpan<Char> span, ReadOnlySpan<Char> value) { }

	[Address(RVA = "0xF501A0", Offset = "0xF501A0", Length = "0xE14")]
	[Token(Token = "0x600099D")]
	public static int IndexOf(ref T searchSpace, T value, int length) { }

	[Address(RVA = "0xF50FB4", Offset = "0xF50FB4", Length = "0x23C")]
	[Token(Token = "0x600099C")]
	public static int IndexOf(ref T searchSpace, int searchSpaceLength, ref T value, int valueLength) { }

	[Address(RVA = "0x12AB350", Offset = "0x12AB350", Length = "0xD0")]
	[Token(Token = "0x6000991")]
	public static int IndexOf(ref byte searchSpace, int searchSpaceLength, ref byte value, int valueLength) { }

	[Address(RVA = "0x12ABD58", Offset = "0x12ABD58", Length = "0x670")]
	[Token(Token = "0x6000996")]
	public static int IndexOf(ref char searchSpace, char value, int length) { }

	[Address(RVA = "0x12AB420", Offset = "0x12AB420", Length = "0x2AC")]
	[Token(Token = "0x6000993")]
	public static int IndexOf(ref byte searchSpace, byte value, int length) { }

	[Address(RVA = "0xF511F0", Offset = "0xF511F0", Length = "0x178")]
	[Token(Token = "0x600099E")]
	public static int IndexOfAny(ref T searchSpace, int searchSpaceLength, ref T value, int valueLength) { }

	[Address(RVA = "0x12AB6CC", Offset = "0x12AB6CC", Length = "0x7C")]
	[Token(Token = "0x6000992")]
	public static int IndexOfAny(ref byte searchSpace, int searchSpaceLength, ref byte value, int valueLength) { }

	[Address(RVA = "0x12AC3C8", Offset = "0x12AC3C8", Length = "0x614")]
	[Token(Token = "0x6000997")]
	public static int LastIndexOf(ref char searchSpace, char value, int length) { }

	[Address(RVA = "0x12ACBD4", Offset = "0x12ACBD4", Length = "0x20")]
	[Token(Token = "0x6000999")]
	private static int LocateFirstFoundChar(ulong match) { }

	[Address(RVA = "0x12AC9DC", Offset = "0x12AC9DC", Length = "0x1F8")]
	[Token(Token = "0x6000998")]
	private static int LocateFirstFoundChar(Vector<UInt16> match) { }

	[Address(RVA = "0x12ACDEC", Offset = "0x12ACDEC", Length = "0x2C")]
	[Token(Token = "0x600099B")]
	private static int LocateLastFoundChar(ulong match) { }

	[Address(RVA = "0x12ACBF4", Offset = "0x12ACBF4", Length = "0x1F8")]
	[Token(Token = "0x600099A")]
	private static int LocateLastFoundChar(Vector<UInt16> match) { }

	[Address(RVA = "0x12AB8B8", Offset = "0x12AB8B8", Length = "0x4A0")]
	[Token(Token = "0x6000995")]
	public static int SequenceCompareTo(ref char first, int firstLength, ref char second, int secondLength) { }

	[Address(RVA = "0xF51368", Offset = "0xF51368", Length = "0x1098")]
	[Token(Token = "0x600099F")]
	public static bool SequenceEqual(ref T first, ref T second, int length) { }

	[Address(RVA = "0x12AB748", Offset = "0x12AB748", Length = "0x170")]
	[Token(Token = "0x6000994")]
	public static bool SequenceEqual(ref byte first, ref byte second, ulong length) { }

}

