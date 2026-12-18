namespace System.Threading;

[Token(Token = "0x20001E5")]
internal class SparselyPopulatedArray
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400091C")]
	private readonly SparselyPopulatedArrayFragment<T> _head; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400091D")]
	private SparselyPopulatedArrayFragment<T> _tail; //Field offset: 0x0

	[Token(Token = "0x17000196")]
	internal SparselyPopulatedArrayFragment<T> Tail
	{
		[Address(RVA = "0x105BBBC", Offset = "0x105BBBC", Length = "0x18")]
		[Token(Token = "0x6001155")]
		internal get { } //Length: 24
	}

	[Address(RVA = "0x105BB44", Offset = "0x105BB44", Length = "0x78")]
	[Token(Token = "0x6001154")]
	internal SparselyPopulatedArray`1(int initialSize) { }

	[Address(RVA = "0x105BBD4", Offset = "0x105BBD4", Length = "0x210")]
	[Token(Token = "0x6001156")]
	internal SparselyPopulatedArrayAddInfo<T> Add(T element) { }

	[Address(RVA = "0x105BBBC", Offset = "0x105BBBC", Length = "0x18")]
	[Token(Token = "0x6001155")]
	internal SparselyPopulatedArrayFragment<T> get_Tail() { }

}

