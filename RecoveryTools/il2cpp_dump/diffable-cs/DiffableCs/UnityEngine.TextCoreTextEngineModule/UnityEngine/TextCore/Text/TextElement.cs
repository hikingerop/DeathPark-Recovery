namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000040")]
public abstract class TextElement
{
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x400018E")]
	protected TextElementType m_ElementType; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[SerializeField]
	[Token(Token = "0x400018F")]
	internal uint m_Unicode; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000190")]
	internal TextAsset m_TextAsset; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000191")]
	internal Glyph m_Glyph; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000192")]
	internal uint m_GlyphIndex; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	[Token(Token = "0x4000193")]
	internal float m_Scale; //Field offset: 0x2C

	[Token(Token = "0x17000052")]
	public TextElementType elementType
	{
		[Address(RVA = "0x1AF9088", Offset = "0x1AF9088", Length = "0x8")]
		[Token(Token = "0x60001A1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000055")]
	public Glyph glyph
	{
		[Address(RVA = "0x1AF90A0", Offset = "0x1AF90A0", Length = "0x8")]
		[Token(Token = "0x60001A6")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF6360", Offset = "0x1AF6360", Length = "0x8")]
		[Token(Token = "0x60001A7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000056")]
	public uint glyphIndex
	{
		[Address(RVA = "0x1AF6358", Offset = "0x1AF6358", Length = "0x8")]
		[Token(Token = "0x60001A8")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF90A8", Offset = "0x1AF90A8", Length = "0x8")]
		[Token(Token = "0x60001A9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000057")]
	public float scale
	{
		[Address(RVA = "0x1AF90B0", Offset = "0x1AF90B0", Length = "0x8")]
		[Token(Token = "0x60001AA")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF90B8", Offset = "0x1AF90B8", Length = "0x8")]
		[Token(Token = "0x60001AB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000054")]
	public TextAsset textAsset
	{
		[Address(RVA = "0x1AF9098", Offset = "0x1AF9098", Length = "0x8")]
		[Token(Token = "0x60001A4")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF6368", Offset = "0x1AF6368", Length = "0x8")]
		[Token(Token = "0x60001A5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000053")]
	public uint unicode
	{
		[Address(RVA = "0x1AF6378", Offset = "0x1AF6378", Length = "0x8")]
		[Token(Token = "0x60001A2")]
		 get { } //Length: 8
		[Address(RVA = "0x1AF9090", Offset = "0x1AF9090", Length = "0x8")]
		[Token(Token = "0x60001A3")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1AF71EC", Offset = "0x1AF71EC", Length = "0x8")]
	[Token(Token = "0x60001AC")]
	protected TextElement() { }

	[Address(RVA = "0x1AF9088", Offset = "0x1AF9088", Length = "0x8")]
	[Token(Token = "0x60001A1")]
	public TextElementType get_elementType() { }

	[Address(RVA = "0x1AF90A0", Offset = "0x1AF90A0", Length = "0x8")]
	[Token(Token = "0x60001A6")]
	public Glyph get_glyph() { }

	[Address(RVA = "0x1AF6358", Offset = "0x1AF6358", Length = "0x8")]
	[Token(Token = "0x60001A8")]
	public uint get_glyphIndex() { }

	[Address(RVA = "0x1AF90B0", Offset = "0x1AF90B0", Length = "0x8")]
	[Token(Token = "0x60001AA")]
	public float get_scale() { }

	[Address(RVA = "0x1AF9098", Offset = "0x1AF9098", Length = "0x8")]
	[Token(Token = "0x60001A4")]
	public TextAsset get_textAsset() { }

	[Address(RVA = "0x1AF6378", Offset = "0x1AF6378", Length = "0x8")]
	[Token(Token = "0x60001A2")]
	public uint get_unicode() { }

	[Address(RVA = "0x1AF6360", Offset = "0x1AF6360", Length = "0x8")]
	[Token(Token = "0x60001A7")]
	public void set_glyph(Glyph value) { }

	[Address(RVA = "0x1AF90A8", Offset = "0x1AF90A8", Length = "0x8")]
	[Token(Token = "0x60001A9")]
	public void set_glyphIndex(uint value) { }

	[Address(RVA = "0x1AF90B8", Offset = "0x1AF90B8", Length = "0x8")]
	[Token(Token = "0x60001AB")]
	public void set_scale(float value) { }

	[Address(RVA = "0x1AF6368", Offset = "0x1AF6368", Length = "0x8")]
	[Token(Token = "0x60001A5")]
	public void set_textAsset(TextAsset value) { }

	[Address(RVA = "0x1AF9090", Offset = "0x1AF9090", Length = "0x8")]
	[Token(Token = "0x60001A3")]
	public void set_unicode(uint value) { }

}

