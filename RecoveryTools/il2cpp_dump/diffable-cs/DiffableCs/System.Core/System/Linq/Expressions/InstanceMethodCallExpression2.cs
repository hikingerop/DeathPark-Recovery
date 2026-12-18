namespace System.Linq.Expressions;

[Token(Token = "0x20000AF")]
internal sealed class InstanceMethodCallExpression2 : InstanceMethodCallExpression, IArgumentProvider
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001B4")]
	private object _arg0; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001B5")]
	private readonly Expression _arg1; //Field offset: 0x28

	[Token(Token = "0x170000D3")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D8410", Offset = "0x13D8410", Length = "0x8")]
		[Token(Token = "0x6000492")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D8328", Offset = "0x13D8328", Length = "0x38")]
	[Token(Token = "0x6000490")]
	public InstanceMethodCallExpression2(MethodInfo method, Expression instance, Expression arg0, Expression arg1) { }

	[Address(RVA = "0x13D8410", Offset = "0x13D8410", Length = "0x8")]
	[Token(Token = "0x6000492")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D8360", Offset = "0x13D8360", Length = "0xB0")]
	[Token(Token = "0x6000491")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D8418", Offset = "0x13D8418", Length = "0x184")]
	[Token(Token = "0x6000493")]
	internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

