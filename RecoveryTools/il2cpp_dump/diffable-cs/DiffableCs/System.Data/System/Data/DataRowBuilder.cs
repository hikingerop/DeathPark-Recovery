namespace System.Data;

[Token(Token = "0x200003C")]
public sealed class DataRowBuilder
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000144")]
	internal readonly DataTable _table; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000145")]
	internal int _record; //Field offset: 0x18

	[Address(RVA = "0x147F500", Offset = "0x147F500", Length = "0x30")]
	[Token(Token = "0x600046F")]
	internal DataRowBuilder(DataTable table, int record) { }

}

