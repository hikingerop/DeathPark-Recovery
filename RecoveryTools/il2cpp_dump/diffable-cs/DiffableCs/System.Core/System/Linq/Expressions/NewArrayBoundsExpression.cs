namespace System.Linq.Expressions;

[Token(Token = "0x20000B3")]
internal sealed class NewArrayBoundsExpression : NewArrayExpression
{

	[Token(Token = "0x170000D8")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13D89FC", Offset = "0x13D89FC", Length = "0x8")]
		[Token(Token = "0x60004A1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D89B8", Offset = "0x13D89B8", Length = "0x4")]
	[Token(Token = "0x60004A0")]
	internal NewArrayBoundsExpression(Type type, ReadOnlyCollection<Expression> expressions) { }

	[Address(RVA = "0x13D89FC", Offset = "0x13D89FC", Length = "0x8")]
	[Token(Token = "0x60004A1")]
	public virtual ExpressionType get_NodeType() { }

}

