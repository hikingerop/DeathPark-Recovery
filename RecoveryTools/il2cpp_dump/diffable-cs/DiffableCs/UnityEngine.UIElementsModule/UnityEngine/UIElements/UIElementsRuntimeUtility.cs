namespace UnityEngine.UIElements;

[Token(Token = "0x200046E")]
internal static class UIElementsRuntimeUtility
{
	[CompilerGenerated]
	[Token(Token = "0x2000470")]
	private sealed class <>c
	{
		[Token(Token = "0x4000EF0")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000EF1")]
		public static Comparison<Panel> <>9__43_0; //Field offset: 0x8

		[Address(RVA = "0x1BA78A8", Offset = "0x1BA78A8", Length = "0x5C")]
		[Token(Token = "0x60021A6")]
		private static <>c() { }

		[Address(RVA = "0x1BA7904", Offset = "0x1BA7904", Length = "0x8")]
		[Token(Token = "0x60021A7")]
		public <>c() { }

		[Address(RVA = "0x1BA790C", Offset = "0x1BA790C", Length = "0x64")]
		[Token(Token = "0x60021A8")]
		internal void <.cctor>b__3_0(int displayIndex, int sortOrder) { }

		[Address(RVA = "0x1BA7970", Offset = "0x1BA7970", Length = "0x168")]
		[Token(Token = "0x60021A9")]
		internal int <SortPanels>b__43_0(Panel a, Panel b) { }

	}

	[Token(Token = "0x200046F")]
	internal sealed class CreateRuntimePanelDelegate : MulticastDelegate
	{

		[Address(RVA = "0x1BA7794", Offset = "0x1BA7794", Length = "0x100")]
		[Token(Token = "0x60021A4")]
		public CreateRuntimePanelDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x1BA7894", Offset = "0x1BA7894", Length = "0x14")]
		[Token(Token = "0x60021A5")]
		public override BaseRuntimePanel Invoke(ScriptableObject ownerObject) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000EE5")]
	private static Action<BaseRuntimePanel> onCreatePanel; //Field offset: 0x0
	[Token(Token = "0x4000EE6")]
	private static bool s_RegisteredPlayerloopCallback; //Field offset: 0x8
	[Token(Token = "0x4000EE7")]
	private static List<Panel> s_SortedRuntimePanels; //Field offset: 0x10
	[Token(Token = "0x4000EE8")]
	private static bool s_PanelOrderingDirty; //Field offset: 0x18
	[Token(Token = "0x4000EE9")]
	internal static int s_ResolvedSortingIndexMax; //Field offset: 0x1C
	[Token(Token = "0x4000EEA")]
	internal static readonly string s_RepaintProfilerMarkerName; //Field offset: 0x20
	[Token(Token = "0x4000EEB")]
	private static readonly ProfilerMarker s_RepaintProfilerMarker; //Field offset: 0x28
	[Token(Token = "0x4000EEC")]
	private static int currentOverlayIndex; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000EED")]
	private static object <activeEventSystem>k__BackingField; //Field offset: 0x38
	[Token(Token = "0x4000EEE")]
	private static DefaultEventSystem s_DefaultEventSystem; //Field offset: 0x40
	[Token(Token = "0x4000EEF")]
	private static List<PanelSettings> s_PotentiallyEmptyPanelSettings; //Field offset: 0x48

	[Token(Token = "0x1400002F")]
	public static event Action<BaseRuntimePanel> onCreatePanel
	{
		[Address(RVA = "0x1BA45BC", Offset = "0x1BA45BC", Length = "0xF0")]
		[CompilerGenerated]
		[Token(Token = "0x6002180")]
		 add { } //Length: 240
		[Address(RVA = "0x1BA46AC", Offset = "0x1BA46AC", Length = "0xF0")]
		[CompilerGenerated]
		[Token(Token = "0x6002181")]
		 remove { } //Length: 240
	}

