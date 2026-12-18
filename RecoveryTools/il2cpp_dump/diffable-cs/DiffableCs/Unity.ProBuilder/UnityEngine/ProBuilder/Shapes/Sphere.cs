namespace UnityEngine.ProBuilder.Shapes;

[Shape("Sphere")]
[Token(Token = "0x2000093")]
public class Sphere : Shape
{
	[Token(Token = "0x40002A3")]
	private static readonly Vector3[] k_IcosphereVertices; //Field offset: 0x0
	[Token(Token = "0x40002A4")]
	private static readonly Int32[] k_IcosphereTriangles; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Range(1, 5)]
	[SerializeField]
	[Token(Token = "0x40002A5")]
	private int m_Subdivisions; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40002A6")]
	private int m_BottomMostVertexIndex; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x40002A7")]
	private bool m_Smooth; //Field offset: 0x18

	[Address(RVA = "0x18438C8", Offset = "0x18438C8", Length = "0x1E4")]
	[Token(Token = "0x60004B4")]
	private static Sphere() { }

	[Address(RVA = "0x18438B0", Offset = "0x18438B0", Length = "0x18")]
	[Token(Token = "0x60004B3")]
	public Sphere() { }

	[Address(RVA = "0x1842A18", Offset = "0x1842A18", Length = "0x84")]
	[Token(Token = "0x60004AF")]
	public virtual void CopyShape(Shape shape) { }

	[Address(RVA = "0x1842AF8", Offset = "0x1842AF8", Length = "0x8F4")]
	[Token(Token = "0x60004B1")]
	public virtual Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	[Address(RVA = "0x1842A08", Offset = "0x1842A08", Length = "0x10")]
	[Token(Token = "0x60004AE")]
	internal virtual void SetParametersToBuiltInShape() { }

	[Address(RVA = "0x18433EC", Offset = "0x18433EC", Length = "0x4C4")]
	[Token(Token = "0x60004B2")]
	private static Vector3[] SubdivideIcosahedron(Vector3[] vertices, float radius) { }

	[Address(RVA = "0x1842A9C", Offset = "0x1842A9C", Length = "0x5C")]
	[Token(Token = "0x60004B0")]
	public virtual Bounds UpdateBounds(ProBuilderMesh mesh, Vector3 size, Quaternion rotation, Bounds bounds) { }

}

