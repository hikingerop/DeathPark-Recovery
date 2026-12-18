namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x2000264")]
internal class RenderGraphResourceRegistry
{
	[Token(Token = "0x2000267")]
	private class RenderGraphResourcesData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000AA7")]
		public DynamicArray<IRenderGraphResource> resourceArray; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000AA8")]
		public int sharedResourcesCount; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AA9")]
		public IRenderGraphResourcePool pool; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000AAA")]
		public ResourceCreateCallback createResourceCallback; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000AAB")]
		public ResourceCallback releaseResourceCallback; //Field offset: 0x30

		[Address(RVA = "0x1973420", Offset = "0x1973420", Length = "0xAC")]
		[Token(Token = "0x600110F")]
		public RenderGraphResourcesData() { }

		[Address(RVA = "0xF62730", Offset = "0xF62730", Length = "0x188")]
		[Token(Token = "0x6001113")]
		public int AddNewRenderGraphResource(out ResType outRes, bool pooledResource = true) { }

		[Address(RVA = "0x1978118", Offset = "0x1978118", Length = "0xB4")]
		[Token(Token = "0x6001111")]
		public void Cleanup() { }

		[Address(RVA = "0x1977F68", Offset = "0x1977F68", Length = "0x98")]
		[Token(Token = "0x6001110")]
		public void Clear(bool onException, int frameIndex) { }

