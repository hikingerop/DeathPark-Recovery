namespace UnityEngine.ProBuilder;

[Extension]
[Token(Token = "0x2000028")]
public static class HandleUtility
{

	[Address(RVA = "0x17FB7D8", Offset = "0x17FB7D8", Length = "0x40")]
	[Token(Token = "0x6000119")]
	internal static bool FaceRaycast(Ray worldRay, ProBuilderMesh mesh, out RaycastHit hit, HashSet<Face> ignore = null) { }

	[Address(RVA = "0x17FB818", Offset = "0x17FB818", Length = "0x500")]
	[Token(Token = "0x600011A")]
	internal static bool FaceRaycast(Ray worldRay, ProBuilderMesh mesh, out RaycastHit hit, float distance, CullingMode cullingMode, HashSet<Face> ignore = null) { }

	[Address(RVA = "0x17FC6AC", Offset = "0x17FC6AC", Length = "0x558")]
	[Token(Token = "0x600011C")]
	internal static bool FaceRaycast(Ray InWorldRay, ProBuilderMesh mesh, out List<RaycastHit>& hits, CullingMode cullingMode, HashSet<Face> ignore = null) { }

	[Address(RVA = "0x17FBFAC", Offset = "0x17FBFAC", Length = "0x700")]
	[Token(Token = "0x600011B")]
	internal static bool FaceRaycastBothCullModes(Ray worldRay, ProBuilderMesh mesh, ref SimpleTuple<Face, Vector3>& back, ref SimpleTuple<Face, Vector3>& front) { }

	[Address(RVA = "0x17FF0C4", Offset = "0x17FF0C4", Length = "0xB0")]
	[Token(Token = "0x600012A")]
	internal static Vector3 GetActiveElementPosition(ProBuilderMesh mesh, IEnumerable<Int32> vertices) { }

	[Address(RVA = "0x17FE924", Offset = "0x17FE924", Length = "0xBC")]
	[Token(Token = "0x6000128")]
	internal static Vector3 GetActiveElementPosition(ProBuilderMesh mesh, IEnumerable<Face> faces) { }

	[Address(RVA = "0x17FEFD4", Offset = "0x17FEFD4", Length = "0xF0")]
	[Token(Token = "0x6000129")]
	internal static Vector3 GetActiveElementPosition(ProBuilderMesh mesh, IEnumerable<Edge> edges) { }

	[Address(RVA = "0x17FE61C", Offset = "0x17FE61C", Length = "0xCC")]
	[Token(Token = "0x6000125")]
	public static Quaternion GetEdgeRotation(ProBuilderMesh mesh, Edge edge) { }

	[Address(RVA = "0x17FE4F4", Offset = "0x17FE4F4", Length = "0x128")]
	[Token(Token = "0x6000124")]
	public static Quaternion GetEdgeRotation(ProBuilderMesh mesh, HandleOrientation orientation, IEnumerable<Edge> edges) { }

	[Address(RVA = "0x17FDE50", Offset = "0x17FDE50", Length = "0x26C")]
	[Token(Token = "0x6000123")]
	public static Quaternion GetFaceRotation(ProBuilderMesh mesh, Face face) { }

	[Address(RVA = "0x17FDD28", Offset = "0x17FDD28", Length = "0x128")]
	[Token(Token = "0x6000122")]
	public static Quaternion GetFaceRotation(ProBuilderMesh mesh, HandleOrientation orientation, IEnumerable<Face> faces) { }

	[Address(RVA = "0x17FD6A4", Offset = "0x17FD6A4", Length = "0x684")]
	[Token(Token = "0x6000121")]
	public static Quaternion GetRotation(ProBuilderMesh mesh, IEnumerable<Int32> indices) { }

	[Address(RVA = "0x17FE6E8", Offset = "0x17FE6E8", Length = "0x118")]
	[Token(Token = "0x6000126")]
	public static Quaternion GetVertexRotation(ProBuilderMesh mesh, HandleOrientation orientation, IEnumerable<Int32> vertices) { }

	[Address(RVA = "0x17FE800", Offset = "0x17FE800", Length = "0x124")]
	[Token(Token = "0x6000127")]
	public static Quaternion GetVertexRotation(ProBuilderMesh mesh, int vertex) { }

	[Address(RVA = "0x17FCC04", Offset = "0x17FCC04", Length = "0x1C4")]
	[Extension]
	[Token(Token = "0x600011D")]
	internal static Ray InverseTransformRay(Transform transform, Ray InWorldRay) { }

	[Address(RVA = "0x17FCF40", Offset = "0x17FCF40", Length = "0x288")]
	[Token(Token = "0x600011F")]
	internal static bool MeshRaycast(Ray InRay, Vector3[] mesh, Int32[] triangles, out RaycastHit hit, float distance = Infinity) { }

	[Address(RVA = "0x17FCDC8", Offset = "0x17FCDC8", Length = "0x178")]
	[Token(Token = "0x600011E")]
	internal static bool MeshRaycast(Ray InWorldRay, GameObject gameObject, out RaycastHit hit, float distance = Infinity) { }

	[Address(RVA = "0x17FD404", Offset = "0x17FD404", Length = "0x2A0")]
	[Token(Token = "0x6000120")]
	internal static bool PointIsOccluded(Camera cam, ProBuilderMesh pb, Vector3 worldPoint) { }

	[Address(RVA = "0x17FB788", Offset = "0x17FB788", Length = "0x50")]
	[Extension]
	[Token(Token = "0x6000118")]
	internal static Vector3 ScreenToGuiPoint(Camera camera, Vector3 point, float pixelsPerPoint) { }

}

