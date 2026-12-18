namespace System.Linq.Expressions;

[Token(Token = "0x2000042")]
internal sealed class LogicalBinaryExpression : BinaryExpression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000D2")]
	private readonly ExpressionType <NodeType>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x1700004A")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13B39AC", Offset = "0x13B39AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001A4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000049")]
	public virtual Type Type
	{
		[Address(RVA = "0x13B397C", Offset = "0x13B397C", Length = "0x30")]
		[Token(Token = "0x60001A3")]
		 get { } //Length: 48
	}

	[Address(RVA = "0x13B3950", Offset = "0x13B3950", Length = "0x2C")]
	[Token(Token = "0x60001A2")]
	internal LogicalBinaryExpression(ExpressionType nodeType, Expression left, Expression right) { }

	[Address(RVA = "0x13B39AC", Offset = "0x13B39AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001A4")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13B397C", Offset = "0x13B397C", Length = "0x30")]
	[Token(Token = "0x60001A3")]
	public virtual Type get_Type() { }

}

