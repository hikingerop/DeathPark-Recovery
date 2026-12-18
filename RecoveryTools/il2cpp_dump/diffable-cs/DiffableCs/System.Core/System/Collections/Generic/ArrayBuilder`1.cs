namespace System.Collections.Generic;

[DefaultMember("Item")]
[Token(Token = "0x2000284")]
internal struct ArrayBuilder
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400048A")]
	private T[] _array; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400048B")]
	private int _count; //Field offset: 0x0

	[Address(RVA = "0xF85C04", Offset = "0xF85C04", Length = "0x60")]
	[Token(Token = "0x6000CB4")]
	public ArrayBuilder`1(int capacity) { }

	[Address(RVA = "0xF85C64", Offset = "0xF85C64", Length = "0x108")]
	[Token(Token = "0x6000CB5")]
	public T[] ToArray() { }

	[Address(RVA = "0xF85D6C", Offset = "0xF85D6C", Length = "0x10C")]
	[Token(Token = "0x6000CB6")]
	public void UncheckedAdd(T item) { }

}

