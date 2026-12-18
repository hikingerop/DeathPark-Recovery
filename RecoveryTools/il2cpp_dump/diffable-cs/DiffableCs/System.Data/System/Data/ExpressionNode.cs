namespace System.Data;

[Token(Token = "0x200005E")]
internal abstract class ExpressionNode
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001EB")]
	private DataTable _table; //Field offset: 0x10

	[Token(Token = "0x170000E1")]
	internal IFormatProvider FormatProvider
	{
		[Address(RVA = "0x148E9D4", Offset = "0x148E9D4", Length = "0x6C")]
		[Token(Token = "0x6000566")]
		internal get { } //Length: 108
	}

	[Token(Token = "0x170000E2")]
	internal override bool IsSqlColumn
	{
		[Address(RVA = "0x1492194", Offset = "0x1492194", Length = "0x8")]
		[Token(Token = "0x6000567")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000E3")]
	protected DataTable table
	{
		[Address(RVA = "0x149219C", Offset = "0x149219C", Length = "0x8")]
		[Token(Token = "0x6000568")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1486FAC", Offset = "0x1486FAC", Length = "0x28")]
	[Token(Token = "0x6000565")]
	protected ExpressionNode(DataTable table) { }

	[Token(Token = "0x600056A")]
	internal abstract void Bind(DataTable table, List<DataColumn> list) { }

	[Address(RVA = "0x14921A4", Offset = "0x14921A4", Length = "0x8")]
	[Token(Token = "0x6000569")]
	protected void BindTable(DataTable table) { }

	[Address(RVA = "0x14921AC", Offset = "0x14921AC", Length = "0x8")]
	[Token(Token = "0x6000573")]
	internal override bool DependsOn(DataColumn column) { }

	[Token(Token = "0x600056B")]
	internal abstract object Eval() { }

	[Token(Token = "0x600056C")]
	internal abstract object Eval(DataRow row, DataRowVersion version) { }

	[Token(Token = "0x600056D")]
	internal abstract object Eval(Int32[] recordNos) { }

	[Address(RVA = "0x148E9D4", Offset = "0x148E9D4", Length = "0x6C")]
	[Token(Token = "0x6000566")]
	internal IFormatProvider get_FormatProvider() { }

	[Address(RVA = "0x1492194", Offset = "0x1492194", Length = "0x8")]
	[Token(Token = "0x6000567")]
	internal override bool get_IsSqlColumn() { }

	[Address(RVA = "0x149219C", Offset = "0x149219C", Length = "0x8")]
	[Token(Token = "0x6000568")]
	protected DataTable get_table() { }

	[Token(Token = "0x6000570")]
	internal abstract bool HasLocalAggregate() { }

	[Token(Token = "0x6000571")]
	internal abstract bool HasRemoteAggregate() { }

	[Token(Token = "0x600056E")]
	internal abstract bool IsConstant() { }

	[Address(RVA = "0x14921B4", Offset = "0x14921B4", Length = "0x10")]
	[Token(Token = "0x600057C")]
	internal static bool IsFloat(StorageType type) { }

	[Address(RVA = "0x14921C4", Offset = "0x14921C4", Length = "0x1C")]
	[Token(Token = "0x600057D")]
	internal static bool IsFloatSql(StorageType type) { }

	[Address(RVA = "0x148F780", Offset = "0x148F780", Length = "0x10")]
	[Token(Token = "0x6000574")]
	internal static bool IsInteger(StorageType type) { }

	[Address(RVA = "0x148F414", Offset = "0x148F414", Length = "0x20")]
	[Token(Token = "0x6000575")]
	internal static bool IsIntegerSql(StorageType type) { }

	[Address(RVA = "0x148F770", Offset = "0x148F770", Length = "0x10")]
	[Token(Token = "0x600057A")]
	internal static bool IsNumeric(StorageType type) { }

	[Address(RVA = "0x148F88C", Offset = "0x148F88C", Length = "0x20")]
	[Token(Token = "0x600057B")]
	internal static bool IsNumericSql(StorageType type) { }

	[Address(RVA = "0x148F624", Offset = "0x148F624", Length = "0x30")]
	[Token(Token = "0x6000576")]
	internal static bool IsSigned(StorageType type) { }

	[Address(RVA = "0x148F6E8", Offset = "0x148F6E8", Length = "0x1C")]
	[Token(Token = "0x6000577")]
	internal static bool IsSignedSql(StorageType type) { }

	[Token(Token = "0x600056F")]
	internal abstract bool IsTableConstant() { }

	[Address(RVA = "0x148F654", Offset = "0x148F654", Length = "0x10")]
	[Token(Token = "0x6000578")]
	internal static bool IsUnsigned(StorageType type) { }

	[Address(RVA = "0x148F704", Offset = "0x148F704", Length = "0x20")]
	[Token(Token = "0x6000579")]
	internal static bool IsUnsignedSql(StorageType type) { }

	[Token(Token = "0x6000572")]
	internal abstract ExpressionNode Optimize() { }

}

