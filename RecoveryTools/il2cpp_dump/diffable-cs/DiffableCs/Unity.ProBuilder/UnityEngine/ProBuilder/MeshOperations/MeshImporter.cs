namespace UnityEngine.ProBuilder.MeshOperations;

[Token(Token = "0x20000B7")]
public sealed class MeshImporter
{
	[CompilerGenerated]
	[Token(Token = "0x20000B8")]
	private sealed class <>c
	{
		[Token(Token = "0x4000312")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000313")]
		public static Func<Vertex, Vector3> <>9__9_0; //Field offset: 0x8

		[Address(RVA = "0x186E790", Offset = "0x186E790", Length = "0x5C")]
		[Token(Token = "0x6000597")]
		private static <>c() { }

		[Address(RVA = "0x186E7EC", Offset = "0x186E7EC", Length = "0x8")]
		[Token(Token = "0x6000598")]
		public <>c() { }

		[Address(RVA = "0x186E7F4", Offset = "0x186E7F4", Length = "0x18")]
		[Token(Token = "0x6000599")]
		internal Vector3 <Import>b__9_0(Vertex x) { }

	}

	[Token(Token = "0x400030D")]
	private static readonly MeshImportSettings k_DefaultImportSettings; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400030E")]
	private Mesh m_SourceMesh; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400030F")]
	private Material[] m_SourceMaterials; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000310")]
	private ProBuilderMesh m_Destination; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000311")]
	private Vertex[] m_Vertices; //Field offset: 0x28

	[Address(RVA = "0x186E700", Offset = "0x186E700", Length = "0x90")]
	[Token(Token = "0x6000596")]
	private static MeshImporter() { }

	[Address(RVA = "0x186D214", Offset = "0x186D214", Length = "0x178")]
	[Token(Token = "0x6000591")]
	public MeshImporter(GameObject gameObject) { }

	[Address(RVA = "0x186D38C", Offset = "0x186D38C", Length = "0x120")]
	[Token(Token = "0x6000592")]
	public MeshImporter(Mesh sourceMesh, Material[] sourceMaterials, ProBuilderMesh destination) { }

	[Address(RVA = "0x186D4AC", Offset = "0x186D4AC", Length = "0x28")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete]
	[Token(Token = "0x6000593")]
	public MeshImporter(ProBuilderMesh destination) { }

	[Address(RVA = "0x186D4D4", Offset = "0x186D4D4", Length = "0x1B8")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete]
	[Token(Token = "0x6000594")]
	public bool Import(GameObject go, MeshImportSettings importSettings = null) { }

	[Address(RVA = "0x186D68C", Offset = "0x186D68C", Length = "0x818")]
	[Token(Token = "0x6000595")]
	public void Import(MeshImportSettings importSettings = null) { }

}

