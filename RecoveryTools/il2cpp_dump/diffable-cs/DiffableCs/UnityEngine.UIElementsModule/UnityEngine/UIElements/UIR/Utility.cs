namespace UnityEngine.UIElements.UIR;

[NativeHeader("Modules/UIElements/Core/Native/Renderer/UIRendererUtility.h")]
[Token(Token = "0x200050D")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"Unity.UIElements"})]
internal class Utility
{
	[Token(Token = "0x200050F")]
	internal class GPUBuffer : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400109F")]
		private IntPtr buffer; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40010A0")]
		private int elemCount; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40010A1")]
		private int elemStride; //Field offset: 0x0

		[Token(Token = "0x17000977")]
		internal IntPtr BufferPointer
		{
			[Address(RVA = "0xFF1148", Offset = "0xFF1148", Length = "0x8")]
			[Token(Token = "0x6002465")]
			internal get { } //Length: 8
		}

		[Token(Token = "0x17000976")]
		public int ElementStride
		{
			[Address(RVA = "0xFF1140", Offset = "0xFF1140", Length = "0x8")]
			[Token(Token = "0x6002464")]
			 get { } //Length: 8
		}

		[Address(RVA = "0xFF0F34", Offset = "0xFF0F34", Length = "0xBC")]
		[Token(Token = "0x6002461")]
		public GPUBuffer`1(int elementCount, GPUBufferType type) { }

		[Address(RVA = "0xFF0FF0", Offset = "0xFF0FF0", Length = "0x5C")]
		[Token(Token = "0x6002462")]
		public override void Dispose() { }

		[Address(RVA = "0xFF1148", Offset = "0xFF1148", Length = "0x8")]
		[Token(Token = "0x6002465")]
		internal IntPtr get_BufferPointer() { }

		[Address(RVA = "0xFF1140", Offset = "0xFF1140", Length = "0x8")]
		[Token(Token = "0x6002464")]
		public int get_ElementStride() { }

		[Address(RVA = "0xFF104C", Offset = "0xFF104C", Length = "0xF4")]
		[Token(Token = "0x6002463")]
		public void UpdateRanges(NativeSlice<GfxUpdateBufferRange> ranges, int rangesMin, int rangesMax) { }

	}

	[Token(Token = "0x200050E")]
	public enum GPUBufferType
	{
		Vertex = 0,
		Index = 1,
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4001098")]
	private static Action<Boolean> GraphicsResourcesRecreate; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4001099")]
	private static Action EngineUpdate; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400109A")]
	private static Action FlushPendingResources; //Field offset: 0x10
	[Token(Token = "0x400109B")]
	private static ProfilerMarker s_MarkerRaiseEngineUpdate; //Field offset: 0x18

	[Token(Token = "0x14000032")]
	public static event Action EngineUpdate
	{
		[Address(RVA = "0x1BC2BD8", Offset = "0x1BC2BD8", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x600243F")]
		 add { } //Length: 220
		[Address(RVA = "0x1BC2CB4", Offset = "0x1BC2CB4", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x6002440")]
		 remove { } //Length: 220
	}

	[Token(Token = "0x14000033")]
	public static event Action FlushPendingResources
	{
		[Address(RVA = "0x1BC2D90", Offset = "0x1BC2D90", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x6002441")]
		 add { } //Length: 220
		[Address(RVA = "0x1BC2E6C", Offset = "0x1BC2E6C", Length = "0xDC")]
		[CompilerGenerated]
		[Token(Token = "0x6002442")]
		 remove { } //Length: 220
	}

	[Token(Token = "0x14000031")]
	public static event Action<Boolean> GraphicsResourcesRecreate
	{
		[Address(RVA = "0x1BC29F8", Offset = "0x1BC29F8", Length = "0xF0")]
		[CompilerGenerated]
		[Token(Token = "0x600243D")]
		 add { } //Length: 240
		[Address(RVA = "0x1BC2AE8", Offset = "0x1BC2AE8", Length = "0xF0")]
		[CompilerGenerated]
		[Token(Token = "0x600243E")]
		 remove { } //Length: 240
	}

	[Address(RVA = "0x1BC3928", Offset = "0x1BC3928", Length = "0x74")]
	[Token(Token = "0x600245A")]
	private static Utility() { }

	[Address(RVA = "0x1BC2BD8", Offset = "0x1BC2BD8", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x600243F")]
	public static void add_EngineUpdate(Action value) { }

	[Address(RVA = "0x1BC2D90", Offset = "0x1BC2D90", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x6002441")]
	public static void add_FlushPendingResources(Action value) { }

	[Address(RVA = "0x1BC29F8", Offset = "0x1BC29F8", Length = "0xF0")]
	[CompilerGenerated]
	[Token(Token = "0x600243D")]
	public static void add_GraphicsResourcesRecreate(Action<Boolean> value) { }

	[Address(RVA = "0x1BC30D4", Offset = "0x1BC30D4", Length = "0x54")]
	[ThreadSafe]
	[Token(Token = "0x6002446")]
	private static IntPtr AllocateBuffer(int elementCount, int elementStride, bool vertexBuffer) { }

	[Address(RVA = "0x1BC3664", Offset = "0x1BC3664", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6002452")]
	public static bool CPUFencePassed(uint fence) { }

	[Address(RVA = "0x1BC3510", Offset = "0x1BC3510", Length = "0x84")]
	[ThreadSafe]
	[Token(Token = "0x600244E")]
	public static IntPtr CreateStencilState(StencilState stencilState) { }

	[Address(RVA = "0x1BC3594", Offset = "0x1BC3594", Length = "0x3C")]
	[Token(Token = "0x600245E")]
	private static IntPtr CreateStencilState_Injected(in StencilState stencilState) { }

	[Address(RVA = "0x1BC34E8", Offset = "0x1BC34E8", Length = "0x28")]
	[ThreadSafe]
	[Token(Token = "0x600244D")]
	public static void DisableScissor() { }

	[Address(RVA = "0x1BC3300", Offset = "0x1BC3300", Length = "0x74")]
	[ThreadSafe]
	[Token(Token = "0x600244A")]
	public static void DrawRanges(IntPtr ib, IntPtr* vertexStreams, int streamCount, IntPtr ranges, int rangeCount, IntPtr vertexDecl) { }

	[Address(RVA = "0x1BC3128", Offset = "0x1BC3128", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6002447")]
	private static void FreeBuffer(IntPtr buffer) { }

	[Address(RVA = "0x1BC3704", Offset = "0x1BC3704", Length = "0x84")]
	[ThreadSafe]
	[Token(Token = "0x6002455")]
	public static RectInt GetActiveViewport() { }

	[Address(RVA = "0x1BC3788", Offset = "0x1BC3788", Length = "0x3C")]
	[Token(Token = "0x600245F")]
	private static void GetActiveViewport_Injected(out RectInt ret) { }

	[Address(RVA = "0x1BC3850", Offset = "0x1BC3850", Length = "0x9C")]
	[ThreadSafe]
	[Token(Token = "0x6002459")]
	public static Matrix4x4 GetUnityProjectionMatrix() { }

	[Address(RVA = "0x1BC38EC", Offset = "0x1BC38EC", Length = "0x3C")]
	[Token(Token = "0x6002460")]
	private static void GetUnityProjectionMatrix_Injected(out Matrix4x4 ret) { }

	[Address(RVA = "0x1BC31D0", Offset = "0x1BC31D0", Length = "0xF4")]
	[ThreadSafe]
	[Token(Token = "0x6002449")]
	public static IntPtr GetVertexDeclaration(VertexAttributeDescriptor[] vertexAttributes) { }

	[Address(RVA = "0x1BC32C4", Offset = "0x1BC32C4", Length = "0x3C")]
	[Token(Token = "0x600245B")]
	private static IntPtr GetVertexDeclaration_Injected(ref ManagedSpanWrapper vertexAttributes) { }

	[Address(RVA = "0x1BC3614", Offset = "0x1BC3614", Length = "0x28")]
	[ThreadSafe]
	[Token(Token = "0x6002450")]
	public static bool HasMappedBufferRange() { }

	[Address(RVA = "0x1BC363C", Offset = "0x1BC363C", Length = "0x28")]
	[ThreadSafe]
	[Token(Token = "0x6002451")]
	public static uint InsertCPUFence() { }

	[Address(RVA = "0x1BC3814", Offset = "0x1BC3814", Length = "0x3C")]
	[Token(Token = "0x6002458")]
	public static void NotifyOfUIREvents(bool subscribe) { }

	[Address(RVA = "0x1BC37C4", Offset = "0x1BC37C4", Length = "0x28")]
	[ThreadSafe]
	[Token(Token = "0x6002456")]
	public static void ProfileDrawChainBegin() { }

	[Address(RVA = "0x1BC37EC", Offset = "0x1BC37EC", Length = "0x28")]
	[ThreadSafe]
	[Token(Token = "0x6002457")]
	public static void ProfileDrawChainEnd() { }

	[Address(RVA = "0x1BC2FCC", Offset = "0x1BC2FCC", Length = "0x94")]
	[RequiredByNativeCode]
	[Token(Token = "0x6002444")]
	internal static void RaiseEngineUpdate() { }

	[Address(RVA = "0x1BC3060", Offset = "0x1BC3060", Length = "0x74")]
	[RequiredByNativeCode]
	[Token(Token = "0x6002445")]
	internal static void RaiseFlushPendingResources() { }

	[Address(RVA = "0x1BC2F48", Offset = "0x1BC2F48", Length = "0x84")]
	[RequiredByNativeCode]
	[Token(Token = "0x6002443")]
	internal static void RaiseGraphicsResourcesRecreate(bool recreate) { }

	[Address(RVA = "0x1BC2CB4", Offset = "0x1BC2CB4", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x6002440")]
	public static void remove_EngineUpdate(Action value) { }

	[Address(RVA = "0x1BC2E6C", Offset = "0x1BC2E6C", Length = "0xDC")]
	[CompilerGenerated]
	[Token(Token = "0x6002442")]
	public static void remove_FlushPendingResources(Action value) { }

	[Address(RVA = "0x1BC2AE8", Offset = "0x1BC2AE8", Length = "0xF0")]
	[CompilerGenerated]
	[Token(Token = "0x600243E")]
	public static void remove_GraphicsResourcesRecreate(Action<Boolean> value) { }

	[Address(RVA = "0x1BC3374", Offset = "0x1BC3374", Length = "0x7C")]
	[ThreadSafe]
	[Token(Token = "0x600244B")]
	public static void SetPropertyBlock(MaterialPropertyBlock props) { }

	[Address(RVA = "0x1BC33F0", Offset = "0x1BC33F0", Length = "0x3C")]
	[Token(Token = "0x600245C")]
	private static void SetPropertyBlock_Injected(IntPtr props) { }

	[Address(RVA = "0x1BC342C", Offset = "0x1BC342C", Length = "0x80")]
	[ThreadSafe]
	[Token(Token = "0x600244C")]
	public static void SetScissorRect(RectInt scissorRect) { }

	[Address(RVA = "0x1BC34AC", Offset = "0x1BC34AC", Length = "0x3C")]
	[Token(Token = "0x600245D")]
	private static void SetScissorRect_Injected(in RectInt scissorRect) { }

	[Address(RVA = "0x1BC35D0", Offset = "0x1BC35D0", Length = "0x44")]
	[ThreadSafe]
	[Token(Token = "0x600244F")]
	public static void SetStencilState(IntPtr stencilState, int stencilRef) { }

	[Address(RVA = "0x1BC36DC", Offset = "0x1BC36DC", Length = "0x28")]
	[ThreadSafe]
	[Token(Token = "0x6002454")]
	public static void SyncRenderThread() { }

	[Address(RVA = "0x1BC3164", Offset = "0x1BC3164", Length = "0x6C")]
	[ThreadSafe]
	[Token(Token = "0x6002448")]
	private static void UpdateBufferRanges(IntPtr buffer, IntPtr ranges, int rangeCount, int writeRangeStart, int writeRangeEnd) { }

	[Address(RVA = "0x1BC36A0", Offset = "0x1BC36A0", Length = "0x3C")]
	[ThreadSafe]
	[Token(Token = "0x6002453")]
	public static void WaitForCPUFencePassed(uint fence) { }

}

