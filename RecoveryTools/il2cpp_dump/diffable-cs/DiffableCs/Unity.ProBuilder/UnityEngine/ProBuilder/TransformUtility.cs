namespace UnityEngine.ProBuilder;

[Extension]
[Token(Token = "0x2000078")]
public static class TransformUtility
{
	[Token(Token = "0x4000250")]
	private static Dictionary<Transform, Transform[]> s_ChildStack; //Field offset: 0x0

	[Address(RVA = "0x18337E0", Offset = "0x18337E0", Length = "0x8C")]
	[Token(Token = "0x60003AF")]
	private static TransformUtility() { }

	[Address(RVA = "0x18335E8", Offset = "0x18335E8", Length = "0x1F8")]
	[Extension]
	[Token(Token = "0x60003AE")]
	public static Vertex InverseTransformVertex(Transform transform, Vertex vertex) { }

	[Address(RVA = "0x18332B8", Offset = "0x18332B8", Length = "0x130")]
	[Token(Token = "0x60003AC")]
	internal static void ReparentChildren(Transform t) { }

	[Address(RVA = "0x18333E8", Offset = "0x18333E8", Length = "0x200")]
	[Extension]
	[Token(Token = "0x60003AD")]
	public static Vertex TransformVertex(Transform transform, Vertex vertex) { }

	[Address(RVA = "0x1833154", Offset = "0x1833154", Length = "0x164")]
	[Token(Token = "0x60003AB")]
	internal static void UnparentChildren(Transform t) { }

}

