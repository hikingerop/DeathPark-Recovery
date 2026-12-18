namespace System.Data;

[Token(Token = "0x200006D")]
internal sealed class UnaryNode : ExpressionNode
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000237")]
	internal readonly int _op; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000238")]
	internal ExpressionNode _right; //Field offset: 0x20

	[Address(RVA = "0x1493148", Offset = "0x1493148", Length = "0x40")]
	[Token(Token = "0x60005F7")]
	internal UnaryNode(DataTable table, int op, ExpressionNode right) { }

	[Address(RVA = "0x14956C0", Offset = "0x14956C0", Length = "0x24")]
	[Token(Token = "0x60005F8")]
	internal virtual void Bind(DataTable table, List<DataColumn> list) { }

	[Address(RVA = "0x1495F5C", Offset = "0x1495F5C", Length = "0x20")]
	[Token(Token = "0x6000601")]
	internal virtual bool DependsOn(DataColumn column) { }

	[Address(RVA = "0x14956E4", Offset = "0x14956E4", Length = "0x14")]
	[Token(Token = "0x60005F9")]
	internal virtual object Eval() { }

	[Address(RVA = "0x14956F8", Offset = "0x14956F8", Length = "0x40")]
	[Token(Token = "0x60005FA")]
	internal virtual object Eval(DataRow row, DataRowVersion version) { }

	[Address(RVA = "0x1495ED0", Offset = "0x1495ED0", Length = "0x1C")]
	[Token(Token = "0x60005FB")]
	internal virtual object Eval(Int32[] recordNos) { }

	[Address(RVA = "0x1495738", Offset = "0x1495738", Length = "0x798")]
	[Token(Token = "0x60005FC")]
	private object EvalUnaryOp(int op, object vl) { }

	[Address(RVA = "0x1495F24", Offset = "0x1495F24", Length = "0x1C")]
	[Token(Token = "0x60005FF")]
	internal virtual bool HasLocalAggregate() { }

	[Address(RVA = "0x1495F40", Offset = "0x1495F40", Length = "0x1C")]
	[Token(Token = "0x6000600")]
	internal virtual bool HasRemoteAggregate() { }

	[Address(RVA = "0x1495EEC", Offset = "0x1495EEC", Length = "0x1C")]
	[Token(Token = "0x60005FD")]
	internal virtual bool IsConstant() { }

	[Address(RVA = "0x1495F08", Offset = "0x1495F08", Length = "0x1C")]
	[Token(Token = "0x60005FE")]
	internal virtual bool IsTableConstant() { }

	[Address(RVA = "0x1495F7C", Offset = "0x1495F7C", Length = "0xB4")]
	[Token(Token = "0x6000602")]
	internal virtual ExpressionNode Optimize() { }

}

