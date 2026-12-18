namespace System.Linq.Expressions;

[Token(Token = "0x20000B0")]
internal sealed class InstanceMethodCallExpression3 : InstanceMethodCallExpression, IArgumentProvider
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001B6")]
	private object _arg0; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001B7")]
	private readonly Expression _arg1; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001B8")]
	private readonly Expression _arg2; //Field offset: 0x30

	[Token(Token = "0x170000D4")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D8698", Offset = "0x13D8698", Length = "0x8")]
		[Token(Token = "0x6000496")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D859C", Offset = "0x13D859C", Length = "0x3C")]
	[Token(Token = "0x6000494")]
	public InstanceMethodCallExpression3(MethodInfo method, Expression instance, Expression arg0, Expression arg1, Expression arg2) { }

	[Address(RVA = "0x13D8698", Offset = "0x13D8698", Length = "0x8")]
	[Token(Token = "0x6000496")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D85D8", Offset = "0x13D85D8", Length = "0xC0")]
	[Token(Token = "0x6000495")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D86A0", Offset = "0x13D86A0", Length = "0x214")]
	[Token(Token = "0x6000497")]
	internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

