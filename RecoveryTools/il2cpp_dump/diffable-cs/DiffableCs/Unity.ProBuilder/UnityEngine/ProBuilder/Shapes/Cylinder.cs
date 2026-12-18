namespace UnityEngine.ProBuilder.Shapes;

[Shape("Cylinder")]
[Token(Token = "0x200008B")]
public class Cylinder : Shape
{
	[FieldOffset(Offset = "0x10")]
	[Range(3, 64)]
	[SerializeField]
	[Token(Token = "0x400028E")]
	private int m_AxisDivisions; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Min(0)]
	[SerializeField]
	[Token(Token = "0x400028F")]
	private int m_HeightCuts; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000290")]
	private bool m_Smooth; //Field offset: 0x18

	[Address(RVA = "0x183F6FC", Offset = "0x183F6FC", Length = "0x18")]
	[Token(Token = "0x6000482")]
	public Cylinder() { }

	[Address(RVA = "0x183EACC", Offset = "0x183EACC", Length = "0xDC")]
	[Token(Token = "0x600047F")]
	public virtual void CopyShape(Shape shape) { }

	[Address(RVA = "0x183EBD8", Offset = "0x183EBD8", Length = "0xB24")]
	[Token(Token = "0x6000481")]
	public virtual Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	[Address(RVA = "0x183EAB8", Offset = "0x183EAB8", Length = "0x14")]
	[Token(Token = "0x600047E")]
	internal virtual void SetParametersToBuiltInShape() { }

	[Address(RVA = "0x183EBA8", Offset = "0x183EBA8", Length = "0x30")]
	[Token(Token = "0x6000480")]
	public virtual Bounds UpdateBounds(ProBuilderMesh mesh, Vector3 size, Quaternion rotation, Bounds bounds) { }

}

