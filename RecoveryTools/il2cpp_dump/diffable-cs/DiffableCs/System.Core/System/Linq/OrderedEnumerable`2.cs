namespace System.Linq;

[Token(Token = "0x200003C")]
internal class OrderedEnumerable : OrderedEnumerable<TElement>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000B8")]
	internal OrderedEnumerable<TElement> parent; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000B9")]
	internal Func<TElement, TKey> keySelector; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000BA")]
	internal IComparer<TKey> comparer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000BB")]
	internal bool descending; //Field offset: 0x0

	[Address(RVA = "0x102BBD8", Offset = "0x102BBD8", Length = "0xA0")]
	[Token(Token = "0x6000174")]
	internal OrderedEnumerable`2(IEnumerable<TElement> source, Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending) { }

	[Address(RVA = "0x102BC78", Offset = "0x102BC78", Length = "0xB0")]
	[Token(Token = "0x6000175")]
	internal virtual EnumerableSorter<TElement> GetEnumerableSorter(EnumerableSorter<TElement> next) { }

}

