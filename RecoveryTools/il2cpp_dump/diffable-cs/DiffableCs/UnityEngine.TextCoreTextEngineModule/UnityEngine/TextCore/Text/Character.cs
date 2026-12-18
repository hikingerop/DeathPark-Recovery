namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000017")]
public class Character : TextElement
{

	[Address(RVA = "0x1AD0424", Offset = "0x1AD0424", Length = "0x2C")]
	[Token(Token = "0x600002F")]
	public Character() { }

	[Address(RVA = "0x1AD0450", Offset = "0x1AD0450", Length = "0x9C")]
	[Token(Token = "0x6000030")]
	public Character(uint unicode, FontAsset fontAsset, Glyph glyph) { }

	[Address(RVA = "0x1AD04EC", Offset = "0x1AD04EC", Length = "0x7C")]
	[Token(Token = "0x6000031")]
	internal Character(uint unicode, uint glyphIndex) { }

}

