namespace UnityEngine.ProBuilder;

[Token(Token = "0x200007C")]
internal static class UvUnwrapping
{
	[CompilerGenerated]
	[Token(Token = "0x200007E")]
	private sealed class <>c
	{
		[Token(Token = "0x4000262")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000263")]
		public static Func<Face, Boolean> <>9__0_0; //Field offset: 0x8

		[Address(RVA = "0x1836404", Offset = "0x1836404", Length = "0x5C")]
		[Token(Token = "0x60003DA")]
		private static <>c() { }

		[Address(RVA = "0x1836460", Offset = "0x1836460", Length = "0x8")]
		[Token(Token = "0x60003DB")]
		public <>c() { }

		[Address(RVA = "0x1836468", Offset = "0x1836468", Length = "0x14")]
		[Token(Token = "0x60003DC")]
		internal bool <SetAutoUV>b__0_0(Face x) { }

	}

	[Token(Token = "0x200007D")]
	public struct UVTransform
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400025F")]
		public Vector2 translation; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000260")]
		public float rotation; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000261")]
		public Vector2 scale; //Field offset: 0xC

		[Address(RVA = "0x18362EC", Offset = "0x18362EC", Length = "0x118")]
		[Token(Token = "0x60003D9")]
		public virtual string ToString() { }

	}

	[Token(Token = "0x400025C")]
	private static List<Vector2> s_UVTransformProjectionBuffer; //Field offset: 0x0
	[Token(Token = "0x400025D")]
	private static Vector2 s_TempVector2; //Field offset: 0x8
	[Token(Token = "0x400025E")]
	private static readonly List<Int32> s_IndexBuffer; //Field offset: 0x10

	[Address(RVA = "0x18361D0", Offset = "0x18361D0", Length = "0x11C")]
	[Token(Token = "0x60003D8")]
	private static UvUnwrapping() { }

	[Address(RVA = "0x1835D1C", Offset = "0x1835D1C", Length = "0x390")]
	[Token(Token = "0x60003D6")]
	private static void ApplyUVAnchor(Vector2[] uvs, IList<Int32> indexes, Anchor anchor) { }

	[Address(RVA = "0x1834FF4", Offset = "0x1834FF4", Length = "0x938")]
	[Token(Token = "0x60003D4")]
	private static void ApplyUVSettings(Vector2[] uvs, IList<Int32> indexes, AutoUnwrapSettings uvSettings) { }

	[Address(RVA = "0x1834428", Offset = "0x1834428", Length = "0x60C")]
	[Token(Token = "0x60003CF")]
	internal static UVTransform CalculateDelta(IList<Vector2> src, IList<Int32> srcIndices, IList<Vector2> dst, IList<Int32> dstIndices) { }

	[Address(RVA = "0x182C830", Offset = "0x182C830", Length = "0xC0")]
	[Token(Token = "0x60003D2")]
	internal static void CopyUVs(ProBuilderMesh mesh, Face source, Face dest) { }

	[Address(RVA = "0x1834A34", Offset = "0x1834A34", Length = "0x104")]
	[Token(Token = "0x60003CC")]
	internal static AutoUnwrapSettings GetAutoUnwrapSettings(ProBuilderMesh mesh, Face face) { }

	[Address(RVA = "0x1834C40", Offset = "0x1834C40", Length = "0xB0")]
	[Token(Token = "0x60003CE")]
	private static int GetIndex(IList<Int32> collection, int index) { }

	[Address(RVA = "0x1834CF0", Offset = "0x1834CF0", Length = "0x304")]
	[Token(Token = "0x60003D0")]
	private static Vector2 GetRotatedSize(IList<Vector2> points, IList<Int32> indices, Vector2 center, float rotation) { }

	[Address(RVA = "0x1834B38", Offset = "0x1834B38", Length = "0x108")]
	[Token(Token = "0x60003CD")]
	internal static UVTransform GetUVTransform(ProBuilderMesh mesh, Face face) { }

	[Address(RVA = "0x183592C", Offset = "0x183592C", Length = "0x1DC")]
	[Token(Token = "0x60003D3")]
	internal static void ProjectTextureGroup(ProBuilderMesh mesh, int group, AutoUnwrapSettings unwrapSettings) { }

	[Address(RVA = "0x1835B08", Offset = "0x1835B08", Length = "0x214")]
	[Token(Token = "0x60003D5")]
	private static void ScaleUVs(Vector2[] uvs, IList<Int32> indexes, Vector2 scale, Bounds2D bounds) { }

	[Address(RVA = "0x1834244", Offset = "0x1834244", Length = "0x1E4")]
	[Token(Token = "0x60003CB")]
	internal static void SetAutoAndAlignUnwrapParamsToUVs(ProBuilderMesh mesh, IEnumerable<Face> facesToConvert) { }

	[Address(RVA = "0x18340A4", Offset = "0x18340A4", Length = "0x1A0")]
	[Token(Token = "0x60003CA")]
	internal static void SetAutoUV(ProBuilderMesh mesh, Face[] faces, bool auto) { }

	[Address(RVA = "0x182C6F4", Offset = "0x182C6F4", Length = "0x13C")]
	[Token(Token = "0x60003D1")]
	internal static void Unwrap(ProBuilderMesh mesh, Face face, Vector3 projection = null) { }

	[Address(RVA = "0x18360AC", Offset = "0x18360AC", Length = "0x124")]
	[Token(Token = "0x60003D7")]
	internal static void UpgradeAutoUVScaleOffset(ProBuilderMesh mesh) { }

}

