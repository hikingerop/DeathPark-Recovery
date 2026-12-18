namespace UnityEngine.UIElements;

[Token(Token = "0x2000047")]
internal class VisualTreeBindingsUpdater : BaseVisualTreeHierarchyTrackerUpdater
{
	[Token(Token = "0x4000147")]
	private static readonly PropertyName s_BindingRequestObjectVEPropertyName; //Field offset: 0x0
	[Token(Token = "0x4000148")]
	private static readonly PropertyName s_AdditionalBindingObjectVEPropertyName; //Field offset: 0x4
	[Token(Token = "0x4000149")]
	private static readonly string s_Description; //Field offset: 0x8
	[Token(Token = "0x400014A")]
	private static readonly ProfilerMarker s_ProfilerMarker; //Field offset: 0x10
	[Token(Token = "0x400014B")]
	private static readonly ProfilerMarker s_ProfilerBindingRequestsMarker; //Field offset: 0x18
	[Token(Token = "0x400014C")]
	private static ProfilerMarker s_MarkerUpdate; //Field offset: 0x20
	[Token(Token = "0x400014D")]
	private static ProfilerMarker s_MarkerPoll; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400014E")]
	private static bool <disableBindingsThrottling>k__BackingField; //Field offset: 0x30
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400014F")]
	private readonly HashSet<VisualElement> m_ElementsWithBindings; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000150")]
	private readonly HashSet<VisualElement> m_ElementsToAdd; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000151")]
	private readonly HashSet<VisualElement> m_ElementsToRemove; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000152")]
	private long m_LastUpdateTime; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000153")]
	private HashSet<VisualElement> m_ElementsToBind; //Field offset: 0x60
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000154")]
	private Dictionary<Object, Object> <temporaryObjectCache>k__BackingField; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000155")]
	private List<IBinding> updatedBindings; //Field offset: 0x70

	[Token(Token = "0x17000043")]
	public static bool disableBindingsThrottling
	{
		[Address(RVA = "0x1B370B8", Offset = "0x1B370B8", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000206")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000042")]
	public virtual ProfilerMarker profilerMarker
	{
		[Address(RVA = "0x1B37060", Offset = "0x1B37060", Length = "0x58")]
		[Token(Token = "0x6000205")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000044")]
	public Dictionary<Object, Object> temporaryObjectCache
	{
		[Address(RVA = "0x1B373D0", Offset = "0x1B373D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600020A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1B38900", Offset = "0x1B38900", Length = "0x1A8")]
	[Token(Token = "0x6000217")]
	private static VisualTreeBindingsUpdater() { }

	[Address(RVA = "0x1B387AC", Offset = "0x1B387AC", Length = "0x154")]
	[Token(Token = "0x6000216")]
	public VisualTreeBindingsUpdater() { }

	[Address(RVA = "0x1B3770C", Offset = "0x1B3770C", Length = "0x50")]
	[Token(Token = "0x6000210")]
	private static long CurrentTime() { }

	[Address(RVA = "0x1B38790", Offset = "0x1B38790", Length = "0x1C")]
	[Token(Token = "0x6000215")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1B370B8", Offset = "0x1B370B8", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000206")]
	public static bool get_disableBindingsThrottling() { }

	[Address(RVA = "0x1B37060", Offset = "0x1B37060", Length = "0x58")]
	[Token(Token = "0x6000205")]
	public virtual ProfilerMarker get_profilerMarker() { }

	[Address(RVA = "0x1B373D0", Offset = "0x1B373D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600020A")]
	public Dictionary<Object, Object> get_temporaryObjectCache() { }

	[Address(RVA = "0x1B37248", Offset = "0x1B37248", Length = "0x88")]
	[Token(Token = "0x600020B")]
	public static IBinding GetAdditionalBinding(VisualElement ve) { }

	[Address(RVA = "0x1B37110", Offset = "0x1B37110", Length = "0x138")]
	[Token(Token = "0x6000207")]
	private IBinding GetBindingObjectFromElement(VisualElement ve) { }

	[Address(RVA = "0x1B376F4", Offset = "0x1B376F4", Length = "0x18")]
	[Token(Token = "0x600020F")]
	protected virtual void OnHierarchyChange(VisualElement ve, HierarchyChangeType type) { }

	[Address(RVA = "0x1B375FC", Offset = "0x1B375FC", Length = "0xF8")]
	[Token(Token = "0x600020E")]
	public virtual void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	[Address(RVA = "0x1B37810", Offset = "0x1B37810", Length = "0x34C")]
	[Token(Token = "0x6000212")]
	public void PerformTrackingOperations() { }

	[Address(RVA = "0x1B3775C", Offset = "0x1B3775C", Length = "0xB4")]
	[Token(Token = "0x6000211")]
	public static bool ShouldProcessBindings(long startTime) { }

	[Address(RVA = "0x1B372D0", Offset = "0x1B372D0", Length = "0x80")]
	[Token(Token = "0x6000208")]
	private void StartTracking(VisualElement ve) { }

	[Address(RVA = "0x1B373D8", Offset = "0x1B373D8", Length = "0x118")]
	[Token(Token = "0x600020C")]
	private void StartTrackingRecursive(VisualElement ve) { }

	[Address(RVA = "0x1B37350", Offset = "0x1B37350", Length = "0x80")]
	[Token(Token = "0x6000209")]
	private void StopTracking(VisualElement ve) { }

	[Address(RVA = "0x1B374F0", Offset = "0x1B374F0", Length = "0x10C")]
	[Token(Token = "0x600020D")]
	private void StopTrackingRecursive(VisualElement ve) { }

	[Address(RVA = "0x1B37B5C", Offset = "0x1B37B5C", Length = "0x5D8")]
	[Token(Token = "0x6000213")]
	public virtual void Update() { }

	[Address(RVA = "0x1B38134", Offset = "0x1B38134", Length = "0x65C")]
	[Token(Token = "0x6000214")]
	private void UpdateBindings() { }

}

