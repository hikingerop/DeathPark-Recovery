namespace UnityEngine.ProBuilder;

[Token(Token = "0x200005B")]
public static class Projection
{
	[CompilerGenerated]
	[Token(Token = "0x200005C")]
	private sealed class <>c
	{
		[Token(Token = "0x40001F0")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40001F1")]
		public static Comparison<SimpleTuple`2<Single, Vector2>> <>9__6_0; //Field offset: 0x8
		[Token(Token = "0x40001F2")]
		public static Func<SimpleTuple`2<Single, Vector2>, Vector2> <>9__6_1; //Field offset: 0x10

		[Address(RVA = "0x181B1C4", Offset = "0x181B1C4", Length = "0x5C")]
		[Token(Token = "0x60002E6")]
		private static <>c() { }

		[Address(RVA = "0x181B220", Offset = "0x181B220", Length = "0x8")]
		[Token(Token = "0x60002E7")]
		public <>c() { }

		[Address(RVA = "0x181B228", Offset = "0x181B228", Length = "0x150")]
		[Token(Token = "0x60002E8")]
		internal int <Sort>b__6_0(SimpleTuple<Single, Vector2> a, SimpleTuple<Single, Vector2> b) { }

		[Address(RVA = "0x181B378", Offset = "0x181B378", Length = "0xC4")]
		[Token(Token = "0x60002E9")]
		internal Vector2 <Sort>b__6_1(SimpleTuple<Single, Vector2> x) { }

	}


	[Address(RVA = "0x1818598", Offset = "0x1818598", Length = "0x97C")]
	[Token(Token = "0x60002E4")]
	public static Plane FindBestPlane(IList<Vector3> points, IList<Int32> indexes = null) { }

	[Address(RVA = "0x181ACEC", Offset = "0x181ACEC", Length = "0x4D8")]
	[Token(Token = "0x60002E5")]
	internal static Plane FindBestPlane(ProBuilderMesh mesh, int textureGroup) { }

	[Address(RVA = "0x1819960", Offset = "0x1819960", Length = "0xBC")]
	[Token(Token = "0x60002E1")]
	internal static Vector3 GetTangentToAxis(ProjectionAxis axis) { }

	[Address(RVA = "0x1818570", Offset = "0x1818570", Length = "0x28")]
	[Token(Token = "0x60002DA")]
	public static Vector2[] PlanarProject(IList<Vector3> positions, IList<Int32> indexes = null) { }

	[Address(RVA = "0x1818F14", Offset = "0x1818F14", Length = "0x1C0")]
	[Token(Token = "0x60002DB")]
	public static Vector2[] PlanarProject(IList<Vector3> positions, IList<Int32> indexes, Vector3 direction) { }

	[Address(RVA = "0x18190D4", Offset = "0x18190D4", Length = "0x770")]
	[Token(Token = "0x60002DC")]
	internal static void PlanarProject(IList<Vector3> positions, IList<Int32> indexes, Vector3 direction, List<Vector2> results) { }

	[Address(RVA = "0x1819A1C", Offset = "0x1819A1C", Length = "0x480")]
	[Token(Token = "0x60002DD")]
	internal static void PlanarProject(ProBuilderMesh mesh, int textureGroup, AutoUnwrapSettings unwrapSettings) { }

	[Address(RVA = "0x1819E9C", Offset = "0x1819E9C", Length = "0x440")]
	[Token(Token = "0x60002DE")]
	internal static void PlanarProject(ProBuilderMesh mesh, Face face, Vector3 projection = null) { }

	[Address(RVA = "0x181AB3C", Offset = "0x181AB3C", Length = "0x1B0")]
	[Token(Token = "0x60002E2")]
	internal static Vector3 ProjectionAxisToVector(ProjectionAxis axis) { }

	[Address(RVA = "0x181A6A8", Offset = "0x181A6A8", Length = "0x494")]
	[Token(Token = "0x60002E0")]
	internal static IList<Vector2> Sort(IList<Vector2> verts, SortMethod method = 1) { }

	[Address(RVA = "0x181A2DC", Offset = "0x181A2DC", Length = "0x3CC")]
	[Token(Token = "0x60002DF")]
	internal static Vector2[] SphericalProject(IList<Vector3> vertices, IList<Int32> indexes = null) { }

	[Address(RVA = "0x1819844", Offset = "0x1819844", Length = "0x11C")]
	[Token(Token = "0x60002E3")]
	internal static ProjectionAxis VectorToProjectionAxis(Vector3 direction) { }

}

