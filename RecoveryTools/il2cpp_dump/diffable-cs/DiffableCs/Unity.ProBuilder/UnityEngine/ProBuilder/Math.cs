namespace UnityEngine.ProBuilder;

[Extension]
[Token(Token = "0x2000033")]
public static class Math
{
	[Token(Token = "0x40000A5")]
	public const float phi = 1.618034; //Field offset: 0x0
	[Token(Token = "0x40000A6")]
	private const float k_FltEpsilon = 1E-45; //Field offset: 0x0
	[Token(Token = "0x40000A7")]
	private const float k_FltCompareEpsilon = 0.0001; //Field offset: 0x0
	[Token(Token = "0x40000A8")]
	internal const float handleEpsilon = 0.0001; //Field offset: 0x0
	[Token(Token = "0x40000A9")]
	private static Vector3 tv1; //Field offset: 0x0
	[Token(Token = "0x40000AA")]
	private static Vector3 tv2; //Field offset: 0xC
	[Token(Token = "0x40000AB")]
	private static Vector3 tv3; //Field offset: 0x18
	[Token(Token = "0x40000AC")]
	private static Vector3 tv4; //Field offset: 0x24

	[Address(RVA = "0x1804A8C", Offset = "0x1804A8C", Length = "0x10")]
	[Extension]
	[Token(Token = "0x60001AF")]
	internal static Vector3 Abs(Vector3 v) { }

	[Address(RVA = "0x1804A78", Offset = "0x1804A78", Length = "0x14")]
	[Extension]
	[Token(Token = "0x60001AD")]
	internal static bool Approx(float a, float b, float delta = 0.0001) { }

	[Address(RVA = "0x18049B0", Offset = "0x18049B0", Length = "0x18")]
	[Extension]
	[Token(Token = "0x60001A9")]
	internal static bool Approx2(Vector2 a, Vector2 b, float delta = 0.0001) { }

	[Address(RVA = "0x18049C8", Offset = "0x18049C8", Length = "0x30")]
	[Extension]
	[Token(Token = "0x60001AA")]
	internal static bool Approx3(Vector3 a, Vector3 b, float delta = 0.0001) { }

	[Address(RVA = "0x18049F8", Offset = "0x18049F8", Length = "0x40")]
	[Extension]
	[Token(Token = "0x60001AB")]
	internal static bool Approx4(Vector4 a, Vector4 b, float delta = 0.0001) { }

	[Address(RVA = "0x1804A38", Offset = "0x1804A38", Length = "0x40")]
	[Extension]
	[Token(Token = "0x60001AC")]
	internal static bool ApproxC(Color a, Color b, float delta = 0.0001) { }

	[Address(RVA = "0x18043D0", Offset = "0x18043D0", Length = "0x5B0")]
	[Token(Token = "0x60001A7")]
	public static Vector4 Average(IList<Vector4> array, IList<Int32> indexes = null) { }

	[Address(RVA = "0x1803E28", Offset = "0x1803E28", Length = "0x5A8")]
	[Token(Token = "0x60001A6")]
	public static Vector3 Average(IList<Vector3> array, IList<Int32> indexes = null) { }

	[Address(RVA = "0x1803AD8", Offset = "0x1803AD8", Length = "0x350")]
	[Token(Token = "0x60001A5")]
	public static Vector2 Average(IList<Vector2> array, IList<Int32> indexes = null) { }

	[Address(RVA = "0x1801084", Offset = "0x1801084", Length = "0x14")]
	[Token(Token = "0x60001AE")]
	public static int Clamp(int value, int lowerBound, int upperBound) { }

	[Address(RVA = "0x180259C", Offset = "0x180259C", Length = "0x30")]
	[Token(Token = "0x60001B2")]
	internal static void Cross(Vector3 a, Vector3 b, ref Vector3 res) { }

	[Address(RVA = "0x1801BA8", Offset = "0x1801BA8", Length = "0x268")]
	[Token(Token = "0x6000188")]
	public static float DistancePointLineSegment(Vector3 point, Vector3 lineStart, Vector3 lineEnd) { }

	[Address(RVA = "0x1801A00", Offset = "0x1801A00", Length = "0x1A8")]
	[Token(Token = "0x6000187")]
	public static float DistancePointLineSegment(Vector2 point, Vector2 lineStart, Vector2 lineEnd) { }

