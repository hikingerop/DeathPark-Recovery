namespace Tayx.Graphy.Utils;

[Extension]
[Token(Token = "0x2000017")]
public static class G_ExtensionMethods
{

	[Address(RVA = "0x1799680", Offset = "0x1799680", Length = "0x1C4")]
	[Extension]
	[Token(Token = "0x6000080")]
	public static List<GameObject> SetAllActive(List<GameObject> gameObjects, bool active) { }

	[Address(RVA = "0x1799900", Offset = "0x1799900", Length = "0x1EC")]
	[Extension]
	[Token(Token = "0x6000082")]
	public static List<Image> SetAllActive(List<Image> images, bool active) { }

	[Address(RVA = "0x1799844", Offset = "0x1799844", Length = "0xBC")]
	[Extension]
	[Token(Token = "0x6000081")]
	public static List<Image> SetOneActive(List<Image> images, int active) { }

}

