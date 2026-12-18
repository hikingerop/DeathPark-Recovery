namespace System.Linq.Expressions;

[DebuggerTypeProxy(typeof(ListInitExpressionProxy))]
[Token(Token = "0x2000098")]
public sealed class ListInitExpression : Expression
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400018D")]
	private readonly NewExpression <NewExpression>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400018E")]
	private readonly ReadOnlyCollection<ElementInit> <Initializers>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x170000B2")]
	public ReadOnlyCollection<ElementInit> Initializers
	{
		[Address(RVA = "0x13D6830", Offset = "0x13D6830", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600043D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000B1")]
	public NewExpression NewExpression
	{
		[Address(RVA = "0x13D6828", Offset = "0x13D6828", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600043C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D6830", Offset = "0x13D6830", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600043D")]
	public ReadOnlyCollection<ElementInit> get_Initializers() { }

	[Address(RVA = "0x13D6828", Offset = "0x13D6828", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600043C")]
	public NewExpression get_NewExpression() { }

}

