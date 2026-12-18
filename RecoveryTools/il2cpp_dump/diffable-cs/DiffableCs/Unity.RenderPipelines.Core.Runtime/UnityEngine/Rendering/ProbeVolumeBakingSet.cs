namespace UnityEngine.Rendering;

[Token(Token = "0x2000126")]
public sealed class ProbeVolumeBakingSet : ScriptableObject, ISerializationCallbackReceiver
{
	[Token(Token = "0x2000129")]
	public struct CellCounts
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005A4")]
		public int bricksCount; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40005A5")]
		public int chunksCount; //Field offset: 0x4

		[Address(RVA = "0x19224B4", Offset = "0x19224B4", Length = "0x18")]
		[Token(Token = "0x60009D4")]
		public void Add(CellCounts o) { }

	}

	[Token(Token = "0x2000128")]
	public class PerScenarioDataInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400059F")]
		public int sceneHash; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005A0")]
		public ProbeVolumeStreamableAsset cellDataAsset; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40005A1")]
		public ProbeVolumeStreamableAsset cellOptionalDataAsset; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40005A2")]
		public ProbeVolumeStreamableAsset cellProbeOcclusionDataAsset; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40005A3")]
		private bool m_HasValidData; //Field offset: 0x30

		[Address(RVA = "0x19224AC", Offset = "0x19224AC", Length = "0x8")]
		[Token(Token = "0x60009D3")]
		public PerScenarioDataInfo() { }

		[Address(RVA = "0x192244C", Offset = "0x192244C", Length = "0x58")]
		[Token(Token = "0x60009D2")]
		public bool ComputeHasValidData(ProbeVolumeSHBands shBands) { }

		[Address(RVA = "0x19224A4", Offset = "0x19224A4", Length = "0x8")]
		[Token(Token = "0x60009D1")]
		public bool HasValidData(ProbeVolumeSHBands shBands) { }

		[Address(RVA = "0x191ED1C", Offset = "0x191ED1C", Length = "0x1C")]
		[Token(Token = "0x60009CF")]
		public void Initialize(ProbeVolumeSHBands shBands) { }

		[Address(RVA = "0x191F684", Offset = "0x191F684", Length = "0x28")]
		[Token(Token = "0x60009D0")]
		public bool IsValid() { }

	}

	[Token(Token = "0x200012B")]
	public struct ProbeLayerMask
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005A8")]
		public RenderingLayerMask mask; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005A9")]
		public string name; //Field offset: 0x8

	}

	[Token(Token = "0x200012A")]
	private struct SerializedPerSceneCellList
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005A6")]
		public string sceneGUID; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005A7")]
		public List<Int32> cellList; //Field offset: 0x8

	}

	[Token(Token = "0x2000127")]
	public enum Version
	{
		Initial = 0,
		RemoveProbeVolumeSceneData = 1,
		AssetsAlwaysReferenced = 2,
	}

	[Token(Token = "0x4000588")]
	internal const int k_MaxSkyOcclusionBakingSamples = 8192; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000556")]
	internal bool singleSceneMode; //Field offset: 0x18
	[FieldOffset(Offset = "0x19")]
	[SerializeField]
	[Token(Token = "0x4000557")]
	internal bool dialogNoProbeVolumeInSetShown; //Field offset: 0x19
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	[Token(Token = "0x4000558")]
	internal ProbeVolumeBakingProcessSettings settings; //Field offset: 0x1C
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x4000559")]
	private List<String> m_SceneGUIDs; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[FormerlySerializedAs("scenesToNotBake")]
	[Obsolete("This is now contained in the SceneBakeData structure")]
	[SerializeField]
	[Token(Token = "0x400055A")]
	internal List<String> obsoleteScenesToNotBake; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[FormerlySerializedAs("lightingScenarios")]
	[SerializeField]
	[Token(Token = "0x400055B")]
	internal List<String> m_LightingScenarios; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x400055C")]
	internal SerializedDictionary<Int32, CellDesc> cellDescs; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400055D")]
	internal Dictionary<Int32, CellData> cellDataMap; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400055E")]
	private List<Int32> m_TotalIndexList; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	[Token(Token = "0x400055F")]
	private List<SerializedPerSceneCellList> m_SerializedPerSceneCellList; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000560")]
	internal Dictionary<String, List`1<Int32>> perSceneCellLists; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	[Token(Token = "0x4000561")]
	internal ProbeVolumeStreamableAsset cellSharedDataAsset; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	[Token(Token = "0x4000562")]
	internal SerializedDictionary<String, PerScenarioDataInfo> scenarios; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	[Token(Token = "0x4000563")]
	internal ProbeVolumeStreamableAsset cellBricksDataAsset; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	[Token(Token = "0x4000564")]
	internal ProbeVolumeStreamableAsset cellSupportDataAsset; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	[Token(Token = "0x4000565")]
	internal int chunkSizeInBricks; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB4")]
	[SerializeField]
	[Token(Token = "0x4000566")]
	internal Vector3Int maxCellPosition; //Field offset: 0xB4
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	[Token(Token = "0x4000567")]
	internal Vector3Int minCellPosition; //Field offset: 0xC0
	[FieldOffset(Offset = "0xCC")]
	[SerializeField]
	[Token(Token = "0x4000568")]
	internal Bounds globalBounds; //Field offset: 0xCC
	[FieldOffset(Offset = "0xE4")]
	[SerializeField]
	[Token(Token = "0x4000569")]
	internal int bakedSimplificationLevels; //Field offset: 0xE4
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	[Token(Token = "0x400056A")]
	internal float bakedMinDistanceBetweenProbes; //Field offset: 0xE8
	[FieldOffset(Offset = "0xEC")]
	[SerializeField]
	[Token(Token = "0x400056B")]
	internal bool bakedProbeOcclusion; //Field offset: 0xEC
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	[Token(Token = "0x400056C")]
	internal int bakedSkyOcclusionValue; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF4")]
	[SerializeField]
	[Token(Token = "0x400056D")]
	internal int bakedSkyShadingDirectionValue; //Field offset: 0xF4
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	[Token(Token = "0x400056E")]
	internal Vector3 bakedProbeOffset; //Field offset: 0xF8
	[FieldOffset(Offset = "0x104")]
	[SerializeField]
	[Token(Token = "0x400056F")]
	internal int bakedMaskCount; //Field offset: 0x104
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	[Token(Token = "0x4000570")]
	internal uint4 bakedLayerMasks; //Field offset: 0x108
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	[Token(Token = "0x4000571")]
	internal int maxSHChunkCount; //Field offset: 0x118
	[FieldOffset(Offset = "0x11C")]
	[SerializeField]
	[Token(Token = "0x4000572")]
	internal int L0ChunkSize; //Field offset: 0x11C
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	[Token(Token = "0x4000573")]
	internal int L1ChunkSize; //Field offset: 0x120
	[FieldOffset(Offset = "0x124")]
	[SerializeField]
	[Token(Token = "0x4000574")]
	internal int L2TextureChunkSize; //Field offset: 0x124
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	[Token(Token = "0x4000575")]
	internal int ProbeOcclusionChunkSize; //Field offset: 0x128
	[FieldOffset(Offset = "0x12C")]
	[SerializeField]
	[Token(Token = "0x4000576")]
	internal int sharedValidityMaskChunkSize; //Field offset: 0x12C
	[FieldOffset(Offset = "0x130")]
	[SerializeField]
	[Token(Token = "0x4000577")]
	internal int sharedSkyOcclusionL0L1ChunkSize; //Field offset: 0x130
	[FieldOffset(Offset = "0x134")]
	[SerializeField]
	[Token(Token = "0x4000578")]
	internal int sharedSkyShadingDirectionIndicesChunkSize; //Field offset: 0x134
	[FieldOffset(Offset = "0x138")]
	[SerializeField]
	[Token(Token = "0x4000579")]
	internal int sharedDataChunkSize; //Field offset: 0x138
	[FieldOffset(Offset = "0x13C")]
	[SerializeField]
	[Token(Token = "0x400057A")]
	internal int supportPositionChunkSize; //Field offset: 0x13C
	[FieldOffset(Offset = "0x140")]
	[SerializeField]
	[Token(Token = "0x400057B")]
	internal int supportValidityChunkSize; //Field offset: 0x140
	[FieldOffset(Offset = "0x144")]
	[SerializeField]
	[Token(Token = "0x400057C")]
	internal int supportTouchupChunkSize; //Field offset: 0x144
	[FieldOffset(Offset = "0x148")]
	[SerializeField]
	[Token(Token = "0x400057D")]
	internal int supportLayerMaskChunkSize; //Field offset: 0x148
	[FieldOffset(Offset = "0x14C")]
	[SerializeField]
	[Token(Token = "0x400057E")]
	internal int supportOffsetsChunkSize; //Field offset: 0x14C
	[FieldOffset(Offset = "0x150")]
	[SerializeField]
	[Token(Token = "0x400057F")]
	internal int supportDataChunkSize; //Field offset: 0x150
	[FieldOffset(Offset = "0x158")]
	[SerializeField]
	[Token(Token = "0x4000580")]
	internal string lightingScenario; //Field offset: 0x158
	[FieldOffset(Offset = "0x160")]
	[Token(Token = "0x4000581")]
	private string m_OtherScenario; //Field offset: 0x160
	[FieldOffset(Offset = "0x168")]
	[Token(Token = "0x4000582")]
	private float m_ScenarioBlendingFactor; //Field offset: 0x168
	[FieldOffset(Offset = "0x170")]
	[Token(Token = "0x4000583")]
	private ReadCommandArray m_ReadCommandArray; //Field offset: 0x170
	[FieldOffset(Offset = "0x180")]
	[Token(Token = "0x4000584")]
	private NativeArray<ReadCommand> m_ReadCommandBuffer; //Field offset: 0x180
	[FieldOffset(Offset = "0x190")]
	[Token(Token = "0x4000585")]
	private Stack<NativeArray`1<Byte>> m_ReadOperationScratchBuffers; //Field offset: 0x190
	[FieldOffset(Offset = "0x198")]
	[Token(Token = "0x4000586")]
	private List<Int32> m_PrunedIndexList; //Field offset: 0x198
	[FieldOffset(Offset = "0x1A0")]
	[Token(Token = "0x4000587")]
	private List<Int32> m_PrunedScenarioIndexList; //Field offset: 0x1A0
	[FieldOffset(Offset = "0x1A8")]
	[SerializeField]
	[Token(Token = "0x4000589")]
	private Version version; //Field offset: 0x1A8
	[FieldOffset(Offset = "0x1AC")]
	[SerializeField]
	[Token(Token = "0x400058A")]
	internal bool freezePlacement; //Field offset: 0x1AC
	[FieldOffset(Offset = "0x1B0")]
	[SerializeField]
	[Token(Token = "0x400058B")]
	public Vector3 probeOffset; //Field offset: 0x1B0
	[FieldOffset(Offset = "0x1BC")]
	[Range(2, 5)]
	[Token(Token = "0x400058C")]
	public int simplificationLevels; //Field offset: 0x1BC
	[FieldOffset(Offset = "0x1C0")]
	[Min(0.1)]
	[Token(Token = "0x400058D")]
	public float minDistanceBetweenProbes; //Field offset: 0x1C0
	[FieldOffset(Offset = "0x1C4")]
	[Token(Token = "0x400058E")]
	public LayerMask renderersLayerMask; //Field offset: 0x1C4
	[FieldOffset(Offset = "0x1C8")]
	[Min(0)]
	[Token(Token = "0x400058F")]
	public float minRendererVolumeSize; //Field offset: 0x1C8
	[FieldOffset(Offset = "0x1CC")]
	[Token(Token = "0x4000590")]
	public bool skyOcclusion; //Field offset: 0x1CC
	[FieldOffset(Offset = "0x1D0")]
	[Logarithmic(1, 8192)]
	[Token(Token = "0x4000591")]
	public int skyOcclusionBakingSamples; //Field offset: 0x1D0
	[FieldOffset(Offset = "0x1D4")]
	[Range(0, 5)]
	[Token(Token = "0x4000592")]
	public int skyOcclusionBakingBounces; //Field offset: 0x1D4
	[FieldOffset(Offset = "0x1D8")]
	[Range(0, 1)]
	[Token(Token = "0x4000593")]
	public float skyOcclusionAverageAlbedo; //Field offset: 0x1D8
	[FieldOffset(Offset = "0x1DC")]
	[Token(Token = "0x4000594")]
	public bool skyOcclusionBackFaceCulling; //Field offset: 0x1DC
	[FieldOffset(Offset = "0x1DD")]
	[Token(Token = "0x4000595")]
	public bool skyOcclusionShadingDirection; //Field offset: 0x1DD
	[FieldOffset(Offset = "0x1DE")]
	[SerializeField]
	[Token(Token = "0x4000596")]
	internal bool useRenderingLayers; //Field offset: 0x1DE
	[FieldOffset(Offset = "0x1E0")]
	[SerializeField]
	[Token(Token = "0x4000597")]
	internal ProbeLayerMask[] renderingLayerMasks; //Field offset: 0x1E0
	[FieldOffset(Offset = "0x1E8")]
	[Token(Token = "0x4000598")]
	private bool m_HasSupportData; //Field offset: 0x1E8
	[FieldOffset(Offset = "0x1E9")]
	[Token(Token = "0x4000599")]
	private bool m_SharedDataIsValid; //Field offset: 0x1E9
	[FieldOffset(Offset = "0x1EA")]
	[Token(Token = "0x400059A")]
	private bool m_UseStreamingAsset; //Field offset: 0x1EA

	[Token(Token = "0x1700011B")]
	internal bool bakedSkyOcclusion
	{
		[Address(RVA = "0x191D660", Offset = "0x191D660", Length = "0x10")]
		[Token(Token = "0x600099C")]
		internal get { } //Length: 16
		[Address(RVA = "0x191D670", Offset = "0x191D670", Length = "0x18")]
		[Token(Token = "0x600099D")]
		internal set { } //Length: 24
	}

	[Token(Token = "0x1700011C")]
	internal bool bakedSkyShadingDirection
	{
		[Address(RVA = "0x191D688", Offset = "0x191D688", Length = "0x10")]
		[Token(Token = "0x600099E")]
		internal get { } //Length: 16
		[Address(RVA = "0x191D698", Offset = "0x191D698", Length = "0x18")]
		[Token(Token = "0x600099F")]
		internal set { } //Length: 24
	}

	[Token(Token = "0x1700011F")]
	public int cellSizeInBricks
	{
		[Address(RVA = "0x191D6C0", Offset = "0x191D6C0", Length = "0x34")]
		[Token(Token = "0x60009A2")]
		 get { } //Length: 52
	}

	[Token(Token = "0x17000122")]
	public float cellSizeInMeters
	{
		[Address(RVA = "0x191D774", Offset = "0x191D774", Length = "0x64")]
		[Token(Token = "0x60009A5")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000118")]
	internal bool hasDilation
	{
		[Address(RVA = "0x191D630", Offset = "0x191D630", Length = "0x20")]
		[Token(Token = "0x6000999")]
		internal get { } //Length: 32
	}

	[Token(Token = "0x1700011A")]
	public IReadOnlyList<String> lightingScenarios
	{
		[Address(RVA = "0x191D658", Offset = "0x191D658", Length = "0x8")]
		[Token(Token = "0x600099B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000120")]
	public int maxSubdivision
	{
		[Address(RVA = "0x191D724", Offset = "0x191D724", Length = "0xC")]
		[Token(Token = "0x60009A3")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000121")]
	public float minBrickSize
	{
		[Address(RVA = "0x191D738", Offset = "0x191D738", Length = "0x20")]
		[Token(Token = "0x60009A4")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700011D")]
	internal string otherScenario
	{
		[Address(RVA = "0x191D6B0", Offset = "0x191D6B0", Length = "0x8")]
		[Token(Token = "0x60009A0")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700011E")]
	internal float scenarioBlendingFactor
	{
		[Address(RVA = "0x191D6B8", Offset = "0x191D6B8", Length = "0x8")]
		[Token(Token = "0x60009A1")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000119")]
	public IReadOnlyList<String> sceneGUIDs
	{
		[Address(RVA = "0x191D650", Offset = "0x191D650", Length = "0x8")]
		[Token(Token = "0x600099A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1922068", Offset = "0x1922068", Length = "0x3E4")]
	[Token(Token = "0x60009CE")]
	public ProbeVolumeBakingSet() { }

	[Address(RVA = "0x191FB58", Offset = "0x191FB58", Length = "0x28")]
	[Token(Token = "0x60009BA")]
	private static int AlignUp16(int count) { }

	[Address(RVA = "0x191ED68", Offset = "0x191ED68", Length = "0x314")]
	[Token(Token = "0x60009B8")]
	internal void BlendLightingScenario(string otherScenario, float blendingFactor) { }

	[Address(RVA = "0x191DCB0", Offset = "0x191DCB0", Length = "0x8C")]
	[Token(Token = "0x60009AF")]
	internal bool CheckCompatibleCellLayout() { }

	[Address(RVA = "0x191F07C", Offset = "0x191F07C", Length = "0x5B0")]
	[Token(Token = "0x60009B6")]
	internal void Cleanup() { }

	[Address(RVA = "0x191DB6C", Offset = "0x191DB6C", Length = "0x40")]
	[Token(Token = "0x60009B0")]
	private bool ComputeHasSupportData() { }

	[Address(RVA = "0x191DBAC", Offset = "0x191DBAC", Length = "0x38")]
	[Token(Token = "0x60009AD")]
	private bool ComputeHasValidSharedData() { }

	[Address(RVA = "0x191D7D8", Offset = "0x191D7D8", Length = "0xE4")]
	[Token(Token = "0x60009A6")]
	internal uint4 ComputeRegionMasks() { }

	[Address(RVA = "0x191FC6C", Offset = "0x191FC6C", Length = "0x5C")]
	[Token(Token = "0x60009BD")]
	private bool FileExists(string path) { }

	[Address(RVA = "0x191D660", Offset = "0x191D660", Length = "0x10")]
	[Token(Token = "0x600099C")]
	internal bool get_bakedSkyOcclusion() { }

	[Address(RVA = "0x191D688", Offset = "0x191D688", Length = "0x10")]
	[Token(Token = "0x600099E")]
	internal bool get_bakedSkyShadingDirection() { }

	[Address(RVA = "0x191D6C0", Offset = "0x191D6C0", Length = "0x34")]
	[Token(Token = "0x60009A2")]
	public int get_cellSizeInBricks() { }

	[Address(RVA = "0x191D774", Offset = "0x191D774", Length = "0x64")]
	[Token(Token = "0x60009A5")]
	public float get_cellSizeInMeters() { }

	[Address(RVA = "0x191D630", Offset = "0x191D630", Length = "0x20")]
	[Token(Token = "0x6000999")]
	internal bool get_hasDilation() { }

	[Address(RVA = "0x191D658", Offset = "0x191D658", Length = "0x8")]
	[Token(Token = "0x600099B")]
	public IReadOnlyList<String> get_lightingScenarios() { }

	[Address(RVA = "0x191D724", Offset = "0x191D724", Length = "0xC")]
	[Token(Token = "0x60009A3")]
	public int get_maxSubdivision() { }

	[Address(RVA = "0x191D738", Offset = "0x191D738", Length = "0x20")]
	[Token(Token = "0x60009A4")]
	public float get_minBrickSize() { }

	[Address(RVA = "0x191D6B0", Offset = "0x191D6B0", Length = "0x8")]
	[Token(Token = "0x60009A0")]
	internal string get_otherScenario() { }

	[Address(RVA = "0x191D6B8", Offset = "0x191D6B8", Length = "0x8")]
	[Token(Token = "0x60009A1")]
	internal float get_scenarioBlendingFactor() { }

	[Address(RVA = "0x191D650", Offset = "0x191D650", Length = "0x8")]
	[Token(Token = "0x600099A")]
	public IReadOnlyList<String> get_sceneGUIDs() { }

	[Address(RVA = "0x191F968", Offset = "0x191F968", Length = "0x1F0")]
	[Token(Token = "0x60009B9")]
	internal int GetBakingHashCode() { }

	[Address(RVA = "0x1921DE8", Offset = "0x1921DE8", Length = "0x7C")]
	[Token(Token = "0x60009CB")]
	internal CellData GetCellData(int cellIndex) { }

	[Address(RVA = "0x1921D6C", Offset = "0x1921D6C", Length = "0x7C")]
	[Token(Token = "0x60009CA")]
	internal CellDesc GetCellDesc(int cellIndex) { }

	[Address(RVA = "0x191D6F4", Offset = "0x191D6F4", Length = "0x30")]
	[Token(Token = "0x60009A7")]
	internal static int GetCellSizeInBricks(int simplificationLevels) { }

	[Address(RVA = "0x1921E64", Offset = "0x1921E64", Length = "0x3C")]
	[Token(Token = "0x60009CC")]
	internal int GetChunkGPUMemory(ProbeVolumeSHBands shBands) { }

	[Address(RVA = "0x191D730", Offset = "0x191D730", Length = "0x8")]
	[Token(Token = "0x60009A8")]
	internal static int GetMaxSubdivision(int simplificationLevels) { }

	[Address(RVA = "0x191D758", Offset = "0x191D758", Length = "0x1C")]
	[Token(Token = "0x60009A9")]
	internal static float GetMinBrickSize(float minDistanceBetweenProbes) { }

	[Address(RVA = "0x19201EC", Offset = "0x19201EC", Length = "0x78")]
	[Token(Token = "0x60009C2")]
	internal List<Int32> GetSceneCellIndexList(string sceneGUID) { }

	[Address(RVA = "0xF48CD0", Offset = "0xF48CD0", Length = "0xF8")]
	[Token(Token = "0x60009BB")]
	private NativeArray<T> GetSubArray(NativeArray<Byte> input, int count, ref int offset) { }

	[Address(RVA = "0x191DD64", Offset = "0x191DD64", Length = "0x13C")]
	[Token(Token = "0x60009B2")]
	public bool HasBakedData(string scenario = null) { }

	[Address(RVA = "0x1921EA0", Offset = "0x1921EA0", Length = "0x1C8")]
	[Token(Token = "0x60009CD")]
	internal bool HasSameSceneGUIDs(ProbeVolumeBakingSet other) { }

	[Address(RVA = "0x191DD5C", Offset = "0x191DD5C", Length = "0x8")]
	[Token(Token = "0x60009B1")]
	internal bool HasSupportData() { }

	[Address(RVA = "0x191DCA8", Offset = "0x191DCA8", Length = "0x8")]
	[Token(Token = "0x60009AE")]
	internal bool HasValidSharedData() { }

	[Address(RVA = "0x191E7A0", Offset = "0x191E7A0", Length = "0x57C")]
	[Token(Token = "0x60009B5")]
	internal void Initialize(bool useStreamingAsset) { }

	[Address(RVA = "0xF48DC8", Offset = "0xF48DC8", Length = "0x5D4")]
	[Token(Token = "0x60009BE")]
	private NativeArray<T> LoadStreambleAssetData(ProbeVolumeStreamableAsset asset, List<Int32> cellIndices) { }

	[Address(RVA = "0x191DA28", Offset = "0x191DA28", Length = "0x144")]
	[Token(Token = "0x60009AC")]
	internal void Migrate() { }

	[Address(RVA = "0x191D9F4", Offset = "0x191D9F4", Length = "0x34")]
	[Token(Token = "0x60009AB")]
	private void OnEnable() { }

	[Address(RVA = "0x191D8BC", Offset = "0x191D8BC", Length = "0x138")]
	[Token(Token = "0x60009AA")]
	private void OnValidate() { }

	[Address(RVA = "0x191FCC8", Offset = "0x191FCC8", Length = "0x27C")]
	[Token(Token = "0x60009C0")]
	private void PruneCellIndexList(List<Int32> cellIndices, List<Int32> prunedIndexList) { }

	[Address(RVA = "0x191FF44", Offset = "0x191FF44", Length = "0x2A8")]
	[Token(Token = "0x60009C1")]
	private void PruneCellIndexListForScenario(List<Int32> cellIndices, PerScenarioDataInfo scenarioData, List<Int32> prunedIndexList) { }

	[Address(RVA = "0x1921CC4", Offset = "0x1921CC4", Length = "0xA8")]
	[Token(Token = "0x60009C9")]
	internal void ReleaseCell(int cellIndex) { }

	[Address(RVA = "0xF4939C", Offset = "0xF4939C", Length = "0xB0")]
	[Token(Token = "0x60009BF")]
	private void ReleaseStreamableAssetData(NativeArray<T> buffer) { }

	[Address(RVA = "0x191FB80", Offset = "0x191FB80", Length = "0xEC")]
	[Token(Token = "0x60009BC")]
	private NativeArray<Byte> RequestScratchBuffer(int size) { }

	[Address(RVA = "0x191ED38", Offset = "0x191ED38", Length = "0x30")]
	[Token(Token = "0x60009C3")]
	private bool ResolveAllCellData() { }

	[Address(RVA = "0x1920B50", Offset = "0x1920B50", Length = "0x570")]
	[Token(Token = "0x60009C4")]
	internal bool ResolveCellData(List<Int32> cellIndices) { }

	[Address(RVA = "0x1920484", Offset = "0x1920484", Length = "0x6CC")]
	[Token(Token = "0x60009C7")]
	internal bool ResolvePerScenarioCellData(List<Int32> cellIndices) { }

	[Address(RVA = "0x192176C", Offset = "0x192176C", Length = "0x558")]
	[Token(Token = "0x60009C8")]
	internal bool ResolvePerScenarioCellData(NativeArray<Byte> cellData, NativeArray<Byte> cellOptionalData, NativeArray<Byte> cellProbeOcclusionData, string scenario, List<Int32> cellIndices) { }

	[Address(RVA = "0x19210C0", Offset = "0x19210C0", Length = "0x6AC")]
	[Token(Token = "0x60009C5")]
	private void ResolveSharedCellData(List<Int32> cellIndices, NativeArray<Brick> bricksData, NativeArray<Byte> cellSharedData, NativeArray<Byte> cellSupportData) { }

	[Address(RVA = "0x1920264", Offset = "0x1920264", Length = "0x220")]
	[Token(Token = "0x60009C6")]
	internal bool ResolveSharedCellData(List<Int32> cellIndices) { }

	[Address(RVA = "0x191D670", Offset = "0x191D670", Length = "0x18")]
	[Token(Token = "0x600099D")]
	internal void set_bakedSkyOcclusion(bool value) { }

	[Address(RVA = "0x191D698", Offset = "0x191D698", Length = "0x18")]
	[Token(Token = "0x600099F")]
	internal void set_bakedSkyShadingDirection(bool value) { }

	[Address(RVA = "0x191F6AC", Offset = "0x191F6AC", Length = "0x2BC")]
	[Token(Token = "0x60009B7")]
	internal void SetActiveScenario(string scenario, bool verbose = true) { }

	[Address(RVA = "0x191DEA0", Offset = "0x191DEA0", Length = "0x5AC")]
	[Token(Token = "0x60009B3")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	[Address(RVA = "0x191E44C", Offset = "0x191E44C", Length = "0x354")]
	[Token(Token = "0x60009B4")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

