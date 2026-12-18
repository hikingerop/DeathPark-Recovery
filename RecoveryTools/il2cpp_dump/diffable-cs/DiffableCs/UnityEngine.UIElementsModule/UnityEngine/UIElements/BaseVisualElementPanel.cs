namespace UnityEngine.UIElements;

[Token(Token = "0x200028F")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal abstract class BaseVisualElementPanel : IPanel, IDisposable, IGroupBox
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A32")]
	private Action<BaseVisualElementPanel> panelDisposed; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A33")]
	private UIElementsBridge m_UIElementsBridge; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A34")]
	private float m_Scale; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A35")]
	internal LayoutConfig layoutConfig; //Field offset: 0x28
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000A36")]
	private float m_PixelsPerPoint; //Field offset: 0x58
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000A37")]
	private float <referenceSpritePixelsPerUnit>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000A38")]
	private PanelClearSettings <clearSettings>k__BackingField; //Field offset: 0x60
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000A39")]
	internal IPanelRenderer panelRenderer; //Field offset: 0x78
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000A3A")]
	private bool <duringLayoutPhase>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000A3B")]
	private RepaintData <repaintData>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000A3C")]
	private ICursorManager <cursorManager>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000A3D")]
	private ContextualMenuManager <contextualMenuManager>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000A3E")]
	private DataBindingManager <dataBindingManager>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000A3F")]
	private bool <disposed>k__BackingField; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000A40")]
	internal ElementUnderPointer m_TopElementUnderPointers; //Field offset: 0xB0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000A41")]
	private Action isFlatChanged; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000A42")]
	private bool m_IsFlat; //Field offset: 0xC0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000A43")]
	private Action atlasChanged; //Field offset: 0xC8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000A44")]
	private HierarchyEvent hierarchyChanged; //Field offset: 0xD0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000A45")]
	private Action<IPanel> beforeUpdate; //Field offset: 0xD8

	[Token(Token = "0x14000029")]
	internal event Action atlasChanged
	{
		[Address(RVA = "0x1CA41C4", Offset = "0x1CA41C4", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60011B3")]
		internal add { } //Length: 156
		[Address(RVA = "0x1CA4260", Offset = "0x1CA4260", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60011B4")]
		internal remove { } //Length: 156
	}

	[Token(Token = "0x1400002A")]
	internal event HierarchyEvent hierarchyChanged
	{
		[Address(RVA = "0x1CA4318", Offset = "0x1CA4318", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60011B8")]
		internal add { } //Length: 156
		[Address(RVA = "0x1CA43B4", Offset = "0x1CA43B4", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60011B9")]
		internal remove { } //Length: 156
	}

	[Token(Token = "0x14000028")]
	internal event Action isFlatChanged
	{
		[Address(RVA = "0x1CA3F80", Offset = "0x1CA3F80", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60011AE")]
		internal add { } //Length: 156
		[Address(RVA = "0x1CA401C", Offset = "0x1CA401C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60011AF")]
		internal remove { } //Length: 156
	}

	[Token(Token = "0x14000027")]
	internal event Action<BaseVisualElementPanel> panelDisposed
	{
		[Address(RVA = "0x1C9DB18", Offset = "0x1C9DB18", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600117C")]
		internal add { } //Length: 176
		[Address(RVA = "0x1C9DD50", Offset = "0x1C9DD50", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600117D")]
		internal remove { } //Length: 176
	}

	[Token(Token = "0x1700035A")]
	public abstract AtlasBase atlas
	{
		[Token(Token = "0x60011B6")]
		 get { } //Length: 0
		[Token(Token = "0x60011B7")]
		 set { } //Length: 0
	}

	[Token(Token = "0x1700034B")]
	internal PanelClearSettings clearSettings
	{
		[Address(RVA = "0x1CA3AF4", Offset = "0x1CA3AF4", Length = "0x14")]
		[CompilerGenerated]
		[Token(Token = "0x600118D")]
		internal get { } //Length: 20
		[Address(RVA = "0x1CA3B08", Offset = "0x1CA3B08", Length = "0x14")]
		[CompilerGenerated]
		[Token(Token = "0x600118E")]
		internal set { } //Length: 20
	}

	[Token(Token = "0x17000357")]
	public abstract ContextType contextType
	{
		[Token(Token = "0x60011A4")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000351")]
	public internal override ContextualMenuManager contextualMenuManager
	{
		[Address(RVA = "0x1CA3B4C", Offset = "0x1CA3B4C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001199")]
		 get { } //Length: 8
		[Address(RVA = "0x1CA3B54", Offset = "0x1CA3B54", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600119A")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000350")]
	internal override ICursorManager cursorManager
	{
		[Address(RVA = "0x1CA3B3C", Offset = "0x1CA3B3C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001197")]
		internal get { } //Length: 8
		[Address(RVA = "0x1CA3B44", Offset = "0x1CA3B44", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001198")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000352")]
	internal override DataBindingManager dataBindingManager
	{
		[Address(RVA = "0x1CA3B5C", Offset = "0x1CA3B5C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600119B")]
		internal get { } //Length: 8
		[Address(RVA = "0x1CA3B64", Offset = "0x1CA3B64", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600119C")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000354")]
	public abstract EventDispatcher dispatcher
	{
		[Token(Token = "0x600119E")]
		 get { } //Length: 0
		[Token(Token = "0x600119F")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000358")]
	internal bool disposed
	{
		[Address(RVA = "0x1CA3C48", Offset = "0x1CA3C48", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011A7")]
		internal get { } //Length: 8
		[Address(RVA = "0x1CA3C50", Offset = "0x1CA3C50", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011A8")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700034C")]
	internal bool duringLayoutPhase
	{
		[Address(RVA = "0x1CA3B1C", Offset = "0x1CA3B1C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600118F")]
		internal get { } //Length: 8
		[Address(RVA = "0x1CA3B24", Offset = "0x1CA3B24", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001190")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000345")]
	public abstract FocusController focusController
	{
		[Token(Token = "0x6001179")]
		 get { } //Length: 0
		[Token(Token = "0x600117A")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000343")]
	public abstract GetViewDataDictionary getViewDataDictionary
	{
		[Token(Token = "0x6001176")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700034E")]
	internal abstract uint hierarchyVersion
	{
		[Token(Token = "0x6001192")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x17000344")]
	public abstract int IMGUIContainersCount
	{
		[Token(Token = "0x6001177")]
		 get { } //Length: 0
		[Token(Token = "0x6001178")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000340")]
	public abstract EventInterests IMGUIEventInterests
	{
		[Token(Token = "0x6001171")]
		 get { } //Length: 0
		[Token(Token = "0x6001172")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000359")]
	public bool isFlat
	{
		[Address(RVA = "0x1CA40B8", Offset = "0x1CA40B8", Length = "0x8")]
		[Token(Token = "0x60011B0")]
		 get { } //Length: 8
		[Address(RVA = "0x1C998B4", Offset = "0x1C998B4", Length = "0x44")]
		[Token(Token = "0x60011B1")]
		 set { } //Length: 68
	}

	[Token(Token = "0x17000341")]
	public abstract ScriptableObject ownerObject
	{
		[Token(Token = "0x6001173")]
		 get { } //Length: 0
		[Token(Token = "0x6001174")]
		 set { } //Length: 0
	}

	[Token(Token = "0x1700034A")]
	public float referenceSpritePixelsPerUnit
	{
		[Address(RVA = "0x1CA3AE4", Offset = "0x1CA3AE4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600118B")]
		 get { } //Length: 8
		[Address(RVA = "0x1CA3AEC", Offset = "0x1CA3AEC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600118C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700034F")]
	internal override RepaintData repaintData
	{
		[Address(RVA = "0x1CA3B2C", Offset = "0x1CA3B2C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001195")]
		internal get { } //Length: 8
		[Address(RVA = "0x1CA3B34", Offset = "0x1CA3B34", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001196")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000346")]
	public abstract IMGUIContainer rootIMGUIContainer
	{
		[Token(Token = "0x600117B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000342")]
	public abstract SavePersistentViewData saveViewData
	{
		[Token(Token = "0x6001175")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000348")]
	internal float scale
	{
		[Address(RVA = "0x1CA3ACC", Offset = "0x1CA3ACC", Length = "0x8")]
		[Token(Token = "0x6001188")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C99770", Offset = "0x1C99770", Length = "0x10C")]
		[Token(Token = "0x6001189")]
		internal set { } //Length: 268
	}

	[Token(Token = "0x17000349")]
	public override float scaledPixelsPerPoint
	{
		[Address(RVA = "0x1CA3AD4", Offset = "0x1CA3AD4", Length = "0x10")]
		[Token(Token = "0x600118A")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000355")]
	internal abstract IScheduler scheduler
	{
		[Token(Token = "0x60011A1")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x17000356")]
	internal abstract IStylePropertyAnimationSystem styleAnimationSystem
	{
		[Token(Token = "0x60011A2")]
		internal get { } //Length: 0
		[Token(Token = "0x60011A3")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 0
	}

	[Token(Token = "0x17000347")]
	internal UIElementsBridge uiElementsBridge
	{
		[Address(RVA = "0x1CA36FC", Offset = "0x1CA36FC", Length = "0x58")]
		[Token(Token = "0x600117E")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700034D")]
	internal abstract uint version
	{
		[Token(Token = "0x6001191")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x17000353")]
	public abstract VisualElement visualTree
	{
		[Token(Token = "0x600119D")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x1CA3754", Offset = "0x1CA3754", Length = "0x158")]
	[Token(Token = "0x600117F")]
	protected BaseVisualElementPanel() { }

	[Address(RVA = "0x1CA41C4", Offset = "0x1CA41C4", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60011B3")]
	internal void add_atlasChanged(Action value) { }

	[Address(RVA = "0x1CA4318", Offset = "0x1CA4318", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60011B8")]
	internal void add_hierarchyChanged(HierarchyEvent value) { }

	[Address(RVA = "0x1CA3F80", Offset = "0x1CA3F80", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60011AE")]
	internal void add_isFlatChanged(Action value) { }

	[Address(RVA = "0x1C9DB18", Offset = "0x1C9DB18", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600117C")]
	internal void add_panelDisposed(Action<BaseVisualElementPanel> value) { }

	[Token(Token = "0x6001187")]
	public abstract void ApplyStyles() { }

	[Address(RVA = "0x1C91554", Offset = "0x1C91554", Length = "0x24")]
	[Token(Token = "0x60011AC")]
	internal void ClearCachedElementUnderPointer(int pointerId, EventBase triggerEvent) { }

	[Address(RVA = "0x1CA3F24", Offset = "0x1CA3F24", Length = "0x5C")]
	[Token(Token = "0x60011AD")]
	internal void CommitElementUnderPointers() { }

	[Address(RVA = "0x1CA4728", Offset = "0x1CA4728", Length = "0x54")]
	[Token(Token = "0x60011C0")]
	internal override IGenericMenu CreateMenu() { }

	[Address(RVA = "0x1CA38AC", Offset = "0x1CA38AC", Length = "0x70")]
	[Token(Token = "0x6001180")]
	public override void Dispose() { }

	[Address(RVA = "0x1CA391C", Offset = "0x1CA391C", Length = "0x1B0")]
	[Token(Token = "0x6001181")]
	protected override void Dispose(bool disposing) { }

	[Token(Token = "0x60011B6")]
	public abstract AtlasBase get_atlas() { }

	[Address(RVA = "0x1CA3AF4", Offset = "0x1CA3AF4", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x600118D")]
	internal PanelClearSettings get_clearSettings() { }

	[Token(Token = "0x60011A4")]
	public abstract ContextType get_contextType() { }

	[Address(RVA = "0x1CA3B4C", Offset = "0x1CA3B4C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001199")]
	public override ContextualMenuManager get_contextualMenuManager() { }

	[Address(RVA = "0x1CA3B3C", Offset = "0x1CA3B3C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001197")]
	internal override ICursorManager get_cursorManager() { }

	[Address(RVA = "0x1CA3B5C", Offset = "0x1CA3B5C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600119B")]
	internal override DataBindingManager get_dataBindingManager() { }

	[Token(Token = "0x600119E")]
	public abstract EventDispatcher get_dispatcher() { }

	[Address(RVA = "0x1CA3C48", Offset = "0x1CA3C48", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011A7")]
	internal bool get_disposed() { }

	[Address(RVA = "0x1CA3B1C", Offset = "0x1CA3B1C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600118F")]
	internal bool get_duringLayoutPhase() { }

	[Token(Token = "0x6001179")]
	public abstract FocusController get_focusController() { }

	[Token(Token = "0x6001176")]
	public abstract GetViewDataDictionary get_getViewDataDictionary() { }

	[Token(Token = "0x6001192")]
	internal abstract uint get_hierarchyVersion() { }

	[Token(Token = "0x6001177")]
	public abstract int get_IMGUIContainersCount() { }

	[Token(Token = "0x6001171")]
	public abstract EventInterests get_IMGUIEventInterests() { }

	[Address(RVA = "0x1CA40B8", Offset = "0x1CA40B8", Length = "0x8")]
	[Token(Token = "0x60011B0")]
	public bool get_isFlat() { }

	[Token(Token = "0x6001173")]
	public abstract ScriptableObject get_ownerObject() { }

	[Address(RVA = "0x1CA3AE4", Offset = "0x1CA3AE4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600118B")]
	public float get_referenceSpritePixelsPerUnit() { }

	[Address(RVA = "0x1CA3B2C", Offset = "0x1CA3B2C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001195")]
	internal override RepaintData get_repaintData() { }

	[Token(Token = "0x600117B")]
	public abstract IMGUIContainer get_rootIMGUIContainer() { }

	[Token(Token = "0x6001175")]
	public abstract SavePersistentViewData get_saveViewData() { }

	[Address(RVA = "0x1CA3ACC", Offset = "0x1CA3ACC", Length = "0x8")]
	[Token(Token = "0x6001188")]
	internal float get_scale() { }

	[Address(RVA = "0x1CA3AD4", Offset = "0x1CA3AD4", Length = "0x10")]
	[Token(Token = "0x600118A")]
	public override float get_scaledPixelsPerPoint() { }

	[Token(Token = "0x60011A1")]
	internal abstract IScheduler get_scheduler() { }

	[Token(Token = "0x60011A2")]
	internal abstract IStylePropertyAnimationSystem get_styleAnimationSystem() { }

	[Address(RVA = "0x1CA36FC", Offset = "0x1CA36FC", Length = "0x58")]
	[Token(Token = "0x600117E")]
	internal UIElementsBridge get_uiElementsBridge() { }

	[Token(Token = "0x6001191")]
	internal abstract uint get_version() { }

	[Token(Token = "0x600119D")]
	public abstract VisualElement get_visualTree() { }

	[Address(RVA = "0x1CA3C58", Offset = "0x1CA3C58", Length = "0x18")]
	[Token(Token = "0x60011AA")]
	internal VisualElement GetTopElementUnderPointer(int pointerId) { }

	[Token(Token = "0x60011A9")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal abstract IVisualTreeUpdater GetUpdater(VisualTreeUpdatePhase phase) { }

	[Address(RVA = "0x1CA42FC", Offset = "0x1CA42FC", Length = "0x1C")]
	[Token(Token = "0x60011B5")]
	protected void InvokeAtlasChanged() { }

	[Address(RVA = "0x1CA446C", Offset = "0x1CA446C", Length = "0x20")]
	[Token(Token = "0x60011BB")]
	internal void InvokeBeforeUpdate() { }

	[Address(RVA = "0x1CA4450", Offset = "0x1CA4450", Length = "0x1C")]
	[Token(Token = "0x60011BA")]
	internal void InvokeHierarchyChanged(VisualElement ve, HierarchyChangeType changeType, IReadOnlyList<VisualElement> additionalContext = null) { }

	[Token(Token = "0x6001193")]
	internal abstract void OnVersionChanged(VisualElement ele, VersionChangeType changeTypeFlag) { }

	[Token(Token = "0x60011A5")]
	public abstract VisualElement Pick(Vector2 point) { }

	[Token(Token = "0x60011A6")]
	public abstract VisualElement PickAll(Vector2 point, List<VisualElement> picked) { }

	[Address(RVA = "0x1CA3C70", Offset = "0x1CA3C70", Length = "0x2B4")]
	[Token(Token = "0x60011AB")]
	internal VisualElement RecomputeTopElementUnderPointer(int pointerId, Vector2 pointerPos, EventBase triggerEvent) { }

	[Address(RVA = "0x1CA4260", Offset = "0x1CA4260", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60011B4")]
	internal void remove_atlasChanged(Action value) { }

	[Address(RVA = "0x1CA43B4", Offset = "0x1CA43B4", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60011B9")]
	internal void remove_hierarchyChanged(HierarchyEvent value) { }

	[Address(RVA = "0x1CA401C", Offset = "0x1CA401C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60011AF")]
	internal void remove_isFlatChanged(Action value) { }

	[Address(RVA = "0x1C9DD50", Offset = "0x1C9DD50", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600117D")]
	internal void remove_panelDisposed(Action<BaseVisualElementPanel> value) { }

	[Address(RVA = "0x1CA4684", Offset = "0x1CA4684", Length = "0xA4")]
	[Token(Token = "0x60011BF")]
	public override void Render() { }

	[Token(Token = "0x6001182")]
	public abstract void Repaint(Event e) { }

	[Address(RVA = "0x1CA3B6C", Offset = "0x1CA3B6C", Length = "0xDC")]
	[Token(Token = "0x60011A0")]
	internal void SendEvent(EventBase e, DispatchMode dispatchMode = 1) { }

	[Token(Token = "0x60011B7")]
	public abstract void set_atlas(AtlasBase value) { }

	[Address(RVA = "0x1CA3B08", Offset = "0x1CA3B08", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x600118E")]
	internal void set_clearSettings(PanelClearSettings value) { }

	[Address(RVA = "0x1CA3B54", Offset = "0x1CA3B54", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600119A")]
	internal void set_contextualMenuManager(ContextualMenuManager value) { }

	[Address(RVA = "0x1CA3B44", Offset = "0x1CA3B44", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001198")]
	internal override void set_cursorManager(ICursorManager value) { }

	[Address(RVA = "0x1CA3B64", Offset = "0x1CA3B64", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600119C")]
	internal override void set_dataBindingManager(DataBindingManager value) { }

	[Token(Token = "0x600119F")]
	public abstract void set_dispatcher(EventDispatcher value) { }

	[Address(RVA = "0x1CA3C50", Offset = "0x1CA3C50", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011A8")]
	private void set_disposed(bool value) { }

	[Address(RVA = "0x1CA3B24", Offset = "0x1CA3B24", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001190")]
	internal void set_duringLayoutPhase(bool value) { }

	[Token(Token = "0x600117A")]
	public abstract void set_focusController(FocusController value) { }

	[Token(Token = "0x6001178")]
	public abstract void set_IMGUIContainersCount(int value) { }

	[Token(Token = "0x6001172")]
	public abstract void set_IMGUIEventInterests(EventInterests value) { }

	[Address(RVA = "0x1C998B4", Offset = "0x1C998B4", Length = "0x44")]
	[Token(Token = "0x60011B1")]
	public void set_isFlat(bool value) { }

	[Token(Token = "0x6001174")]
	protected abstract void set_ownerObject(ScriptableObject value) { }

	[Address(RVA = "0x1CA3AEC", Offset = "0x1CA3AEC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600118C")]
	public void set_referenceSpritePixelsPerUnit(float value) { }

	[Address(RVA = "0x1CA3B34", Offset = "0x1CA3B34", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001196")]
	internal override void set_repaintData(RepaintData value) { }

	[Address(RVA = "0x1C99770", Offset = "0x1C99770", Length = "0x10C")]
	[Token(Token = "0x6001189")]
	internal void set_scale(float value) { }

	[Token(Token = "0x60011A3")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal abstract void set_styleAnimationSystem(IStylePropertyAnimationSystem value) { }

	[Address(RVA = "0x1CA40C0", Offset = "0x1CA40C0", Length = "0x104")]
	[Token(Token = "0x60011B2")]
	internal void SetSpecializedHierarchyFlagsUpdater() { }

	[Token(Token = "0x6001194")]
	internal abstract void SetUpdater(IVisualTreeUpdater updater, VisualTreeUpdatePhase phase) { }

	[Address(RVA = "0x1CA467C", Offset = "0x1CA467C", Length = "0x4")]
	[Token(Token = "0x60011BD")]
	private override void UnityEngine.UIElements.IGroupBox.OnOptionAdded(IGroupBoxOption option) { }

	[Address(RVA = "0x1CA4680", Offset = "0x1CA4680", Length = "0x4")]
	[Token(Token = "0x60011BE")]
	private override void UnityEngine.UIElements.IGroupBox.OnOptionRemoved(IGroupBoxOption option) { }

	[Token(Token = "0x6001185")]
	public abstract void UpdateAnimations() { }

	[Token(Token = "0x6001186")]
	public abstract void UpdateBindings() { }

	[Address(RVA = "0x1CA448C", Offset = "0x1CA448C", Length = "0x1F0")]
	[Token(Token = "0x60011BC")]
	internal void UpdateElementUnderPointers() { }

	[Token(Token = "0x6001183")]
	public abstract void ValidateFocus() { }

	[Token(Token = "0x6001184")]
	public abstract void ValidateLayout() { }

}

