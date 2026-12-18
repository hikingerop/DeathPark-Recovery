namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(BlockExpressionProxy))]
[Token(Token = "0x2000064")]
public class BlockExpression : Expression
{

	[ExcludeFromCodeCoverage]
	[Token(Token = "0x17000058")]
	internal override int ExpressionCount
	{
		[Address(RVA = "0x13C9788", Offset = "0x13C9788", Length = "0x28")]
		[Token(Token = "0x6000291")]
		internal get { } //Length: 40
	}

	[Token(Token = "0x17000054")]
	public ReadOnlyCollection<Expression> Expressions
	{
		[Address(RVA = "0x13C9680", Offset = "0x13C9680", Length = "0xC")]
		[Token(Token = "0x600028A")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000056")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13C9718", Offset = "0x13C9718", Length = "0x8")]
		[Token(Token = "0x600028E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000057")]
	public virtual Type Type
	{
		[Address(RVA = "0x13C9720", Offset = "0x13C9720", Length = "0x40")]
		[Token(Token = "0x600028F")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000055")]
	public ReadOnlyCollection<ParameterExpression> Variables
	{
		[Address(RVA = "0x13C968C", Offset = "0x13C968C", Length = "0x10")]
		[Token(Token = "0x600028B")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x13C969C", Offset = "0x13C969C", Length = "0x58")]
	[Token(Token = "0x600028C")]
	internal BlockExpression() { }

	[Address(RVA = "0x13C96F4", Offset = "0x13C96F4", Length = "0x24")]
	[Token(Token = "0x600028D")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13C9788", Offset = "0x13C9788", Length = "0x28")]
	[Token(Token = "0x6000291")]
	internal override int get_ExpressionCount() { }

	[Address(RVA = "0x13C9680", Offset = "0x13C9680", Length = "0xC")]
	[Token(Token = "0x600028A")]
	public ReadOnlyCollection<Expression> get_Expressions() { }

	[Address(RVA = "0x13C9718", Offset = "0x13C9718", Length = "0x8")]
	[Token(Token = "0x600028E")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13C9720", Offset = "0x13C9720", Length = "0x40")]
	[Token(Token = "0x600028F")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13C968C", Offset = "0x13C968C", Length = "0x10")]
	[Token(Token = "0x600028B")]
	public ReadOnlyCollection<ParameterExpression> get_Variables() { }

	[Address(RVA = "0x13C9760", Offset = "0x13C9760", Length = "0x28")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x6000290")]
	internal override Expression GetExpression(int index) { }

	[Address(RVA = "0x13C97B0", Offset = "0x13C97B0", Length = "0x28")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x6000292")]
	internal override ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	[Address(RVA = "0x13C97D8", Offset = "0x13C97D8", Length = "0x58")]
	[Token(Token = "0x6000293")]
	internal override ReadOnlyCollection<ParameterExpression> GetOrMakeVariables() { }

	[Address(RVA = "0x13C9858", Offset = "0x13C9858", Length = "0x140")]
	[Token(Token = "0x6000295")]
	internal static ReadOnlyCollection<Expression> ReturnReadOnlyExpressions(BlockExpression provider, ref object collection) { }

	[Address(RVA = "0x13C9830", Offset = "0x13C9830", Length = "0x28")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x6000294")]
	internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }

}

