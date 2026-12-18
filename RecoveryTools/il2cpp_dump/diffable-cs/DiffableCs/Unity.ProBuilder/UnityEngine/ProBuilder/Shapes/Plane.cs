namespace UnityEngine.ProBuilder.Shapes;

[Shape("Plane")]
[Token(Token = "0x200008E")]
public class Plane : Shape
{
	[FieldOffset(Offset = "0x10")]
	[Min(0)]
	[SerializeField]
	[Token(Token = "0x4000297")]
	private int m_HeightSegments; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Min(0)]
	[SerializeField]
	[Token(Token = "0x4000298")]
	private int m_WidthSegments; //Field offset: 0x14

	[Address(RVA = "0x18414D0", Offset = "0x18414D0", Length = "0x10")]
	[Token(Token = "0x600048F")]
	public Plane() { }

	[Address(RVA = "0x18411C8", Offset = "0x18411C8", Length = "0xB0")]
	[Token(Token = "0x600048D")]
	public virtual void CopyShape(Shape shape) { }

	[Address(RVA = "0x1841278", Offset = "0x1841278", Length = "0x258")]
	[Token(Token = "0x600048E")]
	public virtual Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	[Address(RVA = "0x18411BC", Offset = "0x18411BC", Length = "0xC")]
	[Token(Token = "0x600048C")]
	internal virtual void SetParametersToBuiltInShape() { }

}

