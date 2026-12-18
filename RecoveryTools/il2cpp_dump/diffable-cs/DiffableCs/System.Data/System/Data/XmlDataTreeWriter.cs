namespace System.Data;

[Token(Token = "0x20000A1")]
internal sealed class XmlDataTreeWriter
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400033D")]
	private XmlWriter _xmlw; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400033E")]
	private DataSet _ds; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400033F")]
	private DataTable _dt; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000340")]
	private ArrayList _dTables; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000341")]
	private DataTable[] _topLevelTables; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000342")]
	private bool _fFromTable; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x4000343")]
	private bool _isDiffgram; //Field offset: 0x39
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000344")]
	private Hashtable _rowsOrder; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000345")]
	private bool _writeHierarchy; //Field offset: 0x48

	[Address(RVA = "0x14CFF70", Offset = "0x14CFF70", Length = "0x310")]
	[Token(Token = "0x600081A")]
	internal XmlDataTreeWriter(DataSet ds) { }

	[Address(RVA = "0x14D0280", Offset = "0x14D0280", Length = "0x150")]
	[Token(Token = "0x600081B")]
	internal XmlDataTreeWriter(DataTable dt, bool writeHierarchy) { }

	[Address(RVA = "0x14D03D0", Offset = "0x14D03D0", Length = "0x34C")]
	[Token(Token = "0x600081D")]
	private void CreateTablesHierarchy(DataTable dt) { }

	[Address(RVA = "0x14D071C", Offset = "0x14D071C", Length = "0x2F0")]
	[Token(Token = "0x600081C")]
	private DataTable[] CreateToplevelTables() { }

	[Address(RVA = "0x14D31BC", Offset = "0x14D31BC", Length = "0x314")]
	[Token(Token = "0x6000821")]
	private ArrayList GetNestedChildRelations(DataRow row) { }

	[Address(RVA = "0x14D34D0", Offset = "0x14D34D0", Length = "0x94")]
	[Token(Token = "0x6000823")]
	internal static bool PreserveSpace(object value) { }

	[Address(RVA = "0x14D0A0C", Offset = "0x14D0A0C", Length = "0xC8")]
	[Token(Token = "0x600081E")]
	internal static bool RowHasErrors(DataRow row) { }

	[Address(RVA = "0x14D2960", Offset = "0x14D2960", Length = "0x85C")]
	[Token(Token = "0x6000820")]
	internal void Save(XmlWriter xw, bool writeSchema) { }

	[Address(RVA = "0x14D0AD4", Offset = "0x14D0AD4", Length = "0x66C")]
	[Token(Token = "0x600081F")]
	internal void SaveDiffgramData(XmlWriter xw, Hashtable rowsOrder) { }

	[Address(RVA = "0x14D119C", Offset = "0x14D119C", Length = "0x17C4")]
	[Token(Token = "0x6000822")]
	internal void XmlDataRowWriter(DataRow row, string encodedTableName) { }

}

