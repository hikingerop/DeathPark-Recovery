namespace UnityEngine.ProBuilder;

[Token(Token = "0x200006E")]
public static class ShapeGenerator
{
	[Token(Token = "0x4000238")]
	private static readonly Vector3[] k_IcosphereVertices; //Field offset: 0x0
	[Token(Token = "0x4000239")]
	private static readonly Int32[] k_IcosphereTriangles; //Field offset: 0x8
	[Token(Token = "0x400023A")]
	private static readonly Vector3[] k_CubeVertices; //Field offset: 0x10
	[Token(Token = "0x400023B")]
	private static readonly Int32[] k_CubeTriangles; //Field offset: 0x18

	[Address(RVA = "0x182D810", Offset = "0x182D810", Length = "0x2F4")]
	[Token(Token = "0x6000362")]
	private static ShapeGenerator() { }

	[Address(RVA = "0x1825D64", Offset = "0x1825D64", Length = "0x54C")]
	[Token(Token = "0x6000352")]
	public static ProBuilderMesh CreateShape(ShapeType shape, PivotLocation pivotType = 0) { }

	[Address(RVA = "0x182AB60", Offset = "0x182AB60", Length = "0x754")]
	[Token(Token = "0x600035D")]
	public static ProBuilderMesh GenerateArch(PivotLocation pivotType, float angle, float radius, float width, float depth, int radialCuts, bool insideFaces, bool outsideFaces, bool frontFaces, bool backFaces, bool endCaps) { }

	[Address(RVA = "0x182A3AC", Offset = "0x182A3AC", Length = "0x7B4")]
	[Token(Token = "0x600035C")]
	public static ProBuilderMesh GenerateCone(PivotLocation pivotType, float radius, float height, int subdivAxis) { }

	[Address(RVA = "0x18262B0", Offset = "0x18262B0", Length = "0x26C")]
	[Token(Token = "0x6000356")]
	public static ProBuilderMesh GenerateCube(PivotLocation pivotType, Vector3 size) { }

	[Address(RVA = "0x1826E9C", Offset = "0x1826E9C", Length = "0xDB0")]
	[Token(Token = "0x6000354")]
	public static ProBuilderMesh GenerateCurvedStair(PivotLocation pivotType, float stairWidth, float height, float innerRadius, float circumference, int steps, bool buildSides) { }

	[Address(RVA = "0x1828280", Offset = "0x1828280", Length = "0x89C")]
	[Token(Token = "0x6000357")]
	public static ProBuilderMesh GenerateCylinder(PivotLocation pivotType, int axisDivisions, float radius, float height, int heightCuts, int smoothing = -1) { }

	[Address(RVA = "0x1829104", Offset = "0x1829104", Length = "0xBD0")]
	[Token(Token = "0x6000359")]
	public static ProBuilderMesh GenerateDoor(PivotLocation pivotType, float totalWidth, float totalHeight, float ledgeHeight, float legWidth, float depth) { }

	[Address(RVA = "0x182B2B4", Offset = "0x182B2B4", Length = "0xA64")]
	[Token(Token = "0x600035E")]
	public static ProBuilderMesh GenerateIcosahedron(PivotLocation pivotType, float radius, int subdivisions, bool weldVertices = true, bool manualUvs = true) { }

	[Address(RVA = "0x1829CD4", Offset = "0x1829CD4", Length = "0x6D8")]
	[Token(Token = "0x600035B")]
	public static ProBuilderMesh GeneratePipe(PivotLocation pivotType, float radius, float height, float thickness, int subdivAxis, int subdivHeight) { }

	[Address(RVA = "0x1828B1C", Offset = "0x1828B1C", Length = "0x5E8")]
	[Token(Token = "0x600035A")]
	public static ProBuilderMesh GeneratePlane(PivotLocation pivotType, float width, float height, int widthCuts, int heightCuts, Axis axis) { }

	[Address(RVA = "0x1827C4C", Offset = "0x1827C4C", Length = "0x634")]
	[Token(Token = "0x6000358")]
	public static ProBuilderMesh GeneratePrism(PivotLocation pivotType, Vector3 size) { }

	[Address(RVA = "0x182C304", Offset = "0x182C304", Length = "0x3B8")]
	[Token(Token = "0x6000355")]
	internal static ProBuilderMesh GenerateStair(PivotLocation pivotType, int steps, float width, float height, float depth, bool sidesGoToFloor, bool generateBack, bool platformsOnly) { }

	[Address(RVA = "0x182651C", Offset = "0x182651C", Length = "0x980")]
	[Token(Token = "0x6000353")]
	public static ProBuilderMesh GenerateStair(PivotLocation pivotType, Vector3 size, int steps, bool buildSides) { }

	[Address(RVA = "0x182BD18", Offset = "0x182BD18", Length = "0x5EC")]
	[Token(Token = "0x6000361")]
	public static ProBuilderMesh GenerateTorus(PivotLocation pivotType, int rows, int columns, float innerRadius, float outerRadius, bool smooth, float horizontalCircumference, float verticalCircumference, bool manualUvs = false) { }

	[Address(RVA = "0x182D484", Offset = "0x182D484", Length = "0x38C")]
	[Token(Token = "0x6000360")]
	private static Vector3[] GetCirclePoints(int segments, float radius, float circumference, Quaternion rotation, float offset) { }

	[Address(RVA = "0x182C8F0", Offset = "0x182C8F0", Length = "0x4C4")]
	[Token(Token = "0x600035F")]
	private static Vector3[] SubdivideIcosahedron(Vector3[] vertices, float radius) { }

}