	[Address(RVA = "0x1803388", Offset = "0x1803388", Length = "0x10")]
	[Extension]
	[Token(Token = "0x600019B")]
	internal static Vector3 DivideBy(Vector3 v, Vector3 o) { }

	[Address(RVA = "0x180337C", Offset = "0x180337C", Length = "0xC")]
	[Extension]
	[Token(Token = "0x600019A")]
	internal static Vector2 DivideBy(Vector2 v, Vector2 o) { }

	[Address(RVA = "0x1804D14", Offset = "0x1804D14", Length = "0x120")]
	[Token(Token = "0x60001BB")]
	internal static Vector3 EnsureUnitVector(Vector3 value) { }

	[Address(RVA = "0x1804C0C", Offset = "0x1804C0C", Length = "0x108")]
	[Token(Token = "0x60001BA")]
	internal static Vector2 EnsureUnitVector(Vector2 value) { }

	[Address(RVA = "0x1804E34", Offset = "0x1804E34", Length = "0x4C")]
	[Token(Token = "0x60001BC")]
	internal static Vector4 EnsureUnitVector(Vector4 value) { }

	[Address(RVA = "0x1804BC4", Offset = "0x1804BC4", Length = "0x48")]
	[Token(Token = "0x60001B9")]
	internal static Vector4 FixNaN(Vector4 value) { }

	[Address(RVA = "0x17FE9E0", Offset = "0x17FE9E0", Length = "0x5F4")]
	[Token(Token = "0x60001A4")]
	internal static Bounds GetBounds(Vector3[] positions, IList<Int32> indices = null) { }

	[Address(RVA = "0x1801FC0", Offset = "0x1801FC0", Length = "0x114")]
	[Token(Token = "0x600018B")]
	internal static bool GetLineSegmentIntersect(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, ref Vector2 intersect) { }

	[Address(RVA = "0x17F2E3C", Offset = "0x17F2E3C", Length = "0x74")]
	[Token(Token = "0x600018C")]
	internal static bool GetLineSegmentIntersect(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3) { }

	[Address(RVA = "0x1801E10", Offset = "0x1801E10", Length = "0x44")]
	[Token(Token = "0x6000189")]
	public static Vector3 GetNearestPointRayRay(Ray a, Ray b) { }

	[Address(RVA = "0x1801E54", Offset = "0x1801E54", Length = "0x16C")]
	[Token(Token = "0x600018A")]
	internal static Vector3 GetNearestPointRayRay(Vector3 ao, Vector3 ad, Vector3 bo, Vector3 bd) { }

	[Address(RVA = "0x1804980", Offset = "0x1804980", Length = "0x30")]
	[Token(Token = "0x60001A8")]
	internal static Vector3 InvertScaleVector(Vector3 scaleVector) { }

	[Address(RVA = "0x1803134", Offset = "0x1803134", Length = "0x248")]
	[Token(Token = "0x6000199")]
	internal static bool IsCardinalAxis(Vector3 v, float epsilon = 1E-45) { }

	[Address(RVA = "0x1804AD8", Offset = "0x1804AD8", Length = "0x14")]
	[Token(Token = "0x60001B4")]
	internal static bool IsNumber(float value) { }

	[Address(RVA = "0x1804AEC", Offset = "0x1804AEC", Length = "0x24")]
	[Token(Token = "0x60001B5")]
	internal static bool IsNumber(Vector2 value) { }

	[Address(RVA = "0x1804B4C", Offset = "0x1804B4C", Length = "0x4C")]
	[Token(Token = "0x60001B7")]
	internal static bool IsNumber(Vector4 value) { }

	[Address(RVA = "0x1804B10", Offset = "0x1804B10", Length = "0x3C")]
	[Token(Token = "0x60001B6")]
	internal static bool IsNumber(Vector3 value) { }

	[Address(RVA = "0x18033B4", Offset = "0x18033B4", Length = "0xC")]
	[Token(Token = "0x600019F")]
	internal static float LargestValue(Vector2 v) { }

	[Address(RVA = "0x1803398", Offset = "0x1803398", Length = "0x1C")]
	[Token(Token = "0x600019E")]
	internal static float LargestValue(Vector3 v) { }

