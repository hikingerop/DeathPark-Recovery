namespace UnityEngine.ProBuilder;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Token(Token = "0x2000067")]
public class SceneSelection : IEquatable<SceneSelection>
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400020D")]
	public GameObject gameObject; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400020E")]
	public ProBuilderMesh mesh; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400020F")]
	private List<Int32> m_Vertices; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000210")]
	private List<Edge> m_Edges; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000211")]
	private List<Face> m_Faces; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Obsolete("Use SetSingleVertex")]
	[Token(Token = "0x4000212")]
	public int vertex; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Obsolete("Use SetSingleEdge")]
	[Token(Token = "0x4000213")]
	public Edge edge; //Field offset: 0x3C
	[FieldOffset(Offset = "0x48")]
	[Obsolete("Use SetSingleFace")]
	[Token(Token = "0x4000214")]
	public Face face; //Field offset: 0x48

	[Token(Token = "0x17000083")]
	public List<Edge> edges
	{
		[Address(RVA = "0x18222F0", Offset = "0x18222F0", Length = "0x8")]
		[Token(Token = "0x6000318")]
		 get { } //Length: 8
		[Address(RVA = "0x18222F8", Offset = "0x18222F8", Length = "0x8")]
		[Token(Token = "0x6000319")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000084")]
	public List<Face> faces
	{
		[Address(RVA = "0x1822300", Offset = "0x1822300", Length = "0x8")]
		[Token(Token = "0x600031A")]
		 get { } //Length: 8
		[Address(RVA = "0x1822308", Offset = "0x1822308", Length = "0x8")]
		[Token(Token = "0x600031B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000082")]
	public List<Int32> vertexes
	{
		[Address(RVA = "0x18222E0", Offset = "0x18222E0", Length = "0x8")]
		[Token(Token = "0x6000316")]
		 get { } //Length: 8
		[Address(RVA = "0x18222E8", Offset = "0x18222E8", Length = "0x8")]
		[Token(Token = "0x6000317")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x18226CC", Offset = "0x18226CC", Length = "0x124")]
	[Token(Token = "0x6000321")]
	internal SceneSelection(ProBuilderMesh mesh, List<Edge> edges) { }

	[Address(RVA = "0x1822310", Offset = "0x1822310", Length = "0x118")]
	[Token(Token = "0x600031C")]
	public SceneSelection(GameObject gameObject = null) { }

	[Address(RVA = "0x1822428", Offset = "0x1822428", Length = "0xC0")]
	[Token(Token = "0x600031D")]
	public SceneSelection(ProBuilderMesh mesh, int vertex) { }

	[Address(RVA = "0x182260C", Offset = "0x182260C", Length = "0xC0")]
	[Token(Token = "0x600031E")]
	public SceneSelection(ProBuilderMesh mesh, Edge edge) { }

	[Address(RVA = "0x18227F0", Offset = "0x18227F0", Length = "0xB8")]
	[Token(Token = "0x600031F")]
	public SceneSelection(ProBuilderMesh mesh, Face face) { }

	[Address(RVA = "0x18224E8", Offset = "0x18224E8", Length = "0x124")]
	[Token(Token = "0x6000320")]
	internal SceneSelection(ProBuilderMesh mesh, List<Int32> vertexes) { }

	[Address(RVA = "0x18228A8", Offset = "0x18228A8", Length = "0x124")]
	[Token(Token = "0x6000322")]
	internal SceneSelection(ProBuilderMesh mesh, List<Face> faces) { }

	[Address(RVA = "0x1822C2C", Offset = "0x1822C2C", Length = "0x170")]
	[Token(Token = "0x6000326")]
	public void Clear() { }

	[Address(RVA = "0x1822D9C", Offset = "0x1822D9C", Length = "0x1EC")]
	[Token(Token = "0x6000327")]
	public void CopyTo(SceneSelection dst) { }

	[Address(RVA = "0x18232EC", Offset = "0x18232EC", Length = "0x100")]
	[Token(Token = "0x600032A")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1823200", Offset = "0x1823200", Length = "0xEC")]
	[Token(Token = "0x6000329")]
	public override bool Equals(SceneSelection other) { }

	[Address(RVA = "0x18222F0", Offset = "0x18222F0", Length = "0x8")]
	[Token(Token = "0x6000318")]
	public List<Edge> get_edges() { }

	[Address(RVA = "0x1822300", Offset = "0x1822300", Length = "0x8")]
	[Token(Token = "0x600031A")]
	public List<Face> get_faces() { }

	[Address(RVA = "0x18222E0", Offset = "0x18222E0", Length = "0x8")]
	[Token(Token = "0x6000316")]
	public List<Int32> get_vertexes() { }

	[Address(RVA = "0x18233EC", Offset = "0x18233EC", Length = "0x154")]
	[Token(Token = "0x600032B")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1823540", Offset = "0x1823540", Length = "0x8")]
	[Token(Token = "0x600032C")]
	public static bool op_Equality(SceneSelection left, SceneSelection right) { }

	[Address(RVA = "0x1823548", Offset = "0x1823548", Length = "0x1C")]
	[Token(Token = "0x600032D")]
	public static bool op_Inequality(SceneSelection left, SceneSelection right) { }

	[Address(RVA = "0x18222F8", Offset = "0x18222F8", Length = "0x8")]
	[Token(Token = "0x6000319")]
	public void set_edges(List<Edge> value) { }

	[Address(RVA = "0x1822308", Offset = "0x1822308", Length = "0x8")]
	[Token(Token = "0x600031B")]
	public void set_faces(List<Face> value) { }

	[Address(RVA = "0x18222E8", Offset = "0x18222E8", Length = "0x8")]
	[Token(Token = "0x6000317")]
	public void set_vertexes(List<Int32> value) { }

	[Address(RVA = "0x1822B5C", Offset = "0x1822B5C", Length = "0xD0")]
	[Token(Token = "0x6000325")]
	public void SetSingleEdge(Edge edge) { }

	[Address(RVA = "0x18229CC", Offset = "0x18229CC", Length = "0xC0")]
	[Token(Token = "0x6000323")]
	public void SetSingleFace(Face face) { }

	[Address(RVA = "0x1822A8C", Offset = "0x1822A8C", Length = "0xD0")]
	[Token(Token = "0x6000324")]
	public void SetSingleVertex(int vertex) { }

	[Address(RVA = "0x1822F88", Offset = "0x1822F88", Length = "0x278")]
	[Token(Token = "0x6000328")]
	public virtual string ToString() { }

}

