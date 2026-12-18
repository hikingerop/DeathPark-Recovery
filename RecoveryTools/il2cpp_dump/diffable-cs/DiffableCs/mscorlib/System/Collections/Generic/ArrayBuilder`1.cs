namespace System.Collections.Generic;

[DefaultMember("Item")]
[Token(Token = "0x20005D5")]
internal struct ArrayBuilder
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017E3")]
	private T[] _array; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017E4")]
	private int _count; //Field offset: 0x0

	[Token(Token = "0x17000716")]
	public int Capacity
	{
		[Address(RVA = "0xF85E78", Offset = "0xF85E78", Length = "0x18")]
		[Token(Token = "0x6002C09")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000717")]
	public int Count
	{
		[Address(RVA = "0xF85E90", Offset = "0xF85E90", Length = "0x8")]
		[Token(Token = "0x6002C0A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000718")]
	public T Item
	{
		[Address(RVA = "0xF85E98", Offset = "0xF85E98", Length = "0x80")]
		[Token(Token = "0x6002C0B")]
		 get { } //Length: 128
	}

	[Address(RVA = "0xF85F18", Offset = "0xF85F18", Length = "0x1D0")]
	[Token(Token = "0x6002C0C")]
	public void Add(T item) { }

	[Address(RVA = "0xF861F4", Offset = "0xF861F4", Length = "0x140")]
	[Token(Token = "0x6002C0E")]
	private void EnsureCapacity(int minimum) { }

	[Address(RVA = "0xF85E78", Offset = "0xF85E78", Length = "0x18")]
	[Token(Token = "0x6002C09")]
	public int get_Capacity() { }

	[Address(RVA = "0xF85E90", Offset = "0xF85E90", Length = "0x8")]
	[Token(Token = "0x6002C0A")]
	public int get_Count() { }

	[Address(RVA = "0xF85E98", Offset = "0xF85E98", Length = "0x80")]
	[Token(Token = "0x6002C0B")]
	public T get_Item(int index) { }

	[Address(RVA = "0xF860E8", Offset = "0xF860E8", Length = "0x10C")]
	[Token(Token = "0x6002C0D")]
	public void UncheckedAdd(T item) { }

}

