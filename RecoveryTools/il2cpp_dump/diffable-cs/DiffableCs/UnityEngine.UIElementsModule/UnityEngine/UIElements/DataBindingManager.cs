namespace UnityEngine.UIElements;

[Token(Token = "0x200002F")]
internal sealed class DataBindingManager : IDisposable
{
	[Token(Token = "0x2000032")]
	public class BindingData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000111")]
		public long version; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000112")]
		public BindingTarget target; //Field offset: 0x18
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000113")]
		public Binding binding; //Field offset: 0xB8
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000114")]
		private DataSourceContext m_LastContext; //Field offset: 0xC0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x158")]
		[Token(Token = "0x4000115")]
		private object <localDataSource>k__BackingField; //Field offset: 0x158
		[FieldOffset(Offset = "0x160")]
		[Token(Token = "0x4000116")]
		public Nullable<BindingResult> m_SourceToUILastUpdate; //Field offset: 0x160
		[FieldOffset(Offset = "0x178")]
		[Token(Token = "0x4000117")]
		public Nullable<BindingResult> m_UIToSourceLastUpdate; //Field offset: 0x178

		[Token(Token = "0x17000034")]
		public DataSourceContext context
		{
			[Address(RVA = "0x1B356E0", Offset = "0x1B356E0", Length = "0x124")]
			[Token(Token = "0x60001B1")]
			 set { } //Length: 292
		}

		[Token(Token = "0x17000033")]
		public object localDataSource
		{
			[Address(RVA = "0x1B356D0", Offset = "0x1B356D0", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60001AE")]
			 get { } //Length: 8
			[Address(RVA = "0x1B356D8", Offset = "0x1B356D8", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60001AF")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x1B3517C", Offset = "0x1B3517C", Length = "0x8")]
		[Token(Token = "0x60001B2")]
		public BindingData() { }

		[Address(RVA = "0x1B356D0", Offset = "0x1B356D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001AE")]
		public object get_localDataSource() { }

		[Address(RVA = "0x1B35184", Offset = "0x1B35184", Length = "0x20")]
		[Token(Token = "0x60001B0")]
		public void Reset() { }

		[Address(RVA = "0x1B356E0", Offset = "0x1B356E0", Length = "0x124")]
		[Token(Token = "0x60001B1")]
		public void set_context(DataSourceContext value) { }

		[Address(RVA = "0x1B356D8", Offset = "0x1B356D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001AF")]
		public void set_localDataSource(object value) { }

	}

	[Token(Token = "0x2000031")]
	private struct BindingDataCollection : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010F")]
		private Dictionary<BindingId, BindingData> m_BindingPerId; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000110")]
		private List<BindingData> m_Bindings; //Field offset: 0x8

		[Address(RVA = "0x1B35390", Offset = "0x1B35390", Length = "0x120")]
		[Token(Token = "0x60001A8")]
		public void AddBindingData(BindingData bindingData) { }

		[Address(RVA = "0x1B352D8", Offset = "0x1B352D8", Length = "0xB8")]
		[Token(Token = "0x60001A7")]
		public static BindingDataCollection Create() { }

		[Address(RVA = "0x1B35604", Offset = "0x1B35604", Length = "0xCC")]
		[Token(Token = "0x60001AD")]
		public override void Dispose() { }

		[Address(RVA = "0x1B355BC", Offset = "0x1B355BC", Length = "0x48")]
		[Token(Token = "0x60001AC")]
		public int GetBindingCount() { }

		[Address(RVA = "0x1B320A8", Offset = "0x1B320A8", Length = "0x8")]
		[Token(Token = "0x60001AB")]
		public List<BindingData> GetBindings() { }

		[Address(RVA = "0x1B354B0", Offset = "0x1B354B0", Length = "0x10C")]
		[Token(Token = "0x60001AA")]
		public bool RemoveBindingData(BindingData bindingData) { }

		[Address(RVA = "0x1B32144", Offset = "0x1B32144", Length = "0x8C")]
		[Token(Token = "0x60001A9")]
		public bool TryGetBindingData(in BindingId bindingId, out BindingData data) { }

	}

