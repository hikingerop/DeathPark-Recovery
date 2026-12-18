namespace UnityEngine.ProBuilder;

[Token(Token = "0x200003A")]
public static class Normals
{
	[Token(Token = "0x40000C0")]
	private static Vector3[] s_SmoothAvg; //Field offset: 0x0
	[Token(Token = "0x40000C1")]
	private static Single[] s_SmoothAvgCount; //Field offset: 0x8
	[Token(Token = "0x40000C2")]
	private static Int32[] s_CachedIntArray; //Field offset: 0x10

	[Address(RVA = "0x180CF34", Offset = "0x180CF34", Length = "0xCC")]
	[Token(Token = "0x60001F5")]
	private static Normals() { }

	[Address(RVA = "0x180C4F0", Offset = "0x180C4F0", Length = "0x4A8")]
	[Token(Token = "0x60001F3")]
	private static void CalculateHardNormals(ProBuilderMesh mesh) { }

	[Address(RVA = "0x180C998", Offset = "0x180C998", Length = "0x584")]
	[Token(Token = "0x60001F4")]
	public static void CalculateNormals(ProBuilderMesh mesh) { }

	[Address(RVA = "0x180BFEC", Offset = "0x180BFEC", Length = "0x504")]
	[Token(Token = "0x60001F2")]
	public static void CalculateTangents(ProBuilderMesh mesh) { }

	[Address(RVA = "0x180BEF0", Offset = "0x180BEF0", Length = "0xFC")]
	[Token(Token = "0x60001F1")]
	private static void ClearIntArray(int count) { }

}

