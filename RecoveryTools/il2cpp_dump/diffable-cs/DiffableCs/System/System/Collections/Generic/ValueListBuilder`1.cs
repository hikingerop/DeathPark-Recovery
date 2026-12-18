namespace System.Collections.Generic;

[DefaultMember("Item")]
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x2000196")]
internal struct ValueListBuilder
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005ED")]
	private Span<T> _span; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005EE")]
	private T[] _arrayFromPool; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005EF")]
	private int _pos; //Field offset: 0x0

	[Token(Token = "0x17000200")]
	public T Item
	{
		[Address(RVA = "0x108949C", Offset = "0x108949C", Length = "0x7C")]
		[Token(Token = "0x6000A11")]
		 get { } //Length: 124
	}

	[Token(Token = "0x170001FF")]
	public int Length
	{
		[Address(RVA = "0x1089494", Offset = "0x1089494", Length = "0x8")]
		[Token(Token = "0x6000A10")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1089484", Offset = "0x1089484", Length = "0x10")]
	[Token(Token = "0x6000A0F")]
	public ValueListBuilder`1(Span<T> initialSpan) { }

	[Address(RVA = "0x1089518", Offset = "0x1089518", Length = "0x190")]
	[Token(Token = "0x6000A12")]
	public void Append(T item) { }

	[Address(RVA = "0x10896A8", Offset = "0x10896A8", Length = "0xC4")]
	[Token(Token = "0x6000A13")]
	public ReadOnlySpan<T> AsSpan() { }

	[Address(RVA = "0x108976C", Offset = "0x108976C", Length = "0x104")]
	[Token(Token = "0x6000A14")]
	public void Dispose() { }

	[Address(RVA = "0x108949C", Offset = "0x108949C", Length = "0x7C")]
	[Token(Token = "0x6000A11")]
	public T get_Item(int index) { }

	[Address(RVA = "0x1089494", Offset = "0x1089494", Length = "0x8")]
	[Token(Token = "0x6000A10")]
	public int get_Length() { }

	[Address(RVA = "0x1089870", Offset = "0x1089870", Length = "0x29C")]
	[Token(Token = "0x6000A15")]
	private void Grow() { }

	[Address(RVA = "0x1089B0C", Offset = "0x1089B0C", Length = "0xCC")]
	[Token(Token = "0x6000A16")]
	public T Pop() { }

}

