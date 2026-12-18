namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(IndexExpressionProxy))]
[Token(Token = "0x2000084")]
public sealed class IndexExpression : Expression, IArgumentProvider
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400016A")]
	private IReadOnlyList<Expression> _arguments; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400016B")]
	private readonly Expression <Object>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400016C")]
	private readonly PropertyInfo <Indexer>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x1700008A")]
	public override int ArgumentCount
	{
		[Address(RVA = "0x13D3E0C", Offset = "0x13D3E0C", Length = "0xA0")]
		[Token(Token = "0x60003DC")]
		 get { } //Length: 160
	}

	[Token(Token = "0x17000089")]
	public PropertyInfo Indexer
	{
		[Address(RVA = "0x13D57B8", Offset = "0x13D57B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003DA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000086")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13D5744", Offset = "0x13D5744", Length = "0x8")]
		[Token(Token = "0x60003D7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000088")]
	public Expression Object
	{
		[Address(RVA = "0x13D57B0", Offset = "0x13D57B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003D9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000087")]
	public virtual Type Type
	{
		[Address(RVA = "0x13D574C", Offset = "0x13D574C", Length = "0x64")]
		[Token(Token = "0x60003D8")]
		 get { } //Length: 100
	}

	[Address(RVA = "0x13D56B4", Offset = "0x13D56B4", Length = "0x90")]
	[Token(Token = "0x60003D6")]
	internal IndexExpression(Expression instance, PropertyInfo indexer, IReadOnlyList<Expression> arguments) { }

	[Address(RVA = "0x13D57C0", Offset = "0x13D57C0", Length = "0x28")]
	[Token(Token = "0x60003DD")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13D3E0C", Offset = "0x13D3E0C", Length = "0xA0")]
	[Token(Token = "0x60003DC")]
	public override int get_ArgumentCount() { }

	[Address(RVA = "0x13D57B8", Offset = "0x13D57B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003DA")]
	public PropertyInfo get_Indexer() { }

	[Address(RVA = "0x13D5744", Offset = "0x13D5744", Length = "0x8")]
	[Token(Token = "0x60003D7")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13D57B0", Offset = "0x13D57B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003D9")]
	public Expression get_Object() { }

	[Address(RVA = "0x13D574C", Offset = "0x13D574C", Length = "0x64")]
	[Token(Token = "0x60003D8")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13D3EAC", Offset = "0x13D3EAC", Length = "0xA8")]
	[Token(Token = "0x60003DB")]
	public override Expression GetArgument(int index) { }

	[Address(RVA = "0x13D4CAC", Offset = "0x13D4CAC", Length = "0x7C")]
	[Token(Token = "0x60003DE")]
	internal Expression Rewrite(Expression instance, Expression[] arguments) { }

}

