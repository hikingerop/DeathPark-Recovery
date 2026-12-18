namespace UnityEngine.UIElements;

[HelpURL("UIE-Runtime-Panel-Settings")]
[Token(Token = "0x200025B")]
public class PanelSettings : ScriptableObject
{
	[Token(Token = "0x200025C")]
	private class RuntimePanelAccess
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400095A")]
		private readonly PanelSettings m_Settings; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400095B")]
		private BaseRuntimePanel m_RuntimePanel; //Field offset: 0x18

		[Token(Token = "0x1700031A")]
		internal bool isInitialized
		{
			[Address(RVA = "0x1C988D4", Offset = "0x1C988D4", Length = "0x10")]
			[Token(Token = "0x600109B")]
			internal get { } //Length: 16
		}

		[Token(Token = "0x1700031B")]
		internal BaseRuntimePanel panel
		{
			[Address(RVA = "0x1C98764", Offset = "0x1C98764", Length = "0x150")]
			[Token(Token = "0x600109C")]
			internal get { } //Length: 336
		}

		[Address(RVA = "0x1C989D4", Offset = "0x1C989D4", Length = "0x28")]
		[Token(Token = "0x600109A")]
		internal RuntimePanelAccess(PanelSettings settings) { }

		[Address(RVA = "0x1C9A0D4", Offset = "0x1C9A0D4", Length = "0xF8")]
		[Token(Token = "0x60010A2")]
		private BaseRuntimePanel CreateRelatedRuntimePanel() { }

		[Address(RVA = "0x1C98DCC", Offset = "0x1C98DCC", Length = "0x20")]
		[Token(Token = "0x600109D")]
		internal void DisposePanel() { }

		[Address(RVA = "0x1C9A37C", Offset = "0x1C9A37C", Length = "0x5C")]
		[Token(Token = "0x60010A3")]
		private void DisposeRelatedPanel() { }

		[Address(RVA = "0x1C988D4", Offset = "0x1C988D4", Length = "0x10")]
		[Token(Token = "0x600109B")]
		internal bool get_isInitialized() { }

		[Address(RVA = "0x1C98764", Offset = "0x1C98764", Length = "0x150")]
		[Token(Token = "0x600109C")]
		internal BaseRuntimePanel get_panel() { }

		[Address(RVA = "0x1C9A078", Offset = "0x1C9A078", Length = "0x5C")]
		[Token(Token = "0x60010A4")]
		internal void MarkPotentiallyEmpty() { }

		[Address(RVA = "0x1C98E44", Offset = "0x1C98E44", Length = "0x28")]
		[Token(Token = "0x60010A1")]
		internal void SetPanelChangeReceiver() { }

		[Address(RVA = "0x1C98628", Offset = "0x1C98628", Length = "0x28")]
		[Token(Token = "0x600109F")]
		internal void SetSortingPriority() { }

		[Address(RVA = "0x1C9868C", Offset = "0x1C9868C", Length = "0x24")]
		[Token(Token = "0x60010A0")]
		internal void SetTargetDisplay() { }