	[Address(RVA = "0x180374C", Offset = "0x180374C", Length = "0x4C")]
	[Token(Token = "0x60001A2")]
	internal static Vector2 LargestVector2(Vector2[] v) { }

	[Address(RVA = "0x1803798", Offset = "0x1803798", Length = "0x340")]
	[Token(Token = "0x60001A3")]
	internal static Vector2 LargestVector2(Vector2[] v, IList<Int32> indexes) { }

	[Address(RVA = "0x1804B98", Offset = "0x1804B98", Length = "0x2C")]
	[Token(Token = "0x60001B8")]
	internal static float MakeNonZero(float value, float min = 0.0001) { }

	[Address(RVA = "0xF3D030", Offset = "0xF3D030", Length = "0x27C")]
	[Token(Token = "0x600019C")]
	internal static T Max(T[] array) { }

	[Address(RVA = "0xF3D2AC", Offset = "0xF3D2AC", Length = "0x27C")]
	[Token(Token = "0x600019D")]
	internal static T Min(T[] array) { }

	[Address(RVA = "0x1802F44", Offset = "0x1802F44", Length = "0x1F0")]
	[Token(Token = "0x6000197")]
	public static Vector3 Normal(ProBuilderMesh mesh, Face face) { }

	[Address(RVA = "0x1802798", Offset = "0x1802798", Length = "0x7AC")]
	[Token(Token = "0x6000196")]
	internal static Vector3 Normal(IList<Vertex> vertices, IList<Int32> indexes = null) { }

	[Address(RVA = "0x18025E4", Offset = "0x18025E4", Length = "0x1B4")]
	[Token(Token = "0x6000195")]
	public static Vector3 Normal(Vector3 p0, Vector3 p1, Vector3 p2) { }

	[Address(RVA = "0x17FE0BC", Offset = "0x17FE0BC", Length = "0x438")]
	[Token(Token = "0x6000198")]
	public static Normal NormalTangentBitangent(ProBuilderMesh mesh, Face face) { }

	[Address(RVA = "0x1801814", Offset = "0x1801814", Length = "0x14")]
	[Token(Token = "0x6000184")]
	internal static Vector2 Perpendicular(Vector2 value) { }

	[Address(RVA = "0x1801124", Offset = "0x1801124", Length = "0x60")]
	[Token(Token = "0x600017A")]
	internal static Vector2 PointInCircumference(float radius, float angleInDegrees, Vector2 origin) { }

	[Address(RVA = "0x1801184", Offset = "0x1801184", Length = "0x12C")]
	[Token(Token = "0x600017B")]
	internal static Vector2 PointInEllipseCircumference(float xRadius, float yRadius, float angleInDegrees, Vector2 origin, out Vector2 tangent) { }

	[Address(RVA = "0x18012B0", Offset = "0x18012B0", Length = "0x16C")]
	[Token(Token = "0x600017C")]
	internal static Vector2 PointInEllipseCircumferenceWithConstantAngle(float xRadius, float yRadius, float angleInDegrees, Vector2 origin, out Vector2 tangent) { }

	[Address(RVA = "0x1802458", Offset = "0x1802458", Length = "0x120")]
	[Token(Token = "0x600018F")]
	internal static bool PointInPolygon(Vector3[] positions, Bounds2D polyBounds, Edge[] edges, Vector2 point) { }

	[Address(RVA = "0x18020D4", Offset = "0x18020D4", Length = "0x264")]
	[Token(Token = "0x600018D")]
	internal static bool PointInPolygon(Vector2[] polygon, Vector2 point, Int32[] indexes = null) { }

	[Address(RVA = "0x1802338", Offset = "0x1802338", Length = "0x120")]
	[Token(Token = "0x600018E")]
	internal static bool PointInPolygon(Vector2[] positions, Bounds2D polyBounds, Edge[] edges, Vector2 point) { }

	[Address(RVA = "0x180141C", Offset = "0x180141C", Length = "0x74")]
	[Token(Token = "0x600017D")]
	internal static Vector3 PointInSphere(float radius, float latitudeAngle, float longitudeAngle) { }

	[Address(RVA = "0x1801674", Offset = "0x1801674", Length = "0x110")]
	[Token(Token = "0x6000181")]
	internal static float PolygonArea(Vector3[] vertices, Int32[] indexes) { }

