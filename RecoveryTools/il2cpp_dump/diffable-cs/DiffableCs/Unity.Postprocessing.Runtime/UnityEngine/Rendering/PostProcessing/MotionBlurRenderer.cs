namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x2000030")]
internal sealed class MotionBlurRenderer : PostProcessEffectRenderer<MotionBlur>
{
	[Token(Token = "0x2000031")]
	private enum Pass
	{
		VelocitySetup = 0,
		TileMax1 = 1,
		TileMax2 = 2,
		TileMaxV = 3,
		NeighborMax = 4,
		Reconstruction = 5,
	}


	[Address(RVA = "0x17B6BBC", Offset = "0x17B6BBC", Length = "0x48")]
	[Token(Token = "0x600005E")]
	public MotionBlurRenderer() { }

	[Address(RVA = "0x17B614C", Offset = "0x17B614C", Length = "0xAC")]
	[Token(Token = "0x600005C")]
	private void CreateTemporaryRT(PostProcessRenderContext context, int nameID, int width, int height, RenderTextureFormat RTFormat) { }

	[Address(RVA = "0x17B6144", Offset = "0x17B6144", Length = "0x8")]
	[Token(Token = "0x600005B")]
	public virtual DepthTextureMode GetCameraFlags() { }

	[Address(RVA = "0x17B61F8", Offset = "0x17B61F8", Length = "0x9C4")]
	[Token(Token = "0x600005D")]
	public virtual void Render(PostProcessRenderContext context) { }

}

