namespace UnityEngine.Rendering;

[Token(Token = "0x20000E8")]
public static class DocumentationUtils
{

	[Address(RVA = "0xF12DA0", Offset = "0xF12DA0", Length = "0x268")]
	[Token(Token = "0x60007AA")]
	public static string GetHelpURL(TEnum mask = null) { }

	[Address(RVA = "0x18FF578", Offset = "0x18FF578", Length = "0x8C")]
	[Token(Token = "0x60007AB")]
	public static bool TryGetHelpURL(Type type, out string url) { }

}

