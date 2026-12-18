namespace System.Linq.Expressions;

[Token(Token = "0x2000087")]
internal sealed class InvocationExpression0 : InvocationExpression
{

	[Token(Token = "0x17000090")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D5B40", Offset = "0x13D5B40", Length = "0x8")]
		[Token(Token = "0x60003ED")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D5AF0", Offset = "0x13D5AF0", Length = "0x4")]
	[Token(Token = "0x60003EB")]
	public InvocationExpression0(Expression lambda, Type returnType) { }

	[Address(RVA = "0x13D5B40", Offset = "0x13D5B40", Length = "0x8")]
	[Token(Token = "0x60003ED")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D5AF4", Offset = "0x13D5AF4", Length = "0x4C")]
	[Token(Token = "0x60003EC")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D5B48", Offset = "0x13D5B48", Length = "0x58")]
	[Token(Token = "0x60003EE")]
	internal virtual InvocationExpression Rewrite(Expression lambda, Expression[] arguments) { }

}

