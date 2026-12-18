namespace UnityEngine.ProBuilder;

[DefaultMember("Item")]
[Token(Token = "0x2000024")]
public sealed class Face
{
	[FieldOffset(Offset = "0x10")]
	[FormerlySerializedAs("_indices")]
	[SerializeField]
	[Token(Token = "0x400007A")]
	private Int32[] m_Indexes; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[FormerlySerializedAs("_smoothingGroup")]
	[SerializeField]
	[Token(Token = "0x400007B")]
	private int m_SmoothingGroup; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[FormerlySerializedAs("_uv")]
	[SerializeField]
	[Token(Token = "0x400007C")]
	private AutoUnwrapSettings m_Uv; //Field offset: 0x1C
	[FieldOffset(Offset = "0x40")]
	[FormerlySerializedAs("_mat")]
	[SerializeField]
	[Token(Token = "0x400007D")]
	private Material m_Material; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x400007E")]
	private int m_SubmeshIndex; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[FormerlySerializedAs("manualUV")]
	[SerializeField]
	[Token(Token = "0x400007F")]
	private bool m_ManualUV; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x4000080")]
	internal int elementGroup; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	[Token(Token = "0x4000081")]
	private int m_TextureGroup; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000082")]
	private Int32[] m_DistinctIndexes; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000083")]
	private Edge[] m_Edges; //Field offset: 0x60

	[Token(Token = "0x17000030")]
	public ReadOnlyCollection<Int32> distinctIndexes
	{
		[Address(RVA = "0x17F94D4", Offset = "0x17F94D4", Length = "0x8C")]
		[Token(Token = "0x60000E9")]
		 get { } //Length: 140
	}

	[Token(Token = "0x1700002F")]
	internal Int32[] distinctIndexesInternal
	{
		[Address(RVA = "0x17F8BB8", Offset = "0x17F8BB8", Length = "0x14")]
		[Token(Token = "0x60000E8")]
		internal get { } //Length: 20
	}

	[Token(Token = "0x17000032")]
	public ReadOnlyCollection<Edge> edges
	{
		[Address(RVA = "0x17F9804", Offset = "0x17F9804", Length = "0x8C")]
		[Token(Token = "0x60000EB")]
		 get { } //Length: 140
	}

	[Token(Token = "0x17000031")]
	internal Edge[] edgesInternal
	{
		[Address(RVA = "0x17F9104", Offset = "0x17F9104", Length = "0x14")]
		[Token(Token = "0x60000EA")]
		internal get { } //Length: 20
	}

	[Token(Token = "0x1700002E")]
	public ReadOnlyCollection<Int32> indexes
	{
		[Address(RVA = "0x17F92E0", Offset = "0x17F92E0", Length = "0x7C")]
		[Token(Token = "0x60000E6")]
		 get { } //Length: 124
	}

	[Token(Token = "0x1700002D")]
	internal Int32[] indexesInternal
	{
		[Address(RVA = "0x17F9214", Offset = "0x17F9214", Length = "0x8")]
		[Token(Token = "0x60000E4")]
		internal get { } //Length: 8
		[Address(RVA = "0x17F921C", Offset = "0x17F921C", Length = "0xBC")]
		[Token(Token = "0x60000E5")]
		internal set { } //Length: 188
	}

	[Token(Token = "0x17000037")]
	public int Item
	{
		[Address(RVA = "0x17F98E0", Offset = "0x17F98E0", Length = "0x30")]
		[Token(Token = "0x60000F4")]
		 get { } //Length: 48
	}

	[Token(Token = "0x1700002B")]
	public bool manualUV
	{
		[Address(RVA = "0x17F91F4", Offset = "0x17F91F4", Length = "0x8")]
		[Token(Token = "0x60000E0")]
		 get { } //Length: 8
		[Address(RVA = "0x17F91FC", Offset = "0x17F91FC", Length = "0x8")]
		[Token(Token = "0x60000E1")]
		 set { } //Length: 8
	}

