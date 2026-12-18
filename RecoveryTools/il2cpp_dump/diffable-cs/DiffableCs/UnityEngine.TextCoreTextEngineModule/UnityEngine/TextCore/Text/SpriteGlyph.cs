namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000035")]
public class SpriteGlyph : Glyph
{
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400014E")]
	public Sprite sprite; //Field offset: 0x48

	[Address(RVA = "0x1AF71F4", Offset = "0x1AF71F4", Length = "0x8")]
	[Token(Token = "0x6000149")]
	public SpriteGlyph() { }

}

