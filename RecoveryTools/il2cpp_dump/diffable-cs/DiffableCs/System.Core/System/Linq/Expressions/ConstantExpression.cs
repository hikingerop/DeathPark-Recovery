namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(ConstantExpressionProxy))]
[Token(Token = "0x2000077")]
public class ConstantExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000103")]
	private readonly object <Value>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000073")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13CB66C", Offset = "0x13CB66C", Length = "0x8")]
		[Token(Token = "0x60002F1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000072")]
	public virtual Type Type
	{
		[Address(RVA = "0x13CB62C", Offset = "0x13CB62C", Length = "0x40")]
		[Token(Token = "0x60002F0")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000074")]
	public object Value
	{
		[Address(RVA = "0x13CB674", Offset = "0x13CB674", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002F2")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13CB5C0", Offset = "0x13CB5C0", Length = "0x6C")]
	[Token(Token = "0x60002EF")]
	internal ConstantExpression(object value) { }

	[Address(RVA = "0x13CB67C", Offset = "0x13CB67C", Length = "0x24")]
	[Token(Token = "0x60002F3")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13CB66C", Offset = "0x13CB66C", Length = "0x8")]
	[Token(Token = "0x60002F1")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13CB62C", Offset = "0x13CB62C", Length = "0x40")]
	[Token(Token = "0x60002F0")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13CB674", Offset = "0x13CB674", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002F2")]
	public object get_Value() { }

}

