namespace System.Linq.Expressions;

[Token(Token = "0x2000096")]
internal class ExpressionN : Expression<TDelegate>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400018A")]
	private IReadOnlyList<ParameterExpression> _parameters; //Field offset: 0x0

	[Token(Token = "0x170000AE")]
	internal virtual int ParameterCount
	{
		[Address(RVA = "0xFE8088", Offset = "0xFE8088", Length = "0xA0")]
		[Token(Token = "0x6000436")]
		internal get { } //Length: 160
	}

	[Address(RVA = "0xFE8060", Offset = "0xFE8060", Length = "0x28")]
	[Token(Token = "0x6000435")]
	public ExpressionN`1(Expression body, IReadOnlyList<ParameterExpression> parameters) { }

	[Address(RVA = "0xFE8088", Offset = "0xFE8088", Length = "0xA0")]
	[Token(Token = "0x6000436")]
	internal virtual int get_ParameterCount() { }

	[Address(RVA = "0xFE8128", Offset = "0xFE8128", Length = "0xA8")]
	[Token(Token = "0x6000437")]
	internal virtual ParameterExpression GetParameter(int index) { }

	[Address(RVA = "0xFE81D0", Offset = "0xFE81D0", Length = "0xB8")]
	[Token(Token = "0x6000438")]
	internal virtual Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters) { }

}

