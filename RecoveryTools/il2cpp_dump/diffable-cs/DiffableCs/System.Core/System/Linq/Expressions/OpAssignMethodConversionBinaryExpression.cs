namespace System.Linq.Expressions;

[Token(Token = "0x2000045")]
internal sealed class OpAssignMethodConversionBinaryExpression : MethodBinaryExpression
{
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000D4")]
	private readonly LambdaExpression _conversion; //Field offset: 0x38

	[Address(RVA = "0x13B3A2C", Offset = "0x13B3A2C", Length = "0x48")]
	[Token(Token = "0x60001AC")]
	internal OpAssignMethodConversionBinaryExpression(ExpressionType nodeType, Expression left, Expression right, Type type, MethodInfo method, LambdaExpression conversion) { }

	[Address(RVA = "0x13B3AB4", Offset = "0x13B3AB4", Length = "0x8")]
	[Token(Token = "0x60001AD")]
	internal virtual LambdaExpression GetConversion() { }

}

