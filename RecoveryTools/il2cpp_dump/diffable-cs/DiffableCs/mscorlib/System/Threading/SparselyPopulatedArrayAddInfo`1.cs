namespace System.Threading;

[Token(Token = "0x20001E6")]
internal struct SparselyPopulatedArrayAddInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400091E")]
	private SparselyPopulatedArrayFragment<T> _source; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400091F")]
	private int _index; //Field offset: 0x0

	[Token(Token = "0x17000198")]
	internal int Index
	{
		[Address(RVA = "0x105B9F0", Offset = "0x105B9F0", Length = "0x8")]
		[Token(Token = "0x6001159")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000197")]
	internal SparselyPopulatedArrayFragment<T> Source
	{
		[Address(RVA = "0x105B9E8", Offset = "0x105B9E8", Length = "0x8")]
		[Token(Token = "0x6001158")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x105B9DC", Offset = "0x105B9DC", Length = "0xC")]
	[Token(Token = "0x6001157")]
	internal SparselyPopulatedArrayAddInfo`1(SparselyPopulatedArrayFragment<T> source, int index) { }

	[Address(RVA = "0x105B9F0", Offset = "0x105B9F0", Length = "0x8")]
	[Token(Token = "0x6001159")]
	internal int get_Index() { }

	[Address(RVA = "0x105B9E8", Offset = "0x105B9E8", Length = "0x8")]
	[Token(Token = "0x6001158")]
	internal SparselyPopulatedArrayFragment<T> get_Source() { }

}

