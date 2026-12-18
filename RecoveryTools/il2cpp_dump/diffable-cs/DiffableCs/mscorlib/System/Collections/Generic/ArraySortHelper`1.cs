namespace System.Collections.Generic;

[Token(Token = "0x20005E8")]
internal class ArraySortHelper
{
	[Token(Token = "0x400180C")]
	private static readonly ArraySortHelper<T> s_defaultArraySortHelper; //Field offset: 0x0

	[Token(Token = "0x1700072A")]
	public static ArraySortHelper<T> Default
	{
		[Address(RVA = "0xF8990C", Offset = "0xF8990C", Length = "0x7C")]
		[Token(Token = "0x6002C87")]
		 get { } //Length: 124
	}

	[Address(RVA = "0xF89990", Offset = "0xF89990", Length = "0xD8")]
	[Token(Token = "0x6002C89")]
	private static ArraySortHelper`1() { }

	[Address(RVA = "0xF89988", Offset = "0xF89988", Length = "0x8")]
	[Token(Token = "0x6002C88")]
	public ArraySortHelper`1() { }

	[Address(RVA = "0xF879EC", Offset = "0xF879EC", Length = "0x2C0")]
	[Token(Token = "0x6002C7C")]
	public int BinarySearch(T[] array, int index, int length, T value, IComparer<T> comparer) { }

	[Address(RVA = "0xF890C0", Offset = "0xF890C0", Length = "0x4A0")]
	[Token(Token = "0x6002C85")]
	private static void DownHeap(T[] keys, int i, int n, int lo, Comparison<T> comparer) { }

	[Address(RVA = "0xF8990C", Offset = "0xF8990C", Length = "0x7C")]
	[Token(Token = "0x6002C87")]
	public static ArraySortHelper<T> get_Default() { }

	[Address(RVA = "0xF88F48", Offset = "0xF88F48", Length = "0x178")]
	[Token(Token = "0x6002C84")]
	private static void Heapsort(T[] keys, int lo, int hi, Comparison<T> comparer) { }

	[Address(RVA = "0xF89560", Offset = "0xF89560", Length = "0x3AC")]
	[Token(Token = "0x6002C86")]
	private static void InsertionSort(T[] keys, int lo, int hi, Comparison<T> comparer) { }

	[Address(RVA = "0xF87E60", Offset = "0xF87E60", Length = "0x2A8")]
	[Token(Token = "0x6002C7E")]
	internal static int InternalBinarySearch(T[] array, int index, int length, T value, IComparer<T> comparer) { }

	[Address(RVA = "0xF88700", Offset = "0xF88700", Length = "0x344")]
	[Token(Token = "0x6002C82")]
	private static void IntroSort(T[] keys, int lo, int hi, int depthLimit, Comparison<T> comparer) { }

	[Address(RVA = "0xF88630", Offset = "0xF88630", Length = "0xD0")]
	[Token(Token = "0x6002C81")]
	internal static void IntrospectiveSort(T[] keys, int left, int length, Comparison<T> comparer) { }

	[Address(RVA = "0xF88A44", Offset = "0xF88A44", Length = "0x504")]
	[Token(Token = "0x6002C83")]
	private static int PickPivotAndPartition(T[] keys, int lo, int hi, Comparison<T> comparer) { }

	[Address(RVA = "0xF8777C", Offset = "0xF8777C", Length = "0x270")]
	[Token(Token = "0x6002C7B")]
	public void Sort(T[] keys, int index, int length, IComparer<T> comparer) { }

	[Address(RVA = "0xF87CAC", Offset = "0xF87CAC", Length = "0x1B4")]
	[Token(Token = "0x6002C7D")]
	internal static void Sort(T[] keys, int index, int length, Comparison<T> comparer) { }

	[Address(RVA = "0xF88448", Offset = "0xF88448", Length = "0x1E8")]
	[Token(Token = "0x6002C80")]
	private static void Swap(T[] a, int i, int j) { }

	[Address(RVA = "0xF88108", Offset = "0xF88108", Length = "0x340")]
	[Token(Token = "0x6002C7F")]
	private static void SwapIfGreater(T[] keys, Comparison<T> comparer, int a, int b) { }

}

