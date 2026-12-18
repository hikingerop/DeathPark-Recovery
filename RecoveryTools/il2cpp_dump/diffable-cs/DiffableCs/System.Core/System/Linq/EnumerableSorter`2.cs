namespace System.Linq;

[Token(Token = "0x200003E")]
internal class EnumerableSorter : EnumerableSorter<TElement>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000BC")]
	internal Func<TElement, TKey> keySelector; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000BD")]
	internal IComparer<TKey> comparer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000BE")]
	internal bool descending; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000BF")]
	internal EnumerableSorter<TElement> next; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000C0")]
	internal TKey[] keys; //Field offset: 0x0

	[Address(RVA = "0xFD56CC", Offset = "0xFD56CC", Length = "0x44")]
	[Token(Token = "0x600017B")]
	internal EnumerableSorter`2(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending, EnumerableSorter<TElement> next) { }

	[Address(RVA = "0xFD5920", Offset = "0xFD5920", Length = "0x21C")]
	[Token(Token = "0x600017D")]
	internal virtual int CompareKeys(int index1, int index2) { }

	[Address(RVA = "0xFD5710", Offset = "0xFD5710", Length = "0x210")]
	[Token(Token = "0x600017C")]
	internal virtual void ComputeKeys(TElement[] elements, int count) { }

}

