namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000077")]
internal sealed class Transform2D
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400024D")]
	public Vector2 position; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400024E")]
	public float rotation; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400024F")]
	public Vector2 scale; //Field offset: 0x1C

	[Address(RVA = "0x1832F4C", Offset = "0x1832F4C", Length = "0x50")]
	[Token(Token = "0x60003A8")]
	public Transform2D(Vector2 position, float rotation, Vector2 scale) { }

	[Address(RVA = "0x1833000", Offset = "0x1833000", Length = "0x154")]
	[Token(Token = "0x60003AA")]
	public virtual string ToString() { }

	[Address(RVA = "0x1832F9C", Offset = "0x1832F9C", Length = "0x64")]
	[Token(Token = "0x60003A9")]
	public Vector2 TransformPoint(Vector2 p) { }

}

