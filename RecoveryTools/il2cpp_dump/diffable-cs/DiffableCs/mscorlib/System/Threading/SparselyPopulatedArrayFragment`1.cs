namespace System.Threading;

[DefaultMember("Item")]
[Token(Token = "0x20001E7")]
internal class SparselyPopulatedArrayFragment
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000920")]
	internal readonly T[] _elements; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000921")]
	internal int _freeCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000922")]
	internal SparselyPopulatedArrayFragment<T> _next; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000923")]
	internal SparselyPopulatedArrayFragment<T> _prev; //Field offset: 0x0

	[Token(Token = "0x17000199")]
	internal T Item
	{
		[Address(RVA = "0x105BA78", Offset = "0x105BA78", Length = "0x38")]
		[Token(Token = "0x600115C")]
		internal get { } //Length: 56
	}

	[Token(Token = "0x1700019A")]
	internal int Length
	{
		[Address(RVA = "0x105BAB0", Offset = "0x105BAB0", Length = "0x18")]
		[Token(Token = "0x600115D")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x1700019B")]
	internal SparselyPopulatedArrayFragment<T> Prev
	{
		[Address(RVA = "0x105BAC8", Offset = "0x105BAC8", Length = "0x18")]
		[Token(Token = "0x600115E")]
		internal get { } //Length: 24
	}

	[Address(RVA = "0x105B9F8", Offset = "0x105B9F8", Length = "0x14")]
	[Token(Token = "0x600115A")]
	internal SparselyPopulatedArrayFragment`1(int size) { }

	[Address(RVA = "0x105BA0C", Offset = "0x105BA0C", Length = "0x6C")]
	[Token(Token = "0x600115B")]
	internal SparselyPopulatedArrayFragment`1(int size, SparselyPopulatedArrayFragment<T> prev) { }

	[Address(RVA = "0x105BA78", Offset = "0x105BA78", Length = "0x38")]
	[Token(Token = "0x600115C")]
	internal T get_Item(int index) { }

	[Address(RVA = "0x105BAB0", Offset = "0x105BAB0", Length = "0x18")]
	[Token(Token = "0x600115D")]
	internal int get_Length() { }

	[Address(RVA = "0x105BAC8", Offset = "0x105BAC8", Length = "0x18")]
	[Token(Token = "0x600115E")]
	internal SparselyPopulatedArrayFragment<T> get_Prev() { }

	[Address(RVA = "0x105BAE0", Offset = "0x105BAE0", Length = "0x64")]
	[Token(Token = "0x600115F")]
	internal T SafeAtomicRemove(int index, T expectedElement) { }

}

