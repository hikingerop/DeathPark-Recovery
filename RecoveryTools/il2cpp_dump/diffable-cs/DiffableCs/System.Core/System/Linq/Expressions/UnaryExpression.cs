namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(UnaryExpressionProxy))]
[Token(Token = "0x20000C2")]
public sealed class UnaryExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001D3")]
	private readonly Type <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001D4")]
	private readonly ExpressionType <NodeType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001D5")]
	private readonly Expression <Operand>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001D6")]
	private readonly MethodInfo <Method>k__BackingField; //Field offset: 0x28

	[Token(Token = "0x17000132")]
	public virtual bool CanReduce
	{
		[Address(RVA = "0x13D980C", Offset = "0x13D980C", Length = "0x24")]
		[Token(Token = "0x6000552")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000130")]
	public bool IsLifted
	{
		[Address(RVA = "0x13D9538", Offset = "0x13D9538", Length = "0x220")]
		[Token(Token = "0x600054F")]
		 get { } //Length: 544
	}

	[Token(Token = "0x17000131")]
	public bool IsLiftedToNull
	{
		[Address(RVA = "0x13D9758", Offset = "0x13D9758", Length = "0x8C")]
		[Token(Token = "0x6000550")]
		 get { } //Length: 140
	}

	[Token(Token = "0x17000133")]
	private bool IsPrefix
	{
		[Address(RVA = "0x13DA61C", Offset = "0x13DA61C", Length = "0x44")]
		[Token(Token = "0x6000554")]
		private get { } //Length: 68
	}

	[Token(Token = "0x1700012F")]
	public MethodInfo Method
	{
		[Address(RVA = "0x13D9530", Offset = "0x13D9530", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600054E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700012D")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13D9520", Offset = "0x13D9520", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600054C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700012E")]
	public Expression Operand
	{
		[Address(RVA = "0x13D9528", Offset = "0x13D9528", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600054D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700012C")]
	public virtual Type Type
	{
		[Address(RVA = "0x13D9518", Offset = "0x13D9518", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600054B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D9490", Offset = "0x13D9490", Length = "0x88")]
	[Token(Token = "0x600054A")]
	internal UnaryExpression(ExpressionType nodeType, Expression expression, Type type, MethodInfo method) { }

	[Address(RVA = "0x13D97E4", Offset = "0x13D97E4", Length = "0x28")]
	[Token(Token = "0x6000551")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13DA660", Offset = "0x13DA660", Length = "0xCC")]
	[Token(Token = "0x6000555")]
	private UnaryExpression FunctionalOp(Expression operand) { }

	[Address(RVA = "0x13D980C", Offset = "0x13D980C", Length = "0x24")]
	[Token(Token = "0x6000552")]
	public virtual bool get_CanReduce() { }

	[Address(RVA = "0x13D9538", Offset = "0x13D9538", Length = "0x220")]
	[Token(Token = "0x600054F")]
	public bool get_IsLifted() { }

	[Address(RVA = "0x13D9758", Offset = "0x13D9758", Length = "0x8C")]
	[Token(Token = "0x6000550")]
	public bool get_IsLiftedToNull() { }

	[Address(RVA = "0x13DA61C", Offset = "0x13DA61C", Length = "0x44")]
	[Token(Token = "0x6000554")]
	private bool get_IsPrefix() { }

	[Address(RVA = "0x13D9530", Offset = "0x13D9530", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600054E")]
	public MethodInfo get_Method() { }

	[Address(RVA = "0x13D9520", Offset = "0x13D9520", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600054C")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13D9528", Offset = "0x13D9528", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600054D")]
	public Expression get_Operand() { }

	[Address(RVA = "0x13D9518", Offset = "0x13D9518", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600054B")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13D9830", Offset = "0x13D9830", Length = "0x70")]
	[Token(Token = "0x6000553")]
	public virtual Expression Reduce() { }

	[Address(RVA = "0x13D98A0", Offset = "0x13D98A0", Length = "0x5D8")]
	[Token(Token = "0x6000558")]
	private Expression ReduceIndex() { }

	[Address(RVA = "0x13D9E78", Offset = "0x13D9E78", Length = "0x4E4")]
	[Token(Token = "0x6000557")]
	private Expression ReduceMember() { }

	[Address(RVA = "0x13DA35C", Offset = "0x13DA35C", Length = "0x2C0")]
	[Token(Token = "0x6000556")]
	private Expression ReduceVariable() { }

	[Address(RVA = "0x13D5348", Offset = "0x13D5348", Length = "0xC0")]
	[Token(Token = "0x6000559")]
	public UnaryExpression Update(Expression operand) { }

}

