namespace UnityEngine.ProBuilder.Shapes;

[Token(Token = "0x2000091")]
public abstract class Shape
{

	[Address(RVA = "0x183D9B0", Offset = "0x183D9B0", Length = "0x8")]
	[Token(Token = "0x60004AC")]
	protected Shape() { }

	[Token(Token = "0x60004AA")]
	public abstract void CopyShape(Shape shape) { }

	[Token(Token = "0x60004A9")]
	public abstract Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	[Token(Token = "0x60004AB")]
	internal abstract void SetParametersToBuiltInShape() { }

	[Address(RVA = "0x1842994", Offset = "0x1842994", Length = "0x4C")]
	[Token(Token = "0x60004A8")]
	public override Bounds UpdateBounds(ProBuilderMesh mesh, Vector3 size, Quaternion rotation, Bounds bounds) { }

}

