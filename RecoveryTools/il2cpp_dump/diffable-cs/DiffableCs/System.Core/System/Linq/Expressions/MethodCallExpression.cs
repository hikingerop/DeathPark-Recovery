namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(MethodCallExpressionProxy))]
[Token(Token = "0x20000A3")]
public class MethodCallExpression : Expression, IArgumentProvider
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001A0")]
	private readonly MethodInfo <Method>k__BackingField; //Field offset: 0x10

	[ExcludeFromCodeCoverage]
	[Token(Token = "0x170000C8")]
	public override int ArgumentCount
	{
		[Address(RVA = "0x13D6CC8", Offset = "0x13D6CC8", Length = "0x28")]
		[Token(Token = "0x6000465")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170000C6")]
	public MethodInfo Method
	{
		[Address(RVA = "0x13D6C48", Offset = "0x13D6C48", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000460")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000C4")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13D6C20", Offset = "0x13D6C20", Length = "0x8")]
		[Token(Token = "0x600045E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000C7")]
	public Expression Object
	{
		[Address(RVA = "0x13D2DAC", Offset = "0x13D2DAC", Length = "0xC")]
		[Token(Token = "0x6000461")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170000C5")]
	public virtual Type Type
	{
		[Address(RVA = "0x13D6C28", Offset = "0x13D6C28", Length = "0x20")]
		[Token(Token = "0x600045F")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x13D6BAC", Offset = "0x13D6BAC", Length = "0x6C")]
	[Token(Token = "0x600045C")]
	internal MethodCallExpression(MethodInfo method) { }

	[Address(RVA = "0x13D6C50", Offset = "0x13D6C50", Length = "0x28")]
	[Token(Token = "0x6000462")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13D6CC8", Offset = "0x13D6CC8", Length = "0x28")]
	[Token(Token = "0x6000465")]
	public override int get_ArgumentCount() { }

	[Address(RVA = "0x13D6C48", Offset = "0x13D6C48", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000460")]
	public MethodInfo get_Method() { }

	[Address(RVA = "0x13D6C20", Offset = "0x13D6C20", Length = "0x8")]
	[Token(Token = "0x600045E")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13D2DAC", Offset = "0x13D2DAC", Length = "0xC")]
	[Token(Token = "0x6000461")]
	public Expression get_Object() { }

	[Address(RVA = "0x13D6C28", Offset = "0x13D6C28", Length = "0x20")]
	[Token(Token = "0x600045F")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13D6CA0", Offset = "0x13D6CA0", Length = "0x28")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x6000464")]
	public override Expression GetArgument(int index) { }

	[Address(RVA = "0x13D6C18", Offset = "0x13D6C18", Length = "0x8")]
	[Token(Token = "0x600045D")]
	internal override Expression GetInstance() { }

	[Address(RVA = "0x13D6C78", Offset = "0x13D6C78", Length = "0x28")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x6000463")]
	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

}

