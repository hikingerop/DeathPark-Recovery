namespace System.Linq.Expressions;

[Token(Token = "0x20000A9")]
internal sealed class MethodCallExpression2 : MethodCallExpression, IArgumentProvider
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001A5")]
	private object _arg0; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001A6")]
	private readonly Expression _arg1; //Field offset: 0x20

	[Token(Token = "0x170000CD")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D743C", Offset = "0x13D743C", Length = "0x8")]
		[Token(Token = "0x600047A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D7364", Offset = "0x13D7364", Length = "0x28")]
	[Token(Token = "0x6000478")]
	public MethodCallExpression2(MethodInfo method, Expression arg0, Expression arg1) { }

	[Address(RVA = "0x13D743C", Offset = "0x13D743C", Length = "0x8")]
	[Token(Token = "0x600047A")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D738C", Offset = "0x13D738C", Length = "0xB0")]
	[Token(Token = "0x6000479")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D7444", Offset = "0x13D7444", Length = "0x17C")]
	[Token(Token = "0x600047B")]
	internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

