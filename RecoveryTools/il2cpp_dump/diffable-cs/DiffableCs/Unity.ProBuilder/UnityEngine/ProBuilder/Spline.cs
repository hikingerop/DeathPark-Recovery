namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000075")]
internal static class Spline
{

	[Address(RVA = "0x1830728", Offset = "0x1830728", Length = "0x18")]
	[Token(Token = "0x6000396")]
	internal static ProBuilderMesh Extrude(IList<BezierPoint> points, float radius = 0.5, int columns = 32, int rows = 16, bool closeLoop = false, bool smooth = true) { }

	[Address(RVA = "0x1830740", Offset = "0x1830740", Length = "0xCC")]
	[Token(Token = "0x6000397")]
	internal static void Extrude(IList<BezierPoint> bezierPoints, float radius, int columns, int rows, bool closeLoop, bool smooth, ref ProBuilderMesh target) { }

	[Address(RVA = "0x1830CF0", Offset = "0x1830CF0", Length = "0x970")]
	[Token(Token = "0x6000399")]
	internal static void Extrude(IList<Vector3> points, float radius, int radiusRows, bool closeLoop, bool smooth, ref ProBuilderMesh target, IList<Quaternion> pointRotations = null) { }

	[Address(RVA = "0x183080C", Offset = "0x183080C", Length = "0x4E4")]
	[Token(Token = "0x6000398")]
	internal static List<Vector3> GetControlPoints(IList<BezierPoint> bezierPoints, int subdivisionsPerSegment, bool closeLoop, List<Quaternion> rotations) { }

	[Address(RVA = "0x1831660", Offset = "0x1831660", Length = "0x88C")]
	[Token(Token = "0x600039A")]
	private static Quaternion GetRingRotation(IList<Vector3> points, int i, bool closeLoop, out float secant) { }

	[Address(RVA = "0x1831EEC", Offset = "0x1831EEC", Length = "0x1EC")]
	[Token(Token = "0x600039B")]
	private static Vector3[] VertexRing(Quaternion orientation, Vector3 offset, float radius, int segments) { }

}

