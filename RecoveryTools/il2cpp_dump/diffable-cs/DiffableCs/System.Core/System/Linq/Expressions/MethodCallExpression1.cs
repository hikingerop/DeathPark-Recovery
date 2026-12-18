namespace System.Linq.Expressions;

[Token(Token = "0x20000A8")]
internal sealed class MethodCallExpression1 : MethodCallExpression, IArgumentProvider
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001A4")]
	private object _arg0; //Field offset: 0x18

	[Token(Token = "0x170000CC")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D7250", Offset = "0x13D7250", Length = "0x8")]
		[Token(Token = "0x6000476")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D7194", Offset = "0x13D7194", Length = "0x24")]
	[Token(Token = "0x6000474")]
	public MethodCallExpression1(MethodInfo method, Expression arg0) { }

	[Address(RVA = "0x13D7250", Offset = "0x13D7250", Length = "0x8")]
	[Token(Token = "0x6000476")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D71B8", Offset = "0x13D71B8", Length = "0x98")]
	[Token(Token = "0x6000475")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D7258", Offset = "0x13D7258", Length = "0x10C")]
	[Token(Token = "0x6000477")]
	internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

