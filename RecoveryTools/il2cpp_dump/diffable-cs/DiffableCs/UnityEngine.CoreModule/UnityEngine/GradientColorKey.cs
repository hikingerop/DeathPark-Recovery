namespace UnityEngine;

[Token(Token = "0x2000121")]
[UsedByNativeCode]
public struct GradientColorKey
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40004F7")]
	public Color color; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004F8")]
	public float time; //Field offset: 0x10

	[Address(RVA = "0x1A1F6AC", Offset = "0x1A1F6AC", Length = "0x10")]
	[Token(Token = "0x60007B3")]
	public GradientColorKey(Color col, float time) { }

}

