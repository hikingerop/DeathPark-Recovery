namespace System.Data;

[Token(Token = "0x20000A0")]
internal sealed class NewDiffgramGen
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000334")]
	internal XmlDocument _doc; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000335")]
	internal DataSet _ds; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000336")]
	internal DataTable _dt; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000337")]
	internal XmlWriter _xmlw; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000338")]
	private bool _fBefore; //Field offset: 0x30
	[FieldOffset(Offset = "0x31")]
	[Token(Token = "0x4000339")]
	private bool _fErrors; //Field offset: 0x31
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400033A")]
	internal Hashtable _rowsOrder; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400033B")]
	private ArrayList _tables; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400033C")]
	private bool _writeHierarchy; //Field offset: 0x48

	[Address(RVA = "0x14CDDB8", Offset = "0x14CDDB8", Length = "0x110")]
	[Token(Token = "0x600080E")]
	internal NewDiffgramGen(DataSet ds) { }

	[Address(RVA = "0x14CE120", Offset = "0x14CE120", Length = "0xEC")]
	[Token(Token = "0x600080F")]
	internal NewDiffgramGen(DataTable dt, bool writeHierarchy) { }

	[Address(RVA = "0x14CE20C", Offset = "0x14CE20C", Length = "0x34C")]
	[Token(Token = "0x6000810")]
	private void CreateTableHierarchy(DataTable dt) { }

	[Address(RVA = "0x14CDEC8", Offset = "0x14CDEC8", Length = "0x258")]
	[Token(Token = "0x6000811")]
	private void DoAssignments(ArrayList tables) { }

	[Address(RVA = "0x14CE558", Offset = "0x14CE558", Length = "0xF4")]
	[Token(Token = "0x6000812")]
	private bool EmptyData() { }

	[Address(RVA = "0x14CF5C4", Offset = "0x14CF5C4", Length = "0x9AC")]
	[Token(Token = "0x6000818")]
	private void GenerateColumn(DataRow row, DataColumn col, DataRowVersion version) { }

	[Address(RVA = "0x14CF030", Offset = "0x14CF030", Length = "0x594")]
	[Token(Token = "0x6000817")]
	private void GenerateRow(DataRow row) { }

	[Address(RVA = "0x14CEA4C", Offset = "0x14CEA4C", Length = "0x7C")]
	[Token(Token = "0x6000815")]
	private void GenerateTable(DataTable table) { }

	[Address(RVA = "0x14CEAC8", Offset = "0x14CEAC8", Length = "0x568")]
	[Token(Token = "0x6000816")]
	private void GenerateTableErrors(DataTable table) { }

	[Address(RVA = "0x14CDD50", Offset = "0x14CDD50", Length = "0x68")]
	[Token(Token = "0x6000819")]
	internal static string QualifiedName(string prefix, string name) { }

	[Address(RVA = "0x14CE64C", Offset = "0x14CE64C", Length = "0x8")]
	[Token(Token = "0x6000813")]
	internal void Save(XmlWriter xmlw) { }

	[Address(RVA = "0x14CE654", Offset = "0x14CE654", Length = "0x3F8")]
	[Token(Token = "0x6000814")]
	internal void Save(XmlWriter xmlw, DataTable table) { }

}

