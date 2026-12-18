namespace System.Linq.Expressions;

[Token(Token = "0x2000095")]
internal sealed class Expression3 : Expression<TDelegate>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000187")]
	private object _par0; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000188")]
	private readonly ParameterExpression _par1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000189")]
	private readonly ParameterExpression _par2; //Field offset: 0x0

	[Token(Token = "0x170000AD")]
	internal virtual int ParameterCount
	{
		[Address(RVA = "0xFE7AE0", Offset = "0xFE7AE0", Length = "0x8")]
		[Token(Token = "0x6000432")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0xFE7AA4", Offset = "0xFE7AA4", Length = "0x3C")]
	[Token(Token = "0x6000431")]
	public Expression3`1(Expression body, ParameterExpression par0, ParameterExpression par1, ParameterExpression par2) { }

	[Address(RVA = "0xFE7AE0", Offset = "0xFE7AE0", Length = "0x8")]
	[Token(Token = "0x6000432")]
	internal virtual int get_ParameterCount() { }

	[Address(RVA = "0xFE7AE8", Offset = "0xFE7AE8", Length = "0xA4")]
	[Token(Token = "0x6000433")]
	internal virtual ParameterExpression GetParameter(int index) { }

	[Address(RVA = "0xFE7B8C", Offset = "0xFE7B8C", Length = "0x164")]
	[Token(Token = "0x6000434")]
	internal virtual Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters) { }

}

