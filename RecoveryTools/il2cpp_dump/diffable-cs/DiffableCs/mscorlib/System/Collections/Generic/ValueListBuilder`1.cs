namespace System.Collections.Generic;

[DefaultMember("Item")]
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x20005D4")]
internal struct ValueListBuilder
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017E0")]
	private Span<T> _span; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017E1")]
	private T[] _arrayFromPool; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017E2")]
	private int _pos; //Field offset: 0x0

	[Token(Token = "0x17000715")]
	public int Length
	{
		[Address(RVA = "0x1089BE8", Offset = "0x1089BE8", Length = "0x8")]
		[Token(Token = "0x6002C04")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1089BD8", Offset = "0x1089BD8", Length = "0x10")]
	[Token(Token = "0x6002C03")]
	public ValueListBuilder`1(Span<T> initialSpan) { }

	[Address(RVA = "0x1089BF0", Offset = "0x1089BF0", Length = "0x190")]
	[Token(Token = "0x6002C05")]
	public void Append(T item) { }

	[Address(RVA = "0x1089D80", Offset = "0x1089D80", Length = "0xC4")]
	[Token(Token = "0x6002C06")]
	public ReadOnlySpan<T> AsSpan() { }

	[Address(RVA = "0x1089E44", Offset = "0x1089E44", Length = "0x104")]
	[Token(Token = "0x6002C07")]
	public void Dispose() { }

	[Address(RVA = "0x1089BE8", Offset = "0x1089BE8", Length = "0x8")]
	[Token(Token = "0x6002C04")]
	public int get_Length() { }

	[Address(RVA = "0x1089F48", Offset = "0x1089F48", Length = "0x29C")]
	[Token(Token = "0x6002C08")]
	private void Grow() { }

}

