namespace System.Data;

[Token(Token = "0x200006E")]
internal sealed class ZeroOpNode : ExpressionNode
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000239")]
	internal readonly int _op; //Field offset: 0x18

	[Address(RVA = "0x1496030", Offset = "0x1496030", Length = "0x2C")]
	[Token(Token = "0x6000603")]
	internal ZeroOpNode(int op) { }

	[Address(RVA = "0x149605C", Offset = "0x149605C", Length = "0x4")]
	[Token(Token = "0x6000604")]
	internal virtual void Bind(DataTable table, List<DataColumn> list) { }

	[Address(RVA = "0x1496060", Offset = "0x1496060", Length = "0xAC")]
	[Token(Token = "0x6000605")]
	internal virtual object Eval() { }

	[Address(RVA = "0x149610C", Offset = "0x149610C", Length = "0xC")]
	[Token(Token = "0x6000606")]
	internal virtual object Eval(DataRow row, DataRowVersion version) { }

	[Address(RVA = "0x1496118", Offset = "0x1496118", Length = "0xC")]
	[Token(Token = "0x6000607")]
	internal virtual object Eval(Int32[] recordNos) { }

	[Address(RVA = "0x1496134", Offset = "0x1496134", Length = "0x8")]
	[Token(Token = "0x600060A")]
	internal virtual bool HasLocalAggregate() { }

	[Address(RVA = "0x149613C", Offset = "0x149613C", Length = "0x8")]
	[Token(Token = "0x600060B")]
	internal virtual bool HasRemoteAggregate() { }

	[Address(RVA = "0x1496124", Offset = "0x1496124", Length = "0x8")]
	[Token(Token = "0x6000608")]
	internal virtual bool IsConstant() { }

	[Address(RVA = "0x149612C", Offset = "0x149612C", Length = "0x8")]
	[Token(Token = "0x6000609")]
	internal virtual bool IsTableConstant() { }

	[Address(RVA = "0x1496144", Offset = "0x1496144", Length = "0x4")]
	[Token(Token = "0x600060C")]
	internal virtual ExpressionNode Optimize() { }

}

