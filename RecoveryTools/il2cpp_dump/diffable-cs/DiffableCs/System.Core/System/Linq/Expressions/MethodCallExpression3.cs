namespace System.Linq.Expressions;

[Token(Token = "0x20000AA")]
internal sealed class MethodCallExpression3 : MethodCallExpression, IArgumentProvider
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001A7")]
	private object _arg0; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001A8")]
	private readonly Expression _arg1; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001A9")]
	private readonly Expression _arg2; //Field offset: 0x28

	[Token(Token = "0x170000CE")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D76B8", Offset = "0x13D76B8", Length = "0x8")]
		[Token(Token = "0x600047E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D75C0", Offset = "0x13D75C0", Length = "0x38")]
	[Token(Token = "0x600047C")]
	public MethodCallExpression3(MethodInfo method, Expression arg0, Expression arg1, Expression arg2) { }

	[Address(RVA = "0x13D76B8", Offset = "0x13D76B8", Length = "0x8")]
	[Token(Token = "0x600047E")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D75F8", Offset = "0x13D75F8", Length = "0xC0")]
	[Token(Token = "0x600047D")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D76C0", Offset = "0x13D76C0", Length = "0x200")]
	[Token(Token = "0x600047F")]
	internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

