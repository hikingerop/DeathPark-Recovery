namespace System.Dynamic.Utils;

[Token(Token = "0x2000280")]
internal static class ExpressionVisitorUtils
{

	[Address(RVA = "0x141E860", Offset = "0x141E860", Length = "0x294")]
	[Token(Token = "0x6000C7E")]
	public static Expression[] VisitArguments(ExpressionVisitor visitor, IArgumentProvider nodes) { }

	[Address(RVA = "0x141E408", Offset = "0x141E408", Length = "0x1A4")]
	[Token(Token = "0x6000C7C")]
	public static Expression[] VisitBlockExpressions(ExpressionVisitor visitor, BlockExpression block) { }

	[Address(RVA = "0x141E5AC", Offset = "0x141E5AC", Length = "0x2B4")]
	[Token(Token = "0x6000C7D")]
	public static ParameterExpression[] VisitParameters(ExpressionVisitor visitor, IParameterProvider nodes, string callerName) { }

}

