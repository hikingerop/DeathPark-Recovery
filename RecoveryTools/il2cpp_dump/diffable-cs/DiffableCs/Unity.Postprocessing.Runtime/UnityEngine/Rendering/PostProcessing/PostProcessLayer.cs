namespace UnityEngine.Rendering.PostProcessing;

[AddComponentMenu("Rendering/Post-process Layer", 1000)]
[DisallowMultipleComponent]
[ExecuteAlways]
[ImageEffectAllowedInSceneView]
[RequireComponent(typeof(Camera))]
[Token(Token = "0x2000067")]
public sealed class PostProcessLayer : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x200006A")]
	private sealed class <>c
	{
		[Token(Token = "0x40001C5")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40001C6")]
		public static Func<KeyValuePair`2<Type, PostProcessBundle>, PostProcessBundle> <>9__54_1; //Field offset: 0x8

		[Address(RVA = "0x17CAA70", Offset = "0x17CAA70", Length = "0x5C")]
		[Token(Token = "0x6000150")]
		private static <>c() { }

		[Address(RVA = "0x17CAACC", Offset = "0x17CAACC", Length = "0x8")]
		[Token(Token = "0x6000151")]
		public <>c() { }

		[Address(RVA = "0x17CAAD4", Offset = "0x17CAAD4", Length = "0xBC")]
		[Token(Token = "0x6000152")]
		internal PostProcessBundle <UpdateBundleSortList>b__54_1(KeyValuePair<Type, PostProcessBundle> kvp) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200006B")]
	private sealed class <>c__DisplayClass54_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001C7")]
		public PostProcessEvent evt; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001C8")]
		public List<PostProcessBundle> effects; //Field offset: 0x18

		[Address(RVA = "0x17C495C", Offset = "0x17C495C", Length = "0x8")]
		[Token(Token = "0x6000153")]
		public <>c__DisplayClass54_0() { }

		[Address(RVA = "0x17CAB90", Offset = "0x17CAB90", Length = "0x17C")]
		[Token(Token = "0x6000154")]
		internal bool <UpdateBundleSortList>b__0(KeyValuePair<Type, PostProcessBundle> kvp) { }

		[Address(RVA = "0x17CAD0C", Offset = "0x17CAD0C", Length = "0xEC")]
		[Token(Token = "0x6000155")]
		internal bool <UpdateBundleSortList>b__2(SerializedBundleRef x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200006C")]
	private sealed class <>c__DisplayClass54_1
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001C9")]
		public string searchStr; //Field offset: 0x10

		[Address(RVA = "0x17CADF8", Offset = "0x17CADF8", Length = "0x8")]
		[Token(Token = "0x6000156")]
		public <>c__DisplayClass54_1() { }

		[Address(RVA = "0x17CAE00", Offset = "0x17CAE00", Length = "0x44")]
		[Token(Token = "0x6000157")]
		internal bool <UpdateBundleSortList>b__3(PostProcessBundle b) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200006D")]
	private sealed class <>c__DisplayClass54_2
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001CA")]
		public string typeName; //Field offset: 0x10

		[Address(RVA = "0x17C4964", Offset = "0x17C4964", Length = "0x8")]
		[Token(Token = "0x6000158")]
		public <>c__DisplayClass54_2() { }

		[Address(RVA = "0x17CAE44", Offset = "0x17CAE44", Length = "0x20")]
		[Token(Token = "0x6000159")]
		internal bool <UpdateBundleSortList>b__4(SerializedBundleRef b) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200006E")]
	private sealed class <>c__DisplayClass54_3
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001CB")]
		public string typeName; //Field offset: 0x10

		[Address(RVA = "0x17C4974", Offset = "0x17C4974", Length = "0x8")]
		[Token(Token = "0x600015A")]
		public <>c__DisplayClass54_3() { }

		[Address(RVA = "0x17CAE64", Offset = "0x17CAE64", Length = "0x44")]
		[Token(Token = "0x600015B")]
		internal bool <UpdateBundleSortList>b__5(PostProcessBundle b) { }

	}

	[Token(Token = "0x2000068")]
	internal enum Antialiasing
	{
		None = 0,
		FastApproximateAntialiasing = 1,
		SubpixelMorphologicalAntialiasing = 2,
		TemporalAntialiasing = 3,
	}

	[Token(Token = "0x2000069")]
	internal sealed class SerializedBundleRef
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001C3")]
		public string assemblyQualifiedName; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001C4")]
		public PostProcessBundle bundle; //Field offset: 0x18

		[Address(RVA = "0x17C496C", Offset = "0x17C496C", Length = "0x8")]
		[Token(Token = "0x600014F")]
		public SerializedBundleRef() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000199")]
	public Transform volumeTrigger; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400019A")]
	public LayerMask volumeLayer; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400019B")]
	public bool stopNaNPropagation; //Field offset: 0x2C
	[FieldOffset(Offset = "0x2D")]
	[Token(Token = "0x400019C")]
	public bool finalBlitToCameraTarget; //Field offset: 0x2D
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400019D")]
	public Antialiasing antialiasingMode; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400019E")]
	public TemporalAntialiasing temporalAntialiasing; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400019F")]
	public SubpixelMorphologicalAntialiasing subpixelMorphologicalAntialiasing; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40001A0")]
	public FastApproximateAntialiasing fastApproximateAntialiasing; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40001A1")]
	public Fog fog; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40001A2")]
	private Dithering dithering; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40001A3")]
	public PostProcessDebugLayer debugLayer; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x40001A4")]
	private PostProcessResources m_Resources; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40001A5")]
	private PostProcessResources m_OldResources; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Preserve]
	[SerializeField]
	[Token(Token = "0x40001A6")]
	private bool m_ShowToolkit; //Field offset: 0x78
	[FieldOffset(Offset = "0x79")]
	[Preserve]
	[SerializeField]
	[Token(Token = "0x40001A7")]
	private bool m_ShowCustomSorter; //Field offset: 0x79
	[FieldOffset(Offset = "0x7A")]
	[Token(Token = "0x40001A8")]
	public bool breakBeforeColorGrading; //Field offset: 0x7A
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	[Token(Token = "0x40001A9")]
	private List<SerializedBundleRef> m_BeforeTransparentBundles; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	[Token(Token = "0x40001AA")]
	private List<SerializedBundleRef> m_BeforeStackBundles; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	[Token(Token = "0x40001AB")]
	private List<SerializedBundleRef> m_AfterStackBundles; //Field offset: 0x90
	[CompilerGenerated]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40001AC")]
	private Dictionary<PostProcessEvent, List`1<SerializedBundleRef>> <sortedBundles>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40001AD")]
	private DepthTextureMode <cameraDepthFlags>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x40001AE")]
	private bool <haveBundlesBeenInited>k__BackingField; //Field offset: 0xA4
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40001AF")]
	private Dictionary<Type, PostProcessBundle> m_Bundles; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40001B0")]
	private PropertySheetFactory m_PropertySheetFactory; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40001B1")]
	private CommandBuffer m_LegacyCmdBufferBeforeReflections; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40001B2")]
	private CommandBuffer m_LegacyCmdBufferBeforeLighting; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40001B3")]
	private CommandBuffer m_LegacyCmdBufferOpaque; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40001B4")]
	private CommandBuffer m_LegacyCmdBuffer; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x40001B5")]
	private Camera m_Camera; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x40001B6")]
	private PostProcessRenderContext m_CurrentContext; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40001B7")]
	private LogHistogram m_LogHistogram; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x40001B8")]
	private bool m_SettingsUpdateNeeded; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF1")]
	[Token(Token = "0x40001B9")]
	private bool m_IsRenderingInSceneView; //Field offset: 0xF1
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40001BA")]
	private TargetPool m_TargetPool; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40001BB")]
	private bool m_NaNKilled; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x40001BC")]
	private readonly List<PostProcessEffectRenderer> m_ActiveEffects; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x40001BD")]
	private readonly List<RenderTargetIdentifier> m_Targets; //Field offset: 0x110

	[Token(Token = "0x1700000C")]
	public private DepthTextureMode cameraDepthFlags
	{
		[Address(RVA = "0x17C3558", Offset = "0x17C3558", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000126")]
		 get { } //Length: 8
		[Address(RVA = "0x17C3560", Offset = "0x17C3560", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000127")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700000D")]
	public private bool haveBundlesBeenInited
	{
		[Address(RVA = "0x17C3568", Offset = "0x17C3568", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000128")]
		 get { } //Length: 8
		[Address(RVA = "0x17C3570", Offset = "0x17C3570", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000129")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700000B")]
	public private Dictionary<PostProcessEvent, List`1<SerializedBundleRef>> sortedBundles
	{
		[Address(RVA = "0x17C3548", Offset = "0x17C3548", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000124")]
		 get { } //Length: 8
		[Address(RVA = "0x17C3550", Offset = "0x17C3550", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000125")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x17CA9A0", Offset = "0x17CA9A0", Length = "0xD0")]
	[Token(Token = "0x600014E")]
	public PostProcessLayer() { }

	[Address(RVA = "0x17C9FBC", Offset = "0x17C9FBC", Length = "0x98")]
	[Token(Token = "0x6000149")]
	private void ApplyDefaultFlip(MaterialPropertyBlock properties) { }

	[Address(RVA = "0x17C9F18", Offset = "0x17C9F18", Length = "0xA4")]
	[Token(Token = "0x6000148")]
	private void ApplyFlip(PostProcessRenderContext context, MaterialPropertyBlock properties) { }

	[Address(RVA = "0x17C70F0", Offset = "0x17C70F0", Length = "0x100")]
	[Token(Token = "0x600013C")]
	public void BakeMSVOMap(CommandBuffer cmd, Camera camera, RenderTargetIdentifier destination, Nullable<RenderTargetIdentifier> depthMap, bool invert, bool isMSAA = false) { }

	[Address(RVA = "0x17C5114", Offset = "0x17C5114", Length = "0xAB4")]
	[Token(Token = "0x6000137")]
	private void BuildCommandBuffers() { }

	[Address(RVA = "0x17C3F60", Offset = "0x17C3F60", Length = "0x9C")]
	[Token(Token = "0x600012C")]
	private bool DynamicResolutionAllowsFinalBlitToCameraTarget() { }

	[Address(RVA = "0x17C3558", Offset = "0x17C3558", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000126")]
	public DepthTextureMode get_cameraDepthFlags() { }

	[Address(RVA = "0x17C3568", Offset = "0x17C3568", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000128")]
	public bool get_haveBundlesBeenInited() { }

	[Address(RVA = "0x17C3548", Offset = "0x17C3548", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000124")]
	public Dictionary<PostProcessEvent, List`1<SerializedBundleRef>> get_sortedBundles() { }

	[Address(RVA = "0xF47550", Offset = "0xF47550", Length = "0x64")]
	[Token(Token = "0x6000139")]
	public PostProcessBundle GetBundle() { }

	[Address(RVA = "0x17C7084", Offset = "0x17C7084", Length = "0x6C")]
	[Token(Token = "0x600013A")]
	public PostProcessBundle GetBundle(Type settingsType) { }

	[Address(RVA = "0xF475B4", Offset = "0xF475B4", Length = "0x4C")]
	[Token(Token = "0x600013B")]
	public T GetSettings() { }

	[Address(RVA = "0x17C7B3C", Offset = "0x17C7B3C", Length = "0x284")]
	[Token(Token = "0x6000141")]
	public bool HasActiveEffects(PostProcessEvent evt, PostProcessRenderContext context) { }

	[Address(RVA = "0x17C6278", Offset = "0x17C6278", Length = "0xC")]
	[Token(Token = "0x6000140")]
	public bool HasOpaqueOnlyEffects(PostProcessRenderContext context) { }

	[Address(RVA = "0x17C3698", Offset = "0x17C3698", Length = "0x15C")]
	[Token(Token = "0x600012E")]
	public void Init(PostProcessResources resources) { }

	[Address(RVA = "0x17C37F4", Offset = "0x17C37F4", Length = "0x464")]
	[Token(Token = "0x600012F")]
	public void InitBundles() { }

	[Address(RVA = "0x17C3D6C", Offset = "0x17C3D6C", Length = "0x1EC")]
	[Token(Token = "0x600012B")]
	private void InitLegacy() { }

	[Address(RVA = "0x17C497C", Offset = "0x17C497C", Length = "0x304")]
	[Token(Token = "0x6000131")]
	private void OnDisable() { }

	[Address(RVA = "0x17C3578", Offset = "0x17C3578", Length = "0x120")]
	[Token(Token = "0x600012A")]
	private void OnEnable() { }

	[Address(RVA = "0x17C6FD8", Offset = "0x17C6FD8", Length = "0xAC")]
	[Token(Token = "0x6000138")]
	private void OnPostRender() { }

	[Address(RVA = "0x17C4EAC", Offset = "0x17C4EAC", Length = "0x234")]
	[Token(Token = "0x6000133")]
	private void OnPreCull() { }

	[Address(RVA = "0x17C5BC8", Offset = "0x17C5BC8", Length = "0x84")]
	[Token(Token = "0x6000134")]
	private void OnPreRender() { }

	[Address(RVA = "0x17C40B8", Offset = "0x17C40B8", Length = "0xAC")]
	[ImageEffectUsesCommandBuffer]
	[Token(Token = "0x600012D")]
	private void OnRenderImage(RenderTexture src, RenderTexture dst) { }

	[Address(RVA = "0x17C71F0", Offset = "0x17C71F0", Length = "0x310")]
	[Token(Token = "0x600013D")]
	internal void OverrideSettings(List<PostProcessEffectSettings> baseSettings, float interpFactor) { }

	[Address(RVA = "0x17C6650", Offset = "0x17C6650", Length = "0x988")]
	[Token(Token = "0x6000145")]
	public void Render(PostProcessRenderContext context) { }

	[Address(RVA = "0x17C9154", Offset = "0x17C9154", Length = "0x704")]
	[Token(Token = "0x600014A")]
	private int RenderBuiltins(PostProcessRenderContext context, bool isFinalPass, int releaseTargetAfterUse = -1, int eye = -1) { }

	[Address(RVA = "0xF47600", Offset = "0xF47600", Length = "0x194")]
	[Token(Token = "0x600014C")]
	private int RenderEffect(PostProcessRenderContext context, bool useTempTarget = false) { }

	[Address(RVA = "0x17C9858", Offset = "0x17C9858", Length = "0x6C0")]
	[Token(Token = "0x600014B")]
	private void RenderFinalPass(PostProcessRenderContext context, int releaseTargetAfterUse = -1, int eye = -1) { }

	[Address(RVA = "0x17C8FDC", Offset = "0x17C8FDC", Length = "0x178")]
	[Token(Token = "0x6000146")]
	private int RenderInjectionPoint(PostProcessEvent evt, PostProcessRenderContext context, string marker, int releaseTargetAfterUse = -1) { }

	[Address(RVA = "0x17C856C", Offset = "0x17C856C", Length = "0x4AC")]
	[Token(Token = "0x6000147")]
	private void RenderList(List<SerializedBundleRef> list, PostProcessRenderContext context, string marker) { }

	[Address(RVA = "0x17C6554", Offset = "0x17C6554", Length = "0xFC")]
	[Token(Token = "0x6000144")]
	public void RenderOpaqueOnly(PostProcessRenderContext context) { }

	[Address(RVA = "0x17C5C4C", Offset = "0x17C5C4C", Length = "0x8")]
	[Token(Token = "0x6000135")]
	private static bool RequiresInitialBlit(Camera camera, PostProcessRenderContext context) { }

	[Address(RVA = "0x17C4E90", Offset = "0x17C4E90", Length = "0x1C")]
	[Token(Token = "0x6000132")]
	private void Reset() { }

	[Address(RVA = "0x17C78D0", Offset = "0x17C78D0", Length = "0x26C")]
	[Token(Token = "0x600013F")]
	public void ResetHistory() { }

	[Address(RVA = "0x17C3560", Offset = "0x17C3560", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000127")]
	private void set_cameraDepthFlags(DepthTextureMode value) { }

	[Address(RVA = "0x17C3570", Offset = "0x17C3570", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000129")]
	private void set_haveBundlesBeenInited(bool value) { }

	[Address(RVA = "0x17C3550", Offset = "0x17C3550", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000125")]
	private void set_sortedBundles(Dictionary<PostProcessEvent, List`1<SerializedBundleRef>> value) { }

	[Address(RVA = "0x17C7500", Offset = "0x17C7500", Length = "0x3D0")]
	[Token(Token = "0x600013E")]
	private void SetLegacyCameraFlags(PostProcessRenderContext context) { }

	[Address(RVA = "0x17C6024", Offset = "0x17C6024", Length = "0x150")]
	[Token(Token = "0x6000142")]
	private void SetupContext(PostProcessRenderContext context) { }

	[Address(RVA = "0x17CA230", Offset = "0x17CA230", Length = "0x9C")]
	[Token(Token = "0x600014D")]
	private bool ShouldGenerateLogHistogram(PostProcessRenderContext context) { }

	[Address(RVA = "0x17C41D8", Offset = "0x17C41D8", Length = "0x784")]
	[Token(Token = "0x6000130")]
	private void UpdateBundleSortList(List<SerializedBundleRef> sortedList, PostProcessEvent evt) { }

	[Address(RVA = "0x17C5C54", Offset = "0x17C5C54", Length = "0x108")]
	[Token(Token = "0x6000136")]
	private void UpdateSrcDstForOpaqueOnly(ref int src, ref int dst, PostProcessRenderContext context, RenderTargetIdentifier cameraTarget, int opaqueOnlyEffectsRemaining) { }

	[Address(RVA = "0x17C6174", Offset = "0x17C6174", Length = "0x100")]
	[Token(Token = "0x6000143")]
	public void UpdateVolumeSystem(Camera cam, CommandBuffer cmd) { }

}

