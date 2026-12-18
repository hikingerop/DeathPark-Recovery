namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x2000011")]
internal sealed class AmbientOcclusionRenderer : PostProcessEffectRenderer<AmbientOcclusion>
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400002B")]
	private IAmbientOcclusionMethod[] m_Methods; //Field offset: 0x20

	[Address(RVA = "0x17AD7CC", Offset = "0x17AD7CC", Length = "0x48")]
	[Token(Token = "0x600001B")]
	public AmbientOcclusionRenderer() { }

	[Address(RVA = "0x17AD4DC", Offset = "0x17AD4DC", Length = "0x70")]
	[Token(Token = "0x6000015")]
	public IAmbientOcclusionMethod Get() { }

	[Address(RVA = "0x17AD54C", Offset = "0x17AD54C", Length = "0xA8")]
	[Token(Token = "0x6000016")]
	public virtual DepthTextureMode GetCameraFlags() { }

	[Address(RVA = "0x17AD750", Offset = "0x17AD750", Length = "0x78")]
	[Token(Token = "0x6000019")]
	public MultiScaleVO GetMultiScaleVO() { }

	[Address(RVA = "0x17AD6DC", Offset = "0x17AD6DC", Length = "0x74")]
	[Token(Token = "0x6000018")]
	public ScalableAO GetScalableAO() { }

	[Address(RVA = "0x17ACE74", Offset = "0x17ACE74", Length = "0x130")]
	[Token(Token = "0x6000013")]
	public virtual void Init() { }

	[Address(RVA = "0x17AD44C", Offset = "0x17AD44C", Length = "0x90")]
	[Token(Token = "0x6000014")]
	public bool IsAmbientOnly(PostProcessRenderContext context) { }

	[Address(RVA = "0x17AD5F4", Offset = "0x17AD5F4", Length = "0xE8")]
	[Token(Token = "0x6000017")]
	public virtual void Release() { }

	[Address(RVA = "0x17AD7C8", Offset = "0x17AD7C8", Length = "0x4")]
	[Token(Token = "0x600001A")]
	public virtual void Render(PostProcessRenderContext context) { }

}

