namespace System.Linq.Expressions;

[Token(Token = "0x20000AE")]
internal sealed class InstanceMethodCallExpression1 : InstanceMethodCallExpression, IArgumentProvider
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001B3")]
	private object _arg0; //Field offset: 0x20

	[Token(Token = "0x170000D2")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D820C", Offset = "0x13D820C", Length = "0x8")]
		[Token(Token = "0x600048E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D814C", Offset = "0x13D814C", Length = "0x28")]
	[Token(Token = "0x600048C")]
	public InstanceMethodCallExpression1(MethodInfo method, Expression instance, Expression arg0) { }

	[Address(RVA = "0x13D820C", Offset = "0x13D820C", Length = "0x8")]
	[Token(Token = "0x600048E")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D8174", Offset = "0x13D8174", Length = "0x98")]
	[Token(Token = "0x600048D")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D8214", Offset = "0x13D8214", Length = "0x114")]
	[Token(Token = "0x600048F")]
	internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

