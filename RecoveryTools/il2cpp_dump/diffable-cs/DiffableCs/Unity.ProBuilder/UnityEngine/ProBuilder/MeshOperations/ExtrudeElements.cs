namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
[Token(Token = "0x20000AF")]
public static class ExtrudeElements
{
	[CompilerGenerated]
	[Token(Token = "0x20000B0")]
	private sealed class <>c
	{
		[Token(Token = "0x40002FC")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40002FD")]
		public static Func<FaceRebuildData, Face> <>9__3_0; //Field offset: 0x8
		[Token(Token = "0x40002FE")]
		public static Func<Face, Int32> <>9__4_0; //Field offset: 0x10

		[Address(RVA = "0x1869700", Offset = "0x1869700", Length = "0x5C")]
		[Token(Token = "0x6000570")]
		private static <>c() { }

		[Address(RVA = "0x186975C", Offset = "0x186975C", Length = "0x8")]
		[Token(Token = "0x6000571")]
		public <>c() { }

		[Address(RVA = "0x1869764", Offset = "0x1869764", Length = "0x14")]
		[Token(Token = "0x6000572")]
		internal Face <DetachFaces>b__3_0(FaceRebuildData x) { }

		[Address(RVA = "0x1869778", Offset = "0x1869778", Length = "0x5C")]
		[Token(Token = "0x6000573")]
		internal int <ExtrudePerFace>b__4_0(Face x) { }

	}


	[Address(RVA = "0x186843C", Offset = "0x186843C", Length = "0x8")]
	[Extension]
	[Token(Token = "0x600056A")]
	public static List<Face> DetachFaces(ProBuilderMesh mesh, IEnumerable<Face> faces) { }

	[Address(RVA = "0x1868444", Offset = "0x1868444", Length = "0x9D4")]
	[Extension]
	[Token(Token = "0x600056B")]
	public static List<Face> DetachFaces(ProBuilderMesh mesh, IEnumerable<Face> faces, bool deleteSourceFaces) { }

	[Address(RVA = "0x18644E8", Offset = "0x18644E8", Length = "0x14")]
	[Extension]
	[Token(Token = "0x6000568")]
	public static Face[] Extrude(ProBuilderMesh mesh, IEnumerable<Face> faces, ExtrudeMethod method, float distance) { }

	[Address(RVA = "0x1867380", Offset = "0x1867380", Length = "0xF2C")]
	[Extension]
	[Token(Token = "0x6000569")]
	public static Edge[] Extrude(ProBuilderMesh mesh, IEnumerable<Edge> edges, float distance, bool extrudeAsGroup, bool enableManifoldExtrude) { }

	[Address(RVA = "0x1864FF8", Offset = "0x1864FF8", Length = "0x2388")]
	[Token(Token = "0x600056D")]
	private static Face[] ExtrudeAsGroups(ProBuilderMesh mesh, IEnumerable<Face> faces, bool compensateAngleVertexDistance, float distance) { }

	[Address(RVA = "0x18644FC", Offset = "0x18644FC", Length = "0xAFC")]
	[Token(Token = "0x600056C")]
	private static Face[] ExtrudePerFace(ProBuilderMesh pb, IEnumerable<Face> faces, float distance) { }

	[Address(RVA = "0x1868E18", Offset = "0x1868E18", Length = "0x4C0")]
	[Token(Token = "0x600056E")]
	private static List<HashSet`1<Face>> GetFaceGroups(List<WingedEdge> wings) { }

	[Address(RVA = "0x18692D8", Offset = "0x18692D8", Length = "0x428")]
	[Token(Token = "0x600056F")]
	private static Dictionary<EdgeLookup, Face> GetPerimeterEdges(HashSet<Face> faces, Dictionary<Int32, Int32> lookup) { }

}

