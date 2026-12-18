namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
[Token(Token = "0x20000B9")]
public static class MeshTransform
{

	[Address(RVA = "0x186A61C", Offset = "0x186A61C", Length = "0x2D0")]
	[Extension]
	[Token(Token = "0x600059B")]
	public static void CenterPivot(ProBuilderMesh mesh, Int32[] indexes) { }

	[Address(RVA = "0x186EA44", Offset = "0x186EA44", Length = "0x160")]
	[Extension]
	[Token(Token = "0x600059D")]
	public static void FreezeScaleTransform(ProBuilderMesh mesh) { }

	[Address(RVA = "0x186E80C", Offset = "0x186E80C", Length = "0xA4")]
	[Extension]
	[Token(Token = "0x600059A")]
	internal static void SetPivot(ProBuilderMesh mesh, PivotLocation pivotLocation) { }

	[Address(RVA = "0x186E8B0", Offset = "0x186E8B0", Length = "0x194")]
	[Extension]
	[Token(Token = "0x600059C")]
	public static void SetPivot(ProBuilderMesh mesh, Vector3 worldPosition) { }

}

