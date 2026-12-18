namespace UnityEngine.Rendering;

[Extension]
[Token(Token = "0x2000112")]
internal static class SceneExtensions
{
	[Token(Token = "0x40004BF")]
	private static PropertyInfo s_SceneGUID; //Field offset: 0x0

	[Address(RVA = "0x191D04C", Offset = "0x191D04C", Length = "0xB0")]
	[Token(Token = "0x6000985")]
	private static SceneExtensions() { }

	[Address(RVA = "0x191CF8C", Offset = "0x191CF8C", Length = "0xC0")]
	[Extension]
	[Token(Token = "0x6000984")]
	public static string GetGUID(Scene scene) { }

}

