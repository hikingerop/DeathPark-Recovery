namespace UnityEngine.TextCore.Text;

[ExcludeFromObjectFactory]
[ExcludeFromPreset]
[Token(Token = "0x2000038")]
public class TextColorGradient : ScriptableObject
{
	[Token(Token = "0x400015E")]
	private const ColorGradientMode k_DefaultColorMode = 3; //Field offset: 0x0
	[Token(Token = "0x400015F")]
	private static readonly Color k_DefaultColor; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000159")]
	public ColorGradientMode colorMode; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400015A")]
	public Color topLeft; //Field offset: 0x1C
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400015B")]
	public Color topRight; //Field offset: 0x2C
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400015C")]
	public Color bottomLeft; //Field offset: 0x3C
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400015D")]
	public Color bottomRight; //Field offset: 0x4C

	[Address(RVA = "0x1AF74C8", Offset = "0x1AF74C8", Length = "0x4C")]
	[Token(Token = "0x6000157")]
	private static TextColorGradient() { }

	[Address(RVA = "0x1AF731C", Offset = "0x1AF731C", Length = "0x9C")]
	[Token(Token = "0x6000154")]
	public TextColorGradient() { }

	[Address(RVA = "0x1AF73B8", Offset = "0x1AF73B8", Length = "0x6C")]
	[Token(Token = "0x6000155")]
	public TextColorGradient(Color color) { }

	[Address(RVA = "0x1AF7424", Offset = "0x1AF7424", Length = "0xA4")]
	[Token(Token = "0x6000156")]
	public TextColorGradient(Color color0, Color color1, Color color2, Color color3) { }

}