		[Address(RVA = "0x1C984DC", Offset = "0x1C984DC", Length = "0x24")]
		[Token(Token = "0x600109E")]
		internal void SetTargetTexture() { }

	}

	[Token(Token = "0x400092F")]
	private const int k_DefaultSortingOrder = 0; //Field offset: 0x0
	[Token(Token = "0x4000930")]
	private const float k_DefaultScaleValue = 1; //Field offset: 0x0
	[Token(Token = "0x4000931")]
	internal const string k_DefaultStyleSheetPath = "Packages/com.unity.ui/PackageResources/StyleSheets/Generated/Default.tss.asset"; //Field offset: 0x0
	[Token(Token = "0x400093B")]
	private const float DefaultDpi = 96; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000932")]
	private ThemeStyleSheet themeUss; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000933")]
	private bool m_DisableNoThemeWarning; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000934")]
	private RenderTexture m_TargetTexture; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000935")]
	private PanelRenderMode m_RenderMode; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	[Token(Token = "0x4000936")]
	private int m_WorldSpaceLayer; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000937")]
	private PanelScaleMode m_ScaleMode; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	[Token(Token = "0x4000938")]
	private float m_ReferenceSpritePixelsPerUnit; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x4000939")]
	private float m_PixelsPerUnit; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	[Token(Token = "0x400093A")]
	private float m_Scale; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x400093C")]
	private float m_ReferenceDpi; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	[Token(Token = "0x400093D")]
	private float m_FallbackDpi; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x400093E")]
	private Vector2Int m_ReferenceResolution; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Token(Token = "0x400093F")]
	private PanelScreenMatchMode m_ScreenMatchMode; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x4000940")]
	private float m_Match; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x4000941")]
	private float m_SortingOrder; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[SerializeField]
	[Token(Token = "0x4000942")]
	private int m_TargetDisplay; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x4000943")]
	private BindingLogLevel m_BindingLogLevel; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[SerializeField]
	[Token(Token = "0x4000944")]
	private bool m_ClearDepthStencil; //Field offset: 0x6C
	[FieldOffset(Offset = "0x6D")]
	[SerializeField]
	[Token(Token = "0x4000945")]
	private bool m_ClearColor; //Field offset: 0x6D
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	[Token(Token = "0x4000946")]
	private Color m_ColorClearValue; //Field offset: 0x70
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	[Token(Token = "0x4000947")]
	private uint m_VertexBudget; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000948")]
	private RuntimePanelAccess m_PanelAccess; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000949")]
	internal UIDocumentList m_AttachedUIDocumentsList; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x400094A")]
	private DynamicAtlasSettings m_DynamicAtlasSettings; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x400094B")]
	private Shader m_AtlasBlitShader; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x400094C")]
	private Shader m_RuntimeShader; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x400094D")]
	private Shader m_RuntimeWorldShader; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x400094E")]
	private Shader m_SDFShader; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x400094F")]
	private Shader m_BitmapShader; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000950")]
	private Shader m_SpriteShader; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000951")]
	internal TextAsset m_ICUDataAsset; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	[Token(Token = "0x4000952")]
	public bool forceGammaRendering; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	[Token(Token = "0x4000953")]
	public PanelTextSettings textSettings; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000954")]
	private Rect m_TargetRect; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000955")]
	private float m_ResolvedScale; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4000956")]
	private StyleSheet m_OldThemeUss; //Field offset: 0x100
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x4000957")]
	private float <ScreenDPI>k__BackingField; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x4000958")]
	private IDebugPanelChangeReceiver m_PanelChangeReceiver; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x4000959")]
	private Func<Vector2, Vector2> m_AssignedScreenToPanel; //Field offset: 0x118

	[Token(Token = "0x1700030F")]
	public BindingLogLevel bindingLogLevel
	{
		[Address(RVA = "0x1C986B0", Offset = "0x1C986B0", Length = "0x8")]
		[Token(Token = "0x6001077")]
		 get { } //Length: 8
		[Address(RVA = "0x1C986B8", Offset = "0x1C986B8", Length = "0x44")]
		[Token(Token = "0x6001078")]
		 set { } //Length: 68
	}

	[Token(Token = "0x17000312")]
	public bool clearColor
	{
		[Address(RVA = "0x1C9872C", Offset = "0x1C9872C", Length = "0x8")]
		[Token(Token = "0x600107C")]
		 get { } //Length: 8
		[Address(RVA = "0x1C98734", Offset = "0x1C98734", Length = "0x8")]
		[Token(Token = "0x600107D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000310")]
	public bool clearDepthStencil
	{
		[Address(RVA = "0x1C98710", Offset = "0x1C98710", Length = "0x8")]
		[Token(Token = "0x6001079")]
		 get { } //Length: 8
		[Address(RVA = "0x1C98718", Offset = "0x1C98718", Length = "0x8")]
		[Token(Token = "0x600107A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000313")]
	public Color colorClearValue
	{
		[Address(RVA = "0x1C9873C", Offset = "0x1C9873C", Length = "0xC")]
		[Token(Token = "0x600107E")]
		 get { } //Length: 12
		[Address(RVA = "0x1C98748", Offset = "0x1C98748", Length = "0xC")]
		[Token(Token = "0x600107F")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000311")]
	public float depthClearValue
	{
		[Address(RVA = "0x1C98720", Offset = "0x1C98720", Length = "0xC")]
		[Token(Token = "0x600107B")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000318")]
	public DynamicAtlasSettings dynamicAtlasSettings
	{
		[Address(RVA = "0x1C98910", Offset = "0x1C98910", Length = "0x8")]
		[Token(Token = "0x6001085")]
		 get { } //Length: 8
		[Address(RVA = "0x1C98918", Offset = "0x1C98918", Length = "0x8")]
		[Token(Token = "0x6001086")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000309")]
	public float fallbackDpi
	{
		[Address(RVA = "0x1C98590", Offset = "0x1C98590", Length = "0x8")]
		[Token(Token = "0x600106A")]
		 get { } //Length: 8
		[Address(RVA = "0x1C98598", Offset = "0x1C98598", Length = "0x28")]
		[Token(Token = "0x600106B")]
		 set { } //Length: 40
	}

	[Token(Token = "0x17000316")]
	internal bool isInitialized
	{
		[Address(RVA = "0x1C988B4", Offset = "0x1C988B4", Length = "0x20")]
		[Token(Token = "0x6001083")]
		internal get { } //Length: 32
	}

	[Token(Token = "0x1700030C")]
	public float match
	{
		[Address(RVA = "0x1C985E0", Offset = "0x1C985E0", Length = "0x8")]
		[Token(Token = "0x6001070")]
		 get { } //Length: 8
		[Address(RVA = "0x1C985E8", Offset = "0x1C985E8", Length = "0x8")]
		[Token(Token = "0x6001071")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000315")]
	internal BaseRuntimePanel panel
	{
		[Address(RVA = "0x1C986FC", Offset = "0x1C986FC", Length = "0x14")]
		[Token(Token = "0x6001082")]
		internal get { } //Length: 20
	}

	[Token(Token = "0x17000306")]
	internal float pixelsPerUnit
	{
		[Address(RVA = "0x1C98540", Offset = "0x1C98540", Length = "0x8")]
		[Token(Token = "0x6001064")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C98548", Offset = "0x1C98548", Length = "0x8")]
		[Token(Token = "0x6001065")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000308")]
	public float referenceDpi
	{
		[Address(RVA = "0x1C98560", Offset = "0x1C98560", Length = "0x8")]
		[Token(Token = "0x6001068")]
		 get { } //Length: 8
		[Address(RVA = "0x1C98568", Offset = "0x1C98568", Length = "0x28")]
		[Token(Token = "0x6001069")]
		 set { } //Length: 40
	}

	[Token(Token = "0x1700030A")]
	public Vector2Int referenceResolution
	{
		[Address(RVA = "0x1C985C0", Offset = "0x1C985C0", Length = "0x8")]
		[Token(Token = "0x600106C")]
		 get { } //Length: 8
		[Address(RVA = "0x1C985C8", Offset = "0x1C985C8", Length = "0x8")]
		[Token(Token = "0x600106D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000305")]
	public float referenceSpritePixelsPerUnit
	{
		[Address(RVA = "0x1C98530", Offset = "0x1C98530", Length = "0x8")]
		[Token(Token = "0x6001062")]
		 get { } //Length: 8
		[Address(RVA = "0x1C98538", Offset = "0x1C98538", Length = "0x8")]
		[Token(Token = "0x6001063")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000302")]
	internal PanelRenderMode renderMode
	{
		[Address(RVA = "0x1C98500", Offset = "0x1C98500", Length = "0x8")]
		[Token(Token = "0x600105C")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C98508", Offset = "0x1C98508", Length = "0x8")]
		[Token(Token = "0x600105D")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000307")]
	public float scale
	{
		[Address(RVA = "0x1C98550", Offset = "0x1C98550", Length = "0x8")]
		[Token(Token = "0x6001066")]
		 get { } //Length: 8
		[Address(RVA = "0x1C98558", Offset = "0x1C98558", Length = "0x8")]
		[Token(Token = "0x6001067")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000304")]
	public PanelScaleMode scaleMode
	{
		[Address(RVA = "0x1C98520", Offset = "0x1C98520", Length = "0x8")]
		[Token(Token = "0x6001060")]
		 get { } //Length: 8
		[Address(RVA = "0x1C98528", Offset = "0x1C98528", Length = "0x8")]
		[Token(Token = "0x6001061")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000319")]
	private float ScreenDPI
	{
		[Address(RVA = "0x1C98E18", Offset = "0x1C98E18", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600108C")]
		private get { } //Length: 8
		[Address(RVA = "0x1C98E20", Offset = "0x1C98E20", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600108D")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700030B")]
	public PanelScreenMatchMode screenMatchMode
	{
		[Address(RVA = "0x1C985D0", Offset = "0x1C985D0", Length = "0x8")]
		[Token(Token = "0x600106E")]
		 get { } //Length: 8
		[Address(RVA = "0x1C985D8", Offset = "0x1C985D8", Length = "0x8")]
		[Token(Token = "0x600106F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700030D")]
	public float sortingOrder
	{
		[Address(RVA = "0x1C985F0", Offset = "0x1C985F0", Length = "0x8")]
		[Token(Token = "0x6001072")]
		 get { } //Length: 8
		[Address(RVA = "0x1C985F8", Offset = "0x1C985F8", Length = "0x1C")]
		[Token(Token = "0x6001073")]
		 set { } //Length: 28
	}

	[Token(Token = "0x1700030E")]
	public int targetDisplay
	{
		[Address(RVA = "0x1C98650", Offset = "0x1C98650", Length = "0x8")]
		[Token(Token = "0x6001075")]
		 get { } //Length: 8
		[Address(RVA = "0x1C98658", Offset = "0x1C98658", Length = "0x34")]
		[Token(Token = "0x6001076")]
		 set { } //Length: 52
	}

	[Token(Token = "0x17000301")]
	public RenderTexture targetTexture
	{
		[Address(RVA = "0x1C984A0", Offset = "0x1C984A0", Length = "0x8")]
		[Token(Token = "0x600105A")]
		 get { } //Length: 8
		[Address(RVA = "0x1C984A8", Offset = "0x1C984A8", Length = "0x34")]
		[Token(Token = "0x600105B")]
		 set { } //Length: 52
	}

	[Token(Token = "0x17000300")]
	public ThemeStyleSheet themeStyleSheet
	{
		[Address(RVA = "0x1C9832C", Offset = "0x1C9832C", Length = "0x8")]
		[Token(Token = "0x6001058")]
		 get { } //Length: 8
		[Address(RVA = "0x1C98334", Offset = "0x1C98334", Length = "0x10")]
		[Token(Token = "0x6001059")]
		 set { } //Length: 16
	}

	[Token(Token = "0x17000314")]
	public uint vertexBudget
	{
		[Address(RVA = "0x1C98754", Offset = "0x1C98754", Length = "0x8")]
		[Token(Token = "0x6001080")]
		 get { } //Length: 8
		[Address(RVA = "0x1C9875C", Offset = "0x1C9875C", Length = "0x8")]
		[Token(Token = "0x6001081")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000317")]
	internal VisualElement visualTree
	{
		[Address(RVA = "0x1C988E4", Offset = "0x1C988E4", Length = "0x2C")]
		[Token(Token = "0x6001084")]
		internal get { } //Length: 44
	}

	[Token(Token = "0x17000303")]
	internal int worldSpaceLayer
	{
		[Address(RVA = "0x1C98510", Offset = "0x1C98510", Length = "0x8")]
		[Token(Token = "0x600105E")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C98518", Offset = "0x1C98518", Length = "0x8")]
		[Token(Token = "0x600105F")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1C98920", Offset = "0x1C98920", Length = "0xB4")]
	[Token(Token = "0x6001087")]
	private PanelSettings() { }

	[Address(RVA = "0x1C98E74", Offset = "0x1C98E74", Length = "0x738")]
	[Token(Token = "0x6001094")]
	internal void ApplyPanelSettings() { }

	[Address(RVA = "0x1C98614", Offset = "0x1C98614", Length = "0x14")]
	[Token(Token = "0x6001074")]
	internal void ApplySortingOrder() { }

	[Address(RVA = "0x1C98344", Offset = "0x1C98344", Length = "0x15C")]
	[Token(Token = "0x6001091")]
	private void ApplyThemeStyleSheet(VisualElement root = null) { }

	[Address(RVA = "0x1C98D98", Offset = "0x1C98D98", Length = "0x8")]
	[Token(Token = "0x6001092")]
	internal bool AssignICUData() { }

	[Address(RVA = "0x1C99B1C", Offset = "0x1C99B1C", Length = "0x90")]
	[Token(Token = "0x6001098")]
	internal void AttachAndInsertUIDocumentToVisualTree(UIDocument uiDocument) { }

	[Address(RVA = "0x1C99FFC", Offset = "0x1C99FFC", Length = "0x7C")]
	[Token(Token = "0x6001099")]
	internal void DetachUIDocument(UIDocument uiDocument) { }

	[Address(RVA = "0x1C98DEC", Offset = "0x1C98DEC", Length = "0x2C")]
	[Token(Token = "0x600108B")]
	internal void DisposePanel() { }

	[Address(RVA = "0x1C986B0", Offset = "0x1C986B0", Length = "0x8")]
	[Token(Token = "0x6001077")]
	public BindingLogLevel get_bindingLogLevel() { }

	[Address(RVA = "0x1C9872C", Offset = "0x1C9872C", Length = "0x8")]
	[Token(Token = "0x600107C")]
	public bool get_clearColor() { }

	[Address(RVA = "0x1C98710", Offset = "0x1C98710", Length = "0x8")]
	[Token(Token = "0x6001079")]
	public bool get_clearDepthStencil() { }

	[Address(RVA = "0x1C9873C", Offset = "0x1C9873C", Length = "0xC")]
	[Token(Token = "0x600107E")]
	public Color get_colorClearValue() { }

	[Address(RVA = "0x1C98720", Offset = "0x1C98720", Length = "0xC")]
	[Token(Token = "0x600107B")]
	public float get_depthClearValue() { }

	[Address(RVA = "0x1C98910", Offset = "0x1C98910", Length = "0x8")]
	[Token(Token = "0x6001085")]
	public DynamicAtlasSettings get_dynamicAtlasSettings() { }

	[Address(RVA = "0x1C98590", Offset = "0x1C98590", Length = "0x8")]
	[Token(Token = "0x600106A")]
	public float get_fallbackDpi() { }

	[Address(RVA = "0x1C988B4", Offset = "0x1C988B4", Length = "0x20")]
	[Token(Token = "0x6001083")]
	internal bool get_isInitialized() { }

	[Address(RVA = "0x1C985E0", Offset = "0x1C985E0", Length = "0x8")]
	[Token(Token = "0x6001070")]
	public float get_match() { }

	[Address(RVA = "0x1C986FC", Offset = "0x1C986FC", Length = "0x14")]
	[Token(Token = "0x6001082")]
	internal BaseRuntimePanel get_panel() { }

	[Address(RVA = "0x1C98540", Offset = "0x1C98540", Length = "0x8")]
	[Token(Token = "0x6001064")]
	internal float get_pixelsPerUnit() { }

	[Address(RVA = "0x1C98560", Offset = "0x1C98560", Length = "0x8")]
	[Token(Token = "0x6001068")]
	public float get_referenceDpi() { }

	[Address(RVA = "0x1C985C0", Offset = "0x1C985C0", Length = "0x8")]
	[Token(Token = "0x600106C")]
	public Vector2Int get_referenceResolution() { }

	[Address(RVA = "0x1C98530", Offset = "0x1C98530", Length = "0x8")]
	[Token(Token = "0x6001062")]
	public float get_referenceSpritePixelsPerUnit() { }

	[Address(RVA = "0x1C98500", Offset = "0x1C98500", Length = "0x8")]
	[Token(Token = "0x600105C")]
	internal PanelRenderMode get_renderMode() { }

	[Address(RVA = "0x1C98550", Offset = "0x1C98550", Length = "0x8")]
	[Token(Token = "0x6001066")]
	public float get_scale() { }

	[Address(RVA = "0x1C98520", Offset = "0x1C98520", Length = "0x8")]
	[Token(Token = "0x6001060")]
	public PanelScaleMode get_scaleMode() { }

	[Address(RVA = "0x1C98E18", Offset = "0x1C98E18", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600108C")]
	private float get_ScreenDPI() { }

	[Address(RVA = "0x1C985D0", Offset = "0x1C985D0", Length = "0x8")]
	[Token(Token = "0x600106E")]
	public PanelScreenMatchMode get_screenMatchMode() { }

	[Address(RVA = "0x1C985F0", Offset = "0x1C985F0", Length = "0x8")]
	[Token(Token = "0x6001072")]
	public float get_sortingOrder() { }

	[Address(RVA = "0x1C98650", Offset = "0x1C98650", Length = "0x8")]
	[Token(Token = "0x6001075")]
	public int get_targetDisplay() { }

	[Address(RVA = "0x1C984A0", Offset = "0x1C984A0", Length = "0x8")]
	[Token(Token = "0x600105A")]
	public RenderTexture get_targetTexture() { }

	[Address(RVA = "0x1C9832C", Offset = "0x1C9832C", Length = "0x8")]
	[Token(Token = "0x6001058")]
	public ThemeStyleSheet get_themeStyleSheet() { }

	[Address(RVA = "0x1C98754", Offset = "0x1C98754", Length = "0x8")]
	[Token(Token = "0x6001080")]
	public uint get_vertexBudget() { }

	[Address(RVA = "0x1C988E4", Offset = "0x1C988E4", Length = "0x2C")]
	[Token(Token = "0x6001084")]
	internal VisualElement get_visualTree() { }

	[Address(RVA = "0x1C98510", Offset = "0x1C98510", Length = "0x8")]
	[Token(Token = "0x600105E")]
	internal int get_worldSpaceLayer() { }

	[Address(RVA = "0x1C995AC", Offset = "0x1C995AC", Length = "0xF0")]
	[Token(Token = "0x6001097")]
	internal Rect GetDisplayRect() { }

	[Address(RVA = "0x1C98E6C", Offset = "0x1C98E6C", Length = "0x8")]
	[Token(Token = "0x600108F")]
	internal IDebugPanelChangeReceiver GetPanelChangeReceiver() { }

	[Address(RVA = "0x1C98B24", Offset = "0x1C98B24", Length = "0x274")]
	[Token(Token = "0x6001093")]
	private void InitializeShaders() { }

	[Address(RVA = "0x1C98DA0", Offset = "0x1C98DA0", Length = "0x2C")]
	[Token(Token = "0x600108A")]
	private void OnDisable() { }

	[Address(RVA = "0x1C98A00", Offset = "0x1C98A00", Length = "0x108")]
	[Token(Token = "0x6001089")]
	private void OnEnable() { }

	[Address(RVA = "0x1C989FC", Offset = "0x1C989FC", Length = "0x4")]
	[Token(Token = "0x6001088")]
	private void Reset() { }

	[Address(RVA = "0x1C9969C", Offset = "0x1C9969C", Length = "0xD4")]
	[Token(Token = "0x6001096")]
	internal float ResolveScale(Rect targetRect, float screenDpi) { }

	[Address(RVA = "0x1C986B8", Offset = "0x1C986B8", Length = "0x44")]
	[Token(Token = "0x6001078")]
	public void set_bindingLogLevel(BindingLogLevel value) { }

	[Address(RVA = "0x1C98734", Offset = "0x1C98734", Length = "0x8")]
	[Token(Token = "0x600107D")]
	public void set_clearColor(bool value) { }

	[Address(RVA = "0x1C98718", Offset = "0x1C98718", Length = "0x8")]
	[Token(Token = "0x600107A")]
	public void set_clearDepthStencil(bool value) { }

	[Address(RVA = "0x1C98748", Offset = "0x1C98748", Length = "0xC")]
	[Token(Token = "0x600107F")]
	public void set_colorClearValue(Color value) { }

	[Address(RVA = "0x1C98918", Offset = "0x1C98918", Length = "0x8")]
	[Token(Token = "0x6001086")]
	public void set_dynamicAtlasSettings(DynamicAtlasSettings value) { }

	[Address(RVA = "0x1C98598", Offset = "0x1C98598", Length = "0x28")]
	[Token(Token = "0x600106B")]
	public void set_fallbackDpi(float value) { }

	[Address(RVA = "0x1C985E8", Offset = "0x1C985E8", Length = "0x8")]
	[Token(Token = "0x6001071")]
	public void set_match(float value) { }

	[Address(RVA = "0x1C98548", Offset = "0x1C98548", Length = "0x8")]
	[Token(Token = "0x6001065")]
	internal void set_pixelsPerUnit(float value) { }

	[Address(RVA = "0x1C98568", Offset = "0x1C98568", Length = "0x28")]
	[Token(Token = "0x6001069")]
	public void set_referenceDpi(float value) { }

	[Address(RVA = "0x1C985C8", Offset = "0x1C985C8", Length = "0x8")]
	[Token(Token = "0x600106D")]
	public void set_referenceResolution(Vector2Int value) { }

	[Address(RVA = "0x1C98538", Offset = "0x1C98538", Length = "0x8")]
	[Token(Token = "0x6001063")]
	public void set_referenceSpritePixelsPerUnit(float value) { }

	[Address(RVA = "0x1C98508", Offset = "0x1C98508", Length = "0x8")]
	[Token(Token = "0x600105D")]
	internal void set_renderMode(PanelRenderMode value) { }

	[Address(RVA = "0x1C98558", Offset = "0x1C98558", Length = "0x8")]
	[Token(Token = "0x6001067")]
	public void set_scale(float value) { }

	[Address(RVA = "0x1C98528", Offset = "0x1C98528", Length = "0x8")]
	[Token(Token = "0x6001061")]
	public void set_scaleMode(PanelScaleMode value) { }

	[Address(RVA = "0x1C98E20", Offset = "0x1C98E20", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600108D")]
	private void set_ScreenDPI(float value) { }

	[Address(RVA = "0x1C985D8", Offset = "0x1C985D8", Length = "0x8")]
	[Token(Token = "0x600106F")]
	public void set_screenMatchMode(PanelScreenMatchMode value) { }

	[Address(RVA = "0x1C985F8", Offset = "0x1C985F8", Length = "0x1C")]
	[Token(Token = "0x6001073")]
	public void set_sortingOrder(float value) { }

	[Address(RVA = "0x1C98658", Offset = "0x1C98658", Length = "0x34")]
	[Token(Token = "0x6001076")]
	public void set_targetDisplay(int value) { }

	[Address(RVA = "0x1C984A8", Offset = "0x1C984A8", Length = "0x34")]
	[Token(Token = "0x600105B")]
	public void set_targetTexture(RenderTexture value) { }

	[Address(RVA = "0x1C98334", Offset = "0x1C98334", Length = "0x10")]
	[Token(Token = "0x6001059")]
	public void set_themeStyleSheet(ThemeStyleSheet value) { }

	[Address(RVA = "0x1C9875C", Offset = "0x1C9875C", Length = "0x8")]
	[Token(Token = "0x6001081")]
	public void set_vertexBudget(uint value) { }

	[Address(RVA = "0x1C98518", Offset = "0x1C98518", Length = "0x8")]
	[Token(Token = "0x600105F")]
	internal void set_worldSpaceLayer(int value) { }

	[Address(RVA = "0x1C98E28", Offset = "0x1C98E28", Length = "0x1C")]
	[Conditional("ENABLE_PROFILER")]
	[Token(Token = "0x600108E")]
	public void SetPanelChangeReceiver(IDebugPanelChangeReceiver value) { }

	[Address(RVA = "0x1C998F8", Offset = "0x1C998F8", Length = "0x2C")]
	[Token(Token = "0x6001095")]
	public void SetScreenToPanelSpaceFunction(Func<Vector2, Vector2> screentoPanelSpaceFunction) { }

	[Address(RVA = "0x1C98B08", Offset = "0x1C98B08", Length = "0x1C")]
	[Token(Token = "0x6001090")]
	internal void UpdateScreenDPI() { }

}

