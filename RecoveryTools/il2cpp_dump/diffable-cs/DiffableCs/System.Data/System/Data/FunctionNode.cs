namespace System.Data;

[Token(Token = "0x200001C")]
internal sealed class FunctionNode : ExpressionNode
{
	[Token(Token = "0x40000A0")]
	private static readonly Function[] s_funcs; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400009B")]
	internal readonly string _name; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400009C")]
	internal readonly int _info; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400009D")]
	internal int _argumentCount; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400009E")]
	internal ExpressionNode[] _arguments; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Nullable(2)]
	[Token(Token = "0x400009F")]
	private readonly TypeLimiter _capturedLimiter; //Field offset: 0x30

	[Token(Token = "0x1700006E")]
	internal FunctionId Aggregate
	{
		[Address(RVA = "0x146B120", Offset = "0x146B120", Length = "0x9C")]
		[Token(Token = "0x60002F5")]
		internal get { } //Length: 156
	}

	[Token(Token = "0x1700006F")]
	internal bool IsAggregate
	{
		[Address(RVA = "0x146B1BC", Offset = "0x146B1BC", Length = "0x230")]
		[Token(Token = "0x60002F6")]
		internal get { } //Length: 560
	}

	[Address(RVA = "0x146B3EC", Offset = "0x146B3EC", Length = "0x914")]
	[Token(Token = "0x60002F8")]
	private static FunctionNode() { }

	[Address(RVA = "0x14683F8", Offset = "0x14683F8", Length = "0x13C")]
	[Token(Token = "0x60002E7")]
	internal FunctionNode(DataTable table, string name) { }

	[Address(RVA = "0x1468534", Offset = "0x1468534", Length = "0x1E0")]
	[Token(Token = "0x60002E8")]
	internal void AddArgument(ExpressionNode argument) { }

	[Address(RVA = "0x1468714", Offset = "0x1468714", Length = "0x2D0")]
	[Token(Token = "0x60002E9")]
	internal virtual void Bind(DataTable table, List<DataColumn> list) { }

	[Address(RVA = "0x14689E4", Offset = "0x14689E4", Length = "0x1E0")]
	[Token(Token = "0x60002F7")]
	internal void Check() { }

	[Address(RVA = "0x146AEE4", Offset = "0x146AEE4", Length = "0x88")]
	[Token(Token = "0x60002F1")]
	internal virtual bool DependsOn(DataColumn column) { }

	[Address(RVA = "0x1468BC4", Offset = "0x1468BC4", Length = "0x14")]
	[Token(Token = "0x60002EA")]
	internal virtual object Eval() { }

	[Address(RVA = "0x1468BD8", Offset = "0x1468BD8", Length = "0x894")]
	[Token(Token = "0x60002EB")]
	internal virtual object Eval(DataRow row, DataRowVersion version) { }

	[Address(RVA = "0x146ACB4", Offset = "0x146ACB4", Length = "0x34")]
	[Token(Token = "0x60002EC")]
	internal virtual object Eval(Int32[] recordNos) { }

	[Address(RVA = "0x14696E4", Offset = "0x14696E4", Length = "0x15D0")]
	[Token(Token = "0x60002F4")]
	private object EvalFunction(FunctionId id, Object[] argumentValues, DataRow row, DataRowVersion version) { }

	[Address(RVA = "0x146B120", Offset = "0x146B120", Length = "0x9C")]
	[Token(Token = "0x60002F5")]
	internal FunctionId get_Aggregate() { }

	[Address(RVA = "0x146B1BC", Offset = "0x146B1BC", Length = "0x230")]
	[Token(Token = "0x60002F6")]
	internal bool get_IsAggregate() { }

	[Address(RVA = "0x146946C", Offset = "0x146946C", Length = "0x278")]
	[Token(Token = "0x60002F3")]
	private Type GetDataType(ExpressionNode node) { }

	[Address(RVA = "0x146ADEC", Offset = "0x146ADEC", Length = "0x7C")]
	[Token(Token = "0x60002EF")]
	internal virtual bool HasLocalAggregate() { }

	[Address(RVA = "0x146AE68", Offset = "0x146AE68", Length = "0x7C")]
	[Token(Token = "0x60002F0")]
	internal virtual bool HasRemoteAggregate() { }

	[Address(RVA = "0x146ACE8", Offset = "0x146ACE8", Length = "0x88")]
	[Token(Token = "0x60002ED")]
	internal virtual bool IsConstant() { }

	[Address(RVA = "0x146AD70", Offset = "0x146AD70", Length = "0x7C")]
	[Token(Token = "0x60002EE")]
	internal virtual bool IsTableConstant() { }

	[Address(RVA = "0x146AF6C", Offset = "0x146AF6C", Length = "0x1B4")]
	[Token(Token = "0x60002F2")]
	internal virtual ExpressionNode Optimize() { }

}

