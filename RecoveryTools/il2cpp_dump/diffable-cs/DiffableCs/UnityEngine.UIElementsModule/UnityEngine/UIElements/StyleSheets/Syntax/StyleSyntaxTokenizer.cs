namespace UnityEngine.UIElements.StyleSheets.Syntax;

[Token(Token = "0x20005E2")]
internal class StyleSyntaxTokenizer
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40015D1")]
	private List<StyleSyntaxToken> m_Tokens; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40015D2")]
	private int m_CurrentTokenIndex; //Field offset: 0x18

	[Token(Token = "0x17000A8D")]
	public StyleSyntaxToken current
	{
		[Address(RVA = "0x1C0A800", Offset = "0x1C0A800", Length = "0xAC")]
		[Token(Token = "0x60028EC")]
		 get { } //Length: 172
	}

	[Address(RVA = "0x1C09C70", Offset = "0x1C09C70", Length = "0x84")]
	[Token(Token = "0x60028F4")]
	public StyleSyntaxTokenizer() { }

	[Address(RVA = "0x1C0A800", Offset = "0x1C0A800", Length = "0xAC")]
	[Token(Token = "0x60028EC")]
	public StyleSyntaxToken get_current() { }

	[Address(RVA = "0x1C0BE80", Offset = "0x1C0BE80", Length = "0x3C")]
	[Token(Token = "0x60028F3")]
	private static int GlobCharacter(string s, int index, char c) { }

	[Address(RVA = "0x1C0BEBC", Offset = "0x1C0BEBC", Length = "0x44")]
	[Token(Token = "0x60028F0")]
	private static bool IsNextCharacter(string s, int index, char c) { }

	[Address(RVA = "0x1C0BF60", Offset = "0x1C0BF60", Length = "0x9C")]
	[Token(Token = "0x60028F1")]
	private static bool IsNextLetterOrDash(string s, int index) { }

	[Address(RVA = "0x1C0BF00", Offset = "0x1C0BF00", Length = "0x60")]
	[Token(Token = "0x60028F2")]
	private static bool IsNextNumber(string s, int index) { }

	[Address(RVA = "0x1C0B440", Offset = "0x1C0B440", Length = "0x10C")]
	[Token(Token = "0x60028ED")]
	public StyleSyntaxToken MoveNext() { }

	[Address(RVA = "0x1C0B654", Offset = "0x1C0B654", Length = "0xB0")]
	[Token(Token = "0x60028EE")]
	public StyleSyntaxToken PeekNext() { }

	[Address(RVA = "0x1C09CF4", Offset = "0x1C09CF4", Length = "0x884")]
	[Token(Token = "0x60028EF")]
	public void Tokenize(string syntax) { }

}

