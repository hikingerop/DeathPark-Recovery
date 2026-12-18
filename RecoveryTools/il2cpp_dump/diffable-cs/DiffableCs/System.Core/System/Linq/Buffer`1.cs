namespace System.Linq;

[Token(Token = "0x200003F")]
internal struct Buffer
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000C1")]
	internal TElement[] items; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000C2")]
	internal int count; //Field offset: 0x0

	[Address(RVA = "0xFA065C", Offset = "0xFA065C", Length = "0x764")]
	[Token(Token = "0x600017E")]
	internal Buffer`1(IEnumerable<TElement> source) { }

	[Address(RVA = "0xFA0DC0", Offset = "0xFA0DC0", Length = "0xD0")]
	[Token(Token = "0x600017F")]
	internal TElement[] ToArray() { }

}

