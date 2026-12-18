namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(MemberInitExpressionProxy))]
[Token(Token = "0x20000A0")]
public sealed class MemberInitExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400019C")]
	private readonly NewExpression <NewExpression>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400019D")]
	private readonly ReadOnlyCollection<MemberBinding> <Bindings>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x170000C1")]
	public ReadOnlyCollection<MemberBinding> Bindings
	{
		[Address(RVA = "0x13D6B94", Offset = "0x13D6B94", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000459")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000C0")]
	public NewExpression NewExpression
	{
		[Address(RVA = "0x13D6B8C", Offset = "0x13D6B8C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000458")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D6B94", Offset = "0x13D6B94", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000459")]
	public ReadOnlyCollection<MemberBinding> get_Bindings() { }

	[Address(RVA = "0x13D6B8C", Offset = "0x13D6B8C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000458")]
	public NewExpression get_NewExpression() { }

}

