namespace UnityEngine.ProBuilder.Shapes;

[Shape("Sprite")]
[Token(Token = "0x2000094")]
public class Sprite : Shape
{

	[Address(RVA = "0x1843DB0", Offset = "0x1843DB0", Length = "0x8")]
	[Token(Token = "0x60004B8")]
	public Sprite() { }

	[Address(RVA = "0x1843AB0", Offset = "0x1843AB0", Length = "0x4")]
	[Token(Token = "0x60004B6")]
	public virtual void CopyShape(Shape shape) { }

	[Address(RVA = "0x1843AB4", Offset = "0x1843AB4", Length = "0x2FC")]
	[Token(Token = "0x60004B7")]
	public virtual Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	[Address(RVA = "0x1843AAC", Offset = "0x1843AAC", Length = "0x4")]
	[Token(Token = "0x60004B5")]
	internal virtual void SetParametersToBuiltInShape() { }

}

