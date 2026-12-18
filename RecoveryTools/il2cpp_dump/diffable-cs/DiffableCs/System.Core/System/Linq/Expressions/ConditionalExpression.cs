namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(ConditionalExpressionProxy))]
[Token(Token = "0x2000074")]
public class ConditionalExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000FF")]
	private readonly Expression <Test>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000100")]
	private readonly Expression <IfTrue>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000070")]
	public Expression IfFalse
	{
		[Address(RVA = "0x13CB454", Offset = "0x13CB454", Length = "0xC")]
		[Token(Token = "0x60002E7")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700006F")]
	public Expression IfTrue
	{
		[Address(RVA = "0x13CB44C", Offset = "0x13CB44C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002E6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700006C")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13CB420", Offset = "0x13CB420", Length = "0x8")]
		[Token(Token = "0x60002E3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700006E")]
	public Expression Test
	{
		[Address(RVA = "0x13CB444", Offset = "0x13CB444", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002E5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700006D")]
	public virtual Type Type
	{
		[Address(RVA = "0x13CB428", Offset = "0x13CB428", Length = "0x1C")]
		[Token(Token = "0x60002E4")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x13CB18C", Offset = "0x13CB18C", Length = "0x70")]
	[Token(Token = "0x60002E1")]
	internal ConditionalExpression(Expression test, Expression ifTrue) { }

	[Address(RVA = "0x13CB4B8", Offset = "0x13CB4B8", Length = "0x24")]
	[Token(Token = "0x60002E9")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13CB454", Offset = "0x13CB454", Length = "0xC")]
	[Token(Token = "0x60002E7")]
	public Expression get_IfFalse() { }

	[Address(RVA = "0x13CB44C", Offset = "0x13CB44C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002E6")]
	public Expression get_IfTrue() { }

	[Address(RVA = "0x13CB420", Offset = "0x13CB420", Length = "0x8")]
	[Token(Token = "0x60002E3")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13CB444", Offset = "0x13CB444", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002E5")]
	public Expression get_Test() { }

	[Address(RVA = "0x13CB428", Offset = "0x13CB428", Length = "0x1C")]
	[Token(Token = "0x60002E4")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13CB460", Offset = "0x13CB460", Length = "0x58")]
	[Token(Token = "0x60002E8")]
	internal override Expression GetFalse() { }

	[Address(RVA = "0x13CB1FC", Offset = "0x13CB1FC", Length = "0x1D8")]
	[Token(Token = "0x60002E2")]
	internal static ConditionalExpression Make(Expression test, Expression ifTrue, Expression ifFalse, Type type) { }

	[Address(RVA = "0x13CB4DC", Offset = "0x13CB4DC", Length = "0xD4")]
	[Token(Token = "0x60002EA")]
	public ConditionalExpression Update(Expression test, Expression ifTrue, Expression ifFalse) { }

}

