namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200056E")]
internal class UIRenderDevice : IDisposable
{
	[CompilerGenerated]
	[Token(Token = "0x2000574")]
	private sealed class <>c
	{
		[Token(Token = "0x400136D")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400136E")]
		public static Func<MeshHandle> <>9__58_0; //Field offset: 0x8
		[Token(Token = "0x400136F")]
		public static Action<MeshHandle> <>9__58_1; //Field offset: 0x10

		[Address(RVA = "0x1BEB1C8", Offset = "0x1BEB1C8", Length = "0x5C")]
		[Token(Token = "0x60026B7")]
		private static <>c() { }

		[Address(RVA = "0x1BEB224", Offset = "0x1BEB224", Length = "0x8")]
		[Token(Token = "0x60026B8")]
		public <>c() { }

		[Address(RVA = "0x1BEB22C", Offset = "0x1BEB22C", Length = "0x54")]
		[Token(Token = "0x60026B9")]
		internal MeshHandle <.ctor>b__58_0() { }

		[Address(RVA = "0x1BEB280", Offset = "0x1BEB280", Length = "0x4")]
		[Token(Token = "0x60026BA")]
		internal void <.ctor>b__58_1(MeshHandle mh) { }

	}

	[Token(Token = "0x2000570")]
	private struct AllocToFree
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001353")]
		public Alloc alloc; //Field offset: 0x0
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001354")]
		public Page page; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001355")]
		public bool vertices; //Field offset: 0x20

	}

