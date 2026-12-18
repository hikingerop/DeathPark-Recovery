namespace System.Data;

[Token(Token = "0x200006A")]
internal sealed class LookupNode : ExpressionNode
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400022E")]
	private readonly string _relationName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400022F")]
	private readonly string _columnName; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000230")]
	private DataColumn _column; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000231")]
	private DataRelation _relation; //Field offset: 0x30

	[Address(RVA = "0x1492C48", Offset = "0x1492C48", Length = "0x3C")]
	[Token(Token = "0x60005D8")]
	internal LookupNode(DataTable table, string columnName, string relationName) { }

	[Address(RVA = "0x1494870", Offset = "0x1494870", Length = "0x220")]
	[Token(Token = "0x60005D9")]
	internal virtual void Bind(DataTable table, List<DataColumn> list) { }

	[Address(RVA = "0x1494C08", Offset = "0x1494C08", Length = "0x10")]
	[Token(Token = "0x60005E1")]
	internal virtual bool DependsOn(DataColumn column) { }

	[Address(RVA = "0x1494A90", Offset = "0x1494A90", Length = "0x24")]
	[Token(Token = "0x60005DA")]
	internal virtual object Eval() { }

	[Address(RVA = "0x1494AB4", Offset = "0x1494AB4", Length = "0x104")]
	[Token(Token = "0x60005DB")]
	internal virtual object Eval(DataRow row, DataRowVersion version) { }

	[Address(RVA = "0x1494BB8", Offset = "0x1494BB8", Length = "0x30")]
	[Token(Token = "0x60005DC")]
	internal virtual object Eval(Int32[] recordNos) { }

	[Address(RVA = "0x1494BF8", Offset = "0x1494BF8", Length = "0x8")]
	[Token(Token = "0x60005DF")]
	internal virtual bool HasLocalAggregate() { }

	[Address(RVA = "0x1494C00", Offset = "0x1494C00", Length = "0x8")]
	[Token(Token = "0x60005E0")]
	internal virtual bool HasRemoteAggregate() { }

	[Address(RVA = "0x1494BE8", Offset = "0x1494BE8", Length = "0x8")]
	[Token(Token = "0x60005DD")]
	internal virtual bool IsConstant() { }

	[Address(RVA = "0x1494BF0", Offset = "0x1494BF0", Length = "0x8")]
	[Token(Token = "0x60005DE")]
	internal virtual bool IsTableConstant() { }

	[Address(RVA = "0x1494C18", Offset = "0x1494C18", Length = "0x4")]
	[Token(Token = "0x60005E2")]
	internal virtual ExpressionNode Optimize() { }

}

