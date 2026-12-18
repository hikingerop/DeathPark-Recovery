namespace UnityEngine.UIElements;

[Token(Token = "0x2000061")]
internal class DynamicHeightVirtualizationController : VerticalVirtualizationController<T>
{
	[CompilerGenerated]
	[Token(Token = "0x2000065")]
	private struct <>c__DisplayClass67_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001E4")]
		public int draggedIndex; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001E5")]
		public DynamicHeightVirtualizationController<T> <>4__this; //Field offset: 0x0

	}

	[IsReadOnly]
	[Token(Token = "0x2000062")]
	private struct ContentHeightCacheInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001D9")]
		public readonly float sum; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001DA")]
		public readonly int count; //Field offset: 0x0

		[Address(RVA = "0xFB6FF8", Offset = "0xFB6FF8", Length = "0xC")]
		[Token(Token = "0x600037F")]
		public ContentHeightCacheInfo(float sum, int count) { }

	}

	[Token(Token = "0x2000064")]
	private enum ScrollDirection
	{
		Idle = 0,
		Up = 1,
		Down = 2,
	}

	[Token(Token = "0x2000063")]
	private enum VirtualizationChange
	{
		None = 0,
		Resize = 1,
		Scroll = 2,
		ForcedScroll = 3,
	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001C3")]
	private int m_HighestCachedIndex; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001D6")]
	private Predicate<Int32> m_IndexOutOfBoundsPredicate; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001D5")]
	private IVisualElementScheduledItem m_RefreshScrollOffsetScheduledItem; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001D4")]
	private IVisualElementScheduledItem m_ScrollResetScheduledItem; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001D3")]
	private IVisualElementScheduledItem m_ScheduledItem; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001D2")]
	private Action<ReusableCollectionItem> m_GeometryChangedCallback; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001D1")]
	private Action m_ScrollResetCallback; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001D0")]
	private Action m_FillCallback; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001CF")]
	private float m_MinimumItemHeight; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001CE")]
	private float m_AccumulatedHeight; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001CD")]
	private Vector2 m_DelayedScrollOffset; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001CC")]
	private ScrollDirection<T> m_ScrollDirection; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001CB")]
	private VirtualizationChange<T> m_LastChange; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001CA")]
	private bool m_StickToBottom; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001C9")]
	private int m_ForcedLastVisibleItem; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001C8")]
	private int m_ForcedFirstVisibleItem; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001C7")]
	private Nullable<Int32> m_ScrolledToItemIndex; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001C6")]
	private readonly HashSet<Int32> m_WaitingCache; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001C5")]
	private readonly Dictionary<Int32, ContentHeightCacheInfo<T>> m_ContentHeightCache; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001C4")]
	private readonly Dictionary<Int32, Single> m_ItemHeightCache; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001D7")]
	private bool m_FillExecuted; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001D8")]
	private long m_TimeSinceFillScheduledMs; //Field offset: 0x0

	[Token(Token = "0x17000074")]
	protected virtual bool alwaysRebindOnRefresh
	{
		[Address(RVA = "0xFCB560", Offset = "0xFCB560", Length = "0x8")]
		[Token(Token = "0x6000359")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000071")]
	private int anchoredIndex
	{
		[Address(RVA = "0xFCB424", Offset = "0xFCB424", Length = "0x2C")]
		[Token(Token = "0x6000354")]
		private get { } //Length: 44
		[Address(RVA = "0xFCB450", Offset = "0xFCB450", Length = "0x4C")]
		[Token(Token = "0x6000355")]
		private set { } //Length: 76
	}

	[Token(Token = "0x17000072")]
	private float anchorOffset
	{
		[Address(RVA = "0xFCB49C", Offset = "0xFCB49C", Length = "0x2C")]
		[Token(Token = "0x6000356")]
		private get { } //Length: 44
		[Address(RVA = "0xFCB4C8", Offset = "0xFCB4C8", Length = "0x4C")]
		[Token(Token = "0x6000357")]
		private set { } //Length: 76
	}

	[Token(Token = "0x17000070")]
	private float contentHeight
	{
		[Address(RVA = "0xFCB2C0", Offset = "0xFCB2C0", Length = "0x2C")]
		[Token(Token = "0x6000352")]
		private get { } //Length: 44
		[Address(RVA = "0xFCB2EC", Offset = "0xFCB2EC", Length = "0x138")]
		[Token(Token = "0x6000353")]
		private set { } //Length: 312
	}

	[Token(Token = "0x1700006F")]
	private float contentPadding
	{
		[Address(RVA = "0xFCB15C", Offset = "0xFCB15C", Length = "0x2C")]
		[Token(Token = "0x6000350")]
		private get { } //Length: 44
		[Address(RVA = "0xFCB188", Offset = "0xFCB188", Length = "0x138")]
		[Token(Token = "0x6000351")]
		private set { } //Length: 312
	}

	[Token(Token = "0x1700006E")]
	private float defaultExpectedHeight
	{
		[Address(RVA = "0xFCB120", Offset = "0xFCB120", Length = "0x3C")]
		[Token(Token = "0x600034F")]
		private get { } //Length: 60
	}

	[Token(Token = "0x17000073")]
	private float viewportMaxOffset
	{
		[Address(RVA = "0xFCB514", Offset = "0xFCB514", Length = "0x4C")]
		[Token(Token = "0x6000358")]
		private get { } //Length: 76
	}

	[Address(RVA = "0xFCB568", Offset = "0xFCB568", Length = "0x340")]
	[Token(Token = "0x600035A")]
	public DynamicHeightVirtualizationController`1(BaseVerticalCollectionView collectionView) { }

	[Address(RVA = "0xFD04BC", Offset = "0xFD04BC", Length = "0xA0")]
	[CompilerGenerated]
	[Token(Token = "0x600037E")]
	private float <GetContentHeightForIndex>g__GetContentHeightFromCachedHeight|67_0(int index, in ContentHeightCacheInfo<T> heightInfo, ref <>c__DisplayClass67_0<T> unnamed_param_2) { }

	[Address(RVA = "0xFCDA00", Offset = "0xFCDA00", Length = "0x748")]
	[Token(Token = "0x6000366")]
	private void ApplyScrollViewUpdate(bool dimensionsOnly = false) { }

	[Address(RVA = "0xFCF364", Offset = "0xFCF364", Length = "0x4C0")]
	[Token(Token = "0x6000373")]
	private void CleanItemHeightCache() { }

	[Address(RVA = "0xFCCAC4", Offset = "0xFCCAC4", Length = "0x664")]
	[Token(Token = "0x6000362")]
	private void CycleItems(int firstIndex) { }

	[Address(RVA = "0xFCFEE8", Offset = "0xFCFEE8", Length = "0x208")]
	[Token(Token = "0x6000379")]
	internal virtual void EndDrag(int dropIndex) { }

	[Address(RVA = "0xFCD274", Offset = "0xFCD274", Length = "0x690")]
	[Token(Token = "0x6000364")]
	private void Fill() { }

	[Address(RVA = "0xFCB560", Offset = "0xFCB560", Length = "0x8")]
	[Token(Token = "0x6000359")]
	protected virtual bool get_alwaysRebindOnRefresh() { }

	[Address(RVA = "0xFCB424", Offset = "0xFCB424", Length = "0x2C")]
	[Token(Token = "0x6000354")]
	private int get_anchoredIndex() { }

	[Address(RVA = "0xFCB49C", Offset = "0xFCB49C", Length = "0x2C")]
	[Token(Token = "0x6000356")]
	private float get_anchorOffset() { }

	[Address(RVA = "0xFCB2C0", Offset = "0xFCB2C0", Length = "0x2C")]
	[Token(Token = "0x6000352")]
	private float get_contentHeight() { }

	[Address(RVA = "0xFCB15C", Offset = "0xFCB15C", Length = "0x2C")]
	[Token(Token = "0x6000350")]
	private float get_contentPadding() { }

	[Address(RVA = "0xFCB120", Offset = "0xFCB120", Length = "0x3C")]
	[Token(Token = "0x600034F")]
	private float get_defaultExpectedHeight() { }

	[Address(RVA = "0xFCB514", Offset = "0xFCB514", Length = "0x4C")]
	[Token(Token = "0x6000358")]
	private float get_viewportMaxOffset() { }

	[Address(RVA = "0xFCE8EC", Offset = "0xFCE8EC", Length = "0x74")]
	[Token(Token = "0x6000370")]
	private ContentHeightCacheInfo<T> GetCachedContentHeight(int index) { }

	[Address(RVA = "0xFCE7A0", Offset = "0xFCE7A0", Length = "0x14C")]
	[Token(Token = "0x600036F")]
	private float GetContentHeightForIndex(int lastIndex) { }

	[Address(RVA = "0xFCE708", Offset = "0xFCE708", Length = "0x98")]
	[Token(Token = "0x600036E")]
	public virtual float GetExpectedContentHeight() { }

	[Address(RVA = "0xFCE5E4", Offset = "0xFCE5E4", Length = "0xB0")]
	[Token(Token = "0x600036C")]
	public virtual float GetExpectedItemHeight(int index) { }

	[Address(RVA = "0xFCE694", Offset = "0xFCE694", Length = "0x74")]
	[Token(Token = "0x600036D")]
	private int GetFirstVisibleItem(float offset) { }

	[Address(RVA = "0xFCE578", Offset = "0xFCE578", Length = "0x6C")]
	[Token(Token = "0x600036B")]
	public virtual int GetIndexFromPosition(Vector2 position) { }

	[Address(RVA = "0xFCFD20", Offset = "0xFCFD20", Length = "0x48")]
	[Token(Token = "0x6000376")]
	internal virtual T GetOrMakeItemAtIndex(int activeItemIndex = -1, int scrollViewIndex = -1) { }

	[Address(RVA = "0xFD00F0", Offset = "0xFD00F0", Length = "0x168")]
	[Token(Token = "0x600037A")]
	private void HideItem(int activeItemsIndex) { }

	[Address(RVA = "0xFD0314", Offset = "0xFD0314", Length = "0x5C")]
	[Token(Token = "0x600037C")]
	private bool IsIndexOutOfBounds(int i) { }

	[Address(RVA = "0xFD0258", Offset = "0xFD0258", Length = "0xBC")]
	[Token(Token = "0x600037B")]
	private void MarkWaitingForLayout(T item) { }

	[Address(RVA = "0xFCD128", Offset = "0xFCD128", Length = "0x14C")]
	[Token(Token = "0x6000363")]
	private bool NeedsFill() { }

	[Address(RVA = "0xFCC5D8", Offset = "0xFCC5D8", Length = "0x1DC")]
	[Token(Token = "0x6000360")]
	private void OnDetachFromPanelEvent(DetachFromPanelEvent evt) { }

	[Address(RVA = "0xFCB8A8", Offset = "0xFCB8A8", Length = "0x188")]
	[Token(Token = "0x600035B")]
	private void OnGeometryChangedEvent(GeometryChangedEvent _) { }

	[Address(RVA = "0xFCF824", Offset = "0xFCF824", Length = "0xCC")]
	[Token(Token = "0x6000374")]
	private void OnRecycledItemGeometryChanged(ReusableCollectionItem item) { }

	[Address(RVA = "0xFCC434", Offset = "0xFCC434", Length = "0x1A4")]
	[Token(Token = "0x600035F")]
	public virtual void OnScroll(Vector2 scrollOffset) { }

	[Address(RVA = "0xFCC7B4", Offset = "0xFCC7B4", Length = "0x310")]
	[Token(Token = "0x6000361")]
	protected virtual void OnScrollUpdate() { }

	[Address(RVA = "0xFCBA30", Offset = "0xFCBA30", Length = "0x2CC")]
	[Token(Token = "0x600035C")]
	public virtual void Refresh(bool rebuild) { }

	[Address(RVA = "0xFD0370", Offset = "0xFD0370", Length = "0x14C")]
	[Token(Token = "0x600037D")]
	private void RefreshScrollOffset() { }

	[Address(RVA = "0xFCE960", Offset = "0xFCE960", Length = "0x4DC")]
	[Token(Token = "0x6000371")]
	private void RegisterItemHeight(int index, float height) { }

	[Address(RVA = "0xFCFD68", Offset = "0xFCFD68", Length = "0xE0")]
	[Token(Token = "0x6000377")]
	internal virtual void ReleaseItem(int activeItemsIndex) { }

	[Address(RVA = "0xFCE524", Offset = "0xFCE524", Length = "0x54")]
	[Token(Token = "0x600036A")]
	private void ResetScroll() { }

	[Address(RVA = "0xFCBFC4", Offset = "0xFCBFC4", Length = "0x470")]
	[Token(Token = "0x600035E")]
	public virtual void Resize(Vector2 size) { }

	[Address(RVA = "0xFCE1D4", Offset = "0xFCE1D4", Length = "0x1A8")]
	[Token(Token = "0x6000368")]
	private void ScheduleFill() { }

	[Address(RVA = "0xFCE37C", Offset = "0xFCE37C", Length = "0x1A8")]
	[Token(Token = "0x6000369")]
	private void ScheduleScrollDirectionReset() { }

	[Address(RVA = "0xFCBCFC", Offset = "0xFCBCFC", Length = "0x2C8")]
	[Token(Token = "0x600035D")]
	public virtual void ScrollToItem(int index) { }

	[Address(RVA = "0xFCB450", Offset = "0xFCB450", Length = "0x4C")]
	[Token(Token = "0x6000355")]
	private void set_anchoredIndex(int value) { }

	[Address(RVA = "0xFCB4C8", Offset = "0xFCB4C8", Length = "0x4C")]
	[Token(Token = "0x6000357")]
	private void set_anchorOffset(float value) { }

	[Address(RVA = "0xFCB2EC", Offset = "0xFCB2EC", Length = "0x138")]
	[Token(Token = "0x6000353")]
	private void set_contentHeight(float value) { }

	[Address(RVA = "0xFCB188", Offset = "0xFCB188", Length = "0x138")]
	[Token(Token = "0x6000351")]
	private void set_contentPadding(float value) { }

	[Address(RVA = "0xFCFE48", Offset = "0xFCFE48", Length = "0xA0")]
	[Token(Token = "0x6000378")]
	internal virtual void StartDragItem(ReusableCollectionItem item) { }

	[Address(RVA = "0xFCEE3C", Offset = "0xFCEE3C", Length = "0x528")]
	[Token(Token = "0x6000372")]
	private void UnregisterItemHeight(int index) { }

	[Address(RVA = "0xFCE148", Offset = "0xFCE148", Length = "0x8C")]
	[Token(Token = "0x6000367")]
	private void UpdateAnchor() { }

	[Address(RVA = "0xFCF8F0", Offset = "0xFCF8F0", Length = "0x430")]
	[Token(Token = "0x6000375")]
	private bool UpdateRegisteredHeight(ReusableCollectionItem item) { }

	[Address(RVA = "0xFCD904", Offset = "0xFCD904", Length = "0xFC")]
	[Token(Token = "0x6000365")]
	private void UpdateScrollViewContainer(float previousHeight, float newHeight) { }

}

