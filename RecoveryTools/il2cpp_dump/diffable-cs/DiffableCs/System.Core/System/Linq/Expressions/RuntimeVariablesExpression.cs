namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(RuntimeVariablesExpressionProxy))]
[Token(Token = "0x20000B9")]
public sealed class RuntimeVariablesExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001BF")]
	private readonly ReadOnlyCollection<ParameterExpression> <Variables>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x170000E0")]
	public ReadOnlyCollection<ParameterExpression> Variables
	{
		[Address(RVA = "0x13D9168", Offset = "0x13D9168", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004B2")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D9168", Offset = "0x13D9168", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004B2")]
	public ReadOnlyCollection<ParameterExpression> get_Variables() { }

}

