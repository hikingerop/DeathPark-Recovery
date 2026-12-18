namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000032")]
internal static class MaterialUtility
{
	[Token(Token = "0x40000A4")]
	internal static List<Material> s_MaterialArray; //Field offset: 0x0

	[Address(RVA = "0x1801098", Offset = "0x1801098", Length = "0x8C")]
	[Token(Token = "0x6000179")]
	private static MaterialUtility() { }

	[Address(RVA = "0x1800E14", Offset = "0x1800E14", Length = "0x100")]
	[Token(Token = "0x6000177")]
	internal static int GetMaterialCount(Renderer renderer) { }

	[Address(RVA = "0x1800F14", Offset = "0x1800F14", Length = "0x170")]
	[Token(Token = "0x6000178")]
	internal static Material GetSharedMaterial(Renderer renderer, int index) { }

}

