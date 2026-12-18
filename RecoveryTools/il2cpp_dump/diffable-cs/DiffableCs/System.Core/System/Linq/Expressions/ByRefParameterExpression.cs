namespace System.Linq.Expressions;

[Token(Token = "0x20000B6")]
internal sealed class ByRefParameterExpression : TypedParameterExpression
{

	[Address(RVA = "0x13D9098", Offset = "0x13D9098", Length = "0x28")]
	[Token(Token = "0x60004AC")]
	internal ByRefParameterExpression(Type type, string name) { }

	[Address(RVA = "0x13D9158", Offset = "0x13D9158", Length = "0x8")]
	[Token(Token = "0x60004AD")]
	internal virtual bool GetIsByRef() { }

}

