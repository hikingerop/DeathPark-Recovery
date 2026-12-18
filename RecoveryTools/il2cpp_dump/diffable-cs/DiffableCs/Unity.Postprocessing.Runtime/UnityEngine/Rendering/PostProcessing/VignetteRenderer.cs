namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x2000047")]
internal sealed class VignetteRenderer : PostProcessEffectRenderer<Vignette>
{

	[Address(RVA = "0x17BD7C0", Offset = "0x17BD7C0", Length = "0x48")]
	[Token(Token = "0x600009F")]
	public VignetteRenderer() { }

	[Address(RVA = "0x17BD4AC", Offset = "0x17BD4AC", Length = "0x314")]
	[Token(Token = "0x600009E")]
	public virtual void Render(PostProcessRenderContext context) { }

}

