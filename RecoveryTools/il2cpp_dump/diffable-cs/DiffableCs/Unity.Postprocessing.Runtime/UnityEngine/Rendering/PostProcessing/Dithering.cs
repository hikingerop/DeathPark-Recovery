namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x2000028")]
internal sealed class Dithering
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000AB")]
	private int m_NoiseTextureIndex; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000AC")]
	private Random m_Random; //Field offset: 0x18

	[Address(RVA = "0x17B4E34", Offset = "0x17B4E34", Length = "0x64")]
	[Token(Token = "0x6000049")]
	public Dithering() { }

	[Address(RVA = "0x17B4CAC", Offset = "0x17B4CAC", Length = "0x188")]
	[Token(Token = "0x6000048")]
	internal void Render(PostProcessRenderContext context) { }

}

