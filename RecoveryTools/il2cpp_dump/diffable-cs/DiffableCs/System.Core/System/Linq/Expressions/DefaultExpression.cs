namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(DefaultExpressionProxy))]
[Token(Token = "0x200007A")]
public sealed class DefaultExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000106")]
	private readonly Type <Type>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x1700007B")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13CB7C0", Offset = "0x13CB7C0", Length = "0x8")]
		[Token(Token = "0x60002FC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700007A")]
	public virtual Type Type
	{
		[Address(RVA = "0x13CB7B8", Offset = "0x13CB7B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002FB")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13CB74C", Offset = "0x13CB74C", Length = "0x6C")]
	[Token(Token = "0x60002FA")]
	internal DefaultExpression(Type type) { }

	[Address(RVA = "0x13CB7C8", Offset = "0x13CB7C8", Length = "0x24")]
	[Token(Token = "0x60002FD")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13CB7C0", Offset = "0x13CB7C0", Length = "0x8")]
	[Token(Token = "0x60002FC")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13CB7B8", Offset = "0x13CB7B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002FB")]
	public virtual Type get_Type() { }

}

