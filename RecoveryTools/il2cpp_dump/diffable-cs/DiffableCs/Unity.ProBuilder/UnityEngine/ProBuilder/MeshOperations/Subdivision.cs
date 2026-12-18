namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
[Token(Token = "0x20000C0")]
internal static class Subdivision
{

	[Address(RVA = "0x18720D0", Offset = "0x18720D0", Length = "0xB8")]
	[Extension]
	[Token(Token = "0x60005BC")]
	public static ActionResult Subdivide(ProBuilderMesh pb) { }

	[Address(RVA = "0x1872188", Offset = "0x1872188", Length = "0x8")]
	[Extension]
	[Token(Token = "0x60005BD")]
	public static Face[] Subdivide(ProBuilderMesh pb, IList<Face> faces) { }

}