	[Address(RVA = "0x17FBD18", Offset = "0x17FBD18", Length = "0x294")]
	[Token(Token = "0x6000192")]
	public static bool RayIntersectsTriangle(Ray InRay, Vector3 InTriangleA, Vector3 InTriangleB, Vector3 InTriangleC, out float OutDistance, out Vector3 OutPoint) { }

	[Address(RVA = "0x17FD1C8", Offset = "0x17FD1C8", Length = "0x23C")]
	[Token(Token = "0x6000193")]
	internal static bool RayIntersectsTriangle2(Vector3 origin, Vector3 dir, Vector3 vert0, Vector3 vert1, Vector3 vert2, ref float distance, ref Vector3 normal) { }

	[Address(RVA = "0x1802578", Offset = "0x1802578", Length = "0x4")]
	[Token(Token = "0x6000190")]
	internal static bool RectIntersectsLineSegment(Rect rect, Vector2 a, Vector2 b) { }

	[Address(RVA = "0x180257C", Offset = "0x180257C", Length = "0x8")]
	[Token(Token = "0x6000191")]
	internal static bool RectIntersectsLineSegment(Rect rect, Vector3 a, Vector3 b) { }

	[Address(RVA = "0x1801828", Offset = "0x1801828", Length = "0x180")]
	[Token(Token = "0x6000185")]
	public static Vector2 ReflectPoint(Vector2 point, Vector2 lineStart, Vector2 lineEnd) { }

	[Address(RVA = "0x1801784", Offset = "0x1801784", Length = "0x74")]
	[Extension]
	[Token(Token = "0x6000182")]
	internal static Vector2 RotateAroundPoint(Vector2 v, Vector2 origin, float theta) { }

	[Address(RVA = "0x18017F8", Offset = "0x18017F8", Length = "0x1C")]
	[Extension]
	[Token(Token = "0x6000183")]
	public static Vector2 ScaleAroundPoint(Vector2 v, Vector2 origin, Vector2 scale) { }

	[Address(RVA = "0x18025CC", Offset = "0x18025CC", Length = "0x18")]
	[Token(Token = "0x6000194")]
	public static float Secant(float x) { }

	[Address(RVA = "0x1804A9C", Offset = "0x1804A9C", Length = "0x24")]
	[Extension]
	[Token(Token = "0x60001B0")]
	internal static Vector3 Sign(Vector3 v) { }

	[Address(RVA = "0x1801490", Offset = "0x1801490", Length = "0x108")]
	[Token(Token = "0x600017E")]
	internal static float SignedAngle(Vector2 a, Vector2 b) { }

	[Address(RVA = "0x180340C", Offset = "0x180340C", Length = "0x340")]
	[Token(Token = "0x60001A1")]
	internal static Vector2 SmallestVector2(Vector2[] v, IList<Int32> indexes) { }

	[Address(RVA = "0x18033C0", Offset = "0x18033C0", Length = "0x4C")]
	[Token(Token = "0x60001A0")]
	internal static Vector2 SmallestVector2(Vector2[] v) { }

	[Address(RVA = "0x1801598", Offset = "0x1801598", Length = "0x24")]
	[Token(Token = "0x600017F")]
	public static float SqrDistance(Vector3 a, Vector3 b) { }

	[Address(RVA = "0x18019A8", Offset = "0x18019A8", Length = "0x58")]
	[Token(Token = "0x6000186")]
	internal static float SqrDistanceRayPoint(Ray ray, Vector3 point) { }

	[Address(RVA = "0x1802584", Offset = "0x1802584", Length = "0x18")]
	[Token(Token = "0x60001B3")]
	internal static void Subtract(Vector3 a, Vector3 b, ref Vector3 res) { }

	[Address(RVA = "0x1804AC0", Offset = "0x1804AC0", Length = "0x18")]
	[Extension]
	[Token(Token = "0x60001B1")]
	internal static float Sum(Vector3 v) { }

	[Address(RVA = "0x18015BC", Offset = "0x18015BC", Length = "0xB8")]
	[Token(Token = "0x6000180")]
	public static float TriangleArea(Vector3 x, Vector3 y, Vector3 z) { }

}

