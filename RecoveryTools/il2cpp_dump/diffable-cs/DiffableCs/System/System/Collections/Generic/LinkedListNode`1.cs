namespace System.Collections.Generic;

[Token(Token = "0x200019D")]
public sealed class LinkedListNode
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005FD")]
	internal LinkedList<T> list; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005FE")]
	internal LinkedListNode<T> next; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005FF")]
	internal LinkedListNode<T> prev; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000600")]
	internal T item; //Field offset: 0x0

	[Token(Token = "0x17000209")]
	public LinkedListNode<T> Next
	{
		[Address(RVA = "0x100E748", Offset = "0x100E748", Length = "0xB4")]
		[Token(Token = "0x6000A42")]
		 get { } //Length: 180
	}

	[Token(Token = "0x1700020A")]
	public T Value
	{
		[Address(RVA = "0x100E7FC", Offset = "0x100E7FC", Length = "0x40")]
		[Token(Token = "0x6000A43")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x100E570", Offset = "0x100E570", Length = "0xD0")]
	[Token(Token = "0x6000A40")]
	public LinkedListNode`1(T value) { }

	[Address(RVA = "0x100E640", Offset = "0x100E640", Length = "0x108")]
	[Token(Token = "0x6000A41")]
	internal LinkedListNode`1(LinkedList<T> list, T value) { }

	[Address(RVA = "0x100E748", Offset = "0x100E748", Length = "0xB4")]
	[Token(Token = "0x6000A42")]
	public LinkedListNode<T> get_Next() { }

	[Address(RVA = "0x100E7FC", Offset = "0x100E7FC", Length = "0x40")]
	[Token(Token = "0x6000A43")]
	public T get_Value() { }

	[Address(RVA = "0x100E83C", Offset = "0x100E83C", Length = "0xA0")]
	[Token(Token = "0x6000A44")]
	internal void Invalidate() { }

}

