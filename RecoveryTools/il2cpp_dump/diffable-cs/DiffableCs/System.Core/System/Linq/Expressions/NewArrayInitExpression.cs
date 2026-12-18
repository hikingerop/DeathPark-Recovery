namespace System.Linq.Expressions;

[Token(Token = "0x20000B2")]
internal sealed class NewArrayInitExpression : NewArrayExpression
{

	[Token(Token = "0x170000D7")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13D89F4", Offset = "0x13D89F4", Length = "0x8")]
		[Token(Token = "0x600049F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D89B4", Offset = "0x13D89B4", Length = "0x4")]
	[Token(Token = "0x600049E")]
	internal NewArrayInitExpression(Type type, ReadOnlyCollection<Expression> expressions) { }

	[Address(RVA = "0x13D89F4", Offset = "0x13D89F4", Length = "0x8")]
	[Token(Token = "0x600049F")]
	public virtual ExpressionType get_NodeType() { }

}

