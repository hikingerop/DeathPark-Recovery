namespace UnityEngine.UIElements.StyleSheets;

[Token(Token = "0x20005BE")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal static class StylePropertyCache
{
	[Token(Token = "0x40014BF")]
	internal static readonly Dictionary<String, String> s_PropertySyntaxCache; //Field offset: 0x0
	[Token(Token = "0x40014C0")]
	internal static readonly Dictionary<String, String> s_NonTerminalValues; //Field offset: 0x8

	[Address(RVA = "0x1BFA480", Offset = "0x1BFA480", Length = "0x14E4")]
	[Token(Token = "0x600283E")]
	private static StylePropertyCache() { }

	[Address(RVA = "0x1BFA3F0", Offset = "0x1BFA3F0", Length = "0x90")]
	[Token(Token = "0x600283D")]
	public static bool TryGetNonTerminalValue(string name, out string syntax) { }

	[Address(RVA = "0x1BFA360", Offset = "0x1BFA360", Length = "0x90")]
	[Token(Token = "0x600283C")]
	public static bool TryGetSyntax(string name, out string syntax) { }

}

