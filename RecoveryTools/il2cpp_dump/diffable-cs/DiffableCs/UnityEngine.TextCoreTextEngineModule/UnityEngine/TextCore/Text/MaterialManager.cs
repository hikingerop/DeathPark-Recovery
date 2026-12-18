namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000023")]
internal static class MaterialManager
{
	[Token(Token = "0x40000B2")]
	private static Dictionary<Int64, Material> s_FallbackMaterials; //Field offset: 0x0

	[Address(RVA = "0x1AD1D3C", Offset = "0x1AD1D3C", Length = "0x8C")]
	[Token(Token = "0x600004F")]
	private static MaterialManager() { }

	[Address(RVA = "0x1AD1870", Offset = "0x1AD1870", Length = "0x288")]
	[Token(Token = "0x600004E")]
	private static void CopyMaterialPresetProperties(Material source, Material destination) { }

	[Address(RVA = "0x1AD141C", Offset = "0x1AD141C", Length = "0x454")]
	[Token(Token = "0x600004C")]
	public static Material GetFallbackMaterial(Material sourceMaterial, Material targetMaterial) { }

	[Address(RVA = "0x1AD1AF8", Offset = "0x1AD1AF8", Length = "0x244")]
	[Token(Token = "0x600004D")]
	public static Material GetFallbackMaterial(FontAsset fontAsset, Material sourceMaterial, int atlasIndex) { }

}