	[IsReadOnly]
	[Token(Token = "0x2000030")]
	private struct BindingRequest
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010C")]
		public readonly BindingId bindingId; //Field offset: 0x0
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x400010D")]
		public readonly Binding binding; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x400010E")]
		public readonly bool shouldProcess; //Field offset: 0xA0

		[Address(RVA = "0x1B33F58", Offset = "0x1B33F58", Length = "0x30")]
		[Token(Token = "0x60001A5")]
		public BindingRequest(in BindingId bindingId, Binding binding, bool shouldProcess = true) { }

		[Address(RVA = "0x1B33F28", Offset = "0x1B33F28", Length = "0x30")]
		[Token(Token = "0x60001A6")]
		public BindingRequest CancelRequest() { }

	}

	[IsReadOnly]
	[Token(Token = "0x2000033")]
	public struct ChangesFromUI
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000118")]
		public readonly long version; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000119")]
		public readonly Binding binding; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400011A")]
		public readonly BindingData bindingData; //Field offset: 0x10

		[Token(Token = "0x17000035")]
		public bool IsValid
		{
			[Address(RVA = "0x1B35824", Offset = "0x1B35824", Length = "0x3C")]
			[Token(Token = "0x60001B4")]
			 get { } //Length: 60
		}

		[Address(RVA = "0x1B35804", Offset = "0x1B35804", Length = "0x20")]
		[Token(Token = "0x60001B3")]
		public ChangesFromUI(BindingData bindingData) { }

