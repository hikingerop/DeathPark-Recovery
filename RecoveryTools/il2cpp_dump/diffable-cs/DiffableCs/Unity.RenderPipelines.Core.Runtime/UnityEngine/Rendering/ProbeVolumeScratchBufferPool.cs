namespace UnityEngine.Rendering;

[Token(Token = "0x2000138")]
internal class ProbeVolumeScratchBufferPool
{
	[CompilerGenerated]
	[Token(Token = "0x200013A")]
	private sealed class <>c
	{
		[Token(Token = "0x40005E7")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40005E8")]
		public static Predicate<ScratchBufferPool> <>9__26_0; //Field offset: 0x8
		[Token(Token = "0x40005E9")]
		public static Predicate<ScratchBufferPool> <>9__27_0; //Field offset: 0x10

		[Address(RVA = "0x1924D64", Offset = "0x1924D64", Length = "0x5C")]
		[Token(Token = "0x6000A0B")]
		private static <>c() { }

		[Address(RVA = "0x1924DC0", Offset = "0x1924DC0", Length = "0x8")]
		[Token(Token = "0x6000A0C")]
		public <>c() { }

		[Address(RVA = "0x1924DC8", Offset = "0x1924DC8", Length = "0x60")]
		[Token(Token = "0x6000A0D")]
		internal bool <AllocateScratchBuffer>b__26_0(ScratchBufferPool o) { }

		[Address(RVA = "0x1924E28", Offset = "0x1924E28", Length = "0x60")]
		[Token(Token = "0x6000A0E")]
		internal bool <ReleaseScratchBuffer>b__27_0(ScratchBufferPool o) { }

	}

	[DebuggerDisplay("ChunkCount = {chunkCount} ElementCount = {pool.Count}")]
	[Token(Token = "0x2000139")]
	private class ScratchBufferPool : IComparable<ScratchBufferPool>
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005E5")]
		public int chunkCount; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005E6")]
		public Stack<CellStreamingScratchBuffer> pool; //Field offset: 0x18

		[Address(RVA = "0x1924818", Offset = "0x1924818", Length = "0x90")]
		[Token(Token = "0x6000A08")]
		public ScratchBufferPool(int chunkCount) { }

		[Address(RVA = "0x1924CBC", Offset = "0x1924CBC", Length = "0x84")]
		[Token(Token = "0x6000A09")]
		private ScratchBufferPool() { }

		[Address(RVA = "0x1924D40", Offset = "0x1924D40", Length = "0x24")]
		[Token(Token = "0x6000A0A")]
		public override int CompareTo(ScratchBufferPool other) { }

	}

	[Token(Token = "0x40005E4")]
	private static int s_ChunkCount; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005D7")]
	private int <chunkSize>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40005D8")]
	private int <maxChunkCount>k__BackingField; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005D9")]
	private int m_L0Size; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40005DA")]
	private int m_L1Size; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005DB")]
	private int m_ValiditySize; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40005DC")]
	private int m_ValidityLayerCount; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005DD")]
	private int m_L2Size; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40005DE")]
	private int m_ProbeOcclusionSize; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005DF")]
	private int m_SkyOcclusionSize; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40005E0")]
	private int m_SkyShadingDirectionSize; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005E1")]
	private int m_CurrentlyAllocatedChunkCount; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40005E2")]
	private List<ScratchBufferPool> m_Pools; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40005E3")]
	private Dictionary<Int32, CellStreamingScratchBufferLayout> m_Layouts; //Field offset: 0x48

	[Token(Token = "0x1700012B")]
	public int allocatedMemory
	{
		[Address(RVA = "0x19240B8", Offset = "0x19240B8", Length = "0x10")]
		[Token(Token = "0x6000A01")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000129")]
	public private int chunkSize
	{
		[Address(RVA = "0x1924098", Offset = "0x1924098", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009FD")]
		 get { } //Length: 8
		[Address(RVA = "0x19240A0", Offset = "0x19240A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009FE")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700012A")]
	public private int maxChunkCount
	{
		[Address(RVA = "0x19240A8", Offset = "0x19240A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009FF")]
		 get { } //Length: 8
		[Address(RVA = "0x19240B0", Offset = "0x19240B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000A00")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x19240C8", Offset = "0x19240C8", Length = "0x14C")]
	[Token(Token = "0x6000A02")]
	public ProbeVolumeScratchBufferPool(ProbeVolumeBakingSet bakingSet, ProbeVolumeSHBands shBands) { }

	[Address(RVA = "0x19244E8", Offset = "0x19244E8", Length = "0x330")]
	[Token(Token = "0x6000A05")]
	public bool AllocateScratchBuffer(int chunkCount, out CellStreamingScratchBuffer scratchBuffer, out CellStreamingScratchBufferLayout layout, bool allocateGraphicsBuffers) { }

	[Address(RVA = "0x1924A38", Offset = "0x1924A38", Length = "0x284")]
	[Token(Token = "0x6000A07")]
	public void Cleanup() { }

	[Address(RVA = "0x1924468", Offset = "0x1924468", Length = "0x80")]
	[Token(Token = "0x6000A04")]
	private CellStreamingScratchBuffer CreateScratchBuffer(int chunkCount, bool allocateGraphicsBuffers) { }

	[Address(RVA = "0x19240B8", Offset = "0x19240B8", Length = "0x10")]
	[Token(Token = "0x6000A01")]
	public int get_allocatedMemory() { }

	[Address(RVA = "0x1924098", Offset = "0x1924098", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009FD")]
	public int get_chunkSize() { }

	[Address(RVA = "0x19240A8", Offset = "0x19240A8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009FF")]
	public int get_maxChunkCount() { }

	[Address(RVA = "0x1924214", Offset = "0x1924214", Length = "0x254")]
	[Token(Token = "0x6000A03")]
	private CellStreamingScratchBufferLayout GetOrCreateScratchBufferLayout(int chunkCount) { }

	[Address(RVA = "0x19248A8", Offset = "0x19248A8", Length = "0x190")]
	[Token(Token = "0x6000A06")]
	public void ReleaseScratchBuffer(CellStreamingScratchBuffer scratchBuffer) { }

	[Address(RVA = "0x19240A0", Offset = "0x19240A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009FE")]
	private void set_chunkSize(int value) { }

	[Address(RVA = "0x19240B0", Offset = "0x19240B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000A00")]
	private void set_maxChunkCount(int value) { }

}

