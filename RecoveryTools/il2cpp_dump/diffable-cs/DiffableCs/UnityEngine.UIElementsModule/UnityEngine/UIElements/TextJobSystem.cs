namespace UnityEngine.UIElements;

[Token(Token = "0x2000459")]
internal class TextJobSystem
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E69")]
	internal UITKTextJobSystem m_UITKTextJobSystem; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E6A")]
	private ATGTextJobSystem m_ATGTextJobSystem; //Field offset: 0x18

	[Address(RVA = "0x1B96AB0", Offset = "0x1B96AB0", Length = "0x8")]
	[Token(Token = "0x6002053")]
	public TextJobSystem() { }

	[Address(RVA = "0x1B96778", Offset = "0x1B96778", Length = "0xDC")]
	[Token(Token = "0x6002052")]
	internal void GenerateText(MeshGenerationContext mgc, TextElement textElement) { }

}

