namespace UnityEngine.UI;

[Token(Token = "0x2000081")]
public class VertexHelper : IDisposable
{
	[Token(Token = "0x400026C")]
	private static readonly Vector4 s_DefaultTangent; //Field offset: 0x0
	[Token(Token = "0x400026D")]
	private static readonly Vector3 s_DefaultNormal; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000263")]
	private List<Vector3> m_Positions; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000264")]
	private List<Color32> m_Colors; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000265")]
	private List<Vector4> m_Uv0S; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000266")]
	private List<Vector4> m_Uv1S; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000267")]
	private List<Vector4> m_Uv2S; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000268")]
	private List<Vector4> m_Uv3S; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000269")]
	private List<Vector3> m_Normals; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400026A")]
	private List<Vector4> m_Tangents; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400026B")]
	private List<Int32> m_Indices; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400026E")]
	private bool m_ListsInitalized; //Field offset: 0x58

	[Token(Token = "0x17000153")]
	public int currentIndexCount
	{
		[Address(RVA = "0x1CFE15C", Offset = "0x1CFE15C", Length = "0x4C")]
		[Token(Token = "0x6000520")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000152")]
	public int currentVertCount
	{
		[Address(RVA = "0x1CFE110", Offset = "0x1CFE110", Length = "0x4C")]
		[Token(Token = "0x600051F")]
		 get { } //Length: 76
	}

	[Address(RVA = "0x1CFEAF8", Offset = "0x1CFEAF8", Length = "0x98")]
	[Token(Token = "0x600052D")]
	private static VertexHelper() { }

	[Address(RVA = "0x1CFDB68", Offset = "0x1CFDB68", Length = "0x8")]
	[Token(Token = "0x600051A")]
	public VertexHelper() { }

	[Address(RVA = "0x1CFDB70", Offset = "0x1CFDB70", Length = "0x23C")]
	[Token(Token = "0x600051B")]
	public VertexHelper(Mesh m) { }

	[Address(RVA = "0x1CEE47C", Offset = "0x1CEE47C", Length = "0xB0")]
	[Token(Token = "0x6000528")]
	public void AddTriangle(int idx0, int idx1, int idx2) { }

	[Address(RVA = "0x1CFAE80", Offset = "0x1CFAE80", Length = "0x10C")]
	[Token(Token = "0x6000529")]
	public void AddUIVertexQuad(UIVertex[] verts) { }

	[Address(RVA = "0x1CFE9AC", Offset = "0x1CFE9AC", Length = "0xAC")]
	[Token(Token = "0x600052A")]
	public void AddUIVertexStream(List<UIVertex> verts, List<Int32> indices) { }

	[Address(RVA = "0x1CFEA58", Offset = "0x1CFEA58", Length = "0x50")]
	[Token(Token = "0x600052B")]
	public void AddUIVertexTriangleStream(List<UIVertex> verts) { }

	[Address(RVA = "0x1CFE640", Offset = "0x1CFE640", Length = "0x1C0")]
	[Token(Token = "0x6000524")]
	public void AddVert(Vector3 position, Color32 color, Vector4 uv0, Vector4 uv1, Vector4 uv2, Vector4 uv3, Vector3 normal, Vector4 tangent) { }

	[Address(RVA = "0x1CFE918", Offset = "0x1CFE918", Length = "0x94")]
	[Token(Token = "0x6000527")]
	public void AddVert(UIVertex v) { }

	[Address(RVA = "0x1CFE800", Offset = "0x1CFE800", Length = "0x118")]
	[Token(Token = "0x6000525")]
	public void AddVert(Vector3 position, Color32 color, Vector4 uv0, Vector4 uv1, Vector3 normal, Vector4 tangent) { }

	[Address(RVA = "0x1CEE34C", Offset = "0x1CEE34C", Length = "0x130")]
	[Token(Token = "0x6000526")]
	public void AddVert(Vector3 position, Color32 color, Vector4 uv0) { }

	[Address(RVA = "0x1CEDFC0", Offset = "0x1CEDFC0", Length = "0x38C")]
	[Token(Token = "0x600051E")]
	public void Clear() { }

	[Address(RVA = "0x1CFDF54", Offset = "0x1CFDF54", Length = "0x1BC")]
	[Token(Token = "0x600051D")]
	public override void Dispose() { }

	[Address(RVA = "0x1CFE4E0", Offset = "0x1CFE4E0", Length = "0x160")]
	[Token(Token = "0x6000523")]
	public void FillMesh(Mesh mesh) { }

	[Address(RVA = "0x1CFE15C", Offset = "0x1CFE15C", Length = "0x4C")]
	[Token(Token = "0x6000520")]
	public int get_currentIndexCount() { }

	[Address(RVA = "0x1CFE110", Offset = "0x1CFE110", Length = "0x4C")]
	[Token(Token = "0x600051F")]
	public int get_currentVertCount() { }

	[Address(RVA = "0x1CFEAA8", Offset = "0x1CFEAA8", Length = "0x50")]
	[Token(Token = "0x600052C")]
	public void GetUIVertexStream(List<UIVertex> stream) { }

	[Address(RVA = "0x1CFDDAC", Offset = "0x1CFDDAC", Length = "0x1A8")]
	[Token(Token = "0x600051C")]
	private void InitializeListIfRequired() { }

	[Address(RVA = "0x1CFE1A8", Offset = "0x1CFE1A8", Length = "0x19C")]
	[Token(Token = "0x6000521")]
	public void PopulateUIVertex(ref UIVertex vertex, int i) { }

	[Address(RVA = "0x1CFE344", Offset = "0x1CFE344", Length = "0x19C")]
	[Token(Token = "0x6000522")]
	public void SetUIVertex(UIVertex vertex, int i) { }

}

