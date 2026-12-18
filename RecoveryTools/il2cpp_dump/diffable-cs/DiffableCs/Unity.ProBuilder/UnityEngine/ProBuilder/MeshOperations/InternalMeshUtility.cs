namespace UnityEngine.ProBuilder.MeshOperations;

[Token(Token = "0x20000B1")]
internal static class InternalMeshUtility
{
	[CompilerGenerated]
	[Token(Token = "0x20000B2")]
	private sealed class <>c
	{
		[Token(Token = "0x40002FF")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000300")]
		public static Func<Mesh, Vector3[]> <>9__1_0; //Field offset: 0x8
		[Token(Token = "0x4000301")]
		public static Func<Mesh, Color[]> <>9__1_1; //Field offset: 0x10
		[Token(Token = "0x4000302")]
		public static Func<Mesh, Vector2[]> <>9__1_2; //Field offset: 0x18
		[Token(Token = "0x4000303")]
		public static Func<Mesh, Vector3[]> <>9__2_0; //Field offset: 0x20
		[Token(Token = "0x4000304")]
		public static Func<Mesh, Color[]> <>9__2_1; //Field offset: 0x28
		[Token(Token = "0x4000305")]
		public static Func<Mesh, Vector2[]> <>9__2_2; //Field offset: 0x30
		[Token(Token = "0x4000306")]
		public static Func<Boolean, Boolean> <>9__3_0; //Field offset: 0x38

		[Address(RVA = "0x186BCE0", Offset = "0x186BCE0", Length = "0x5C")]
		[Token(Token = "0x6000578")]
		private static <>c() { }

		[Address(RVA = "0x186BD3C", Offset = "0x186BD3C", Length = "0x8")]
		[Token(Token = "0x6000579")]
		public <>c() { }

		[Address(RVA = "0x186BD44", Offset = "0x186BD44", Length = "0x18")]
		[Token(Token = "0x600057A")]
		internal Vector3[] <CreateMeshWithTransform>b__1_0(Mesh x) { }

		[Address(RVA = "0x186BD5C", Offset = "0x186BD5C", Length = "0x18")]
		[Token(Token = "0x600057B")]
		internal Color[] <CreateMeshWithTransform>b__1_1(Mesh x) { }

		[Address(RVA = "0x186BD74", Offset = "0x186BD74", Length = "0x18")]
		[Token(Token = "0x600057C")]
		internal Vector2[] <CreateMeshWithTransform>b__1_2(Mesh x) { }

		[Address(RVA = "0x186BDD4", Offset = "0x186BDD4", Length = "0xC")]
		[Token(Token = "0x6000580")]
		internal bool <FilterUnusedSubmeshIndexes>b__3_0(bool x) { }

		[Address(RVA = "0x186BD8C", Offset = "0x186BD8C", Length = "0x18")]
		[Token(Token = "0x600057D")]
		internal Vector3[] <ResetPbObjectWithMeshFilter>b__2_0(Mesh x) { }

		[Address(RVA = "0x186BDA4", Offset = "0x186BDA4", Length = "0x18")]
		[Token(Token = "0x600057E")]
		internal Color[] <ResetPbObjectWithMeshFilter>b__2_1(Mesh x) { }

		[Address(RVA = "0x186BDBC", Offset = "0x186BDBC", Length = "0x18")]
		[Token(Token = "0x600057F")]
		internal Vector2[] <ResetPbObjectWithMeshFilter>b__2_2(Mesh x) { }

	}


	[Address(RVA = "0x18682AC", Offset = "0x18682AC", Length = "0x190")]
	[Token(Token = "0x6000574")]
	internal static Vector3 AverageNormalWithIndexes(SharedVertex shared, Int32[] all, IList<Vector3> norm) { }

	[Address(RVA = "0x18697D4", Offset = "0x18697D4", Length = "0xE48")]
	[Token(Token = "0x6000575")]
	public static ProBuilderMesh CreateMeshWithTransform(Transform t, bool preserveFaces) { }

	[Address(RVA = "0x186B7D4", Offset = "0x186B7D4", Length = "0x50C")]
	[Token(Token = "0x6000577")]
	internal static void FilterUnusedSubmeshIndexes(ProBuilderMesh mesh) { }

	[Address(RVA = "0x186A8EC", Offset = "0x186A8EC", Length = "0xEE8")]
	[Token(Token = "0x6000576")]
	public static bool ResetPbObjectWithMeshFilter(ProBuilderMesh pb, bool preserveFaces) { }

}

