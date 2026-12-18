namespace System.Linq.Expressions;

[Token(Token = "0x20000AD")]
internal sealed class InstanceMethodCallExpression0 : InstanceMethodCallExpression, IArgumentProvider
{

	[Token(Token = "0x170000D1")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D80D8", Offset = "0x13D80D8", Length = "0x8")]
		[Token(Token = "0x600048A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D8068", Offset = "0x13D8068", Length = "0x24")]
	[Token(Token = "0x6000488")]
	public InstanceMethodCallExpression0(MethodInfo method, Expression instance) { }

	[Address(RVA = "0x13D80D8", Offset = "0x13D80D8", Length = "0x8")]
	[Token(Token = "0x600048A")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D808C", Offset = "0x13D808C", Length = "0x4C")]
	[Token(Token = "0x6000489")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D80E0", Offset = "0x13D80E0", Length = "0x6C")]
	[Token(Token = "0x600048B")]
	internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

