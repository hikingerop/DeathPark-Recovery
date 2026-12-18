namespace System.Linq.Expressions;

[Token(Token = "0x20000AC")]
internal sealed class MethodCallExpression5 : MethodCallExpression, IArgumentProvider
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001AE")]
	private object _arg0; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001AF")]
	private readonly Expression _arg1; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001B0")]
	private readonly Expression _arg2; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001B1")]
	private readonly Expression _arg3; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001B2")]
	private readonly Expression _arg4; //Field offset: 0x38

	[Token(Token = "0x170000D0")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D7D84", Offset = "0x13D7D84", Length = "0x8")]
		[Token(Token = "0x6000486")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D7C50", Offset = "0x13D7C50", Length = "0x4C")]
	[Token(Token = "0x6000484")]
	public MethodCallExpression5(MethodInfo method, Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4) { }

	[Address(RVA = "0x13D7D84", Offset = "0x13D7D84", Length = "0x8")]
	[Token(Token = "0x6000486")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D7C9C", Offset = "0x13D7C9C", Length = "0xE8")]
	[Token(Token = "0x6000485")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D7D8C", Offset = "0x13D7D8C", Length = "0x2DC")]
	[Token(Token = "0x6000487")]
	internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

