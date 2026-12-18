namespace UnityEngine.UIElements;

[Token(Token = "0x20000DF")]
public class Image : VisualElement
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000E0")]
	internal class UxmlFactory : UxmlFactory<Image, UxmlTraits>
	{

		[Address(RVA = "0x1C367C0", Offset = "0x1C367C0", Length = "0x48")]
		[Token(Token = "0x60006D9")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000E1")]
	internal class UxmlTraits : UxmlTraits
	{

		[Address(RVA = "0x1C36808", Offset = "0x1C36808", Length = "0x8")]
		[Token(Token = "0x60006DA")]
		public UxmlTraits() { }

	}

	[Token(Token = "0x4000430")]
	internal static readonly BindingId imageProperty; //Field offset: 0x0
	[Token(Token = "0x4000431")]
	internal static readonly BindingId spriteProperty; //Field offset: 0x98
	[Token(Token = "0x4000432")]
	internal static readonly BindingId vectorImageProperty; //Field offset: 0x130
	[Token(Token = "0x4000433")]
	internal static readonly BindingId sourceRectProperty; //Field offset: 0x1C8
	[Token(Token = "0x4000434")]
	internal static readonly BindingId uvProperty; //Field offset: 0x260
	[Token(Token = "0x4000435")]
	internal static readonly BindingId scaleModeProperty; //Field offset: 0x2F8
	[Token(Token = "0x4000436")]
	internal static readonly BindingId tintColorProperty; //Field offset: 0x390
	[Token(Token = "0x4000440")]
	public static readonly string ussClassName; //Field offset: 0x428
	[Token(Token = "0x4000441")]
	private static CustomStyleProperty<Texture2D> s_ImageProperty; //Field offset: 0x430
	[Token(Token = "0x4000442")]
	private static CustomStyleProperty<Sprite> s_SpriteProperty; //Field offset: 0x438
	[Token(Token = "0x4000443")]
	private static CustomStyleProperty<VectorImage> s_VectorImageProperty; //Field offset: 0x440
	[Token(Token = "0x4000444")]
	private static CustomStyleProperty<String> s_ScaleModeProperty; //Field offset: 0x448
	[Token(Token = "0x4000445")]
	private static CustomStyleProperty<Color> s_TintColorProperty; //Field offset: 0x450
	[FieldOffset(Offset = "0x4A8")]
	[Token(Token = "0x4000437")]
	private ScaleMode m_ScaleMode; //Field offset: 0x4A8
	[FieldOffset(Offset = "0x4B0")]
	[Token(Token = "0x4000438")]
	private Texture m_Image; //Field offset: 0x4B0
	[FieldOffset(Offset = "0x4B8")]
	[Token(Token = "0x4000439")]
	private Sprite m_Sprite; //Field offset: 0x4B8
	[FieldOffset(Offset = "0x4C0")]
	[Token(Token = "0x400043A")]
	private VectorImage m_VectorImage; //Field offset: 0x4C0
	[FieldOffset(Offset = "0x4C8")]
	[Token(Token = "0x400043B")]
	private Rect m_UV; //Field offset: 0x4C8
	[FieldOffset(Offset = "0x4D8")]
	[Token(Token = "0x400043C")]
	private Color m_TintColor; //Field offset: 0x4D8
	[FieldOffset(Offset = "0x4E8")]
	[Token(Token = "0x400043D")]
	internal bool m_ImageIsInline; //Field offset: 0x4E8
	[FieldOffset(Offset = "0x4E9")]
	[Token(Token = "0x400043E")]
	private bool m_ScaleModeIsInline; //Field offset: 0x4E9
	[FieldOffset(Offset = "0x4EA")]
	[Token(Token = "0x400043F")]
	private bool m_TintColorIsInline; //Field offset: 0x4EA

	[CreateProperty]
	[Token(Token = "0x170000F9")]
	public Texture image
	{
		[Address(RVA = "0x1C34974", Offset = "0x1C34974", Length = "0x8")]
		[Token(Token = "0x60006BD")]
		 get { } //Length: 8
		[Address(RVA = "0x1C3497C", Offset = "0x1C3497C", Length = "0x130")]
		[Token(Token = "0x60006BE")]
		 set { } //Length: 304
	}

	[CreateProperty]
	[Token(Token = "0x170000FE")]
	public ScaleMode scaleMode
	{
		[Address(RVA = "0x1C3528C", Offset = "0x1C3528C", Length = "0x8")]
		[Token(Token = "0x60006C7")]
		 get { } //Length: 8
		[Address(RVA = "0x1C35294", Offset = "0x1C35294", Length = "0x24")]
		[Token(Token = "0x60006C8")]
		 set { } //Length: 36
	}

	[CreateProperty]
	[Token(Token = "0x170000FC")]
	public Rect sourceRect
	{
		[Address(RVA = "0x1C34CFC", Offset = "0x1C34CFC", Length = "0x4")]
		[Token(Token = "0x60006C3")]
		 get { } //Length: 4
		[Address(RVA = "0x1C34EA0", Offset = "0x1C34EA0", Length = "0x168")]
		[Token(Token = "0x60006C4")]
		 set { } //Length: 360
	}

	[CreateProperty]
	[Token(Token = "0x170000FA")]
	public Sprite sprite
	{
		[Address(RVA = "0x1C34AAC", Offset = "0x1C34AAC", Length = "0x8")]
		[Token(Token = "0x60006BF")]
		 get { } //Length: 8
		[Address(RVA = "0x1C34AB4", Offset = "0x1C34AB4", Length = "0x120")]
		[Token(Token = "0x60006C0")]
		 set { } //Length: 288
	}

	[CreateProperty]
	[Token(Token = "0x170000FF")]
	public Color tintColor
	{
		[Address(RVA = "0x1C3534C", Offset = "0x1C3534C", Length = "0x14")]
		[Token(Token = "0x60006C9")]
		 get { } //Length: 20
		[Address(RVA = "0x1C35360", Offset = "0x1C35360", Length = "0x64")]
		[Token(Token = "0x60006CA")]
		 set { } //Length: 100
	}

	[CreateProperty]
	[Token(Token = "0x170000FD")]
	public Rect uv
	{
		[Address(RVA = "0x1C351A0", Offset = "0x1C351A0", Length = "0x14")]
		[Token(Token = "0x60006C5")]
		 get { } //Length: 20
		[Address(RVA = "0x1C351B4", Offset = "0x1C351B4", Length = "0xD8")]
		[Token(Token = "0x60006C6")]
		 set { } //Length: 216
	}

	[CreateProperty]
	[Token(Token = "0x170000FB")]
	public VectorImage vectorImage
	{
		[Address(RVA = "0x1C34BD4", Offset = "0x1C34BD4", Length = "0x8")]
		[Token(Token = "0x60006C1")]
		 get { } //Length: 8
		[Address(RVA = "0x1C34BDC", Offset = "0x1C34BDC", Length = "0x120")]
		[Token(Token = "0x60006C2")]
		 set { } //Length: 288
	}

	[Address(RVA = "0x1C36424", Offset = "0x1C36424", Length = "0x39C")]
	[Token(Token = "0x60006D8")]
	private static Image() { }

	[Address(RVA = "0x1C354C8", Offset = "0x1C354C8", Length = "0x1C8")]
	[Token(Token = "0x60006CB")]
	public Image() { }

	[Address(RVA = "0x1C35008", Offset = "0x1C35008", Length = "0x198")]
	[Token(Token = "0x60006D6")]
	private void CalculateUV(Rect srcRect) { }

	[Address(RVA = "0x1C363EC", Offset = "0x1C363EC", Length = "0x38")]
	[Token(Token = "0x60006D3")]
	private void ClearProperty() { }

	[Address(RVA = "0x1C3589C", Offset = "0x1C3589C", Length = "0x218")]
	[Token(Token = "0x60006CE")]
	protected private virtual Vector2 DoMeasure(float desiredWidth, MeasureMode widthMode, float desiredHeight, MeasureMode heightMode) { }

	[Address(RVA = "0x1C34974", Offset = "0x1C34974", Length = "0x8")]
	[Token(Token = "0x60006BD")]
	public Texture get_image() { }

	[Address(RVA = "0x1C3528C", Offset = "0x1C3528C", Length = "0x8")]
	[Token(Token = "0x60006C7")]
	public ScaleMode get_scaleMode() { }

	[Address(RVA = "0x1C34CFC", Offset = "0x1C34CFC", Length = "0x4")]
	[Token(Token = "0x60006C3")]
	public Rect get_sourceRect() { }

	[Address(RVA = "0x1C34AAC", Offset = "0x1C34AAC", Length = "0x8")]
	[Token(Token = "0x60006BF")]
	public Sprite get_sprite() { }

	[Address(RVA = "0x1C3534C", Offset = "0x1C3534C", Length = "0x14")]
	[Token(Token = "0x60006C9")]
	public Color get_tintColor() { }

	[Address(RVA = "0x1C351A0", Offset = "0x1C351A0", Length = "0x14")]
	[Token(Token = "0x60006C5")]
	public Rect get_uv() { }

	[Address(RVA = "0x1C34BD4", Offset = "0x1C34BD4", Length = "0x8")]
	[Token(Token = "0x60006C1")]
	public VectorImage get_vectorImage() { }

	[Address(RVA = "0x1C34D00", Offset = "0x1C34D00", Length = "0x1A0")]
	[Token(Token = "0x60006D7")]
	private Rect GetSourceRect() { }

	[Address(RVA = "0x1C35690", Offset = "0x1C35690", Length = "0xDC")]
	[Token(Token = "0x60006CC")]
	private Vector2 GetTextureDisplaySize(Texture texture) { }

	[Address(RVA = "0x1C3576C", Offset = "0x1C3576C", Length = "0x130")]
	[Token(Token = "0x60006CD")]
	private Vector2 GetTextureDisplaySize(Sprite sprite) { }

	[Address(RVA = "0x1C35EC8", Offset = "0x1C35EC8", Length = "0x2C")]
	[Token(Token = "0x60006D0")]
	private void OnCustomStyleResolved(CustomStyleResolvedEvent e) { }

	[Address(RVA = "0x1C35AB4", Offset = "0x1C35AB4", Length = "0x414")]
	[Token(Token = "0x60006CF")]
	private void OnGenerateVisualContent(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1C35EF4", Offset = "0x1C35EF4", Length = "0x4F8")]
	[Token(Token = "0x60006D1")]
	private void ReadCustomProperties(ICustomStyle customStyleProvider) { }

	[Address(RVA = "0x1C3497C", Offset = "0x1C3497C", Length = "0x130")]
	[Token(Token = "0x60006BE")]
	public void set_image(Texture value) { }

	[Address(RVA = "0x1C35294", Offset = "0x1C35294", Length = "0x24")]
	[Token(Token = "0x60006C8")]
	public void set_scaleMode(ScaleMode value) { }

	[Address(RVA = "0x1C34EA0", Offset = "0x1C34EA0", Length = "0x168")]
	[Token(Token = "0x60006C4")]
	public void set_sourceRect(Rect value) { }

	[Address(RVA = "0x1C34AB4", Offset = "0x1C34AB4", Length = "0x120")]
	[Token(Token = "0x60006C0")]
	public void set_sprite(Sprite value) { }

	[Address(RVA = "0x1C35360", Offset = "0x1C35360", Length = "0x64")]
	[Token(Token = "0x60006CA")]
	public void set_tintColor(Color value) { }

	[Address(RVA = "0x1C351B4", Offset = "0x1C351B4", Length = "0xD8")]
	[Token(Token = "0x60006C6")]
	public void set_uv(Rect value) { }

	[Address(RVA = "0x1C34BDC", Offset = "0x1C34BDC", Length = "0x120")]
	[Token(Token = "0x60006C2")]
	public void set_vectorImage(VectorImage value) { }

	[Address(RVA = "0xF2A980", Offset = "0xF2A980", Length = "0x168")]
	[Token(Token = "0x60006D2")]
	private void SetProperty(T0 src, ref T0 dst, ref T1 alt0, ref T2 alt1, BindingId binding) { }

	[Address(RVA = "0x1C352B8", Offset = "0x1C352B8", Length = "0x94")]
	[Token(Token = "0x60006D4")]
	private void SetScaleMode(ScaleMode mode) { }

	[Address(RVA = "0x1C353C4", Offset = "0x1C353C4", Length = "0x104")]
	[Token(Token = "0x60006D5")]
	private void SetTintColor(Color color) { }

}

