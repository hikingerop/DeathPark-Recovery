namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(GotoExpressionProxy))]
[Token(Token = "0x2000081")]
public sealed class GotoExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000166")]
	private readonly Type <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000167")]
	private readonly Expression <Value>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000168")]
	private readonly LabelTarget <Target>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000169")]
	private readonly GotoExpressionKind <Kind>k__BackingField; //Field offset: 0x28

	[Token(Token = "0x17000083")]
	public GotoExpressionKind Kind
	{
		[Address(RVA = "0x13D5688", Offset = "0x13D5688", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003CF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000080")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13D5670", Offset = "0x13D5670", Length = "0x8")]
		[Token(Token = "0x60003CC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000082")]
	public LabelTarget Target
	{
		[Address(RVA = "0x13D5680", Offset = "0x13D5680", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003CE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700007F")]
	public virtual Type Type
	{
		[Address(RVA = "0x13D5668", Offset = "0x13D5668", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003CB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000081")]
	public Expression Value
	{
		[Address(RVA = "0x13D5678", Offset = "0x13D5678", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003CD")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D55E0", Offset = "0x13D55E0", Length = "0x88")]
	[Token(Token = "0x60003CA")]
	internal GotoExpression(GotoExpressionKind kind, LabelTarget target, Expression value, Type type) { }

	[Address(RVA = "0x13D5690", Offset = "0x13D5690", Length = "0x24")]
	[Token(Token = "0x60003D0")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13D5688", Offset = "0x13D5688", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003CF")]
	public GotoExpressionKind get_Kind() { }

	[Address(RVA = "0x13D5670", Offset = "0x13D5670", Length = "0x8")]
	[Token(Token = "0x60003CC")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13D5680", Offset = "0x13D5680", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003CE")]
	public LabelTarget get_Target() { }

	[Address(RVA = "0x13D5668", Offset = "0x13D5668", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003CB")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13D5678", Offset = "0x13D5678", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003CD")]
	public Expression get_Value() { }

	[Address(RVA = "0x13D480C", Offset = "0x13D480C", Length = "0xBC")]
	[Token(Token = "0x60003D1")]
	public GotoExpression Update(LabelTarget target, Expression value) { }

}

