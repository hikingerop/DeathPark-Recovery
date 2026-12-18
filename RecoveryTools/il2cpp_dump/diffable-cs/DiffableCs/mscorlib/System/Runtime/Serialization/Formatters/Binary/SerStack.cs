namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x2000408")]
internal sealed class SerStack
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010B3")]
	internal Object[] objects; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40010B4")]
	internal string stackId; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40010B5")]
	internal int top; //Field offset: 0x20

	[Address(RVA = "0x11D5318", Offset = "0x11D5318", Length = "0x74")]
	[Token(Token = "0x6001F35")]
	internal SerStack(string stackId) { }

	[Address(RVA = "0x11D5438", Offset = "0x11D5438", Length = "0x88")]
	[Token(Token = "0x6001F38")]
	internal void IncreaseCapacity() { }

	[Address(RVA = "0x11D5594", Offset = "0x11D5594", Length = "0x10")]
	[Token(Token = "0x6001F3B")]
	internal bool IsEmpty() { }

	[Address(RVA = "0x11D5510", Offset = "0x11D5510", Length = "0x40")]
	[Token(Token = "0x6001F39")]
	internal object Peek() { }

	[Address(RVA = "0x11D5550", Offset = "0x11D5550", Length = "0x44")]
	[Token(Token = "0x6001F3A")]
	internal object PeekPeek() { }

	[Address(RVA = "0x11D54C0", Offset = "0x11D54C0", Length = "0x50")]
	[Token(Token = "0x6001F37")]
	internal object Pop() { }

	[Address(RVA = "0x11D538C", Offset = "0x11D538C", Length = "0xAC")]
	[Token(Token = "0x6001F36")]
	internal void Push(object obj) { }

}

