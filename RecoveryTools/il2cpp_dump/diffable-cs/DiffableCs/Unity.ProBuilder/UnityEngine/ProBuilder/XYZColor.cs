namespace UnityEngine.ProBuilder;

[Token(Token = "0x200001A")]
internal sealed class XYZColor
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000069")]
	public float x; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400006A")]
	public float y; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400006B")]
	public float z; //Field offset: 0x18

	[Address(RVA = "0x17F6524", Offset = "0x17F6524", Length = "0x3C")]
	[Token(Token = "0x6000094")]
	public XYZColor(float x, float y, float z) { }

	[Address(RVA = "0x17F6560", Offset = "0x17F6560", Length = "0x7C")]
	[Token(Token = "0x6000095")]
	public static XYZColor FromRGB(Color col) { }

	[Address(RVA = "0x17F6650", Offset = "0x17F6650", Length = "0x74")]
	[Token(Token = "0x6000096")]
	public static XYZColor FromRGB(float R, float G, float B) { }

	[Address(RVA = "0x17F6878", Offset = "0x17F6878", Length = "0xB8")]
	[Token(Token = "0x6000097")]
	public virtual string ToString() { }

}

