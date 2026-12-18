namespace UnityEngine.UIElements.StyleSheets;

[Token(Token = "0x20005CB")]
internal static class StyleSelectorHelper
{
	[Token(Token = "0x20005CC")]
	private struct SelectorWorkItem
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400156B")]
		public OrderedSelectorType type; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400156C")]
		public string input; //Field offset: 0x8

		[Address(RVA = "0x1C060A4", Offset = "0x1C060A4", Length = "0xC")]
		[Token(Token = "0x600288E")]
		public SelectorWorkItem(OrderedSelectorType type, string input) { }

	}


	[Address(RVA = "0x1C059A4", Offset = "0x1C059A4", Length = "0xE8")]
	[Token(Token = "0x600288C")]
	private static void FastLookup(IDictionary<String, StyleComplexSelector> table, List<SelectorMatchRecord> matchedSelectors, StyleMatchingContext context, string input, ref SelectorMatchRecord record) { }

	[Address(RVA = "0x1C05A8C", Offset = "0x1C05A8C", Length = "0x618")]
	[Token(Token = "0x600288D")]
	public static void FindMatches(StyleMatchingContext context, List<SelectorMatchRecord> matchedSelectors, int parentSheetIndex) { }

	[Address(RVA = "0x1C05410", Offset = "0x1C05410", Length = "0x2DC")]
	[Token(Token = "0x6002889")]
	public static MatchResultInfo MatchesSelector(VisualElement element, StyleSelector selector) { }

	[Address(RVA = "0x1C056EC", Offset = "0x1C056EC", Length = "0x1E0")]
	[Token(Token = "0x600288A")]
	public static bool MatchRightToLeft(VisualElement element, StyleComplexSelector complexSelector, Action<VisualElement, MatchResultInfo> processResult) { }

	[Address(RVA = "0x1C058CC", Offset = "0x1C058CC", Length = "0xD8")]
	[Token(Token = "0x600288B")]
	private static void TestSelectorLinkedList(StyleComplexSelector currentComplexSelector, List<SelectorMatchRecord> matchedSelectors, StyleMatchingContext context, ref SelectorMatchRecord record) { }

}

