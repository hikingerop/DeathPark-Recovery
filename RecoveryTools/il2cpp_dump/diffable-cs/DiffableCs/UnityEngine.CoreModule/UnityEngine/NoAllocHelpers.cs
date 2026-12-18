namespace UnityEngine;

[Token(Token = "0x2000181")]
internal static class NoAllocHelpers
{
	[Token(Token = "0x2000182")]
	private class ListPrivateFieldAccess
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005E4")]
		internal T[] _items; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005E5")]
		internal int _size; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005E6")]
		internal int _version; //Field offset: 0x0

	}


	[Address(RVA = "0xF416D0", Offset = "0xF416D0", Length = "0x150")]
	[Token(Token = "0x6000AB8")]
	public static void EnsureListElemCount(List<T> list, int count) { }

	[Address(RVA = "0xF41820", Offset = "0xF41820", Length = "0x58")]
	[Token(Token = "0x6000ABB")]
	public static T[] ExtractArrayFromList(List<T> list) { }

	[Address(RVA = "0xF41878", Offset = "0xF41878", Length = "0x78")]
	[Token(Token = "0x6000ABC")]
	public static void ResetListContents(List<T> list, ReadOnlySpan<T> span) { }

	[Address(RVA = "0xF418F0", Offset = "0xF418F0", Length = "0xB4")]
	[Token(Token = "0x6000ABD")]
	public static void ResetListSize(List<T> list, int size) { }

	[Address(RVA = "0x1A34D50", Offset = "0x1A34D50", Length = "0x10")]
	[Token(Token = "0x6000AB9")]
	public static int SafeLength(Array values) { }

	[Address(RVA = "0xF419A4", Offset = "0xF419A4", Length = "0x34")]
	[Token(Token = "0x6000ABA")]
	public static int SafeLength(List<T> values) { }

}

