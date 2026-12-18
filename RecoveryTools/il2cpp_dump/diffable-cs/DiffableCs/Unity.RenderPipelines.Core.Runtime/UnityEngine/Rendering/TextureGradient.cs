namespace UnityEngine.Rendering;

[Token(Token = "0x20001DE")]
public class TextureGradient : IDisposable
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x400092B")]
	private int <textureSize>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x400092C")]
	private Gradient m_Gradient; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400092D")]
	private Texture2D m_Texture; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400092E")]
	private int m_RequestedTextureSize; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400092F")]
	private bool m_IsTextureDirty; //Field offset: 0x2C
	[FieldOffset(Offset = "0x2D")]
	[Token(Token = "0x4000930")]
	private bool m_Precise; //Field offset: 0x2D
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000931")]
	public GradientMode mode; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000932")]
	public ColorSpace colorSpace; //Field offset: 0x34

	[HideInInspector]
	[Token(Token = "0x170001C4")]
	public GradientAlphaKey[] alphaKeys
	{
		[Address(RVA = "0x19550CC", Offset = "0x19550CC", Length = "0x14")]
		[Token(Token = "0x6000DC1")]
		 get { } //Length: 20
	}

	[HideInInspector]
	[Token(Token = "0x170001C3")]
	public GradientColorKey[] colorKeys
	{
		[Address(RVA = "0x19550B8", Offset = "0x19550B8", Length = "0x14")]
		[Token(Token = "0x6000DC0")]
		 get { } //Length: 20
	}

	[Token(Token = "0x170001C2")]
	public private int textureSize
	{
		[Address(RVA = "0x19550A8", Offset = "0x19550A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DBE")]
		 get { } //Length: 8
		[Address(RVA = "0x19550B0", Offset = "0x19550B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DBF")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x19550E0", Offset = "0x19550E0", Length = "0xF0")]
	[Token(Token = "0x6000DC2")]
	public TextureGradient(Gradient baseCurve) { }

	[Address(RVA = "0x19551D0", Offset = "0x19551D0", Length = "0x78")]
	[Token(Token = "0x6000DC3")]
	public TextureGradient(GradientColorKey[] colorKeys, GradientAlphaKey[] alphaKeys, GradientMode mode = 2, ColorSpace colorSpace = -1, int requestedTextureSize = -1, bool precise = false) { }

	[Address(RVA = "0x1955604", Offset = "0x1955604", Length = "0x4")]
	[Token(Token = "0x6000DC5")]
	public override void Dispose() { }

	[Address(RVA = "0x1955944", Offset = "0x1955944", Length = "0x38")]
	[Token(Token = "0x6000DCA")]
	public Color Evaluate(float time) { }

	[Address(RVA = "0x19550CC", Offset = "0x19550CC", Length = "0x14")]
	[Token(Token = "0x6000DC1")]
	public GradientAlphaKey[] get_alphaKeys() { }

	[Address(RVA = "0x19550B8", Offset = "0x19550B8", Length = "0x14")]
	[Token(Token = "0x6000DC0")]
	public GradientColorKey[] get_colorKeys() { }

	[Address(RVA = "0x19550A8", Offset = "0x19550A8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DBE")]
	public int get_textureSize() { }

	[Address(RVA = "0x19556BC", Offset = "0x19556BC", Length = "0x288")]
	[Token(Token = "0x6000DC9")]
	public Texture2D GetTexture() { }

	[Address(RVA = "0x19556B4", Offset = "0x19556B4", Length = "0x8")]
	[Token(Token = "0x6000DC8")]
	private static GraphicsFormat GetTextureFormat() { }

	[Address(RVA = "0x1955248", Offset = "0x1955248", Length = "0x3BC")]
	[Token(Token = "0x6000DC4")]
	private void Rebuild(GradientColorKey[] colorKeys, GradientAlphaKey[] alphaKeys, GradientMode mode, ColorSpace colorSpace, int requestedTextureSize, bool precise) { }

	[Address(RVA = "0x1955608", Offset = "0x1955608", Length = "0xA0")]
	[Token(Token = "0x6000DC6")]
	public void Release() { }

	[Address(RVA = "0x19550B0", Offset = "0x19550B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DBF")]
	private void set_textureSize(int value) { }

	[Address(RVA = "0x19556A8", Offset = "0x19556A8", Length = "0xC")]
	[Token(Token = "0x6000DC7")]
	public void SetDirty() { }

	[Address(RVA = "0x195597C", Offset = "0x195597C", Length = "0x88")]
	[Token(Token = "0x6000DCB")]
	public void SetKeys(GradientColorKey[] colorKeys, GradientAlphaKey[] alphaKeys, GradientMode mode, ColorSpace colorSpace) { }

}

