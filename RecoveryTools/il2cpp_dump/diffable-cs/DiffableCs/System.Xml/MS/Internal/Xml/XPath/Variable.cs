namespace MS.Internal.Xml.XPath;

[Token(Token = "0x200027E")]
internal class Variable : AstNode
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E1C")]
	private string _localname; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E1D")]
	private string _prefix; //Field offset: 0x18

	[Token(Token = "0x170006AB")]
	public virtual XPathResultType ReturnType
	{
		[Address(RVA = "0x1600CA8", Offset = "0x1600CA8", Length = "0x8")]
		[Token(Token = "0x6001998")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006AA")]
	public virtual AstType Type
	{
		[Address(RVA = "0x1600CA0", Offset = "0x1600CA0", Length = "0x8")]
		[Token(Token = "0x6001997")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1600C74", Offset = "0x1600C74", Length = "0x2C")]
	[Token(Token = "0x6001996")]
	public Variable(string name, string prefix) { }

	[Address(RVA = "0x1600CA8", Offset = "0x1600CA8", Length = "0x8")]
	[Token(Token = "0x6001998")]
	public virtual XPathResultType get_ReturnType() { }

	[Address(RVA = "0x1600CA0", Offset = "0x1600CA0", Length = "0x8")]
	[Token(Token = "0x6001997")]
	public virtual AstType get_Type() { }

}

