namespace UnityEngine.UIElements.StyleSheets;

[Token(Token = "0x20005CD")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal static class StyleSheetCache
{
	[Token(Token = "0x20005CE")]
	private struct SheetHandleKey
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400156F")]
		public readonly int sheetInstanceID; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4001570")]
		public readonly int index; //Field offset: 0x4

		[Address(RVA = "0x1C060B0", Offset = "0x1C060B0", Length = "0x34")]
		[Token(Token = "0x6002893")]
		public SheetHandleKey(StyleSheet sheet, int index) { }

	}

	[Token(Token = "0x20005CF")]
	private class SheetHandleKeyComparer : IEqualityComparer<SheetHandleKey>
	{

		[Address(RVA = "0x1C06388", Offset = "0x1C06388", Length = "0x8")]
		[Token(Token = "0x6002896")]
		public SheetHandleKeyComparer() { }

		[Address(RVA = "0x1C06390", Offset = "0x1C06390", Length = "0xC")]
		[Token(Token = "0x6002894")]
		public override bool Equals(SheetHandleKey x, SheetHandleKey y) { }

		[Address(RVA = "0x1C0639C", Offset = "0x1C0639C", Length = "0x3C")]
		[Token(Token = "0x6002895")]
		public override int GetHashCode(SheetHandleKey key) { }

	}

	[Token(Token = "0x400156D")]
	private static SheetHandleKeyComparer s_Comparer; //Field offset: 0x0
	[Token(Token = "0x400156E")]
	private static Dictionary<SheetHandleKey, StylePropertyId[]> s_RulePropertyIdsCache; //Field offset: 0x8

	[Address(RVA = "0x1C062B8", Offset = "0x1C062B8", Length = "0xD0")]
	[Token(Token = "0x6002892")]
	private static StyleSheetCache() { }

	[Address(RVA = "0x1C060E4", Offset = "0x1C060E4", Length = "0xF4")]
	[Token(Token = "0x6002891")]
	private static StylePropertyId GetPropertyId(StyleRule rule, int index) { }

	[Address(RVA = "0x1C00B54", Offset = "0x1C00B54", Length = "0x1C4")]
	[Token(Token = "0x600288F")]
	internal static StylePropertyId[] GetPropertyIds(StyleSheet sheet, int ruleIndex) { }

	[Address(RVA = "0x1C061D8", Offset = "0x1C061D8", Length = "0xE0")]
	[Token(Token = "0x6002890")]
	internal static StylePropertyId[] GetPropertyIds(StyleRule rule) { }

}

