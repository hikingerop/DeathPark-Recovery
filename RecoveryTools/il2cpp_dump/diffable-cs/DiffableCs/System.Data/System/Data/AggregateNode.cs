namespace System.Data;

[Token(Token = "0x2000058")]
internal sealed class AggregateNode : ExpressionNode
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001B2")]
	private readonly AggregateType _type; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40001B3")]
	private readonly Aggregate _aggregate; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001B4")]
	private readonly bool _local; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001B5")]
	private readonly string _relationName; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001B6")]
	private readonly string _columnName; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001B7")]
	private DataTable _childTable; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001B8")]
	private DataColumn _column; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40001B9")]
	private DataRelation _relation; //Field offset: 0x48

	[Address(RVA = "0x1486EC8", Offset = "0x1486EC8", Length = "0xC")]
	[Token(Token = "0x6000522")]
	internal AggregateNode(DataTable table, FunctionId aggregateType, string columnName) { }

	[Address(RVA = "0x1486ED4", Offset = "0x1486ED4", Length = "0xD8")]
	[Token(Token = "0x6000523")]
	internal AggregateNode(DataTable table, FunctionId aggregateType, string columnName, bool local, string relationName) { }

	[Address(RVA = "0x1487024", Offset = "0x1487024", Length = "0x234")]
	[Token(Token = "0x6000524")]
	internal virtual void Bind(DataTable table, List<DataColumn> list) { }

	[Address(RVA = "0x1487358", Offset = "0x1487358", Length = "0x16C")]
	[Token(Token = "0x6000525")]
	internal static void Bind(DataRelation relation, List<DataColumn> list) { }

	[Address(RVA = "0x14878B4", Offset = "0x14878B4", Length = "0x7C")]
	[Token(Token = "0x600052D")]
	internal virtual bool DependsOn(DataColumn column) { }

	[Address(RVA = "0x14874C4", Offset = "0x14874C4", Length = "0x14")]
	[Token(Token = "0x6000526")]
	internal virtual object Eval() { }

	[Address(RVA = "0x14874D8", Offset = "0x14874D8", Length = "0x2B0")]
	[Token(Token = "0x6000527")]
	internal virtual object Eval(DataRow row, DataRowVersion version) { }

	[Address(RVA = "0x14877C8", Offset = "0x14877C8", Length = "0x74")]
	[Token(Token = "0x6000528")]
	internal virtual object Eval(Int32[] records) { }

	[Address(RVA = "0x148789C", Offset = "0x148789C", Length = "0x8")]
	[Token(Token = "0x600052B")]
	internal virtual bool HasLocalAggregate() { }

	[Address(RVA = "0x14878A4", Offset = "0x14878A4", Length = "0x10")]
	[Token(Token = "0x600052C")]
	internal virtual bool HasRemoteAggregate() { }

	[Address(RVA = "0x148788C", Offset = "0x148788C", Length = "0x8")]
	[Token(Token = "0x6000529")]
	internal virtual bool IsConstant() { }

	[Address(RVA = "0x1487894", Offset = "0x1487894", Length = "0x8")]
	[Token(Token = "0x600052A")]
	internal virtual bool IsTableConstant() { }

	[Address(RVA = "0x148794C", Offset = "0x148794C", Length = "0x4")]
	[Token(Token = "0x600052E")]
	internal virtual ExpressionNode Optimize() { }

}

