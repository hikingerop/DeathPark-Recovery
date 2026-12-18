namespace System.Linq.Expressions;

[Token(Token = "0x2000067")]
internal sealed class Block4 : BlockExpression
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000E2")]
	private object _arg0; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000E3")]
	private readonly Expression _arg1; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000E4")]
	private readonly Expression _arg2; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000E5")]
	private readonly Expression _arg3; //Field offset: 0x28

	[Token(Token = "0x1700005B")]
	internal virtual int ExpressionCount
	{
		[Address(RVA = "0x13C9DF0", Offset = "0x13C9DF0", Length = "0x8")]
		[Token(Token = "0x60002A2")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x13C9CF8", Offset = "0x13C9CF8", Length = "0x3C")]
	[Token(Token = "0x60002A0")]
	internal Block4(Expression arg0, Expression arg1, Expression arg2, Expression arg3) { }

	[Address(RVA = "0x13C9DF0", Offset = "0x13C9DF0", Length = "0x8")]
	[Token(Token = "0x60002A2")]
	internal virtual int get_ExpressionCount() { }

	[Address(RVA = "0x13C9D34", Offset = "0x13C9D34", Length = "0xBC")]
	[Token(Token = "0x60002A1")]
	internal virtual Expression GetExpression(int index) { }

	[Address(RVA = "0x13C9DF8", Offset = "0x13C9DF8", Length = "0x8")]
	[Token(Token = "0x60002A3")]
	internal virtual ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	[Address(RVA = "0x13C9E00", Offset = "0x13C9E00", Length = "0xA0")]
	[Token(Token = "0x60002A4")]
	internal virtual BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }

}

