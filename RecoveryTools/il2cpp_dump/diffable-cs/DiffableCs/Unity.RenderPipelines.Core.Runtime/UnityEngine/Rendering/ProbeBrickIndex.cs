namespace UnityEngine.Rendering;

[Token(Token = "0x20000EF")]
internal class ProbeBrickIndex
{
	[DebuggerDisplay("Brick [{position}, {subdivisionLevel}]")]
	[Token(Token = "0x20000F0")]
	internal struct Brick : IEquatable<Brick>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000323")]
		public Vector3Int position; //Field offset: 0x0
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000324")]
		public int subdivisionLevel; //Field offset: 0xC

		[Address(RVA = "0x191534C", Offset = "0x191534C", Length = "0xC")]
		[Token(Token = "0x60007CA")]
		internal Brick(Vector3Int position, int subdivisionLevel) { }

		[Address(RVA = "0x1915358", Offset = "0x1915358", Length = "0x48")]
		[Token(Token = "0x60007CB")]
		public override bool Equals(Brick other) { }

		[Address(RVA = "0x19153A0", Offset = "0x19153A0", Length = "0x184")]
		[Token(Token = "0x60007CC")]
		public bool IntersectArea(Bounds boundInBricksToCheck) { }

	}

	[Token(Token = "0x20000F2")]
	internal struct CellIndexUpdateInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400032C")]
		public IndirectionEntryUpdateInfo[] entriesInfo; //Field offset: 0x0

		[Address(RVA = "0x1915524", Offset = "0x1915524", Length = "0x58")]
		[Token(Token = "0x60007CD")]
		public int GetNumberOfChunks() { }

	}

	[Token(Token = "0x20000F1")]
	internal struct IndirectionEntryUpdateInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000325")]
		public int firstChunkIndex; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000326")]
		public int numberOfChunks; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000327")]
		public int minSubdivInCell; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000328")]
		public Vector3Int minValidBrickIndexForCellAtMaxRes; //Field offset: 0xC
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000329")]
		public Vector3Int maxValidBrickIndexForCellAtMaxResPlusOne; //Field offset: 0x18
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400032A")]
		public Vector3Int entryPositionInBricksAtMaxRes; //Field offset: 0x24
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400032B")]
		public bool hasOnlyBiggerBricks; //Field offset: 0x30

	}

	[Token(Token = "0x4000311")]
	internal const int kMaxSubdivisionLevels = 7; //Field offset: 0x0
	[Token(Token = "0x4000312")]
	internal const int kIndexChunkSize = 243; //Field offset: 0x0
	[Token(Token = "0x4000313")]
	internal const int kFailChunkIndex = -1; //Field offset: 0x0
	[Token(Token = "0x4000314")]
	internal const int kEmptyIndex = -2; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000315")]
	private BitArray m_IndexChunks; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000316")]
	private BitArray m_IndexChunksCopyForChecks; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000317")]
	private int m_ChunksCount; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000318")]
	private int m_AvailableChunkCount; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000319")]
	private ComputeBuffer m_PhysicalIndexBuffer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400031A")]
	private NativeArray<Int32> m_PhysicalIndexBufferData; //Field offset: 0x30
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400031B")]
	private ComputeBuffer m_DebugFragmentationBuffer; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400031C")]
	private Int32[] m_DebugFragmentationData; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400031D")]
	private bool m_NeedUpdateIndexComputeBuffer; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400031E")]
	private int m_UpdateMinIndex; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400031F")]
	private int m_UpdateMaxIndex; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000320")]
	private int <estimatedVMemCost>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000321")]
	private float <fragmentationRate>k__BackingField; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000322")]
	private Vector3Int m_CenterRS; //Field offset: 0x64

	[Token(Token = "0x170000DE")]
	internal int estimatedVMemCost
	{
		[Address(RVA = "0x18FF668", Offset = "0x18FF668", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007B3")]
		internal get { } //Length: 8
		[Address(RVA = "0x18FF670", Offset = "0x18FF670", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007B4")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170000DF")]
	internal float fragmentationRate
	{
		[Address(RVA = "0x18FF680", Offset = "0x18FF680", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007B6")]
		internal get { } //Length: 8
		[Address(RVA = "0x18FF688", Offset = "0x18FF688", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007B7")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x18FF6D8", Offset = "0x18FF6D8", Length = "0x200")]
	[Token(Token = "0x60007B9")]
	internal ProbeBrickIndex(ProbeVolumeTextureMemoryBudget memoryBudget) { }

	[Address(RVA = "0x1900630", Offset = "0x1900630", Length = "0x3B0")]
	[Token(Token = "0x60007C8")]
	public void AddBricks(CellIndexInfo cellInfo, NativeArray<Brick> bricks, List<BrickChunkAlloc> allocations, int allocationSize, int poolWidth, int poolHeight) { }

	[Address(RVA = "0x190027C", Offset = "0x190027C", Length = "0x4C")]
	[Token(Token = "0x60007C5")]
	internal static bool BrickOverlapEntry(Vector3Int brickMin, Vector3Int brickMax, Vector3Int entryMin, Vector3Int entryMax) { }

	[Address(RVA = "0x18FFC4C", Offset = "0x18FFC4C", Length = "0x9C")]
	[Token(Token = "0x60007BF")]
	internal void Cleanup() { }

	[Address(RVA = "0x18FF8D8", Offset = "0x18FF8D8", Length = "0x98")]
	[Token(Token = "0x60007BD")]
	internal void Clear() { }

	[Address(RVA = "0x18FFCE8", Offset = "0x18FFCE8", Length = "0x68")]
	[Token(Token = "0x60007C0")]
	internal void ComputeFragmentationRate() { }

	[Address(RVA = "0x18FFDD8", Offset = "0x18FFDD8", Length = "0x35C")]
	[Token(Token = "0x60007C3")]
	internal bool FindSlotsForEntries(ref IndirectionEntryUpdateInfo[] entriesInfo) { }

	[Address(RVA = "0x18FF668", Offset = "0x18FF668", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007B3")]
	internal int get_estimatedVMemCost() { }

	[Address(RVA = "0x18FF680", Offset = "0x18FF680", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007B6")]
	internal float get_fragmentationRate() { }

	[Address(RVA = "0x18FF678", Offset = "0x18FF678", Length = "0x8")]
	[Token(Token = "0x60007B5")]
	internal ComputeBuffer GetDebugFragmentationBuffer() { }

	[Address(RVA = "0x18FFD5C", Offset = "0x18FFD5C", Length = "0x7C")]
	[Token(Token = "0x60007C2")]
	internal int GetNumberOfChunks(int brickCount) { }

	[Address(RVA = "0x18FF970", Offset = "0x18FF970", Length = "0x8")]
	[Token(Token = "0x60007BA")]
	public int GetRemainingChunkCount() { }

	[Address(RVA = "0x18FFB64", Offset = "0x18FFB64", Length = "0xE8")]
	[Token(Token = "0x60007BE")]
	internal void GetRuntimeResources(ref RuntimeResources rr) { }

	[Address(RVA = "0x19002C8", Offset = "0x19002C8", Length = "0x10")]
	[Token(Token = "0x60007C6")]
	private static int LocationToIndex(int x, int y, int z, Vector3Int sizeOfValid) { }

	[Address(RVA = "0x19002D8", Offset = "0x19002D8", Length = "0x358")]
	[Token(Token = "0x60007C7")]
	private void MarkBrickInPhysicalBuffer(in IndirectionEntryUpdateInfo entry, Vector3Int brickMin, Vector3Int brickMax, int brickSubdivLevel, int entrySubdivLevel, int idx) { }

	[Address(RVA = "0x18FFD50", Offset = "0x18FFD50", Length = "0xC")]
	[Token(Token = "0x60007C1")]
	private int MergeIndex(int index, int size) { }

	[Address(RVA = "0x19009E0", Offset = "0x19009E0", Length = "0xC8")]
	[Token(Token = "0x60007C9")]
	public void RemoveBricks(CellIndexInfo cellInfo) { }

	[Address(RVA = "0x1900134", Offset = "0x1900134", Length = "0x148")]
	[Token(Token = "0x60007C4")]
	internal bool ReserveChunks(IndirectionEntryUpdateInfo[] entriesInfo, bool ignoreErrorLog) { }

	[Address(RVA = "0x18FF670", Offset = "0x18FF670", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007B4")]
	private void set_estimatedVMemCost(int value) { }

	[Address(RVA = "0x18FF688", Offset = "0x18FF688", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007B7")]
	private void set_fragmentationRate(float value) { }

	[Address(RVA = "0x18FF690", Offset = "0x18FF690", Length = "0x48")]
	[Token(Token = "0x60007B8")]
	private int SizeOfPhysicalIndexFromBudget(ProbeVolumeTextureMemoryBudget memoryBudget) { }

	[Address(RVA = "0x18FF9F0", Offset = "0x18FF9F0", Length = "0x174")]
	[Token(Token = "0x60007BC")]
	private void UpdateDebugData() { }

	[Address(RVA = "0x18FF978", Offset = "0x18FF978", Length = "0x78")]
	[Token(Token = "0x60007BB")]
	internal void UploadIndexData() { }

}

