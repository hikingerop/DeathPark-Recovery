namespace System.Linq.Expressions;

[Token(Token = "0x2000089")]
internal sealed class InvocationExpression2 : InvocationExpression
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000171")]
	private object _arg0; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000172")]
	private readonly Expression _arg1; //Field offset: 0x28

	[Token(Token = "0x17000092")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D5DEC", Offset = "0x13D5DEC", Length = "0x8")]
		[Token(Token = "0x60003F5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D5D14", Offset = "0x13D5D14", Length = "0x28")]
	[Token(Token = "0x60003F3")]
	public InvocationExpression2(Expression lambda, Type returnType, Expression arg0, Expression arg1) { }

	[Address(RVA = "0x13D5DEC", Offset = "0x13D5DEC", Length = "0x8")]
	[Token(Token = "0x60003F5")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D5D3C", Offset = "0x13D5D3C", Length = "0xB0")]
	[Token(Token = "0x60003F4")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D5DF4", Offset = "0x13D5DF4", Length = "0xC8")]
	[Token(Token = "0x60003F6")]
	internal virtual InvocationExpression Rewrite(Expression lambda, Expression[] arguments) { }

}

