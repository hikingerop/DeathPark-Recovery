namespace UnityEngine.UIElements;

[Token(Token = "0x20002B0")]
public class Painter2D : IDisposable
{
	[Token(Token = "0x20002B2")]
	private struct Painter2DJob : IJobParallelFor
	{
		[FieldOffset(Offset = "0x0")]
		[NativeDisableUnsafePtrRestriction]
		[Token(Token = "0x4000AE5")]
		public IntPtr painterHandle; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[ReadOnly]
		[Token(Token = "0x4000AE6")]
		public TempMeshAllocator allocator; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[ReadOnly]
		[Token(Token = "0x4000AE7")]
		public NativeSlice<Painter2DJobData> jobParameters; //Field offset: 0x10

		[Address(RVA = "0x1CC5C24", Offset = "0x1CC5C24", Length = "0x2C4")]
		[Token(Token = "0x60012C7")]
		public override void Execute(int i) { }

	}

	[Token(Token = "0x20002B1")]
	private struct Painter2DJobData
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AE3")]
		public UnsafeMeshGenerationNode node; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AE4")]
		public int snapshotIndex; //Field offset: 0x8

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000ADF")]
	private static bool <isPainterActive>k__BackingField; //Field offset: 0x0
	[Token(Token = "0x4000AE0")]
	private static readonly ProfilerMarker s_StrokeMarker; //Field offset: 0x8
	[Token(Token = "0x4000AE1")]
	private static readonly ProfilerMarker s_FillMarker; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AD9")]
	private MeshGenerationContext m_Ctx; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000ADA")]
	internal DetachedAllocator m_DetachedAllocator; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000ADB")]
	internal SafeHandleAccess m_Handle; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000ADC")]
	private List<Painter2DJobData> m_JobSnapshots; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000ADD")]
	private NativeArray<Painter2DJobData> m_JobParameters; //Field offset: 0x30
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000ADE")]
	private bool m_Disposed; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000AE2")]
	private MeshGenerationCallback m_OnMeshGenerationDelegate; //Field offset: 0x48

	[Token(Token = "0x17000393")]
	internal static bool isPainterActive
	{
		[Address(RVA = "0x1CC58A0", Offset = "0x1CC58A0", Length = "0x60")]
		[CompilerGenerated]
		[Token(Token = "0x60012C3")]
		internal set { } //Length: 96
	}

	[Address(RVA = "0x1CC5B6C", Offset = "0x1CC5B6C", Length = "0xB8")]
	[Token(Token = "0x60012C6")]
	private static Painter2D() { }

	[Address(RVA = "0x1CC44AC", Offset = "0x1CC44AC", Length = "0x100")]
	[Token(Token = "0x60012BE")]
	internal Painter2D(MeshGenerationContext ctx) { }

	[Address(RVA = "0x1CC56D8", Offset = "0x1CC56D8", Length = "0x13C")]
	[Token(Token = "0x60012BF")]
	public Painter2D() { }

	[Address(RVA = "0x1CC4BAC", Offset = "0x1CC4BAC", Length = "0x64")]
	[Token(Token = "0x60012C1")]
	public override void Dispose() { }

	[Address(RVA = "0x1CC5814", Offset = "0x1CC5814", Length = "0x8C")]
	[Token(Token = "0x60012C2")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x1CC5B54", Offset = "0x1CC5B54", Length = "0x18")]
	[Token(Token = "0x60012C5")]
	private void OnMeshGeneration(MeshGenerationContext ctx, object data) { }

	[Address(RVA = "0x1CC4A68", Offset = "0x1CC4A68", Length = "0x18")]
	[Token(Token = "0x60012C0")]
	internal void Reset() { }

	[Address(RVA = "0x1CC5900", Offset = "0x1CC5900", Length = "0x254")]
	[Token(Token = "0x60012C4")]
	internal void ScheduleJobs(MeshGenerationContext mgc) { }

	[Address(RVA = "0x1CC58A0", Offset = "0x1CC58A0", Length = "0x60")]
	[CompilerGenerated]
	[Token(Token = "0x60012C3")]
	internal static void set_isPainterActive(bool value) { }

}

