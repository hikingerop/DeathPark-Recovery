namespace System.Data;

[IsReadOnly]
[Token(Token = "0x2000035")]
internal struct DataKey
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000112")]
	private readonly DataColumn[] _columns; //Field offset: 0x0

	[Token(Token = "0x1700008F")]
	internal DataColumn[] ColumnsReference
	{
		[Address(RVA = "0x1475CA0", Offset = "0x1475CA0", Length = "0x8")]
		[Token(Token = "0x60003BC")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000090")]
	internal bool HasValue
	{
		[Address(RVA = "0x1475CA8", Offset = "0x1475CA8", Length = "0x10")]
		[Token(Token = "0x60003BD")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x17000091")]
	internal DataTable Table
	{
		[Address(RVA = "0x1471DD8", Offset = "0x1471DD8", Length = "0x30")]
		[Token(Token = "0x60003BE")]
		internal get { } //Length: 48
	}

	[Address(RVA = "0x1475A18", Offset = "0x1475A18", Length = "0x1F0")]
	[Token(Token = "0x60003BB")]
	internal DataKey(DataColumn[] columns, bool copyColumns) { }

	[Address(RVA = "0x1475C08", Offset = "0x1475C08", Length = "0x98")]
	[Token(Token = "0x60003BF")]
	internal void CheckState() { }

	[Address(RVA = "0x1475CB8", Offset = "0x1475CB8", Length = "0x8")]
	[Token(Token = "0x60003C0")]
	internal bool ColumnsEqual(DataKey key) { }

	[Address(RVA = "0x1475CC0", Offset = "0x1475CC0", Length = "0xF0")]
	[Token(Token = "0x60003C1")]
	internal static bool ColumnsEqual(DataColumn[] column1, DataColumn[] column2) { }

	[Address(RVA = "0x1474510", Offset = "0x1474510", Length = "0x64")]
	[Token(Token = "0x60003C2")]
	internal bool ContainsColumn(DataColumn column) { }

	[Address(RVA = "0x1475E14", Offset = "0x1475E14", Length = "0x7C")]
	[Token(Token = "0x60003C4")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x1475E90", Offset = "0x1475E90", Length = "0xB8")]
	[Token(Token = "0x60003C5")]
	internal bool Equals(DataKey value) { }

	[Address(RVA = "0x1475CA0", Offset = "0x1475CA0", Length = "0x8")]
	[Token(Token = "0x60003BC")]
	internal DataColumn[] get_ColumnsReference() { }

	[Address(RVA = "0x1475CA8", Offset = "0x1475CA8", Length = "0x10")]
	[Token(Token = "0x60003BD")]
	internal bool get_HasValue() { }

	[Address(RVA = "0x1471DD8", Offset = "0x1471DD8", Length = "0x30")]
	[Token(Token = "0x60003BE")]
	internal DataTable get_Table() { }

	[Address(RVA = "0x1475F48", Offset = "0x1475F48", Length = "0xAC")]
	[Token(Token = "0x60003C6")]
	internal String[] GetColumnNames() { }

	[Address(RVA = "0x1475DB0", Offset = "0x1475DB0", Length = "0x64")]
	[Token(Token = "0x60003C3")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1475FF4", Offset = "0x1475FF4", Length = "0xD0")]
	[Token(Token = "0x60003C7")]
	internal IndexField[] GetIndexDesc() { }

	[Address(RVA = "0x14760C4", Offset = "0x14760C4", Length = "0x100")]
	[Token(Token = "0x60003C8")]
	internal Object[] GetKeyValues(int record) { }

	[Address(RVA = "0x14761C4", Offset = "0x14761C4", Length = "0x8")]
	[Token(Token = "0x60003C9")]
	internal Index GetSortIndex() { }

	[Address(RVA = "0x14761CC", Offset = "0x14761CC", Length = "0x58")]
	[Token(Token = "0x60003CA")]
	internal Index GetSortIndex(DataViewRowState recordStates) { }

	[Address(RVA = "0x1476224", Offset = "0x1476224", Length = "0x84")]
	[Token(Token = "0x60003CB")]
	internal bool RecordsEqual(int record1, int record2) { }

	[Address(RVA = "0x14762A8", Offset = "0x14762A8", Length = "0xD8")]
	[Token(Token = "0x60003CC")]
	internal DataColumn[] ToArray() { }

}

