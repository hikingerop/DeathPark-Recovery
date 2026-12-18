namespace System;

[Token(Token = "0x20001AB")]
internal class PointerSpec : ModifierSpec
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000866")]
	private int pointer_level; //Field offset: 0x10

	[Address(RVA = "0x12ED2B4", Offset = "0x12ED2B4", Length = "0x8")]
	[Token(Token = "0x6000FF0")]
	internal PointerSpec(int pointer_level) { }

	[Address(RVA = "0x12ED310", Offset = "0x12ED310", Length = "0x20")]
	[Token(Token = "0x6000FF2")]
	public override StringBuilder Append(StringBuilder sb) { }

	[Address(RVA = "0x12ED2BC", Offset = "0x12ED2BC", Length = "0x54")]
	[Token(Token = "0x6000FF1")]
	public override Type Resolve(Type type) { }

	[Address(RVA = "0x12ED330", Offset = "0x12ED330", Length = "0x70")]
	[Token(Token = "0x6000FF3")]
	public virtual string ToString() { }

}

