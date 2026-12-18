namespace UnityEngine.ProBuilder;

[Token(Token = "0x200001B")]
internal sealed class CIELabColor
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400006C")]
	public float L; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400006D")]
	public float a; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400006E")]
	public float b; //Field offset: 0x18

	[Address(RVA = "0x17F6930", Offset = "0x17F6930", Length = "0x3C")]
	[Token(Token = "0x6000098")]
	public CIELabColor(float L, float a, float b) { }

	[Address(RVA = "0x17F6B38", Offset = "0x17F6B38", Length = "0x8C")]
	[Token(Token = "0x600009A")]
	public static CIELabColor FromRGB(Color col) { }

	[Address(RVA = "0x17F696C", Offset = "0x17F696C", Length = "0x54")]
	[Token(Token = "0x6000099")]
	public static CIELabColor FromXYZ(XYZColor xyz) { }

	[Address(RVA = "0x17F6BC4", Offset = "0x17F6BC4", Length = "0xB8")]
	[Token(Token = "0x600009B")]
	public virtual string ToString() { }

}

