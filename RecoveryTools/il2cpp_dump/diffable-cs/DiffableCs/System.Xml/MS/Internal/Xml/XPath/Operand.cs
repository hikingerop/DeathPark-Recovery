namespace MS.Internal.Xml.XPath;

[Token(Token = "0x200027A")]
internal class Operand : AstNode
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E06")]
	private XPathResultType _type; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E07")]
	private object _val; //Field offset: 0x18

	[Token(Token = "0x170006A5")]
	public virtual XPathResultType ReturnType
	{
		[Address(RVA = "0x1600B5C", Offset = "0x1600B5C", Length = "0x8")]
		[Token(Token = "0x600198E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006A4")]
	public virtual AstType Type
	{
		[Address(RVA = "0x1600B54", Offset = "0x1600B54", Length = "0x8")]
		[Token(Token = "0x600198D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1600AE0", Offset = "0x1600AE0", Length = "0x30")]
	[Token(Token = "0x600198B")]
	public Operand(string val) { }

	[Address(RVA = "0x1600B10", Offset = "0x1600B10", Length = "0x44")]
	[Token(Token = "0x600198C")]
	public Operand(double val) { }

	[Address(RVA = "0x1600B5C", Offset = "0x1600B5C", Length = "0x8")]
	[Token(Token = "0x600198E")]
	public virtual XPathResultType get_ReturnType() { }

	[Address(RVA = "0x1600B54", Offset = "0x1600B54", Length = "0x8")]
	[Token(Token = "0x600198D")]
	public virtual AstType get_Type() { }

}

