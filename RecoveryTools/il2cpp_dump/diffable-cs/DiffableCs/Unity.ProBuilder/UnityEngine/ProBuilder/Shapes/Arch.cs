namespace UnityEngine.ProBuilder.Shapes;

[Shape("Arch")]
[Token(Token = "0x2000088")]
public class Arch : Shape
{
	[FieldOffset(Offset = "0x10")]
	[Min(0.01)]
	[SerializeField]
	[Token(Token = "0x4000284")]
	private float m_Thickness; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Range(2, 200)]
	[SerializeField]
	[Token(Token = "0x4000285")]
	private int m_NumberOfSides; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Range(1, 360)]
	[SerializeField]
	[Token(Token = "0x4000286")]
	private float m_ArchDegrees; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	[Token(Token = "0x4000287")]
	private bool m_EndCaps; //Field offset: 0x1C
	[FieldOffset(Offset = "0x1D")]
	[SerializeField]
	[Token(Token = "0x4000288")]
	private bool m_Smooth; //Field offset: 0x1D

	[Address(RVA = "0x183D988", Offset = "0x183D988", Length = "0x28")]
	[Token(Token = "0x6000473")]
	public Arch() { }

	[Address(RVA = "0x183CCEC", Offset = "0x183CCEC", Length = "0x94")]
	[Token(Token = "0x6000470")]
	public virtual void CopyShape(Shape shape) { }

	[Address(RVA = "0x183CD80", Offset = "0x183CD80", Length = "0xC4")]
	[Token(Token = "0x6000471")]
	private Vector3[] GetFace(Vector2 vertex1, Vector2 vertex2, float depth) { }

	[Address(RVA = "0x183CE44", Offset = "0x183CE44", Length = "0xB44")]
	[Token(Token = "0x6000472")]
	public virtual Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	[Address(RVA = "0x183CCCC", Offset = "0x183CCCC", Length = "0x20")]
	[Token(Token = "0x600046F")]
	internal virtual void SetParametersToBuiltInShape() { }

}

