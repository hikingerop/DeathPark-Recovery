namespace System.Xml.Schema;

[Token(Token = "0x200015F")]
internal struct Position
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000758")]
	public int symbol; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000759")]
	public object particle; //Field offset: 0x8

	[Address(RVA = "0x1692EB4", Offset = "0x1692EB4", Length = "0xC")]
	[Token(Token = "0x6000EF2")]
	public Position(int symbol, object particle) { }

}

