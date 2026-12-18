namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x2000246")]
internal class RenderGraphBuilders : IBaseRenderGraphBuilder, IDisposable, IComputeRenderGraphBuilder, IRasterRenderGraphBuilder, IUnsafeRenderGraphBuilder
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A35")]
	private RenderGraphPass m_RenderPass; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A36")]
	private RenderGraphResourceRegistry m_Resources; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A37")]
	private RenderGraph m_RenderGraph; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A38")]
	private bool m_Disposed; //Field offset: 0x28

	[Address(RVA = "0x195E778", Offset = "0x195E778", Length = "0x28")]
	[Token(Token = "0x6000FC0")]
	public RenderGraphBuilders() { }

	[Address(RVA = "0x196A628", Offset = "0x196A628", Length = "0x24")]
	[Token(Token = "0x6000FC4")]
	public override void AllowGlobalStateModification(bool value) { }

	[Address(RVA = "0x196A5F4", Offset = "0x196A5F4", Length = "0x34")]
	[Token(Token = "0x6000FC3")]
	public override void AllowPassCulling(bool value) { }

	[Address(RVA = "0x196C598", Offset = "0x196C598", Length = "0x1B8")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x6000FE1")]
	private void CheckFrameBufferFetchEmulationIsSupported(in TextureHandle tex) { }

	[Address(RVA = "0x196B13C", Offset = "0x196B13C", Length = "0x3EC")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x6000FCF")]
	private void CheckNotUseFragment(TextureHandle tex) { }

	[Address(RVA = "0x196C280", Offset = "0x196C280", Length = "0x318")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x6000FE0")]
	private void CheckResource(in ResourceHandle res, bool checkTransientReadWrite = false) { }

	[Address(RVA = "0x196B7BC", Offset = "0x196B7BC", Length = "0x740")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x6000FD4")]
	private void CheckUseFragment(TextureHandle tex, bool isDepth) { }

	[Address(RVA = "0x196A8C8", Offset = "0x196A8C8", Length = "0x5C")]
	[Token(Token = "0x6000FC7")]
	public BufferHandle CreateTransientBuffer(in BufferHandle computebuffer) { }

	[Address(RVA = "0x196A668", Offset = "0x196A668", Length = "0x64")]
	[Token(Token = "0x6000FC6")]
	public BufferHandle CreateTransientBuffer(in BufferDesc desc) { }

	[Address(RVA = "0x196A924", Offset = "0x196A924", Length = "0x58")]
	[Token(Token = "0x6000FC8")]
	public TextureHandle CreateTransientTexture(in TextureDesc desc) { }

	[Address(RVA = "0x196A97C", Offset = "0x196A97C", Length = "0x6C")]
	[Token(Token = "0x6000FC9")]
	public TextureHandle CreateTransientTexture(in TextureHandle texture) { }

	[Address(RVA = "0x196A9E8", Offset = "0x196A9E8", Length = "0x14")]
	[Token(Token = "0x6000FCA")]
	public override void Dispose() { }

	[Address(RVA = "0x196A9FC", Offset = "0x196A9FC", Length = "0x490")]
	[Token(Token = "0x6000FCB")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x196A5D8", Offset = "0x196A5D8", Length = "0x1C")]
	[Token(Token = "0x6000FC2")]
	public override void EnableAsyncCompute(bool value) { }

	[Address(RVA = "0x196A64C", Offset = "0x196A64C", Length = "0x1C")]
	[Token(Token = "0x6000FC5")]
	public override void EnableFoveatedRasterization(bool value) { }

	[Address(RVA = "0x196B0C4", Offset = "0x196B0C4", Length = "0x58")]
	[Token(Token = "0x6000FDF")]
	private ResourceHandle GetLatestVersionHandle(in ResourceHandle handle) { }

	[Address(RVA = "0x196B6FC", Offset = "0x196B6FC", Length = "0xC0")]
	[Token(Token = "0x6000FD3")]
	public void SetGlobalTextureAfterPass(in TextureHandle input, int propertyId) { }

	[Address(RVA = "0x196BF80", Offset = "0x196BF80", Length = "0x84")]
	[Token(Token = "0x6000FD6")]
	public override void SetInputAttachment(TextureHandle tex, int index, AccessFlags flags, int mipLevel, int depthSlice) { }

	[Address(RVA = "0x196C080", Offset = "0x196C080", Length = "0x74")]
	[Token(Token = "0x6000FD8")]
	public override TextureHandle SetRandomAccessAttachment(TextureHandle input, int index, AccessFlags flags = 1) { }

	[Address(RVA = "0x196BEFC", Offset = "0x196BEFC", Length = "0x84")]
	[Token(Token = "0x6000FD5")]
	public override void SetRenderAttachment(TextureHandle tex, int index, AccessFlags flags, int mipLevel, int depthSlice) { }

	[Address(RVA = "0x196C004", Offset = "0x196C004", Length = "0x7C")]
	[Token(Token = "0x6000FD7")]
	public override void SetRenderAttachmentDepth(TextureHandle tex, AccessFlags flags, int mipLevel, int depthSlice) { }

	[Address(RVA = "0xF4DF24", Offset = "0xF4DF24", Length = "0xD8")]
	[Token(Token = "0x6000FDB")]
	public override void SetRenderFunc(BaseRenderFunc<PassData, ComputeGraphContext> renderFunc) { }

	[Address(RVA = "0xF4DFFC", Offset = "0xF4DFFC", Length = "0xD8")]
	[Token(Token = "0x6000FDC")]
	public override void SetRenderFunc(BaseRenderFunc<PassData, RasterGraphContext> renderFunc) { }

	[Address(RVA = "0xF4E0D4", Offset = "0xF4E0D4", Length = "0xD8")]
	[Token(Token = "0x6000FDD")]
	public override void SetRenderFunc(BaseRenderFunc<PassData, UnsafeGraphContext> renderFunc) { }

	[Address(RVA = "0x196A550", Offset = "0x196A550", Length = "0x88")]
	[Token(Token = "0x6000FC1")]
	public void Setup(RenderGraphPass renderPass, RenderGraphResourceRegistry resources, RenderGraph renderGraph) { }

	[Address(RVA = "0x196C798", Offset = "0x196C798", Length = "0x14")]
	[Token(Token = "0x6000FE8")]
	private override BufferHandle UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.CreateTransientBuffer(in BufferHandle computebuffer) { }

	[Address(RVA = "0x196C784", Offset = "0x196C784", Length = "0x14")]
	[Token(Token = "0x6000FE7")]
	private override BufferHandle UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.CreateTransientBuffer(in BufferDesc desc) { }

	[Address(RVA = "0x196C77C", Offset = "0x196C77C", Length = "0x4")]
	[Token(Token = "0x6000FE5")]
	private override TextureHandle UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.CreateTransientTexture(in TextureDesc desc) { }

	[Address(RVA = "0x196C780", Offset = "0x196C780", Length = "0x4")]
	[Token(Token = "0x6000FE6")]
	private override TextureHandle UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.CreateTransientTexture(in TextureHandle texture) { }

	[Address(RVA = "0x196C758", Offset = "0x196C758", Length = "0x4")]
	[Token(Token = "0x6000FE3")]
	private override void UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.SetGlobalTextureAfterPass(in TextureHandle input, int propertyId) { }

	[Address(RVA = "0x196C75C", Offset = "0x196C75C", Length = "0x20")]
	[Token(Token = "0x6000FE4")]
	private override BufferHandle UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.UseBuffer(in BufferHandle input, AccessFlags flags) { }

	[Address(RVA = "0x196C7AC", Offset = "0x196C7AC", Length = "0xC08")]
	[Token(Token = "0x6000FE9")]
	private override void UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.UseRendererList(in RendererListHandle input) { }

	[Address(RVA = "0x196C750", Offset = "0x196C750", Length = "0x8")]
	[Token(Token = "0x6000FE2")]
	private override void UnityEngine.Rendering.RenderGraphModule.IBaseRenderGraphBuilder.UseTexture(in TextureHandle input, AccessFlags flags) { }

	[Address(RVA = "0x196B6E0", Offset = "0x196B6E0", Length = "0x1C")]
	[Token(Token = "0x6000FD2")]
	public override void UseAllGlobalTextures(bool enable) { }

	[Address(RVA = "0x196B11C", Offset = "0x196B11C", Length = "0x20")]
	[Token(Token = "0x6000FCE")]
	public BufferHandle UseBuffer(in BufferHandle input, AccessFlags flags) { }

	[Address(RVA = "0x196C178", Offset = "0x196C178", Length = "0x90")]
	[Token(Token = "0x6000FDA")]
	public override BufferHandle UseBufferRandomAccess(BufferHandle input, int index, bool preserveCounterValue, AccessFlags flags = 1) { }

	[Address(RVA = "0x196C0F4", Offset = "0x196C0F4", Length = "0x84")]
	[Token(Token = "0x6000FD9")]
	public override BufferHandle UseBufferRandomAccess(BufferHandle input, int index, AccessFlags flags = 1) { }

	[Address(RVA = "0x196B528", Offset = "0x196B528", Length = "0x1B8")]
	[Token(Token = "0x6000FD1")]
	public override void UseGlobalTexture(int propertyId, AccessFlags flags) { }

	[Address(RVA = "0x196C208", Offset = "0x196C208", Length = "0x78")]
	[Token(Token = "0x6000FDE")]
	public void UseRendererList(in RendererListHandle input) { }

	[Address(RVA = "0x196A6CC", Offset = "0x196A6CC", Length = "0x1FC")]
	[Token(Token = "0x6000FCD")]
	private ResourceHandle UseResource(in ResourceHandle handle, AccessFlags flags, bool isTransient = false) { }

	[Address(RVA = "0x196AE8C", Offset = "0x196AE8C", Length = "0x8")]
	[Token(Token = "0x6000FD0")]
	public void UseTexture(in TextureHandle input, AccessFlags flags) { }

	[Address(RVA = "0x196AE94", Offset = "0x196AE94", Length = "0x230")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x6000FCC")]
	private void ValidateWriteTo(in ResourceHandle handle) { }

}

