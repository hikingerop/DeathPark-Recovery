namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(MemberExpressionProxy))]
[Token(Token = "0x200009D")]
public class MemberExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000199")]
	private readonly Expression <Expression>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x170000BC")]
	public Expression Expression
	{
		[Address(RVA = "0x13D6958", Offset = "0x13D6958", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600044A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000BB")]
	public MemberInfo Member
	{
		[Address(RVA = "0x13D2A98", Offset = "0x13D2A98", Length = "0xC")]
		[Token(Token = "0x6000449")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170000BD")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13D6AE4", Offset = "0x13D6AE4", Length = "0x8")]
		[Token(Token = "0x600044E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D6960", Offset = "0x13D6960", Length = "0x6C")]
	[Token(Token = "0x600044B")]
	internal MemberExpression(Expression expression) { }

	[Address(RVA = "0x13D6B14", Offset = "0x13D6B14", Length = "0x28")]
	[Token(Token = "0x6000450")]
	protected private virtual Expression Accept(ExpressionVisitor visitor) { }

	[Address(RVA = "0x13D6958", Offset = "0x13D6958", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600044A")]
	public Expression get_Expression() { }

	[Address(RVA = "0x13D2A98", Offset = "0x13D2A98", Length = "0xC")]
	[Token(Token = "0x6000449")]
	public MemberInfo get_Member() { }

	[Address(RVA = "0x13D6AE4", Offset = "0x13D6AE4", Length = "0x8")]
	[Token(Token = "0x600044E")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13D6AEC", Offset = "0x13D6AEC", Length = "0x28")]
	[ExcludeFromCodeCoverage]
	[Token(Token = "0x600044F")]
	internal override MemberInfo GetMember() { }

	[Address(RVA = "0x13D69CC", Offset = "0x13D69CC", Length = "0x68")]
	[Token(Token = "0x600044C")]
	internal static PropertyExpression Make(Expression expression, PropertyInfo property) { }

	[Address(RVA = "0x13D6A58", Offset = "0x13D6A58", Length = "0x68")]
	[Token(Token = "0x600044D")]
	internal static FieldExpression Make(Expression expression, FieldInfo field) { }

	[Address(RVA = "0x13D4BA4", Offset = "0x13D4BA4", Length = "0x94")]
	[Token(Token = "0x6000451")]
	public MemberExpression Update(Expression expression) { }

}

