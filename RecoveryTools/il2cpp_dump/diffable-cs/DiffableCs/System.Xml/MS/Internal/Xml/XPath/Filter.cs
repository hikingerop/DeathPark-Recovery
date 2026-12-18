namespace MS.Internal.Xml.XPath;

[Token(Token = "0x2000276")]
internal class Filter : AstNode
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DE1")]
	private AstNode _input; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000DE2")]
	private AstNode _condition; //Field offset: 0x18

	[Token(Token = "0x1700069F")]
	public virtual XPathResultType ReturnType
	{
		[Address(RVA = "0x160078C", Offset = "0x160078C", Length = "0x8")]
		[Token(Token = "0x6001981")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700069E")]
	public virtual AstType Type
	{
		[Address(RVA = "0x1600784", Offset = "0x1600784", Length = "0x8")]
		[Token(Token = "0x6001980")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1600758", Offset = "0x1600758", Length = "0x2C")]
	[Token(Token = "0x600197F")]
	public Filter(AstNode input, AstNode condition) { }

	[Address(RVA = "0x160078C", Offset = "0x160078C", Length = "0x8")]
	[Token(Token = "0x6001981")]
	public virtual XPathResultType get_ReturnType() { }

	[Address(RVA = "0x1600784", Offset = "0x1600784", Length = "0x8")]
	[Token(Token = "0x6001980")]
	public virtual AstType get_Type() { }

}

