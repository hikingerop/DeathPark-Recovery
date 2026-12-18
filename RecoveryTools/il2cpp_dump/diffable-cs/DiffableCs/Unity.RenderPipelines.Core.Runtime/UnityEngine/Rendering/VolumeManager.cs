namespace UnityEngine.Rendering;

[Token(Token = "0x20000E1")]
public sealed class VolumeManager
{
	[CompilerGenerated]
	[Token(Token = "0x20000E2")]
	private sealed class <>c
	{
		[Token(Token = "0x40002DA")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40002DB")]
		public static Func<ValueTuple`2<String, Type>, String> <>9__16_0; //Field offset: 0x8
		[Token(Token = "0x40002DC")]
		public static Predicate<VolumeProfile> <>9__50_0; //Field offset: 0x10
		[Token(Token = "0x40002DD")]
		public static Predicate<Volume> <>9__73_0; //Field offset: 0x18

		[Address(RVA = "0x18FEB88", Offset = "0x18FEB88", Length = "0x5C")]
		[Token(Token = "0x6000794")]
		private static <>c() { }

		[Address(RVA = "0x18FEBE4", Offset = "0x18FEBE4", Length = "0x8")]
		[Token(Token = "0x6000795")]
		public <>c() { }

		[Address(RVA = "0x18FECAC", Offset = "0x18FECAC", Length = "0x50")]
		[Token(Token = "0x6000799")]
		internal VolumeManager <.cctor>b__76_0() { }

		[Address(RVA = "0x18FEBEC", Offset = "0x18FEBEC", Length = "0x8")]
		[Token(Token = "0x6000796")]
		internal string <BuildVolumeComponentDisplayList>b__16_0(ValueTuple<String, Type> i) { }

		[Address(RVA = "0x18FEC50", Offset = "0x18FEC50", Length = "0x5C")]
		[Token(Token = "0x6000798")]
		internal bool <GetVolumes>b__73_0(Volume v) { }

		[Address(RVA = "0x18FEBF4", Offset = "0x18FEBF4", Length = "0x5C")]
		[Token(Token = "0x6000797")]
		internal bool <SetCustomDefaultProfiles>b__50_0(VolumeProfile x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000E3")]
	private struct <>c__DisplayClass60_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40002DE")]
		public List<VolumeComponent> componentsDefaultStateList; //Field offset: 0x0

	}

	[CompilerGenerated]
	[Token(Token = "0x20000E4")]
	private sealed class <>c__DisplayClass60_1
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002DF")]
		public VolumeComponent profileComponent; //Field offset: 0x10

		[Address(RVA = "0x18FEB80", Offset = "0x18FEB80", Length = "0x8")]
		[Token(Token = "0x600079A")]
		public <>c__DisplayClass60_1() { }

		[Address(RVA = "0x18FECFC", Offset = "0x18FECFC", Length = "0x70")]
		[Token(Token = "0x600079B")]
		internal bool <EvaluateVolumeDefaultState>b__1(VolumeComponent x) { }

	}

	[Token(Token = "0x40002C9")]
	private static readonly ProfilerMarker k_ProfilerMarkerUpdate; //Field offset: 0x0
	[Token(Token = "0x40002CA")]
	private static readonly ProfilerMarker k_ProfilerMarkerReplaceData; //Field offset: 0x8
	[Token(Token = "0x40002CB")]
	private static readonly ProfilerMarker k_ProfilerMarkerEvaluateVolumeDefaultState; //Field offset: 0x10
	[Token(Token = "0x40002CC")]
	private static readonly Lazy<VolumeManager> s_Instance; //Field offset: 0x18
	[Token(Token = "0x40002CE")]
	private static readonly Dictionary<Type, List`1<ValueTuple`2<String, Type>>> s_SupportedVolumeComponentsForRenderPipeline; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002CD")]
	private VolumeStack <stack>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002CF")]
	private Type[] m_BaseComponentTypeArray; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002D0")]
	private VolumeProfile <globalDefaultProfile>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002D1")]
	private VolumeProfile <qualityDefaultProfile>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002D2")]
	private ReadOnlyCollection<VolumeProfile> <customDefaultProfiles>k__BackingField; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002D3")]
	private readonly VolumeCollection m_VolumeCollection; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002D4")]
	private VolumeComponent[] m_ComponentsDefaultState; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002D5")]
	internal VolumeParameter[] m_ParametersDefaultState; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002D6")]
	private readonly List<Collider> m_TempColliders; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40002D7")]
	private VolumeStack m_DefaultStack; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40002D8")]
	private readonly List<VolumeStack> m_CreatedVolumeStacks; //Field offset: 0x60
	[CompilerGenerated]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40002D9")]
	private bool <isInitialized>k__BackingField; //Field offset: 0x68

	[Token(Token = "0x170000D2")]
	public internal Type[] baseComponentTypeArray
	{
		[Address(RVA = "0x18FB70C", Offset = "0x18FB70C", Length = "0x5C")]
		[Token(Token = "0x6000767")]
		 get { } //Length: 92
		[Address(RVA = "0x18FC1A4", Offset = "0x18FC1A4", Length = "0x8")]
		[Token(Token = "0x6000768")]
		internal set { } //Length: 8
	}

	[Obsolete("Please use baseComponentTypeArray instead.")]
	[Token(Token = "0x170000D1")]
	public IEnumerable<Type> baseComponentTypes
	{
		[Address(RVA = "0x18FB708", Offset = "0x18FB708", Length = "0x4")]
		[Token(Token = "0x6000764")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170000D5")]
	public private ReadOnlyCollection<VolumeProfile> customDefaultProfiles
	{
		[Address(RVA = "0x18FC1CC", Offset = "0x18FC1CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600076D")]
		 get { } //Length: 8
		[Address(RVA = "0x18FC1D4", Offset = "0x18FC1D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600076E")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170000D3")]
	public private VolumeProfile globalDefaultProfile
	{
		[Address(RVA = "0x18FC1AC", Offset = "0x18FC1AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000769")]
		 get { } //Length: 8
		[Address(RVA = "0x18FC1B4", Offset = "0x18FC1B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600076A")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170000CF")]
	public static VolumeManager instance
	{
		[Address(RVA = "0x18FB674", Offset = "0x18FB674", Length = "0x84")]
		[Token(Token = "0x6000761")]
		 get { } //Length: 132
	}

	[Token(Token = "0x170000D6")]
	public private bool isInitialized
	{
		[Address(RVA = "0x18FC3EC", Offset = "0x18FC3EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000771")]
		 get { } //Length: 8
		[Address(RVA = "0x18FC3F4", Offset = "0x18FC3F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000772")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170000D4")]
	public private VolumeProfile qualityDefaultProfile
	{
		[Address(RVA = "0x18FC1BC", Offset = "0x18FC1BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600076B")]
		 get { } //Length: 8
		[Address(RVA = "0x18FC1C4", Offset = "0x18FC1C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600076C")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170000D0")]
	public VolumeStack stack
	{
		[Address(RVA = "0x18FB6F8", Offset = "0x18FB6F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000762")]
		 get { } //Length: 8
		[Address(RVA = "0x18FB700", Offset = "0x18FB700", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000763")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x18FE968", Offset = "0x18FE968", Length = "0x218")]
	[Token(Token = "0x6000792")]
	private static VolumeManager() { }

	[Address(RVA = "0x18FC2F8", Offset = "0x18FC2F8", Length = "0xF4")]
	[Token(Token = "0x6000770")]
	internal VolumeManager() { }

	[Address(RVA = "0x18FD8AC", Offset = "0x18FD8AC", Length = "0x1EC")]
	[CompilerGenerated]
	[Token(Token = "0x6000793")]
	internal static void <EvaluateVolumeDefaultState>g__ApplyDefaultProfile|60_0(VolumeProfile profile, ref <>c__DisplayClass60_0 unnamed_param_1) { }

	[Address(RVA = "0x18FBE2C", Offset = "0x18FBE2C", Length = "0x378")]
	[Token(Token = "0x6000766")]
	private List<ValueTuple`2<String, Type>> BuildVolumeComponentDisplayList(Type[] types) { }

	[Address(RVA = "0x18FDDE4", Offset = "0x18FDDE4", Length = "0x90")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x600078A")]
	public void CheckDefaultVolumeState() { }

	[Address(RVA = "0x18FDE74", Offset = "0x18FDE74", Length = "0x398")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x600078B")]
	public void CheckStack(VolumeStack stack) { }

	[Address(RVA = "0x18FE20C", Offset = "0x18FE20C", Length = "0x54")]
	[Token(Token = "0x600078C")]
	private bool CheckUpdateRequired(VolumeStack stack) { }

	[Address(RVA = "0x18FD678", Offset = "0x18FD678", Length = "0x58")]
	[Token(Token = "0x600077B")]
	public VolumeStack CreateStack() { }

	[Address(RVA = "0x18FCE28", Offset = "0x18FCE28", Length = "0x98")]
	[Token(Token = "0x600077C")]
	private VolumeStack CreateStackInternal() { }

	[Address(RVA = "0x18FCEC0", Offset = "0x18FCEC0", Length = "0x234")]
	[Token(Token = "0x6000775")]
	public void Deinitialize() { }

	[Address(RVA = "0x18FD0F4", Offset = "0x18FD0F4", Length = "0x68")]
	[Token(Token = "0x600077E")]
	public void DestroyStack(VolumeStack stack) { }

	[Address(RVA = "0x18FC58C", Offset = "0x18FC58C", Length = "0x89C")]
	[Token(Token = "0x6000782")]
	private void EvaluateVolumeDefaultState() { }

	[Address(RVA = "0x18FB70C", Offset = "0x18FB70C", Length = "0x5C")]
	[Token(Token = "0x6000767")]
	public Type[] get_baseComponentTypeArray() { }

	[Address(RVA = "0x18FB708", Offset = "0x18FB708", Length = "0x4")]
	[Token(Token = "0x6000764")]
	public IEnumerable<Type> get_baseComponentTypes() { }

	[Address(RVA = "0x18FC1CC", Offset = "0x18FC1CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600076D")]
	public ReadOnlyCollection<VolumeProfile> get_customDefaultProfiles() { }

	[Address(RVA = "0x18FC1AC", Offset = "0x18FC1AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000769")]
	public VolumeProfile get_globalDefaultProfile() { }

	[Address(RVA = "0x18FB674", Offset = "0x18FB674", Length = "0x84")]
	[Token(Token = "0x6000761")]
	public static VolumeManager get_instance() { }

	[Address(RVA = "0x18FC3EC", Offset = "0x18FC3EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000771")]
	public bool get_isInitialized() { }

	[Address(RVA = "0x18FC1BC", Offset = "0x18FC1BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600076B")]
	public VolumeProfile get_qualityDefaultProfile() { }

	[Address(RVA = "0x18FB6F8", Offset = "0x18FB6F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000762")]
	public VolumeStack get_stack() { }

	[Address(RVA = "0x18FC1DC", Offset = "0x18FC1DC", Length = "0x11C")]
	[Token(Token = "0x600076F")]
	public VolumeComponent GetVolumeComponentDefaultState(Type volumeComponentType) { }

	[Address(RVA = "0x18FB768", Offset = "0x18FB768", Length = "0x220")]
	[Token(Token = "0x6000765")]
	internal List<ValueTuple`2<String, Type>> GetVolumeComponentsForDisplay(Type currentPipelineAssetType) { }

	[Address(RVA = "0x18FE82C", Offset = "0x18FE82C", Length = "0x134")]
	[Token(Token = "0x600078F")]
	public Volume[] GetVolumes(LayerMask layerMask) { }

	[Address(RVA = "0x18FE810", Offset = "0x18FE810", Length = "0x1C")]
	[Token(Token = "0x6000790")]
	private List<Volume> GrabVolumes(LayerMask mask) { }

	[Address(RVA = "0x18FC3FC", Offset = "0x18FC3FC", Length = "0x80")]
	[Token(Token = "0x6000773")]
	public void Initialize(VolumeProfile globalDefaultVolumeProfile = null, VolumeProfile qualityDefaultVolumeProfile = null) { }

	[Address(RVA = "0x18FC47C", Offset = "0x18FC47C", Length = "0x48")]
	[Token(Token = "0x6000774")]
	internal void InitializeInternal(VolumeProfile globalDefaultVolumeProfile = null, VolumeProfile qualityDefaultVolumeProfile = null) { }

	[Address(RVA = "0x18FC4C4", Offset = "0x18FC4C4", Length = "0xC8")]
	[Token(Token = "0x6000781")]
	internal void InitializeVolumeComponents() { }

	[Address(RVA = "0xF5FA14", Offset = "0xF5FA14", Length = "0x48")]
	[Token(Token = "0x6000785")]
	public bool IsComponentActiveInMask(LayerMask layerMask) { }

	[Address(RVA = "0x18FD6DC", Offset = "0x18FD6DC", Length = "0x1D0")]
	[Token(Token = "0x600077F")]
	private bool IsSupportedByObsoleteVolumeComponentMenuForRenderPipeline(Type t, Type pipelineAssetType) { }

	[Address(RVA = "0x18FE960", Offset = "0x18FE960", Length = "0x8")]
	[Token(Token = "0x6000791")]
	private static bool IsVolumeRenderedByCamera(Volume volume, Camera camera) { }

	[Address(RVA = "0x18FB988", Offset = "0x18FB988", Length = "0x4A4")]
	[Token(Token = "0x6000780")]
	internal void LoadBaseTypes(Type pipelineAssetType) { }

	[Address(RVA = "0x18FD3D8", Offset = "0x18FD3D8", Length = "0x2A0")]
	[Token(Token = "0x600077A")]
	public void OnVolumeComponentChanged(VolumeComponent component) { }

	[Address(RVA = "0x18FD2F4", Offset = "0x18FD2F4", Length = "0xE4")]
	[Token(Token = "0x6000779")]
	public void OnVolumeProfileChanged(VolumeProfile profile) { }

	[Address(RVA = "0x18FDAC8", Offset = "0x18FDAC8", Length = "0x13C")]
	[Token(Token = "0x6000788")]
	private void OverrideData(VolumeStack stack, List<VolumeComponent> components, float interpFactor) { }

	[Address(RVA = "0x18FB12C", Offset = "0x18FB12C", Length = "0x254")]
	[Obsolete("Please use the Register without a given layer index #from(6000.0)", False)]
	[Token(Token = "0x600075F")]
	public void Register(Volume volume, int layer) { }

	[Address(RVA = "0x18FB380", Offset = "0x18FB380", Length = "0x50")]
	[Token(Token = "0x6000783")]
	public void Register(Volume volume) { }

	[Address(RVA = "0x18FDC04", Offset = "0x18FDC04", Length = "0x1E0")]
	[Token(Token = "0x6000789")]
	internal void ReplaceData(VolumeStack stack) { }

	[Address(RVA = "0x18FD6D0", Offset = "0x18FD6D0", Length = "0xC")]
	[Token(Token = "0x600077D")]
	public void ResetMainStack() { }

	[Address(RVA = "0x18FC1A4", Offset = "0x18FC1A4", Length = "0x8")]
	[Token(Token = "0x6000768")]
	internal void set_baseComponentTypeArray(Type[] value) { }

	[Address(RVA = "0x18FC1D4", Offset = "0x18FC1D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600076E")]
	private void set_customDefaultProfiles(ReadOnlyCollection<VolumeProfile> value) { }

	[Address(RVA = "0x18FC1B4", Offset = "0x18FC1B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600076A")]
	private void set_globalDefaultProfile(VolumeProfile value) { }

	[Address(RVA = "0x18FC3F4", Offset = "0x18FC3F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000772")]
	private void set_isInitialized(bool value) { }

	[Address(RVA = "0x18FC1C4", Offset = "0x18FC1C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600076C")]
	private void set_qualityDefaultProfile(VolumeProfile value) { }

	[Address(RVA = "0x18FB700", Offset = "0x18FB700", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000763")]
	public void set_stack(VolumeStack value) { }

	[Address(RVA = "0x18FD16C", Offset = "0x18FD16C", Length = "0x188")]
	[Token(Token = "0x6000778")]
	public void SetCustomDefaultProfiles(List<VolumeProfile> profiles) { }

	[Address(RVA = "0x18FD15C", Offset = "0x18FD15C", Length = "0x8")]
	[Token(Token = "0x6000776")]
	public void SetGlobalDefaultProfile(VolumeProfile profile) { }

	[Address(RVA = "0x18FDA98", Offset = "0x18FDA98", Length = "0x18")]
	[Token(Token = "0x6000786")]
	internal void SetLayerDirty(int layer) { }

	[Address(RVA = "0x18FD164", Offset = "0x18FD164", Length = "0x8")]
	[Token(Token = "0x6000777")]
	public void SetQualityDefaultProfile(VolumeProfile profile) { }

	[Address(RVA = "0x18FB624", Offset = "0x18FB624", Length = "0x50")]
	[Token(Token = "0x6000784")]
	public void Unregister(Volume volume) { }

	[Address(RVA = "0x18FB3D0", Offset = "0x18FB3D0", Length = "0x254")]
	[Obsolete("Please use the Register without a given layer index #from(6000.0)", False)]
	[Token(Token = "0x6000760")]
	public void Unregister(Volume volume, int layer) { }

	[Address(RVA = "0x18FE260", Offset = "0x18FE260", Length = "0x14")]
	[Token(Token = "0x600078D")]
	public void Update(Transform trigger, LayerMask layerMask) { }

	[Address(RVA = "0x18FE274", Offset = "0x18FE274", Length = "0x59C")]
	[Token(Token = "0x600078E")]
	public void Update(VolumeStack stack, Transform trigger, LayerMask layerMask) { }

	[Address(RVA = "0x18FDAB0", Offset = "0x18FDAB0", Length = "0x18")]
	[Token(Token = "0x6000787")]
	internal void UpdateVolumeLayer(Volume volume, int prevLayer, int newLayer) { }

}

