namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000076")]
public sealed class Submesh
{
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x400024A")]
	internal Int32[] m_Indexes; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x400024B")]
	internal MeshTopology m_Topology; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	[Token(Token = "0x400024C")]
	internal int m_SubmeshIndex; //Field offset: 0x1C

	[Token(Token = "0x17000096")]
	public IEnumerable<Int32> indexes
	{
		[Address(RVA = "0x18320D8", Offset = "0x18320D8", Length = "0x7C")]
		[Token(Token = "0x600039C")]
		 get { } //Length: 124
		[Address(RVA = "0x1832154", Offset = "0x1832154", Length = "0x5C")]
		[Token(Token = "0x600039D")]
		 set { } //Length: 92
	}

	[Token(Token = "0x17000098")]
	public int submeshIndex
	{
		[Address(RVA = "0x18321C0", Offset = "0x18321C0", Length = "0x8")]
		[Token(Token = "0x60003A0")]
		 get { } //Length: 8
		[Address(RVA = "0x18321C8", Offset = "0x18321C8", Length = "0x8")]
		[Token(Token = "0x60003A1")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000097")]
	public MeshTopology topology
	{
		[Address(RVA = "0x18321B0", Offset = "0x18321B0", Length = "0x8")]
		[Token(Token = "0x600039E")]
		 get { } //Length: 8
		[Address(RVA = "0x18321B8", Offset = "0x18321B8", Length = "0x8")]
		[Token(Token = "0x600039F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x18321D0", Offset = "0x18321D0", Length = "0xC0")]
	[Token(Token = "0x60003A2")]
	public Submesh(int submeshIndex, MeshTopology topology, IEnumerable<Int32> indexes) { }

	[Address(RVA = "0x1832290", Offset = "0x1832290", Length = "0xF8")]
	[Token(Token = "0x60003A3")]
	public Submesh(Mesh mesh, int subMeshIndex) { }

	[Address(RVA = "0x18320D8", Offset = "0x18320D8", Length = "0x7C")]
	[Token(Token = "0x600039C")]
	public IEnumerable<Int32> get_indexes() { }

	[Address(RVA = "0x18321C0", Offset = "0x18321C0", Length = "0x8")]
	[Token(Token = "0x60003A0")]
	public int get_submeshIndex() { }

	[Address(RVA = "0x18321B0", Offset = "0x18321B0", Length = "0x8")]
	[Token(Token = "0x600039E")]
	public MeshTopology get_topology() { }

	[Address(RVA = "0x1832484", Offset = "0x1832484", Length = "0x70")]
	[Token(Token = "0x60003A5")]
	internal static int GetSubmeshCount(ProBuilderMesh mesh) { }

	[Address(RVA = "0x18324F4", Offset = "0x18324F4", Length = "0x92C")]
	[Token(Token = "0x60003A6")]
	public static Submesh[] GetSubmeshes(IEnumerable<Face> faces, int submeshCount, MeshTopology preferredTopology = 0) { }

	[Address(RVA = "0x1832E20", Offset = "0x1832E20", Length = "0x12C")]
	[Token(Token = "0x60003A7")]
	internal static void MapFaceMaterialsToSubmeshIndex(ProBuilderMesh mesh) { }

	[Address(RVA = "0x1832154", Offset = "0x1832154", Length = "0x5C")]
	[Token(Token = "0x600039D")]
	public void set_indexes(IEnumerable<Int32> value) { }

	[Address(RVA = "0x18321C8", Offset = "0x18321C8", Length = "0x8")]
	[Token(Token = "0x60003A1")]
	public void set_submeshIndex(int value) { }

	[Address(RVA = "0x18321B8", Offset = "0x18321B8", Length = "0x8")]
	[Token(Token = "0x600039F")]
	public void set_topology(MeshTopology value) { }

	[Address(RVA = "0x1832388", Offset = "0x1832388", Length = "0xFC")]
	[Token(Token = "0x60003A4")]
	public virtual string ToString() { }

}

