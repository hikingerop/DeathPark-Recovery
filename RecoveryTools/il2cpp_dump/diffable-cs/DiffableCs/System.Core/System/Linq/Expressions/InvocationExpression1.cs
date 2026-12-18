namespace System.Linq.Expressions;

[Token(Token = "0x2000088")]
internal sealed class InvocationExpression1 : InvocationExpression
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000170")]
	private object _arg0; //Field offset: 0x20

	[Token(Token = "0x17000091")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D5C5C", Offset = "0x13D5C5C", Length = "0x8")]
		[Token(Token = "0x60003F1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D5BA0", Offset = "0x13D5BA0", Length = "0x24")]
	[Token(Token = "0x60003EF")]
	public InvocationExpression1(Expression lambda, Type returnType, Expression arg0) { }

	[Address(RVA = "0x13D5C5C", Offset = "0x13D5C5C", Length = "0x8")]
	[Token(Token = "0x60003F1")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D5BC4", Offset = "0x13D5BC4", Length = "0x98")]
	[Token(Token = "0x60003F0")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D5C64", Offset = "0x13D5C64", Length = "0xB0")]
	[Token(Token = "0x60003F2")]
	internal virtual InvocationExpression Rewrite(Expression lambda, Expression[] arguments) { }

}

