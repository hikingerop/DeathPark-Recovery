namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x2000021")]
internal sealed class ColorGradingRenderer : PostProcessEffectRenderer<ColorGrading>
{
	[Token(Token = "0x2000022")]
	private enum Pass
	{
		LutGenLDRFromScratch = 0,
		LutGenLDR = 1,
		LutGenHDR2D = 2,
	}

	[Token(Token = "0x400008B")]
	private const int k_Lut2DSize = 32; //Field offset: 0x0
	[Token(Token = "0x400008C")]
	private const int k_Lut3DSize = 33; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000087")]
	private Texture2D m_GradingCurves; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000088")]
	private readonly Color[] m_Pixels; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000089")]
	private RenderTexture m_InternalLdrLut; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400008A")]
	private RenderTexture m_InternalLogLut; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400008D")]
	private readonly HableCurve m_HableCurve; //Field offset: 0x40

	[Address(RVA = "0x17B3C08", Offset = "0x17B3C08", Length = "0xA4")]
	[Token(Token = "0x600003D")]
	public ColorGradingRenderer() { }

	[Address(RVA = "0x17B3414", Offset = "0x17B3414", Length = "0x1D0")]
	[Token(Token = "0x6000036")]
	private void CheckInternalLogLut() { }

	[Address(RVA = "0x17B3924", Offset = "0x17B3924", Length = "0x19C")]
	[Token(Token = "0x6000037")]
	private void CheckInternalStripLut() { }

	[Address(RVA = "0x17B3AF4", Offset = "0x17B3AF4", Length = "0x28")]
	[Token(Token = "0x600003B")]
	private static TextureFormat GetCurveFormat() { }

	[Address(RVA = "0x17B35E4", Offset = "0x17B35E4", Length = "0x340")]
	[Token(Token = "0x6000038")]
	private Texture2D GetCurveTexture(bool hdr) { }

	[Address(RVA = "0x17B3AC0", Offset = "0x17B3AC0", Length = "0x34")]
	[Token(Token = "0x600003A")]
	private static RenderTextureFormat GetLutFormat() { }

	[Address(RVA = "0x17B3B1C", Offset = "0x17B3B1C", Length = "0x68")]
	[Token(Token = "0x6000039")]
	private static bool IsRenderTextureFormatSupportedForLinearFiltering(RenderTextureFormat format) { }

	[Address(RVA = "0x17B3B84", Offset = "0x17B3B84", Length = "0x84")]
	[Token(Token = "0x600003C")]
	public virtual void Release() { }

	[Address(RVA = "0x17B0830", Offset = "0x17B0830", Length = "0x144")]
	[Token(Token = "0x6000031")]
	public virtual void Render(PostProcessRenderContext context) { }

	[Address(RVA = "0x17B0974", Offset = "0x17B0974", Length = "0x1FC")]
	[Token(Token = "0x6000032")]
	private void RenderExternalPipeline3D(PostProcessRenderContext context) { }

	[Address(RVA = "0x17B19C4", Offset = "0x17B19C4", Length = "0xD70")]
	[Token(Token = "0x6000034")]
	private void RenderHDRPipeline2D(PostProcessRenderContext context) { }

	[Address(RVA = "0x17B0B70", Offset = "0x17B0B70", Length = "0xE54")]
	[Token(Token = "0x6000033")]
	private void RenderHDRPipeline3D(PostProcessRenderContext context) { }

	[Address(RVA = "0x17B2734", Offset = "0x17B2734", Length = "0xCE0")]
	[Token(Token = "0x6000035")]
	private void RenderLDRPipeline2D(PostProcessRenderContext context) { }

}

