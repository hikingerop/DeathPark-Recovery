namespace UnityEngine.Rendering;

[Token(Token = "0x20001D9")]
internal class MeshGizmo : IDisposable
{
	[CompilerGenerated]
	[Token(Token = "0x20001DA")]
	private struct <>c__DisplayClass10_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400091E")]
		public MeshGizmo <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400091F")]
		public Color color; //Field offset: 0x8

	}

	[Token(Token = "0x4000916")]
	public static readonly int vertexCountPerCube; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000917")]
	public Mesh mesh; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000918")]
	private List<Vector3> vertices; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000919")]
	private List<Int32> indices; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400091A")]
	private List<Color> colors; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400091B")]
	private Material wireMaterial; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400091C")]
	private Material dottedWireMaterial; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400091D")]
	private Material solidMaterial; //Field offset: 0x40

	[Address(RVA = "0x195486C", Offset = "0x195486C", Length = "0x4C")]
	[Token(Token = "0x6000DAA")]
	private static MeshGizmo() { }

	[Address(RVA = "0x1953FCC", Offset = "0x1953FCC", Length = "0x17C")]
	[Token(Token = "0x6000DA4")]
	public MeshGizmo(int capacity = 0) { }

	[Address(RVA = "0x19544E0", Offset = "0x19544E0", Length = "0x15C")]
	[CompilerGenerated]
	[Token(Token = "0x6000DAB")]
	private void <AddWireCube>g__AddEdge|10_0(Vector3 p1, Vector3 p2, ref <>c__DisplayClass10_0 unnamed_param_2) { }

	[Address(RVA = "0x19542B4", Offset = "0x19542B4", Length = "0x22C")]
	[Token(Token = "0x6000DA6")]
	public void AddWireCube(Vector3 center, Vector3 size, Color color) { }

	[Address(RVA = "0x1954148", Offset = "0x1954148", Length = "0x16C")]
	[Token(Token = "0x6000DA5")]
	public void Clear() { }

	[Address(RVA = "0x1954810", Offset = "0x1954810", Length = "0x5C")]
	[Token(Token = "0x6000DA9")]
	public override void Dispose() { }

	[Address(RVA = "0x195463C", Offset = "0x195463C", Length = "0x198")]
	[Token(Token = "0x6000DA7")]
	private void DrawMesh(Matrix4x4 trs, Material mat, MeshTopology topology, CompareFunction depthTest, string gizmoName) { }

	[Address(RVA = "0x19547D4", Offset = "0x19547D4", Length = "0x3C")]
	[Token(Token = "0x6000DA8")]
	public void RenderWireframe(Matrix4x4 trs, CompareFunction depthTest = 4, string gizmoName = null) { }

}

