namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000047")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
internal class TextGenerationSettings : IEquatable<TextGenerationSettings>
{
	[Token(Token = "0x4000274")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal static Func<Boolean> IsEditorTextRenderingModeBitmap; //Field offset: 0x0
	[Token(Token = "0x4000298")]
	public const bool useMaxVisibleDescender = False; //Field offset: 0x0
	[Token(Token = "0x4000297")]
	public const int firstVisibleCharacter = 0; //Field offset: 0x0
	[Token(Token = "0x4000296")]
	public const int maxVisibleLines = 99999; //Field offset: 0x0
	[Token(Token = "0x4000295")]
	public const int maxVisibleWords = 99999; //Field offset: 0x0
	[Token(Token = "0x4000294")]
	public const int maxVisibleCharacters = 99999; //Field offset: 0x0
	[Token(Token = "0x4000292")]
	public const float lineSpacingMax = 0; //Field offset: 0x0
	[Token(Token = "0x4000290")]
	public const float lineSpacing = 0; //Field offset: 0x0
	[Token(Token = "0x400028D")]
	public const bool tagNoParsing = False; //Field offset: 0x0
	[Token(Token = "0x4000285")]
	public const float fontSizeMax = 0; //Field offset: 0x0
	[Token(Token = "0x4000284")]
	public const float fontSizeMin = 0; //Field offset: 0x0
	[Token(Token = "0x4000283")]
	public const bool autoSize = False; //Field offset: 0x0
	[Token(Token = "0x400029B")]
	public const float charWidthMaxAdj = 0; //Field offset: 0x0
	[Token(Token = "0x400027F")]
	public const float wordWrappingRatio = 0.4; //Field offset: 0x0
	[Token(Token = "0x4000286")]
	internal static readonly List<OTL_FeatureTag> fontFeatures; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000275")]
	private RenderedText m_RenderedText; //Field offset: 0x10
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000276")]
	private string m_CachedRenderedText; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000277")]
	public Rect screenRect; //Field offset: 0x38
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000278")]
	public float pixelsPerPoint; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000279")]
	public bool isEditorRenderingModeBitmap; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400027A")]
	public FontAsset fontAsset; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400027B")]
	public FontStyles fontStyle; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400027C")]
	public TextSettings textSettings; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400027D")]
	public TextAlignment textAlignment; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x400027E")]
	public TextOverflowMode overflowMode; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000280")]
	public Color color; //Field offset: 0x70
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000281")]
	public bool shouldConvertToLinearSpace; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000282")]
	public float fontSize; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000287")]
	public bool emojiFallbackSupport; //Field offset: 0x88
	[FieldOffset(Offset = "0x89")]
	[Token(Token = "0x4000288")]
	public bool richText; //Field offset: 0x89
	[FieldOffset(Offset = "0x8A")]
	[Token(Token = "0x4000289")]
	public bool isRightToLeft; //Field offset: 0x8A
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x400028A")]
	public float extraPadding; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400028B")]
	public bool parseControlCharacters; //Field offset: 0x90
	[FieldOffset(Offset = "0x91")]
	[Token(Token = "0x400028C")]
	public bool isPlaceholder; //Field offset: 0x91
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x400028E")]
	public float characterSpacing; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400028F")]
	public float wordSpacing; //Field offset: 0x98
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000291")]
	public float paragraphSpacing; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000293")]
	public TextWrappingMode textWrappingMode; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x4000299")]
	public TextFontWeight fontWeight; //Field offset: 0xA4
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400029A")]
	public bool isIMGUI; //Field offset: 0xA8

	[Token(Token = "0x1700005A")]
	public RenderedText renderedText
	{
		[Address(RVA = "0x1AFAA5C", Offset = "0x1AFAA5C", Length = "0xC")]
		[Token(Token = "0x60001D7")]
		 get { } //Length: 12
		[Address(RVA = "0x1AFAA68", Offset = "0x1AFAA68", Length = "0x10")]
		[Token(Token = "0x60001D8")]
		 set { } //Length: 16
	}

	[Token(Token = "0x1700005B")]
	public string text
	{
		[Address(RVA = "0x1AFAA78", Offset = "0x1AFAA78", Length = "0x3C")]
		[Token(Token = "0x60001D9")]
		 get { } //Length: 60
		[Address(RVA = "0x1AFAB9C", Offset = "0x1AFAB9C", Length = "0x4C")]
		[Token(Token = "0x60001DA")]
		 set { } //Length: 76
	}

	[Address(RVA = "0x1AFC04C", Offset = "0x1AFC04C", Length = "0xC4")]
	[Token(Token = "0x60001E1")]
	private static TextGenerationSettings() { }

	[Address(RVA = "0x1AFAC04", Offset = "0x1AFAC04", Length = "0x58")]
	[Token(Token = "0x60001DB")]
	public TextGenerationSettings() { }

	[Address(RVA = "0x1AFAC5C", Offset = "0x1AFAC5C", Length = "0x244")]
	[Token(Token = "0x60001DC")]
	public override bool Equals(TextGenerationSettings other) { }

	[Address(RVA = "0x1AFAF2C", Offset = "0x1AFAF2C", Length = "0x100")]
	[Token(Token = "0x60001DD")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1AFAA5C", Offset = "0x1AFAA5C", Length = "0xC")]
	[Token(Token = "0x60001D7")]
	public RenderedText get_renderedText() { }

	[Address(RVA = "0x1AFAA78", Offset = "0x1AFAA78", Length = "0x3C")]
	[Token(Token = "0x60001D9")]
	public string get_text() { }

	[Address(RVA = "0x1AFB02C", Offset = "0x1AFB02C", Length = "0x32C")]
	[Token(Token = "0x60001DE")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1AFB358", Offset = "0x1AFB358", Length = "0x1C")]
	[Token(Token = "0x60001DF")]
	public static bool op_Inequality(TextGenerationSettings left, TextGenerationSettings right) { }

	[Address(RVA = "0x1AFAA68", Offset = "0x1AFAA68", Length = "0x10")]
	[Token(Token = "0x60001D8")]
	public void set_renderedText(RenderedText value) { }

	[Address(RVA = "0x1AFAB9C", Offset = "0x1AFAB9C", Length = "0x4C")]
	[Token(Token = "0x60001DA")]
	public void set_text(string value) { }

	[Address(RVA = "0x1AFB374", Offset = "0x1AFB374", Length = "0xCD8")]
	[Token(Token = "0x60001E0")]
	public virtual string ToString() { }

}

