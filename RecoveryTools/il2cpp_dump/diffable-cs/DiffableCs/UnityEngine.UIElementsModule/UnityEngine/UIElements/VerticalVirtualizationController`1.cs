namespace UnityEngine.UIElements;

[Token(Token = "0x200006C")]
internal abstract class VerticalVirtualizationController : CollectionVirtualizationController
{
	[CompilerGenerated]
	[Token(Token = "0x200006D")]
	private sealed class <>c
	{
		[Token(Token = "0x400020F")]
		public static readonly <>c<T> <>9; //Field offset: 0x0
		[Token(Token = "0x4000210")]
		public static Func<T> <>9__35_0; //Field offset: 0x0
		[Token(Token = "0x4000211")]
		public static Action<T> <>9__35_1; //Field offset: 0x0
		[Token(Token = "0x4000212")]
		public static Action<T> <>9__35_2; //Field offset: 0x0

		[Address(RVA = "0xF66984", Offset = "0xF66984", Length = "0xD8")]
		[Token(Token = "0x60003E8")]
		private static <>c() { }

		[Address(RVA = "0xF66A5C", Offset = "0xF66A5C", Length = "0x8")]
		[Token(Token = "0x60003E9")]
		public <>c() { }

		[Address(RVA = "0xF66A64", Offset = "0xF66A64", Length = "0x24")]
		[Token(Token = "0x60003EA")]
		internal T <.ctor>b__35_0() { }

		[Address(RVA = "0xF66A88", Offset = "0xF66A88", Length = "0x20")]
		[Token(Token = "0x60003EB")]
		internal void <.ctor>b__35_1(T i) { }

		[Address(RVA = "0xF66AA8", Offset = "0xF66AA8", Length = "0x20")]
		[Token(Token = "0x60003EC")]
		internal void <.ctor>b__35_2(T i) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000201")]
	private readonly ObjectPool<T> m_Pool; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000202")]
	protected BaseVerticalCollectionView m_CollectionView; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000203")]
	protected List<T> m_ActiveItems; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000204")]
	protected T m_DraggedItem; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000205")]
	private Nullable<Int32> m_DeferredScrollToItemIndex; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000206")]
	private readonly Action m_PerformDeferredScrollToItem; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000207")]
	private IVisualElementScheduledItem m_ScheduleDeferredScrollToItem; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000208")]
	private IVisualElementScheduledItem m_ScrollScheduledItem; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000209")]
	private Action m_ScrollCallback; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400020A")]
	private int m_LastFocusedElementIndex; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400020B")]
	private List<Int32> m_LastFocusedElementTreeChildIndexes; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400020C")]
	protected readonly Func<T, Boolean> m_VisibleItemPredicateDelegate; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400020D")]
	protected List<T> m_ScrollInsertionList; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400020E")]
	private VisualElement m_EmptyRows; //Field offset: 0x0

	[Token(Token = "0x17000081")]
	public virtual IEnumerable<ReusableCollectionItem> activeItems
	{
		[Address(RVA = "0x10BF51C", Offset = "0x10BF51C", Length = "0x8")]
		[Token(Token = "0x60003C9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000089")]
	protected override bool alwaysRebindOnRefresh
	{
		[Address(RVA = "0x10BFBC4", Offset = "0x10BFBC4", Length = "0x8")]
		[Token(Token = "0x60003D3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000087")]
	public virtual int firstVisibleIndex
	{
		[Address(RVA = "0x10BFB3C", Offset = "0x10BFB3C", Length = "0x4C")]
		[Token(Token = "0x60003D0")]
		 get { } //Length: 76
		[Address(RVA = "0x10BFB88", Offset = "0x10BFB88", Length = "0x24")]
		[Token(Token = "0x60003D1")]
		 set { } //Length: 36
	}

	[Token(Token = "0x17000083")]
	internal T firstVisibleItem
	{
		[Address(RVA = "0x10BF718", Offset = "0x10BF718", Length = "0x1C4")]
		[Token(Token = "0x60003CC")]
		internal get { } //Length: 452
	}

	[Token(Token = "0x17000082")]
	internal int itemsCount
	{
		[Address(RVA = "0x10BF524", Offset = "0x10BF524", Length = "0xCC")]
		[Token(Token = "0x60003CA")]
		internal get { } //Length: 204
	}

	[Token(Token = "0x17000088")]
	protected float lastHeight
	{
		[Address(RVA = "0x10BFBAC", Offset = "0x10BFBAC", Length = "0x18")]
		[Token(Token = "0x60003D2")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000084")]
	internal T lastVisibleItem
	{
		[Address(RVA = "0x10BF8DC", Offset = "0x10BF8DC", Length = "0xA0")]
		[Token(Token = "0x60003CD")]
		internal get { } //Length: 160
	}

	[Token(Token = "0x17000086")]
	protected SerializedVirtualizationData serializedData
	{
		[Address(RVA = "0x10BFB24", Offset = "0x10BFB24", Length = "0x18")]
		[Token(Token = "0x60003CF")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000085")]
	public virtual int visibleItemCount
	{
		[Address(RVA = "0x10BF97C", Offset = "0x10BF97C", Length = "0x1A8")]
		[Token(Token = "0x60003CE")]
		 get { } //Length: 424
	}

	[Address(RVA = "0x10BFBCC", Offset = "0x10BFBCC", Length = "0x604")]
	[Token(Token = "0x60003D4")]
	protected VerticalVirtualizationController`1(BaseVerticalCollectionView collectionView) { }

	[Address(RVA = "0x10C1DE4", Offset = "0x10C1DE4", Length = "0x330")]
	[Token(Token = "0x60003E1")]
	internal virtual void EndDrag(int dropIndex) { }

	[Address(RVA = "0x10BF51C", Offset = "0x10BF51C", Length = "0x8")]
	[Token(Token = "0x60003C9")]
	public virtual IEnumerable<ReusableCollectionItem> get_activeItems() { }

	[Address(RVA = "0x10BFBC4", Offset = "0x10BFBC4", Length = "0x8")]
	[Token(Token = "0x60003D3")]
	protected override bool get_alwaysRebindOnRefresh() { }

	[Address(RVA = "0x10BFB3C", Offset = "0x10BFB3C", Length = "0x4C")]
	[Token(Token = "0x60003D0")]
	public virtual int get_firstVisibleIndex() { }

	[Address(RVA = "0x10BF718", Offset = "0x10BF718", Length = "0x1C4")]
	[Token(Token = "0x60003CC")]
	internal T get_firstVisibleItem() { }

	[Address(RVA = "0x10BF524", Offset = "0x10BF524", Length = "0xCC")]
	[Token(Token = "0x60003CA")]
	internal int get_itemsCount() { }

	[Address(RVA = "0x10BFBAC", Offset = "0x10BFBAC", Length = "0x18")]
	[Token(Token = "0x60003D2")]
	protected float get_lastHeight() { }

	[Address(RVA = "0x10BF8DC", Offset = "0x10BF8DC", Length = "0xA0")]
	[Token(Token = "0x60003CD")]
	internal T get_lastVisibleItem() { }

	[Address(RVA = "0x10BFB24", Offset = "0x10BFB24", Length = "0x18")]
	[Token(Token = "0x60003CF")]
	protected SerializedVirtualizationData get_serializedData() { }

	[Address(RVA = "0x10BF97C", Offset = "0x10BF97C", Length = "0x1A8")]
	[Token(Token = "0x60003CE")]
	public virtual int get_visibleItemCount() { }

	[Address(RVA = "0x10C2498", Offset = "0x10C2498", Length = "0x9C")]
	[Token(Token = "0x60003E6")]
	protected int GetDraggedIndex() { }

	[Address(RVA = "0x10C2114", Offset = "0x10C2114", Length = "0x18C")]
	[Token(Token = "0x60003E2")]
	internal override T GetOrMakeItemAtIndex(int activeItemIndex = -1, int scrollViewIndex = -1) { }

	[Address(RVA = "0x10C1708", Offset = "0x10C1708", Length = "0xCC")]
	[Token(Token = "0x60003DE")]
	private void HandleFocus(ReusableCollectionItem recycledItem, int previousIndex) { }

	[Address(RVA = "0x10C23E8", Offset = "0x10C23E8", Length = "0xAC")]
	[Token(Token = "0x60003E4")]
	private void OnDestroyItem(ReusableCollectionItem item) { }

	[Address(RVA = "0x10C10EC", Offset = "0x10C10EC", Length = "0x110")]
	[Token(Token = "0x60003DB")]
	private void OnDetachFromPanelEvent(DetachFromPanelEvent evt) { }

	[Address(RVA = "0x10C11FC", Offset = "0x10C11FC", Length = "0x444")]
	[Token(Token = "0x60003DC")]
	public virtual void OnFocusIn(VisualElement leafTarget) { }

	[Address(RVA = "0x10C1640", Offset = "0x10C1640", Length = "0xC8")]
	[Token(Token = "0x60003DD")]
	public virtual void OnFocusOut(VisualElement willFocus) { }

	[Address(RVA = "0x10C2494", Offset = "0x10C2494", Length = "0x4")]
	[Token(Token = "0x60003E5")]
	protected override void OnScrollUpdate() { }

	[Address(RVA = "0x10C1034", Offset = "0x10C1034", Length = "0xB8")]
	[Token(Token = "0x60003DA")]
	private void PerformDeferredScrollToItem() { }

	[Address(RVA = "0x10C01D0", Offset = "0x10C01D0", Length = "0x48C")]
	[Token(Token = "0x60003D5")]
	public virtual void Refresh(bool rebuild) { }

	[Address(RVA = "0x10C22A0", Offset = "0x10C22A0", Length = "0x148")]
	[Token(Token = "0x60003E3")]
	internal override void ReleaseItem(int activeItemsIndex) { }

	[Address(RVA = "0x10C0E44", Offset = "0x10C0E44", Length = "0x1F0")]
	[Token(Token = "0x60003D9")]
	protected void ScheduleDeferredScrollToItem() { }

	[Address(RVA = "0x10C2534", Offset = "0x10C2534", Length = "0x1A8")]
	[Token(Token = "0x60003E7")]
	protected void ScheduleScroll() { }

	[Address(RVA = "0x10BFB88", Offset = "0x10BFB88", Length = "0x24")]
	[Token(Token = "0x60003D1")]
	protected virtual void set_firstVisibleIndex(int value) { }

	[Address(RVA = "0x10C0834", Offset = "0x10C0834", Length = "0x568")]
	[Token(Token = "0x60003D7")]
	protected void Setup(T recycledItem, int newIndex) { }

	[Address(RVA = "0x10C0D9C", Offset = "0x10C0D9C", Length = "0xA8")]
	[Token(Token = "0x60003D8")]
	protected bool ShouldDeferScrollToItem(int index) { }

	[Address(RVA = "0x10C1CE8", Offset = "0x10C1CE8", Length = "0xFC")]
	[Token(Token = "0x60003E0")]
	internal virtual void StartDragItem(ReusableCollectionItem item) { }

	[Address(RVA = "0x10C065C", Offset = "0x10C065C", Length = "0x1D8")]
	[Token(Token = "0x60003D6")]
	public virtual void UnbindAll() { }

	[Address(RVA = "0x10C17D4", Offset = "0x10C17D4", Length = "0x514")]
	[Token(Token = "0x60003DF")]
	public virtual void UpdateBackground() { }

	[Address(RVA = "0x10BF5F0", Offset = "0x10BF5F0", Length = "0x128")]
	[Token(Token = "0x60003CB")]
	protected override bool VisibleItemPredicate(T i) { }

}

