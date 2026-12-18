namespace UnityEngine.ProBuilder.Shapes;

[Shape("Torus")]
[Token(Token = "0x2000097")]
public class Torus : Shape
{
	[FieldOffset(Offset = "0x10")]
	[Range(3, 64)]
	[SerializeField]
	[Token(Token = "0x40002B2")]
	private int m_Rows; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Range(3, 64)]
	[SerializeField]
	[Token(Token = "0x40002B3")]
	private int m_Columns; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Min(0.01)]
	[SerializeField]
	[Token(Token = "0x40002B4")]
	private float m_TubeRadius; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Range(0, 360)]
	[SerializeField]
	[Token(Token = "0x40002B5")]
	private float m_HorizontalCircumference; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Range(0, 360)]
	[SerializeField]
	[Token(Token = "0x40002B6")]
	private float m_VerticalCircumference; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	[Token(Token = "0x40002B7")]
	private bool m_Smooth; //Field offset: 0x24

	[Address(RVA = "0x1847020", Offset = "0x1847020", Length = "0x604")]
	[Token(Token = "0x60004CE")]
	public Torus() { }

	[Address(RVA = "0x1846010", Offset = "0x1846010", Length = "0x90")]
	[Token(Token = "0x60004C9")]
	public virtual void CopyShape(Shape shape) { }

	[Address(RVA = "0x1846A74", Offset = "0x1846A74", Length = "0x338")]
	[Token(Token = "0x60004CC")]
	private static Vector3[] GetCirclePoints(int segments, float radius, float circumference, Quaternion rotation, float offset) { }

	[Address(RVA = "0x1846DAC", Offset = "0x1846DAC", Length = "0x274")]
	[Token(Token = "0x60004CD")]
	private static Vector3[] GetCirclePoints(int segments, float radius, float circumference, Quaternion rotation, Vector3 offset) { }

	[Address(RVA = "0x1846120", Offset = "0x1846120", Length = "0x954")]
	[Token(Token = "0x60004CB")]
	public virtual Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	[Address(RVA = "0x1845FE8", Offset = "0x1845FE8", Length = "0x28")]
	[Token(Token = "0x60004C8")]
	internal virtual void SetParametersToBuiltInShape() { }

	[Address(RVA = "0x18460A0", Offset = "0x18460A0", Length = "0x80")]
	[Token(Token = "0x60004CA")]
	public virtual Bounds UpdateBounds(ProBuilderMesh mesh, Vector3 size, Quaternion rotation, Bounds bounds) { }

}

