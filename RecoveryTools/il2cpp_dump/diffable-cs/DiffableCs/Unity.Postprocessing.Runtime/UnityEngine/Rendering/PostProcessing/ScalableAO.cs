namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x2000035")]
internal sealed class ScalableAO : IAmbientOcclusionMethod
{
	[Token(Token = "0x2000036")]
	private enum Pass
	{
		OcclusionEstimationForward = 0,
		OcclusionEstimationDeferred = 1,
		HorizontalBlurForward = 2,
		HorizontalBlurDeferred = 3,
		VerticalBlur = 4,
		CompositionForward = 5,
		CompositionDeferred = 6,
		DebugOverlay = 7,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000E3")]
	private RenderTexture m_Result; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000E4")]
	private PropertySheet m_PropertySheet; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000E5")]
	private AmbientOcclusion m_Settings; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000E6")]
	private readonly RenderTargetIdentifier[] m_MRT; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000E7")]
	private readonly Int32[] m_SampleCount; //Field offset: 0x30

	[Address(RVA = "0x17ACFA4", Offset = "0x17ACFA4", Length = "0x128")]
	[Token(Token = "0x6000076")]
	public ScalableAO(AmbientOcclusion settings) { }

	[Address(RVA = "0x17BA400", Offset = "0x17BA400", Length = "0x1A0")]
	[Token(Token = "0x600007C")]
	public override void CompositeAmbientOnly(PostProcessRenderContext context) { }

	[Address(RVA = "0x17B9B58", Offset = "0x17B9B58", Length = "0x198")]
	[Token(Token = "0x6000078")]
	private void DoLazyInitialization(PostProcessRenderContext context) { }

	[Address(RVA = "0x17B9B50", Offset = "0x17B9B50", Length = "0x8")]
	[Token(Token = "0x6000077")]
	public override DepthTextureMode GetCameraFlags() { }

	[Address(RVA = "0x17BA5A0", Offset = "0x17BA5A0", Length = "0x64")]
	[Token(Token = "0x600007D")]
	public override void Release() { }

	[Address(RVA = "0x17B9CF0", Offset = "0x17B9CF0", Length = "0x4CC")]
	[Token(Token = "0x6000079")]
	private void Render(PostProcessRenderContext context, CommandBuffer cmd, int occlusionSource) { }

	[Address(RVA = "0x17BA1BC", Offset = "0x17BA1BC", Length = "0x1B8")]
	[Token(Token = "0x600007A")]
	public override void RenderAfterOpaque(PostProcessRenderContext context) { }

	[Address(RVA = "0x17BA374", Offset = "0x17BA374", Length = "0x8C")]
	[Token(Token = "0x600007B")]
	public override void RenderAmbientOnly(PostProcessRenderContext context) { }

}

