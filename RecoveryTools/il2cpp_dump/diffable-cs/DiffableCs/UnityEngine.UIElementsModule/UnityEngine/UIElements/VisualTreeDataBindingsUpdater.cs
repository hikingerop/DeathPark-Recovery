namespace UnityEngine.UIElements;

[Token(Token = "0x2000049")]
internal class VisualTreeDataBindingsUpdater : BaseVisualTreeUpdater
{
	[CompilerGenerated]
	[Token(Token = "0x200004B")]
	private sealed class <>c
	{
		[Token(Token = "0x400016B")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400016C")]
		public static Predicate<VisualElement> <>9__29_0; //Field offset: 0x8

		[Address(RVA = "0x1B3B23C", Offset = "0x1B3B23C", Length = "0x5C")]
		[Token(Token = "0x600022A")]
		private static <>c() { }

		[Address(RVA = "0x1B3B298", Offset = "0x1B3B298", Length = "0x8")]
		[Token(Token = "0x600022B")]
		public <>c() { }

		[Address(RVA = "0x1B3B2A0", Offset = "0x1B3B2A0", Length = "0x28")]
		[Token(Token = "0x600022C")]
		internal bool <ProcessDataSourceChangedRequests>b__29_0(VisualElement e) { }

	}

	[IsReadOnly]
	[Token(Token = "0x200004A")]
	private struct VersionInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000169")]
		public readonly object source; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400016A")]
		public readonly long version; //Field offset: 0x8

		[Address(RVA = "0x1B3ADE4", Offset = "0x1B3ADE4", Length = "0x8")]
		[Token(Token = "0x6000229")]
		public VersionInfo(object source, long version) { }

	}

	[Token(Token = "0x4000159")]
	private static readonly ProfilerMarker s_UpdateProfilerMarker; //Field offset: 0x0
	[Token(Token = "0x400015A")]
	private static readonly ProfilerMarker s_ProcessBindingRequestsProfilerMarker; //Field offset: 0x8
	[Token(Token = "0x400015B")]
	private static readonly ProfilerMarker s_ProcessDataSourcesProfilerMarker; //Field offset: 0x10
	[Token(Token = "0x400015C")]
	private static readonly ProfilerMarker s_ShouldUpdateBindingProfilerMarker; //Field offset: 0x18
	[Token(Token = "0x400015D")]
	private static readonly ProfilerMarker s_UpdateBindingProfilerMarker; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400015E")]
	private readonly BindingUpdater m_Updater; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400015F")]
	private readonly List<VisualElement> m_BindingRegistrationRequests; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000160")]
	private readonly HashSet<VisualElement> m_DataSourceChangedRequests; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000161")]
	private readonly HashSet<VisualElement> m_RemovedElements; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000162")]
	private readonly List<VisualElement> m_BoundsElement; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000163")]
	private readonly List<VersionInfo> m_VersionChanges; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000164")]
	private readonly HashSet<Object> m_TrackedObjects; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000165")]
	private readonly HashSet<Binding> m_RanUpdate; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000166")]
	private readonly HashSet<Object> m_KnownSources; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000167")]
	private readonly HashSet<Binding> m_DirtyBindings; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000168")]
	private BaseVisualElementPanel m_AttachedPanel; //Field offset: 0x78

	[Token(Token = "0x17000045")]
	private DataBindingManager bindingManager
	{
		[Address(RVA = "0x1B38AA8", Offset = "0x1B38AA8", Length = "0x28")]
		[Token(Token = "0x6000218")]
		private get { } //Length: 40
	}

	[Token(Token = "0x17000046")]
	public virtual ProfilerMarker profilerMarker
	{
		[Address(RVA = "0x1B38AD0", Offset = "0x1B38AD0", Length = "0x58")]
		[Token(Token = "0x6000219")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1B3B0C8", Offset = "0x1B3B0C8", Length = "0x174")]
	[Token(Token = "0x6000228")]
	private static VisualTreeDataBindingsUpdater() { }

	[Address(RVA = "0x1B38B28", Offset = "0x1B38B28", Length = "0x274")]
	[Token(Token = "0x600021A")]
	public VisualTreeDataBindingsUpdater() { }

	[Address(RVA = "0x1B391DC", Offset = "0x1B391DC", Length = "0xF8")]
	[Token(Token = "0x600021D")]
	private void CacheAndLogBindingResult(bool appliedOnUiCache, in BindingData bindingData, in BindingResult result) { }

	[Address(RVA = "0x1B3B058", Offset = "0x1B3B058", Length = "0x4C")]
	[Token(Token = "0x6000224")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1B38AA8", Offset = "0x1B38AA8", Length = "0x28")]
	[Token(Token = "0x6000218")]
	private DataBindingManager get_bindingManager() { }

	[Address(RVA = "0x1B38AD0", Offset = "0x1B38AD0", Length = "0x58")]
	[Token(Token = "0x6000219")]
	public virtual ProfilerMarker get_profilerMarker() { }

	[Address(RVA = "0x1B3ABF0", Offset = "0x1B3ABF0", Length = "0x1F4")]
	[Token(Token = "0x6000220")]
	private ValueTuple<Boolean, Int64> GetDataSourceVersion(object source) { }

	[Address(RVA = "0x1B3ADEC", Offset = "0x1B3ADEC", Length = "0x180")]
	[Token(Token = "0x6000221")]
	private bool IsPrefix(in PropertyPath prefix, in PropertyPath path) { }

	[Address(RVA = "0x1B392D4", Offset = "0x1B392D4", Length = "0x154")]
	[Token(Token = "0x600021E")]
	private void LogResult(in BindingResult result) { }

	[Address(RVA = "0x1B38D9C", Offset = "0x1B38D9C", Length = "0x39C")]
	[Token(Token = "0x600021B")]
	protected void OnHierarchyChange(VisualElement ve, HierarchyChangeType type, IReadOnlyList<VisualElement> additionalContext = null) { }

	[Address(RVA = "0x1B3AF6C", Offset = "0x1B3AF6C", Length = "0xEC")]
	[Token(Token = "0x6000223")]
	private void OnPanelChanged(BaseVisualElementPanel p) { }

	[Address(RVA = "0x1B39138", Offset = "0x1B39138", Length = "0xA4")]
	[Token(Token = "0x600021C")]
	public virtual void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	[Address(RVA = "0x1B3A30C", Offset = "0x1B3A30C", Length = "0x20C")]
	[Token(Token = "0x6000225")]
	private void ProcessAllBindingRequests() { }

	[Address(RVA = "0x1B3B0A4", Offset = "0x1B3B0A4", Length = "0x24")]
	[Token(Token = "0x6000226")]
	private void ProcessBindingRequests(VisualElement element) { }

	[Address(RVA = "0x1B3A518", Offset = "0x1B3A518", Length = "0x260")]
	[Token(Token = "0x6000222")]
	private void ProcessDataSourceChangedRequests() { }

	[Address(RVA = "0x1B3A778", Offset = "0x1B3A778", Length = "0x478")]
	[Token(Token = "0x6000227")]
	private void ProcessPropertyChangedEvents(HashSet<Binding> ranUpdate) { }

	[Address(RVA = "0x1B39428", Offset = "0x1B39428", Length = "0xEE4")]
	[Token(Token = "0x600021F")]
	public virtual void Update() { }

}

