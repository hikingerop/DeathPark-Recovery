namespace System.Linq.Expressions;

[Token(Token = "0x200008A")]
internal sealed class InvocationExpression3 : InvocationExpression
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000173")]
	private object _arg0; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000174")]
	private readonly Expression _arg1; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000175")]
	private readonly Expression _arg2; //Field offset: 0x30

	[Token(Token = "0x17000093")]
	public virtual int ArgumentCount
	{
		[Address(RVA = "0x13D5FB4", Offset = "0x13D5FB4", Length = "0x8")]
		[Token(Token = "0x60003F9")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D5EBC", Offset = "0x13D5EBC", Length = "0x38")]
	[Token(Token = "0x60003F7")]
	public InvocationExpression3(Expression lambda, Type returnType, Expression arg0, Expression arg1, Expression arg2) { }

	[Address(RVA = "0x13D5FB4", Offset = "0x13D5FB4", Length = "0x8")]
	[Token(Token = "0x60003F9")]
	public virtual int get_ArgumentCount() { }

	[Address(RVA = "0x13D5EF4", Offset = "0x13D5EF4", Length = "0xC0")]
	[Token(Token = "0x60003F8")]
	public virtual Expression GetArgument(int index) { }

	[Address(RVA = "0x13D5FBC", Offset = "0x13D5FBC", Length = "0xEC")]
	[Token(Token = "0x60003FA")]
	internal virtual InvocationExpression Rewrite(Expression lambda, Expression[] arguments) { }

}

