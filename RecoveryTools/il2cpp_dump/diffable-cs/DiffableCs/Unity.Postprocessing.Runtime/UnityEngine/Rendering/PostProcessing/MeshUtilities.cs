namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000081")]
internal static class MeshUtilities
{
	[Token(Token = "0x4000250")]
	private static Dictionary<PrimitiveType, Mesh> s_Primitives; //Field offset: 0x0
	[Token(Token = "0x4000251")]
	private static Dictionary<Type, PrimitiveType> s_ColliderPrimitives; //Field offset: 0x8

	[Address(RVA = "0x17CFD68", Offset = "0x17CFD68", Length = "0x1CC")]
	[Token(Token = "0x60001ED")]
	private static MeshUtilities() { }

	[Address(RVA = "0x17D0188", Offset = "0x17D0188", Length = "0xAC")]
	[Token(Token = "0x60001F0")]
	private static Mesh GetBuiltinMesh(PrimitiveType primitiveType) { }

	[Address(RVA = "0x17CFF34", Offset = "0x17CFF34", Length = "0x160")]
	[Token(Token = "0x60001EE")]
	internal static Mesh GetColliderMesh(Collider collider) { }

	[Address(RVA = "0x17D0094", Offset = "0x17D0094", Length = "0xF4")]
	[Token(Token = "0x60001EF")]
	internal static Mesh GetPrimitive(PrimitiveType primitiveType) { }

}

