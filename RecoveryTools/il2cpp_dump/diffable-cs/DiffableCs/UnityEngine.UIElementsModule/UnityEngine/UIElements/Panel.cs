namespace UnityEngine.UIElements;

[Token(Token = "0x2000294")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class Panel : BaseVisualElementPanel
{
	[Token(Token = "0x4000A46")]
	internal const int k_DefaultPixelsPerUnit = 100; //Field offset: 0x0
	[Token(Token = "0x4000A56")]
	private static ProfilerMarker s_MarkerPickAll; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000A5F")]
	private static LoadResourceFunction <loadResourceFunc>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000A62")]
	private static TimeMsFunction <TimeSinceStartup>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000A67")]
	private static Action<Panel> beforeAnyRepaint; //Field offset: 0x18
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000A47")]
	private VisualElement m_RootContainer; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000A48")]
	private VisualTreeUpdater m_VisualTreeUpdater; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000A49")]
	private IStylePropertyAnimationSystem m_StylePropertyAnimationSystem; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000A4A")]
	private string m_PanelName; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4000A4B")]
	private uint m_Version; //Field offset: 0x100
	[FieldOffset(Offset = "0x104")]
	[Token(Token = "0x4000A4C")]
	private uint m_RepaintVersion; //Field offset: 0x104
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x4000A4D")]
	private uint m_HierarchyVersion; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x4000A4E")]
	private ProfilerMarker m_MarkerBeforeUpdate; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x4000A4F")]
	private ProfilerMarker m_MarkerUpdate; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x4000A50")]
	private ProfilerMarker m_MarkerRender; //Field offset: 0x120
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x4000A51")]
	private ProfilerMarker m_MarkerLayout; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x4000A52")]
	private ProfilerMarker m_MarkerBindings; //Field offset: 0x130
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x4000A53")]
	private ProfilerMarker m_MarkerDataBinding; //Field offset: 0x138
	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x4000A54")]
	private ProfilerMarker m_MarkerAnimations; //Field offset: 0x140
	[FieldOffset(Offset = "0x148")]
	[Token(Token = "0x4000A55")]
	private ProfilerMarker m_MarkerPanelChangeReceiver; //Field offset: 0x148
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x150")]
	[Token(Token = "0x4000A57")]
	private EventDispatcher <dispatcher>k__BackingField; //Field offset: 0x150
	[FieldOffset(Offset = "0x158")]
	[Token(Token = "0x4000A58")]
	private TimerEventScheduler m_Scheduler; //Field offset: 0x158
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x160")]
	[Token(Token = "0x4000A59")]
	private ScriptableObject <ownerObject>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x168")]
	[Token(Token = "0x4000A5A")]
	private readonly ContextType <contextType>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x170")]
	[Token(Token = "0x4000A5B")]
	private SavePersistentViewData <saveViewData>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x178")]
	[Token(Token = "0x4000A5C")]
	private GetViewDataDictionary <getViewDataDictionary>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x180")]
	[Token(Token = "0x4000A5D")]
	private FocusController <focusController>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x188")]
	[Token(Token = "0x4000A5E")]
	private EventInterests <IMGUIEventInterests>k__BackingField; //Field offset: 0x188
	[FieldOffset(Offset = "0x18B")]
	[Token(Token = "0x4000A60")]
	private bool m_JustReceivedFocus; //Field offset: 0x18B
	[FieldOffset(Offset = "0x190")]
	[Token(Token = "0x4000A61")]
	private IDebugPanelChangeReceiver m_PanelChangeReceiver; //Field offset: 0x190
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x198")]
	[Token(Token = "0x4000A63")]
	private int <IMGUIContainersCount>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1A0")]
	[Token(Token = "0x4000A64")]
	private IMGUIContainer <rootIMGUIContainer>k__BackingField; //Field offset: 0x1A0
	[FieldOffset(Offset = "0x1A8")]
	[Token(Token = "0x4000A65")]
	private AtlasBase m_Atlas; //Field offset: 0x1A8
	[FieldOffset(Offset = "0x1B0")]
	[Token(Token = "0x4000A66")]
	private bool m_ValidatingLayout; //Field offset: 0x1B0

	[Token(Token = "0x1700036E")]
	public virtual AtlasBase atlas
	{
		[Address(RVA = "0x1CA50AC", Offset = "0x1CA50AC", Length = "0x8")]
		[Token(Token = "0x60011E9")]
		 get { } //Length: 8
		[Address(RVA = "0x1CA50B4", Offset = "0x1CA50B4", Length = "0x74")]
		[Token(Token = "0x60011EA")]
		 set { } //Length: 116
	}

	[Token(Token = "0x17000361")]
	public virtual ContextType contextType
	{
		[Address(RVA = "0x1CA4B50", Offset = "0x1CA4B50", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011D2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700035C")]
	public virtual EventDispatcher dispatcher
	{
		[Address(RVA = "0x1CA4A0C", Offset = "0x1CA4A0C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011CA")]
		 get { } //Length: 8
		[Address(RVA = "0x1CA4A14", Offset = "0x1CA4A14", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011CB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000364")]
	public virtual FocusController focusController
	{
		[Address(RVA = "0x1CA4B68", Offset = "0x1CA4B68", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011D5")]
		 get { } //Length: 8
		[Address(RVA = "0x1CA4B70", Offset = "0x1CA4B70", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011D6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000363")]
	public virtual GetViewDataDictionary getViewDataDictionary
	{
		[Address(RVA = "0x1CA4B60", Offset = "0x1CA4B60", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011D4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700036D")]
	internal virtual uint hierarchyVersion
	{
		[Address(RVA = "0x1CA50A4", Offset = "0x1CA50A4", Length = "0x8")]
		[Token(Token = "0x60011E8")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700036A")]
	public virtual int IMGUIContainersCount
	{
		[Address(RVA = "0x1CA5084", Offset = "0x1CA5084", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011E4")]
		 get { } //Length: 8
		[Address(RVA = "0x1CA508C", Offset = "0x1CA508C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011E5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000365")]
	public virtual EventInterests IMGUIEventInterests
	{
		[Address(RVA = "0x1CA4B78", Offset = "0x1CA4B78", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x60011D7")]
		 get { } //Length: 16
		[Address(RVA = "0x1CA4B88", Offset = "0x1CA4B88", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x60011D8")]
		 set { } //Length: 16
	}

	[Token(Token = "0x17000366")]
	private static LoadResourceFunction loadResourceFunc
	{
		[Address(RVA = "0x1CA4B98", Offset = "0x1CA4B98", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x60011D9")]
		private get { } //Length: 88
	}

	[Token(Token = "0x17000367")]
	internal string name
	{
		[Address(RVA = "0x1CA4D80", Offset = "0x1CA4D80", Length = "0x8")]
		[Token(Token = "0x60011DE")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C9A848", Offset = "0x1C9A848", Length = "0x8")]
		[Token(Token = "0x60011DF")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000360")]
	public virtual ScriptableObject ownerObject
	{
		[Address(RVA = "0x1CA4B40", Offset = "0x1CA4B40", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011D0")]
		 get { } //Length: 8
		[Address(RVA = "0x1CA4B48", Offset = "0x1CA4B48", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011D1")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000368")]
	public IDebugPanelChangeReceiver panelChangeReceiver
	{
		[Address(RVA = "0x1CA5024", Offset = "0x1CA5024", Length = "0x8")]
		[Token(Token = "0x60011E0")]
		 get { } //Length: 8
		[Address(RVA = "0x1C9A2C8", Offset = "0x1C9A2C8", Length = "0xB4")]
		[Token(Token = "0x60011E1")]
		 set { } //Length: 180
	}

	[Token(Token = "0x1700036B")]
	public virtual IMGUIContainer rootIMGUIContainer
	{
		[Address(RVA = "0x1CA5094", Offset = "0x1CA5094", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011E6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000362")]
	public virtual SavePersistentViewData saveViewData
	{
		[Address(RVA = "0x1CA4B58", Offset = "0x1CA4B58", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011D3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700035E")]
	internal virtual IScheduler scheduler
	{
		[Address(RVA = "0x1CA4A80", Offset = "0x1CA4A80", Length = "0x4")]
		[Token(Token = "0x60011CD")]
		internal get { } //Length: 4
	}

	[Token(Token = "0x1700035F")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal virtual IStylePropertyAnimationSystem styleAnimationSystem
	{
		[Address(RVA = "0x1CA4A84", Offset = "0x1CA4A84", Length = "0x8")]
		[Token(Token = "0x60011CE")]
		internal get { } //Length: 8
		[Address(RVA = "0x1CA4A8C", Offset = "0x1CA4A8C", Length = "0xB4")]
		[Token(Token = "0x60011CF")]
		internal set { } //Length: 180
	}

	[Token(Token = "0x1700035D")]
	public TimerEventScheduler timerEventScheduler
	{
		[Address(RVA = "0x1CA4A1C", Offset = "0x1CA4A1C", Length = "0x64")]
		[Token(Token = "0x60011CC")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000369")]
	private static TimeMsFunction TimeSinceStartup
	{
		[Address(RVA = "0x1CA502C", Offset = "0x1CA502C", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x60011E3")]
		private get { } //Length: 88
	}

	[Token(Token = "0x1700036C")]
	internal virtual uint version
	{
		[Address(RVA = "0x1CA509C", Offset = "0x1CA509C", Length = "0x8")]
		[Token(Token = "0x60011E7")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700035B")]
	public virtual VisualElement visualTree
	{
		[Address(RVA = "0x1CA4A04", Offset = "0x1CA4A04", Length = "0x8")]
		[Token(Token = "0x60011C9")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1CA61A0", Offset = "0x1CA61A0", Length = "0x74")]
	[Token(Token = "0x60011FD")]
	private static Panel() { }

	[Address(RVA = "0x1CA5128", Offset = "0x1CA5128", Length = "0x394")]
	[Token(Token = "0x60011EB")]
	public Panel(ScriptableObject ownerObject, ContextType contextType, EventDispatcher dispatcher) { }

	[Address(RVA = "0x1CA5C04", Offset = "0x1CA5C04", Length = "0xC0")]
	[CompilerGenerated]
	[Token(Token = "0x60011FE")]
	internal static Vector2Int <Pick>g__PixelOf|105_0(Vector2 p) { }

	[Address(RVA = "0x1CA5D60", Offset = "0x1CA5D60", Length = "0x1C")]
	[Token(Token = "0x60011F6")]
	public virtual void ApplyStyles() { }

	[Address(RVA = "0x1CA4D28", Offset = "0x1CA4D28", Length = "0x28")]
	[Token(Token = "0x60011DC")]
	internal void Blur() { }

	[Address(RVA = "0x1CA4D88", Offset = "0x1CA4D88", Length = "0x29C")]
	[Token(Token = "0x60011E2")]
	private void CreateMarkers() { }

	[Address(RVA = "0x1CA5620", Offset = "0x1CA5620", Length = "0x38")]
	[Token(Token = "0x60011EE")]
	internal static long DefaultTimeSinceStartupMs() { }

	[Address(RVA = "0x1CA54BC", Offset = "0x1CA54BC", Length = "0x88")]
	[Token(Token = "0x60011EC")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1CA4D1C", Offset = "0x1CA4D1C", Length = "0xC")]
	[Token(Token = "0x60011DB")]
	internal void Focus() { }

	[Address(RVA = "0x1CA50AC", Offset = "0x1CA50AC", Length = "0x8")]
	[Token(Token = "0x60011E9")]
	public virtual AtlasBase get_atlas() { }

	[Address(RVA = "0x1CA4B50", Offset = "0x1CA4B50", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011D2")]
	public virtual ContextType get_contextType() { }

	[Address(RVA = "0x1CA4A0C", Offset = "0x1CA4A0C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011CA")]
	public virtual EventDispatcher get_dispatcher() { }

	[Address(RVA = "0x1CA4B68", Offset = "0x1CA4B68", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011D5")]
	public virtual FocusController get_focusController() { }

	[Address(RVA = "0x1CA4B60", Offset = "0x1CA4B60", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011D4")]
	public virtual GetViewDataDictionary get_getViewDataDictionary() { }

	[Address(RVA = "0x1CA50A4", Offset = "0x1CA50A4", Length = "0x8")]
	[Token(Token = "0x60011E8")]
	internal virtual uint get_hierarchyVersion() { }

	[Address(RVA = "0x1CA5084", Offset = "0x1CA5084", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011E4")]
	public virtual int get_IMGUIContainersCount() { }

	[Address(RVA = "0x1CA4B78", Offset = "0x1CA4B78", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x60011D7")]
	public virtual EventInterests get_IMGUIEventInterests() { }

	[Address(RVA = "0x1CA4B98", Offset = "0x1CA4B98", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x60011D9")]
	private static LoadResourceFunction get_loadResourceFunc() { }

	[Address(RVA = "0x1CA4D80", Offset = "0x1CA4D80", Length = "0x8")]
	[Token(Token = "0x60011DE")]
	internal string get_name() { }

	[Address(RVA = "0x1CA4B40", Offset = "0x1CA4B40", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011D0")]
	public virtual ScriptableObject get_ownerObject() { }

	[Address(RVA = "0x1CA5024", Offset = "0x1CA5024", Length = "0x8")]
	[Token(Token = "0x60011E0")]
	public IDebugPanelChangeReceiver get_panelChangeReceiver() { }

	[Address(RVA = "0x1CA5094", Offset = "0x1CA5094", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011E6")]
	public virtual IMGUIContainer get_rootIMGUIContainer() { }

	[Address(RVA = "0x1CA4B58", Offset = "0x1CA4B58", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011D3")]
	public virtual SavePersistentViewData get_saveViewData() { }

	[Address(RVA = "0x1CA4A80", Offset = "0x1CA4A80", Length = "0x4")]
	[Token(Token = "0x60011CD")]
	internal virtual IScheduler get_scheduler() { }

	[Address(RVA = "0x1CA4A84", Offset = "0x1CA4A84", Length = "0x8")]
	[Token(Token = "0x60011CE")]
	internal virtual IStylePropertyAnimationSystem get_styleAnimationSystem() { }

	[Address(RVA = "0x1CA4A1C", Offset = "0x1CA4A1C", Length = "0x64")]
	[Token(Token = "0x60011CC")]
	public TimerEventScheduler get_timerEventScheduler() { }

	[Address(RVA = "0x1CA502C", Offset = "0x1CA502C", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x60011E3")]
	private static TimeMsFunction get_TimeSinceStartup() { }

	[Address(RVA = "0x1CA509C", Offset = "0x1CA509C", Length = "0x8")]
	[Token(Token = "0x60011E7")]
	internal virtual uint get_version() { }

	[Address(RVA = "0x1CA4A04", Offset = "0x1CA4A04", Length = "0x8")]
	[Token(Token = "0x60011C9")]
	public virtual VisualElement get_visualTree() { }

	[Address(RVA = "0x1CA6188", Offset = "0x1CA6188", Length = "0x18")]
	[Token(Token = "0x60011FC")]
	internal virtual IVisualTreeUpdater GetUpdater(VisualTreeUpdatePhase phase) { }

	[Address(RVA = "0x1CA4BF0", Offset = "0x1CA4BF0", Length = "0x12C")]
	[Token(Token = "0x60011DA")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static object LoadResource(string pathName, Type type, float dpiScaling) { }

	[Address(RVA = "0x1CA5FD8", Offset = "0x1CA5FD8", Length = "0x198")]
	[Token(Token = "0x60011FA")]
	internal virtual void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	[Address(RVA = "0x1CA56DC", Offset = "0x1CA56DC", Length = "0x2B8")]
	[Token(Token = "0x60011F0")]
	private static VisualElement PerformPick(VisualElement root, Vector2 point, List<VisualElement> picked = null, bool includeIgnoredElement = false) { }

	[Address(RVA = "0x1CA5AA0", Offset = "0x1CA5AA0", Length = "0x164")]
	[Token(Token = "0x60011F2")]
	public virtual VisualElement Pick(Vector2 point) { }

	[Address(RVA = "0x1CA5658", Offset = "0x1CA5658", Length = "0x84")]
	[Token(Token = "0x60011EF")]
	private static VisualElement PickAll(VisualElement root, Vector2 point, List<VisualElement> picked = null, bool includeIgnoredElement = false) { }

	[Address(RVA = "0x1CA5994", Offset = "0x1CA5994", Length = "0x10C")]
	[Token(Token = "0x60011F1")]
	public virtual VisualElement PickAll(Vector2 point, List<VisualElement> picked) { }

	[Address(RVA = "0x1CA5FD4", Offset = "0x1CA5FD4", Length = "0x4")]
	[Token(Token = "0x60011F9")]
	public virtual void Render() { }

	[Address(RVA = "0x1CA5DF0", Offset = "0x1CA5DF0", Length = "0x1E4")]
	[Token(Token = "0x60011F8")]
	public virtual void Repaint(Event e) { }

	[Address(RVA = "0x1CA50B4", Offset = "0x1CA50B4", Length = "0x74")]
	[Token(Token = "0x60011EA")]
	public virtual void set_atlas(AtlasBase value) { }

	[Address(RVA = "0x1CA4A14", Offset = "0x1CA4A14", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011CB")]
	public virtual void set_dispatcher(EventDispatcher value) { }

	[Address(RVA = "0x1CA4B70", Offset = "0x1CA4B70", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011D6")]
	public virtual void set_focusController(FocusController value) { }

	[Address(RVA = "0x1CA508C", Offset = "0x1CA508C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011E5")]
	public virtual void set_IMGUIContainersCount(int value) { }

	[Address(RVA = "0x1CA4B88", Offset = "0x1CA4B88", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x60011D8")]
	public virtual void set_IMGUIEventInterests(EventInterests value) { }

	[Address(RVA = "0x1C9A848", Offset = "0x1C9A848", Length = "0x8")]
	[Token(Token = "0x60011DF")]
	internal void set_name(string value) { }

	[Address(RVA = "0x1CA4B48", Offset = "0x1CA4B48", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011D1")]
	protected virtual void set_ownerObject(ScriptableObject value) { }

	[Address(RVA = "0x1C9A2C8", Offset = "0x1C9A2C8", Length = "0xB4")]
	[Token(Token = "0x60011E1")]
	public void set_panelChangeReceiver(IDebugPanelChangeReceiver value) { }

	[Address(RVA = "0x1CA4A8C", Offset = "0x1CA4A8C", Length = "0xB4")]
	[Token(Token = "0x60011CF")]
	internal virtual void set_styleAnimationSystem(IStylePropertyAnimationSystem value) { }

	[Address(RVA = "0x1CA6170", Offset = "0x1CA6170", Length = "0x18")]
	[Token(Token = "0x60011FB")]
	internal virtual void SetUpdater(IVisualTreeUpdater updater, VisualTreeUpdatePhase phase) { }

	[Address(RVA = "0x1CA5544", Offset = "0x1CA5544", Length = "0xDC")]
	[Token(Token = "0x60011ED")]
	public static long TimeSinceStartupMs() { }

	[Address(RVA = "0x1CA5D28", Offset = "0x1CA5D28", Length = "0x1C")]
	[Token(Token = "0x60011F4")]
	public virtual void UpdateAnimations() { }

	[Address(RVA = "0x1CA5D44", Offset = "0x1CA5D44", Length = "0x1C")]
	[Token(Token = "0x60011F5")]
	public virtual void UpdateBindings() { }

	[Address(RVA = "0x1CA5D7C", Offset = "0x1CA5D7C", Length = "0x74")]
	[Token(Token = "0x60011F7")]
	private void UpdateForRepaint() { }

	[Address(RVA = "0x1CA4D50", Offset = "0x1CA4D50", Length = "0x30")]
	[Token(Token = "0x60011DD")]
	public virtual void ValidateFocus() { }

	[Address(RVA = "0x1CA5CC4", Offset = "0x1CA5CC4", Length = "0x64")]
	[Token(Token = "0x60011F3")]
	public virtual void ValidateLayout() { }

}

