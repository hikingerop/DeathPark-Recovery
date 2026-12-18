namespace UnityEngine.Rendering;

[Token(Token = "0x20000F6")]
internal class ProbeBrickBlendingPool
{
	[Token(Token = "0x4000364")]
	private static ComputeShader stateBlendShader; //Field offset: 0x0
	[Token(Token = "0x4000365")]
	private static int scenarioBlendingKernel; //Field offset: 0x8
	[Token(Token = "0x4000366")]
	private static readonly int _PoolDim_LerpFactor; //Field offset: 0xC
	[Token(Token = "0x4000367")]
	private static readonly int _ChunkList; //Field offset: 0x10
	[Token(Token = "0x4000368")]
	private static readonly int _State0_L0_L1Rx; //Field offset: 0x14
	[Token(Token = "0x4000369")]
	private static readonly int _State0_L1G_L1Ry; //Field offset: 0x18
	[Token(Token = "0x400036A")]
	private static readonly int _State0_L1B_L1Rz; //Field offset: 0x1C
	[Token(Token = "0x400036B")]
	private static readonly int _State0_L2_0; //Field offset: 0x20
	[Token(Token = "0x400036C")]
	private static readonly int _State0_L2_1; //Field offset: 0x24
	[Token(Token = "0x400036D")]
	private static readonly int _State0_L2_2; //Field offset: 0x28
	[Token(Token = "0x400036E")]
	private static readonly int _State0_L2_3; //Field offset: 0x2C
	[Token(Token = "0x400036F")]
	private static readonly int _State0_ProbeOcclusion; //Field offset: 0x30
	[Token(Token = "0x4000370")]
	private static readonly int _State1_L0_L1Rx; //Field offset: 0x34
	[Token(Token = "0x4000371")]
	private static readonly int _State1_L1G_L1Ry; //Field offset: 0x38
	[Token(Token = "0x4000372")]
	private static readonly int _State1_L1B_L1Rz; //Field offset: 0x3C
	[Token(Token = "0x4000373")]
	private static readonly int _State1_L2_0; //Field offset: 0x40
	[Token(Token = "0x4000374")]
	private static readonly int _State1_L2_1; //Field offset: 0x44
	[Token(Token = "0x4000375")]
	private static readonly int _State1_L2_2; //Field offset: 0x48
	[Token(Token = "0x4000376")]
	private static readonly int _State1_L2_3; //Field offset: 0x4C
	[Token(Token = "0x4000377")]
	private static readonly int _State1_ProbeOcclusion; //Field offset: 0x50
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000378")]
	private Vector4[] m_ChunkList; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000379")]
	private int m_MappedChunks; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400037A")]
	private ProbeBrickPool m_State0; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400037B")]
	private ProbeBrickPool m_State1; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400037C")]
	private ProbeVolumeTextureMemoryBudget m_MemoryBudget; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400037D")]
	private ProbeVolumeSHBands m_ShBands; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400037E")]
	private bool m_ProbeOcclusion; //Field offset: 0x38

	[Token(Token = "0x170000E2")]
	internal int estimatedVMemCost
	{
		[Address(RVA = "0x1918394", Offset = "0x1918394", Length = "0x100")]
		[Token(Token = "0x60007F4")]
		internal get { } //Length: 256
	}

	[Token(Token = "0x170000E1")]
	internal bool isAllocated
	{
		[Address(RVA = "0x1918384", Offset = "0x1918384", Length = "0x10")]
		[Token(Token = "0x60007F3")]
		internal get { } //Length: 16
	}

	[Address(RVA = "0x1919528", Offset = "0x1919528", Length = "0x3C8")]
	[Token(Token = "0x6000803")]
	private static ProbeBrickBlendingPool() { }

	[Address(RVA = "0x19184DC", Offset = "0x19184DC", Length = "0x3C")]
	[Token(Token = "0x60007F8")]
	internal ProbeBrickBlendingPool(ProbeVolumeBlendingTextureMemoryBudget memoryBudget, ProbeVolumeSHBands shBands, bool probeOcclusion) { }

	[Address(RVA = "0x1919404", Offset = "0x1919404", Length = "0x58")]
	[Token(Token = "0x60007FF")]
	internal bool Allocate(int numberOfBrickChunks, List<BrickChunkAlloc> outAllocations) { }

	[Address(RVA = "0x1918518", Offset = "0x1918518", Length = "0x140")]
	[Token(Token = "0x60007F9")]
	internal void AllocateResourcesIfNeeded() { }

	[Address(RVA = "0x19192B8", Offset = "0x19192B8", Length = "0x13C")]
	[Token(Token = "0x60007FD")]
	internal void BlendChunks(Cell cell, ProbeBrickPool dstPool) { }

	[Address(RVA = "0x19194F0", Offset = "0x19194F0", Length = "0x38")]
	[Token(Token = "0x6000802")]
	internal void Cleanup() { }

	[Address(RVA = "0x19193F4", Offset = "0x19193F4", Length = "0x10")]
	[Token(Token = "0x60007FE")]
	internal void Clear() { }

	[Address(RVA = "0x191945C", Offset = "0x191945C", Length = "0x64")]
	[Token(Token = "0x6000800")]
	internal void Deallocate(List<BrickChunkAlloc> allocations) { }

	[Address(RVA = "0x19194C0", Offset = "0x19194C0", Length = "0x30")]
	[Token(Token = "0x6000801")]
	internal void EnsureTextureValidity() { }

	[Address(RVA = "0x1918394", Offset = "0x1918394", Length = "0x100")]
	[Token(Token = "0x60007F4")]
	internal int get_estimatedVMemCost() { }

	[Address(RVA = "0x1918384", Offset = "0x1918384", Length = "0x10")]
	[Token(Token = "0x60007F3")]
	internal bool get_isAllocated() { }

	[Address(RVA = "0x19184C4", Offset = "0x19184C4", Length = "0x18")]
	[Token(Token = "0x60007F7")]
	internal int GetPoolDepth() { }

	[Address(RVA = "0x19184AC", Offset = "0x19184AC", Length = "0x18")]
	[Token(Token = "0x60007F6")]
	internal int GetPoolHeight() { }

	[Address(RVA = "0x1918494", Offset = "0x1918494", Length = "0x18")]
	[Token(Token = "0x60007F5")]
	internal int GetPoolWidth() { }

	[Address(RVA = "0x1918224", Offset = "0x1918224", Length = "0x160")]
	[Token(Token = "0x60007F2")]
	internal static void Initialize() { }

	[Address(RVA = "0x19187AC", Offset = "0x19187AC", Length = "0xB0C")]
	[Token(Token = "0x60007FC")]
	internal void PerformBlending(CommandBuffer cmd, float factor, ProbeBrickPool dstPool) { }

	[Address(RVA = "0x19186D0", Offset = "0x19186D0", Length = "0xDC")]
	[Token(Token = "0x60007FB")]
	internal void Update(CommandBuffer cmd, CellStreamingScratchBuffer dataBuffer, CellStreamingScratchBufferLayout layout, List<BrickChunkAlloc> dstLocations, ProbeVolumeSHBands bands, int state, Texture validityTexture, bool skyOcclusion, Texture skyOcclusionTexture, bool skyShadingDirections, Texture skyShadingDirectionsTexture, bool probeOcclusion) { }

	[Address(RVA = "0x1918658", Offset = "0x1918658", Length = "0x78")]
	[Token(Token = "0x60007FA")]
	internal void Update(DataLocation source, List<BrickChunkAlloc> srcLocations, List<BrickChunkAlloc> dstLocations, int destStartIndex, ProbeVolumeSHBands bands, int state) { }

}

