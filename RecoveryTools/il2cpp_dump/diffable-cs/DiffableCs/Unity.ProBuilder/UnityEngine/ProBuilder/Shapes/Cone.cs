namespace UnityEngine.ProBuilder.Shapes;

[Shape("Cone")]
[Token(Token = "0x2000089")]
public class Cone : Shape
{
	[FieldOffset(Offset = "0x10")]
	[Range(3, 64)]
	[SerializeField]
	[Token(Token = "0x4000289")]
	internal int m_NumberOfSides; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400028A")]
	private float m_Radius; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x400028B")]
	private bool m_Smooth; //Field offset: 0x18

	[Address(RVA = "0x183E644", Offset = "0x183E644", Length = "0x18")]
	[Token(Token = "0x6000478")]
	public Cone() { }

	[Address(RVA = "0x183D9CC", Offset = "0x183D9CC", Length = "0x8C")]
	[Token(Token = "0x6000475")]
	public virtual void CopyShape(Shape shape) { }

	[Address(RVA = "0x183DBC0", Offset = "0x183DBC0", Length = "0xA84")]
	[Token(Token = "0x6000477")]
	public virtual Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	[Address(RVA = "0x183D9B8", Offset = "0x183D9B8", Length = "0x14")]
	[Token(Token = "0x6000474")]
	internal virtual void SetParametersToBuiltInShape() { }

	[Address(RVA = "0x183DA58", Offset = "0x183DA58", Length = "0x168")]
	[Token(Token = "0x6000476")]
	public virtual Bounds UpdateBounds(ProBuilderMesh mesh, Vector3 size, Quaternion rotation, Bounds bounds) { }

}

