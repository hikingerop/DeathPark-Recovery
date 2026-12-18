namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x200004D")]
public sealed class VectorscopeMonitor : Monitor
{
	[Token(Token = "0x4000150")]
	private const int k_ThreadGroupSizeX = 16; //Field offset: 0x0
	[Token(Token = "0x4000151")]
	private const int k_ThreadGroupSizeY = 16; //Field offset: 0x0
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400014D")]
	public int size; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400014E")]
	public float exposure; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400014F")]
	private ComputeBuffer m_Data; //Field offset: 0x28

	[Address(RVA = "0x17BF078", Offset = "0x17BF078", Length = "0x18")]
	[Token(Token = "0x60000B6")]
	public VectorscopeMonitor() { }

	[Address(RVA = "0x17BEA04", Offset = "0x17BEA04", Length = "0x8")]
	[Token(Token = "0x60000B3")]
	internal virtual bool NeedsHalfRes() { }

	[Address(RVA = "0x17BE9DC", Offset = "0x17BE9DC", Length = "0x28")]
	[Token(Token = "0x60000B2")]
	internal virtual void OnDisable() { }

	[Address(RVA = "0x17BEA80", Offset = "0x17BEA80", Length = "0x5F8")]
	[Token(Token = "0x60000B5")]
	internal virtual void Render(PostProcessRenderContext context) { }

	[Address(RVA = "0x17BEA0C", Offset = "0x17BEA0C", Length = "0x74")]
	[Token(Token = "0x60000B4")]
	internal virtual bool ShaderResourcesAvailable(PostProcessRenderContext context) { }

}

