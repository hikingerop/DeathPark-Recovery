namespace UnityEngine.TextCore.Text;

[Extension]
[Token(Token = "0x2000069")]
internal static class TextUtilities
{

	[Address(RVA = "0x1B07698", Offset = "0x1B07698", Length = "0x70")]
	[Token(Token = "0x60002E9")]
	public static int GetHashCodeCaseInSensitive(string s) { }

	[Address(RVA = "0x1B087F8", Offset = "0x1B087F8", Length = "0x94")]
	[Token(Token = "0x60002EA")]
	internal static int GetTextFontWeightIndex(TextFontWeight fontWeight) { }

	[Address(RVA = "0x1B08784", Offset = "0x1B08784", Length = "0x74")]
	[Token(Token = "0x60002E8")]
	internal static char ToUpperFast(char c) { }

}

