namespace System.Collections.Generic;

[Token(Token = "0x20005D7")]
internal struct LargeArrayBuilder
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017E5")]
	private readonly int _maxCapacity; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017E6")]
	private T[] _first; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017E7")]
	private ArrayBuilder<T[]> _buffers; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017E8")]
	private T[] _current; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017E9")]
	private int _index; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017EA")]
	private int _count; //Field offset: 0x0

	[Address(RVA = "0x100BF5C", Offset = "0x100BF5C", Length = "0x3C")]
	[Token(Token = "0x6002C10")]
	public LargeArrayBuilder`1(bool initialize) { }

	[Address(RVA = "0x100BF98", Offset = "0x100BF98", Length = "0xA4")]
	[Token(Token = "0x6002C11")]
	public LargeArrayBuilder`1(int maxCapacity) { }

	[Address(RVA = "0x100C03C", Offset = "0x100C03C", Length = "0x500")]
	[Token(Token = "0x6002C12")]
	public void AddRange(IEnumerable<T> items) { }

	[Address(RVA = "0x100C53C", Offset = "0x100C53C", Length = "0x15C")]
	[Token(Token = "0x6002C13")]
	private void AddWithBufferAllocation(T item, ref T[] destination, ref int index) { }

	[Address(RVA = "0x100C91C", Offset = "0x100C91C", Length = "0x19C")]
	[Token(Token = "0x6002C18")]
	private void AllocateBuffer() { }

	[Address(RVA = "0x100C698", Offset = "0x100C698", Length = "0xFC")]
	[Token(Token = "0x6002C14")]
	public void CopyTo(T[] array, int arrayIndex, int count) { }

	[Address(RVA = "0x100C794", Offset = "0x100C794", Length = "0x90")]
	[Token(Token = "0x6002C15")]
	public T[] GetBuffer(int index) { }

	[Address(RVA = "0x100C824", Offset = "0x100C824", Length = "0xD0")]
	[Token(Token = "0x6002C16")]
	public T[] ToArray() { }

	[Address(RVA = "0x100C8F4", Offset = "0x100C8F4", Length = "0x28")]
	[Token(Token = "0x6002C17")]
	public bool TryMove(out T[] array) { }

}

