namespace UnityEngine.UIElements.Internal;

[Token(Token = "0x2000601")]
internal class MultiColumnCollectionHeader : VisualElement, IDisposable
{
	[CompilerGenerated]
	[Token(Token = "0x2000606")]
	private sealed class <>c__DisplayClass67_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400163C")]
		public Column column; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400163D")]
		public MultiColumnCollectionHeader <>4__this; //Field offset: 0x18

		[Address(RVA = "0x1C15A24", Offset = "0x1C15A24", Length = "0x8")]
		[Token(Token = "0x6002A1F")]
		public <>c__DisplayClass67_0() { }

		[Address(RVA = "0x1C177A0", Offset = "0x1C177A0", Length = "0x24")]
		[Token(Token = "0x6002A20")]
		internal void <OnContextualMenuManipulator>b__1(DropdownMenuAction a) { }

		[Address(RVA = "0x1C177C4", Offset = "0x1C177C4", Length = "0x80")]
		[Token(Token = "0x6002A21")]
		internal Status <OnContextualMenuManipulator>b__2(DropdownMenuAction a) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000607")]
	private sealed class <>c__DisplayClass73_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400163E")]
		public Column column; //Field offset: 0x10

		[Address(RVA = "0x1C1632C", Offset = "0x1C1632C", Length = "0x8")]
		[Token(Token = "0x6002A22")]
		public <>c__DisplayClass73_0() { }

