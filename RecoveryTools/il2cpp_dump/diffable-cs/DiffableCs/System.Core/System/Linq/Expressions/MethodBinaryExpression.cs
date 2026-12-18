namespace System.Linq.Expressions;

[Token(Token = "0x2000047")]
internal class MethodBinaryExpression : SimpleBinaryExpression
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000D7")]
	private readonly MethodInfo _method; //Field offset: 0x30

	[Address(RVA = "0x13B3A74", Offset = "0x13B3A74", Length = "0x40")]
	[Token(Token = "0x60001B1")]
	internal MethodBinaryExpression(ExpressionType nodeType, Expression left, Expression right, Type type, MethodInfo method) { }

	[Address(RVA = "0x13B3B00", Offset = "0x13B3B00", Length = "0x8")]
	[Token(Token = "0x60001B2")]
	internal virtual MethodInfo GetMethod() { }

}

