namespace UnityEngine.UI;

[AddComponentMenu("UI/Legacy/Text", 100)]
[RequireComponent(typeof(CanvasRenderer))]
[Token(Token = "0x2000074")]
public class Text : MaskableGraphic, ILayoutElement
{
	[Token(Token = "0x400024C")]
	protected static Material s_DefaultText; //Field offset: 0x0
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	[Token(Token = "0x4000248")]
	private FontData m_FontData; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	[TextArea(3, 10)]
	[Token(Token = "0x4000249")]
	protected string m_Text; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x400024A")]
	private TextGenerator m_TextCache; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x400024B")]
	private TextGenerator m_TextCacheForLayout; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x400024D")]
	protected bool m_DisableFontTextureRebuiltCallback; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x400024E")]
	private readonly UIVertex[] m_TempVerts; //Field offset: 0x100

	[Token(Token = "0x17000140")]
	public bool alignByGeometry
	{
		[Address(RVA = "0x1CFA08C", Offset = "0x1CFA08C", Length = "0x18")]
		[Token(Token = "0x60004BA")]
		 get { } //Length: 24
		[Address(RVA = "0x1CFA0A4", Offset = "0x1CFA0A4", Length = "0x40")]
		[Token(Token = "0x60004BB")]
		 set { } //Length: 64
	}

	[Token(Token = "0x1700013F")]
	public TextAnchor alignment
	{
		[Address(RVA = "0x1CFA020", Offset = "0x1CFA020", Length = "0x18")]
		[Token(Token = "0x60004B8")]
		 get { } //Length: 24
		[Address(RVA = "0x1CFA038", Offset = "0x1CFA038", Length = "0x54")]
		[Token(Token = "0x60004B9")]
		 set { } //Length: 84
	}

	[Token(Token = "0x17000136")]
	public TextGenerator cachedTextGenerator
	{
		[Address(RVA = "0x1CF98B0", Offset = "0x1CF98B0", Length = "0x88")]
		[Token(Token = "0x60004A8")]
		 get { } //Length: 136
	}

	[Token(Token = "0x17000137")]
	public TextGenerator cachedTextGeneratorForLayout
	{
		[Address(RVA = "0x1CF9938", Offset = "0x1CF9938", Length = "0x64")]
		[Token(Token = "0x60004A9")]
		 get { } //Length: 100
	}

