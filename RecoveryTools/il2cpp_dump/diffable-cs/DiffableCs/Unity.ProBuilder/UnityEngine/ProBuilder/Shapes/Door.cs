namespace UnityEngine.ProBuilder.Shapes;

[Shape("Door")]
[Token(Token = "0x200008C")]
public class Door : Shape
{
	[FieldOffset(Offset = "0x10")]
	[Min(0.01)]
	[SerializeField]
	[Token(Token = "0x4000291")]
	private float m_DoorHeight; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Min(0.01)]
	[SerializeField]
	[Token(Token = "0x4000292")]
	private float m_LegWidth; //Field offset: 0x14

	[Address(RVA = "0x18406C8", Offset = "0x18406C8", Length = "0x14")]
	[Token(Token = "0x6000486")]
	public Door() { }

	[Address(RVA = "0x183F724", Offset = "0x183F724", Length = "0xB0")]
	[Token(Token = "0x6000484")]
	public virtual void CopyShape(Shape shape) { }

	[Address(RVA = "0x183F7D4", Offset = "0x183F7D4", Length = "0xEF4")]
	[Token(Token = "0x6000485")]
	public virtual Bounds RebuildMesh(ProBuilderMesh mesh, Vector3 size, Quaternion rotation) { }

	[Address(RVA = "0x183F714", Offset = "0x183F714", Length = "0x10")]
	[Token(Token = "0x6000483")]
	internal virtual void SetParametersToBuiltInShape() { }

}

