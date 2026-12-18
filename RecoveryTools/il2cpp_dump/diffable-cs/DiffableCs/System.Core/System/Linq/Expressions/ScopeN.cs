namespace System.Linq.Expressions;

[Token(Token = "0x200006C")]
internal class ScopeN : ScopeExpression
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000EE")]
	private IReadOnlyList<Expression> _body; //Field offset: 0x18

	[Token(Token = "0x17000060")]
	protected IReadOnlyList<Expression> Body
	{
		[Address(RVA = "0x13CA578", Offset = "0x13CA578", Length = "0x8")]
		[Token(Token = "0x60002BA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000061")]
	internal virtual int ExpressionCount
	{
		[Address(RVA = "0x13CA628", Offset = "0x13CA628", Length = "0xA0")]
		[Token(Token = "0x60002BC")]
		internal get { } //Length: 160
	}

	[Address(RVA = "0x13CA550", Offset = "0x13CA550", Length = "0x28")]
	[Token(Token = "0x60002B9")]
	internal ScopeN(IReadOnlyList<ParameterExpression> variables, IReadOnlyList<Expression> body) { }

	[Address(RVA = "0x13CA578", Offset = "0x13CA578", Length = "0x8")]
	[Token(Token = "0x60002BA")]
	protected IReadOnlyList<Expression> get_Body() { }

	[Address(RVA = "0x13CA628", Offset = "0x13CA628", Length = "0xA0")]
	[Token(Token = "0x60002BC")]
	internal virtual int get_ExpressionCount() { }

	[Address(RVA = "0x13CA580", Offset = "0x13CA580", Length = "0xA8")]
	[Token(Token = "0x60002BB")]
	internal virtual Expression GetExpression(int index) { }

	[Address(RVA = "0x13CA6C8", Offset = "0x13CA6C8", Length = "0x48")]
	[Token(Token = "0x60002BD")]
	internal virtual ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	[Address(RVA = "0x13CA710", Offset = "0x13CA710", Length = "0xCC")]
	[Token(Token = "0x60002BE")]
	internal virtual BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }

}

