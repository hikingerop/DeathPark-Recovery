namespace UnityEngine.ProBuilder;

[Token(Token = "0x200005D")]
internal sealed class RaycastHit
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001F3")]
	public float distance; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40001F4")]
	public Vector3 point; //Field offset: 0x14
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001F5")]
	public Vector3 normal; //Field offset: 0x20
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40001F6")]
	public int face; //Field offset: 0x2C

	[Address(RVA = "0x181B43C", Offset = "0x181B43C", Length = "0x74")]
	[Token(Token = "0x60002EA")]
	public RaycastHit(float distance, Vector3 point, Vector3 normal, int face) { }

}

