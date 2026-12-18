namespace System.Linq.Expressions;

[Token(Token = "0x2000086")]
internal sealed class InvocationExpressionN : InvocationExpression
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400016F")]
	private IReadOnlyList<Expression> _arguments; //Field offset: 0x20

	[Token(Token = "0x1700008F")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D59DC", Offset = "0x13D59DC", Length = "0xA0")]
		[Token(Token = "0x60003E9")]
		 get { } //Length: 160
	}

	[Address(RVA = "0x13D590C", Offset = "0x13D590C", Length = "0x28")]
	[Token(Token = "0x60003E7")]
	public InvocationExpressionN(Expression lambda, IReadOnlyList<Expression> arguments, Type returnType) { }

	[Address(RVA = "0x13D59DC", Offset = "0x13D59DC", Length = "0xA0")]
	[Token(Token = "0x60003E9")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D5934", Offset = "0x13D5934", Length = "0xA8")]
	[Token(Token = "0x60003E8")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D5A7C", Offset = "0x13D5A7C", Length = "0x74")]
	[Token(Token = "0x60003EA")]
	internal virtual InvocationExpression Rewrite(Expression lambda, Expression[] arguments) { }

}

