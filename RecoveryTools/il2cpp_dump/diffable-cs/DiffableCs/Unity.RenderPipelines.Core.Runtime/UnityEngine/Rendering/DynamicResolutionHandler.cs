namespace UnityEngine.Rendering;

[Token(Token = "0x2000045")]
public class DynamicResolutionHandler
{
	[Token(Token = "0x2000046")]
	private struct ScalerContainer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F4")]
		public DynamicResScalePolicyType type; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000F5")]
		public PerformDynamicRes method; //Field offset: 0x8

	}

	[Token(Token = "0x2000047")]
	internal enum UpsamplerScheduleType
	{
		BeforePost = 0,
		AfterDepthOfField = 1,
		AfterPost = 2,
	}

	[Token(Token = "0x40000EA")]
	private const int CameraDictionaryMaxcCapacity = 32; //Field offset: 0x0
	[Token(Token = "0x40000E2")]
	private static DynamicResScalerSlot s_ActiveScalerSlot; //Field offset: 0x0
	[Token(Token = "0x40000E3")]
	private static ScalerContainer[] s_ScalerContainers; //Field offset: 0x8
	[Token(Token = "0x40000E6")]
	private static Dictionary<Int32, DynamicResUpscaleFilter> s_CameraUpscaleFilters; //Field offset: 0x10
	[Token(Token = "0x40000EC")]
	private static Dictionary<Int32, DynamicResolutionHandler> s_CameraInstances; //Field offset: 0x18
	[Token(Token = "0x40000ED")]
	private static DynamicResolutionHandler s_DefaultInstance; //Field offset: 0x20
	[Token(Token = "0x40000EE")]
	private static int s_ActiveCameraId; //Field offset: 0x28
	[Token(Token = "0x40000EF")]
	private static DynamicResolutionHandler s_ActiveInstance; //Field offset: 0x30
	[Token(Token = "0x40000F0")]
	private static bool s_ActiveInstanceDirty; //Field offset: 0x38
	[Token(Token = "0x40000F1")]
	private static float s_GlobalHwFraction; //Field offset: 0x3C
	[Token(Token = "0x40000F2")]
	private static bool s_GlobalHwUpresActive; //Field offset: 0x40
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000D5")]
	private bool m_Enabled; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x40000D6")]
	private bool m_UseMipBias; //Field offset: 0x11
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40000D7")]
	private float m_MinScreenFraction; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000D8")]
	private float m_MaxScreenFraction; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40000D9")]
	private float m_CurrentFraction; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000DA")]
	private bool m_ForcingRes; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x40000DB")]
	private bool m_CurrentCameraRequest; //Field offset: 0x21
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40000DC")]
	private float m_PrevFraction; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000DD")]
	private bool m_ForceSoftwareFallback; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x40000DE")]
	private bool m_RunUpscalerFilterOnFullResolution; //Field offset: 0x29
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40000DF")]
	private float m_PrevHWScaleWidth; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000E0")]
	private float m_PrevHWScaleHeight; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40000E1")]
	private Vector2Int m_LastScaledSize; //Field offset: 0x34
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40000E4")]
	private Vector2Int cachedOriginalSize; //Field offset: 0x3C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40000E5")]
	private DynamicResUpscaleFilter <filter>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000E7")]
	private Vector2Int <finalViewport>k__BackingField; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000E8")]
	private DynamicResolutionType type; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000E9")]
	private GlobalDynamicResolutionSettings m_CachedSettings; //Field offset: 0x58
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40000EB")]
	private WeakReference m_OwnerCameraWeakRef; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40000F3")]
	private UpsamplerScheduleType m_UpsamplerSchedule; //Field offset: 0xD0

	[Token(Token = "0x17000031")]
	public private DynamicResUpscaleFilter filter
	{
		[Address(RVA = "0x18E4010", Offset = "0x18E4010", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000456")]
		 get { } //Length: 8
		[Address(RVA = "0x18E4018", Offset = "0x18E4018", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000457")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000032")]
	public Vector2Int finalViewport
	{
		[Address(RVA = "0x18E4020", Offset = "0x18E4020", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000458")]
		 get { } //Length: 8
		[Address(RVA = "0x18E4028", Offset = "0x18E4028", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000459")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000034")]
	public bool forcingResolution
	{
		[Address(RVA = "0x18E4058", Offset = "0x18E4058", Length = "0x8")]
		[Token(Token = "0x600045C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000036")]
	public static DynamicResolutionHandler instance
	{
		[Address(RVA = "0x18E48F0", Offset = "0x18E48F0", Length = "0x58")]
		[Token(Token = "0x6000461")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000033")]
	public bool runUpscalerFilterOnFullResolution
	{
		[Address(RVA = "0x18E4038", Offset = "0x18E4038", Length = "0x20")]
		[Token(Token = "0x600045B")]
		 get { } //Length: 32
		[Address(RVA = "0x18E4030", Offset = "0x18E4030", Length = "0x8")]
		[Token(Token = "0x600045A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000035")]
	public UpsamplerScheduleType upsamplerSchedule
	{
		[Address(RVA = "0x18E48E8", Offset = "0x18E48E8", Length = "0x8")]
		[Token(Token = "0x6000460")]
		 get { } //Length: 8
		[Address(RVA = "0x18E48E0", Offset = "0x18E48E0", Length = "0x8")]
		[Token(Token = "0x600045F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x18E5874", Offset = "0x18E5874", Length = "0x1D4")]
	[Token(Token = "0x600047B")]
	private static DynamicResolutionHandler() { }

	[Address(RVA = "0x18E4864", Offset = "0x18E4864", Length = "0x7C")]
	[Token(Token = "0x6000462")]
	private DynamicResolutionHandler() { }

	[Address(RVA = "0x18E55EC", Offset = "0x18E55EC", Length = "0x28")]
	[Token(Token = "0x6000475")]
	public Vector2Int ApplyScalesOnSize(Vector2Int size) { }

	[Address(RVA = "0x18E5614", Offset = "0x18E5614", Length = "0x184")]
	[Token(Token = "0x6000476")]
	internal Vector2Int ApplyScalesOnSize(Vector2Int size, Vector2 scales) { }

	[Address(RVA = "0x18E4CA4", Offset = "0x18E4CA4", Length = "0x90")]
	[Token(Token = "0x6000466")]
	public float CalculateMipBias(Vector2Int inputResolution, Vector2Int outputResolution, bool forceApply = false) { }

	[Address(RVA = "0x18E4E9C", Offset = "0x18E4E9C", Length = "0x68")]
	[Token(Token = "0x600046A")]
	public static void ClearSelectedCamera() { }

	[Address(RVA = "0x18E4A4C", Offset = "0x18E4A4C", Length = "0x8")]
	[Token(Token = "0x6000463")]
	private static float DefaultDynamicResMethod() { }

	[Address(RVA = "0x18E5548", Offset = "0x18E5548", Length = "0x48")]
	[Token(Token = "0x6000472")]
	public bool DynamicResolutionEnabled() { }

	[Address(RVA = "0x18E4060", Offset = "0x18E4060", Length = "0x13C")]
	[Token(Token = "0x600045D")]
	private bool FlushScalableBufferManagerState() { }

	[Address(RVA = "0x18E5590", Offset = "0x18E5590", Length = "0xC")]
	[Token(Token = "0x6000473")]
	public void ForceSoftwareFallback() { }

	[Address(RVA = "0x18E4010", Offset = "0x18E4010", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000456")]
	public DynamicResUpscaleFilter get_filter() { }

	[Address(RVA = "0x18E4020", Offset = "0x18E4020", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000458")]
	public Vector2Int get_finalViewport() { }

	[Address(RVA = "0x18E4058", Offset = "0x18E4058", Length = "0x8")]
	[Token(Token = "0x600045C")]
	public bool get_forcingResolution() { }

	[Address(RVA = "0x18E48F0", Offset = "0x18E48F0", Length = "0x58")]
	[Token(Token = "0x6000461")]
	public static DynamicResolutionHandler get_instance() { }

	[Address(RVA = "0x18E4038", Offset = "0x18E4038", Length = "0x20")]
	[Token(Token = "0x600045B")]
	public bool get_runUpscalerFilterOnFullResolution() { }

	[Address(RVA = "0x18E48E8", Offset = "0x18E48E8", Length = "0x8")]
	[Token(Token = "0x6000460")]
	public UpsamplerScheduleType get_upsamplerSchedule() { }

	[Address(RVA = "0x18E5798", Offset = "0x18E5798", Length = "0x1C")]
	[Token(Token = "0x6000477")]
	public float GetCurrentScale() { }

	[Address(RVA = "0x18E57B4", Offset = "0x18E57B4", Length = "0x8")]
	[Token(Token = "0x6000478")]
	public Vector2Int GetLastScaledSize() { }

	[Address(RVA = "0x18E57C4", Offset = "0x18E57C4", Length = "0xB0")]
	[Token(Token = "0x600047A")]
	public float GetLowResMultiplier(float targetLowRes, float minimumThreshold) { }

	[Address(RVA = "0x18E57BC", Offset = "0x18E57BC", Length = "0x8")]
	[Token(Token = "0x6000479")]
	public float GetLowResMultiplier(float targetLowRes) { }

	[Address(RVA = "0x18E41CC", Offset = "0x18E41CC", Length = "0x698")]
	[Token(Token = "0x600045E")]
	private static DynamicResolutionHandler GetOrCreateDrsInstanceHandler(Camera camera) { }

	[Address(RVA = "0x18E4C30", Offset = "0x18E4C30", Length = "0x74")]
	[Token(Token = "0x6000465")]
	public Vector2 GetResolvedScale() { }

	[Address(RVA = "0x18E559C", Offset = "0x18E559C", Length = "0x50")]
	[Token(Token = "0x6000474")]
	public Vector2Int GetScaledSize(Vector2Int size) { }

	[Address(RVA = "0x18E419C", Offset = "0x18E419C", Length = "0x30")]
	[Token(Token = "0x6000470")]
	public bool HardwareDynamicResIsEnabled() { }

	[Address(RVA = "0x18E4A54", Offset = "0x18E4A54", Length = "0x1DC")]
	[Token(Token = "0x6000464")]
	private void ProcessSettings(GlobalDynamicResolutionSettings settings) { }

	[Address(RVA = "0x18E5528", Offset = "0x18E5528", Length = "0x20")]
	[Token(Token = "0x6000471")]
	public bool RequestsHardwareDynamicResolution() { }

	[Address(RVA = "0x18E3FD4", Offset = "0x18E3FD4", Length = "0x3C")]
	[Token(Token = "0x6000455")]
	private void Reset() { }

	[Address(RVA = "0x18E4018", Offset = "0x18E4018", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000457")]
	private void set_filter(DynamicResUpscaleFilter value) { }

	[Address(RVA = "0x18E4028", Offset = "0x18E4028", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000459")]
	public void set_finalViewport(Vector2Int value) { }

	[Address(RVA = "0x18E4030", Offset = "0x18E4030", Length = "0x8")]
	[Token(Token = "0x600045A")]
	public void set_runUpscalerFilterOnFullResolution(bool value) { }

	[Address(RVA = "0x18E48E0", Offset = "0x18E48E0", Length = "0x8")]
	[Token(Token = "0x600045F")]
	public void set_upsamplerSchedule(UpsamplerScheduleType value) { }

	[Address(RVA = "0x18E4E40", Offset = "0x18E4E40", Length = "0x5C")]
	[Token(Token = "0x6000469")]
	public static void SetActiveDynamicScalerSlot(DynamicResScalerSlot slot) { }

	[Address(RVA = "0x18E504C", Offset = "0x18E504C", Length = "0x8")]
	[Token(Token = "0x600046C")]
	public void SetCurrentCameraRequest(bool cameraRequest) { }

	[Address(RVA = "0x18E4D34", Offset = "0x18E4D34", Length = "0x84")]
	[Token(Token = "0x6000467")]
	public static void SetDynamicResScaler(PerformDynamicRes scaler, DynamicResScalePolicyType scalerType = 1) { }

	[Address(RVA = "0x18E4DB8", Offset = "0x18E4DB8", Length = "0x88")]
	[Token(Token = "0x6000468")]
	public static void SetSystemDynamicResScaler(PerformDynamicRes scaler, DynamicResScalePolicyType scalerType = 1) { }

	[Address(RVA = "0x18E4F04", Offset = "0x18E4F04", Length = "0x148")]
	[Token(Token = "0x600046B")]
	public static void SetUpscaleFilter(Camera camera, DynamicResUpscaleFilter filter) { }

	[Address(RVA = "0x18E54CC", Offset = "0x18E54CC", Length = "0x5C")]
	[Token(Token = "0x600046F")]
	public bool SoftwareDynamicResIsEnabled() { }

	[Address(RVA = "0x18E525C", Offset = "0x18E525C", Length = "0x270")]
	[Token(Token = "0x600046E")]
	public void Update(GlobalDynamicResolutionSettings settings, Action OnResolutionChange = null) { }

	[Address(RVA = "0x18E5054", Offset = "0x18E5054", Length = "0x208")]
	[Token(Token = "0x600046D")]
	public static void UpdateAndUseCamera(Camera camera, Nullable<GlobalDynamicResolutionSettings> settings = null, Action OnResolutionChange = null) { }

}

