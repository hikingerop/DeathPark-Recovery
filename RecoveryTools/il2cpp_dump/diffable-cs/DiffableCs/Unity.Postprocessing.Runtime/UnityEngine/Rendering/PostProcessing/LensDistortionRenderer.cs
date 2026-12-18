namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x200002E")]
internal sealed class LensDistortionRenderer : PostProcessEffectRenderer<LensDistortion>
{

	[Address(RVA = "0x17B5FA4", Offset = "0x17B5FA4", Length = "0x48")]
	[Token(Token = "0x6000058")]
	public LensDistortionRenderer() { }

	[Address(RVA = "0x17B5DA8", Offset = "0x17B5DA8", Length = "0x1FC")]
	[Token(Token = "0x6000057")]
	public virtual void Render(PostProcessRenderContext context) { }

}

