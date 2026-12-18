namespace System.Linq.Expressions;

[Token(Token = "0x2000068")]
internal sealed class Block5 : BlockExpression
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000E6")]
	private object _arg0; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000E7")]
	private readonly Expression _arg1; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000E8")]
	private readonly Expression _arg2; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000E9")]
	private readonly Expression _arg3; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000EA")]
	private readonly Expression _arg4; //Field offset: 0x30

	[Token(Token = "0x1700005C")]
	internal virtual int ExpressionCount
	{
		[Address(RVA = "0x13C9FB8", Offset = "0x13C9FB8", Length = "0x8")]
		[Token(Token = "0x60002A7")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x13C9EA0", Offset = "0x13C9EA0", Length = "0x4C")]
	[Token(Token = "0x60002A5")]
	internal Block5(Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4) { }

	[Address(RVA = "0x13C9FB8", Offset = "0x13C9FB8", Length = "0x8")]
	[Token(Token = "0x60002A7")]
	internal virtual int get_ExpressionCount() { }

	[Address(RVA = "0x13C9EEC", Offset = "0x13C9EEC", Length = "0xCC")]
	[Token(Token = "0x60002A6")]
	internal virtual Expression GetExpression(int index) { }

	[Address(RVA = "0x13C9FC0", Offset = "0x13C9FC0", Length = "0x8")]
	[Token(Token = "0x60002A8")]
	internal virtual ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	[Address(RVA = "0x13C9FC8", Offset = "0x13C9FC8", Length = "0xB8")]
	[Token(Token = "0x60002A9")]
	internal virtual BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }

}

