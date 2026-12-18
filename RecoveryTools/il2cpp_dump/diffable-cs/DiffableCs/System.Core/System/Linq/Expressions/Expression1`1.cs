namespace System.Linq.Expressions;

[Token(Token = "0x2000093")]
internal sealed class Expression1 : Expression<TDelegate>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000184")]
	private object _par0; //Field offset: 0x0

	[Token(Token = "0x170000AB")]
	internal virtual int ParameterCount
	{
		[Address(RVA = "0xFE7720", Offset = "0xFE7720", Length = "0x8")]
		[Token(Token = "0x600042A")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0xFE76F8", Offset = "0xFE76F8", Length = "0x28")]
	[Token(Token = "0x6000429")]
	public Expression1`1(Expression body, ParameterExpression par0) { }

	[Address(RVA = "0xFE7720", Offset = "0xFE7720", Length = "0x8")]
	[Token(Token = "0x600042A")]
	internal virtual int get_ParameterCount() { }

	[Address(RVA = "0xFE7728", Offset = "0xFE7728", Length = "0x78")]
	[Token(Token = "0x600042B")]
	internal virtual ParameterExpression GetParameter(int index) { }

	[Address(RVA = "0xFE77A0", Offset = "0xFE77A0", Length = "0x104")]
	[Token(Token = "0x600042C")]
	internal virtual Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters) { }

}

