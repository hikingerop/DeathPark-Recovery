namespace System.Data;

[Token(Token = "0x2000073")]
internal sealed class Merger
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400024A")]
	private DataSet _dataSet; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400024B")]
	private DataTable _dataTable; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400024C")]
	private bool _preserveChanges; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400024D")]
	private MissingSchemaAction _missingSchemaAction; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400024E")]
	private bool _isStandAlonetable; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x400024F")]
	private bool _IgnoreNSforTableLookup; //Field offset: 0x29

	[Address(RVA = "0x1499334", Offset = "0x1499334", Length = "0x48")]
	[Token(Token = "0x600063A")]
	internal Merger(DataSet dataSet, bool preserveChanges, MissingSchemaAction missingSchemaAction) { }

	[Address(RVA = "0x149937C", Offset = "0x149937C", Length = "0x50")]
	[Token(Token = "0x600063B")]
	internal Merger(DataTable dataTable, bool preserveChanges, MissingSchemaAction missingSchemaAction) { }

	[Address(RVA = "0x149B574", Offset = "0x149B574", Length = "0x148")]
	[Token(Token = "0x6000645")]
	private DataKey GetSrcKey(DataTable src, DataTable dst) { }

	[Address(RVA = "0x149A3B8", Offset = "0x149A3B8", Length = "0x70")]
	[Token(Token = "0x6000641")]
	private void MergeConstraints(DataSet source) { }

	[Address(RVA = "0x149BDC0", Offset = "0x149BDC0", Length = "0x2AC")]
	[Token(Token = "0x6000642")]
	private void MergeConstraints(DataTable table) { }

	[Address(RVA = "0x14993CC", Offset = "0x14993CC", Length = "0xF38")]
	[Token(Token = "0x600063C")]
	internal void MergeDataSet(DataSet source) { }

	[Address(RVA = "0x149AC4C", Offset = "0x149AC4C", Length = "0x254")]
	[Token(Token = "0x6000644")]
	private void MergeExtendedProperties(PropertyCollection src, PropertyCollection dst) { }

	[Address(RVA = "0x149A428", Offset = "0x149A428", Length = "0x824")]
	[Token(Token = "0x6000643")]
	private void MergeRelation(DataRelation relation) { }

	[Address(RVA = "0x149B6BC", Offset = "0x149B6BC", Length = "0x704")]
	[Token(Token = "0x600063F")]
	private DataTable MergeSchema(DataTable table) { }

	[Address(RVA = "0x149AEA0", Offset = "0x149AEA0", Length = "0x230")]
	[Token(Token = "0x600063D")]
	internal void MergeTable(DataTable src) { }

	[Address(RVA = "0x149B0D0", Offset = "0x149B0D0", Length = "0x4A4")]
	[Token(Token = "0x600063E")]
	private void MergeTable(DataTable src, DataTable dst) { }

	[Address(RVA = "0x149A304", Offset = "0x149A304", Length = "0xB4")]
	[Token(Token = "0x6000640")]
	private void MergeTableData(DataTable src) { }

}

