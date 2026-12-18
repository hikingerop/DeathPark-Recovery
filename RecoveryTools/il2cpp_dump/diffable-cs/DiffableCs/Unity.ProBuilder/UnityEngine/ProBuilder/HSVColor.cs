namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000019")]
internal sealed class HSVColor
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000066")]
	public float h; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000067")]
	public float s; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000068")]
	public float v; //Field offset: 0x18

	[Address(RVA = "0x17F6158", Offset = "0x17F6158", Length = "0x3C")]
	[Token(Token = "0x600008F")]
	public HSVColor(float h, float s, float v) { }

	[Address(RVA = "0x17F6194", Offset = "0x17F6194", Length = "0x48")]
	[Token(Token = "0x6000090")]
	public HSVColor(float h, float s, float v, float sv_modifier) { }

	[Address(RVA = "0x17F61DC", Offset = "0x17F61DC", Length = "0x7C")]
	[Token(Token = "0x6000091")]
	public static HSVColor FromRGB(Color col) { }

	[Address(RVA = "0x17F64E0", Offset = "0x17F64E0", Length = "0x44")]
	[Token(Token = "0x6000093")]
	public float SqrDistance(HSVColor InColor) { }

	[Address(RVA = "0x17F6428", Offset = "0x17F6428", Length = "0xB8")]
	[Token(Token = "0x6000092")]
	public virtual string ToString() { }

}

