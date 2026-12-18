namespace System.Data;

[Token(Token = "0x200005C")]
internal sealed class ConstNode : ExpressionNode
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001E2")]
	internal readonly object _val; //Field offset: 0x18

	[Address(RVA = "0x1490100", Offset = "0x1490100", Length = "0x8")]
	[Token(Token = "0x6000549")]
	internal ConstNode(DataTable table, ValueType type, object constant) { }

	[Address(RVA = "0x148D5C8", Offset = "0x148D5C8", Length = "0x2EC")]
	[Token(Token = "0x600054A")]
	internal ConstNode(DataTable table, ValueType type, object constant, bool fParseQuotes) { }

	[Address(RVA = "0x1490A5C", Offset = "0x1490A5C", Length = "0x8")]
	[Token(Token = "0x600054B")]
	internal virtual void Bind(DataTable table, List<DataColumn> list) { }

	[Address(RVA = "0x1490A64", Offset = "0x1490A64", Length = "0x8")]
	[Token(Token = "0x600054C")]
	internal virtual object Eval() { }

	[Address(RVA = "0x1490A6C", Offset = "0x1490A6C", Length = "0xC")]
	[Token(Token = "0x600054D")]
	internal virtual object Eval(DataRow row, DataRowVersion version) { }

	[Address(RVA = "0x1490A78", Offset = "0x1490A78", Length = "0xC")]
	[Token(Token = "0x600054E")]
	internal virtual object Eval(Int32[] recordNos) { }

	[Address(RVA = "0x1490A94", Offset = "0x1490A94", Length = "0x8")]
	[Token(Token = "0x6000551")]
	internal virtual bool HasLocalAggregate() { }

	[Address(RVA = "0x1490A9C", Offset = "0x1490A9C", Length = "0x8")]
	[Token(Token = "0x6000552")]
	internal virtual bool HasRemoteAggregate() { }

	[Address(RVA = "0x1490A84", Offset = "0x1490A84", Length = "0x8")]
	[Token(Token = "0x600054F")]
	internal virtual bool IsConstant() { }

	[Address(RVA = "0x1490A8C", Offset = "0x1490A8C", Length = "0x8")]
	[Token(Token = "0x6000550")]
	internal virtual bool IsTableConstant() { }

	[Address(RVA = "0x1490AA4", Offset = "0x1490AA4", Length = "0x4")]
	[Token(Token = "0x6000553")]
	internal virtual ExpressionNode Optimize() { }

	[Address(RVA = "0x1490618", Offset = "0x1490618", Length = "0x444")]
	[Token(Token = "0x6000554")]
	private object SmallestDecimal(object constant) { }

	[Address(RVA = "0x1490108", Offset = "0x1490108", Length = "0x510")]
	[Token(Token = "0x6000555")]
	private object SmallestNumeric(object constant) { }

}

