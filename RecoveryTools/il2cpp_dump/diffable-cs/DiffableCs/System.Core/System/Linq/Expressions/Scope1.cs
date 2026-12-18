namespace System.Linq.Expressions;

[Token(Token = "0x200006B")]
internal sealed class Scope1 : ScopeExpression
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000ED")]
	private object _body; //Field offset: 0x18

	[Token(Token = "0x1700005F")]
	internal virtual int ExpressionCount
	{
		[Address(RVA = "0x13CA460", Offset = "0x13CA460", Length = "0x8")]
		[Token(Token = "0x60002B6")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x13CA394", Offset = "0x13CA394", Length = "0x28")]
	[Token(Token = "0x60002B3")]
	internal Scope1(IReadOnlyList<ParameterExpression> variables, Expression body) { }

	[Address(RVA = "0x13CA3BC", Offset = "0x13CA3BC", Length = "0x28")]
	[Token(Token = "0x60002B4")]
	private Scope1(IReadOnlyList<ParameterExpression> variables, object body) { }

	[Address(RVA = "0x13CA460", Offset = "0x13CA460", Length = "0x8")]
	[Token(Token = "0x60002B6")]
	internal virtual int get_ExpressionCount() { }

	[Address(RVA = "0x13CA3E4", Offset = "0x13CA3E4", Length = "0x7C")]
	[Token(Token = "0x60002B5")]
	internal virtual Expression GetExpression(int index) { }

	[Address(RVA = "0x13CA468", Offset = "0x13CA468", Length = "0x8")]
	[Token(Token = "0x60002B7")]
	internal virtual ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	[Address(RVA = "0x13CA470", Offset = "0x13CA470", Length = "0xE0")]
	[Token(Token = "0x60002B8")]
	internal virtual BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }

}

