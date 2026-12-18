namespace System.Data;

[Token(Token = "0x2000091")]
internal sealed class XMLDiffLoader
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002D5")]
	private ArrayList _tables; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002D6")]
	private DataSet _dataSet; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002D7")]
	private DataTable _dataTable; //Field offset: 0x20

	[Address(RVA = "0x14A9C08", Offset = "0x14A9C08", Length = "0x8")]
	[Token(Token = "0x6000761")]
	public XMLDiffLoader() { }

	[Address(RVA = "0x14A7F34", Offset = "0x14A7F34", Length = "0x34C")]
	[Token(Token = "0x6000758")]
	private void CreateTablesHierarchy(DataTable dt) { }

	[Address(RVA = "0x14A9A3C", Offset = "0x14A9A3C", Length = "0x1CC")]
	[Token(Token = "0x600075E")]
	private DataTable GetTable(string tableName, string ns) { }

	[Address(RVA = "0x14A7714", Offset = "0x14A7714", Length = "0x1A4")]
	[Token(Token = "0x6000757")]
	internal void LoadDiffGram(DataSet ds, XmlReader dataTextReader) { }

	[Address(RVA = "0x14A8280", Offset = "0x14A8280", Length = "0x1F4")]
	[Token(Token = "0x6000759")]
	internal void LoadDiffGram(DataTable dt, XmlReader dataTextReader) { }

	[Address(RVA = "0x14A78B8", Offset = "0x14A78B8", Length = "0x2DC")]
	[Token(Token = "0x600075A")]
	internal void ProcessDiffs(DataSet ds, XmlReader ssync) { }

	[Address(RVA = "0x14A8474", Offset = "0x14A8474", Length = "0x2D0")]
	[Token(Token = "0x600075B")]
	internal void ProcessDiffs(ArrayList tableList, XmlReader ssync) { }

	[Address(RVA = "0x14A7B94", Offset = "0x14A7B94", Length = "0x3A0")]
	[Token(Token = "0x600075C")]
	internal void ProcessErrors(DataSet ds, XmlReader ssync) { }

	[Address(RVA = "0x14A8744", Offset = "0x14A8744", Length = "0x4B0")]
	[Token(Token = "0x600075D")]
	internal void ProcessErrors(ArrayList dt, XmlReader ssync) { }

	[Address(RVA = "0x14A8C54", Offset = "0x14A8C54", Length = "0xDE8")]
	[Token(Token = "0x600075F")]
	private int ReadOldRowData(DataSet ds, ref DataTable table, ref int pos, XmlReader row) { }

	[Address(RVA = "0x14A8BF4", Offset = "0x14A8BF4", Length = "0x60")]
	[Token(Token = "0x6000760")]
	internal void SkipWhitespaces(XmlReader reader) { }

}

