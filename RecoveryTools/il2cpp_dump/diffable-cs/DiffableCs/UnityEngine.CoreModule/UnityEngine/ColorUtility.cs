namespace UnityEngine;

[NativeHeader("Runtime/Math/ColorUtility.h")]
[Token(Token = "0x2000120")]
public class ColorUtility
{

	[Address(RVA = "0x1A1F480", Offset = "0x1A1F480", Length = "0x17C")]
	[FreeFunction("TryParseHtmlColor", True)]
	[Token(Token = "0x60007B0")]
	internal static bool DoTryParseHtmlColor(string htmlString, out Color32 color) { }

	[Address(RVA = "0x1A1F5FC", Offset = "0x1A1F5FC", Length = "0x44")]
	[Token(Token = "0x60007B2")]
	private static bool DoTryParseHtmlColor_Injected(ref ManagedSpanWrapper htmlString, out Color32 color) { }

	[Address(RVA = "0x1A1F640", Offset = "0x1A1F640", Length = "0x6C")]
	[Token(Token = "0x60007B1")]
	public static bool TryParseHtmlString(string htmlString, out Color color) { }

}

