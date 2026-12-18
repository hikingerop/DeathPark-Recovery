namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(InvocationExpressionProxy))]
[Token(Token = "0x2000085")]
public class InvocationExpression : Expression, IArgumentProvider
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400016D")]
	private readonly Type <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400016E")]
	private readonly Expression <Expression>k__BackingField; //Field offset: 0x18

	[ExcludeFromCodeCoverage]
	[Token(Token = "0x1700008E")]
	public override int ArgumentCount
	{
		[Address(RVA = "0x13D5898", Offset = "0x13D5898", Length = "0x28")]
		[Token(Token = "0x60003E4")]
		 get { } //Length: 40
	}

	[Token(Token = "0x1700008D")]
	public Expression Expression
	{
		[Address(RVA = "0x13D5868", Offset = "0x13D5868", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003E2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700008C")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13D5860", Offset = "0x13D5860", Length = "0x8")]
		[Token(Token = "0x60003E1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700008B")]
	public virtual Type Type
	{
		[Address(RVA = "0x13D5858", Offset = "0x13D5858", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003E0")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D57E8", Offset = "0x13D57E8", Length = "0x70")]
	[Token(Token = "0x60003DF")]
	internal InvocationExpression(Expression expression, Type returnType) { }

	[Address(RVA = "0x13D58C0", Offset = "0x13D58C0", Length = "0x24")]
	[Token(Token = "0x60003E5")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13D5898", Offset = "0x13D5898", Length = "0x28")]
	[Token(Token = "0x60003E4")]
	public override int get_ArgumentCount() { }

	[Address(RVA = "0x13D5868", Offset = "0x13D5868", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003E2")]
	public Expression get_Expression() { }

	[Address(RVA = "0x13D5860", Offset = "0x13D5860", Length = "0x8")]
	[Token(Token = "0x60003E1")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13D5858", Offset = "0x13D5858", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003E0")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13D5870", Offset = "0x13D5870", Length = "0x28")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x60003E3")]
	public override Expression GetArgument(int index) { }

	[Address(RVA = "0x13D58E4", Offset = "0x13D58E4", Length = "0x28")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x60003E6")]
	internal override InvocationExpression Rewrite(Expression lambda, Expression[] arguments) { }

}