		[Address(RVA = "0x1978068", Offset = "0x1978068", Length = "0x18")]
		[Token(Token = "0x6001112")]
		public void PurgeUnusedGraphicsResources(int frameIndex) { }

	}

	[Token(Token = "0x2000266")]
	private sealed class ResourceCallback : MulticastDelegate
	{

		[Address(RVA = "0x19735D0", Offset = "0x19735D0", Length = "0x104")]
		[Token(Token = "0x600110B")]
		public ResourceCallback(object object, IntPtr method) { }

		[Address(RVA = "0x1978340", Offset = "0x1978340", Length = "0x28")]
		[Token(Token = "0x600110D")]
		public override IAsyncResult BeginInvoke(InternalRenderGraphContext rgContext, IRenderGraphResource res, AsyncCallback callback, object object) { }

		[Address(RVA = "0x1978368", Offset = "0x1978368", Length = "0xC")]
		[Token(Token = "0x600110E")]
		public override void EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x197832C", Offset = "0x197832C", Length = "0x14")]
		[Token(Token = "0x600110C")]
		public override void Invoke(InternalRenderGraphContext rgContext, IRenderGraphResource res) { }

	}

	[Token(Token = "0x2000265")]
	private sealed class ResourceCreateCallback : MulticastDelegate
	{

		[Address(RVA = "0x19734CC", Offset = "0x19734CC", Length = "0x104")]
		[Token(Token = "0x6001107")]
		public ResourceCreateCallback(object object, IntPtr method) { }

		[Address(RVA = "0x19782DC", Offset = "0x19782DC", Length = "0x28")]
		[Token(Token = "0x6001109")]
		public override IAsyncResult BeginInvoke(InternalRenderGraphContext rgContext, IRenderGraphResource res, AsyncCallback callback, object object) { }

		[Address(RVA = "0x1978304", Offset = "0x1978304", Length = "0x28")]
		[Token(Token = "0x600110A")]
		public override bool EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x19782C8", Offset = "0x19782C8", Length = "0x14")]
		[Token(Token = "0x6001108")]
		public override bool Invoke(InternalRenderGraphContext rgContext, IRenderGraphResource res) { }

	}

	[Token(Token = "0x4000A97")]
	private const int kSharedResourceLifetime = 30; //Field offset: 0x0
	[Token(Token = "0x4000A98")]
	private static RenderGraphResourceRegistry m_CurrentRegistry; //Field offset: 0x0
	[Token(Token = "0x4000AA2")]
	private const int kInitialRendererListCount = 256; //Field offset: 0x0
	[Token(Token = "0x4000AA4")]
	private static RenderTargetIdentifier emptyId; //Field offset: 0x8
	[Token(Token = "0x4000AA5")]
	private static RenderTargetIdentifier builtinCameraRenderTarget; //Field offset: 0x30
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A99")]
	private RenderGraphResourcesData[] m_RenderGraphResources; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A9A")]
	private DynamicArray<RendererListResource> m_RendererListResources; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A9B")]
	private DynamicArray<RendererListLegacyResource> m_RendererListLegacyResources; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A9C")]
	private RenderGraphDebugParams m_RenderGraphDebug; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A9D")]
	private RenderGraphLogger m_ResourceLogger; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000A9E")]
	private RenderGraphLogger m_FrameInformationLogger; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000A9F")]
	private int m_CurrentFrameIndex; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000AA0")]
	private int m_ExecutionCount; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000AA1")]
	private RTHandle m_CurrentBackbuffer; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000AA3")]
	private List<RendererList> m_ActiveRendererLists; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000AA6")]
	internal bool forceManualClearOfResource; //Field offset: 0x58

	[Token(Token = "0x1700021F")]
	internal static RenderGraphResourceRegistry current
	{
		[Address(RVA = "0x19725A8", Offset = "0x19725A8", Length = "0x58")]
		[Token(Token = "0x60010AA")]
		internal get { } //Length: 88
		[Address(RVA = "0x1972600", Offset = "0x1972600", Length = "0x5C")]
		[Token(Token = "0x60010AB")]
		internal set { } //Length: 92
	}

	[Address(RVA = "0x197823C", Offset = "0x197823C", Length = "0x8C")]
	[Token(Token = "0x6001106")]
	private static RenderGraphResourceRegistry() { }

	[Address(RVA = "0x19730C4", Offset = "0x19730C4", Length = "0x35C")]
	[Token(Token = "0x60010B7")]
	internal RenderGraphResourceRegistry(RenderGraphDebugParams renderGraphDebug, RenderGraphLogger frameInformationLogger) { }

	[Address(RVA = "0x1972F54", Offset = "0x1972F54", Length = "0x170")]
	[Token(Token = "0x60010B6")]
	private RenderGraphResourceRegistry() { }

	[Address(RVA = "0x19738AC", Offset = "0x19738AC", Length = "0xA4")]
	[Token(Token = "0x60010B9")]
	internal void BeginExecute(int currentFrameIndex) { }

	[Address(RVA = "0x1973740", Offset = "0x1973740", Length = "0xAC")]
	[Token(Token = "0x60010B8")]
	internal void BeginRenderGraph(int executionCount) { }

	[Address(RVA = "0x1972B94", Offset = "0x1972B94", Length = "0xB0")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60010B1")]
	private void CheckBufferResource(BufferResource bufferResource) { }

	[Address(RVA = "0x1973B30", Offset = "0x1973B30", Length = "0x4")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60010BB")]
	private void CheckHandleValidity(in ResourceHandle res) { }

	[Address(RVA = "0x1973B34", Offset = "0x1973B34", Length = "0x1BC")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60010BC")]
	private void CheckHandleValidity(RenderGraphResourceType type, int index) { }

	[Address(RVA = "0x197265C", Offset = "0x197265C", Length = "0xB8")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60010AC")]
	private void CheckTextureResource(TextureResource texResource) { }

	[Address(RVA = "0x1978080", Offset = "0x1978080", Length = "0x98")]
	[Token(Token = "0x6001103")]
	internal void Cleanup() { }

	[Address(RVA = "0x1977C70", Offset = "0x1977C70", Length = "0x148")]
	[Token(Token = "0x6001101")]
	internal void Clear(bool onException) { }

	[Address(RVA = "0x1977028", Offset = "0x1977028", Length = "0xF0")]
	[Token(Token = "0x60010F8")]
	internal void ClearResource(InternalRenderGraphContext rgContext, int type, int index) { }

	[Address(RVA = "0x1976EDC", Offset = "0x1976EDC", Length = "0x14C")]
	[Token(Token = "0x60010F9")]
	private void ClearTexture(InternalRenderGraphContext rgContext, TextureResource resource) { }

	[Address(RVA = "0x19766FC", Offset = "0x19766FC", Length = "0xD8")]
	[Token(Token = "0x60010EA")]
	internal BufferHandle CreateBuffer(in BufferDesc desc, int transientPassIndex = -1) { }

	[Address(RVA = "0x1976024", Offset = "0x1976024", Length = "0xDC")]
	[Token(Token = "0x60010E3")]
	internal RendererListHandle CreateGizmoRendererList(ScriptableRenderContext context, in Camera camera, in GizmoSubset gizmoSubset) { }

	[Address(RVA = "0x1976B34", Offset = "0x1976B34", Length = "0x210")]
	[Token(Token = "0x60010F5")]
	internal bool CreatePooledResource(InternalRenderGraphContext rgContext, int type, int index) { }

	[Address(RVA = "0x1976D44", Offset = "0x1976D44", Length = "0xAC")]
	[Token(Token = "0x60010F6")]
	internal bool CreatePooledResource(InternalRenderGraphContext rgContext, in ResourceHandle handle) { }

	[Address(RVA = "0x1975D28", Offset = "0x1975D28", Length = "0x124")]
	[Token(Token = "0x60010E0")]
	internal RendererListHandle CreateRendererList(in RendererListDesc desc) { }

	[Address(RVA = "0x1975E80", Offset = "0x1975E80", Length = "0xD8")]
	[Token(Token = "0x60010E1")]
	internal RendererListHandle CreateRendererList(in RendererListParams desc) { }

	[Address(RVA = "0x1977900", Offset = "0x1977900", Length = "0x370")]
	[Token(Token = "0x6001100")]
	internal void CreateRendererLists(List<RendererListHandle> rendererLists, ScriptableRenderContext context, bool manualDispatch = false) { }

	[Address(RVA = "0x1975F58", Offset = "0x1975F58", Length = "0xCC")]
	[Token(Token = "0x60010E2")]
	internal RendererListHandle CreateShadowRendererList(ScriptableRenderContext context, ref ShadowDrawingSettings shadowDrawinSettings) { }

	[Address(RVA = "0x19750A0", Offset = "0x19750A0", Length = "0x1E4")]
	[Token(Token = "0x60010D2")]
	internal TextureHandle CreateSharedTexture(in TextureDesc desc, bool explicitRelease) { }

	[Address(RVA = "0x19762AC", Offset = "0x19762AC", Length = "0xD0")]
	[Token(Token = "0x60010E6")]
	internal RendererListHandle CreateSkyboxRendererList(ScriptableRenderContext context, in Camera camera) { }

	[Address(RVA = "0x197637C", Offset = "0x197637C", Length = "0x128")]
	[Token(Token = "0x60010E7")]
	internal RendererListHandle CreateSkyboxRendererList(ScriptableRenderContext context, in Camera camera, Matrix4x4 projectionMatrix, Matrix4x4 viewMatrix) { }

	[Address(RVA = "0x19764A4", Offset = "0x19764A4", Length = "0x184")]
	[Token(Token = "0x60010E8")]
	internal RendererListHandle CreateSkyboxRendererList(ScriptableRenderContext context, in Camera camera, Matrix4x4 projectionMatrixL, Matrix4x4 viewMatrixL, Matrix4x4 projectionMatrixR, Matrix4x4 viewMatrixR) { }

	[Address(RVA = "0x1975BD0", Offset = "0x1975BD0", Length = "0xE0")]
	[Token(Token = "0x60010DA")]
	internal TextureHandle CreateTexture(in TextureDesc desc, int transientPassIndex = -1) { }

	[Address(RVA = "0x1976DF0", Offset = "0x1976DF0", Length = "0xEC")]
	[Token(Token = "0x60010F7")]
	private bool CreateTextureCallback(InternalRenderGraphContext rgContext, IRenderGraphResource res) { }

	[Address(RVA = "0x1976100", Offset = "0x1976100", Length = "0xDC")]
	[Token(Token = "0x60010E4")]
	internal RendererListHandle CreateUIOverlayRendererList(ScriptableRenderContext context, in Camera camera, in UISubset uiSubset) { }

	[Address(RVA = "0x19761DC", Offset = "0x19761DC", Length = "0xD0")]
	[Token(Token = "0x60010E5")]
	internal RendererListHandle CreateWireOverlayRendererList(ScriptableRenderContext context, in Camera camera) { }

	[Address(RVA = "0x1973AA8", Offset = "0x1973AA8", Length = "0x88")]
	[Token(Token = "0x60010BA")]
	internal void EndExecute() { }

	[Address(RVA = "0x19781CC", Offset = "0x19781CC", Length = "0x70")]
	[Token(Token = "0x6001104")]
	internal void FlushLogs() { }

	[Address(RVA = "0x19725A8", Offset = "0x19725A8", Length = "0x58")]
	[Token(Token = "0x60010AA")]
	internal static RenderGraphResourceRegistry get_current() { }

	[Address(RVA = "0x1972D3C", Offset = "0x1972D3C", Length = "0x1C")]
	[Token(Token = "0x60010B3")]
	internal GraphicsBuffer GetBuffer(int index) { }

	[Address(RVA = "0x1971F44", Offset = "0x1971F44", Length = "0xA0")]
	[Token(Token = "0x60010B2")]
	internal GraphicsBuffer GetBuffer(in BufferHandle handle) { }

	[Address(RVA = "0x1972C44", Offset = "0x1972C44", Length = "0xF8")]
	[Token(Token = "0x60010ED")]
	private BufferResource GetBufferResource(in ResourceHandle handle) { }

	[Address(RVA = "0x1972D58", Offset = "0x1972D58", Length = "0xCC")]
	[Token(Token = "0x60010EE")]
	private BufferResource GetBufferResource(int index) { }

	[Address(RVA = "0x197694C", Offset = "0x197694C", Length = "0x8")]
	[Token(Token = "0x60010EC")]
	internal int GetBufferResourceCount() { }

	[Address(RVA = "0x19767D4", Offset = "0x19767D4", Length = "0x178")]
	[Token(Token = "0x60010EB")]
	internal BufferDesc GetBufferResourceDesc(in ResourceHandle handle, bool noThrowOnInvalidDesc = false) { }

	[Address(RVA = "0x19759D4", Offset = "0x19759D4", Length = "0xC")]
	[Token(Token = "0x60010D8")]
	internal GraphicsFormat GetFormat(GraphicsFormat color, GraphicsFormat depthStencil) { }

	[Address(RVA = "0x1973FC0", Offset = "0x1973FC0", Length = "0x134")]
	[Token(Token = "0x60010C0")]
	internal ResourceHandle GetLatestVersionHandle(in ResourceHandle res) { }

	[Address(RVA = "0x19741CC", Offset = "0x19741CC", Length = "0x110")]
	[Token(Token = "0x60010C1")]
	internal int GetLatestVersionNumber(in ResourceHandle res) { }

	[Address(RVA = "0x197430C", Offset = "0x197430C", Length = "0x140")]
	[Token(Token = "0x60010C3")]
	internal ResourceHandle GetNewVersionedHandle(in ResourceHandle res) { }

	[Address(RVA = "0x1971BF0", Offset = "0x1971BF0", Length = "0xA0")]
	[Token(Token = "0x60010B4")]
	internal RayTracingAccelerationStructure GetRayTracingAccelerationStructure(in RayTracingAccelerationStructureHandle handle) { }

	[Address(RVA = "0x1972E24", Offset = "0x1972E24", Length = "0xF8")]
	[Token(Token = "0x60010EF")]
	private RayTracingAccelerationStructureResource GetRayTracingAccelerationStructureResource(in ResourceHandle handle) { }

	[Address(RVA = "0x1976954", Offset = "0x1976954", Length = "0x8")]
	[Token(Token = "0x60010F0")]
	internal int GetRayTracingAccelerationStructureResourceCount() { }

	[Address(RVA = "0x1972A50", Offset = "0x1972A50", Length = "0x13C")]
	[Token(Token = "0x60010B0")]
	internal RendererList GetRendererList(in RendererListHandle handle) { }

	[Address(RVA = "0x1974530", Offset = "0x1974530", Length = "0xF0")]
	[Token(Token = "0x60010C5")]
	internal string GetRenderGraphResourceName(in ResourceHandle res) { }

	[Address(RVA = "0x1974620", Offset = "0x1974620", Length = "0x9C")]
	[Token(Token = "0x60010C6")]
	internal string GetRenderGraphResourceName(RenderGraphResourceType type, int index) { }

	[Address(RVA = "0x1974A38", Offset = "0x1974A38", Length = "0xEC")]
	[Token(Token = "0x60010CE")]
	internal int GetRenderGraphResourceTransientIndex(in ResourceHandle res) { }

	[Address(RVA = "0x1975604", Offset = "0x1975604", Length = "0x3D0")]
	[Token(Token = "0x60010D7")]
	internal void GetRenderTargetInfo(in ResourceHandle res, out RenderTargetInfo outInfo) { }

	[Address(RVA = "0x1975CB0", Offset = "0x1975CB0", Length = "0x70")]
	[Token(Token = "0x60010DB")]
	internal int GetResourceCount(RenderGraphResourceType type) { }

	[Address(RVA = "0x197444C", Offset = "0x197444C", Length = "0xE4")]
	[Token(Token = "0x60010C4")]
	internal IRenderGraphResource GetResourceLowLevel(in ResourceHandle res) { }

	[Address(RVA = "0x1972F1C", Offset = "0x1972F1C", Length = "0x38")]
	[Token(Token = "0x60010B5")]
	internal int GetSharedResourceCount(RenderGraphResourceType type) { }

	[Address(RVA = "0x1972714", Offset = "0x1972714", Length = "0x124")]
	[Token(Token = "0x60010AD")]
	internal RTHandle GetTexture(in TextureHandle handle) { }

	[Address(RVA = "0x1972838", Offset = "0x1972838", Length = "0x1C")]
	[Token(Token = "0x60010AE")]
	internal RTHandle GetTexture(int index) { }

	[Address(RVA = "0x1972854", Offset = "0x1972854", Length = "0xC8")]
	[Token(Token = "0x60010DE")]
	internal TextureResource GetTextureResource(int index) { }

	[Address(RVA = "0x1970CF8", Offset = "0x1970CF8", Length = "0xF4")]
	[Token(Token = "0x60010DD")]
	internal TextureResource GetTextureResource(in ResourceHandle handle) { }

	[Address(RVA = "0x1975D20", Offset = "0x1975D20", Length = "0x8")]
	[Token(Token = "0x60010DC")]
	internal int GetTextureResourceCount() { }

	[Address(RVA = "0x1970DEC", Offset = "0x1970DEC", Length = "0x170")]
	[Token(Token = "0x60010DF")]
	internal TextureDesc GetTextureResourceDesc(in ResourceHandle handle, bool noThrowOnInvalidDesc = false) { }

	[Address(RVA = "0x19742DC", Offset = "0x19742DC", Length = "0x30")]
	[Token(Token = "0x60010C2")]
	internal ResourceHandle GetZeroVersionedHandle(in ResourceHandle res) { }

	[Address(RVA = "0x1975390", Offset = "0x1975390", Length = "0x1B8")]
	[Token(Token = "0x60010D5")]
	internal TextureHandle ImportBackbuffer(RenderTargetIdentifier rt, in RenderTargetInfo info, in ImportResourceParams importParams) { }

	[Address(RVA = "0x1976628", Offset = "0x1976628", Length = "0xD4")]
	[Token(Token = "0x60010E9")]
	internal BufferHandle ImportBuffer(GraphicsBuffer graphicsBuffer, bool forceRelease = false) { }

	[Address(RVA = "0x197695C", Offset = "0x197695C", Length = "0xD4")]
	[Token(Token = "0x60010F1")]
	internal RayTracingAccelerationStructureHandle ImportRayTracingAccelerationStructure(in RayTracingAccelerationStructure accelStruct, string name) { }

	[Address(RVA = "0x1974B48", Offset = "0x1974B48", Length = "0x270")]
	[Token(Token = "0x60010D0")]
	internal TextureHandle ImportTexture(in RTHandle rt, in ImportResourceParams importParams, bool isBuiltin = false) { }

	[Address(RVA = "0x1974B24", Offset = "0x1974B24", Length = "0x24")]
	[Token(Token = "0x60010CF")]
	internal TextureHandle ImportTexture(in RTHandle rt, bool isBuiltin = false) { }

	[Address(RVA = "0x1974EDC", Offset = "0x1974EDC", Length = "0x1C4")]
	[Token(Token = "0x60010D1")]
	internal TextureHandle ImportTexture(in RTHandle rt, RenderTargetInfo info, in ImportResourceParams importParams) { }

	[Address(RVA = "0x1973DE0", Offset = "0x1973DE0", Length = "0xF0")]
	[Token(Token = "0x60010BE")]
	internal void IncrementReadCount(in ResourceHandle res) { }

	[Address(RVA = "0x1973CF0", Offset = "0x1973CF0", Length = "0xF0")]
	[Token(Token = "0x60010BD")]
	internal void IncrementWriteCount(in ResourceHandle res) { }

	[Address(RVA = "0x1974794", Offset = "0x1974794", Length = "0xF0")]
	[Token(Token = "0x60010CB")]
	internal bool IsGraphicsResourceCreated(in ResourceHandle res) { }

	[Address(RVA = "0x1974884", Offset = "0x1974884", Length = "0x11C")]
	[Token(Token = "0x60010CC")]
	internal bool IsRendererListCreated(in RendererListHandle res) { }

	[Address(RVA = "0x19746BC", Offset = "0x19746BC", Length = "0x98")]
	[Token(Token = "0x60010C8")]
	internal bool IsRenderGraphResourceForceReleased(RenderGraphResourceType type, int index) { }

	[Address(RVA = "0x19749A0", Offset = "0x19749A0", Length = "0x98")]
	[Token(Token = "0x60010CD")]
	internal bool IsRenderGraphResourceImported(RenderGraphResourceType type, int index) { }

	[Address(RVA = "0x1970C0C", Offset = "0x1970C0C", Length = "0xEC")]
	[Token(Token = "0x60010C7")]
	internal bool IsRenderGraphResourceImported(in ResourceHandle res) { }

	[Address(RVA = "0x1974754", Offset = "0x1974754", Length = "0x40")]
	[Token(Token = "0x60010C9")]
	internal bool IsRenderGraphResourceShared(RenderGraphResourceType type, int index) { }

	[Address(RVA = "0x19740F4", Offset = "0x19740F4", Length = "0x68")]
	[Token(Token = "0x60010CA")]
	internal bool IsRenderGraphResourceShared(in ResourceHandle res) { }

	[Address(RVA = "0x1977DB8", Offset = "0x1977DB8", Length = "0x1B0")]
	[Token(Token = "0x6001105")]
	private void LogResources() { }

	[Address(RVA = "0x1973950", Offset = "0x1973950", Length = "0x158")]
	[Token(Token = "0x60010F4")]
	private void ManageSharedRenderGraphResources() { }

	[Address(RVA = "0x1973ED0", Offset = "0x1973ED0", Length = "0xF0")]
	[Token(Token = "0x60010BF")]
	internal void NewVersion(in ResourceHandle res) { }

	[Address(RVA = "0x1978000", Offset = "0x1978000", Length = "0x68")]
	[Token(Token = "0x6001102")]
	internal void PurgeUnusedGraphicsResources() { }

	[Address(RVA = "0x1975284", Offset = "0x1975284", Length = "0x44")]
	[Token(Token = "0x60010D3")]
	internal void RefreshSharedTextureDesc(in TextureHandle texture, in TextureDesc desc) { }

	[Address(RVA = "0x1977118", Offset = "0x1977118", Length = "0x138")]
	[Token(Token = "0x60010FA")]
	internal void ReleasePooledResource(InternalRenderGraphContext rgContext, int type, int index) { }

	[Address(RVA = "0x1977250", Offset = "0x1977250", Length = "0xAC")]
	[Token(Token = "0x60010FB")]
	internal void ReleasePooledResource(InternalRenderGraphContext rgContext, in ResourceHandle handle) { }

	[Address(RVA = "0x19752C8", Offset = "0x19752C8", Length = "0xC8")]
	[Token(Token = "0x60010D4")]
	internal void ReleaseSharedTexture(in TextureHandle texture) { }

	[Address(RVA = "0x19772FC", Offset = "0x19772FC", Length = "0x14C")]
	[Token(Token = "0x60010FC")]
	private void ReleaseTextureCallback(InternalRenderGraphContext rgContext, IRenderGraphResource res) { }

	[Address(RVA = "0x1972600", Offset = "0x1972600", Length = "0x5C")]
	[Token(Token = "0x60010AB")]
	internal static void set_current(RenderGraphResourceRegistry value) { }

	[Address(RVA = "0x197291C", Offset = "0x197291C", Length = "0x134")]
	[Token(Token = "0x60010AF")]
	internal bool TextureNeedsFallback(in TextureHandle handle) { }

	[Address(RVA = "0x1976A30", Offset = "0x1976A30", Length = "0x9C")]
	[Token(Token = "0x60010F2")]
	internal void UpdateSharedResourceLastFrameIndex(int type, int index) { }

	[Address(RVA = "0x1976ACC", Offset = "0x1976ACC", Length = "0x68")]
	[Token(Token = "0x60010F3")]
	internal void UpdateSharedResourceLastFrameIndex(in ResourceHandle handle) { }

	[Address(RVA = "0x19777F4", Offset = "0x19777F4", Length = "0x10C")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60010FF")]
	private void ValidateBufferDesc(in BufferDesc desc) { }

	[Address(RVA = "0x1975ADC", Offset = "0x1975ADC", Length = "0xF4")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60010D9")]
	internal void ValidateFormat(GraphicsFormat color, GraphicsFormat depthStencil) { }

	[Address(RVA = "0x1977630", Offset = "0x1977630", Length = "0x1C4")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60010FE")]
	private void ValidateRendererListDesc(in RendererListDesc desc) { }

	[Address(RVA = "0x1975548", Offset = "0x1975548", Length = "0xBC")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60010D6")]
	private void ValidateRenderTarget(in ResourceHandle res) { }

	[Address(RVA = "0x1977448", Offset = "0x1977448", Length = "0x1E8")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60010FD")]
	private void ValidateTextureDesc(in TextureDesc desc) { }

}

