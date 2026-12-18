namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x200001B")]
internal sealed class ChromaticAberrationRenderer : PostProcessEffectRenderer<ChromaticAberration>
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000056")]
	private Texture2D m_InternalSpectralLut; //Field offset: 0x20

	[Address(RVA = "0x17AFC2C", Offset = "0x17AFC2C", Length = "0x48")]
	[Token(Token = "0x600002C")]
	public ChromaticAberrationRenderer() { }

	[Address(RVA = "0x17AFBC8", Offset = "0x17AFBC8", Length = "0x64")]
	[Token(Token = "0x600002B")]
	public virtual void Release() { }

	[Address(RVA = "0x17AF7EC", Offset = "0x17AF7EC", Length = "0x3DC")]
	[Token(Token = "0x600002A")]
	public virtual void Render(PostProcessRenderContext context) { }

}

