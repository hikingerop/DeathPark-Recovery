namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x2000026")]
internal sealed class DepthOfFieldRenderer : PostProcessEffectRenderer<DepthOfField>
{
	[Token(Token = "0x2000027")]
	private enum Pass
	{
		CoCCalculation = 0,
		CoCTemporalFilter = 1,
		DownsampleAndPrefilter = 2,
		BokehSmallKernel = 3,
		BokehMediumKernel = 4,
		BokehLargeKernel = 5,
		BokehVeryLargeKernel = 6,
		PostFilter = 7,
		Combine = 8,
		DebugOverlay = 9,
	}

	[Token(Token = "0x400009B")]
	private const int k_NumEyes = 2; //Field offset: 0x0
	[Token(Token = "0x400009C")]
	private const int k_NumCoCHistoryTextures = 2; //Field offset: 0x0
	[Token(Token = "0x400009F")]
	private const float k_FilmHeight = 0.024; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400009D")]
	private readonly RenderTexture[][] m_CoCHistoryTextures; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400009E")]
	private Int32[] m_HistoryPingPong; //Field offset: 0x28

	[Address(RVA = "0x17B3E1C", Offset = "0x17B3E1C", Length = "0x148")]
	[Token(Token = "0x6000041")]
	public DepthOfFieldRenderer() { }

	[Address(RVA = "0x17B4004", Offset = "0x17B4004", Length = "0x80")]
	[Token(Token = "0x6000044")]
	private float CalculateMaxCoCRadius(int screenHeight) { }

	[Address(RVA = "0x17B4084", Offset = "0x17B4084", Length = "0x250")]
	[Token(Token = "0x6000045")]
	private RenderTexture CheckHistory(int eye, int id, PostProcessRenderContext context, RenderTextureFormat format) { }

	[Address(RVA = "0x17B3F64", Offset = "0x17B3F64", Length = "0x8")]
	[Token(Token = "0x6000042")]
	public virtual DepthTextureMode GetCameraFlags() { }

	[Address(RVA = "0x17B4BC4", Offset = "0x17B4BC4", Length = "0xE8")]
	[Token(Token = "0x6000047")]
	public virtual void Release() { }

	[Address(RVA = "0x17B42D4", Offset = "0x17B42D4", Length = "0x8F0")]
	[Token(Token = "0x6000046")]
	public virtual void Render(PostProcessRenderContext context) { }

	[Address(RVA = "0x17B3F6C", Offset = "0x17B3F6C", Length = "0x98")]
	[Token(Token = "0x6000043")]
	private RenderTextureFormat SelectFormat(RenderTextureFormat primary, RenderTextureFormat secondary) { }

}

