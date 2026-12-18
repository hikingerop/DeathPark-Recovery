namespace UnityEngine.UIElements.StyleSheets.Syntax;

[Token(Token = "0x20005E1")]
internal struct StyleSyntaxToken
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40015CE")]
	public StyleSyntaxTokenType type; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40015CF")]
	public string text; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40015D0")]
	public int number; //Field offset: 0x10

	[Address(RVA = "0x1C0BE50", Offset = "0x1C0BE50", Length = "0x10")]
	[Token(Token = "0x60028E9")]
	public StyleSyntaxToken(StyleSyntaxTokenType t) { }

	[Address(RVA = "0x1C0BE60", Offset = "0x1C0BE60", Length = "0x10")]
	[Token(Token = "0x60028EA")]
	public StyleSyntaxToken(StyleSyntaxTokenType type, string text) { }

	[Address(RVA = "0x1C0BE70", Offset = "0x1C0BE70", Length = "0x10")]
	[Token(Token = "0x60028EB")]
	public StyleSyntaxToken(StyleSyntaxTokenType type, int number) { }

}

