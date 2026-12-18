namespace UnityEngine.Rendering;

[Token(Token = "0x20000F3")]
internal class ProbeBrickPool
{
	[DebuggerDisplay("Chunk ({x}, {y}, {z})")]
	[Token(Token = "0x20000F4")]
	internal struct BrickChunkAlloc
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000353")]
		public int x; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000354")]
		public int y; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000355")]
		public int z; //Field offset: 0x8

		[Address(RVA = "0x1918210", Offset = "0x1918210", Length = "0x14")]
		[Token(Token = "0x60007F0")]
		internal int flattenIndex(int sx, int sy) { }

	}

	[Token(Token = "0x20000F5")]
	internal struct DataLocation
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000356")]
		internal Texture TexL0_L1rx; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000357")]
		internal Texture TexL1_G_ry; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000358")]
		internal Texture TexL1_B_rz; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000359")]
		internal Texture TexL2_0; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400035A")]
		internal Texture TexL2_1; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400035B")]
		internal Texture TexL2_2; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400035C")]
		internal Texture TexL2_3; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400035D")]
		internal Texture TexProbeOcclusion; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400035E")]
		internal Texture TexValidity; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400035F")]
		internal Texture TexSkyOcclusion; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000360")]
		internal Texture TexSkyShadingDirectionIndices; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000361")]
		internal int width; //Field offset: 0x58
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000362")]
		internal int height; //Field offset: 0x5C
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000363")]
		internal int depth; //Field offset: 0x60

		[Address(RVA = "0x1916298", Offset = "0x1916298", Length = "0xEC")]
		[Token(Token = "0x60007F1")]
		internal void Cleanup() { }

	}

	[Token(Token = "0x400032D")]
	internal static readonly int _Out_L0_L1Rx; //Field offset: 0x0
	[Token(Token = "0x400033C")]
	internal const int kBrickProbeCountPerDim = 4; //Field offset: 0x0
	[Token(Token = "0x400033B")]
	internal const int kBrickCellCount = 3; //Field offset: 0x0
	[Token(Token = "0x400033A")]
	private const int kChunkSizeInBricks = 128; //Field offset: 0x0
	[Token(Token = "0x4000340")]
	private const int kMaxPoolWidth = 2048; //Field offset: 0x0
	[Token(Token = "0x400033D")]
	internal const int kBrickProbeCountTotal = 64; //Field offset: 0x0
	[Token(Token = "0x400033E")]
	internal const int kChunkProbeCountPerDim = 512; //Field offset: 0x0
	[Token(Token = "0x400032E")]
	internal static readonly int _Out_L1G_L1Ry; //Field offset: 0x4
	[Token(Token = "0x400032F")]
	internal static readonly int _Out_L1B_L1Rz; //Field offset: 0x8
	[Token(Token = "0x4000330")]
	internal static readonly int _Out_Shared; //Field offset: 0xC
	[Token(Token = "0x4000331")]
	internal static readonly int _Out_ProbeOcclusion; //Field offset: 0x10
	[Token(Token = "0x4000332")]
	internal static readonly int _Out_SkyOcclusionL0L1; //Field offset: 0x14
	[Token(Token = "0x4000333")]
	internal static readonly int _Out_SkyShadingDirectionIndices; //Field offset: 0x18
	[Token(Token = "0x4000334")]
	internal static readonly int _Out_L2_0; //Field offset: 0x1C
	[Token(Token = "0x4000335")]
	internal static readonly int _Out_L2_1; //Field offset: 0x20
	[Token(Token = "0x4000336")]
	internal static readonly int _Out_L2_2; //Field offset: 0x24
	[Token(Token = "0x4000337")]
	internal static readonly int _Out_L2_3; //Field offset: 0x28
	[Token(Token = "0x4000338")]
	internal static readonly int _ProbeVolumeScratchBufferLayout; //Field offset: 0x2C
	[Token(Token = "0x4000339")]
	internal static readonly int _ProbeVolumeScratchBuffer; //Field offset: 0x30
	[Token(Token = "0x400034B")]
	private static ComputeShader s_DataUploadCS; //Field offset: 0x38
	[Token(Token = "0x400034C")]
	private static int s_DataUploadKernel; //Field offset: 0x40
	[Token(Token = "0x400034D")]
	private static ComputeShader s_DataUploadL2CS; //Field offset: 0x48
	[Token(Token = "0x400034E")]
	private static int s_DataUploadL2Kernel; //Field offset: 0x50
	[Token(Token = "0x400034F")]
	private static LocalKeyword s_DataUpload_Shared; //Field offset: 0x58
	[Token(Token = "0x4000350")]
	private static LocalKeyword s_DataUpload_ProbeOcclusion; //Field offset: 0x70
	[Token(Token = "0x4000351")]
	private static LocalKeyword s_DataUpload_SkyOcclusion; //Field offset: 0x88
	[Token(Token = "0x4000352")]
	private static LocalKeyword s_DataUpload_SkyShadingDirection; //Field offset: 0xA0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400033F")]
	private int <estimatedVMemCost>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000341")]
	internal DataLocation m_Pool; //Field offset: 0x18
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000342")]
	private BrickChunkAlloc m_NextFreeChunk; //Field offset: 0x80
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000343")]
	private Stack<BrickChunkAlloc> m_FreeList; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000344")]
	private int m_AvailableChunkCount; //Field offset: 0x98
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000345")]
	private ProbeVolumeSHBands m_SHBands; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000346")]
	private bool m_ContainsValidity; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA1")]
	[Token(Token = "0x4000347")]
	private bool m_ContainsProbeOcclusion; //Field offset: 0xA1
	[FieldOffset(Offset = "0xA2")]
	[Token(Token = "0x4000348")]
	private bool m_ContainsRenderingLayers; //Field offset: 0xA2
	[FieldOffset(Offset = "0xA3")]
	[Token(Token = "0x4000349")]
	private bool m_ContainsSkyOcclusion; //Field offset: 0xA3
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x400034A")]
	private bool m_ContainsSkyShadingDirection; //Field offset: 0xA4

	[Token(Token = "0x170000E0")]
	internal int estimatedVMemCost
	{
		[Address(RVA = "0x191558C", Offset = "0x191558C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007CF")]
		internal get { } //Length: 8
		[Address(RVA = "0x1915594", Offset = "0x1915594", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007D0")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1917F48", Offset = "0x1917F48", Length = "0x2C8")]
	[Token(Token = "0x60007EF")]
	private static ProbeBrickPool() { }

	[Address(RVA = "0x19159CC", Offset = "0x19159CC", Length = "0x168")]
	[Token(Token = "0x60007D6")]
	internal ProbeBrickPool(ProbeVolumeTextureMemoryBudget memoryBudget, ProbeVolumeSHBands shBands, bool allocateValidityData = false, bool allocateRenderingLayerData = false, bool allocateSkyOcclusion = false, bool allocateSkyShadingData = false, bool allocateProbeOcclusionData = false) { }

	[Address(RVA = "0x19167A0", Offset = "0x19167A0", Length = "0x244")]
	[Token(Token = "0x60007E3")]
	internal bool Allocate(int numberOfBrickChunks, List<BrickChunkAlloc> outAllocations, bool ignoreErrorLog) { }

	[Address(RVA = "0x1915B48", Offset = "0x1915B48", Length = "0x124")]
	[Token(Token = "0x60007D7")]
	internal void AllocatePool(int width, int height, int depth) { }

	[Address(RVA = "0x1917F40", Offset = "0x1917F40", Length = "0x8")]
	[Token(Token = "0x60007EE")]
	internal void Cleanup() { }

	[Address(RVA = "0x191672C", Offset = "0x191672C", Length = "0x5C")]
	[Token(Token = "0x60007E1")]
	internal void Clear() { }

	[Address(RVA = "0x1915C6C", Offset = "0x1915C6C", Length = "0x598")]
	[Token(Token = "0x60007EC")]
	public static DataLocation CreateDataLocation(int numProbes, bool compressed, ProbeVolumeSHBands bands, string name, bool allocateRendertexture, bool allocateValidityData, bool allocateRenderingLayers, bool allocateSkyOcclusionData, bool allocateSkyShadingDirectionData, bool allocateProbeOcclusionData, out int allocatedBytes) { }

	[Address(RVA = "0x1917D10", Offset = "0x1917D10", Length = "0x230")]
	[Token(Token = "0x60007EB")]
	public static Texture CreateDataTexture(int width, int height, int depth, GraphicsFormat format, string name, bool allocateRendertexture, ref int allocatedBytes) { }

	[Address(RVA = "0x19169E4", Offset = "0x19169E4", Length = "0x200")]
	[Token(Token = "0x60007E4")]
	internal void Deallocate(List<BrickChunkAlloc> allocations) { }

	[Address(RVA = "0x1915B34", Offset = "0x1915B34", Length = "0x14")]
	[Token(Token = "0x60007ED")]
	private static void DerivePoolSizeFromBudget(ProbeVolumeTextureMemoryBudget memoryBudget, out int width, out int height, out int depth) { }

	[Address(RVA = "0x191557C", Offset = "0x191557C", Length = "0x10")]
	[Token(Token = "0x60007CE")]
	internal static int DivRoundUp(int x, int y) { }

	[Address(RVA = "0x191620C", Offset = "0x191620C", Length = "0x8C")]
	[Token(Token = "0x60007D9")]
	internal void EnsureTextureValidity() { }

	[Address(RVA = "0x1916384", Offset = "0x1916384", Length = "0x94")]
	[Token(Token = "0x60007DA")]
	internal bool EnsureTextureValidity(bool renderingLayers, bool skyOcclusion, bool skyDirection, bool probeOcclusion) { }

	[Address(RVA = "0x1917BAC", Offset = "0x1917BAC", Length = "0x28")]
	[Token(Token = "0x60007E9")]
	private static int EstimateMemoryCost(int width, int height, int depth, GraphicsFormat format) { }

	[Address(RVA = "0x1917BD4", Offset = "0x1917BD4", Length = "0x13C")]
	[Token(Token = "0x60007EA")]
	internal static int EstimateMemoryCostForBlending(ProbeVolumeTextureMemoryBudget memoryBudget, bool compressed, ProbeVolumeSHBands bands) { }

	[Address(RVA = "0x191558C", Offset = "0x191558C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007CF")]
	internal int get_estimatedVMemCost() { }

	[Address(RVA = "0x1916788", Offset = "0x1916788", Length = "0x18")]
	[Token(Token = "0x60007E2")]
	internal static int GetChunkCount(int brickCount) { }

	[Address(RVA = "0x1916418", Offset = "0x1916418", Length = "0x8")]
	[Token(Token = "0x60007DB")]
	internal static int GetChunkSizeInBrickCount() { }

	[Address(RVA = "0x1916420", Offset = "0x1916420", Length = "0x8")]
	[Token(Token = "0x60007DC")]
	internal static int GetChunkSizeInProbeCount() { }

	[Address(RVA = "0x1916438", Offset = "0x1916438", Length = "0x10")]
	[Token(Token = "0x60007DF")]
	internal Vector3Int GetPoolDimensions() { }

	[Address(RVA = "0x1916430", Offset = "0x1916430", Length = "0x8")]
	[Token(Token = "0x60007DE")]
	internal int GetPoolHeight() { }

	[Address(RVA = "0x1916428", Offset = "0x1916428", Length = "0x8")]
	[Token(Token = "0x60007DD")]
	internal int GetPoolWidth() { }

	[Address(RVA = "0x19159C4", Offset = "0x19159C4", Length = "0x8")]
	[Token(Token = "0x60007D5")]
	internal Texture GetProbeOcclusionTexture() { }

	[Address(RVA = "0x1916204", Offset = "0x1916204", Length = "0x8")]
	[Token(Token = "0x60007D8")]
	public int GetRemainingChunkCount() { }

	[Address(RVA = "0x1916448", Offset = "0x1916448", Length = "0x2E4")]
	[Token(Token = "0x60007E0")]
	internal void GetRuntimeResources(ref RuntimeResources rr) { }

	[Address(RVA = "0x19159B4", Offset = "0x19159B4", Length = "0x8")]
	[Token(Token = "0x60007D3")]
	internal Texture GetSkyOcclusionTexture() { }

	[Address(RVA = "0x19159BC", Offset = "0x19159BC", Length = "0x8")]
	[Token(Token = "0x60007D4")]
	internal Texture GetSkyShadingDirectionIndicesTexture() { }

	[Address(RVA = "0x19159AC", Offset = "0x19159AC", Length = "0x8")]
	[Token(Token = "0x60007D2")]
	internal Texture GetValidityTexture() { }

	[Address(RVA = "0x191559C", Offset = "0x191559C", Length = "0x410")]
	[Token(Token = "0x60007D1")]
	internal static void Initialize() { }

	[Address(RVA = "0x1917B40", Offset = "0x1917B40", Length = "0x6C")]
	[Token(Token = "0x60007E8")]
	internal static Vector3Int ProbeCountToDataLocSize(int numProbes) { }

	[Address(RVA = "0x1915594", Offset = "0x1915594", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007D0")]
	private void set_estimatedVMemCost(int value) { }

	[Address(RVA = "0x1916BE4", Offset = "0x1916BE4", Length = "0x4B0")]
	[Token(Token = "0x60007E5")]
	internal void Update(DataLocation source, List<BrickChunkAlloc> srcLocations, List<BrickChunkAlloc> dstLocations, int destStartIndex, ProbeVolumeSHBands bands) { }

	[Address(RVA = "0x1917094", Offset = "0x1917094", Length = "0x8E4")]
	[Token(Token = "0x60007E6")]
	internal void Update(CommandBuffer cmd, CellStreamingScratchBuffer dataBuffer, CellStreamingScratchBufferLayout layout, List<BrickChunkAlloc> dstLocations, bool updateSharedData, Texture validityTexture, ProbeVolumeSHBands bands, bool skyOcclusion, Texture skyOcclusionTexture, bool skyShadingDirections, Texture skyShadingDirectionsTexture, bool probeOcclusion) { }

	[Address(RVA = "0x19179AC", Offset = "0x19179AC", Length = "0x194")]
	[Token(Token = "0x60007E7")]
	internal void UpdateValidity(DataLocation source, List<BrickChunkAlloc> srcLocations, List<BrickChunkAlloc> dstLocations, int destStartIndex) { }

}

