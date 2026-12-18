namespace System.Linq.Expressions;

[Token(Token = "0x20000AB")]
internal sealed class MethodCallExpression4 : MethodCallExpression, IArgumentProvider
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001AA")]
	private object _arg0; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001AB")]
	private readonly Expression _arg1; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001AC")]
	private readonly Expression _arg2; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001AD")]
	private readonly Expression _arg3; //Field offset: 0x30

	[Token(Token = "0x170000CF")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D79D4", Offset = "0x13D79D4", Length = "0x8")]
		[Token(Token = "0x6000482")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D78C0", Offset = "0x13D78C0", Length = "0x3C")]
	[Token(Token = "0x6000480")]
	public MethodCallExpression4(MethodInfo method, Expression arg0, Expression arg1, Expression arg2, Expression arg3) { }

	[Address(RVA = "0x13D79D4", Offset = "0x13D79D4", Length = "0x8")]
	[Token(Token = "0x6000482")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D78FC", Offset = "0x13D78FC", Length = "0xD8")]
	[Token(Token = "0x6000481")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D79DC", Offset = "0x13D79DC", Length = "0x274")]
	[Token(Token = "0x6000483")]
	internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