	[Token(Token = "0x200056F")]
	public struct AllocToUpdate
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400134C")]
		public uint id; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400134D")]
		public uint allocTime; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400134E")]
		public MeshHandle meshHandle; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400134F")]
		public Alloc permAllocVerts; //Field offset: 0x10
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001350")]
		public Alloc permAllocIndices; //Field offset: 0x28
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4001351")]
		public Page permPage; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4001352")]
		public bool copyBackIndices; //Field offset: 0x48

	}

	[Token(Token = "0x2000571")]
	private struct DeviceToFree
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001356")]
		public uint handle; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001357")]
		public Page page; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001358")]
		public List<CommandList>[] commandLists; //Field offset: 0x10

		[Address(RVA = "0x1BEAF1C", Offset = "0x1BEAF1C", Length = "0x240")]
		[Token(Token = "0x60026B6")]
		public void Dispose() { }

	}

	[Token(Token = "0x2000573")]
	public struct DrawStatistics
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001362")]
		public int currentFrameIndex; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4001363")]
		public uint totalIndices; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001364")]
		public uint commandCount; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001365")]
		public uint skippedCommandCount; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001366")]
		public uint drawCommandCount; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001367")]
		public uint disableCommandCount; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001368")]
		public uint materialSetCount; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001369")]
		public uint drawRangeCount; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400136A")]
		public uint drawRangeCallCount; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400136B")]
		public uint immediateDraws; //Field offset: 0x24
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400136C")]
		public uint stencilRefChanges; //Field offset: 0x28

	}

	[Token(Token = "0x2000572")]
	private struct EvaluationState
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001359")]
		public CommandList activeCommandList; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400135A")]
		public MaterialPropertyBlock constantProps; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400135B")]
		public MaterialPropertyBlock batchProps; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400135C")]
		public Material defaultMat; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400135D")]
		public State curState; //Field offset: 0x20
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400135E")]
		public Page curPage; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400135F")]
		public bool mustApplyMaterial; //Field offset: 0x40
		[FieldOffset(Offset = "0x41")]
		[Token(Token = "0x4001360")]
		public bool mustApplyBatchProps; //Field offset: 0x41
		[FieldOffset(Offset = "0x42")]
		[Token(Token = "0x4001361")]
		public bool mustApplyStencil; //Field offset: 0x42

	}

	[Token(Token = "0x400133C")]
	private static LinkedList<DeviceToFree> m_DeviceFreeQueue; //Field offset: 0x0
	[Token(Token = "0x400133D")]
	private static int m_ActiveDeviceCount; //Field offset: 0x8
	[Token(Token = "0x400133E")]
	private static bool m_SubscribedToNotifications; //Field offset: 0xC
	[Token(Token = "0x400133F")]
	private static bool m_SynchronousFree; //Field offset: 0xD
	[Token(Token = "0x4001340")]
	private static readonly int s_GradientSettingsTexID; //Field offset: 0x10
	[Token(Token = "0x4001341")]
	private static readonly int s_ShaderInfoTexID; //Field offset: 0x14
	[Token(Token = "0x4001342")]
	private static ProfilerMarker s_MarkerAllocate; //Field offset: 0x18
	[Token(Token = "0x4001343")]
	private static ProfilerMarker s_MarkerFree; //Field offset: 0x20
	[Token(Token = "0x4001344")]
	private static ProfilerMarker s_MarkerAdvanceFrame; //Field offset: 0x28
	[Token(Token = "0x4001345")]
	private static ProfilerMarker s_MarkerFence; //Field offset: 0x30
	[Token(Token = "0x4001346")]
	private static ProfilerMarker s_MarkerBeforeDraw; //Field offset: 0x38
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001329")]
	private readonly bool m_MockDevice; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400132A")]
	private IntPtr m_DefaultStencilState; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400132B")]
	private IntPtr m_VertexDecl; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400132C")]
	private Page m_FirstPage; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400132D")]
	private uint m_NextPageVertexCount; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400132E")]
	private uint m_LargeMeshVertexCount; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400132F")]
	private float m_IndexToVertexCountRatio; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001330")]
	private List<List`1<AllocToFree>> m_DeferredFrees; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001331")]
	private List<List`1<AllocToUpdate>> m_Updates; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001332")]
	private List<CommandList>[] m_CommandLists; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001333")]
	private UInt32[] m_Fences; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4001334")]
	private MaterialPropertyBlock m_ConstantProps; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4001335")]
	private MaterialPropertyBlock m_BatchProps; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4001336")]
	private uint m_FrameIndex; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4001337")]
	private uint m_NextUpdateID; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4001338")]
	private DrawStatistics m_DrawStats; //Field offset: 0x78
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4001339")]
	private readonly LinkedPool<MeshHandle> m_MeshHandles; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x400133A")]
	private readonly DrawParams m_DrawParams; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x400133B")]
	private readonly TextureSlotManager m_TextureSlotManager; //Field offset: 0xB8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4001347")]
	private bool <breakBatches>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xC1")]
	[Token(Token = "0x4001348")]
	private bool <isFlat>k__BackingField; //Field offset: 0xC1
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xC2")]
	[Token(Token = "0x4001349")]
	private bool <drawsInCameras>k__BackingField; //Field offset: 0xC2
	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x400134A")]
	internal int currentFrameCommandListCount; //Field offset: 0xC4
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x400134B")]
	private bool <disposed>k__BackingField; //Field offset: 0xC8

	[Token(Token = "0x170009C0")]
	internal bool breakBatches
	{
		[Address(RVA = "0x1BE6668", Offset = "0x1BE6668", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002688")]
		internal get { } //Length: 8
		[Address(RVA = "0x1BE6670", Offset = "0x1BE6670", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002689")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170009C4")]
	internal List<CommandList>[] commandLists
	{
		[Address(RVA = "0x1BE66A0", Offset = "0x1BE66A0", Length = "0x8")]
		[Token(Token = "0x600268F")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170009C5")]
	internal List<CommandList> currentFrameCommandLists
	{
		[Address(RVA = "0x1BE66A8", Offset = "0x1BE66A8", Length = "0x40")]
		[Token(Token = "0x6002690")]
		internal get { } //Length: 64
	}

	[Token(Token = "0x170009C7")]
	protected private bool disposed
	{
		[Address(RVA = "0x1BE7420", Offset = "0x1BE7420", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002697")]
		 get { } //Length: 8
		[Address(RVA = "0x1BE7428", Offset = "0x1BE7428", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002698")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170009C2")]
	internal bool drawsInCameras
	{
		[Address(RVA = "0x1BE6688", Offset = "0x1BE6688", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600268C")]
		internal get { } //Length: 8
		[Address(RVA = "0x1BE6690", Offset = "0x1BE6690", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600268D")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170009C3")]
	internal uint frameIndex
	{
		[Address(RVA = "0x1BE6698", Offset = "0x1BE6698", Length = "0x8")]
		[Token(Token = "0x600268E")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170009C6")]
	private bool fullyCreated
	{
		[Address(RVA = "0x1BE7410", Offset = "0x1BE7410", Length = "0x10")]
		[Token(Token = "0x6002696")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170009C1")]
	internal bool isFlat
	{
		[Address(RVA = "0x1BE6678", Offset = "0x1BE6678", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600268A")]
		internal get { } //Length: 8
		[Address(RVA = "0x1BE6680", Offset = "0x1BE6680", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600268B")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170009BF")]
	internal static uint maxVerticesPerPage
	{
		[Address(RVA = "0x1BE1E6C", Offset = "0x1BE1E6C", Length = "0x8")]
		[Token(Token = "0x6002687")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1BE66E8", Offset = "0x1BE66E8", Length = "0x2E8")]
	[Token(Token = "0x6002691")]
	private static UIRenderDevice() { }

	[Address(RVA = "0x1BE69D0", Offset = "0x1BE69D0", Length = "0x8")]
	[Token(Token = "0x6002692")]
	public UIRenderDevice(uint initialVertexCapacity = 0, uint initialIndexCapacity = 0) { }

	[Address(RVA = "0x1BE69D8", Offset = "0x1BE69D8", Length = "0x4FC")]
	[Token(Token = "0x6002693")]
	protected UIRenderDevice(uint initialVertexCapacity, uint initialIndexCapacity, bool mockDevice) { }

	[Address(RVA = "0x1BE8844", Offset = "0x1BE8844", Length = "0x88")]
	[Token(Token = "0x600269F")]
	internal List<AllocToUpdate> ActiveUpdatesForMeshHandle(MeshHandle mesh) { }

	[Address(RVA = "0x1BE8A7C", Offset = "0x1BE8A7C", Length = "0xB38")]
	[Token(Token = "0x60026AD")]
	public void AdvanceFrame() { }

	[Address(RVA = "0x1BE79B0", Offset = "0x1BE79B0", Length = "0x694")]
	[Token(Token = "0x60026A1")]
	private void Allocate(MeshHandle meshHandle, uint vertexCount, uint indexCount, out NativeSlice<Vertex>& vertexData, out NativeSlice<UInt16>& indexData, bool shortLived) { }

	[Address(RVA = "0x1BE78F0", Offset = "0x1BE78F0", Length = "0xC0")]
	[Token(Token = "0x600269B")]
	public MeshHandle Allocate(uint vertexCount, uint indexCount, out NativeSlice<Vertex>& vertexData, out NativeSlice<UInt16>& indexData, out ushort indexOffset) { }

	[Address(RVA = "0x1BE9814", Offset = "0x1BE9814", Length = "0x1AC")]
	[Token(Token = "0x60026A7")]
	private void ApplyBatchState(ref EvaluationState st) { }

	[Address(RVA = "0x1BE9678", Offset = "0x1BE9678", Length = "0x19C")]
	[Token(Token = "0x60026A6")]
	private void ApplyDrawCommandState(RenderChainCommand cmd, int textureSlot, Material newMat, bool newMatDiffers, ref EvaluationState st) { }

	[Address(RVA = "0x1BE7170", Offset = "0x1BE7170", Length = "0x2A0")]
	[Token(Token = "0x6002695")]
	private void CompleteCreation() { }

	[Address(RVA = "0x1BE749C", Offset = "0x1BE749C", Length = "0x160")]
	[Token(Token = "0x600269A")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1BE7430", Offset = "0x1BE7430", Length = "0x6C")]
	[Token(Token = "0x6002699")]
	public override void Dispose() { }

	[Address(RVA = "0x1BEA818", Offset = "0x1BEA818", Length = "0x1F0")]
	[Token(Token = "0x60026AB")]
	private void DrawRanges(GPUBuffer<UInt16> ib, GPUBuffer<Vertex> vb, NativeSlice<DrawBufferRange> ranges, CommandList commandList) { }

	[Address(RVA = "0x1BE99C0", Offset = "0x1BE99C0", Length = "0xC18")]
	[Token(Token = "0x60026A8")]
	public void EvaluateChain(RenderChainCommand head, Material initialMat, Material defaultMat, Texture gradientSettings, Texture shaderInfo, float pixelsPerPoint, ref Exception immediateException) { }

	[Address(RVA = "0x1BEAC48", Offset = "0x1BEAC48", Length = "0x78")]
	[Token(Token = "0x60026B1")]
	internal static void FlushAllPendingDeviceDisposes() { }

	[Address(RVA = "0x1BDFE28", Offset = "0x1BDFE28", Length = "0x448")]
	[Token(Token = "0x60026A3")]
	public void Free(MeshHandle mesh) { }

	[Address(RVA = "0x1BEACC0", Offset = "0x1BEACC0", Length = "0x18")]
	[Token(Token = "0x60026B2")]
	internal DrawStatistics GatherDrawStatistics() { }

	[Address(RVA = "0x1BE6668", Offset = "0x1BE6668", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002688")]
	internal bool get_breakBatches() { }

	[Address(RVA = "0x1BE66A0", Offset = "0x1BE66A0", Length = "0x8")]
	[Token(Token = "0x600268F")]
	internal List<CommandList>[] get_commandLists() { }

	[Address(RVA = "0x1BE66A8", Offset = "0x1BE66A8", Length = "0x40")]
	[Token(Token = "0x6002690")]
	internal List<CommandList> get_currentFrameCommandLists() { }

	[Address(RVA = "0x1BE7420", Offset = "0x1BE7420", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002697")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1BE6688", Offset = "0x1BE6688", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600268C")]
	internal bool get_drawsInCameras() { }

	[Address(RVA = "0x1BE6698", Offset = "0x1BE6698", Length = "0x8")]
	[Token(Token = "0x600268E")]
	internal uint get_frameIndex() { }

	[Address(RVA = "0x1BE7410", Offset = "0x1BE7410", Length = "0x10")]
	[Token(Token = "0x6002696")]
	private bool get_fullyCreated() { }

	[Address(RVA = "0x1BE6678", Offset = "0x1BE6678", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600268A")]
	internal bool get_isFlat() { }

	[Address(RVA = "0x1BE1E6C", Offset = "0x1BE1E6C", Length = "0x8")]
	[Token(Token = "0x6002687")]
	internal static uint get_maxVerticesPerPage() { }

	[Address(RVA = "0x1BE6ED4", Offset = "0x1BE6ED4", Length = "0x29C")]
	[Token(Token = "0x6002694")]
	private void InitVertexDeclaration() { }

	[Address(RVA = "0x1BEA5D8", Offset = "0x1BEA5D8", Length = "0x240")]
	[Token(Token = "0x60026AA")]
	private void KickRanges(DrawBufferRange* ranges, ref int rangesReady, ref int rangesStart, int rangesCount, Page curPage, CommandList commandList) { }

	[Address(RVA = "0x1BEACD8", Offset = "0x1BEACD8", Length = "0x4C")]
	[Token(Token = "0x60026B4")]
	private static void OnEngineUpdateGlobal() { }

	[Address(RVA = "0x1BEAD24", Offset = "0x1BEAD24", Length = "0x1F8")]
	[Token(Token = "0x60026B5")]
	private static void OnFlushPendingResources() { }

	[Address(RVA = "0x1BE89C8", Offset = "0x1BE89C8", Length = "0xB4")]
	[Token(Token = "0x60026A4")]
	public void OnFrameRenderingBegin() { }

	[Address(RVA = "0x1BEAB88", Offset = "0x1BEAB88", Length = "0x60")]
	[Token(Token = "0x60026AF")]
	internal static void PrepareForGfxDeviceRecreate() { }

	[Address(RVA = "0x1BE75FC", Offset = "0x1BE75FC", Length = "0x2F4")]
	[Token(Token = "0x60026B3")]
	public static void ProcessDeviceFreeQueue() { }

	[Address(RVA = "0x1BEAA90", Offset = "0x1BEAA90", Length = "0xF8")]
	[Token(Token = "0x60026AE")]
	private void PruneUnusedPages() { }

	[Address(RVA = "0xF5C550", Offset = "0xF5C550", Length = "0x6C")]
	[Token(Token = "0x60026A5")]
	internal static NativeSlice<T> PtrToSlice(Void* p, int count) { }

	[Address(RVA = "0x1BE6670", Offset = "0x1BE6670", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002689")]
	internal void set_breakBatches(bool value) { }

	[Address(RVA = "0x1BE7428", Offset = "0x1BE7428", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002698")]
	private void set_disposed(bool value) { }

	[Address(RVA = "0x1BE6690", Offset = "0x1BE6690", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600268D")]
	internal void set_drawsInCameras(bool value) { }

	[Address(RVA = "0x1BE6680", Offset = "0x1BE6680", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600268B")]
	internal void set_isFlat(bool value) { }

	[Address(RVA = "0x1BE88CC", Offset = "0x1BE88CC", Length = "0xFC")]
	[Token(Token = "0x60026A0")]
	private bool TryAllocFromPage(Page page, uint vertexCount, uint indexCount, ref Alloc va, ref Alloc ia, bool shortLived) { }

	[Address(RVA = "0x1BDCE8C", Offset = "0x1BDCE8C", Length = "0x1D8")]
	[Token(Token = "0x600269C")]
	public void Update(MeshHandle mesh, uint vertexCount, out NativeSlice<Vertex>& vertexData) { }

	[Address(RVA = "0x1BE8570", Offset = "0x1BE8570", Length = "0x1AC")]
	[Token(Token = "0x600269D")]
	public void Update(MeshHandle mesh, uint vertexCount, uint indexCount, out NativeSlice<Vertex>& vertexData, out NativeSlice<UInt16>& indexData, out ushort indexOffset) { }

	[Address(RVA = "0x1BE8044", Offset = "0x1BE8044", Length = "0x52C")]
	[Token(Token = "0x60026A2")]
	private void UpdateAfterGPUUsedData(MeshHandle mesh, uint vertexCount, uint indexCount, out NativeSlice<Vertex>& vertexData, out NativeSlice<UInt16>& indexData, out ushort indexOffset, out AllocToUpdate allocToUpdate, bool copyBackIndices) { }

	[Address(RVA = "0x1BE871C", Offset = "0x1BE871C", Length = "0x128")]
	[Token(Token = "0x600269E")]
	private void UpdateCopyBackIndices(MeshHandle mesh, bool copyBackIndices) { }

	[Address(RVA = "0x1BE95B4", Offset = "0x1BE95B4", Length = "0xC4")]
	[Token(Token = "0x60026A9")]
	private void UpdateFenceValue() { }

	[Address(RVA = "0x1BEAA08", Offset = "0x1BEAA08", Length = "0x88")]
	[Token(Token = "0x60026AC")]
	private void WaitOnCpuFence(uint fence) { }

	[Address(RVA = "0x1BEABE8", Offset = "0x1BEABE8", Length = "0x60")]
	[Token(Token = "0x60026B0")]
	internal static void WrapUpGfxDeviceRecreate() { }

}

