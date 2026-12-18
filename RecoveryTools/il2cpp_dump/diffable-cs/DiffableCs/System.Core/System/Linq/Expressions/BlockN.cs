namespace System.Linq.Expressions;

[Token(Token = "0x2000069")]
internal class BlockN : BlockExpression
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000EB")]
	private IReadOnlyList<Expression> _expressions; //Field offset: 0x10

	[Token(Token = "0x1700005D")]
	internal virtual int ExpressionCount
	{
		[Address(RVA = "0x13CA14C", Offset = "0x13CA14C", Length = "0xA0")]
		[Token(Token = "0x60002AC")]
		internal get { } //Length: 160
	}

	[Address(RVA = "0x13CA080", Offset = "0x13CA080", Length = "0x24")]
	[Token(Token = "0x60002AA")]
	internal BlockN(IReadOnlyList<Expression> expressions) { }

	[Address(RVA = "0x13CA14C", Offset = "0x13CA14C", Length = "0xA0")]
	[Token(Token = "0x60002AC")]
	internal virtual int get_ExpressionCount() { }

	[Address(RVA = "0x13CA0A4", Offset = "0x13CA0A4", Length = "0xA8")]
	[Token(Token = "0x60002AB")]
	internal virtual Expression GetExpression(int index) { }

	[Address(RVA = "0x13CA1EC", Offset = "0x13CA1EC", Length = "0x48")]
	[Token(Token = "0x60002AD")]
	internal virtual ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	[Address(RVA = "0x13CA234", Offset = "0x13CA234", Length = "0x58")]
	[Token(Token = "0x60002AE")]
	internal virtual BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }

}

