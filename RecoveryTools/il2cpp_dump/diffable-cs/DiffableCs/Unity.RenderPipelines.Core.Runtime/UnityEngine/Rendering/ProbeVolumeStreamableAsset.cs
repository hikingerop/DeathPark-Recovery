namespace UnityEngine.Rendering;

[MovedFrom(False, "UnityEngine.Rendering", "Unity.RenderPipelines.Core.Runtime", "ProbeVolumeBakingSet.StreamableAsset")]
[Token(Token = "0x200013D")]
internal class ProbeVolumeStreamableAsset
{
	[MovedFrom(False, "UnityEngine.Rendering", "Unity.RenderPipelines.Core.Runtime", "ProbeVolumeBakingSet.StreamableAsset.StreamableCellDesc")]
	[Token(Token = "0x200013E")]
	internal struct StreamableCellDesc
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005FC")]
		public int offset; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40005FD")]
		public int elementCount; //Field offset: 0x4

	}

	[FieldOffset(Offset = "0x10")]
	[FormerlySerializedAs("assetGUID")]
	[SerializeField]
	[Token(Token = "0x40005F5")]
	private string m_AssetGUID; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[FormerlySerializedAs("streamableAssetPath")]
	[SerializeField]
	[Token(Token = "0x40005F6")]
	private string m_StreamableAssetPath; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[FormerlySerializedAs("elementSize")]
	[SerializeField]
	[Token(Token = "0x40005F7")]
	private int m_ElementSize; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[FormerlySerializedAs("streamableCellDescs")]
	[SerializeField]
	[Token(Token = "0x40005F8")]
	private SerializedDictionary<Int32, StreamableCellDesc> m_StreamableCellDescs; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x40005F9")]
	private TextAsset m_Asset; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005FA")]
	private string m_FinalAssetPath; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40005FB")]
	private FileHandle m_AssetFileHandle; //Field offset: 0x40

	[Token(Token = "0x1700012D")]
	public TextAsset asset
	{
		[Address(RVA = "0x19251A8", Offset = "0x19251A8", Length = "0x8")]
		[Token(Token = "0x6000A12")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700012C")]
	public string assetGUID
	{
		[Address(RVA = "0x19251A0", Offset = "0x19251A0", Length = "0x8")]
		[Token(Token = "0x6000A11")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700012E")]
	public int elementSize
	{
		[Address(RVA = "0x19251B0", Offset = "0x19251B0", Length = "0x8")]
		[Token(Token = "0x6000A13")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700012F")]
	public SerializedDictionary<Int32, StreamableCellDesc> streamableCellDescs
	{
		[Address(RVA = "0x19251B8", Offset = "0x19251B8", Length = "0x8")]
		[Token(Token = "0x6000A14")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x19251C0", Offset = "0x19251C0", Length = "0x148")]
	[Token(Token = "0x6000A15")]
	public ProbeVolumeStreamableAsset(string apvStreamingAssetsPath, SerializedDictionary<Int32, StreamableCellDesc> cellDescs, int elementSize, string bakingSetGUID, string assetGUID) { }

	[Address(RVA = "0x192551C", Offset = "0x192551C", Length = "0x68")]
	[Token(Token = "0x6000A1D")]
	public void CloseFile() { }

	[Address(RVA = "0x191F62C", Offset = "0x191F62C", Length = "0x58")]
	[Token(Token = "0x6000A1F")]
	public void Dispose() { }

	[Address(RVA = "0x191DBE4", Offset = "0x191DBE4", Length = "0xC4")]
	[Token(Token = "0x6000A19")]
	public bool FileExists() { }

	[Address(RVA = "0x19251A8", Offset = "0x19251A8", Length = "0x8")]
	[Token(Token = "0x6000A12")]
	public TextAsset get_asset() { }

	[Address(RVA = "0x19251A0", Offset = "0x19251A0", Length = "0x8")]
	[Token(Token = "0x6000A11")]
	public string get_assetGUID() { }

	[Address(RVA = "0x19251B0", Offset = "0x19251B0", Length = "0x8")]
	[Token(Token = "0x6000A13")]
	public int get_elementSize() { }

	[Address(RVA = "0x19251B8", Offset = "0x19251B8", Length = "0x8")]
	[Token(Token = "0x6000A14")]
	public SerializedDictionary<Int32, StreamableCellDesc> get_streamableCellDescs() { }

	[Address(RVA = "0x19253A4", Offset = "0x19253A4", Length = "0x2C")]
	[Token(Token = "0x6000A17")]
	public string GetAssetPath() { }

	[Address(RVA = "0x192545C", Offset = "0x192545C", Length = "0x78")]
	[Token(Token = "0x6000A1A")]
	public long GetFileSize() { }

	[Address(RVA = "0x19253D0", Offset = "0x19253D0", Length = "0x8C")]
	[Token(Token = "0x6000A18")]
	internal bool HasValidAssetReference() { }

	[Address(RVA = "0x19254D4", Offset = "0x19254D4", Length = "0xC")]
	[Token(Token = "0x6000A1B")]
	public bool IsOpen() { }

	[Address(RVA = "0x191DD3C", Offset = "0x191DD3C", Length = "0x20")]
	[Token(Token = "0x6000A1E")]
	public bool IsValid() { }

	[Address(RVA = "0x19254E0", Offset = "0x19254E0", Length = "0x3C")]
	[Token(Token = "0x6000A1C")]
	public FileHandle OpenFile() { }

	[Address(RVA = "0x1925308", Offset = "0x1925308", Length = "0x9C")]
	[Token(Token = "0x6000A16")]
	internal void RefreshAssetPath() { }

}

