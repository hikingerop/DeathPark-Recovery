namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000531")]
internal class BasicNode : LinkedPoolItem<BasicNode`1<T>>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400117E")]
	public BasicNode<T> next; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400117F")]
	public T data; //Field offset: 0x0

	[Address(RVA = "0xF9FB14", Offset = "0xF9FB14", Length = "0x10")]
	[Token(Token = "0x6002518")]
	public BasicNode`1() { }

	[Address(RVA = "0xF9FA60", Offset = "0xF9FA60", Length = "0xB4")]
	[Token(Token = "0x6002517")]
	public void InsertFirst(ref BasicNode<T>& first) { }

}

