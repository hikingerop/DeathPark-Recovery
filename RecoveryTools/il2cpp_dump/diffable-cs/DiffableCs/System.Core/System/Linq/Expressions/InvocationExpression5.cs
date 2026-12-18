namespace System.Linq.Expressions;

[Token(Token = "0x200008C")]
internal sealed class InvocationExpression5 : InvocationExpression
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400017A")]
	private object _arg0; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400017B")]
	private readonly Expression _arg1; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400017C")]
	private readonly Expression _arg2; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400017D")]
	private readonly Expression _arg3; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400017E")]
	private readonly Expression _arg4; //Field offset: 0x40

	[Token(Token = "0x17000095")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D63F8", Offset = "0x13D63F8", Length = "0x8")]
		[Token(Token = "0x6000401")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D62C4", Offset = "0x13D62C4", Length = "0x4C")]
	[Token(Token = "0x60003FF")]
	public InvocationExpression5(Expression lambda, Type returnType, Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4) { }

	[Address(RVA = "0x13D63F8", Offset = "0x13D63F8", Length = "0x8")]
	[Token(Token = "0x6000401")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D6310", Offset = "0x13D6310", Length = "0xE8")]
	[Token(Token = "0x6000400")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D6400", Offset = "0x13D6400", Length = "0x11C")]
	[Token(Token = "0x6000402")]
	internal virtual InvocationExpression Rewrite(Expression lambda, Expression[] arguments) { }

}

