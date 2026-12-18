namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000048")]
public sealed class HistogramMonitor : Monitor
{
	[Token(Token = "0x2000049")]
	internal enum Channel
	{
		Red = 0,
		Green = 1,
		Blue = 2,
		Master = 3,
	}

	[Token(Token = "0x400013B")]
	private const int k_NumBins = 256; //Field offset: 0x0
	[Token(Token = "0x400013C")]
	private const int k_ThreadGroupSizeX = 16; //Field offset: 0x0
	[Token(Token = "0x400013D")]
	private const int k_ThreadGroupSizeY = 16; //Field offset: 0x0
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000137")]
	public int width; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000138")]
	public int height; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000139")]
	public Channel channel; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400013A")]
	private ComputeBuffer m_Data; //Field offset: 0x28

	[Address(RVA = "0x17BE2D4", Offset = "0x17BE2D4", Length = "0x1C")]
	[Token(Token = "0x60000A4")]
	public HistogramMonitor() { }

	[Address(RVA = "0x17BD888", Offset = "0x17BD888", Length = "0x8")]
	[Token(Token = "0x60000A1")]
	internal virtual bool NeedsHalfRes() { }

	[Address(RVA = "0x17BD808", Offset = "0x17BD808", Length = "0x28")]
	[Token(Token = "0x60000A0")]
	internal virtual void OnDisable() { }

	[Address(RVA = "0x17BD904", Offset = "0x17BD904", Length = "0x530")]
	[Token(Token = "0x60000A3")]
	internal virtual void Render(PostProcessRenderContext context) { }

	[Address(RVA = "0x17BD890", Offset = "0x17BD890", Length = "0x74")]
	[Token(Token = "0x60000A2")]
	internal virtual bool ShaderResourcesAvailable(PostProcessRenderContext context) { }

}

