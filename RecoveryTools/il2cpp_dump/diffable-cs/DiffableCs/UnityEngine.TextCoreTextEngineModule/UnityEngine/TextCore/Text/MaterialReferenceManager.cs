namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000025")]
internal class MaterialReferenceManager
{
	[Token(Token = "0x40000BB")]
	private static MaterialReferenceManager s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000BC")]
	private Dictionary<Int32, Material> m_FontMaterialReferenceLookup; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000BD")]
	private Dictionary<Int32, FontAsset> m_FontAssetReferenceLookup; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000BE")]
	private Dictionary<Int32, SpriteAsset> m_SpriteAssetReferenceLookup; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000BF")]
	private Dictionary<Int32, TextColorGradient> m_ColorGradientReferenceLookup; //Field offset: 0x28

	[Token(Token = "0x1700000B")]
	public static MaterialReferenceManager instance
	{
		[Address(RVA = "0x1AD21B8", Offset = "0x1AD21B8", Length = "0x74")]
		[Token(Token = "0x6000053")]
		 get { } //Length: 116
	}

	[Address(RVA = "0x1AD222C", Offset = "0x1AD222C", Length = "0x154")]
	[Token(Token = "0x6000064")]
	public MaterialReferenceManager() { }

	[Address(RVA = "0x1AD2660", Offset = "0x1AD2660", Length = "0x30")]
	[Token(Token = "0x600005A")]
	public static void AddColorGradientPreset(int hashCode, TextColorGradient spriteAsset) { }

	[Address(RVA = "0x1AD2690", Offset = "0x1AD2690", Length = "0xA0")]
	[Token(Token = "0x600005B")]
	private void AddColorGradientPreset_Internal(int hashCode, TextColorGradient spriteAsset) { }

	[Address(RVA = "0x1AD2380", Offset = "0x1AD2380", Length = "0x20")]
	[Token(Token = "0x6000054")]
	public static void AddFontAsset(FontAsset fontAsset) { }

	[Address(RVA = "0x1AD23A0", Offset = "0x1AD23A0", Length = "0x100")]
	[Token(Token = "0x6000055")]
	private void AddFontAssetInternal(FontAsset fontAsset) { }

	[Address(RVA = "0x1AD25C0", Offset = "0x1AD25C0", Length = "0x30")]
	[Token(Token = "0x6000058")]
	public static void AddFontMaterial(int hashCode, Material material) { }

	[Address(RVA = "0x1AD25F0", Offset = "0x1AD25F0", Length = "0x70")]
	[Token(Token = "0x6000059")]
	private void AddFontMaterialInternal(int hashCode, Material material) { }

	[Address(RVA = "0x1AD24A0", Offset = "0x1AD24A0", Length = "0x30")]
	[Token(Token = "0x6000056")]
	public static void AddSpriteAsset(int hashCode, SpriteAsset spriteAsset) { }

	[Address(RVA = "0x1AD24D0", Offset = "0x1AD24D0", Length = "0xF0")]
	[Token(Token = "0x6000057")]
	private void AddSpriteAssetInternal(int hashCode, SpriteAsset spriteAsset) { }

	[Address(RVA = "0x1AD21B8", Offset = "0x1AD21B8", Length = "0x74")]
	[Token(Token = "0x6000053")]
	public static MaterialReferenceManager get_instance() { }

	[Address(RVA = "0x1AD2880", Offset = "0x1AD2880", Length = "0x30")]
	[Token(Token = "0x6000060")]
	public static bool TryGetColorGradientPreset(int hashCode, out TextColorGradient gradientPreset) { }

	[Address(RVA = "0x1AD28B0", Offset = "0x1AD28B0", Length = "0x78")]
	[Token(Token = "0x6000061")]
	private bool TryGetColorGradientPresetInternal(int hashCode, out TextColorGradient gradientPreset) { }

	[Address(RVA = "0x1AD2730", Offset = "0x1AD2730", Length = "0x30")]
	[Token(Token = "0x600005C")]
	public static bool TryGetFontAsset(int hashCode, out FontAsset fontAsset) { }

	[Address(RVA = "0x1AD2760", Offset = "0x1AD2760", Length = "0x78")]
	[Token(Token = "0x600005D")]
	private bool TryGetFontAssetInternal(int hashCode, out FontAsset fontAsset) { }

	[Address(RVA = "0x1AD2928", Offset = "0x1AD2928", Length = "0x30")]
	[Token(Token = "0x6000062")]
	public static bool TryGetMaterial(int hashCode, out Material material) { }

	[Address(RVA = "0x1AD2958", Offset = "0x1AD2958", Length = "0x78")]
	[Token(Token = "0x6000063")]
	private bool TryGetMaterialInternal(int hashCode, out Material material) { }

	[Address(RVA = "0x1AD27D8", Offset = "0x1AD27D8", Length = "0x30")]
	[Token(Token = "0x600005E")]
	public static bool TryGetSpriteAsset(int hashCode, out SpriteAsset spriteAsset) { }

	[Address(RVA = "0x1AD2808", Offset = "0x1AD2808", Length = "0x78")]
	[Token(Token = "0x600005F")]
	private bool TryGetSpriteAssetInternal(int hashCode, out SpriteAsset spriteAsset) { }

}

