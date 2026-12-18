namespace System.Linq.Expressions;

[Token(Token = "0x200006A")]
internal class ScopeExpression : BlockExpression
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000EC")]
	private IReadOnlyList<ParameterExpression> _variables; //Field offset: 0x10

	[Token(Token = "0x1700005E")]
	protected IReadOnlyList<ParameterExpression> VariablesList
	{
		[Address(RVA = "0x13CA2F8", Offset = "0x13CA2F8", Length = "0x8")]
		[Token(Token = "0x60002B1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13CA28C", Offset = "0x13CA28C", Length = "0x24")]
	[Token(Token = "0x60002AF")]
	internal ScopeExpression(IReadOnlyList<ParameterExpression> variables) { }

	[Address(RVA = "0x13CA2F8", Offset = "0x13CA2F8", Length = "0x8")]
	[Token(Token = "0x60002B1")]
	protected IReadOnlyList<ParameterExpression> get_VariablesList() { }

	[Address(RVA = "0x13CA2B0", Offset = "0x13CA2B0", Length = "0x48")]
	[Token(Token = "0x60002B0")]
	internal virtual ReadOnlyCollection<ParameterExpression> GetOrMakeVariables() { }

	[Address(RVA = "0x13CA300", Offset = "0x13CA300", Length = "0x94")]
	[Token(Token = "0x60002B2")]
	internal IReadOnlyList<ParameterExpression> ReuseOrValidateVariables(ReadOnlyCollection<ParameterExpression> variables) { }

}