		[Address(RVA = "0x1C17844", Offset = "0x1C17844", Length = "0x88")]
		[Token(Token = "0x6002A23")]
		internal bool <UpdateSortColumnDescriptionsOnClick>b__0(SortColumnDescription d) { }

	}

	[Token(Token = "0x2000604")]
	public class ColumnData
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001638")]
		private MultiColumnHeaderColumn <control>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001639")]
		private MultiColumnHeaderColumnResizeHandle <resizeHandle>k__BackingField; //Field offset: 0x18

		[Token(Token = "0x17000AD6")]
		public MultiColumnHeaderColumn control
		{
			[Address(RVA = "0x1C17780", Offset = "0x1C17780", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6002A19")]
			 get { } //Length: 8
			[Address(RVA = "0x1C17788", Offset = "0x1C17788", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6002A1A")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000AD7")]
		public MultiColumnHeaderColumnResizeHandle resizeHandle
		{
			[Address(RVA = "0x1C17790", Offset = "0x1C17790", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6002A1B")]
			 get { } //Length: 8
			[Address(RVA = "0x1C17798", Offset = "0x1C17798", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6002A1C")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x1C145B8", Offset = "0x1C145B8", Length = "0x8")]
		[Token(Token = "0x6002A1D")]
		public ColumnData() { }

		[Address(RVA = "0x1C17780", Offset = "0x1C17780", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002A19")]
		public MultiColumnHeaderColumn get_control() { }

		[Address(RVA = "0x1C17790", Offset = "0x1C17790", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002A1B")]
		public MultiColumnHeaderColumnResizeHandle get_resizeHandle() { }

		[Address(RVA = "0x1C17788", Offset = "0x1C17788", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002A1A")]
		public void set_control(MultiColumnHeaderColumn value) { }

		[Address(RVA = "0x1C17798", Offset = "0x1C17798", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002A1C")]
		public void set_resizeHandle(MultiColumnHeaderColumnResizeHandle value) { }

	}

	[Token(Token = "0x2000605")]
	private struct SortedColumnState
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400163A")]
		public SortColumnDescription columnDesc; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400163B")]
		public SortDirection direction; //Field offset: 0x8

		[Address(RVA = "0x1C13528", Offset = "0x1C13528", Length = "0xC")]
		[Token(Token = "0x6002A1E")]
		public SortedColumnState(SortColumnDescription desc, SortDirection dir) { }

	}

	[Token(Token = "0x2000602")]
	private class ViewState
	{
		[Token(Token = "0x2000603")]
		private struct ColumnState
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001633")]
			public int index; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001634")]
			public string name; //Field offset: 0x8
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4001635")]
			public float actualWidth; //Field offset: 0x10
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4001636")]
			public Length width; //Field offset: 0x14
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4001637")]
			public bool visible; //Field offset: 0x1C

		}

		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		[Token(Token = "0x4001630")]
		private bool m_HasPersistedData; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		[Token(Token = "0x4001631")]
		private List<SortColumnDescription> m_SortDescriptions; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		[Token(Token = "0x4001632")]
		private List<ColumnState> m_OrderedColumnStates; //Field offset: 0x20

		[Address(RVA = "0x1C176BC", Offset = "0x1C176BC", Length = "0xC4")]
		[Token(Token = "0x6002A18")]
		public ViewState() { }

		[Address(RVA = "0x1C1660C", Offset = "0x1C1660C", Length = "0x3C0")]
		[Token(Token = "0x6002A17")]
		internal void Apply(MultiColumnCollectionHeader header) { }

		[Address(RVA = "0x1C169CC", Offset = "0x1C169CC", Length = "0x618")]
		[Token(Token = "0x6002A16")]
		internal void Save(MultiColumnCollectionHeader header) { }

	}

	[Token(Token = "0x400161B")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x400161C")]
	public static readonly string columnContainerUssClassName; //Field offset: 0x8
	[Token(Token = "0x400161D")]
	public static readonly string handleContainerUssClassName; //Field offset: 0x10
	[Token(Token = "0x400161E")]
	public static readonly string reorderableUssClassName; //Field offset: 0x18
	[FieldOffset(Offset = "0x4A8")]
	[Token(Token = "0x400161F")]
	private bool m_SortingEnabled; //Field offset: 0x4A8
	[FieldOffset(Offset = "0x4B0")]
	[Token(Token = "0x4001620")]
	private List<SortColumnDescription> m_SortedColumns; //Field offset: 0x4B0
	[FieldOffset(Offset = "0x4B8")]
	[Token(Token = "0x4001621")]
	private SortColumnDescriptions m_SortDescriptions; //Field offset: 0x4B8
	[FieldOffset(Offset = "0x4C0")]
	[Token(Token = "0x4001622")]
	private List<SortedColumnState> m_OldSortedColumnStates; //Field offset: 0x4C0
	[FieldOffset(Offset = "0x4C8")]
	[Token(Token = "0x4001623")]
	private bool m_SortingUpdatesTemporarilyDisabled; //Field offset: 0x4C8
	[FieldOffset(Offset = "0x4D0")]
	[Token(Token = "0x4001624")]
	private ViewState m_ViewState; //Field offset: 0x4D0
	[FieldOffset(Offset = "0x4D8")]
	[Token(Token = "0x4001625")]
	private bool m_ApplyingViewState; //Field offset: 0x4D8
	[FieldOffset(Offset = "0x4D9")]
	[Token(Token = "0x4001626")]
	private bool m_DoLayoutScheduled; //Field offset: 0x4D9
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4E0")]
	[Token(Token = "0x4001627")]
	private readonly Dictionary<Column, ColumnData> <columnDataMap>k__BackingField; //Field offset: 0x4E0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4E8")]
	[Token(Token = "0x4001628")]
	private readonly ColumnLayout <columnLayout>k__BackingField; //Field offset: 0x4E8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4F0")]
	[Token(Token = "0x4001629")]
	private readonly VisualElement <columnContainer>k__BackingField; //Field offset: 0x4F0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4F8")]
	[Token(Token = "0x400162A")]
	private readonly VisualElement <resizeHandleContainer>k__BackingField; //Field offset: 0x4F8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x500")]
	[Token(Token = "0x400162B")]
	private readonly Columns <columns>k__BackingField; //Field offset: 0x500
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x508")]
	[Token(Token = "0x400162C")]
	private Action<Int32, Single> columnResized; //Field offset: 0x508
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x510")]
	[Token(Token = "0x400162D")]
	private Action columnSortingChanged; //Field offset: 0x510
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x518")]
	[Token(Token = "0x400162E")]
	private Action<ContextualMenuPopulateEvent, Column> contextMenuPopulateEvent; //Field offset: 0x518
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x520")]
	[Token(Token = "0x400162F")]
	private Action viewDataRestored; //Field offset: 0x520

	[Token(Token = "0x14000036")]
	public event Action<Int32, Single> columnResized
	{
		[Address(RVA = "0x1C1240C", Offset = "0x1C1240C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60029F1")]
		 add { } //Length: 176
		[Address(RVA = "0x1C124BC", Offset = "0x1C124BC", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60029F2")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x14000037")]
	public event Action columnSortingChanged
	{
		[Address(RVA = "0x1C1256C", Offset = "0x1C1256C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60029F3")]
		 add { } //Length: 156
		[Address(RVA = "0x1C12608", Offset = "0x1C12608", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60029F4")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000038")]
	public event Action<ContextualMenuPopulateEvent, Column> contextMenuPopulateEvent
	{
		[Address(RVA = "0x1C126A4", Offset = "0x1C126A4", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60029F5")]
		 add { } //Length: 176
		[Address(RVA = "0x1C12754", Offset = "0x1C12754", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60029F6")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x14000039")]
	internal event Action viewDataRestored
	{
		[Address(RVA = "0x1C12804", Offset = "0x1C12804", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60029F7")]
		internal add { } //Length: 156
		[Address(RVA = "0x1C128A0", Offset = "0x1C128A0", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60029F8")]
		internal remove { } //Length: 156
	}

	[Token(Token = "0x17000ACF")]
	public VisualElement columnContainer
	{
		[Address(RVA = "0x1C11684", Offset = "0x1C11684", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60029E8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000ACD")]
	public Dictionary<Column, ColumnData> columnDataMap
	{
		[Address(RVA = "0x1C11674", Offset = "0x1C11674", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60029E6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000ACE")]
	public ColumnLayout columnLayout
	{
		[Address(RVA = "0x1C1167C", Offset = "0x1C1167C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60029E7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000AD4")]
	public Columns columns
	{
		[Address(RVA = "0x1C11DDC", Offset = "0x1C11DDC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60029EE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000ACC")]
	internal bool isApplyingViewState
	{
		[Address(RVA = "0x1C1166C", Offset = "0x1C1166C", Length = "0x8")]
		[Token(Token = "0x60029E5")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000AD0")]
	public VisualElement resizeHandleContainer
	{
		[Address(RVA = "0x1C1168C", Offset = "0x1C1168C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60029E9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000AD3")]
	public private SortColumnDescriptions sortDescriptions
	{
		[Address(RVA = "0x1C116A4", Offset = "0x1C116A4", Length = "0x8")]
		[Token(Token = "0x60029EC")]
		 get { } //Length: 8
		[Address(RVA = "0x1C116AC", Offset = "0x1C116AC", Length = "0x9C")]
		[Token(Token = "0x60029ED")]
		private set { } //Length: 156
	}

	[Token(Token = "0x17000AD2")]
	internal IReadOnlyList<SortColumnDescription> sortedColumnReadonly
	{
		[Address(RVA = "0x1C1169C", Offset = "0x1C1169C", Length = "0x8")]
		[Token(Token = "0x60029EB")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000AD1")]
	public IEnumerable<SortColumnDescription> sortedColumns
	{
		[Address(RVA = "0x1C11694", Offset = "0x1C11694", Length = "0x8")]
		[Token(Token = "0x60029EA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000AD5")]
	public bool sortingEnabled
	{
		[Address(RVA = "0x1C11DE4", Offset = "0x1C11DE4", Length = "0x8")]
		[Token(Token = "0x60029EF")]
		 get { } //Length: 8
		[Address(RVA = "0x1C11DEC", Offset = "0x1C11DEC", Length = "0x30")]
		[Token(Token = "0x60029F0")]
		 set { } //Length: 48
	}

	[Address(RVA = "0x1C175A8", Offset = "0x1C175A8", Length = "0x110")]
	[Token(Token = "0x6002A14")]
	private static MultiColumnCollectionHeader() { }

	[Address(RVA = "0x1C1293C", Offset = "0x1C1293C", Length = "0x7B4")]
	[Token(Token = "0x60029F9")]
	public MultiColumnCollectionHeader(Columns columns, SortColumnDescriptions sortDescriptions, List<SortColumnDescription> sortedColumns) { }

	[Address(RVA = "0x1C176B8", Offset = "0x1C176B8", Length = "0x4")]
	[CompilerGenerated]
	[Token(Token = "0x6002A15")]
	private void <OnContextualMenuManipulator>b__67_0(DropdownMenuAction a) { }

	[Address(RVA = "0x1C1240C", Offset = "0x1C1240C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60029F1")]
	public void add_columnResized(Action<Int32, Single> value) { }

	[Address(RVA = "0x1C1256C", Offset = "0x1C1256C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60029F3")]
	public void add_columnSortingChanged(Action value) { }

	[Address(RVA = "0x1C126A4", Offset = "0x1C126A4", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60029F5")]
	public void add_contextMenuPopulateEvent(Action<ContextualMenuPopulateEvent, Column> value) { }

	[Address(RVA = "0x1C12804", Offset = "0x1C12804", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60029F7")]
	internal void add_viewDataRestored(Action value) { }

	[Address(RVA = "0x1C14870", Offset = "0x1C14870", Length = "0x7F8")]
	[Token(Token = "0x6002A0E")]
	private void ApplyColumnSorting() { }

	[Address(RVA = "0x1C14674", Offset = "0x1C14674", Length = "0x1A0")]
	[Token(Token = "0x6002A12")]
	private void CleanupColumnData(ColumnData data) { }

	[Address(RVA = "0x1C1715C", Offset = "0x1C1715C", Length = "0x44C")]
	[Token(Token = "0x6002A13")]
	public override void Dispose() { }

	[Address(RVA = "0x1C15BA8", Offset = "0x1C15BA8", Length = "0x40")]
	[Token(Token = "0x6002A07")]
	private void DoLayout() { }

	[Address(RVA = "0x1C11684", Offset = "0x1C11684", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60029E8")]
	public VisualElement get_columnContainer() { }

	[Address(RVA = "0x1C11674", Offset = "0x1C11674", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60029E6")]
	public Dictionary<Column, ColumnData> get_columnDataMap() { }

	[Address(RVA = "0x1C1167C", Offset = "0x1C1167C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60029E7")]
	public ColumnLayout get_columnLayout() { }

	[Address(RVA = "0x1C11DDC", Offset = "0x1C11DDC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60029EE")]
	public Columns get_columns() { }

	[Address(RVA = "0x1C1166C", Offset = "0x1C1166C", Length = "0x8")]
	[Token(Token = "0x60029E5")]
	internal bool get_isApplyingViewState() { }

	[Address(RVA = "0x1C1168C", Offset = "0x1C1168C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60029E9")]
	public VisualElement get_resizeHandleContainer() { }

	[Address(RVA = "0x1C116A4", Offset = "0x1C116A4", Length = "0x8")]
	[Token(Token = "0x60029EC")]
	public SortColumnDescriptions get_sortDescriptions() { }

	[Address(RVA = "0x1C1169C", Offset = "0x1C1169C", Length = "0x8")]
	[Token(Token = "0x60029EB")]
	internal IReadOnlyList<SortColumnDescription> get_sortedColumnReadonly() { }

	[Address(RVA = "0x1C11694", Offset = "0x1C11694", Length = "0x8")]
	[Token(Token = "0x60029EA")]
	public IEnumerable<SortColumnDescription> get_sortedColumns() { }

	[Address(RVA = "0x1C11DE4", Offset = "0x1C11DE4", Length = "0x8")]
	[Token(Token = "0x60029EF")]
	public bool get_sortingEnabled() { }

	[Address(RVA = "0x1C130F0", Offset = "0x1C130F0", Length = "0x2FC")]
	[Token(Token = "0x60029FF")]
	private void OnColumnAdded(Column column) { }

	[Address(RVA = "0x1C13D2C", Offset = "0x1C13D2C", Length = "0x4")]
	[Token(Token = "0x60029FE")]
	private void OnColumnAdded(Column column, int index) { }

	[Address(RVA = "0x1C14814", Offset = "0x1C14814", Length = "0x5C")]
	[Token(Token = "0x6002A01")]
	private void OnColumnChanged(Column column, ColumnDataType type) { }

	[Address(RVA = "0x1C15ECC", Offset = "0x1C15ECC", Length = "0x218")]
	[Token(Token = "0x6002A09")]
	private void OnColumnClicked(EventBase evt) { }

	[Address(RVA = "0x1C15BE8", Offset = "0x1C15BE8", Length = "0x1E8")]
	[Token(Token = "0x6002A08")]
	private void OnColumnControlGeometryChanged(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1C145C0", Offset = "0x1C145C0", Length = "0xB4")]
	[Token(Token = "0x6002A00")]
	private void OnColumnRemoved(Column column) { }

	[Address(RVA = "0x1C15068", Offset = "0x1C15068", Length = "0x17C")]
	[Token(Token = "0x6002A02")]
	private void OnColumnReordered(Column column, int from, int to) { }

	[Address(RVA = "0x1C151E4", Offset = "0x1C151E4", Length = "0x4")]
	[Token(Token = "0x6002A03")]
	private void OnColumnResized(Column column) { }

	[Address(RVA = "0x1C151E8", Offset = "0x1C151E8", Length = "0x83C")]
	[Token(Token = "0x6002A04")]
	private void OnContextualMenuManipulator(ContextualMenuPopulateEvent evt) { }

	[Address(RVA = "0x1C15B28", Offset = "0x1C15B28", Length = "0x80")]
	[Token(Token = "0x6002A06")]
	private void OnGeometryChanged(GeometryChangedEvent e) { }

	[Address(RVA = "0x1C15A2C", Offset = "0x1C15A2C", Length = "0xFC")]
	[Token(Token = "0x6002A05")]
	private void OnMoveManipulatorActivated(ColumnMover mover) { }

	[Address(RVA = "0x1C16518", Offset = "0x1C16518", Length = "0xF4")]
	[Token(Token = "0x6002A10")]
	internal virtual void OnViewDataReady() { }

	[Address(RVA = "0x1C15DD0", Offset = "0x1C15DD0", Length = "0xFC")]
	[Token(Token = "0x6002A0C")]
	private void RaiseColumnResized(int columnIndex) { }

	[Address(RVA = "0x1C13568", Offset = "0x1C13568", Length = "0x38")]
	[Token(Token = "0x6002A0D")]
	private void RaiseColumnSortingChanged() { }

	[Address(RVA = "0x1C124BC", Offset = "0x1C124BC", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60029F2")]
	public void remove_columnResized(Action<Int32, Single> value) { }

	[Address(RVA = "0x1C12608", Offset = "0x1C12608", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60029F4")]
	public void remove_columnSortingChanged(Action value) { }

	[Address(RVA = "0x1C12754", Offset = "0x1C12754", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60029F6")]
	public void remove_contextMenuPopulateEvent(Action<ContextualMenuPopulateEvent, Column> value) { }

	[Address(RVA = "0x1C128A0", Offset = "0x1C128A0", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60029F8")]
	internal void remove_viewDataRestored(Action value) { }

	[Address(RVA = "0x1C134FC", Offset = "0x1C134FC", Length = "0x2C")]
	[Token(Token = "0x60029FB")]
	private void ResizeToFit() { }

	[Address(RVA = "0x1C13534", Offset = "0x1C13534", Length = "0x34")]
	[Token(Token = "0x6002A11")]
	private void SaveViewState() { }

	[Address(RVA = "0x1C133EC", Offset = "0x1C133EC", Length = "0x110")]
	[Token(Token = "0x60029FA")]
	private void ScheduleDoLayout() { }

	[Address(RVA = "0x1C16334", Offset = "0x1C16334", Length = "0x1B8")]
	[Token(Token = "0x6002A0B")]
	public void ScrollHorizontally(float horizontalOffset) { }

	[Address(RVA = "0x1C116AC", Offset = "0x1C116AC", Length = "0x9C")]
	[Token(Token = "0x60029ED")]
	protected private void set_sortDescriptions(SortColumnDescriptions value) { }

	[Address(RVA = "0x1C11DEC", Offset = "0x1C11DEC", Length = "0x30")]
	[Token(Token = "0x60029F0")]
	public void set_sortingEnabled(bool value) { }

	[Address(RVA = "0x1C135A0", Offset = "0x1C135A0", Length = "0x78C")]
	[Token(Token = "0x60029FD")]
	private void UpdateColumnControls() { }

	[Address(RVA = "0x1C160E4", Offset = "0x1C160E4", Length = "0x248")]
	[Token(Token = "0x6002A0A")]
	private void UpdateSortColumnDescriptionsOnClick(Column column, EventModifiers modifiers) { }

	[Address(RVA = "0x1C11748", Offset = "0x1C11748", Length = "0x694")]
	[Token(Token = "0x60029FC")]
	private void UpdateSortedColumns() { }

	[Address(RVA = "0x1C11E1C", Offset = "0x1C11E1C", Length = "0x5F0")]
	[Token(Token = "0x6002A0F")]
	private void UpdateSortingStatus() { }

}

