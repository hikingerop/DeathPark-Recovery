namespace UnityEngine.ProBuilder;

[Extension]
[Token(Token = "0x2000006")]
internal static class ArrayUtility
{
	[CompilerGenerated]
	[Token(Token = "0x2000008")]
	private sealed class <>c__23
	{
		[Token(Token = "0x400000F")]
		public static readonly <>c__23<T> <>9; //Field offset: 0x0
		[Token(Token = "0x4000010")]
		public static Func<T, String> <>9__23_0; //Field offset: 0x0

		[Address(RVA = "0xF6A998", Offset = "0xF6A998", Length = "0xD8")]
		[Token(Token = "0x6000029")]
		private static <>c__23`1() { }

		[Address(RVA = "0xF6AA70", Offset = "0xF6AA70", Length = "0x8")]
		[Token(Token = "0x600002A")]
		public <>c__23`1() { }

		[Address(RVA = "0xF6AA78", Offset = "0xF6AA78", Length = "0xF4")]
		[Token(Token = "0x600002B")]
		internal string <ToString>b__23_0(T x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000009")]
	private sealed class <>c__DisplayClass21_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000011")]
		public HashSet<TKey> knownKeys; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000012")]
		public Func<TSource, TKey> keySelector; //Field offset: 0x0

		[Address(RVA = "0xF6D3F4", Offset = "0xF6D3F4", Length = "0x8")]
		[Token(Token = "0x600002C")]
		public <>c__DisplayClass21_0`2() { }

		[Address(RVA = "0xF6D3FC", Offset = "0xF6D3FC", Length = "0x124")]
		[Token(Token = "0x600002D")]
		internal bool <DistinctBy>b__0(TSource x) { }

	}

	[Token(Token = "0x2000007")]
	private struct SearchRange
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000D")]
		public int begin; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400000E")]
		public int end; //Field offset: 0x4

		[Address(RVA = "0x17F0620", Offset = "0x17F0620", Length = "0x8")]
		[Token(Token = "0x6000025")]
		public SearchRange(int begin, int end) { }

		[Address(RVA = "0x17F063C", Offset = "0x17F063C", Length = "0x18")]
		[Token(Token = "0x6000027")]
		public int Center() { }

		[Address(RVA = "0x17F0654", Offset = "0x17F0654", Length = "0x14C")]
		[Token(Token = "0x6000028")]
		public virtual string ToString() { }

		[Address(RVA = "0x17F0628", Offset = "0x17F0628", Length = "0x14")]
		[Token(Token = "0x6000026")]
		public bool Valid() { }

	}


	[Address(RVA = "0xEFD8FC", Offset = "0xEFD8FC", Length = "0x110")]
	[Extension]
	[Token(Token = "0x6000011")]
	public static T[] Add(T[] arr, T val) { }

	[Address(RVA = "0xEFDA0C", Offset = "0xEFDA0C", Length = "0x230")]
	[Extension]
	[Token(Token = "0x6000020")]
	public static void AddOrAppend(Dictionary<T, List`1<K>> dictionary, T key, K value) { }

