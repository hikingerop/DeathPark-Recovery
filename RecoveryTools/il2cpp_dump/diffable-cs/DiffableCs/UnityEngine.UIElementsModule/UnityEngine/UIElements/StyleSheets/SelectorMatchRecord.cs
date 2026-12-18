namespace UnityEngine.UIElements.StyleSheets;

[Token(Token = "0x20005CA")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal struct SelectorMatchRecord
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001568")]
	public StyleSheet sheet; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4001569")]
	public int styleSheetIndexInStack; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400156A")]
	public StyleComplexSelector complexSelector; //Field offset: 0x10

	[Address(RVA = "0x1C05308", Offset = "0x1C05308", Length = "0x10")]
	[Token(Token = "0x6002887")]
	public SelectorMatchRecord(StyleSheet sheet, int styleSheetIndexInStack) { }

	[Address(RVA = "0x1C05318", Offset = "0x1C05318", Length = "0xF8")]
	[Token(Token = "0x6002888")]
	public static int Compare(SelectorMatchRecord a, SelectorMatchRecord b) { }

}

