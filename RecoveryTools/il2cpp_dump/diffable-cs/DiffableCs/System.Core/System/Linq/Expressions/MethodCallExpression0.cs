namespace System.Linq.Expressions;

[Token(Token = "0x20000A7")]
internal sealed class MethodCallExpression0 : MethodCallExpression, IArgumentProvider
{

	[Token(Token = "0x170000CB")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D7130", Offset = "0x13D7130", Length = "0x8")]
		[Token(Token = "0x6000472")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D70E0", Offset = "0x13D70E0", Length = "0x4")]
	[Token(Token = "0x6000470")]
	public MethodCallExpression0(MethodInfo method) { }

	[Address(RVA = "0x13D7130", Offset = "0x13D7130", Length = "0x8")]
	[Token(Token = "0x6000472")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D70E4", Offset = "0x13D70E4", Length = "0x4C")]
	[Token(Token = "0x6000471")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D7138", Offset = "0x13D7138", Length = "0x5C")]
	[Token(Token = "0x6000473")]
	internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

