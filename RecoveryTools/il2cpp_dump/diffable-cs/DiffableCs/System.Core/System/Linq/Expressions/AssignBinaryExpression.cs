namespace System.Linq.Expressions;

[Token(Token = "0x2000043")]
internal class AssignBinaryExpression : BinaryExpression
{

	[Token(Token = "0x1700004C")]
	public virtual ExpressionType NodeType
	{
		[Address(RVA = "0x13B39D4", Offset = "0x13B39D4", Length = "0x8")]
		[Token(Token = "0x60001A7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700004B")]
	public virtual Type Type
	{
		[Address(RVA = "0x13B39B8", Offset = "0x13B39B8", Length = "0x1C")]
		[Token(Token = "0x60001A6")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x13B39B4", Offset = "0x13B39B4", Length = "0x4")]
	[Token(Token = "0x60001A5")]
	internal AssignBinaryExpression(Expression left, Expression right) { }

	[Address(RVA = "0x13B39D4", Offset = "0x13B39D4", Length = "0x8")]
	[Token(Token = "0x60001A7")]
	public virtual ExpressionType get_NodeType() { }

	[Address(RVA = "0x13B39B8", Offset = "0x13B39B8", Length = "0x1C")]
	[Token(Token = "0x60001A6")]
	public virtual Type get_Type() { }

}

