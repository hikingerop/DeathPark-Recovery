namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000058")]
internal static class ProBuilderSnapping
{
	[Token(Token = "0x40001EF")]
	private const float k_MaxRaySnapDistance = Infinity; //Field offset: 0x0

	[Address(RVA = "0x1817DAC", Offset = "0x1817DAC", Length = "0xD0")]
	[Token(Token = "0x60002D6")]
	internal static Vector3 GetSnappingMaskBasedOnNormalVector(Vector3 normal) { }

	[Address(RVA = "0x1817710", Offset = "0x1817710", Length = "0x1DC")]
	[Token(Token = "0x60002D2")]
	internal static bool IsCardinalDirection(Vector3 direction) { }

	[Address(RVA = "0x18178EC", Offset = "0x18178EC", Length = "0xA0")]
	[Token(Token = "0x60002D3")]
	public static float Snap(float val, float snap) { }

	[Address(RVA = "0x181798C", Offset = "0x181798C", Length = "0xA0")]
	[Token(Token = "0x60002D4")]
	public static Vector3 Snap(Vector3 val, Vector3 snap) { }

	[Address(RVA = "0x1817E7C", Offset = "0x1817E7C", Length = "0x6E4")]
	[Token(Token = "0x60002D7")]
	internal static Vector3 SnapValueOnRay(Ray ray, float distance, float snap, Vector3Mask mask) { }

	[Address(RVA = "0x1817A2C", Offset = "0x1817A2C", Length = "0x380")]
	[Token(Token = "0x60002D5")]
	public static void SnapVertices(ProBuilderMesh mesh, IEnumerable<Int32> indexes, Vector3 snap) { }

}