	[Obsolete("Face.material is deprecated. Please use submeshIndex instead.")]
	[Token(Token = "0x17000034")]
	public Material material
	{
		[Address(RVA = "0x17F98A0", Offset = "0x17F98A0", Length = "0x8")]
		[Token(Token = "0x60000EE")]
		 get { } //Length: 8
		[Address(RVA = "0x17F98A8", Offset = "0x17F98A8", Length = "0x8")]
		[Token(Token = "0x60000EF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000033")]
	public int smoothingGroup
	{
		[Address(RVA = "0x17F9890", Offset = "0x17F9890", Length = "0x8")]
		[Token(Token = "0x60000EC")]
		 get { } //Length: 8
		[Address(RVA = "0x17F9898", Offset = "0x17F9898", Length = "0x8")]
		[Token(Token = "0x60000ED")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000035")]
	public int submeshIndex
	{
		[Address(RVA = "0x17F98B0", Offset = "0x17F98B0", Length = "0x8")]
		[Token(Token = "0x60000F0")]
		 get { } //Length: 8
		[Address(RVA = "0x17F98B8", Offset = "0x17F98B8", Length = "0x8")]
		[Token(Token = "0x60000F1")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002C")]
	public int textureGroup
	{
		[Address(RVA = "0x17F9204", Offset = "0x17F9204", Length = "0x8")]
		[Token(Token = "0x60000E2")]
		 get { } //Length: 8
		[Address(RVA = "0x17F920C", Offset = "0x17F920C", Length = "0x8")]
		[Token(Token = "0x60000E3")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000036")]
	public AutoUnwrapSettings uv
	{
		[Address(RVA = "0x17F98C0", Offset = "0x17F98C0", Length = "0x10")]
		[Token(Token = "0x60000F2")]
		 get { } //Length: 16
		[Address(RVA = "0x17F98D0", Offset = "0x17F98D0", Length = "0x10")]
		[Token(Token = "0x60000F3")]
		 set { } //Length: 16
	}

	[Address(RVA = "0x17F9B1C", Offset = "0x17F9B1C", Length = "0x2C")]
	[Token(Token = "0x60000F9")]
	public Face(Face other) { }

	[Address(RVA = "0x17F9A78", Offset = "0x17F9A78", Length = "0xA4")]
	[Token(Token = "0x60000F8")]
	internal Face(IEnumerable<Int32> triangles, int submeshIndex, AutoUnwrapSettings u, int smoothing, int texture, int element, bool manualUVs) { }

	[Address(RVA = "0x17F99D0", Offset = "0x17F99D0", Length = "0xA8")]
	[Obsolete("Face.material is deprecated. Please use \"submeshIndex\" instead.")]
	[Token(Token = "0x60000F7")]
	internal Face(Int32[] triangles, Material m, AutoUnwrapSettings u, int smoothing, int texture, int element, bool manualUVs) { }

	[Address(RVA = "0x17F992C", Offset = "0x17F992C", Length = "0xA4")]
	[Token(Token = "0x60000F6")]
	public Face(IEnumerable<Int32> indices) { }

	[Address(RVA = "0x17F9910", Offset = "0x17F9910", Length = "0x1C")]
	[Token(Token = "0x60000F5")]
	public Face() { }

	[Address(RVA = "0x17F9460", Offset = "0x17F9460", Length = "0x74")]
	[Token(Token = "0x60000FD")]
	private Int32[] CacheDistinctIndexes() { }

	[Address(RVA = "0x17F9560", Offset = "0x17F9560", Length = "0x2A4")]
	[Token(Token = "0x60000FC")]
	private Edge[] CacheEdges() { }

	[Address(RVA = "0x17F9C6C", Offset = "0x17F9C6C", Length = "0x94")]
	[Token(Token = "0x60000FE")]
	public bool Contains(int a, int b, int c) { }

	[Address(RVA = "0x17F9B48", Offset = "0x17F9B48", Length = "0x124")]
	[Token(Token = "0x60000FA")]
	public void CopyFrom(Face other) { }

	[Address(RVA = "0x17F94D4", Offset = "0x17F94D4", Length = "0x8C")]
	[Token(Token = "0x60000E9")]
	public ReadOnlyCollection<Int32> get_distinctIndexes() { }

	[Address(RVA = "0x17F8BB8", Offset = "0x17F8BB8", Length = "0x14")]
	[Token(Token = "0x60000E8")]
	internal Int32[] get_distinctIndexesInternal() { }

	[Address(RVA = "0x17F9804", Offset = "0x17F9804", Length = "0x8C")]
	[Token(Token = "0x60000EB")]
	public ReadOnlyCollection<Edge> get_edges() { }

	[Address(RVA = "0x17F9104", Offset = "0x17F9104", Length = "0x14")]
	[Token(Token = "0x60000EA")]
	internal Edge[] get_edgesInternal() { }

	[Address(RVA = "0x17F92E0", Offset = "0x17F92E0", Length = "0x7C")]
	[Token(Token = "0x60000E6")]
	public ReadOnlyCollection<Int32> get_indexes() { }

	[Address(RVA = "0x17F9214", Offset = "0x17F9214", Length = "0x8")]
	[Token(Token = "0x60000E4")]
	internal Int32[] get_indexesInternal() { }

	[Address(RVA = "0x17F98E0", Offset = "0x17F98E0", Length = "0x30")]
	[Token(Token = "0x60000F4")]
	public int get_Item(int i) { }

	[Address(RVA = "0x17F91F4", Offset = "0x17F91F4", Length = "0x8")]
	[Token(Token = "0x60000E0")]
	public bool get_manualUV() { }

	[Address(RVA = "0x17F98A0", Offset = "0x17F98A0", Length = "0x8")]
	[Token(Token = "0x60000EE")]
	public Material get_material() { }

	[Address(RVA = "0x17F9890", Offset = "0x17F9890", Length = "0x8")]
	[Token(Token = "0x60000EC")]
	public int get_smoothingGroup() { }

	[Address(RVA = "0x17F98B0", Offset = "0x17F98B0", Length = "0x8")]
	[Token(Token = "0x60000F0")]
	public int get_submeshIndex() { }

	[Address(RVA = "0x17F9204", Offset = "0x17F9204", Length = "0x8")]
	[Token(Token = "0x60000E2")]
	public int get_textureGroup() { }

	[Address(RVA = "0x17F98C0", Offset = "0x17F98C0", Length = "0x10")]
	[Token(Token = "0x60000F2")]
	public AutoUnwrapSettings get_uv() { }

	[Address(RVA = "0x17FA7B8", Offset = "0x17FA7B8", Length = "0x3B8")]
	[Token(Token = "0x6000107")]
	internal static void GetDistinctIndices(IEnumerable<Face> faces, List<Int32> indices) { }

	[Address(RVA = "0x17FA420", Offset = "0x17FA420", Length = "0x398")]
	[Token(Token = "0x6000106")]
	internal static void GetIndices(IEnumerable<Face> faces, List<Int32> indices) { }

	[Address(RVA = "0x17F92D8", Offset = "0x17F92D8", Length = "0x8")]
	[Token(Token = "0x60000FB")]
	internal void InvalidateCache() { }

	[Address(RVA = "0x17F9D00", Offset = "0x17F9D00", Length = "0x48")]
	[Token(Token = "0x60000FF")]
	public bool IsQuad() { }

	[Address(RVA = "0x17FA3D0", Offset = "0x17FA3D0", Length = "0x50")]
	[Token(Token = "0x6000105")]
	public void Reverse() { }

	[Address(RVA = "0x17F921C", Offset = "0x17F921C", Length = "0xBC")]
	[Token(Token = "0x60000E5")]
	internal void set_indexesInternal(Int32[] value) { }

	[Address(RVA = "0x17F91FC", Offset = "0x17F91FC", Length = "0x8")]
	[Token(Token = "0x60000E1")]
	public void set_manualUV(bool value) { }

	[Address(RVA = "0x17F98A8", Offset = "0x17F98A8", Length = "0x8")]
	[Token(Token = "0x60000EF")]
	public void set_material(Material value) { }

	[Address(RVA = "0x17F9898", Offset = "0x17F9898", Length = "0x8")]
	[Token(Token = "0x60000ED")]
	public void set_smoothingGroup(int value) { }

	[Address(RVA = "0x17F98B8", Offset = "0x17F98B8", Length = "0x8")]
	[Token(Token = "0x60000F1")]
	public void set_submeshIndex(int value) { }

	[Address(RVA = "0x17F920C", Offset = "0x17F920C", Length = "0x8")]
	[Token(Token = "0x60000E3")]
	public void set_textureGroup(int value) { }

	[Address(RVA = "0x17F98D0", Offset = "0x17F98D0", Length = "0x10")]
	[Token(Token = "0x60000F3")]
	public void set_uv(AutoUnwrapSettings value) { }

	[Address(RVA = "0x17F935C", Offset = "0x17F935C", Length = "0x104")]
	[Token(Token = "0x60000E7")]
	public void SetIndexes(IEnumerable<Int32> indices) { }

	[Address(RVA = "0x17FA2E0", Offset = "0x17FA2E0", Length = "0x44")]
	[Token(Token = "0x6000102")]
	public void ShiftIndexes(int offset) { }

	[Address(RVA = "0x17FA374", Offset = "0x17FA374", Length = "0x5C")]
	[Token(Token = "0x6000104")]
	public void ShiftIndexesToZero() { }

	[Address(RVA = "0x17FA324", Offset = "0x17FA324", Length = "0x50")]
	[Token(Token = "0x6000103")]
	private int SmallestIndexValue() { }

	[Address(RVA = "0x17F9D48", Offset = "0x17F9D48", Length = "0x3C8")]
	[Token(Token = "0x6000100")]
	public Int32[] ToQuad() { }

	[Address(RVA = "0x17FA110", Offset = "0x17FA110", Length = "0x1D0")]
	[Token(Token = "0x6000101")]
	public virtual string ToString() { }

	[Address(RVA = "0x17FAB70", Offset = "0x17FAB70", Length = "0x178")]
	[Token(Token = "0x6000108")]
	internal bool TryGetNextEdge(Edge source, int index, ref Edge nextEdge, ref int nextIndex) { }

}

