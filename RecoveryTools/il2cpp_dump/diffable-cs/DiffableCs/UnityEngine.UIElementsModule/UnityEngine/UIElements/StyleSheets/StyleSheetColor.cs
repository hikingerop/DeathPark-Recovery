namespace UnityEngine.UIElements.StyleSheets;

[Token(Token = "0x20005D0")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal static class StyleSheetColor
{
	[Token(Token = "0x4001571")]
	private static Dictionary<String, Color32> s_NameToColor; //Field offset: 0x0

	[Address(RVA = "0x1C063EC", Offset = "0x1C063EC", Length = "0x1E34")]
	[Token(Token = "0x6002899")]
	private static StyleSheetColor() { }

	[Address(RVA = "0x1C063D8", Offset = "0x1C063D8", Length = "0x14")]
	[Token(Token = "0x6002898")]
	private static Color32 HexToColor32(uint color) { }

	[Address(RVA = "0x1C0287C", Offset = "0x1C0287C", Length = "0xE0")]
	[Token(Token = "0x6002897")]
	public static bool TryGetColor(string name, out Color color) { }

}

