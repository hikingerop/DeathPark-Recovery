namespace UnityEngine.ProBuilder.Shapes;

[Shape("Prism")]
[Token(Token = "0x200008F")]
public class Prism : Shape
{

	[Address(RVA = "0x1841C84", Offset = "0x1841C84", Length = "0x8")]
	[Token(Token = "0x6000493")]
	public Prism() { }

	[Address(RVA = "0x18414E4", Offset = "0x18414E4", Length = "0x4")]
	[Token(Token = "0x6000491")]
	public virtual void CopyShape(Shape shape) { }

	[Address(RVA = "0x18414E8", Offset = "0x18414E8", Length = "0x79C")]
	[Token(Token = "0x6000492")]
	public virtual Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	[Address(RVA = "0x18414E0", Offset = "0x18414E0", Length = "0x4")]
	[Token(Token = "0x6000490")]
	internal virtual void SetParametersToBuiltInShape() { }

}

