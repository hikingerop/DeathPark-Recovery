namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(NewArrayExpressionProxy))]
[Token(Token = "0x20000B1")]
public class NewArrayExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001B9")]
	private readonly Type <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001BA")]
	private readonly ReadOnlyCollection<Expression> <Expressions>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x170000D6")]
	public ReadOnlyCollection<Expression> Expressions
	{
		[Address(RVA = "0x13D89C4", Offset = "0x13D89C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600049B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000D5")]
	public virtual Type Type
	{
		[Address(RVA = "0x13D89BC", Offset = "0x13D89BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600049A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D88B4", Offset = "0x13D88B4", Length = "0x70")]
	[Token(Token = "0x6000498")]
	internal NewArrayExpression(Type type, ReadOnlyCollection<Expression> expressions) { }

	[Address(RVA = "0x13D89CC", Offset = "0x13D89CC", Length = "0x28")]
	[Token(Token = "0x600049C")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13D89C4", Offset = "0x13D89C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600049B")]
	public ReadOnlyCollection<Expression> get_Expressions() { }

	[Address(RVA = "0x13D89BC", Offset = "0x13D89BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600049A")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13D8924", Offset = "0x13D8924", Length = "0x90")]
	[Token(Token = "0x6000499")]
	internal static NewArrayExpression Make(ExpressionType nodeType, Type type, ReadOnlyCollection<Expression> expressions) { }

	[Address(RVA = "0x13D4DF4", Offset = "0x13D4DF4", Length = "0x168")]
	[Token(Token = "0x600049D")]
	public NewArrayExpression Update(IEnumerable<Expression> expressions) { }

}

