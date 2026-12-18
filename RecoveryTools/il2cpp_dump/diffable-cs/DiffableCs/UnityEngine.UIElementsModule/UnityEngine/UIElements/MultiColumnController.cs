namespace UnityEngine.UIElements;

[Token(Token = "0x2000115")]
public class MultiColumnController : IDisposable
{
	[Token(Token = "0x4000578")]
	private static readonly PropertyName k_BoundColumnVePropertyName; //Field offset: 0x0
	[Token(Token = "0x4000579")]
	internal static readonly PropertyName bindableElementPropertyName; //Field offset: 0x4
	[Token(Token = "0x400057A")]
	internal static readonly string baseUssClassName; //Field offset: 0x8
	[Token(Token = "0x400057B")]
	private static readonly string k_HeaderContainerViewDataKey; //Field offset: 0x10
	[Token(Token = "0x400057C")]
	public static readonly string headerContainerUssClassName; //Field offset: 0x18
	[Token(Token = "0x400057D")]
	public static readonly string rowContainerUssClassName; //Field offset: 0x20
	[Token(Token = "0x400057E")]
	public static readonly string cellUssClassName; //Field offset: 0x28
	[Token(Token = "0x400057F")]
	public static readonly string cellLabelUssClassName; //Field offset: 0x30
	[Token(Token = "0x4000580")]
	private static readonly string k_HeaderViewDataKey; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000581")]
	private Action columnSortingChanged; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000582")]
	private Action<ContextualMenuPopulateEvent, Column> headerContextMenuPopulateEvent; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000583")]
	private List<Int32> m_SortedToSourceIndex; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000584")]
	private List<Int32> m_SourceToSortedIndex; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000585")]
	private ColumnSortingMode m_SortingMode; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000586")]
	private BaseVerticalCollectionView m_View; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000587")]
	private VisualElement m_HeaderContainer; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000588")]
	private MultiColumnCollectionHeader m_MultiColumnHeader; //Field offset: 0x48

