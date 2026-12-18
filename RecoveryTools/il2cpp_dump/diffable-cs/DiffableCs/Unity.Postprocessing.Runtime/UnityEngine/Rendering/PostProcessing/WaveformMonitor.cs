namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x200004E")]
public sealed class WaveformMonitor : Monitor
{
	[Token(Token = "0x4000155")]
	private const int k_ThreadGroupSize = 256; //Field offset: 0x0
	[Token(Token = "0x4000156")]
	private const int k_ThreadGroupSizeX = 16; //Field offset: 0x0
	[Token(Token = "0x4000157")]
	private const int k_ThreadGroupSizeY = 16; //Field offset: 0x0
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000152")]
	public float exposure; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000153")]
	public int height; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000154")]
	private ComputeBuffer m_Data; //Field offset: 0x28

	[Address(RVA = "0x17BFA8C", Offset = "0x17BFA8C", Length = "0x18")]
	[Token(Token = "0x60000BB")]
	public WaveformMonitor() { }

	[Address(RVA = "0x17BF0B8", Offset = "0x17BF0B8", Length = "0x8")]
	[Token(Token = "0x60000B8")]
	internal virtual bool NeedsHalfRes() { }

	[Address(RVA = "0x17BF090", Offset = "0x17BF090", Length = "0x28")]
	[Token(Token = "0x60000B7")]
	internal virtual void OnDisable() { }

	[Address(RVA = "0x17BF134", Offset = "0x17BF134", Length = "0x6B4")]
	[Token(Token = "0x60000BA")]
	internal virtual void Render(PostProcessRenderContext context) { }

	[Address(RVA = "0x17BF0C0", Offset = "0x17BF0C0", Length = "0x74")]
	[Token(Token = "0x60000B9")]
	internal virtual bool ShaderResourcesAvailable(PostProcessRenderContext context) { }

}

