namespace System.Linq.Expressions;

[Token(Token = "0x20000A5")]
internal sealed class MethodCallExpressionN : MethodCallExpression, IArgumentProvider
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001A2")]
	private IReadOnlyList<Expression> _arguments; //Field offset: 0x18

	[Token(Token = "0x170000C9")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D6DE8", Offset = "0x13D6DE8", Length = "0xA0")]
		[Token(Token = "0x600046A")]
		 get { } //Length: 160
	}

	[Address(RVA = "0x13D6D1C", Offset = "0x13D6D1C", Length = "0x24")]
	[Token(Token = "0x6000468")]
	public MethodCallExpressionN(MethodInfo method, IReadOnlyList<Expression> args) { }

	[Address(RVA = "0x13D6DE8", Offset = "0x13D6DE8", Length = "0xA0")]
	[Token(Token = "0x600046A")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D6D40", Offset = "0x13D6D40", Length = "0xA8")]
	[Token(Token = "0x6000469")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D6E88", Offset = "0x13D6E88", Length = "0x6C")]
	[Token(Token = "0x600046B")]
	internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

