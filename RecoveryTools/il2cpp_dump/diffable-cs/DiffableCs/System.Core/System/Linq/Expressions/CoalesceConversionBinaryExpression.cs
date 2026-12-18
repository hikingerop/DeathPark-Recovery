namespace System.Linq.Expressions;

[Token(Token = "0x2000044")]
internal sealed class CoalesceConversionBinaryExpression : BinaryExpression
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000D3")]
	private readonly LambdaExpression _conversion; //Field offset: 0x20

	[Token(Token = "0x1700004D")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13B3A08", Offset = "0x13B3A08", Length = "0x8")]
		[Token(Token = "0x60001AA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700004E")]
	public virtual Type Type
	{
		[Address(RVA = "0x13B3A10", Offset = "0x13B3A10", Length = "0x1C")]
		[Token(Token = "0x60001AB")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x13B39DC", Offset = "0x13B39DC", Length = "0x24")]
	[Token(Token = "0x60001A8")]
	internal CoalesceConversionBinaryExpression(Expression left, Expression right, LambdaExpression conversion) { }

	[Address(RVA = "0x13B3A08", Offset = "0x13B3A08", Length = "0x8")]
	[Token(Token = "0x60001AA")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13B3A10", Offset = "0x13B3A10", Length = "0x1C")]
	[Token(Token = "0x60001AB")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13B3A00", Offset = "0x13B3A00", Length = "0x8")]
	[Token(Token = "0x60001A9")]
	internal virtual LambdaExpression GetConversion() { }

}

