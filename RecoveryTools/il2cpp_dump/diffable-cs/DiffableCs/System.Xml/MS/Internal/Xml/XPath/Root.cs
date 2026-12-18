namespace MS.Internal.Xml.XPath;

[Token(Token = "0x200027D")]
internal class Root : AstNode
{

	[Token(Token = "0x170006A9")]
	public virtual XPathResultType ReturnType
	{
		[Address(RVA = "0x1600C6C", Offset = "0x1600C6C", Length = "0x8")]
		[Token(Token = "0x6001995")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006A8")]
	public virtual AstType Type
	{
		[Address(RVA = "0x1600C64", Offset = "0x1600C64", Length = "0x8")]
		[Token(Token = "0x6001994")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1600C5C", Offset = "0x1600C5C", Length = "0x8")]
	[Token(Token = "0x6001993")]
	public Root() { }

	[Address(RVA = "0x1600C6C", Offset = "0x1600C6C", Length = "0x8")]
	[Token(Token = "0x6001995")]
	public virtual XPathResultType get_ReturnType() { }

	[Address(RVA = "0x1600C64", Offset = "0x1600C64", Length = "0x8")]
	[Token(Token = "0x6001994")]
	public virtual AstType get_Type() { }

}