		[Address(RVA = "0x1B35824", Offset = "0x1B35824", Length = "0x3C")]
		[Token(Token = "0x60001B4")]
		public bool get_IsValid() { }

	}

	[Token(Token = "0x2000034")]
	private class HierarchyBindingTracker : IDisposable
	{
		[Token(Token = "0x2000035")]
		private class HierarchicalBindingsSorter : HierarchyTraversal
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000122")]
			private HashSet<VisualElement> <boundElements>k__BackingField; //Field offset: 0x10
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000123")]
			private List<VisualElement> <results>k__BackingField; //Field offset: 0x18

			[Token(Token = "0x17000036")]
			public HashSet<VisualElement> boundElements
			{
				[Address(RVA = "0x1B35C2C", Offset = "0x1B35C2C", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x60001C1")]
				 get { } //Length: 8
				[Address(RVA = "0x1B35C34", Offset = "0x1B35C34", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x60001C2")]
				 set { } //Length: 8
			}

			[Token(Token = "0x17000037")]
			public List<VisualElement> results
			{
				[Address(RVA = "0x1B35C3C", Offset = "0x1B35C3C", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x60001C3")]
				 get { } //Length: 8
				[Address(RVA = "0x1B35C44", Offset = "0x1B35C44", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x60001C4")]
				 set { } //Length: 8
			}

			[Address(RVA = "0x1B35920", Offset = "0x1B35920", Length = "0x8")]
			[Token(Token = "0x60001C6")]
			public HierarchicalBindingsSorter() { }

			[Address(RVA = "0x1B35C2C", Offset = "0x1B35C2C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60001C1")]
			public HashSet<VisualElement> get_boundElements() { }

			[Address(RVA = "0x1B35C3C", Offset = "0x1B35C3C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60001C3")]
			public List<VisualElement> get_results() { }

			[Address(RVA = "0x1B35C34", Offset = "0x1B35C34", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60001C2")]
			public void set_boundElements(HashSet<VisualElement> value) { }

			[Address(RVA = "0x1B35C44", Offset = "0x1B35C44", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60001C4")]
			public void set_results(List<VisualElement> value) { }

			[Address(RVA = "0x1B35C4C", Offset = "0x1B35C4C", Length = "0xE4")]
			[Token(Token = "0x60001C5")]
			public virtual void TraverseRecursive(VisualElement element, int depth) { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400011B")]
		private readonly BaseVisualElementPanel m_Panel; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400011C")]
		private readonly HierarchicalBindingsSorter m_BindingSorter; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400011D")]
		private readonly Dictionary<VisualElement, BindingDataCollection> m_BindingDataPerElement; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400011E")]
		private readonly HashSet<VisualElement> m_BoundElements; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400011F")]
		private readonly List<VisualElement> m_OrderedBindings; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000120")]
		private bool m_IsDirty; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000121")]
		private EventCallback<PropertyChangedEvent, Dictionary`2<VisualElement, BindingDataCollection>> m_OnPropertyChanged; //Field offset: 0x40

		[Address(RVA = "0x1B31160", Offset = "0x1B31160", Length = "0x19C")]
		[Token(Token = "0x60001B7")]
		public HierarchyBindingTracker(BaseVisualElementPanel panel) { }

		[Address(RVA = "0x1B33AE8", Offset = "0x1B33AE8", Length = "0x31C")]
		[Token(Token = "0x60001BF")]
		public override void Dispose() { }

		[Address(RVA = "0x1B31CC8", Offset = "0x1B31CC8", Length = "0x44")]
		[Token(Token = "0x60001B6")]
		public List<VisualElement> GetBoundElements() { }

		[Address(RVA = "0x1B31C6C", Offset = "0x1B31C6C", Length = "0x48")]
		[Token(Token = "0x60001B5")]
		public int GetTrackedElementsCount() { }

		[Address(RVA = "0x1B33378", Offset = "0x1B33378", Length = "0x58")]
		[Token(Token = "0x60001BA")]
		public bool IsTrackingElement(VisualElement element) { }

		[Address(RVA = "0x1B35928", Offset = "0x1B35928", Length = "0x268")]
		[Token(Token = "0x60001BC")]
		private void OnPropertyChanged(PropertyChangedEvent evt, Dictionary<VisualElement, BindingDataCollection> bindingCollection) { }

		[Address(RVA = "0x1B35860", Offset = "0x1B35860", Length = "0xC0")]
		[Token(Token = "0x60001C0")]
		private void OrderBindings(VisualElement root) { }

		[Address(RVA = "0x1B34A20", Offset = "0x1B34A20", Length = "0xC")]
		[Token(Token = "0x60001B8")]
		public void SetDirty() { }

		[Address(RVA = "0x1B32B2C", Offset = "0x1B32B2C", Length = "0x1B8")]
		[Token(Token = "0x60001BB")]
		public void StartTrackingBinding(VisualElement element, BindingData binding) { }

		[Address(RVA = "0x1B3304C", Offset = "0x1B3304C", Length = "0x180")]
		[Token(Token = "0x60001BD")]
		public void StopTrackingBinding(VisualElement element, BindingData binding) { }

		[Address(RVA = "0x1B33670", Offset = "0x1B33670", Length = "0xD0")]
		[Token(Token = "0x60001BE")]
		public void StopTrackingElement(VisualElement element) { }

		[Address(RVA = "0x1B32040", Offset = "0x1B32040", Length = "0x68")]
		[Token(Token = "0x60001B9")]
		public bool TryGetBindingCollection(VisualElement element, out BindingDataCollection collection) { }

	}

	[Token(Token = "0x2000036")]
	private class HierarchyDataSourceTracker : IDisposable
	{
		[Token(Token = "0x2000038")]
		private class InvalidateDataSourcesTraversal : HierarchyTraversal
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000130")]
			private readonly HierarchyDataSourceTracker m_DataSourceTracker; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000131")]
			private readonly HashSet<VisualElement> m_VisitedElements; //Field offset: 0x18

			[Address(RVA = "0x1B35E9C", Offset = "0x1B35E9C", Length = "0x88")]
			[Token(Token = "0x60001E3")]
			public InvalidateDataSourcesTraversal(HierarchyDataSourceTracker dataSourceTracker) { }

			[Address(RVA = "0x1B360A8", Offset = "0x1B360A8", Length = "0x288")]
			[Token(Token = "0x60001E4")]
			public void Invalidate(List<VisualElement> addedOrMovedElements, HashSet<VisualElement> removedElements) { }

			[Address(RVA = "0x1B36734", Offset = "0x1B36734", Length = "0xD8")]
			[Token(Token = "0x60001E5")]
			public virtual void TraverseRecursive(VisualElement element, int depth) { }

		}

		[Token(Token = "0x2000039")]
		private class ObjectComparer : IEqualityComparer<Object>
		{

			[Address(RVA = "0x1B35E94", Offset = "0x1B35E94", Length = "0x8")]
			[Token(Token = "0x60001E8")]
			public ObjectComparer() { }

			[Address(RVA = "0x1B3680C", Offset = "0x1B3680C", Length = "0x7C")]
			[Token(Token = "0x60001E6")]
			private override bool System.Collections.Generic.IEqualityComparer<System.Object>.Equals(object x, object y) { }

			[Address(RVA = "0x1B36888", Offset = "0x1B36888", Length = "0xC")]
			[Token(Token = "0x60001E7")]
			private override int System.Collections.Generic.IEqualityComparer<System.Object>.GetHashCode(object obj) { }

		}

		[Token(Token = "0x2000037")]
		private class SourceInfo
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400012D")]
			private HashSet<PropertyPath> m_DetectedChanges; //Field offset: 0x10
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400012E")]
			private long <lastVersion>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400012F")]
			private int <refCount>k__BackingField; //Field offset: 0x20

			[Token(Token = "0x1700003A")]
			public HashSet<PropertyPath> detectedChanges
			{
				[Address(RVA = "0x1B3663C", Offset = "0x1B3663C", Length = "0x78")]
				[Token(Token = "0x60001E0")]
				 get { } //Length: 120
			}

			[Token(Token = "0x1700003B")]
			public HashSet<PropertyPath> detectedChangesNoAlloc
			{
				[Address(RVA = "0x1B3672C", Offset = "0x1B3672C", Length = "0x8")]
				[Token(Token = "0x60001E1")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000038")]
			public long lastVersion
			{
				[Address(RVA = "0x1B3670C", Offset = "0x1B3670C", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x60001DC")]
				 get { } //Length: 8
				[Address(RVA = "0x1B36714", Offset = "0x1B36714", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x60001DD")]
				 set { } //Length: 8
			}

			[Token(Token = "0x17000039")]
			public int refCount
			{
				[Address(RVA = "0x1B3671C", Offset = "0x1B3671C", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x60001DE")]
				 get { } //Length: 8
				[Address(RVA = "0x1B36724", Offset = "0x1B36724", Length = "0x8")]
				[CompilerGenerated]
				[Token(Token = "0x60001DF")]
				 set { } //Length: 8
			}

			[Address(RVA = "0x1B35E00", Offset = "0x1B35E00", Length = "0x8")]
			[Token(Token = "0x60001E2")]
			public SourceInfo() { }

			[Address(RVA = "0x1B3663C", Offset = "0x1B3663C", Length = "0x78")]
			[Token(Token = "0x60001E0")]
			public HashSet<PropertyPath> get_detectedChanges() { }

			[Address(RVA = "0x1B3672C", Offset = "0x1B3672C", Length = "0x8")]
			[Token(Token = "0x60001E1")]
			public HashSet<PropertyPath> get_detectedChangesNoAlloc() { }

			[Address(RVA = "0x1B3670C", Offset = "0x1B3670C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60001DC")]
			public long get_lastVersion() { }

			[Address(RVA = "0x1B3671C", Offset = "0x1B3671C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60001DE")]
			public int get_refCount() { }

			[Address(RVA = "0x1B36714", Offset = "0x1B36714", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60001DD")]
			public void set_lastVersion(long value) { }

			[Address(RVA = "0x1B36724", Offset = "0x1B36724", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60001DF")]
			public void set_refCount(int value) { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000124")]
		private readonly List<SourceInfo> m_SourceInfosPool; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000125")]
		private readonly DataBindingManager m_DataBindingManager; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000126")]
		private readonly Dictionary<VisualElement, DataSourceContext> m_ResolvedHierarchicalDataSourceContext; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000127")]
		private readonly Dictionary<Binding, Int32> m_BindingRefCount; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000128")]
		private readonly Dictionary<Object, SourceInfo> m_SourceInfos; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000129")]
		private readonly HashSet<Object> m_SourcesToRemove; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400012A")]
		private readonly InvalidateDataSourcesTraversal m_InvalidateResolvedDataSources; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400012B")]
		private readonly EventHandler<BindablePropertyChangedEventArgs> m_Handler; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400012C")]
		private readonly EventCallback<PropertyChangedEvent, VisualElement> m_VisualElementHandler; //Field offset: 0x50

		[Address(RVA = "0x1B30ED4", Offset = "0x1B30ED4", Length = "0x28C")]
		[Token(Token = "0x60001C9")]
		public HierarchyDataSourceTracker(DataBindingManager manager) { }

		[Address(RVA = "0x1B31EF0", Offset = "0x1B31EF0", Length = "0x9C")]
		[Token(Token = "0x60001D1")]
		public void ClearChangesFromSource(object dataSource) { }

		[Address(RVA = "0x1B34E74", Offset = "0x1B34E74", Length = "0x308")]
		[Token(Token = "0x60001DB")]
		public void ClearSourceCache() { }

		[Address(RVA = "0x1B326C8", Offset = "0x1B326C8", Length = "0x1B8")]
		[Token(Token = "0x60001CB")]
		internal void DecreaseBindingRefCount(ref BindingData bindingData) { }

		[Address(RVA = "0x1B34A64", Offset = "0x1B34A64", Length = "0x204")]
		[Token(Token = "0x60001CE")]
		internal void DecreaseRefCount(object dataSource) { }

		[Address(RVA = "0x1B33E04", Offset = "0x1B33E04", Length = "0x124")]
		[Token(Token = "0x60001DA")]
		public override void Dispose() { }

		[Address(RVA = "0x1B31E58", Offset = "0x1B31E58", Length = "0x84")]
		[Token(Token = "0x60001D0")]
		public HashSet<PropertyPath> GetChangesFromSource(object dataSource) { }

		[Address(RVA = "0x1B36330", Offset = "0x1B36330", Length = "0x25C")]
		[Token(Token = "0x60001D8")]
		internal DataSourceContext GetHierarchicalDataSourceContext(VisualElement element) { }

		[Address(RVA = "0x1B35D30", Offset = "0x1B35D30", Length = "0xD0")]
		[Token(Token = "0x60001C7")]
		private SourceInfo GetPooledSourceInfo() { }

		[Address(RVA = "0x1B31804", Offset = "0x1B31804", Length = "0x454")]
		[Token(Token = "0x60001D3")]
		public DataSourceContext GetResolvedDataSourceContext(VisualElement element, BindingData bindingData) { }

		[Address(RVA = "0x1B31310", Offset = "0x1B31310", Length = "0x50")]
		[Token(Token = "0x60001CF")]
		public int GetTrackedDataSourcesCount() { }

		[Address(RVA = "0x1B32978", Offset = "0x1B32978", Length = "0x1B4")]
		[Token(Token = "0x60001CA")]
		internal void IncreaseBindingRefCount(ref BindingData bindingData) { }

		[Address(RVA = "0x1B34C68", Offset = "0x1B34C68", Length = "0x1F8")]
		[Token(Token = "0x60001CC")]
		internal void IncreaseRefCount(object dataSource) { }

		[Address(RVA = "0x1B33754", Offset = "0x1B33754", Length = "0x2E0")]
		[Token(Token = "0x60001D2")]
		public void InvalidateCachedDataSource(HashSet<VisualElement> elements, HashSet<VisualElement> removedElements) { }

		[Address(RVA = "0x1B35F24", Offset = "0x1B35F24", Length = "0xC0")]
		[Token(Token = "0x60001CD")]
		private void OnVisualElementPropertyChanged(PropertyChangedEvent evt, VisualElement element) { }

		[Address(RVA = "0x1B35E08", Offset = "0x1B35E08", Length = "0x8C")]
		[Token(Token = "0x60001C8")]
		private void ReleasePooledSourceInfo(SourceInfo info) { }

		[Address(RVA = "0x1B366B4", Offset = "0x1B366B4", Length = "0x58")]
		[Token(Token = "0x60001D9")]
		internal void RemoveHierarchyDataSourceContextFromElement(VisualElement element) { }

		[Address(RVA = "0x1B3658C", Offset = "0x1B3658C", Length = "0xB0")]
		[Token(Token = "0x60001D4")]
		private void TrackPropertyChanges(object sender, BindablePropertyChangedEventArgs args) { }

		[Address(RVA = "0x1B35FE4", Offset = "0x1B35FE4", Length = "0xC4")]
		[Token(Token = "0x60001D5")]
		private void TrackPropertyChanges(object sender, PropertyPath propertyPath) { }

		[Address(RVA = "0x1B31374", Offset = "0x1B31374", Length = "0x98")]
		[Token(Token = "0x60001D6")]
		public bool TryGetLastVersion(object source, out long version) { }

		[Address(RVA = "0x1B31420", Offset = "0x1B31420", Length = "0xA0")]
		[Token(Token = "0x60001D7")]
		public void UpdateVersion(object source, long version) { }

	}

	[Token(Token = "0x200003A")]
	private struct IgnoreUIChangesData
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000132")]
		public VisualElement element; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000133")]
		public Binding binding; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000134")]
		public BindingId bindingId; //Field offset: 0x10

		[Address(RVA = "0x1B35B90", Offset = "0x1B35B90", Length = "0x9C")]
		[Token(Token = "0x60001E9")]
		public bool ShouldIgnoreChange(VisualElement ve, Binding b, BindingId id) { }

	}

	[Token(Token = "0x200003B")]
	internal struct IgnoreUIChangesScope : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000135")]
		private IgnoreUIChangesData m_ScopeData; //Field offset: 0x0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000136")]
		private DataBindingManager manager; //Field offset: 0xA8

		[Address(RVA = "0x1B31DCC", Offset = "0x1B31DCC", Length = "0x70")]
		[Token(Token = "0x60001EA")]
		internal IgnoreUIChangesScope(DataBindingManager manager, VisualElement target, BindingId bindingId, Binding binding) { }

		[Address(RVA = "0x1B36894", Offset = "0x1B36894", Length = "0x20")]
		[Token(Token = "0x60001EB")]
		public override void Dispose() { }

	}

	[Token(Token = "0x4000102")]
	private static readonly PropertyName k_RequestBindingPropertyName; //Field offset: 0x0
	[Token(Token = "0x4000103")]
	private static readonly BindingId k_ClearBindingsToken; //Field offset: 0x8
	[Token(Token = "0x4000104")]
	internal static BindingLogLevel globalLogLevel; //Field offset: 0xA0
	[Token(Token = "0x4000106")]
	private static readonly List<BindingData> s_Empty; //Field offset: 0xA8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000101")]
	private readonly List<BindingData> m_BindingDataLocalPool; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000105")]
	private Nullable<BindingLogLevel> m_LogLevel; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000107")]
	private readonly BaseVisualElementPanel m_Panel; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000108")]
	private readonly HierarchyDataSourceTracker m_DataSourceTracker; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000109")]
	private readonly HierarchyBindingTracker m_BindingsTracker; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400010A")]
	private readonly List<ChangesFromUI> m_DetectedChangesFromUI; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400010B")]
	private IgnoreUIChangesData m_IgnoreUIChangesData; //Field offset: 0x40

	[Token(Token = "0x17000032")]
	internal BindingLogLevel logLevel
	{
		[Address(RVA = "0x1B30C60", Offset = "0x1B30C60", Length = "0x140")]
		[Token(Token = "0x6000181")]
		internal get { } //Length: 320
		[Address(RVA = "0x1B22814", Offset = "0x1B22814", Length = "0x70")]
		[Token(Token = "0x6000182")]
		internal set { } //Length: 112
	}

	[Address(RVA = "0x1B351A4", Offset = "0x1B351A4", Length = "0x134")]
	[Token(Token = "0x60001A4")]
	private static DataBindingManager() { }

	[Address(RVA = "0x1B30DA0", Offset = "0x1B30DA0", Length = "0x134")]
	[Token(Token = "0x6000184")]
	internal DataBindingManager(BaseVisualElementPanel panel) { }

	[Address(RVA = "0x1B34798", Offset = "0x1B34798", Length = "0xD0")]
	[Token(Token = "0x600019D")]
	internal static bool AnyPendingBindingRequests(VisualElement element) { }

	[Address(RVA = "0x1B31610", Offset = "0x1B31610", Length = "0x90")]
	[Token(Token = "0x600018A")]
	internal void CacheSourceBindingResult(BindingData bindingData, BindingResult result) { }

	[Address(RVA = "0x1B314C0", Offset = "0x1B314C0", Length = "0x8C")]
	[Token(Token = "0x6000188")]
	internal void CacheUIBindingResult(BindingData bindingData, BindingResult result) { }

	[Address(RVA = "0x1B344A4", Offset = "0x1B344A4", Length = "0x2F4")]
	[Token(Token = "0x600019C")]
	private void ClearAllBindings(VisualElement element) { }

	[Address(RVA = "0x1B31EDC", Offset = "0x1B31EDC", Length = "0x14")]
	[Token(Token = "0x6000192")]
	internal void ClearChangesFromSource(object dataSource) { }

	[Address(RVA = "0x1B34E60", Offset = "0x1B34E60", Length = "0x14")]
	[Token(Token = "0x60001A1")]
	public void ClearSourceCache() { }

	[Address(RVA = "0x1B333D0", Offset = "0x1B333D0", Length = "0x2A0")]
	[Token(Token = "0x600019A")]
	private static void CreateBindingRequest(VisualElement target, in BindingId bindingId, Binding binding, bool isTransferring) { }

	[Address(RVA = "0x1B34A04", Offset = "0x1B34A04", Length = "0x1C")]
	[Token(Token = "0x600019F")]
	public void DirtyBindingOrder() { }

	[Address(RVA = "0x1B33A34", Offset = "0x1B33A34", Length = "0xB4")]
	[Token(Token = "0x6000199")]
	public override void Dispose() { }

	[Address(RVA = "0x1B30C60", Offset = "0x1B30C60", Length = "0x140")]
	[Token(Token = "0x6000181")]
	internal BindingLogLevel get_logLevel() { }

	[Address(RVA = "0x1B31F8C", Offset = "0x1B31F8C", Length = "0xB4")]
	[Token(Token = "0x6000193")]
	internal List<BindingData> GetBindingData(VisualElement element) { }

	[Address(RVA = "0x1B31CB4", Offset = "0x1B31CB4", Length = "0x14")]
	[Token(Token = "0x600018E")]
	internal IEnumerable<VisualElement> GetBoundElements() { }

	[Address(RVA = "0x1B31C58", Offset = "0x1B31C58", Length = "0x14")]
	[Token(Token = "0x600018D")]
	internal int GetBoundElementsCount() { }

	[Address(RVA = "0x1B31E44", Offset = "0x1B31E44", Length = "0x14")]
	[Token(Token = "0x6000191")]
	internal HashSet<PropertyPath> GetChangedDetectedFromSource(object dataSource) { }

	[Address(RVA = "0x1B31E3C", Offset = "0x1B31E3C", Length = "0x8")]
	[Token(Token = "0x6000190")]
	internal List<ChangesFromUI> GetChangedDetectedFromUI() { }

	[Address(RVA = "0x1B32880", Offset = "0x1B32880", Length = "0xF8")]
	[Token(Token = "0x60001A2")]
	public BindingData GetPooledBindingData(BindingTarget target, Binding binding) { }

	[Address(RVA = "0x1B31764", Offset = "0x1B31764", Length = "0xA0")]
	[Token(Token = "0x600018C")]
	internal DataSourceContext GetResolvedDataSourceContext(VisualElement element, BindingData bindingData) { }

	[Address(RVA = "0x1B312FC", Offset = "0x1B312FC", Length = "0x14")]
	[Token(Token = "0x6000185")]
	internal int GetTrackedDataSourcesCount() { }

	[Address(RVA = "0x1B31D0C", Offset = "0x1B31D0C", Length = "0xC0")]
	[Token(Token = "0x600018F")]
	public IgnoreUIChangesScope IgnoreChangesScope(VisualElement target, BindingId bindingId, Binding binding) { }

	[Address(RVA = "0x1B33740", Offset = "0x1B33740", Length = "0x14")]
	[Token(Token = "0x6000198")]
	public void InvalidateCachedDataSource(HashSet<VisualElement> addedOrMovedElements, HashSet<VisualElement> removedElements) { }

	[Address(RVA = "0x1B33F88", Offset = "0x1B33F88", Length = "0x51C")]
	[Token(Token = "0x600019B")]
	public void ProcessBindingRequests(VisualElement element) { }

	[Address(RVA = "0x1B321D0", Offset = "0x1B321D0", Length = "0x4F8")]
	[Token(Token = "0x6000195")]
	internal void RegisterBinding(VisualElement element, in BindingId bindingId, Binding binding) { }

	[Address(RVA = "0x1B331CC", Offset = "0x1B331CC", Length = "0x78")]
	[Token(Token = "0x60001A3")]
	public void ReleasePoolBindingData(BindingData data) { }

	[Address(RVA = "0x1B22910", Offset = "0x1B22910", Length = "0x8")]
	[Token(Token = "0x6000183")]
	internal void ResetLogLevel() { }

	[Address(RVA = "0x1B22814", Offset = "0x1B22814", Length = "0x70")]
	[Token(Token = "0x6000182")]
	internal void set_logLevel(BindingLogLevel value) { }

	[Address(RVA = "0x1B34A2C", Offset = "0x1B34A2C", Length = "0x38")]
	[Token(Token = "0x60001A0")]
	public void TrackDataSource(object previous, object current) { }

	[Address(RVA = "0x1B33244", Offset = "0x1B33244", Length = "0x134")]
	[Token(Token = "0x6000197")]
	internal void TransferBindingRequests(VisualElement element) { }

	[Address(RVA = "0x1B320B0", Offset = "0x1B320B0", Length = "0x94")]
	[Token(Token = "0x6000194")]
	internal bool TryGetBindingData(VisualElement element, in BindingId bindingId, out BindingData bindingData) { }

	[Address(RVA = "0x1B34868", Offset = "0x1B34868", Length = "0x19C")]
	[Token(Token = "0x600019E")]
	internal static bool TryGetBindingRequest(VisualElement element, in BindingId bindingId, out Binding binding) { }

	[Address(RVA = "0x1B316A0", Offset = "0x1B316A0", Length = "0xC4")]
	[Token(Token = "0x600018B")]
	internal bool TryGetLastSourceBindingResult(BindingData bindingData, out BindingResult result) { }

	[Address(RVA = "0x1B3154C", Offset = "0x1B3154C", Length = "0xC4")]
	[Token(Token = "0x6000189")]
	internal bool TryGetLastUIBindingResult(BindingData bindingData, out BindingResult result) { }

	[Address(RVA = "0x1B31360", Offset = "0x1B31360", Length = "0x14")]
	[Token(Token = "0x6000186")]
	internal bool TryGetLastVersion(object source, out long version) { }

	[Address(RVA = "0x1B32CE4", Offset = "0x1B32CE4", Length = "0x368")]
	[Token(Token = "0x6000196")]
	internal void UnregisterBinding(VisualElement element, in BindingId bindingId) { }

	[Address(RVA = "0x1B3140C", Offset = "0x1B3140C", Length = "0x14")]
	[Token(Token = "0x6000187")]
	internal void UpdateVersion(object source, long version) { }

}