	[Address(RVA = "0xEFDC3C", Offset = "0xEFDC3C", Length = "0x160")]
	[Extension]
	[Token(Token = "0x6000021")]
	public static void AddOrAppendRange(Dictionary<T, List`1<K>> dictionary, T key, List<K> value) { }

	[Address(RVA = "0xEFDD9C", Offset = "0xEFDD9C", Length = "0xA4")]
	[Extension]
	[Token(Token = "0x6000012")]
	public static T[] AddRange(T[] arr, T[] val) { }

	[Address(RVA = "0xEFDE40", Offset = "0xEFDE40", Length = "0x27C")]
	[Extension]
	[Token(Token = "0x6000010")]
	public static IEnumerable<Int32> AllIndexesOf(IList<T> list, Func<T, Boolean> lambda) { }

	[Address(RVA = "0xEFE0BC", Offset = "0xEFE0BC", Length = "0xE0")]
	[Extension]
	[Token(Token = "0x600001D")]
	public static T[] Concat(T[] x, T[] y) { }

	[Address(RVA = "0xEFE318", Offset = "0xEFE318", Length = "0x1CC")]
	[Extension]
	[Token(Token = "0x600001C")]
	public static bool ContainsMatch(T[] a, T[] b, out int index_a, out int index_b) { }

	[Address(RVA = "0xEFE19C", Offset = "0xEFE19C", Length = "0x17C")]
	[Extension]
	[Token(Token = "0x600001B")]
	public static bool ContainsMatch(T[] a, T[] b) { }

	[Address(RVA = "0xEFE4E4", Offset = "0xEFE4E4", Length = "0xE4")]
	[Extension]
	[Token(Token = "0x6000022")]
	public static IEnumerable<TSource> DistinctBy(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }

	[Address(RVA = "0xEFE700", Offset = "0xEFE700", Length = "0x104")]
	[Token(Token = "0x600001A")]
	public static T[] Fill(T val, int length) { }

	[Address(RVA = "0xEFE5C8", Offset = "0xEFE5C8", Length = "0x138")]
	[Token(Token = "0x6000019")]
	public static List<T> Fill(Func<Int32, T> ctor, int length) { }

	[Address(RVA = "0xEFE804", Offset = "0xEFE804", Length = "0x178")]
	[Token(Token = "0x600001F")]
	public static T[] Fill(int count, Func<Int32, T> ctor) { }

	[Address(RVA = "0xEFE97C", Offset = "0xEFE97C", Length = "0x270")]
	[Extension]
	[Token(Token = "0x600001E")]
	public static int IndexOf(List<List`1<T>> InList, T InValue) { }

	[Address(RVA = "0xEFEBEC", Offset = "0xEFEBEC", Length = "0x710")]
	[Token(Token = "0x6000018")]
	public static int NearestIndexPriorToValue(IList<T> sorted_list, T value) { }

	[Address(RVA = "0xEFF424", Offset = "0xEFF424", Length = "0x4C")]
	[Extension]
	[Token(Token = "0x6000014")]
	public static T[] Remove(T[] arr, IEnumerable<T> val) { }

	[Address(RVA = "0xEFF2FC", Offset = "0xEFF2FC", Length = "0x128")]
	[Extension]
	[Token(Token = "0x6000013")]
	public static T[] Remove(T[] arr, T val) { }

	[Address(RVA = "0xEFF470", Offset = "0xEFF470", Length = "0xB8")]
	[Extension]
	[Token(Token = "0x6000016")]
	public static T[] RemoveAt(IList<T> list, IEnumerable<Int32> indexes) { }

	[Address(RVA = "0xEFF528", Offset = "0xEFF528", Length = "0x128")]
	[Extension]
	[Token(Token = "0x6000015")]
	public static T[] RemoveAt(T[] arr, int index) { }

	[Address(RVA = "0xEFF650", Offset = "0xEFF650", Length = "0x418")]
	[Extension]
	[Token(Token = "0x6000017")]
	public static T[] SortedRemoveAt(IList<T> list, IList<Int32> sorted) { }

	[Address(RVA = "0xEFFF34", Offset = "0xEFFF34", Length = "0x17C")]
	[Extension]
	[Token(Token = "0x6000024")]
	public static string ToString(IEnumerable<T> arr, string separator = ", ") { }

	[Address(RVA = "0xEFFA68", Offset = "0xEFFA68", Length = "0x4CC")]
	[Extension]
	[Token(Token = "0x6000023")]
	public static string ToString(Dictionary<TKey, TValue> dict) { }

	[Address(RVA = "0xF000B0", Offset = "0xF000B0", Length = "0x44C")]
	[Extension]
	[Token(Token = "0x600000F")]
	public static List<T> ValuesWithIndexes(List<T> arr, IList<Int32> indexes) { }

	[Address(RVA = "0xF004FC", Offset = "0xF004FC", Length = "0x124")]
	[Extension]
	[Token(Token = "0x600000E")]
	public static T[] ValuesWithIndexes(T[] arr, Int32[] indexes) { }

}

