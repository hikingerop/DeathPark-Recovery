namespace System.Linq;

[Token(Token = "0x2000039")]
internal class GroupedEnumerable : IEnumerable<IGrouping`2<TKey, TElement>>, IEnumerable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000AD")]
	private IEnumerable<TSource> source; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000AE")]
	private Func<TSource, TKey> keySelector; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000AF")]
	private Func<TSource, TElement> elementSelector; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000B0")]
	private IEqualityComparer<TKey> comparer; //Field offset: 0x0

	[Address(RVA = "0xFF387C", Offset = "0xFF387C", Length = "0x8C")]
	[Token(Token = "0x6000166")]
	public GroupedEnumerable`3(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer) { }

	[Address(RVA = "0xFF3908", Offset = "0xFF3908", Length = "0x40")]
	[Token(Token = "0x6000167")]
	public override IEnumerator<IGrouping`2<TKey, TElement>> GetEnumerator() { }

	[Address(RVA = "0xFF3948", Offset = "0xFF3948", Length = "0x10")]
	[Token(Token = "0x6000168")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

