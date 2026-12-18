namespace System.Linq.Expressions;

[Token(Token = "0x200008B")]
internal sealed class InvocationExpression4 : InvocationExpression
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000176")]
	private object _arg0; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000177")]
	private readonly Expression _arg1; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000178")]
	private readonly Expression _arg2; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000179")]
	private readonly Expression _arg3; //Field offset: 0x38

	[Token(Token = "0x17000094")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D61BC", Offset = "0x13D61BC", Length = "0x8")]
		[Token(Token = "0x60003FD")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D60A8", Offset = "0x13D60A8", Length = "0x3C")]
	[Token(Token = "0x60003FB")]
	public InvocationExpression4(Expression lambda, Type returnType, Expression arg0, Expression arg1, Expression arg2, Expression arg3) { }

	[Address(RVA = "0x13D61BC", Offset = "0x13D61BC", Length = "0x8")]
	[Token(Token = "0x60003FD")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D60E4", Offset = "0x13D60E4", Length = "0xD8")]
	[Token(Token = "0x60003FC")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D61C4", Offset = "0x13D61C4", Length = "0x100")]
	[Token(Token = "0x60003FE")]
	internal virtual InvocationExpression Rewrite(Expression lambda, Expression[] arguments) { }

}