	[Token(Token = "0x1700014C")]
	public override float flexibleHeight
	{
		[Address(RVA = "0x1CFB100", Offset = "0x1CFB100", Length = "0x8")]
		[Token(Token = "0x60004D6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000149")]
	public override float flexibleWidth
	{
		[Address(RVA = "0x1CFB060", Offset = "0x1CFB060", Length = "0x8")]
		[Token(Token = "0x60004D3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000139")]
	public Font font
	{
		[Address(RVA = "0x1CF9B44", Offset = "0x1CF9B44", Length = "0x18")]
		[Token(Token = "0x60004AC")]
		 get { } //Length: 24
		[Address(RVA = "0x1CF9C70", Offset = "0x1CF9C70", Length = "0x114")]
		[Token(Token = "0x60004AD")]
		 set { } //Length: 276
	}

	[Token(Token = "0x17000141")]
	public int fontSize
	{
		[Address(RVA = "0x1CFA0E4", Offset = "0x1CFA0E4", Length = "0x18")]
		[Token(Token = "0x60004BC")]
		 get { } //Length: 24
		[Address(RVA = "0x1CFA0FC", Offset = "0x1CFA0FC", Length = "0x54")]
		[Token(Token = "0x60004BD")]
		 set { } //Length: 84
	}

	[Token(Token = "0x17000145")]
	public FontStyle fontStyle
	{
		[Address(RVA = "0x1CFA294", Offset = "0x1CFA294", Length = "0x18")]
		[Token(Token = "0x60004C4")]
		 get { } //Length: 24
		[Address(RVA = "0x1CFA2AC", Offset = "0x1CFA2AC", Length = "0x54")]
		[Token(Token = "0x60004C5")]
		 set { } //Length: 84
	}

	[Token(Token = "0x17000142")]
	public HorizontalWrapMode horizontalOverflow
	{
		[Address(RVA = "0x1CFA150", Offset = "0x1CFA150", Length = "0x18")]
		[Token(Token = "0x60004BE")]
		 get { } //Length: 24
		[Address(RVA = "0x1CFA168", Offset = "0x1CFA168", Length = "0x54")]
		[Token(Token = "0x60004BF")]
		 set { } //Length: 84
	}

	[Token(Token = "0x1700014D")]
	public override int layoutPriority
	{
		[Address(RVA = "0x1CFB108", Offset = "0x1CFB108", Length = "0x8")]
		[Token(Token = "0x60004D7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000144")]
	public float lineSpacing
	{
		[Address(RVA = "0x1CFA228", Offset = "0x1CFA228", Length = "0x18")]
		[Token(Token = "0x60004C2")]
		 get { } //Length: 24
		[Address(RVA = "0x1CFA240", Offset = "0x1CFA240", Length = "0x54")]
		[Token(Token = "0x60004C3")]
		 set { } //Length: 84
	}

	[Token(Token = "0x17000138")]
	public virtual Texture mainTexture
	{
		[Address(RVA = "0x1CF999C", Offset = "0x1CF999C", Length = "0x1A8")]
		[Token(Token = "0x60004AA")]
		 get { } //Length: 424
	}

	[Token(Token = "0x1700014A")]
	public override float minHeight
	{
		[Address(RVA = "0x1CFB068", Offset = "0x1CFB068", Length = "0x8")]
		[Token(Token = "0x60004D4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000147")]
	public override float minWidth
	{
		[Address(RVA = "0x1CFAF94", Offset = "0x1CFAF94", Length = "0x8")]
		[Token(Token = "0x60004D1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000146")]
	public float pixelsPerUnit
	{
		[Address(RVA = "0x1CFA300", Offset = "0x1CFA300", Length = "0x148")]
		[Token(Token = "0x60004C6")]
		 get { } //Length: 328
	}

	[Token(Token = "0x1700014B")]
	public override float preferredHeight
	{
		[Address(RVA = "0x1CFB070", Offset = "0x1CFB070", Length = "0x90")]
		[Token(Token = "0x60004D5")]
		 get { } //Length: 144
	}

	[Token(Token = "0x17000148")]
	public override float preferredWidth
	{
		[Address(RVA = "0x1CFAF9C", Offset = "0x1CFAF9C", Length = "0xC4")]
		[Token(Token = "0x60004D2")]
		 get { } //Length: 196
	}

	[Token(Token = "0x1700013C")]
	public bool resizeTextForBestFit
	{
		[Address(RVA = "0x1CF9ED0", Offset = "0x1CF9ED0", Length = "0x18")]
		[Token(Token = "0x60004B2")]
		 get { } //Length: 24
		[Address(RVA = "0x1CF9EE8", Offset = "0x1CF9EE8", Length = "0x60")]
		[Token(Token = "0x60004B3")]
		 set { } //Length: 96
	}

	[Token(Token = "0x1700013E")]
	public int resizeTextMaxSize
	{
		[Address(RVA = "0x1CF9FB4", Offset = "0x1CF9FB4", Length = "0x18")]
		[Token(Token = "0x60004B6")]
		 get { } //Length: 24
		[Address(RVA = "0x1CF9FCC", Offset = "0x1CF9FCC", Length = "0x54")]
		[Token(Token = "0x60004B7")]
		 set { } //Length: 84
	}

	[Token(Token = "0x1700013D")]
	public int resizeTextMinSize
	{
		[Address(RVA = "0x1CF9F48", Offset = "0x1CF9F48", Length = "0x18")]
		[Token(Token = "0x60004B4")]
		 get { } //Length: 24
		[Address(RVA = "0x1CF9F60", Offset = "0x1CF9F60", Length = "0x54")]
		[Token(Token = "0x60004B5")]
		 set { } //Length: 84
	}

	[Token(Token = "0x1700013B")]
	public bool supportRichText
	{
		[Address(RVA = "0x1CF9E58", Offset = "0x1CF9E58", Length = "0x18")]
		[Token(Token = "0x60004B0")]
		 get { } //Length: 24
		[Address(RVA = "0x1CF9E70", Offset = "0x1CF9E70", Length = "0x60")]
		[Token(Token = "0x60004B1")]
		 set { } //Length: 96
	}

	[Token(Token = "0x1700013A")]
	public override string text
	{
		[Address(RVA = "0x1CF9D84", Offset = "0x1CF9D84", Length = "0x8")]
		[Token(Token = "0x60004AE")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF9D8C", Offset = "0x1CF9D8C", Length = "0xCC")]
		[Token(Token = "0x60004AF")]
		 set { } //Length: 204
	}

	[Token(Token = "0x17000143")]
	public VerticalWrapMode verticalOverflow
	{
		[Address(RVA = "0x1CFA1BC", Offset = "0x1CFA1BC", Length = "0x18")]
		[Token(Token = "0x60004C0")]
		 get { } //Length: 24
		[Address(RVA = "0x1CFA1D4", Offset = "0x1CFA1D4", Length = "0x54")]
		[Token(Token = "0x60004C1")]
		 set { } //Length: 84
	}

	[Address(RVA = "0x1CF982C", Offset = "0x1CF982C", Length = "0x84")]
	[Token(Token = "0x60004A7")]
	protected Text() { }

	[Address(RVA = "0x1CFA5B0", Offset = "0x1CFA5B0", Length = "0x70")]
	[Token(Token = "0x60004CA")]
	internal void AssignDefaultFont() { }

	[Address(RVA = "0x1CFA620", Offset = "0x1CFA620", Length = "0xBC")]
	[Token(Token = "0x60004CB")]
	internal void AssignDefaultFontIfNecessary() { }

	[Address(RVA = "0x1CFAF8C", Offset = "0x1CFAF8C", Length = "0x4")]
	[Token(Token = "0x60004CF")]
	public override void CalculateLayoutInputHorizontal() { }

	[Address(RVA = "0x1CFAF90", Offset = "0x1CFAF90", Length = "0x4")]
	[Token(Token = "0x60004D0")]
	public override void CalculateLayoutInputVertical() { }

	[Address(RVA = "0x1CF9B5C", Offset = "0x1CF9B5C", Length = "0x114")]
	[Token(Token = "0x60004AB")]
	public void FontTextureChanged() { }

	[Address(RVA = "0x1CFA08C", Offset = "0x1CFA08C", Length = "0x18")]
	[Token(Token = "0x60004BA")]
	public bool get_alignByGeometry() { }

	[Address(RVA = "0x1CFA020", Offset = "0x1CFA020", Length = "0x18")]
	[Token(Token = "0x60004B8")]
	public TextAnchor get_alignment() { }

	[Address(RVA = "0x1CF98B0", Offset = "0x1CF98B0", Length = "0x88")]
	[Token(Token = "0x60004A8")]
	public TextGenerator get_cachedTextGenerator() { }

	[Address(RVA = "0x1CF9938", Offset = "0x1CF9938", Length = "0x64")]
	[Token(Token = "0x60004A9")]
	public TextGenerator get_cachedTextGeneratorForLayout() { }

	[Address(RVA = "0x1CFB100", Offset = "0x1CFB100", Length = "0x8")]
	[Token(Token = "0x60004D6")]
	public override float get_flexibleHeight() { }

	[Address(RVA = "0x1CFB060", Offset = "0x1CFB060", Length = "0x8")]
	[Token(Token = "0x60004D3")]
	public override float get_flexibleWidth() { }

	[Address(RVA = "0x1CF9B44", Offset = "0x1CF9B44", Length = "0x18")]
	[Token(Token = "0x60004AC")]
	public Font get_font() { }

	[Address(RVA = "0x1CFA0E4", Offset = "0x1CFA0E4", Length = "0x18")]
	[Token(Token = "0x60004BC")]
	public int get_fontSize() { }

	[Address(RVA = "0x1CFA294", Offset = "0x1CFA294", Length = "0x18")]
	[Token(Token = "0x60004C4")]
	public FontStyle get_fontStyle() { }

	[Address(RVA = "0x1CFA150", Offset = "0x1CFA150", Length = "0x18")]
	[Token(Token = "0x60004BE")]
	public HorizontalWrapMode get_horizontalOverflow() { }

	[Address(RVA = "0x1CFB108", Offset = "0x1CFB108", Length = "0x8")]
	[Token(Token = "0x60004D7")]
	public override int get_layoutPriority() { }

	[Address(RVA = "0x1CFA228", Offset = "0x1CFA228", Length = "0x18")]
	[Token(Token = "0x60004C2")]
	public float get_lineSpacing() { }

	[Address(RVA = "0x1CF999C", Offset = "0x1CF999C", Length = "0x1A8")]
	[Token(Token = "0x60004AA")]
	public virtual Texture get_mainTexture() { }

	[Address(RVA = "0x1CFB068", Offset = "0x1CFB068", Length = "0x8")]
	[Token(Token = "0x60004D4")]
	public override float get_minHeight() { }

	[Address(RVA = "0x1CFAF94", Offset = "0x1CFAF94", Length = "0x8")]
	[Token(Token = "0x60004D1")]
	public override float get_minWidth() { }

	[Address(RVA = "0x1CFA300", Offset = "0x1CFA300", Length = "0x148")]
	[Token(Token = "0x60004C6")]
	public float get_pixelsPerUnit() { }

	[Address(RVA = "0x1CFB070", Offset = "0x1CFB070", Length = "0x90")]
	[Token(Token = "0x60004D5")]
	public override float get_preferredHeight() { }

	[Address(RVA = "0x1CFAF9C", Offset = "0x1CFAF9C", Length = "0xC4")]
	[Token(Token = "0x60004D2")]
	public override float get_preferredWidth() { }

	[Address(RVA = "0x1CF9ED0", Offset = "0x1CF9ED0", Length = "0x18")]
	[Token(Token = "0x60004B2")]
	public bool get_resizeTextForBestFit() { }

	[Address(RVA = "0x1CF9FB4", Offset = "0x1CF9FB4", Length = "0x18")]
	[Token(Token = "0x60004B6")]
	public int get_resizeTextMaxSize() { }

	[Address(RVA = "0x1CF9F48", Offset = "0x1CF9F48", Length = "0x18")]
	[Token(Token = "0x60004B4")]
	public int get_resizeTextMinSize() { }

	[Address(RVA = "0x1CF9E58", Offset = "0x1CF9E58", Length = "0x18")]
	[Token(Token = "0x60004B0")]
	public bool get_supportRichText() { }

	[Address(RVA = "0x1CF9D84", Offset = "0x1CF9D84", Length = "0x8")]
	[Token(Token = "0x60004AE")]
	public override string get_text() { }

	[Address(RVA = "0x1CFA1BC", Offset = "0x1CFA1BC", Length = "0x18")]
	[Token(Token = "0x60004C0")]
	public VerticalWrapMode get_verticalOverflow() { }

	[Address(RVA = "0x1CFA6DC", Offset = "0x1CFA6DC", Length = "0x1C4")]
	[Token(Token = "0x60004CC")]
	public TextGenerationSettings GetGenerationSettings(Vector2 extents) { }

	[Address(RVA = "0x1CFA8A0", Offset = "0x1CFA8A0", Length = "0x6C")]
	[Token(Token = "0x60004CD")]
	public static Vector2 GetTextAnchorPivot(TextAnchor anchor) { }

	[Address(RVA = "0x1CFA4C4", Offset = "0x1CFA4C4", Length = "0x64")]
	[Token(Token = "0x60004C8")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1CFA448", Offset = "0x1CFA448", Length = "0x7C")]
	[Token(Token = "0x60004C7")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1CFA90C", Offset = "0x1CFA90C", Length = "0x574")]
	[Token(Token = "0x60004CE")]
	protected virtual void OnPopulateMesh(VertexHelper toFill) { }

	[Address(RVA = "0x1CFA0A4", Offset = "0x1CFA0A4", Length = "0x40")]
	[Token(Token = "0x60004BB")]
	public void set_alignByGeometry(bool value) { }

	[Address(RVA = "0x1CFA038", Offset = "0x1CFA038", Length = "0x54")]
	[Token(Token = "0x60004B9")]
	public void set_alignment(TextAnchor value) { }

	[Address(RVA = "0x1CF9C70", Offset = "0x1CF9C70", Length = "0x114")]
	[Token(Token = "0x60004AD")]
	public void set_font(Font value) { }

	[Address(RVA = "0x1CFA0FC", Offset = "0x1CFA0FC", Length = "0x54")]
	[Token(Token = "0x60004BD")]
	public void set_fontSize(int value) { }

	[Address(RVA = "0x1CFA2AC", Offset = "0x1CFA2AC", Length = "0x54")]
	[Token(Token = "0x60004C5")]
	public void set_fontStyle(FontStyle value) { }

	[Address(RVA = "0x1CFA168", Offset = "0x1CFA168", Length = "0x54")]
	[Token(Token = "0x60004BF")]
	public void set_horizontalOverflow(HorizontalWrapMode value) { }

	[Address(RVA = "0x1CFA240", Offset = "0x1CFA240", Length = "0x54")]
	[Token(Token = "0x60004C3")]
	public void set_lineSpacing(float value) { }

	[Address(RVA = "0x1CF9EE8", Offset = "0x1CF9EE8", Length = "0x60")]
	[Token(Token = "0x60004B3")]
	public void set_resizeTextForBestFit(bool value) { }

	[Address(RVA = "0x1CF9FCC", Offset = "0x1CF9FCC", Length = "0x54")]
	[Token(Token = "0x60004B7")]
	public void set_resizeTextMaxSize(int value) { }

	[Address(RVA = "0x1CF9F60", Offset = "0x1CF9F60", Length = "0x54")]
	[Token(Token = "0x60004B5")]
	public void set_resizeTextMinSize(int value) { }

	[Address(RVA = "0x1CF9E70", Offset = "0x1CF9E70", Length = "0x60")]
	[Token(Token = "0x60004B1")]
	public void set_supportRichText(bool value) { }

	[Address(RVA = "0x1CF9D8C", Offset = "0x1CF9D8C", Length = "0xCC")]
	[Token(Token = "0x60004AF")]
	public override void set_text(string value) { }

	[Address(RVA = "0x1CFA1D4", Offset = "0x1CFA1D4", Length = "0x54")]
	[Token(Token = "0x60004C1")]
	public void set_verticalOverflow(VerticalWrapMode value) { }

	[Address(RVA = "0x1CFA528", Offset = "0x1CFA528", Length = "0x88")]
	[Token(Token = "0x60004C9")]
	protected virtual void UpdateGeometry() { }

}

