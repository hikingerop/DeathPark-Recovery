namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(LabelExpressionProxy))]
[Token(Token = "0x200008D")]
public sealed class LabelExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400017F")]
	private readonly LabelTarget <Target>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000180")]
	private readonly Expression <DefaultValue>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000099")]
	public Expression DefaultValue
	{
		[Address(RVA = "0x13D65B4", Offset = "0x13D65B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000407")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000097")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13D65A4", Offset = "0x13D65A4", Length = "0x8")]
		[Token(Token = "0x6000405")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000098")]
	public LabelTarget Target
	{
		[Address(RVA = "0x13D65AC", Offset = "0x13D65AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000406")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000096")]
	public virtual Type Type
	{
		[Address(RVA = "0x13D658C", Offset = "0x13D658C", Length = "0x18")]
		[Token(Token = "0x6000404")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x13D651C", Offset = "0x13D651C", Length = "0x70")]
	[Token(Token = "0x6000403")]
	internal LabelExpression(LabelTarget label, Expression defaultValue) { }

	[Address(RVA = "0x13D65BC", Offset = "0x13D65BC", Length = "0x28")]
	[Token(Token = "0x6000408")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13D65B4", Offset = "0x13D65B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000407")]
	public Expression get_DefaultValue() { }

	[Address(RVA = "0x13D65A4", Offset = "0x13D65A4", Length = "0x8")]
	[Token(Token = "0x6000405")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13D65AC", Offset = "0x13D65AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000406")]
	public LabelTarget get_Target() { }

	[Address(RVA = "0x13D658C", Offset = "0x13D658C", Length = "0x18")]
	[Token(Token = "0x6000404")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13D49AC", Offset = "0x13D49AC", Length = "0x98")]
	[Token(Token = "0x6000409")]
	public LabelExpression Update(LabelTarget target, Expression defaultValue) { }

}

