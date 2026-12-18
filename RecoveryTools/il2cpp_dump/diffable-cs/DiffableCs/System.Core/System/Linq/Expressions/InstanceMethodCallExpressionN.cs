namespace System.Linq.Expressions;

[Token(Token = "0x20000A6")]
internal sealed class InstanceMethodCallExpressionN : InstanceMethodCallExpression, IArgumentProvider
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001A3")]
	private IReadOnlyList<Expression> _arguments; //Field offset: 0x20

	[Token(Token = "0x170000CA")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D6FC4", Offset = "0x13D6FC4", Length = "0xA0")]
		[Token(Token = "0x600046E")]
		 get { } //Length: 160
	}

	[Address(RVA = "0x13D6EF4", Offset = "0x13D6EF4", Length = "0x28")]
	[Token(Token = "0x600046C")]
	public InstanceMethodCallExpressionN(MethodInfo method, Expression instance, IReadOnlyList<Expression> args) { }

	[Address(RVA = "0x13D6FC4", Offset = "0x13D6FC4", Length = "0xA0")]
	[Token(Token = "0x600046E")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D6F1C", Offset = "0x13D6F1C", Length = "0xA8")]
	[Token(Token = "0x600046D")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D7064", Offset = "0x13D7064", Length = "0x7C")]
	[Token(Token = "0x600046F")]
	internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

