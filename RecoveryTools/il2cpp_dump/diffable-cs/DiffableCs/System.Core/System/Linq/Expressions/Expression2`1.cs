namespace System.Linq.Expressions;

[Token(Token = "0x2000094")]
internal sealed class Expression2 : Expression<TDelegate>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000185")]
	private object _par0; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000186")]
	private readonly ParameterExpression _par1; //Field offset: 0x0

	[Token(Token = "0x170000AC")]
	internal virtual int ParameterCount
	{
		[Address(RVA = "0xFE78D0", Offset = "0xFE78D0", Length = "0x8")]
		[Token(Token = "0x600042E")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0xFE78A4", Offset = "0xFE78A4", Length = "0x2C")]
	[Token(Token = "0x600042D")]
	public Expression2`1(Expression body, ParameterExpression par0, ParameterExpression par1) { }

	[Address(RVA = "0xFE78D0", Offset = "0xFE78D0", Length = "0x8")]
	[Token(Token = "0x600042E")]
	internal virtual int get_ParameterCount() { }

	[Address(RVA = "0xFE78D8", Offset = "0xFE78D8", Length = "0x94")]
	[Token(Token = "0x600042F")]
	internal virtual ParameterExpression GetParameter(int index) { }

	[Address(RVA = "0xFE796C", Offset = "0xFE796C", Length = "0x138")]
	[Token(Token = "0x6000430")]
	internal virtual Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters) { }

}

