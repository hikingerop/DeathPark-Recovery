namespace UnityEngine.ProBuilder.Shapes;

[Shape("Pipe")]
[Token(Token = "0x200008D")]
public class Pipe : Shape
{
	[FieldOffset(Offset = "0x10")]
	[Min(0.01)]
	[SerializeField]
	[Token(Token = "0x4000293")]
	private float m_Thickness; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Range(3, 64)]
	[SerializeField]
	[Token(Token = "0x4000294")]
	private int m_NumberOfSides; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Range(0, 31)]
	[SerializeField]
	[Token(Token = "0x4000295")]
	private int m_HeightCuts; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	[Token(Token = "0x4000296")]
	private bool m_Smooth; //Field offset: 0x1C

	[Address(RVA = "0x18411A0", Offset = "0x18411A0", Length = "0x1C")]
	[Token(Token = "0x600048B")]
	public Pipe() { }

	[Address(RVA = "0x18406F8", Offset = "0x18406F8", Length = "0x8C")]
	[Token(Token = "0x6000488")]
	public virtual void CopyShape(Shape shape) { }

	[Address(RVA = "0x18407B4", Offset = "0x18407B4", Length = "0x9EC")]
	[Token(Token = "0x600048A")]
	public virtual Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	[Address(RVA = "0x18406DC", Offset = "0x18406DC", Length = "0x1C")]
	[Token(Token = "0x6000487")]
	internal virtual void SetParametersToBuiltInShape() { }

	[Address(RVA = "0x1840784", Offset = "0x1840784", Length = "0x30")]
	[Token(Token = "0x6000489")]
	public virtual Bounds UpdateBounds(ProBuilderMesh mesh, Vector3 size, Quaternion rotation, Bounds bounds) { }

}

