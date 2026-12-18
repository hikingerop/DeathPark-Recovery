namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000020")]
internal struct Extents
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000093")]
	public Vector2 min; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000094")]
	public Vector2 max; //Field offset: 0x8

	[Address(RVA = "0x1AD1070", Offset = "0x1AD1070", Length = "0x1A0")]
	[Token(Token = "0x6000048")]
	public virtual string ToString() { }

}

