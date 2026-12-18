namespace System.Linq.Expressions;

[Token(Token = "0x2000065")]
internal sealed class Block2 : BlockExpression
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000DD")]
	private object _arg0; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000DE")]
	private readonly Expression _arg1; //Field offset: 0x18

	[Token(Token = "0x17000059")]
	internal virtual int ExpressionCount
	{
		[Address(RVA = "0x13C9ADC", Offset = "0x13C9ADC", Length = "0x8")]
		[Token(Token = "0x6000298")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x13C99C4", Offset = "0x13C99C4", Length = "0x28")]
	[Token(Token = "0x6000296")]
	internal Block2(Expression arg0, Expression arg1) { }

	[Address(RVA = "0x13C9ADC", Offset = "0x13C9ADC", Length = "0x8")]
	[Token(Token = "0x6000298")]
	internal virtual int get_ExpressionCount() { }

	[Address(RVA = "0x13C99EC", Offset = "0x13C99EC", Length = "0x94")]
	[Token(Token = "0x6000297")]
	internal virtual Expression GetExpression(int index) { }

	[Address(RVA = "0x13C9AE4", Offset = "0x13C9AE4", Length = "0x8")]
	[Token(Token = "0x6000299")]
	internal virtual ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	[Address(RVA = "0x13C9AEC", Offset = "0x13C9AEC", Length = "0x88")]
	[Token(Token = "0x600029A")]
	internal virtual BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }

}

