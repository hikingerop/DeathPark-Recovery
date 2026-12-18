namespace UnityEngine.UIElements.StyleSheets.Syntax;

[Token(Token = "0x20005DF")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class StyleSyntaxParser
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40015B4")]
	private List<Expression> m_ProcessExpressionList; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40015B5")]
	private Stack<Expression> m_ExpressionStack; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40015B6")]
	private Stack<ExpressionCombinator> m_CombinatorStack; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40015B7")]
	private Dictionary<String, Expression> m_ParsedExpressionCache; //Field offset: 0x28

	[Address(RVA = "0x1C0BCFC", Offset = "0x1C0BCFC", Length = "0x154")]
	[Token(Token = "0x60028E8")]
	public StyleSyntaxParser() { }

	[Address(RVA = "0x1C0B718", Offset = "0x1C0B718", Length = "0x40")]
	[Token(Token = "0x60028E4")]
	private static void EatSpace(StyleSyntaxTokenizer tokenizer) { }

	[Address(RVA = "0x1C0B704", Offset = "0x1C0B704", Length = "0x14")]
	[Token(Token = "0x60028E6")]
	private static bool IsCombinator(StyleSyntaxToken token) { }

	[Address(RVA = "0x1C0B02C", Offset = "0x1C0B02C", Length = "0x14")]
	[Token(Token = "0x60028E5")]
	private static bool IsExpressionEnd(StyleSyntaxToken token) { }

	[Address(RVA = "0x1C0BBBC", Offset = "0x1C0BBBC", Length = "0x18")]
	[Token(Token = "0x60028E7")]
	private static bool IsMultiplier(StyleSyntaxToken token) { }

	[Address(RVA = "0x1C09AB4", Offset = "0x1C09AB4", Length = "0x1BC")]
	[Token(Token = "0x60028D9")]
	public Expression Parse(string syntax) { }

	[Address(RVA = "0x1C0AC4C", Offset = "0x1C0AC4C", Length = "0x140")]
	[Token(Token = "0x60028DD")]
	private ExpressionCombinator ParseCombinatorType(StyleSyntaxTokenizer tokenizer) { }

	[Address(RVA = "0x1C0B040", Offset = "0x1C0B040", Length = "0x400")]
	[Token(Token = "0x60028DF")]
	private Expression ParseDataType(StyleSyntaxTokenizer tokenizer) { }

	[Address(RVA = "0x1C0A578", Offset = "0x1C0A578", Length = "0x288")]
	[Token(Token = "0x60028DA")]
	private Expression ParseExpression(StyleSyntaxTokenizer tokenizer) { }

	[Address(RVA = "0x1C0AA10", Offset = "0x1C0AA10", Length = "0x23C")]
	[Token(Token = "0x60028DE")]
	private Expression ParseGroup(StyleSyntaxTokenizer tokenizer) { }

	[Address(RVA = "0x1C0B54C", Offset = "0x1C0B54C", Length = "0x108")]
	[Token(Token = "0x60028E2")]
	private void ParseMultiplier(StyleSyntaxTokenizer tokenizer, ref ExpressionMultiplier multiplier) { }

	[Address(RVA = "0x1C0B758", Offset = "0x1C0B758", Length = "0x168")]
	[Token(Token = "0x60028E0")]
	private Expression ParseNonTerminalValue(string syntax) { }

	[Address(RVA = "0x1C0B8C0", Offset = "0x1C0B8C0", Length = "0x2FC")]
	[Token(Token = "0x60028E1")]
	private Expression ParseProperty(StyleSyntaxTokenizer tokenizer) { }

	[Address(RVA = "0x1C0BBD4", Offset = "0x1C0BBD4", Length = "0x128")]
	[Token(Token = "0x60028E3")]
	private void ParseRanges(StyleSyntaxTokenizer tokenizer, out int min, out int max) { }

	[Address(RVA = "0x1C0A8AC", Offset = "0x1C0A8AC", Length = "0x164")]
	[Token(Token = "0x60028DC")]
	private Expression ParseTerm(StyleSyntaxTokenizer tokenizer) { }

	[Address(RVA = "0x1C0AD8C", Offset = "0x1C0AD8C", Length = "0x2A0")]
	[Token(Token = "0x60028DB")]
	private void ProcessCombinatorStack() { }

}

