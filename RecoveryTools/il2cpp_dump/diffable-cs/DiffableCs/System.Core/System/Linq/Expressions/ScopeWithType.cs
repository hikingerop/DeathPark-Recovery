namespace System.Linq.Expressions;

[Token(Token = "0x200006D")]
internal sealed class ScopeWithType : ScopeN
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000EF")]
	private readonly Type <Type>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000062")]
	public virtual Type Type
	{
		[Address(RVA = "0x13CA814", Offset = "0x13CA814", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60002C0")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13CA7DC", Offset = "0x13CA7DC", Length = "0x38")]
	[Token(Token = "0x60002BF")]
	internal ScopeWithType(IReadOnlyList<ParameterExpression> variables, IReadOnlyList<Expression> expressions, Type type) { }

	[Address(RVA = "0x13CA814", Offset = "0x13CA814", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60002C0")]
	public virtual Type get_Type() { }

	[Address(RVA = "0x13CA81C", Offset = "0x13CA81C", Length = "0xE8")]
	[Token(Token = "0x60002C1")]
	internal virtual BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }

}

