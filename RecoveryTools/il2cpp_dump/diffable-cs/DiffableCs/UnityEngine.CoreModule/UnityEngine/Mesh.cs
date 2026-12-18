namespace UnityEngine;

[ExcludeFromPreset]
[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
[RequiredByNativeCode]
[Token(Token = "0x2000104")]
public sealed class Mesh : object
{
	[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
	[StaticAccessor("MeshDataBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x2000105")]
	internal struct MeshData
	{
		[FieldOffset(Offset = "0x0")]
		[NativeDisableUnsafePtrRestriction]
		[Token(Token = "0x4000377")]
		internal IntPtr m_Ptr; //Field offset: 0x0

	}


	[Token(Token = "0x17000102")]
	public Bounds bounds
	{
		[Address(RVA = "0x1A0EE40", Offset = "0x1A0EE40", Length = "0xA4")]
		[Token(Token = "0x6000545")]
		 get { } //Length: 164
		[Address(RVA = "0x1A0EF28", Offset = "0x1A0EF28", Length = "0x80")]
		[Token(Token = "0x6000546")]
		 set { } //Length: 128
	}

	[Token(Token = "0x170000FF")]
	internal bool canAccess
	{
		[Address(RVA = "0x1A0EB60", Offset = "0x1A0EB60", Length = "0x78")]
		[NativeMethod("CanAccessFromScript")]
		[Token(Token = "0x6000541")]
		internal get { } //Length: 120
	}

	[Token(Token = "0x17000108")]
	public Color[] colors
	{
		[Address(RVA = "0x1A0F994", Offset = "0x1A0F994", Length = "0x4C")]
		[Token(Token = "0x6000560")]
		 get { } //Length: 76
		[Address(RVA = "0x1A0F9E0", Offset = "0x1A0F9E0", Length = "0x60")]
		[Token(Token = "0x6000561")]
		 set { } //Length: 96
	}

	[Token(Token = "0x17000109")]
	public Color32[] colors32
	{
		[Address(RVA = "0x1A0FA40", Offset = "0x1A0FA40", Length = "0x54")]
		[Token(Token = "0x6000562")]
		 get { } //Length: 84
		[Address(RVA = "0x1A0FA94", Offset = "0x1A0FA94", Length = "0x68")]
		[Token(Token = "0x6000563")]
		 set { } //Length: 104
	}

	[Token(Token = "0x170000FE")]
	public IndexFormat indexFormat
	{
		[Address(RVA = "0x1A0DFD8", Offset = "0x1A0DFD8", Length = "0x80")]
		[Token(Token = "0x6000537")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000104")]
	public Vector3[] normals
	{
		[Address(RVA = "0x1A0F6E4", Offset = "0x1A0F6E4", Length = "0x4C")]
		[Token(Token = "0x6000558")]
		 get { } //Length: 76
		[Address(RVA = "0x1A0F730", Offset = "0x1A0F730", Length = "0x60")]
		[Token(Token = "0x6000559")]
		 set { } //Length: 96
	}

	[Token(Token = "0x17000101")]
	public int subMeshCount
	{
		[Address(RVA = "0x1A0ECC8", Offset = "0x1A0ECC8", Length = "0x78")]
		[NativeMethod(Name = "GetSubMeshCount")]
		[Token(Token = "0x6000543")]
		 get { } //Length: 120
		[Address(RVA = "0x1A0ED7C", Offset = "0x1A0ED7C", Length = "0x80")]
		[FreeFunction(Name = "MeshScripting::SetSubMeshCount", HasExplicitThis = True)]
		[Token(Token = "0x6000544")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000105")]
	public Vector4[] tangents
	{
		[Address(RVA = "0x1A0F790", Offset = "0x1A0F790", Length = "0x4C")]
		[Token(Token = "0x600055A")]
		 get { } //Length: 76
		[Address(RVA = "0x1A0F7DC", Offset = "0x1A0F7DC", Length = "0x60")]
		[Token(Token = "0x600055B")]
		 set { } //Length: 96
	}

	[Token(Token = "0x1700010A")]
	public Int32[] triangles
	{
		[Address(RVA = "0x1A103E8", Offset = "0x1A103E8", Length = "0x74")]
		[Token(Token = "0x6000580")]
		 get { } //Length: 116
		[Address(RVA = "0x1A1045C", Offset = "0x1A1045C", Length = "0xA4")]
		[Token(Token = "0x6000581")]
		 set { } //Length: 164
	}

	[Token(Token = "0x17000106")]
	public Vector2[] uv
	{
		[Address(RVA = "0x1A0F83C", Offset = "0x1A0F83C", Length = "0x4C")]
		[Token(Token = "0x600055C")]
		 get { } //Length: 76
		[Address(RVA = "0x1A0F888", Offset = "0x1A0F888", Length = "0x60")]
		[Token(Token = "0x600055D")]
		 set { } //Length: 96
	}

	[Token(Token = "0x17000107")]
	public Vector2[] uv2
	{
		[Address(RVA = "0x1A0F8E8", Offset = "0x1A0F8E8", Length = "0x4C")]
		[Token(Token = "0x600055E")]
		 get { } //Length: 76
		[Address(RVA = "0x1A0F934", Offset = "0x1A0F934", Length = "0x60")]
		[Token(Token = "0x600055F")]
		 set { } //Length: 96
	}

	[Token(Token = "0x17000100")]
	public int vertexCount
	{
		[Address(RVA = "0x1A0EC14", Offset = "0x1A0EC14", Length = "0x78")]
		[NativeMethod("GetVertexCount")]
		[Token(Token = "0x6000542")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000103")]
	public Vector3[] vertices
	{
		[Address(RVA = "0x1A0F638", Offset = "0x1A0F638", Length = "0x4C")]
		[Token(Token = "0x6000556")]
		 get { } //Length: 76
		[Address(RVA = "0x1A0F684", Offset = "0x1A0F684", Length = "0x60")]
		[Token(Token = "0x6000557")]
		 set { } //Length: 96
	}

	[Address(RVA = "0x1A0DF58", Offset = "0x1A0DF58", Length = "0x80")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000536")]
	public Mesh() { }

	[Address(RVA = "0x1A102D4", Offset = "0x1A102D4", Length = "0x104")]
	[Token(Token = "0x600057D")]
	private bool CheckCanAccessSubmesh(int submesh, bool errorAboutTriangles) { }

	[Address(RVA = "0x1A103E0", Offset = "0x1A103E0", Length = "0x8")]
	[Token(Token = "0x600057F")]
	private bool CheckCanAccessSubmeshIndices(int submesh) { }

	[Address(RVA = "0x1A103D8", Offset = "0x1A103D8", Length = "0x8")]
	[Token(Token = "0x600057E")]
	private bool CheckCanAccessSubmeshTriangles(int submesh) { }

	[Address(RVA = "0x1A1071C", Offset = "0x1A1071C", Length = "0x19C")]
	[Token(Token = "0x6000587")]
	private void CheckIndicesArrayRange(int valuesLength, int start, int length) { }

	[Address(RVA = "0x1A1107C", Offset = "0x1A1107C", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000597")]
	public void Clear() { }

	[Address(RVA = "0x1A0EFEC", Offset = "0x1A0EFEC", Length = "0x80")]
	[NativeMethod("Clear")]
	[Token(Token = "0x6000547")]
	private void ClearImpl(bool keepVertexLayout) { }

	[Address(RVA = "0x1A0F06C", Offset = "0x1A0F06C", Length = "0x44")]
	[Token(Token = "0x60005AC")]
	private static void ClearImpl_Injected(IntPtr _unity_self, bool keepVertexLayout) { }

	[Address(RVA = "0x1A0F370", Offset = "0x1A0F370", Length = "0x9C")]
	[Token(Token = "0x600054C")]
	internal static int DefaultDimensionForChannel(VertexAttribute channel) { }

	[Address(RVA = "0x1A0EE40", Offset = "0x1A0EE40", Length = "0xA4")]
	[Token(Token = "0x6000545")]
	public Bounds get_bounds() { }

	[Address(RVA = "0x1A0EEE4", Offset = "0x1A0EEE4", Length = "0x44")]
	[Token(Token = "0x60005AA")]
	private static void get_bounds_Injected(IntPtr _unity_self, out Bounds ret) { }

	[Address(RVA = "0x1A0EB60", Offset = "0x1A0EB60", Length = "0x78")]
	[NativeMethod("CanAccessFromScript")]
	[Token(Token = "0x6000541")]
	internal bool get_canAccess() { }

	[Address(RVA = "0x1A0EBD8", Offset = "0x1A0EBD8", Length = "0x3C")]
	[Token(Token = "0x60005A6")]
	private static bool get_canAccess_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0F994", Offset = "0x1A0F994", Length = "0x4C")]
	[Token(Token = "0x6000560")]
	public Color[] get_colors() { }

	[Address(RVA = "0x1A0FA40", Offset = "0x1A0FA40", Length = "0x54")]
	[Token(Token = "0x6000562")]
	public Color32[] get_colors32() { }

	[Address(RVA = "0x1A0F6E4", Offset = "0x1A0F6E4", Length = "0x4C")]
	[Token(Token = "0x6000558")]
	public Vector3[] get_normals() { }

	[Address(RVA = "0x1A0ECC8", Offset = "0x1A0ECC8", Length = "0x78")]
	[NativeMethod(Name = "GetSubMeshCount")]
	[Token(Token = "0x6000543")]
	public int get_subMeshCount() { }

	[Address(RVA = "0x1A0ED40", Offset = "0x1A0ED40", Length = "0x3C")]
	[Token(Token = "0x60005A8")]
	private static int get_subMeshCount_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0F790", Offset = "0x1A0F790", Length = "0x4C")]
	[Token(Token = "0x600055A")]
	public Vector4[] get_tangents() { }

	[Address(RVA = "0x1A103E8", Offset = "0x1A103E8", Length = "0x74")]
	[Token(Token = "0x6000580")]
	public Int32[] get_triangles() { }

	[Address(RVA = "0x1A0F83C", Offset = "0x1A0F83C", Length = "0x4C")]
	[Token(Token = "0x600055C")]
	public Vector2[] get_uv() { }

	[Address(RVA = "0x1A0F8E8", Offset = "0x1A0F8E8", Length = "0x4C")]
	[Token(Token = "0x600055E")]
	public Vector2[] get_uv2() { }

	[Address(RVA = "0x1A0EC14", Offset = "0x1A0EC14", Length = "0x78")]
	[NativeMethod("GetVertexCount")]
	[Token(Token = "0x6000542")]
	public int get_vertexCount() { }

	[Address(RVA = "0x1A0EC8C", Offset = "0x1A0EC8C", Length = "0x3C")]
	[Token(Token = "0x60005A7")]
	private static int get_vertexCount_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0F638", Offset = "0x1A0F638", Length = "0x4C")]
	[Token(Token = "0x6000556")]
	public Vector3[] get_vertices() { }

	[Address(RVA = "0xF3E8F8", Offset = "0xF3E8F8", Length = "0x54")]
	[Token(Token = "0x600054E")]
	private T[] GetAllocArrayFromChannel(VertexAttribute channel) { }

	[Address(RVA = "0xF3E94C", Offset = "0xF3E94C", Length = "0x100")]
	[Token(Token = "0x600054D")]
	private T[] GetAllocArrayFromChannel(VertexAttribute channel, VertexAttributeFormat format, int dim) { }

	[Address(RVA = "0x1A0E958", Offset = "0x1A0E958", Length = "0x98")]
	[FreeFunction(Name = "AllocExtractMeshComponentFromScript", HasExplicitThis = True)]
	[Token(Token = "0x600053F")]
	private Array GetAllocArrayFromChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim) { }

	[Address(RVA = "0x1A0E9F0", Offset = "0x1A0E9F0", Length = "0x5C")]
	[Token(Token = "0x60005A4")]
	private static Array GetAllocArrayFromChannelImpl_Injected(IntPtr _unity_self, VertexAttribute channel, VertexAttributeFormat format, int dim) { }

	[Address(RVA = "0x1A0EA4C", Offset = "0x1A0EA4C", Length = "0xA8")]
	[FreeFunction(Name = "ExtractMeshComponentFromScript", HasExplicitThis = True)]
	[Token(Token = "0x6000540")]
	private void GetArrayFromChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values) { }

	[Address(RVA = "0x1A0EAF4", Offset = "0x1A0EAF4", Length = "0x6C")]
	[Token(Token = "0x60005A5")]
	private static void GetArrayFromChannelImpl_Injected(IntPtr _unity_self, VertexAttribute channel, VertexAttributeFormat format, int dim, Array values) { }

	[Address(RVA = "0x1A106A0", Offset = "0x1A106A0", Length = "0x7C")]
	[Token(Token = "0x6000586")]
	public uint GetIndexCount(int submesh) { }

	[Address(RVA = "0x1A0E09C", Offset = "0x1A0E09C", Length = "0x80")]
	[FreeFunction(Name = "MeshScripting::GetIndexCount", HasExplicitThis = True)]
	[Token(Token = "0x6000538")]
	private uint GetIndexCountImpl(int submesh) { }

	[Address(RVA = "0x1A0E11C", Offset = "0x1A0E11C", Length = "0x44")]
	[Token(Token = "0x600059D")]
	private static uint GetIndexCountImpl_Injected(IntPtr _unity_self, int submesh) { }

	[Address(RVA = "0x1A10618", Offset = "0x1A10618", Length = "0x88")]
	[Token(Token = "0x6000585")]
	public Int32[] GetIndices(int submesh, bool applyBaseVertex) { }

	[Address(RVA = "0x1A10610", Offset = "0x1A10610", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000584")]
	public Int32[] GetIndices(int submesh) { }

	[Address(RVA = "0x1A0E324", Offset = "0x1A0E324", Length = "0x168")]
	[FreeFunction(Name = "MeshScripting::GetIndices", HasExplicitThis = True)]
	[Token(Token = "0x600053A")]
	private Int32[] GetIndicesImpl(int submesh, bool applyBaseVertex) { }

	[Address(RVA = "0x1A0E48C", Offset = "0x1A0E48C", Length = "0x5C")]
	[Token(Token = "0x600059F")]
	private static void GetIndicesImpl_Injected(IntPtr _unity_self, int submesh, bool applyBaseVertex, out BlittableArrayWrapper ret) { }

	[Address(RVA = "0xF3EAB8", Offset = "0xF3EAB8", Length = "0x158")]
	[Token(Token = "0x6000555")]
	private void GetListForChannel(List<T> buffer, int capacity, VertexAttribute channel, int dim, VertexAttributeFormat channelType) { }

	[Address(RVA = "0xF3EA4C", Offset = "0xF3EA4C", Length = "0x6C")]
	[Token(Token = "0x6000554")]
	private void GetListForChannel(List<T> buffer, int capacity, VertexAttribute channel, int dim) { }

	[Address(RVA = "0x1A1117C", Offset = "0x1A1117C", Length = "0xA4")]
	[Token(Token = "0x600059B")]
	public MeshTopology GetTopology(int submesh) { }

	[Address(RVA = "0x1A0F238", Offset = "0x1A0F238", Length = "0x80")]
	[FreeFunction(Name = "MeshScripting::GetPrimitiveType", HasExplicitThis = True)]
	[Token(Token = "0x600054A")]
	private MeshTopology GetTopologyImpl(int submesh) { }

	[Address(RVA = "0x1A0F2B8", Offset = "0x1A0F2B8", Length = "0x44")]
	[Token(Token = "0x60005AF")]
	private static MeshTopology GetTopologyImpl_Injected(IntPtr _unity_self, int submesh) { }

	[Address(RVA = "0x1A10580", Offset = "0x1A10580", Length = "0x8")]
	[Token(Token = "0x6000582")]
	public Int32[] GetTriangles(int submesh) { }

	[Address(RVA = "0x1A10588", Offset = "0x1A10588", Length = "0x88")]
	[Token(Token = "0x6000583")]
	public Int32[] GetTriangles(int submesh, bool applyBaseVertex) { }

	[Address(RVA = "0x1A0E160", Offset = "0x1A0E160", Length = "0x168")]
	[FreeFunction(Name = "MeshScripting::GetTriangles", HasExplicitThis = True)]
	[Token(Token = "0x6000539")]
	private Int32[] GetTrianglesImpl(int submesh, bool applyBaseVertex) { }

	[Address(RVA = "0x1A0E2C8", Offset = "0x1A0E2C8", Length = "0x5C")]
	[Token(Token = "0x600059E")]
	private static void GetTrianglesImpl_Injected(IntPtr _unity_self, int submesh, bool applyBaseVertex, out BlittableArrayWrapper ret) { }

	[Address(RVA = "0x1A0F2FC", Offset = "0x1A0F2FC", Length = "0x74")]
	[Token(Token = "0x600054B")]
	internal static VertexAttribute GetUVChannel(int uvIndex) { }

	[Address(RVA = "0x1A101D4", Offset = "0x1A101D4", Length = "0x64")]
	[Token(Token = "0x600057B")]
	public void GetUVs(int channel, List<Vector4> uvs) { }

	[Address(RVA = "0xF3EC10", Offset = "0xF3EC10", Length = "0x110")]
	[Token(Token = "0x600057A")]
	private void GetUVsImpl(int uvIndex, List<T> uvs, int dim) { }

	[Address(RVA = "0x1A0E720", Offset = "0x1A0E720", Length = "0x80")]
	[FreeFunction(Name = "MeshScripting::HasChannel", HasExplicitThis = True)]
	[Token(Token = "0x600053D")]
	public bool HasVertexAttribute(VertexAttribute attr) { }

	[Address(RVA = "0x1A0E7A0", Offset = "0x1A0E7A0", Length = "0x44")]
	[Token(Token = "0x60005A2")]
	private static bool HasVertexAttribute_Injected(IntPtr _unity_self, VertexAttribute attr) { }

	[Address(RVA = "0x1A0DF1C", Offset = "0x1A0DF1C", Length = "0x3C")]
	[FreeFunction("MeshScripting::CreateMesh")]
	[Token(Token = "0x6000535")]
	private static void Internal_Create(Mesh mono) { }

	[Address(RVA = "0x1A0E65C", Offset = "0x1A0E65C", Length = "0x80")]
	[FreeFunction(Name = "MeshScripting::PrintErrorCantAccessChannel", HasExplicitThis = True)]
	[Token(Token = "0x600053C")]
	private void PrintErrorCantAccessChannel(VertexAttribute ch) { }

	[Address(RVA = "0x1A0E6DC", Offset = "0x1A0E6DC", Length = "0x44")]
	[Token(Token = "0x60005A1")]
	private static void PrintErrorCantAccessChannel_Injected(IntPtr _unity_self, VertexAttribute ch) { }

	[Address(RVA = "0x1A10238", Offset = "0x1A10238", Length = "0x9C")]
	[Token(Token = "0x600057C")]
	private void PrintErrorCantAccessIndices() { }

	[Address(RVA = "0x1A11084", Offset = "0x1A11084", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000598")]
	public void RecalculateBounds() { }

	[Address(RVA = "0x1A1108C", Offset = "0x1A1108C", Length = "0xB8")]
	[Token(Token = "0x6000599")]
	public void RecalculateBounds(MeshUpdateFlags flags) { }

	[Address(RVA = "0x1A0F0B0", Offset = "0x1A0F0B0", Length = "0x80")]
	[NativeMethod("RecalculateBounds")]
	[Token(Token = "0x6000548")]
	private void RecalculateBoundsImpl(MeshUpdateFlags flags) { }

	[Address(RVA = "0x1A0F130", Offset = "0x1A0F130", Length = "0x44")]
	[Token(Token = "0x60005AD")]
	private static void RecalculateBoundsImpl_Injected(IntPtr _unity_self, MeshUpdateFlags flags) { }

	[Address(RVA = "0x1A0EF28", Offset = "0x1A0EF28", Length = "0x80")]
	[Token(Token = "0x6000546")]
	public void set_bounds(Bounds value) { }

	[Address(RVA = "0x1A0EFA8", Offset = "0x1A0EFA8", Length = "0x44")]
	[Token(Token = "0x60005AB")]
	private static void set_bounds_Injected(IntPtr _unity_self, in Bounds value) { }

	[Address(RVA = "0x1A0F9E0", Offset = "0x1A0F9E0", Length = "0x60")]
	[Token(Token = "0x6000561")]
	public void set_colors(Color[] value) { }

	[Address(RVA = "0x1A0FA94", Offset = "0x1A0FA94", Length = "0x68")]
	[Token(Token = "0x6000563")]
	public void set_colors32(Color32[] value) { }

	[Address(RVA = "0x1A0DFD8", Offset = "0x1A0DFD8", Length = "0x80")]
	[Token(Token = "0x6000537")]
	public void set_indexFormat(IndexFormat value) { }

	[Address(RVA = "0x1A0E058", Offset = "0x1A0E058", Length = "0x44")]
	[Token(Token = "0x600059C")]
	private static void set_indexFormat_Injected(IntPtr _unity_self, IndexFormat value) { }

	[Address(RVA = "0x1A0F730", Offset = "0x1A0F730", Length = "0x60")]
	[Token(Token = "0x6000559")]
	public void set_normals(Vector3[] value) { }

	[Address(RVA = "0x1A0ED7C", Offset = "0x1A0ED7C", Length = "0x80")]
	[FreeFunction(Name = "MeshScripting::SetSubMeshCount", HasExplicitThis = True)]
	[Token(Token = "0x6000544")]
	public void set_subMeshCount(int value) { }

	[Address(RVA = "0x1A0EDFC", Offset = "0x1A0EDFC", Length = "0x44")]
	[Token(Token = "0x60005A9")]
	private static void set_subMeshCount_Injected(IntPtr _unity_self, int value) { }

	[Address(RVA = "0x1A0F7DC", Offset = "0x1A0F7DC", Length = "0x60")]
	[Token(Token = "0x600055B")]
	public void set_tangents(Vector4[] value) { }

	[Address(RVA = "0x1A1045C", Offset = "0x1A1045C", Length = "0xA4")]
	[Token(Token = "0x6000581")]
	public void set_triangles(Int32[] value) { }

	[Address(RVA = "0x1A0F888", Offset = "0x1A0F888", Length = "0x60")]
	[Token(Token = "0x600055D")]
	public void set_uv(Vector2[] value) { }

	[Address(RVA = "0x1A0F934", Offset = "0x1A0F934", Length = "0x60")]
	[Token(Token = "0x600055F")]
	public void set_uv2(Vector2[] value) { }

	[Address(RVA = "0x1A0F684", Offset = "0x1A0F684", Length = "0x60")]
	[Token(Token = "0x6000557")]
	public void set_vertices(Vector3[] value) { }

	[Address(RVA = "0xF3ED20", Offset = "0xF3ED20", Length = "0x7C")]
	[Token(Token = "0x6000551")]
	private void SetArrayForChannel(VertexAttribute channel, T[] values, MeshUpdateFlags flags = 0) { }

	[Address(RVA = "0xF3ED9C", Offset = "0xF3ED9C", Length = "0x7C")]
	[Token(Token = "0x6000550")]
	private void SetArrayForChannel(VertexAttribute channel, VertexAttributeFormat format, int dim, T[] values, MeshUpdateFlags flags = 0) { }

	[Address(RVA = "0x1A0E7E4", Offset = "0x1A0E7E4", Length = "0xD8")]
	[FreeFunction(Name = "SetMeshComponentFromArrayFromScript", HasExplicitThis = True)]
	[Token(Token = "0x600053E")]
	private void SetArrayForChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values, int arraySize, int valuesStart, int valuesCount, MeshUpdateFlags flags) { }

	[Address(RVA = "0x1A0E8BC", Offset = "0x1A0E8BC", Length = "0x9C")]
	[Token(Token = "0x60005A3")]
	private static void SetArrayForChannelImpl_Injected(IntPtr _unity_self, VertexAttribute channel, VertexAttributeFormat format, int dim, Array values, int arraySize, int valuesStart, int valuesCount, MeshUpdateFlags flags) { }

	[Address(RVA = "0x1A0FDCC", Offset = "0x1A0FDCC", Length = "0x6C")]
	[Token(Token = "0x600056D")]
	public void SetColors(List<Color> inColors) { }

	[Address(RVA = "0x1A0FE38", Offset = "0x1A0FE38", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x600056E")]
	public void SetColors(List<Color> inColors, int start, int length) { }

	[Address(RVA = "0x1A0FE40", Offset = "0x1A0FE40", Length = "0x7C")]
	[Token(Token = "0x600056F")]
	public void SetColors(List<Color> inColors, int start, int length, MeshUpdateFlags flags) { }

	[Address(RVA = "0x1A0FF30", Offset = "0x1A0FF30", Length = "0x94")]
	[Token(Token = "0x6000572")]
	public void SetColors(List<Color32> inColors, int start, int length, MeshUpdateFlags flags) { }

	[Address(RVA = "0x1A0FF28", Offset = "0x1A0FF28", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000571")]
	public void SetColors(List<Color32> inColors, int start, int length) { }

	[Address(RVA = "0x1A0FEBC", Offset = "0x1A0FEBC", Length = "0x6C")]
	[Token(Token = "0x6000570")]
	public void SetColors(List<Color32> inColors) { }

	[Address(RVA = "0x1A10F54", Offset = "0x1A10F54", Length = "0x128")]
	[Token(Token = "0x6000596")]
	public void SetIndices(List<Int32> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	[Address(RVA = "0x1A10EB0", Offset = "0x1A10EB0", Length = "0xA4")]
	[Token(Token = "0x6000595")]
	public void SetIndices(List<Int32> indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	[Address(RVA = "0x1A10E08", Offset = "0x1A10E08", Length = "0xA8")]
	[Token(Token = "0x6000594")]
	public void SetIndices(UInt16[] indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	[Address(RVA = "0x1A10D94", Offset = "0x1A10D94", Length = "0x74")]
	[Token(Token = "0x6000593")]
	public void SetIndices(UInt16[] indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	[Address(RVA = "0x1A10CEC", Offset = "0x1A10CEC", Length = "0xA8")]
	[Token(Token = "0x6000592")]
	public void SetIndices(Int32[] indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	[Address(RVA = "0x1A10C10", Offset = "0x1A10C10", Length = "0x74")]
	[Token(Token = "0x6000591")]
	public void SetIndices(Int32[] indices, MeshTopology topology, int submesh, bool calculateBounds, int baseVertex) { }

	[Address(RVA = "0x1A10C84", Offset = "0x1A10C84", Length = "0x68")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000590")]
	public void SetIndices(Int32[] indices, MeshTopology topology, int submesh, bool calculateBounds) { }

	[Address(RVA = "0x1A10BAC", Offset = "0x1A10BAC", Length = "0x64")]
	[ExcludeFromDocs]
	[Token(Token = "0x600058F")]
	public void SetIndices(Int32[] indices, MeshTopology topology, int submesh) { }

	[Address(RVA = "0x1A0E4E8", Offset = "0x1A0E4E8", Length = "0xD8")]
	[FreeFunction(Name = "SetMeshIndicesFromScript", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x600053B")]
	private void SetIndicesImpl(int submesh, MeshTopology topology, IndexFormat indicesFormat, Array indices, int arrayStart, int arraySize, bool calculateBounds, int baseVertex) { }

	[Address(RVA = "0x1A0E5C0", Offset = "0x1A0E5C0", Length = "0x9C")]
	[Token(Token = "0x60005A0")]
	private static void SetIndicesImpl_Injected(IntPtr _unity_self, int submesh, MeshTopology topology, IndexFormat indicesFormat, Array indices, int arrayStart, int arraySize, bool calculateBounds, int baseVertex) { }

	[Address(RVA = "0xF3EF1C", Offset = "0xF3EF1C", Length = "0x104")]
	[Token(Token = "0x6000552")]
	private void SetListForChannel(VertexAttribute channel, VertexAttributeFormat format, int dim, List<T> values, int start, int length, MeshUpdateFlags flags) { }

	[Address(RVA = "0xF3EE18", Offset = "0xF3EE18", Length = "0x104")]
	[Token(Token = "0x6000553")]
	private void SetListForChannel(VertexAttribute channel, List<T> values, int start, int length, MeshUpdateFlags flags) { }

	[Address(RVA = "0x1A0FC60", Offset = "0x1A0FC60", Length = "0x7C")]
	[Token(Token = "0x6000569")]
	public void SetNormals(List<Vector3> inNormals, int start, int length, MeshUpdateFlags flags) { }

	[Address(RVA = "0x1A0FBEC", Offset = "0x1A0FBEC", Length = "0x6C")]
	[Token(Token = "0x6000567")]
	public void SetNormals(List<Vector3> inNormals) { }

	[Address(RVA = "0x1A0FC58", Offset = "0x1A0FC58", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000568")]
	public void SetNormals(List<Vector3> inNormals, int start, int length) { }

	[Address(RVA = "0x1A0F40C", Offset = "0x1A0F40C", Length = "0x22C")]
	[Token(Token = "0x600054F")]
	private void SetSizedArrayForChannel(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values, int valuesArrayLength, int valuesStart, int valuesCount, MeshUpdateFlags flags) { }

	[Address(RVA = "0x1A0FCDC", Offset = "0x1A0FCDC", Length = "0x6C")]
	[Token(Token = "0x600056A")]
	public void SetTangents(List<Vector4> inTangents) { }

	[Address(RVA = "0x1A0FD48", Offset = "0x1A0FD48", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x600056B")]
	public void SetTangents(List<Vector4> inTangents, int start, int length) { }

	[Address(RVA = "0x1A0FD50", Offset = "0x1A0FD50", Length = "0x7C")]
	[Token(Token = "0x600056C")]
	public void SetTangents(List<Vector4> inTangents, int start, int length, MeshUpdateFlags flags) { }

	[Address(RVA = "0x1A109F4", Offset = "0x1A109F4", Length = "0xC")]
	[ExcludeFromDocs]
	[Token(Token = "0x600058C")]
	public void SetTriangles(List<Int32> triangles, int submesh) { }

	[Address(RVA = "0x1A10A00", Offset = "0x1A10A00", Length = "0x88")]
	[Token(Token = "0x600058D")]
	public void SetTriangles(List<Int32> triangles, int submesh, bool calculateBounds, int baseVertex) { }

	[Address(RVA = "0x1A10958", Offset = "0x1A10958", Length = "0x9C")]
	[Token(Token = "0x600058B")]
	public void SetTriangles(Int32[] triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	[Address(RVA = "0x1A10900", Offset = "0x1A10900", Length = "0x58")]
	[Token(Token = "0x600058A")]
	public void SetTriangles(Int32[] triangles, int submesh, bool calculateBounds, int baseVertex) { }

	[Address(RVA = "0x1A108B8", Offset = "0x1A108B8", Length = "0x48")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000589")]
	public void SetTriangles(Int32[] triangles, int submesh) { }

	[Address(RVA = "0x1A10A88", Offset = "0x1A10A88", Length = "0x124")]
	[Token(Token = "0x600058E")]
	public void SetTriangles(List<Int32> triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = true, int baseVertex = 0) { }

	[Address(RVA = "0x1A10500", Offset = "0x1A10500", Length = "0x80")]
	[Token(Token = "0x6000588")]
	private void SetTrianglesImpl(int submesh, IndexFormat indicesFormat, Array triangles, int trianglesArrayLength, int start, int length, bool calculateBounds, int baseVertex) { }

	[Address(RVA = "0x1A0FFC4", Offset = "0x1A0FFC4", Length = "0x74")]
	[Token(Token = "0x6000574")]
	public void SetUVs(int channel, List<Vector3> uvs) { }

	[Address(RVA = "0x1A10040", Offset = "0x1A10040", Length = "0x74")]
	[Token(Token = "0x6000575")]
	public void SetUVs(int channel, List<Vector4> uvs) { }

	[Address(RVA = "0x1A10038", Offset = "0x1A10038", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000576")]
	public void SetUVs(int channel, List<Vector3> uvs, int start, int length) { }

	[Address(RVA = "0x1A10148", Offset = "0x1A10148", Length = "0x8C")]
	[Token(Token = "0x6000579")]
	public void SetUVs(int channel, List<Vector4> uvs, int start, int length, MeshUpdateFlags flags) { }

	[Address(RVA = "0x1A100B4", Offset = "0x1A100B4", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000578")]
	public void SetUVs(int channel, List<Vector4> uvs, int start, int length) { }

	[Address(RVA = "0x1A100BC", Offset = "0x1A100BC", Length = "0x8C")]
	[Token(Token = "0x6000577")]
	public void SetUVs(int channel, List<Vector3> uvs, int start, int length, MeshUpdateFlags flags) { }

	[Address(RVA = "0xF3F020", Offset = "0xF3F020", Length = "0x10C")]
	[Token(Token = "0x6000573")]
	private void SetUvsImpl(int uvIndex, int dim, List<T> uvs, int start, int length, MeshUpdateFlags flags) { }

	[Address(RVA = "0x1A0FB70", Offset = "0x1A0FB70", Length = "0x7C")]
	[Token(Token = "0x6000566")]
	public void SetVertices(List<Vector3> inVertices, int start, int length, MeshUpdateFlags flags) { }

	[Address(RVA = "0x1A0FB68", Offset = "0x1A0FB68", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000565")]
	public void SetVertices(List<Vector3> inVertices, int start, int length) { }

	[Address(RVA = "0x1A0FAFC", Offset = "0x1A0FAFC", Length = "0x6C")]
	[Token(Token = "0x6000564")]
	public void SetVertices(List<Vector3> inVertices) { }

	[Address(RVA = "0x1A11144", Offset = "0x1A11144", Length = "0x38")]
	[Token(Token = "0x600059A")]
	public void UploadMeshData(bool markNoLongerReadable) { }

	[Address(RVA = "0x1A0F174", Offset = "0x1A0F174", Length = "0x80")]
	[NativeMethod("UploadMeshData")]
	[Token(Token = "0x6000549")]
	private void UploadMeshDataImpl(bool markNoLongerReadable) { }

	[Address(RVA = "0x1A0F1F4", Offset = "0x1A0F1F4", Length = "0x44")]
	[Token(Token = "0x60005AE")]
	private static void UploadMeshDataImpl_Injected(IntPtr _unity_self, bool markNoLongerReadable) { }

}

