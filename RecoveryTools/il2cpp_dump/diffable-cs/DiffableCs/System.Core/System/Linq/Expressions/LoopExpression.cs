namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(LoopExpressionProxy))]
[Token(Token = "0x2000099")]
public sealed class LoopExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400018F")]
	private readonly Expression <Body>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000190")]
	private readonly LabelTarget <BreakLabel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000191")]
	private readonly LabelTarget <ContinueLabel>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x170000B5")]
	public Expression Body
	{
		[Address(RVA = "0x13D6900", Offset = "0x13D6900", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000441")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000B6")]
	public LabelTarget BreakLabel
	{
		[Address(RVA = "0x13D6908", Offset = "0x13D6908", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000442")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000B7")]
	public LabelTarget ContinueLabel
	{
		[Address(RVA = "0x13D6910", Offset = "0x13D6910", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000443")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000B4")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13D68F8", Offset = "0x13D68F8", Length = "0x8")]
		[Token(Token = "0x6000440")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000B3")]
	public virtual Type Type
	{
		[Address(RVA = "0x13D68B8", Offset = "0x13D68B8", Length = "0x40")]
		[Token(Token = "0x600043F")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x13D6838", Offset = "0x13D6838", Length = "0x80")]
	[Token(Token = "0x600043E")]
	internal LoopExpression(Expression body, LabelTarget break, LabelTarget continue) { }

	[Address(RVA = "0x13D6918", Offset = "0x13D6918", Length = "0x28")]
	[Token(Token = "0x6000444")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13D6900", Offset = "0x13D6900", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000441")]
	public Expression get_Body() { }

	[Address(RVA = "0x13D6908", Offset = "0x13D6908", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000442")]
	public LabelTarget get_BreakLabel() { }

	[Address(RVA = "0x13D6910", Offset = "0x13D6910", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000443")]
	public LabelTarget get_ContinueLabel() { }

	[Address(RVA = "0x13D68F8", Offset = "0x13D68F8", Length = "0x8")]
	[Token(Token = "0x6000440")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13D68B8", Offset = "0x13D68B8", Length = "0x40")]
	[Token(Token = "0x600043F")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13D4AC8", Offset = "0x13D4AC8", Length = "0xAC")]
	[Token(Token = "0x6000445")]
	public LoopExpression Update(LabelTarget breakLabel, LabelTarget continueLabel, Expression body) { }

}

