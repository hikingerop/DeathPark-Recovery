namespace System.Linq.Expressions;

[Token(Token = "0x2000066")]
internal sealed class Block3 : BlockExpression
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000DF")]
	private object _arg0; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000E0")]
	private readonly Expression _arg1; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000E1")]
	private readonly Expression _arg2; //Field offset: 0x20

	[Token(Token = "0x1700005A")]
	internal virtual int ExpressionCount
	{
		[Address(RVA = "0x13C9C50", Offset = "0x13C9C50", Length = "0x8")]
		[Token(Token = "0x600029D")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x13C9B74", Offset = "0x13C9B74", Length = "0x38")]
	[Token(Token = "0x600029B")]
	internal Block3(Expression arg0, Expression arg1, Expression arg2) { }

	[Address(RVA = "0x13C9C50", Offset = "0x13C9C50", Length = "0x8")]
	[Token(Token = "0x600029D")]
	internal virtual int get_ExpressionCount() { }

	[Address(RVA = "0x13C9BAC", Offset = "0x13C9BAC", Length = "0xA4")]
	[Token(Token = "0x600029C")]
	internal virtual Expression GetExpression(int index) { }

	[Address(RVA = "0x13C9C58", Offset = "0x13C9C58", Length = "0x8")]
	[Token(Token = "0x600029E")]
	internal virtual ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	[Address(RVA = "0x13C9C60", Offset = "0x13C9C60", Length = "0x98")]
	[Token(Token = "0x600029F")]
	internal virtual BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }

}

