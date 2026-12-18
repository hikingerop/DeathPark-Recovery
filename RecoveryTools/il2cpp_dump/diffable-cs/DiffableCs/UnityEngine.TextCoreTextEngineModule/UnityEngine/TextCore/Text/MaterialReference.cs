namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000024")]
internal struct MaterialReference
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000B3")]
	public int index; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40000B4")]
	public FontAsset fontAsset; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000B5")]
	public SpriteAsset spriteAsset; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000B6")]
	public Material material; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000B7")]
	public bool isFallbackMaterial; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000B8")]
	public Material fallbackMaterial; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000B9")]
	public float padding; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40000BA")]
	public int referenceCount; //Field offset: 0x34

	[Address(RVA = "0x1AD1DC8", Offset = "0x1AD1DC8", Length = "0x20")]
	[Token(Token = "0x6000050")]
	public MaterialReference(int index, FontAsset fontAsset, SpriteAsset spriteAsset, Material material, float padding) { }

	[Address(RVA = "0x1AD1DE8", Offset = "0x1AD1DE8", Length = "0x1E4")]
	[Token(Token = "0x6000051")]
	public static int AddMaterialReference(Material material, FontAsset fontAsset, ref MaterialReference[] materialReferences, Dictionary<Int32, Int32> materialReferenceIndexLookup) { }

	[Address(RVA = "0x1AD1FCC", Offset = "0x1AD1FCC", Length = "0x1EC")]
	[Token(Token = "0x6000052")]
	public static int AddMaterialReference(Material material, SpriteAsset spriteAsset, ref MaterialReference[] materialReferences, Dictionary<Int32, Int32> materialReferenceIndexLookup) { }

}