	[Token(Token = "0x17000908")]
	internal static object activeEventSystem
	{
		[Address(RVA = "0x1BA6490", Offset = "0x1BA6490", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x600218F")]
		internal get { } //Length: 88
		[Address(RVA = "0x1BA64E8", Offset = "0x1BA64E8", Length = "0x5C")]
		[CompilerGenerated]
		[Token(Token = "0x6002190")]
		private set { } //Length: 92
	}

	[Token(Token = "0x1700090A")]
	internal static DefaultEventSystem defaultEventSystem
	{
		[Address(RVA = "0x1BA692C", Offset = "0x1BA692C", Length = "0xA4")]
		[Token(Token = "0x6002194")]
		internal get { } //Length: 164
	}

	[Token(Token = "0x17000909")]
	internal static bool useDefaultEventSystem
	{
		[Address(RVA = "0x1BA6544", Offset = "0x1BA6544", Length = "0xBC")]
		[Token(Token = "0x6002191")]
		internal get { } //Length: 188
	}

	[Address(RVA = "0x1BA479C", Offset = "0x1BA479C", Length = "0x2B4")]
	[Token(Token = "0x6002182")]
	private static UIElementsRuntimeUtility() { }

	[Address(RVA = "0x1BA45BC", Offset = "0x1BA45BC", Length = "0xF0")]
	[CompilerGenerated]
	[Token(Token = "0x6002180")]
	public static void add_onCreatePanel(Action<BaseRuntimePanel> value) { }

	[Address(RVA = "0x1BA5F14", Offset = "0x1BA5F14", Length = "0x58")]
	[Token(Token = "0x600218B")]
	internal static void BeginRenderOverlays(int displayIndex) { }

	[Address(RVA = "0x1BA4A50", Offset = "0x1BA4A50", Length = "0x74")]
	[Token(Token = "0x6002183")]
	public static EventBase CreateEvent(Event systemEvent) { }

	[Address(RVA = "0x1BA5274", Offset = "0x1BA5274", Length = "0xD0")]
	[Token(Token = "0x6002185")]
	public static void DisposeRuntimePanel(ScriptableObject ownerObject) { }

	[Address(RVA = "0x1BA6180", Offset = "0x1BA6180", Length = "0x70")]
	[Token(Token = "0x600218D")]
	internal static void EndRenderOverlays(int displayIndex) { }

	[Address(RVA = "0x1BA4DB8", Offset = "0x1BA4DB8", Length = "0x19C")]
	[Token(Token = "0x6002184")]
	public static BaseRuntimePanel FindOrCreateRuntimePanel(ScriptableObject ownerObject, CreateRuntimePanelDelegate createDelegate) { }

	[Address(RVA = "0x1BA778C", Offset = "0x1BA778C", Length = "0x8")]
	[Token(Token = "0x60021A2")]
	private static Vector2 FlipDeltaY(Vector2 delta) { }

	[Address(RVA = "0x1BA7720", Offset = "0x1BA7720", Length = "0x8")]
	[Token(Token = "0x60021A1")]
	internal static Vector2 FlipY(Vector2 p, float displayHeight) { }

	[Address(RVA = "0x1BA6490", Offset = "0x1BA6490", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x600218F")]
	internal static object get_activeEventSystem() { }

	[Address(RVA = "0x1BA692C", Offset = "0x1BA692C", Length = "0xA4")]
	[Token(Token = "0x6002194")]
	internal static DefaultEventSystem get_defaultEventSystem() { }

	[Address(RVA = "0x1BA6544", Offset = "0x1BA6544", Length = "0xBC")]
	[Token(Token = "0x6002191")]
	internal static bool get_useDefaultEventSystem() { }

	[Address(RVA = "0x1BA7658", Offset = "0x1BA7658", Length = "0xC8")]
	[Token(Token = "0x60021A3")]
	private static float GetRuntimeDisplayHeight(int targetDisplay) { }

	[Address(RVA = "0x1BA5C54", Offset = "0x1BA5C54", Length = "0x88")]
	[Token(Token = "0x600219B")]
	internal static List<Panel> GetSortedPlayerPanels() { }

	[Address(RVA = "0x1BA6F60", Offset = "0x1BA6F60", Length = "0xD0")]
	[Token(Token = "0x6002196")]
	internal static void MarkPotentiallyEmpty(PanelSettings settings) { }

	[Address(RVA = "0x1BA736C", Offset = "0x1BA736C", Length = "0x114")]
	[Token(Token = "0x600219D")]
	internal static Vector2 MultiDisplayBottomLeftToPanelPosition(Vector2 position, out Nullable<Int32>& targetDisplay) { }

	[Address(RVA = "0x1BA7480", Offset = "0x1BA7480", Length = "0x164")]
	[Token(Token = "0x600219E")]
	internal static Vector2 MultiDisplayToLocalScreenPosition(Vector2 position, out Nullable<Int32>& targetDisplay) { }

	[Address(RVA = "0x1BA5150", Offset = "0x1BA5150", Length = "0x124")]
	[Token(Token = "0x6002186")]
	private static void RegisterCachedPanelInternal(int instanceID, IPanel panel) { }

	[Address(RVA = "0x1BA6600", Offset = "0x1BA6600", Length = "0x218")]
	[Token(Token = "0x6002192")]
	public static void RegisterEventSystem(object eventSystem) { }

	[Address(RVA = "0x1BA53DC", Offset = "0x1BA53DC", Length = "0x130")]
	[Token(Token = "0x6002198")]
	public static void RegisterPlayerloopCallback() { }

	[Address(RVA = "0x1BA46AC", Offset = "0x1BA46AC", Length = "0xF0")]
	[CompilerGenerated]
	[Token(Token = "0x6002181")]
	public static void remove_onCreatePanel(Action<BaseRuntimePanel> value) { }

	[Address(RVA = "0x1BA4FF0", Offset = "0x1BA4FF0", Length = "0x160")]
	[Token(Token = "0x6002187")]
	private static void RemoveCachedPanelInternal(int instanceID) { }

	[Address(RVA = "0x1BA6CCC", Offset = "0x1BA6CCC", Length = "0x294")]
	[Token(Token = "0x6002197")]
	internal static void RemoveUnusedPanels() { }

	[Address(RVA = "0x1BA5970", Offset = "0x1BA5970", Length = "0x2E4")]
	[Token(Token = "0x6002188")]
	public static void RenderOffscreenPanels() { }

	[Address(RVA = "0x1BA5F6C", Offset = "0x1BA5F6C", Length = "0x214")]
	[Token(Token = "0x600218C")]
	internal static void RenderOverlaysBeforePriority(int displayIndex, float maxPriority) { }

	[Address(RVA = "0x1BA5CDC", Offset = "0x1BA5CDC", Length = "0xEC")]
	[Token(Token = "0x600218A")]
	public static void RenderPanel(BaseRuntimePanel panel, bool restoreState = true) { }

	[Address(RVA = "0x1BA5DC8", Offset = "0x1BA5DC8", Length = "0x14C")]
	[Token(Token = "0x6002189")]
	public static void RepaintPanel(BaseRuntimePanel panel) { }

	[Address(RVA = "0x1BA61F0", Offset = "0x1BA61F0", Length = "0x2A0")]
	[Token(Token = "0x600218E")]
	public static void RepaintPanels(bool onlyOffscreen) { }

	[Address(RVA = "0x1BA7728", Offset = "0x1BA7728", Length = "0x64")]
	[Token(Token = "0x60021A0")]
	internal static Vector2 ScreenBottomLeftToPanelDelta(Vector2 delta) { }

	[Address(RVA = "0x1BA75E4", Offset = "0x1BA75E4", Length = "0x74")]
	[Token(Token = "0x600219F")]
	internal static Vector2 ScreenBottomLeftToPanelPosition(Vector2 position, int targetDisplay) { }

	[Address(RVA = "0x1BA64E8", Offset = "0x1BA64E8", Length = "0x5C")]
	[CompilerGenerated]
	[Token(Token = "0x6002190")]
	private static void set_activeEventSystem(object value) { }

	[Address(RVA = "0x1BA7030", Offset = "0x1BA7030", Length = "0x5C")]
	[Token(Token = "0x600219A")]
	internal static void SetPanelOrderingDirty() { }

	[Address(RVA = "0x1BA708C", Offset = "0x1BA708C", Length = "0x2E0")]
	[Token(Token = "0x600219C")]
	private static void SortPanels() { }

	[Address(RVA = "0x1BA6818", Offset = "0x1BA6818", Length = "0x114")]
	[Token(Token = "0x6002193")]
	public static void UnregisterEventSystem(object eventSystem) { }

	[Address(RVA = "0x1BA58A8", Offset = "0x1BA58A8", Length = "0xC8")]
	[Token(Token = "0x6002199")]
	public static void UnregisterPlayerloopCallback() { }

	[Address(RVA = "0x1BA69D0", Offset = "0x1BA69D0", Length = "0x2FC")]
	[Token(Token = "0x6002195")]
	public static void UpdatePanels() { }

}

