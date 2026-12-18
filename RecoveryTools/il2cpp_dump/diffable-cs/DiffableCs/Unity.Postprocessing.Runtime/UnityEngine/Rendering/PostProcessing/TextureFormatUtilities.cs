namespace UnityEngine.Rendering.PostProcessing;

[Extension]
[Token(Token = "0x200008C")]
public static class TextureFormatUtilities
{
	[Token(Token = "0x40002FC")]
	private static Dictionary<Int32, RenderTextureFormat> s_FormatAliasMap; //Field offset: 0x0
	[Token(Token = "0x40002FD")]
	private static Dictionary<Int32, Boolean> s_SupportedRenderTextureFormats; //Field offset: 0x8
	[Token(Token = "0x40002FE")]
	private static Dictionary<Int32, Boolean> s_SupportedTextureFormats; //Field offset: 0x10

	[Address(RVA = "0x17D45A8", Offset = "0x17D45A8", Length = "0xCAC")]
	[Token(Token = "0x6000256")]
	private static TextureFormatUtilities() { }

	[Address(RVA = "0x17D5364", Offset = "0x17D5364", Length = "0x174")]
	[Token(Token = "0x6000258")]
	public static RenderTextureFormat GetUncompressedRenderTextureFormat(Texture texture) { }

	[Address(RVA = "0x17D5254", Offset = "0x17D5254", Length = "0x110")]
	[Token(Token = "0x6000257")]
	private static bool IsObsolete(object value) { }

	[Address(RVA = "0x17D54D8", Offset = "0x17D54D8", Length = "0x9C")]
	[Extension]
	[Token(Token = "0x6000259")]
	internal static bool IsSupported(RenderTextureFormat format) { }

	[Address(RVA = "0x17D5574", Offset = "0x17D5574", Length = "0x9C")]
	[Extension]
	[Token(Token = "0x600025A")]
	internal static bool IsSupported(TextureFormat format) { }

}

