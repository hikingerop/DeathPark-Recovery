namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Token(Token = "0x2000245")]
public struct RenderGraphBuilder : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A31")]
	private RenderGraphPass m_RenderPass; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000A32")]
	private RenderGraphResourceRegistry m_Resources; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A33")]
	private RenderGraph m_RenderGraph; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A34")]
	private bool m_Disposed; //Field offset: 0x18

	[Address(RVA = "0x196A264", Offset = "0x196A264", Length = "0x10")]
	[Token(Token = "0x6000FBC")]
	internal RenderGraphBuilder(RenderGraphPass renderPass, RenderGraphResourceRegistry resources, RenderGraph renderGraph) { }

	[Address(RVA = "0x19605CC", Offset = "0x19605CC", Length = "0x1C")]
	[Token(Token = "0x6000FB7")]
	public void AllowPassCulling(bool value) { }

	[Address(RVA = "0x196A1C8", Offset = "0x196A1C8", Length = "0x1C")]
	[Token(Token = "0x6000FBA")]
	public void AllowRendererListCulling(bool value) { }

	[Address(RVA = "0x196A274", Offset = "0x196A274", Length = "0x2DC")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x6000FBE")]
	private void CheckResource(in ResourceHandle res, bool checkTransientReadWrite = true) { }

	[Address(RVA = "0x196A050", Offset = "0x196A050", Length = "0x68")]
	[Token(Token = "0x6000FB3")]
	public BufferHandle CreateTransientBuffer(in BufferDesc desc) { }

	[Address(RVA = "0x196A0B8", Offset = "0x196A0B8", Length = "0x9C")]
	[Token(Token = "0x6000FB4")]
	public BufferHandle CreateTransientBuffer(in BufferHandle graphicsbuffer) { }

	[Address(RVA = "0x1969DD8", Offset = "0x1969DD8", Length = "0x5C")]
	[Token(Token = "0x6000FAC")]
	public TextureHandle CreateTransientTexture(in TextureDesc desc) { }

	[Address(RVA = "0x1969E34", Offset = "0x1969E34", Length = "0xA4")]
	[Token(Token = "0x6000FAD")]
	public TextureHandle CreateTransientTexture(in TextureHandle texture) { }

	[Address(RVA = "0x196A1E4", Offset = "0x196A1E4", Length = "0x80")]
	[Token(Token = "0x6000FBB")]
	public RendererListHandle DependsOn(in RendererListHandle input) { }

	[Address(RVA = "0x196A194", Offset = "0x196A194", Length = "0x34")]
	[Token(Token = "0x6000FBD")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x196A18C", Offset = "0x196A18C", Length = "0x8")]
	[Token(Token = "0x6000FB9")]
	public override void Dispose() { }

	[Address(RVA = "0x196A154", Offset = "0x196A154", Length = "0x1C")]
	[Token(Token = "0x6000FB6")]
	public void EnableAsyncCompute(bool value) { }

	[Address(RVA = "0x196A170", Offset = "0x196A170", Length = "0x1C")]
	[Token(Token = "0x6000FB8")]
	public void EnableFoveatedRasterization(bool value) { }

	[Address(RVA = "0x19605E8", Offset = "0x19605E8", Length = "0x1C")]
	[Token(Token = "0x6000FBF")]
	internal void GenerateDebugData(bool value) { }

	[Address(RVA = "0x1969FD8", Offset = "0x1969FD8", Length = "0x2C")]
	[Token(Token = "0x6000FB1")]
	public BufferHandle ReadBuffer(in BufferHandle input) { }

	[Address(RVA = "0x1969F24", Offset = "0x1969F24", Length = "0x2C")]
	[Token(Token = "0x6000FAF")]
	public RayTracingAccelerationStructureHandle ReadRayTracingAccelerationStructure(in RayTracingAccelerationStructureHandle input) { }

	[Address(RVA = "0x1969C9C", Offset = "0x1969C9C", Length = "0xE0")]
	[Token(Token = "0x6000FA9")]
	public TextureHandle ReadTexture(in TextureHandle input) { }

	[Address(RVA = "0x1969D7C", Offset = "0x1969D7C", Length = "0x5C")]
	[Token(Token = "0x6000FAB")]
	public TextureHandle ReadWriteTexture(in TextureHandle input) { }

	[Address(RVA = "0xF4DE4C", Offset = "0xF4DE4C", Length = "0xD8")]
	[Token(Token = "0x6000FB5")]
	public void SetRenderFunc(BaseRenderFunc<PassData, RenderGraphContext> renderFunc) { }

	[Address(RVA = "0x1969A94", Offset = "0x1969A94", Length = "0xD0")]
	[Token(Token = "0x6000FA7")]
	public TextureHandle UseColorBuffer(in TextureHandle input, int index) { }

	[Address(RVA = "0x1969B64", Offset = "0x1969B64", Length = "0xF0")]
	[Token(Token = "0x6000FA8")]
	public TextureHandle UseDepthBuffer(in TextureHandle input, DepthAccess flags) { }

	[Address(RVA = "0x1969F50", Offset = "0x1969F50", Length = "0x88")]
	[Token(Token = "0x6000FB0")]
	public RendererListHandle UseRendererList(in RendererListHandle input) { }

	[Address(RVA = "0x196A004", Offset = "0x196A004", Length = "0x4C")]
	[Token(Token = "0x6000FB2")]
	public BufferHandle WriteBuffer(in BufferHandle input) { }

	[Address(RVA = "0x1969ED8", Offset = "0x1969ED8", Length = "0x4C")]
	[Token(Token = "0x6000FAE")]
	public RayTracingAccelerationStructureHandle WriteRayTracingAccelerationStructure(in RayTracingAccelerationStructureHandle input) { }

	[Address(RVA = "0x1969C54", Offset = "0x1969C54", Length = "0x48")]
	[Token(Token = "0x6000FAA")]
	public TextureHandle WriteTexture(in TextureHandle input) { }

}

