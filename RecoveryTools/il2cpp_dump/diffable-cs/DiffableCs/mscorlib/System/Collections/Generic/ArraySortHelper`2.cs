namespace System.Collections.Generic;

[Token(Token = "0x20005E9")]
internal class ArraySortHelper
{
	[Token(Token = "0x400180D")]
	private static readonly ArraySortHelper<TKey, TValue> s_defaultArraySortHelper; //Field offset: 0x0

	[Token(Token = "0x1700072B")]
	public static ArraySortHelper<TKey, TValue> Default
	{
		[Address(RVA = "0xF8BD44", Offset = "0xF8BD44", Length = "0x7C")]
		[Token(Token = "0x6002C93")]
		 get { } //Length: 124
	}

	[Address(RVA = "0xF8BDC8", Offset = "0xF8BDC8", Length = "0xD8")]
	[Token(Token = "0x6002C95")]
	private static ArraySortHelper`2() { }

	[Address(RVA = "0xF8BDC0", Offset = "0xF8BDC0", Length = "0x8")]
	[Token(Token = "0x6002C94")]
	public ArraySortHelper`2() { }

	[Address(RVA = "0xF8B0A8", Offset = "0xF8B0A8", Length = "0x710")]
	[Token(Token = "0x6002C91")]
	private static void DownHeap(TKey[] keys, TValue[] values, int i, int n, int lo, IComparer<TKey> comparer) { }

	[Address(RVA = "0xF8BD44", Offset = "0xF8BD44", Length = "0x7C")]
	[Token(Token = "0x6002C93")]
	public static ArraySortHelper<TKey, TValue> get_Default() { }

	[Address(RVA = "0xF8AF18", Offset = "0xF8AF18", Length = "0x190")]
	[Token(Token = "0x6002C90")]
	private static void Heapsort(TKey[] keys, TValue[] values, int lo, int hi, IComparer<TKey> comparer) { }

	[Address(RVA = "0xF8B7B8", Offset = "0xF8B7B8", Length = "0x58C")]
	[Token(Token = "0x6002C92")]
	private static void InsertionSort(TKey[] keys, TValue[] values, int lo, int hi, IComparer<TKey> comparer) { }

	[Address(RVA = "0xF8A588", Offset = "0xF8A588", Length = "0x37C")]
	[Token(Token = "0x6002C8E")]
	private static void IntroSort(TKey[] keys, TValue[] values, int lo, int hi, int depthLimit, IComparer<TKey> comparer) { }

	[Address(RVA = "0xF8A4B0", Offset = "0xF8A4B0", Length = "0xD8")]
	[Token(Token = "0x6002C8D")]
	internal static void IntrospectiveSort(TKey[] keys, TValue[] values, int left, int length, IComparer<TKey> comparer) { }

	[Address(RVA = "0xF8A904", Offset = "0xF8A904", Length = "0x614")]
	[Token(Token = "0x6002C8F")]
	private static int PickPivotAndPartition(TKey[] keys, TValue[] values, int lo, int hi, IComparer<TKey> comparer) { }

	[Address(RVA = "0xF89A68", Offset = "0xF89A68", Length = "0x1D8")]
	[Token(Token = "0x6002C8A")]
	public void Sort(TKey[] keys, TValue[] values, int index, int length, IComparer<TKey> comparer) { }

	[Address(RVA = "0xF8A158", Offset = "0xF8A158", Length = "0x358")]
	[Token(Token = "0x6002C8C")]
	private static void Swap(TKey[] keys, TValue[] values, int i, int j) { }

	[Address(RVA = "0xF89C40", Offset = "0xF89C40", Length = "0x518")]
	[Token(Token = "0x6002C8B")]
	private static void SwapIfGreaterWithItems(TKey[] keys, TValue[] values, IComparer<TKey> comparer, int a, int b) { }

}

