namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x2000017")]
internal sealed class BloomRenderer : PostProcessEffectRenderer<Bloom>
{
	[Token(Token = "0x2000019")]
	private struct Level
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000051")]
		internal int down; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000052")]
		internal int up; //Field offset: 0x4

	}

	[Token(Token = "0x2000018")]
	private enum Pass
	{
		Prefilter13 = 0,
		Prefilter4 = 1,
		Downsample13 = 2,
		Downsample4 = 3,
		UpsampleTent = 4,
		UpsampleBox = 5,
		DebugOverlayThreshold = 6,
		DebugOverlayTent = 7,
		DebugOverlayBox = 8,
	}

	[Token(Token = "0x4000046")]
	private const int k_MaxPyramidSize = 16; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000045")]
	private Level[] m_Pyramid; //Field offset: 0x20

	[Address(RVA = "0x17AF694", Offset = "0x17AF694", Length = "0x48")]
	[Token(Token = "0x6000027")]
	public BloomRenderer() { }

	[Address(RVA = "0x17AE7E4", Offset = "0x17AE7E4", Length = "0x130")]
	[Token(Token = "0x6000025")]
	public virtual void Init() { }

	[Address(RVA = "0x17AE914", Offset = "0x17AE914", Length = "0xD80")]
	[Token(Token = "0x6000026")]
	public virtual void Render(PostProcessRenderContext context) { }

}

