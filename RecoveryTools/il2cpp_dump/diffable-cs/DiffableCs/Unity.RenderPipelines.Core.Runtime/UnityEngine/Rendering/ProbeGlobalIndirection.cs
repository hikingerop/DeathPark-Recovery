namespace UnityEngine.Rendering;

[Token(Token = "0x20000F7")]
internal class ProbeGlobalIndirection
{
	[Token(Token = "0x20000F8")]
	public struct IndexMetaData
	{
		[Token(Token = "0x4000389")]
		private static UInt32[] s_PackedValues; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400038A")]
		internal Vector3Int minLocalIdx; //Field offset: 0x0
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400038B")]
		internal Vector3Int maxLocalIdxPlusOne; //Field offset: 0xC
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400038C")]
		internal int firstChunkIndex; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400038D")]
		internal int minSubdiv; //Field offset: 0x1C

		[Address(RVA = "0x191A1B8", Offset = "0x191A1B8", Length = "0x68")]
		[Token(Token = "0x6000815")]
		private static IndexMetaData() { }

		[Address(RVA = "0x1919F48", Offset = "0x1919F48", Length = "0x124")]
		[Token(Token = "0x6000814")]
		internal void Pack(out UInt32[] vals) { }

	}

	[Token(Token = "0x400037F")]
	private const int kUintPerEntry = 3; //Field offset: 0x0
	[Token(Token = "0x4000381")]
	internal const int kEntryMaxSubdivLevel = 3; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000380")]
	private int <estimatedVMemCost>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000382")]
	private ComputeBuffer m_IndexOfIndicesBuffer; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000383")]
	private UInt32[] m_IndexOfIndicesData; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000384")]
	private int m_CellSizeInMinBricks; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000385")]
	private Vector3Int m_EntriesCount; //Field offset: 0x2C
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000386")]
	private Vector3Int m_EntryMin; //Field offset: 0x38
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000387")]
	private Vector3Int m_EntryMax; //Field offset: 0x44
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000388")]
	private bool m_NeedUpdateComputeBuffer; //Field offset: 0x50

	[Token(Token = "0x170000E5")]
	internal int entriesPerCellDimension
	{
		[Address(RVA = "0x1919958", Offset = "0x1919958", Length = "0x20")]
		[Token(Token = "0x600080A")]
		internal get { } //Length: 32
	}

	[Token(Token = "0x170000E4")]
	private int entrySizeInBricks
	{
		[Address(RVA = "0x1919944", Offset = "0x1919944", Length = "0x14")]
		[Token(Token = "0x6000809")]
		private get { } //Length: 20
	}

	[Token(Token = "0x170000E3")]
	internal int estimatedVMemCost
	{
		[Address(RVA = "0x19198F0", Offset = "0x19198F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000804")]
		internal get { } //Length: 8
		[Address(RVA = "0x19198F8", Offset = "0x19198F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000805")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1919990", Offset = "0x1919990", Length = "0x1CC")]
	[Token(Token = "0x600080C")]
	internal ProbeGlobalIndirection(Vector3Int cellMin, Vector3Int cellMax, int cellSizeInMinBricks) { }

	[Address(RVA = "0x191A154", Offset = "0x191A154", Length = "0x64")]
	[Token(Token = "0x6000813")]
	internal void Cleanup() { }

	[Address(RVA = "0x1919958", Offset = "0x1919958", Length = "0x20")]
	[Token(Token = "0x600080A")]
	internal int get_entriesPerCellDimension() { }

	[Address(RVA = "0x1919944", Offset = "0x1919944", Length = "0x14")]
	[Token(Token = "0x6000809")]
	private int get_entrySizeInBricks() { }

	[Address(RVA = "0x19198F0", Offset = "0x19198F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000804")]
	internal int get_estimatedVMemCost() { }

	[Address(RVA = "0x1919B5C", Offset = "0x1919B5C", Length = "0x30")]
	[Token(Token = "0x600080D")]
	internal int GetFlatIdxForEntry(Vector3Int entryPosition) { }

	[Address(RVA = "0x1919978", Offset = "0x1919978", Length = "0x18")]
	[Token(Token = "0x600080B")]
	private int GetFlatIndex(Vector3Int normalizedPos) { }

	[Address(RVA = "0x1919B8C", Offset = "0x1919B8C", Length = "0x148")]
	[Token(Token = "0x600080E")]
	internal Int32[] GetFlatIndicesForCell(Vector3Int cellPosition) { }

	[Address(RVA = "0x1919924", Offset = "0x1919924", Length = "0x10")]
	[Token(Token = "0x6000807")]
	internal Vector3Int GetGlobalIndirectionDimension() { }

	[Address(RVA = "0x1919934", Offset = "0x1919934", Length = "0x10")]
	[Token(Token = "0x6000808")]
	internal Vector3Int GetGlobalIndirectionMinEntry() { }

	[Address(RVA = "0x1919900", Offset = "0x1919900", Length = "0x24")]
	[Token(Token = "0x6000806")]
	internal void GetMinMaxEntry(out Vector3Int minEntry, out Vector3Int maxEntry) { }

	[Address(RVA = "0x191A120", Offset = "0x191A120", Length = "0x34")]
	[Token(Token = "0x6000812")]
	internal void GetRuntimeResources(ref RuntimeResources rr) { }

	[Address(RVA = "0x191A06C", Offset = "0x191A06C", Length = "0x88")]
	[Token(Token = "0x6000810")]
	internal void MarkEntriesAsUnloaded(Int32[] entriesFlatIndices) { }

	[Address(RVA = "0x191A0F4", Offset = "0x191A0F4", Length = "0x2C")]
	[Token(Token = "0x6000811")]
	internal void PushComputeData() { }

	[Address(RVA = "0x19198F8", Offset = "0x19198F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000805")]
	private void set_estimatedVMemCost(int value) { }

	[Address(RVA = "0x1919CD4", Offset = "0x1919CD4", Length = "0x274")]
	[Token(Token = "0x600080F")]
	internal void UpdateCell(CellIndexInfo cellInfo) { }

}

