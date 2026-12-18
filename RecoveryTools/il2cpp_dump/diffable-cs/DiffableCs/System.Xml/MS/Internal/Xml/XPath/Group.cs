namespace MS.Internal.Xml.XPath;

[Token(Token = "0x2000279")]
internal class Group : AstNode
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E05")]
	private AstNode _groupNode; //Field offset: 0x10

	[Token(Token = "0x170006A3")]
	public virtual XPathResultType ReturnType
	{
		[Address(RVA = "0x1600AD8", Offset = "0x1600AD8", Length = "0x8")]
		[Token(Token = "0x600198A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006A2")]
	public virtual AstType Type
	{
		[Address(RVA = "0x1600AD0", Offset = "0x1600AD0", Length = "0x8")]
		[Token(Token = "0x6001989")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1600AA8", Offset = "0x1600AA8", Length = "0x28")]
	[Token(Token = "0x6001988")]
	public Group(AstNode groupNode) { }

	[Address(RVA = "0x1600AD8", Offset = "0x1600AD8", Length = "0x8")]
	[Token(Token = "0x600198A")]
	public virtual XPathResultType get_ReturnType() { }

	[Address(RVA = "0x1600AD0", Offset = "0x1600AD0", Length = "0x8")]
	[Token(Token = "0x6001989")]
	public virtual AstType get_Type() { }

}

