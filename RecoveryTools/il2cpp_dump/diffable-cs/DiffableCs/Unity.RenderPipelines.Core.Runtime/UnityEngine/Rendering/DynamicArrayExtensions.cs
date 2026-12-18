namespace UnityEngine.Rendering;

[Extension]
[Token(Token = "0x2000041")]
public static class DynamicArrayExtensions
{

	[Address(RVA = "0xF13210", Offset = "0xF13210", Length = "0x47C")]
	[Token(Token = "0x600044B")]
	private static int Partition(Span<T> data, int left, int right) { }

	[Address(RVA = "0xF1368C", Offset = "0xF1368C", Length = "0x400")]
	[Token(Token = "0x600044D")]
	private static int Partition(Span<T> data, int left, int right, SortComparer<T> comparer) { }

	[Address(RVA = "0xF13B64", Offset = "0xF13B64", Length = "0xAC")]
	[Token(Token = "0x600044C")]
	private static void QuickSort(Span<T> data, int left, int right) { }

	[Address(RVA = "0xF13C10", Offset = "0xF13C10", Length = "0xB8")]
	[Token(Token = "0x600044E")]
	private static void QuickSort(Span<T> data, int left, int right, SortComparer<T> comparer) { }

	[Address(RVA = "0xF13A8C", Offset = "0xF13A8C", Length = "0x68")]
	[Extension]
	[Token(Token = "0x600044F")]
	public static void QuickSort(DynamicArray<T> array) { }

	[Address(RVA = "0xF13AF4", Offset = "0xF13AF4", Length = "0x70")]
	[Extension]
	[Token(Token = "0x6000450")]
	public static void QuickSort(DynamicArray<T> array, SortComparer<T> comparer) { }

}

