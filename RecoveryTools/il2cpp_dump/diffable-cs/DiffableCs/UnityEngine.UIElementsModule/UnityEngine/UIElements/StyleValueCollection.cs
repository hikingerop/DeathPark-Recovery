namespace UnityEngine.UIElements;

[Token(Token = "0x20003C2")]
internal class StyleValueCollection
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C96")]
	internal List<StyleValue> m_Values; //Field offset: 0x10

	[Address(RVA = "0x1B8064C", Offset = "0x1B8064C", Length = "0x7C")]
	[Token(Token = "0x6001CA9")]
	public StyleValueCollection() { }

	[Address(RVA = "0x1B7FEDC", Offset = "0x1B7FEDC", Length = "0x25C")]
	[Token(Token = "0x6001CA2")]
	public StyleBackground GetStyleBackground(StylePropertyId id) { }

	[Address(RVA = "0x1B80208", Offset = "0x1B80208", Length = "0x5C")]
	[Token(Token = "0x6001CA3")]
	public StyleBackgroundPosition GetStyleBackgroundPosition(StylePropertyId id) { }

	[Address(RVA = "0x1B80280", Offset = "0x1B80280", Length = "0x5C")]
	[Token(Token = "0x6001CA4")]
	public StyleBackgroundRepeat GetStyleBackgroundRepeat(StylePropertyId id) { }

	[Address(RVA = "0x1B7FE4C", Offset = "0x1B7FE4C", Length = "0x74")]
	[Token(Token = "0x6001CA1")]
	public StyleColor GetStyleColor(StylePropertyId id) { }

	[Address(RVA = "0x1B7FD5C", Offset = "0x1B7FD5C", Length = "0x58")]
	[Token(Token = "0x6001C9F")]
	public StyleFloat GetStyleFloat(StylePropertyId id) { }

	[Address(RVA = "0x1B802F8", Offset = "0x1B802F8", Length = "0xD8")]
	[Token(Token = "0x6001CA5")]
	public StyleFont GetStyleFont(StylePropertyId id) { }

	[Address(RVA = "0x1B803EC", Offset = "0x1B803EC", Length = "0x98")]
	[Token(Token = "0x6001CA6")]
	public StyleFontDefinition GetStyleFontDefinition(StylePropertyId id) { }

	[Address(RVA = "0x1B7FDC8", Offset = "0x1B7FDC8", Length = "0x74")]
	[Token(Token = "0x6001CA0")]
	public StyleInt GetStyleInt(StylePropertyId id) { }

	[Address(RVA = "0x1B7FA68", Offset = "0x1B7FA68", Length = "0x6C")]
	[Token(Token = "0x6001C9E")]
	public StyleLength GetStyleLength(StylePropertyId id) { }

	[Address(RVA = "0x1B804C8", Offset = "0x1B804C8", Length = "0x184")]
	[Token(Token = "0x6001CA8")]
	public void SetStyleValue(StyleValue value) { }

	[Address(RVA = "0x1B7FAD4", Offset = "0x1B7FAD4", Length = "0x258")]
	[Token(Token = "0x6001CA7")]
	public bool TryGetStyleValue(StylePropertyId id, ref StyleValue value) { }

}

