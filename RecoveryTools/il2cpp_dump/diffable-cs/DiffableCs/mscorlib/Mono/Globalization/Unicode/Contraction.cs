namespace Mono.Globalization.Unicode;

[Token(Token = "0x2000033")]
internal class Contraction
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000DD")]
	public int Index; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000DE")]
	public readonly Char[] Source; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000DF")]
	public readonly string Replacement; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000E0")]
	public readonly Byte[] SortKey; //Field offset: 0x28

	[Address(RVA = "0x112A8D8", Offset = "0x112A8D8", Length = "0x44")]
	[Token(Token = "0x600009E")]
	public Contraction(int index, Char[] source, string replacement, Byte[] sortkey) { }

}