	[Token(Token = "0x1400001F")]
	public event Action columnSortingChanged
	{
		[Address(RVA = "0x1C48A08", Offset = "0x1C48A08", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60008AF")]
		 add { } //Length: 156
		[Address(RVA = "0x1C48AA4", Offset = "0x1C48AA4", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60008B0")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000020")]
	public event Action<ContextualMenuPopulateEvent, Column> headerContextMenuPopulateEvent
	{
		[Address(RVA = "0x1C48B40", Offset = "0x1C48B40", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60008B1")]
		 add { } //Length: 176
		[Address(RVA = "0x1C48BF0", Offset = "0x1C48BF0", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60008B2")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x17000179")]
	internal MultiColumnCollectionHeader header
	{
		[Address(RVA = "0x1C48CA0", Offset = "0x1C48CA0", Length = "0x8")]
		[Token(Token = "0x60008B3")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700017A")]
	internal ColumnSortingMode sortingMode
	{
		[Address(RVA = "0x1C48CA8", Offset = "0x1C48CA8", Length = "0x8")]
		[Token(Token = "0x60008B4")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C48CB0", Offset = "0x1C48CB0", Length = "0x28")]
		[Token(Token = "0x60008B5")]
		internal set { } //Length: 40
	}

	[Address(RVA = "0x1C4BC08", Offset = "0x1C4BC08", Length = "0x3C8")]
	[Token(Token = "0x60008D4")]
	private static MultiColumnController() { }

	[Address(RVA = "0x1C48CD8", Offset = "0x1C48CD8", Length = "0x400")]
	[Token(Token = "0x60008B6")]
	public MultiColumnController(Columns columns, SortColumnDescriptions sortDescriptions, List<SortColumnDescription> sortedColumns) { }

	[Address(RVA = "0x1C48A08", Offset = "0x1C48A08", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60008AF")]
	public void add_columnSortingChanged(Action value) { }

	[Address(RVA = "0x1C48B40", Offset = "0x1C48B40", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60008B1")]
	public void add_headerContextMenuPopulateEvent(Action<ContextualMenuPopulateEvent, Column> value) { }

	[Address(RVA = "0xF4068C", Offset = "0xF4068C", Length = "0x178")]
	[Token(Token = "0x60008B7")]
	private static void BindCellItem(VisualElement ve, int rowIndex, Column column, T item) { }

	[Address(RVA = "0xF40804", Offset = "0xF40804", Length = "0x750")]
	[Token(Token = "0x60008BC")]
	public void BindItem(VisualElement element, int index, T item) { }

	[Address(RVA = "0x1C4B10C", Offset = "0x1C4B10C", Length = "0x544")]
	[Token(Token = "0x60008C8")]
	private int CombinedComparison(int a, int b) { }

	[Address(RVA = "0xF40F54", Offset = "0xF40F54", Length = "0x158")]
	[Token(Token = "0x60008BA")]
	private static void DefaultBindCellItem(VisualElement ve, T item) { }

	[Address(RVA = "0x1C49114", Offset = "0x1C49114", Length = "0xA8")]
	[Token(Token = "0x60008B9")]
	private static VisualElement DefaultMakeCellItem() { }

	[Address(RVA = "0x1C49A5C", Offset = "0x1C49A5C", Length = "0x414")]
	[Token(Token = "0x60008BE")]
	public void DestroyItem(VisualElement element) { }

	[Address(RVA = "0x1C4A138", Offset = "0x1C4A138", Length = "0x4FC")]
	[Token(Token = "0x60008C0")]
	public override void Dispose() { }

	[Address(RVA = "0x1C48CA0", Offset = "0x1C48CA0", Length = "0x8")]
	[Token(Token = "0x60008B3")]
	internal MultiColumnCollectionHeader get_header() { }

	[Address(RVA = "0x1C48CA8", Offset = "0x1C48CA8", Length = "0x8")]
	[Token(Token = "0x60008B4")]
	internal ColumnSortingMode get_sortingMode() { }

	[Address(RVA = "0x1C4B650", Offset = "0x1C4B650", Length = "0x90")]
	[Token(Token = "0x60008CB")]
	private static int GetIndexFromList(int index, List<Int32> indices) { }

	[Address(RVA = "0x1C4B6E0", Offset = "0x1C4B6E0", Length = "0x68")]
	[Token(Token = "0x60008CA")]
	internal int GetSortedIndex(int sourceIndex) { }

	[Address(RVA = "0x1C499F4", Offset = "0x1C499F4", Length = "0x68")]
	[Token(Token = "0x60008C9")]
	internal int GetSourceIndex(int sortedIndex) { }

	[Address(RVA = "0x1C491BC", Offset = "0x1C491BC", Length = "0x444")]
	[Token(Token = "0x60008BB")]
	public VisualElement MakeItem() { }

	[Address(RVA = "0x1C4BB18", Offset = "0x1C4BB18", Length = "0x18")]
	[Token(Token = "0x60008CE")]
	private void OnColumnAdded(Column column, int index) { }

	[Address(RVA = "0x1C4BBB8", Offset = "0x1C4BBB8", Length = "0x38")]
	[Token(Token = "0x60008D2")]
	private void OnColumnChanged(ColumnsDataType type) { }

	[Address(RVA = "0x1C4AA90", Offset = "0x1C4AA90", Length = "0x8")]
	[Token(Token = "0x60008C3")]
	private void OnColumnContainerGeometryChanged(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1C4BB30", Offset = "0x1C4BB30", Length = "0x18")]
	[Token(Token = "0x60008CF")]
	private void OnColumnRemoved(Column column) { }

	[Address(RVA = "0x1C4BB48", Offset = "0x1C4BB48", Length = "0x34")]
	[Token(Token = "0x60008D0")]
	private void OnColumnReordered(Column column, int from, int to) { }

	[Address(RVA = "0x1C4B764", Offset = "0x1C4B764", Length = "0x3B4")]
	[Token(Token = "0x60008CD")]
	private void OnColumnResized(int index, float width) { }

	[Address(RVA = "0x1C4BB7C", Offset = "0x1C4BB7C", Length = "0x3C")]
	[Token(Token = "0x60008D1")]
	private void OnColumnsChanged(Column column, ColumnDataType type) { }

	[Address(RVA = "0x1C4AA98", Offset = "0x1C4AA98", Length = "0x50")]
	[Token(Token = "0x60008C5")]
	private void OnColumnSortingChanged() { }

	[Address(RVA = "0x1C4B748", Offset = "0x1C4B748", Length = "0x1C")]
	[Token(Token = "0x60008CC")]
	private void OnContextMenuPopulateEvent(ContextualMenuPopulateEvent evt, Column column) { }

	[Address(RVA = "0x1C4A634", Offset = "0x1C4A634", Length = "0x18")]
	[Token(Token = "0x60008C1")]
	private void OnHorizontalScrollerValueChanged(float v) { }

	[Address(RVA = "0x1C4BBF0", Offset = "0x1C4BBF0", Length = "0x18")]
	[Token(Token = "0x60008D3")]
	private void OnViewDataRestored() { }

	[Address(RVA = "0x1C4A64C", Offset = "0x1C4A64C", Length = "0x29C")]
	[Token(Token = "0x60008C2")]
	private void OnViewportGeometryChanged(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1C49E70", Offset = "0x1C49E70", Length = "0x2C8")]
	[Token(Token = "0x60008BF")]
	public void PrepareView(BaseVerticalCollectionView collectionView) { }

	[Address(RVA = "0x1C48AA4", Offset = "0x1C48AA4", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60008B0")]
	public void remove_columnSortingChanged(Action value) { }

	[Address(RVA = "0x1C48BF0", Offset = "0x1C48BF0", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60008B2")]
	public void remove_headerContextMenuPopulateEvent(Action<ContextualMenuPopulateEvent, Column> value) { }

	[Address(RVA = "0x1C48CB0", Offset = "0x1C48CB0", Length = "0x28")]
	[Token(Token = "0x60008B5")]
	internal void set_sortingMode(ColumnSortingMode value) { }

	[Address(RVA = "0x1C4ABD0", Offset = "0x1C4ABD0", Length = "0x53C")]
	[Token(Token = "0x60008C7")]
	internal void SortIfNeeded() { }

	[Address(RVA = "0x1C490D8", Offset = "0x1C490D8", Length = "0x3C")]
	[Token(Token = "0x60008B8")]
	private static void UnbindCellItem(VisualElement ve, int rowIndex, Column column) { }

	[Address(RVA = "0x1C49600", Offset = "0x1C49600", Length = "0x3F4")]
	[Token(Token = "0x60008BD")]
	public void UnbindItem(VisualElement element, int index) { }

	[Address(RVA = "0x1C4A8E8", Offset = "0x1C4A8E8", Length = "0x1A8")]
	[Token(Token = "0x60008C4")]
	private void UpdateContentContainer(BaseVerticalCollectionView collectionView) { }

	[Address(RVA = "0x1C4AAE8", Offset = "0x1C4AAE8", Length = "0xE8")]
	[Token(Token = "0x60008C6")]
	internal void UpdateDragger() { }

}

