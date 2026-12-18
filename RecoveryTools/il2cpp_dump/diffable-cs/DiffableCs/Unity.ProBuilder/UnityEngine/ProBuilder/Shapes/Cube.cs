namespace UnityEngine.ProBuilder.Shapes;

[Shape("Cube")]
[Token(Token = "0x200008A")]
public class Cube : Shape
{
	[Token(Token = "0x400028C")]
	private static readonly Vector3[] k_CubeVertices; //Field offset: 0x0
	[Token(Token = "0x400028D")]
	private static readonly Int32[] k_CubeTriangles; //Field offset: 0x8

	[Address(RVA = "0x183E948", Offset = "0x183E948", Length = "0x170")]
	[Token(Token = "0x600047D")]
	private static Cube() { }

	[Address(RVA = "0x183E940", Offset = "0x183E940", Length = "0x8")]
	[Token(Token = "0x600047C")]
	public Cube() { }

	[Address(RVA = "0x183E660", Offset = "0x183E660", Length = "0x4")]
	[Token(Token = "0x600047A")]
	public virtual void CopyShape(Shape shape) { }

	[Address(RVA = "0x183E664", Offset = "0x183E664", Length = "0x2DC")]
	[Token(Token = "0x600047B")]
	public virtual Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	[Address(RVA = "0x183E65C", Offset = "0x183E65C", Length = "0x4")]
	[Token(Token = "0x6000479")]
	internal virtual void SetParametersToBuiltInShape() { }

}

