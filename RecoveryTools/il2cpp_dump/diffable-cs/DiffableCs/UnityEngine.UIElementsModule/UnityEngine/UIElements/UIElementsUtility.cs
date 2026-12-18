namespace UnityEngine.UIElements;

[Token(Token = "0x2000474")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class UIElementsUtility : IUIElementsUtility
{
	[Token(Token = "0x4000EF4")]
	private static Stack<IMGUIContainer> s_ContainerStack; //Field offset: 0x0
	[Token(Token = "0x4000EF5")]
	private static Dictionary<Int32, Panel> s_UIElementsCache; //Field offset: 0x8
	[Token(Token = "0x4000EF6")]
	private static Event s_EventInstance; //Field offset: 0x10
	[Token(Token = "0x4000EF7")]
	internal static Color editorPlayModeTintColor; //Field offset: 0x18
	[Token(Token = "0x4000EF8")]
	internal static float singleLineHeight; //Field offset: 0x28
	[Token(Token = "0x4000EF9")]
	internal static bool s_EnableOSXContextualMenuEventsOnNonOSXPlatforms; //Field offset: 0x2C
	[Token(Token = "0x4000EFA")]
	private static UIElementsUtility s_Instance; //Field offset: 0x30
	[Token(Token = "0x4000EFB")]
	internal static List<Panel> s_PanelsIterationList; //Field offset: 0x38
	[Token(Token = "0x4000EFC")]
	internal static readonly string s_RepaintProfilerMarkerName; //Field offset: 0x40
	[Token(Token = "0x4000EFD")]
	internal static readonly string s_EventProfilerMarkerName; //Field offset: 0x48
	[Token(Token = "0x4000EFE")]
	private static readonly ProfilerMarker s_RepaintProfilerMarker; //Field offset: 0x50
	[Token(Token = "0x4000EFF")]
	private static readonly ProfilerMarker s_EventProfilerMarker; //Field offset: 0x58
	[Token(Token = "0x4000F00")]
	internal static Char[] s_Modifiers; //Field offset: 0x60

	[Token(Token = "0x1700090B")]
	public static bool isOSXContextualMenuPlatform
	{
		[Address(RVA = "0x1BA90CC", Offset = "0x1BA90CC", Length = "0x9C")]
		[Token(Token = "0x60021C0")]
		 get { } //Length: 156
	}

	[Address(RVA = "0x1BAA2AC", Offset = "0x1BAA2AC", Length = "0x264")]
	[Token(Token = "0x60021D4")]
	private static UIElementsUtility() { }

	[Address(RVA = "0x1BA9168", Offset = "0x1BA9168", Length = "0x60")]
	[Token(Token = "0x60021C1")]
	private UIElementsUtility() { }

	[Address(RVA = "0x1BA9B4C", Offset = "0x1BA9B4C", Length = "0x230")]
	[Token(Token = "0x60021CB")]
	internal static void BeginContainerGUI(LayoutCache cache, Event evt, IMGUIContainer container) { }

	[Address(RVA = "0x1BA4AC4", Offset = "0x1BA4AC4", Length = "0x2F4")]
	[Token(Token = "0x60021CE")]
	internal static EventBase CreateEvent(Event systemEvent, EventType eventType) { }

	[Address(RVA = "0x1BA9FA8", Offset = "0x1BA9FA8", Length = "0x74")]
	[Token(Token = "0x60021CD")]
	internal static EventBase CreateEvent(Event systemEvent) { }

	[Address(RVA = "0x1BA9490", Offset = "0x1BA9490", Length = "0x570")]
	[Token(Token = "0x60021CF")]
	private static bool DoDispatch(BaseVisualElementPanel panel) { }

	[Address(RVA = "0x1BA9D7C", Offset = "0x1BA9D7C", Length = "0x22C")]
	[Token(Token = "0x60021CC")]
	internal static void EndContainerGUI(Event evt, Rect layoutSize) { }

	[Address(RVA = "0x1BA90CC", Offset = "0x1BA90CC", Length = "0x9C")]
	[Token(Token = "0x60021C0")]
	public static bool get_isOSXContextualMenuPlatform() { }

	[Address(RVA = "0x1BA559C", Offset = "0x1BA559C", Length = "0x30C")]
	[Token(Token = "0x60021D0")]
	internal static void GetAllPanels(List<Panel> panels, ContextType contextType) { }

	[Address(RVA = "0x1BAA01C", Offset = "0x1BAA01C", Length = "0xA8")]
	[Token(Token = "0x60021D1")]
	internal static Enumerator<Int32, Panel> GetPanelsIterator() { }

	[Address(RVA = "0x1BAA17C", Offset = "0x1BAA17C", Length = "0x130")]
	[Token(Token = "0x60021D3")]
	internal static string ParseMenuName(string menuName) { }

	[Address(RVA = "0x1BAA0C4", Offset = "0x1BAA0C4", Length = "0xB8")]
	[Token(Token = "0x60021D2")]
	internal static float PixelsPerUnitScaleForElement(VisualElement ve, Sprite sprite) { }

	[Address(RVA = "0x1BA5344", Offset = "0x1BA5344", Length = "0x98")]
	[Token(Token = "0x60021C8")]
	public static void RegisterCachedPanel(int instanceID, Panel panel) { }

	[Address(RVA = "0x1BA550C", Offset = "0x1BA550C", Length = "0x90")]
	[Token(Token = "0x60021C9")]
	public static void RemoveCachedPanel(int instanceID) { }

	[Address(RVA = "0x1BA4F54", Offset = "0x1BA4F54", Length = "0x9C")]
	[Token(Token = "0x60021CA")]
	public static bool TryGetPanel(int instanceID, out Panel panel) { }

	[Address(RVA = "0x1BA9A00", Offset = "0x1BA9A00", Length = "0x64")]
	[Token(Token = "0x60021C6")]
	private override bool UnityEngine.UIElements.IUIElementsUtility.CleanupRoots() { }

	[Address(RVA = "0x1BA9A64", Offset = "0x1BA9A64", Length = "0xE8")]
	[Token(Token = "0x60021C7")]
	private override bool UnityEngine.UIElements.IUIElementsUtility.EndContainerGUIFromException(Exception exception) { }

	[Address(RVA = "0x1BA91C8", Offset = "0x1BA91C8", Length = "0xD0")]
	[Token(Token = "0x60021C2")]
	private override bool UnityEngine.UIElements.IUIElementsUtility.MakeCurrentIMGUIContainerDirty() { }

	[Address(RVA = "0x1BA936C", Offset = "0x1BA936C", Length = "0x124")]
	[Token(Token = "0x60021C5")]
	private override bool UnityEngine.UIElements.IUIElementsUtility.ProcessEvent(int instanceID, IntPtr nativeEventPtr, ref bool eventHandled) { }

	[Address(RVA = "0x1BA9364", Offset = "0x1BA9364", Length = "0x8")]
	[Token(Token = "0x60021C4")]
	private override bool UnityEngine.UIElements.IUIElementsUtility.ReleaseCapture() { }

	[Address(RVA = "0x1BA9298", Offset = "0x1BA9298", Length = "0xCC")]
	[Token(Token = "0x60021C3")]
	private override bool UnityEngine.UIElements.IUIElementsUtility.TakeCapture() { }

}

