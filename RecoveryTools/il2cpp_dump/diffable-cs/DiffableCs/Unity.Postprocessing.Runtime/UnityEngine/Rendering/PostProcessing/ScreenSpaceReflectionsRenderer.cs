namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x200003C")]
internal sealed class ScreenSpaceReflectionsRenderer : PostProcessEffectRenderer<ScreenSpaceReflections>
{
	[Token(Token = "0x200003E")]
	private enum Pass
	{
		Test = 0,
		Resolve = 1,
		Reproject = 2,
		Composite = 3,
	}

	[Token(Token = "0x200003D")]
	private class QualityPreset
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000109")]
		public int maximumIterationCount; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400010A")]
		public float thickness; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400010B")]
		public ScreenSpaceReflectionResolution downsampling; //Field offset: 0x18

		[Address(RVA = "0x17BBEA8", Offset = "0x17BBEA8", Length = "0x8")]
		[Token(Token = "0x6000087")]
		public QualityPreset() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000105")]
	private RenderTexture m_Resolve; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000106")]
	private RenderTexture m_History; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000107")]
	private Int32[] m_MipIDs; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000108")]
	private readonly QualityPreset[] m_Presets; //Field offset: 0x38

	[Address(RVA = "0x17BBBE4", Offset = "0x17BBBE4", Length = "0x2C4")]
	[Token(Token = "0x6000086")]
	public ScreenSpaceReflectionsRenderer() { }

	[Address(RVA = "0x17BA9D4", Offset = "0x17BA9D4", Length = "0x200")]
	[Token(Token = "0x6000083")]
	internal void CheckRT(ref RenderTexture rt, int width, int height, FilterMode filterMode, bool useMipMap) { }

	[Address(RVA = "0x17BA9CC", Offset = "0x17BA9CC", Length = "0x8")]
	[Token(Token = "0x6000082")]
	public virtual DepthTextureMode GetCameraFlags() { }

	[Address(RVA = "0x17BBB70", Offset = "0x17BBB70", Length = "0x74")]
	[Token(Token = "0x6000085")]
	public virtual void Release() { }

	[Address(RVA = "0x17BABD4", Offset = "0x17BABD4", Length = "0xF9C")]
	[Token(Token = "0x6000084")]
	public virtual void Render(PostProcessRenderContext context) { }

}

