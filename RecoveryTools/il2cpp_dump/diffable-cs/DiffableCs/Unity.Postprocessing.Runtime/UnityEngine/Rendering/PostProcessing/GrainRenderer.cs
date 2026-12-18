namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x200002C")]
internal sealed class GrainRenderer : PostProcessEffectRenderer<Grain>
{
	[Token(Token = "0x40000B6")]
	private const int k_SampleCount = 1024; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000B5")]
	private RenderTexture m_GrainLookupRT; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000B7")]
	private int m_SampleIndex; //Field offset: 0x28

	[Address(RVA = "0x17B59DC", Offset = "0x17B59DC", Length = "0x48")]
	[Token(Token = "0x6000054")]
	public GrainRenderer() { }

	[Address(RVA = "0x17B5910", Offset = "0x17B5910", Length = "0x64")]
	[Token(Token = "0x6000052")]
	private RenderTextureFormat GetLookupFormat() { }

	[Address(RVA = "0x17B5974", Offset = "0x17B5974", Length = "0x68")]
	[Token(Token = "0x6000053")]
	public virtual void Release() { }

	[Address(RVA = "0x17B535C", Offset = "0x17B535C", Length = "0x5B4")]
	[Token(Token = "0x6000051")]
	public virtual void Render(PostProcessRenderContext context) { }

}

