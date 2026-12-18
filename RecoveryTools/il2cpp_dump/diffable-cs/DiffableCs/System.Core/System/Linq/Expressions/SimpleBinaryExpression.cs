namespace System.Linq.Expressions;

[Token(Token = "0x2000046")]
internal class SimpleBinaryExpression : BinaryExpression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000D5")]
	private readonly ExpressionType <NodeType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000D6")]
	private readonly Type <Type>k__BackingField; //Field offset: 0x28

	[Token(Token = "0x1700004F")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13B3AF0", Offset = "0x13B3AF0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001AF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000050")]
	public virtual Type Type
	{
		[Address(RVA = "0x13B3AF8", Offset = "0x13B3AF8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001B0")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13B3ABC", Offset = "0x13B3ABC", Length = "0x34")]
	[Token(Token = "0x60001AE")]
	internal SimpleBinaryExpression(ExpressionType nodeType, Expression left, Expression right, Type type) { }

	[Address(RVA = "0x13B3AF0", Offset = "0x13B3AF0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001AF")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13B3AF8", Offset = "0x13B3AF8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001B0")]
	public virtual Type get_Type() { }

}

