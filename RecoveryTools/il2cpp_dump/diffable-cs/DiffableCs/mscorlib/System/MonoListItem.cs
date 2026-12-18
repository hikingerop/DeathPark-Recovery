namespace System;

[Token(Token = "0x2000191")]
internal sealed class MonoListItem
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400066A")]
	private MonoListItem next; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400066B")]
	private object data; //Field offset: 0x18

	[Address(RVA = "0x12E5068", Offset = "0x12E5068", Length = "0x4")]
	[Token(Token = "0x6000F47")]
	public MonoListItem() { }

}

