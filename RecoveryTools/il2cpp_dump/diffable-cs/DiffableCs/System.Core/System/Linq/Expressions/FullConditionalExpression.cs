namespace System.Linq.Expressions;

[Token(Token = "0x2000075")]
internal class FullConditionalExpression : ConditionalExpression
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000101")]
	private readonly Expression _false; //Field offset: 0x20

	[Address(RVA = "0x13CB3FC", Offset = "0x13CB3FC", Length = "0x24")]
	[Token(Token = "0x60002EB")]
	internal FullConditionalExpression(Expression test, Expression ifTrue, Expression ifFalse) { }

	[Address(RVA = "0x13CB5B0", Offset = "0x13CB5B0", Length = "0x8")]
	[Token(Token = "0x60002EC")]
	internal virtual Expression GetFalse() { }

}

