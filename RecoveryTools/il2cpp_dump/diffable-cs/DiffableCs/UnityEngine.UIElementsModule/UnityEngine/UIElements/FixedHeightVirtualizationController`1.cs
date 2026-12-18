namespace UnityEngine.UIElements;

[Token(Token = "0x2000066")]
internal class FixedHeightVirtualizationController : VerticalVirtualizationController<T>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001E6")]
	private Nullable<Int32> m_ScrolledToItemIndex; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001E7")]
	private bool m_ForcedScroll; //Field offset: 0x0

	[Token(Token = "0x17000075")]
	private float resolvedItemHeight
	{
		[Address(RVA = "0xFEDE04", Offset = "0xFEDE04", Length = "0x1C")]
		[Token(Token = "0x6000380")]
		private get { } //Length: 28
	}

	[Address(RVA = "0xFEDE28", Offset = "0xFEDE28", Length = "0xB4")]
	[Token(Token = "0x6000382")]
	public FixedHeightVirtualizationController`1(BaseVerticalCollectionView collectionView) { }

	[Address(RVA = "0xFEEDCC", Offset = "0xFEEDCC", Length = "0x178")]
	[Token(Token = "0x600038C")]
	internal virtual void EndDrag(int dropIndex) { }

	[Address(RVA = "0xFEDE04", Offset = "0xFEDE04", Length = "0x1C")]
	[Token(Token = "0x6000380")]
	private float get_resolvedItemHeight() { }

	[Address(RVA = "0xFEE0A0", Offset = "0xFEE0A0", Length = "0x44")]
	[Token(Token = "0x6000386")]
	public virtual float GetExpectedContentHeight() { }

	[Address(RVA = "0xFEE09C", Offset = "0xFEE09C", Length = "0x4")]
	[Token(Token = "0x6000385")]
	public virtual float GetExpectedItemHeight(int index) { }

	[Address(RVA = "0xFEE064", Offset = "0xFEE064", Length = "0x38")]
	[Token(Token = "0x6000384")]
	public virtual int GetIndexFromPosition(Vector2 position) { }

	[Address(RVA = "0xFEECAC", Offset = "0xFEECAC", Length = "0x120")]
	[Token(Token = "0x600038B")]
	internal virtual T GetOrMakeItemAtIndex(int activeItemIndex = -1, int scrollViewIndex = -1) { }

	[Address(RVA = "0xFEDEDC", Offset = "0xFEDEDC", Length = "0x188")]
	[Token(Token = "0x6000383")]
	private void OnGeometryChangedEvent(GeometryChangedEvent evt) { }

	[Address(RVA = "0xFEE6A8", Offset = "0xFEE6A8", Length = "0x28")]
	[Token(Token = "0x6000389")]
	public virtual void OnScroll(Vector2 scrollOffset) { }

	[Address(RVA = "0xFEE6D0", Offset = "0xFEE6D0", Length = "0x5DC")]
	[Token(Token = "0x600038A")]
	protected virtual void OnScrollUpdate() { }

	[Address(RVA = "0xFEE384", Offset = "0xFEE384", Length = "0x324")]
	[Token(Token = "0x6000388")]
	public virtual void Resize(Vector2 size) { }

	[Address(RVA = "0xFEE0E4", Offset = "0xFEE0E4", Length = "0x2A0")]
	[Token(Token = "0x6000387")]
	public virtual void ScrollToItem(int index) { }

	[Address(RVA = "0xFEDE20", Offset = "0xFEDE20", Length = "0x8")]
	[Token(Token = "0x6000381")]
	protected virtual bool VisibleItemPredicate(T i) { }

}

