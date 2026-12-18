namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(TypeBinaryExpressionProxy))]
[Token(Token = "0x20000C1")]
public sealed class TypeBinaryExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001D0")]
	private readonly ExpressionType <NodeType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001D1")]
	private readonly Expression <Expression>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001D2")]
	private readonly Type <TypeOperand>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x1700012A")]
	public Expression Expression
	{
		[Address(RVA = "0x13D9458", Offset = "0x13D9458", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000546")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000129")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13D9450", Offset = "0x13D9450", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000545")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000128")]
	public virtual Type Type
	{
		[Address(RVA = "0x13D9420", Offset = "0x13D9420", Length = "0x30")]
		[Token(Token = "0x6000544")]
		 get { } //Length: 48
	}

	[Token(Token = "0x1700012B")]
	public Type TypeOperand
	{
		[Address(RVA = "0x13D9460", Offset = "0x13D9460", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000547")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D93A0", Offset = "0x13D93A0", Length = "0x80")]
	[Token(Token = "0x6000543")]
	internal TypeBinaryExpression(Expression expression, Type typeOperand, ExpressionType nodeType) { }

	[Address(RVA = "0x13D9468", Offset = "0x13D9468", Length = "0x28")]
	[Token(Token = "0x6000548")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13D9458", Offset = "0x13D9458", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000546")]
	public Expression get_Expression() { }

	[Address(RVA = "0x13D9450", Offset = "0x13D9450", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000545")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13D9420", Offset = "0x13D9420", Length = "0x30")]
	[Token(Token = "0x6000544")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13D9460", Offset = "0x13D9460", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000547")]
	public Type get_TypeOperand() { }

	[Address(RVA = "0x13D5250", Offset = "0x13D5250", Length = "0xBC")]
	[Token(Token = "0x6000549")]
	public TypeBinaryExpression Update(Expression expression) { }

}

